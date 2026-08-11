using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using Telerik.Web.UI.Grid;
using System.Collections;
using Telerik.Web.UI;
using CrystalDecisions.CrystalReports.Engine;
using System.Text.RegularExpressions;
using System.IO;

namespace DentaSoft.Account
{
    public partial class pg_rm_acc_TBalanceBillTransfer : System.Web.UI.Page 
    {

        #region Varibles_Declaration

        const byte pconstDataSet_Table_BalanceBillTransfer = 0;
        const byte pconstDataSet_Table_BalanceBillTransfer_Detail = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_Account objWS_Account;
        WS_DentaSoft.WS_Common objWS_Common;
        WS_DentaSoft.WS_Reports objWS_Report;

        int pvarDataSet_RowCounter;



        //Grid New Code
        //*** Changes required grid column uniquename constants

        const string pconst_grdInvoiceInformation_Select = "Select";
        const string pconst_grdInvoiceInformation_BalanceBillTransferDetailID = "BalanceBillTransferDetailID";
        const string pconst_grdInvoiceInformation_ReferenceID = "ReferenceID";
        const string pconst_grdInvoiceInformation_BalanceBillTransferID = "BalanceBillTransferID";
        const string pconst_grdInvoiceInformation_RefDocSoftwareSubComponentID = "RefDocSoftwareSubComponentID";
        const string pconst_grdInvoiceInformation_RefDocID = "RefDocID";
        const string pconst_grdInvoiceInformation_RefDocReferenceID = "RefDocReferenceID";
        const string pconst_grdInvoiceInformation_RefDocType = "RefDocSoftwareSubComponent";
        const string pconst_grdInvoiceInformation_InvoiceNumber = "RefDocNo";
        const string pconst_grdInvoiceInformation_InvoiceDate = "RefDocDate";
        const string pconst_grdInvoiceInformation_CompanyDecision = "CompanyDecision";
        const string pconst_grdInvoiceInformation_InvoiceValue = "RefDocAmount";
        const string pconst_grdInvoiceInformation_BalanceAmountInLocal = "BalanceAmountInLocal";
        const string pconst_grdInvoiceInformation_OnetimeRegular = "OnetimeRegular";
        const string pconst_grdInvoiceInformation_CustomerID = "CustomerID";
        const string pconst_grdInvoiceInformation_CustomerCode = "CustomerCode@";
        const string pconst_grdInvoiceInformation_Customer = "Customer";
        const string pconst_grdInvoiceInformation_Customer1 = "Customer1";
        const string pconst_grdInvoiceInformation_Balance = "BalanceAmount";
        const string pconst_grdInvoiceInformation_FromEmpCommissionPercentage = "FromEmpCommissionPercentage";
        const string pconst_grdInvoiceInformation_IsTrustedCustomer = "IsTrustedCustomer";
        const string pconst_grdInvoiceInformation_ExchangeRate = "ExchangeRate";
        const string pconst_grdInvoiceInformation_CurrencyID = "CurrencyID";
        const string pconst_grdInvoiceInformation_RefDocDetailID = "RefDocDetailID";


        const string pconst_grdInvoiceInformation_CreationDate = "CreationDate";
        const string pconst_grdInvoiceInformation_ModificationDate = "ModificationDate";



        const int pconst_grdInvoiceInformation_ColIndex_Select = 0;
        const int pconst_grdInvoiceInformation_ColIndex_BalanceBillTransferDetailID = 1;
        const int pconst_grdInvoiceInformation_ColIndex_ReferenceID = 2;
        const int pconst_grdInvoiceInformation_ColIndex_BalanceBillTransferID = 3;
        const int pconst_grdInvoiceInformation_ColIndex_RefDocSoftwareSubComponentID = 4;
        const int pconst_grdInvoiceInformation_ColIndex_RefDocID = 5;
        const int pconst_grdInvoiceInformation_ColIndex_RefDocReferenceID = 6;
        const int pconst_grdInvoiceInformation_ColIndex_RefDocType = 7;
        const int pconst_grdInvoiceInformation_ColIndex_InvoiceNumber = 8;
        const int pconst_grdInvoiceInformation_ColIndex_InvoiceDate = 9;
        const int pconst_grdInvoiceInformation_ColIndex_OnetimeRegular = 10;
        const int pconst_grdInvoiceInformation_ColIndex_CompanyDecision = 11;
        const int pconst_grdInvoiceInformation_ColIndex_CustomerID = 12;
        const int pconst_grdInvoiceInformation_ColIndex_CustomerCode = 13;
        const int pconst_grdInvoiceInformation_ColIndex_Customer = 14;
        const int pconst_grdInvoiceInformation_ColIndex_Customer1 = 15;
        const int pconst_grdInvoiceInformation_ColIndex_InvoiceValue = 16;
        const int pconst_grdInvoiceInformation_ColIndex_BalanceAmountInLocal = 17;
        const int pconst_grdInvoiceInformation_ColIndex_FromEmpCommissionPercentage = 18;
        const int pconst_grdInvoiceInformation_ColIndex_IsTrustedCustomer = 19;
        const int pconst_grdInvoiceInformation_ColIndex_RefDocDetailID = 20;


        //Grid New Code

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvOrganizationUnitCode.ErrorMessage = (Session["RM_ACC_TBlanceBillTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvNumberingType.ErrorMessage = (Session["RM_ACC_TBlanceBillTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvBillTransferNumber.ErrorMessage = (Session["RM_ACC_TBlanceBillTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvTransferDate.ErrorMessage = (Session["RM_ACC_TBlanceBillTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvStatus.ErrorMessage = (Session["RM_ACC_TBlanceBillTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                rqfvEntryDate.ErrorMessage = (Session["RM_ACC_TBlanceBillTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                rqfvFromSalesman.ErrorMessage = (Session["RM_ACC_TBlanceBillTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
                rqfvToSalesman.ErrorMessage = (Session["RM_ACC_TBlanceBillTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString();
                //*** Screen wise changes
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }
        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["RM_ACC_TBlanceBillTransfer_DataSet"] == null ? null : (Session["RM_ACC_TBlanceBillTransfer_DataSet"] as DataSet).Tables[pconstDataSet_Table_BalanceBillTransfer]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
                //    BL_Common.Form_Common_Method.Set_Navigate_Button((Session["PM_ACC_TSupplierDirectInvoice_DataSet"] == null ? null : (Session["PM_ACC_TSupplierDirectInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TSupplierDirectInvoice]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton_Top);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                // BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["PM_ACC_TSupplierDirectInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["PM_ACC_TSupplierDirectInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton_Top, false);
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["RM_ACC_TBlanceBillTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["RM_ACC_TBlanceBillTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);
                Set_Navigate_Button();
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton, (Session["RM_ACC_TBlanceBillTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
                //   BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise(pnlOperationButton_Top, (Session["PM_ACC_TSupplierDirectInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {
            DataSet SQL_MyDataSet_Detail_Information;
            DataSet Sql_MyDataSet = (DataSet)Session["RM_ACC_TBlanceBillTransfer_DataSet"];
            SQL_MyDataSet_Detail_Information = (DataSet)Session["RM_ACC_TBlanceBillTransfer_Details"];
            //objWS_Common = new WS_MetaCube.WS_Common();
            DateTime varEffectiveFrom;
            DateTime varEffectiveTo;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize ? true : false), false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["RM_ACC_TBlanceBillTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["RM_ACC_TBlanceBillTransfer_Details"] as DataSet).Tables[0], pconst_grdInvoiceInformation_Select) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdInvoiceInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                varEffectiveFrom = Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
                varEffectiveTo = Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));



                if (BL_Common.Form_Common_Method.TransactionDate_Validation(Session, ajxmngr, lblTransferDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpTransferDate.SelectedDate.ToString())), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToInt32(cmbNumberingType.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpTransferDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblEntryDate, lblTransferDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString())), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpTransferDate.SelectedDate.ToString()))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                }
                if (txtReceivingSalesman.Text == "")
                {
                    ajxmngr.Alert((Session["RM_ACC_TBlanceBillTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingSalesman);

                }


                //if ((enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Delete && Convert.ToByte(Sql_MyDataSet.Tables[pconstDataSet_Table_BalanceBillTransfer].Rows[(int)ViewState["DataSet_RowCounter"]]["StatusID"]) != Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh)))
                //{
                //    ajxmngr.Alert((Session["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceInformation_Select]) == true)
                    {
                        if ((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceInformation_Balance].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType))
                        {
                            ajxmngr.Alert((Session["RM_ACC_TBlanceBillTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                        }
                        if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceInformation_FromEmpCommissionPercentage]) < 0 || Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceInformation_FromEmpCommissionPercentage]) > 100)
                        {
                            ajxmngr.Alert((Session["RM_ACC_TBlanceBillTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdInvoiceInformation, i, pconst_grdInvoiceInformation_FromEmpCommissionPercentage, false);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                        }
                    }
                }

                if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save || enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize)
                {


                    if ((enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize) || (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save && (Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize))))
                    {
                        byte varRetVal = 0;
                        //int varIndex = 0;
                        objWS_Account = new WS_DentaSoft.WS_Account();
                        varRetVal = objWS_Account.RM_ACC_TBlanceBillTransfer_SavingValidations(
                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                            Convert.ToInt32(hdfIssuingSalesmanID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfIssuingSalesmanID.Value),
                            Convert.ToInt32(hdfReceivingSalesmanID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingSalesmanID.Value)
                            );

                        switch (varRetVal)
                        {
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit]["Description"].ToString());

                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);

                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }

                            //case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFour:
                            //    {
                            //        ajxmngr.Alert((Session["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFour]["Description"].ToString());
                            //        if (objLogin_Information.RoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                            //        {
                            //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesOrganizationCode);
                            //        }
                            //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            //    }
                            //    break;
                            //case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySeven:
                            //    {
                            //        ajxmngr.Alert((Session["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySeven]["Description"].ToString());
                            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbBillingAddress);
                            //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            //    }
                        }
                        objWS_Common = new WS_DentaSoft.WS_Common();

                        if (Convert.ToInt32(hdfIssuingSalesmanID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfIssuingSalesmanID.Value) != 0)
                        {
                            varRetVal = objWS_Common.Saving_Validation_For_Employee(Convert.ToInt32(hdfIssuingSalesmanID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfIssuingSalesmanID.Value), Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), 0, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpTransferDate.SelectedDate.ToString())), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

                            switch (varRetVal)
                            {
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_Seperated:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_Seperated]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIssuingSalesmanCode);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotAssigned:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotAssigned]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIssuingSalesmanCode);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotSalesman:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotSalesman]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIssuingSalesmanCode);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Salesman_NotMapped_ToCustomer:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Salesman_NotMapped_ToCustomer]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIssuingSalesmanCode);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                            }
                        }

                        if (Convert.ToInt32(hdfReceivingSalesmanID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfIssuingSalesmanID.Value) != 0)
                        {
                            varRetVal = objWS_Common.Saving_Validation_For_Employee(Convert.ToInt32(hdfReceivingSalesmanID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingSalesmanID.Value), Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), 0, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpTransferDate.SelectedDate.ToString())), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

                            switch (varRetVal)
                            {
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_Seperated:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_Seperated]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingSalesman);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotAssigned:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotAssigned]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingSalesman);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotSalesman:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotSalesman]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingSalesman);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Salesman_NotMapped_ToCustomer:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Salesman_NotMapped_ToCustomer]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingSalesman);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                            }
                        }


                        for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                        {
                            objWS_Account = new WS_DentaSoft.WS_Account();
                            if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceInformation_Select]) == true)
                            {
                                varRetVal = objWS_Account.check_SD_tblancebilltransfer(Convert.ToInt32(hdfIssuingSalesmanID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfIssuingSalesmanID.Value),
                               Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpTransferDate.SelectedDate.ToString())),
                               Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocSoftwareSubComponentID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocSoftwareSubComponentID"]),
                               Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocID"]),
                               Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocReferenceID"]),
                               Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocDetailID"]),
                               Convert.ToInt32(BL_Common.Common.Enum_SituationID.One)
                                );
                                switch (varRetVal)
                                {
                                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten:
                                        {
                                            ajxmngr.Alert((Session["RM_ACC_TBlanceBillTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());

                                            BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdInvoiceInformation, i, pconst_grdInvoiceInformation_Select, false);


                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven:
                                        {
                                            ajxmngr.Alert((Session["RM_ACC_TBlanceBillTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());

                                            BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdInvoiceInformation, i, pconst_grdInvoiceInformation_Select, false);

                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen:
                                        {
                                            ajxmngr.Alert((Session["RM_ACC_TBlanceBillTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());

                                            BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdInvoiceInformation, i, pconst_grdInvoiceInformation_Balance, false);

                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen:
                                        {
                                            ajxmngr.Alert((Session["RM_ACC_TBlanceBillTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());

                                            BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdInvoiceInformation, i, pconst_grdInvoiceInformation_Select, false);

                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }


                                }
                            }

                        }

                    }
                }
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }

        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                ViewState["BalanceBillTransferID"] = 0;
                ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                // ViewState["ConfirmationPostBack_GetDetail"] = false;
                ViewState["StatusID"] = 0;
                ViewState["UpdateReferenceData"] = false;

                cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    txtOrganizationUnitCode.Text = "";
                    txtOrganizationUnit.Text = "";
                    hdfOrganizationUnitID.Value = "";
                    hdfOUCalendarStartingDate.Value = "";
                    txtOrganizationUnitCode.ReadOnly = false;
                    imgbtnOrganizationUnit.Enabled = true;
                    cmbNumberingType.Items.Clear();
                }

                hdfNumberingTypeID.Value = "";
                cmbNumberingType.Enabled = true;
                txtNumberingType.Text = "";



                hdfBillTransferNumber.Value = "";
                txtBillTransferNumber.Text = "";
                dtpTransferDate.SelectedDate = null;

                txtReferenceEntryNumber.Text = "";
                dtpEntryDate.SelectedDate = null;

                cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbRefDocType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                hdfIssuingSalesmanID.Value = "";
                txtIssuingSalesmanCode.Text = "";
                txtIssuingSalesman.Text = "";

                hdfReceivingSalesmanID.Value = "";
                txtReceivingSalesman.Text = "";
                txtReceivingSalesmanDescription.Text = "";

                txtRemark.Text = "";

                cmbRefDocType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                hdfFromRefDocReferenceID.Value = "";
                hdfFromRefDocID.Value = "";
                txtDocumentNoFrom.Text = "";
                dtpDocumentDateFrom.SelectedDate = null;

                hdfToRefDocID.Value = "";
                hdfFromRefDocReferenceID.Value = "";
                txtDocumentNoTo.Text = "";
                dtpDocumentDateTo.SelectedDate = null;

                hdfOrgunitID.Value = "";
                txtOrgunit.Text = "";
                txtOrgunitDec.Text = "";

                hdfSalesTerritoryID.Value = "";
                txtSalesTerritoryCode.Text = "";
                txtSalesTerritoryDescription.Text = "";

                cmbCustomerType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                SetCustomerControl();
                RefDocumentType_Changed();

                //Set_Calendar_Property(dtpTransferDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(dtpEntryDate, objLogin_Information.ServerDate);
                
                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModifyBy.Text = "";
                lblModificationDate.Text = "";
                lblAuthorizedBy.Text = "";
                lblAuthorizationDate.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Value_In_Controls(true);
                }
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["BalanceBillTransferID"]), Convert.ToInt32(ViewState["ReferenceID"]), (byte)BL_Common.Common.Enum_SituationID.None, false);

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TBalanceBillTransfer)] = null;
                btnLanguage.Attributes.Remove("onclick");
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                //pnlReversalInfo.Enabled = true;

                Session["RM_ACC_TBlanceBillTransfer_DataAdapter"] = null;
                Session["RM_ACC_TBlanceBillTransfer_DataSet"] = null;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                ViewState["UpdateReferenceData"] = false;


                //*** Screen wise changes
                ViewState["BalanceBillTransferID"] = (Session["RM_ACC_TBlanceBillTransfer_DataSet"] as DataSet).Tables[pconstDataSet_Table_BalanceBillTransfer].Rows[pvarDataSet_RowCounter]["BalanceBillTransferID"].ToString();
                ViewState["ReferenceID"] = (Session["RM_ACC_TBlanceBillTransfer_DataSet"] as DataSet).Tables[pconstDataSet_Table_BalanceBillTransfer].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();
                ViewState["StatusID"] = (Session["RM_ACC_TBlanceBillTransfer_DataSet"] as DataSet).Tables[pconstDataSet_Table_BalanceBillTransfer].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();

                hdfOrganizationUnitID.Value = (Session["RM_ACC_TBlanceBillTransfer_DataSet"] as DataSet).Tables[pconstDataSet_Table_BalanceBillTransfer].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOrganizationUnitCode.Text = (Session["RM_ACC_TBlanceBillTransfer_DataSet"] as DataSet).Tables[pconstDataSet_Table_BalanceBillTransfer].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationUnit.Text = (Session["RM_ACC_TBlanceBillTransfer_DataSet"] as DataSet).Tables[pconstDataSet_Table_BalanceBillTransfer].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();
                hdfOUCalendarStartingDate.Value = (Session["RM_ACC_TBlanceBillTransfer_DataSet"] as DataSet).Tables[pconstDataSet_Table_BalanceBillTransfer].Rows[pvarDataSet_RowCounter]["OUCalendarEffectiveFrom"].ToString();

                cmbStatus.SelectedValue = (Session["RM_ACC_TBlanceBillTransfer_DataSet"] as DataSet).Tables[pconstDataSet_Table_BalanceBillTransfer].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TBalanceBillTransfer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Set_Numbering_System_ViewState();
                }

                cmbNumberingType.SelectedValue = (Session["RM_ACC_TBlanceBillTransfer_DataSet"] as DataSet).Tables[pconstDataSet_Table_BalanceBillTransfer].Rows[pvarDataSet_RowCounter]["NumberingsystemID"].ToString();
                txtNumberingType.Text = (Session["RM_ACC_TBlanceBillTransfer_DataSet"] as DataSet).Tables[pconstDataSet_Table_BalanceBillTransfer].Rows[pvarDataSet_RowCounter]["Numberingsystem"].ToString();

                txtBillTransferNumber.Text = (Session["RM_ACC_TBlanceBillTransfer_DataSet"] as DataSet).Tables[pconstDataSet_Table_BalanceBillTransfer].Rows[pvarDataSet_RowCounter]["TransactionNumber"].ToString();
                
                dtpTransferDate.SelectedDate = Convert.ToDateTime((Session["RM_ACC_TBlanceBillTransfer_DataSet"] as DataSet).Tables[pconstDataSet_Table_BalanceBillTransfer].Rows[pvarDataSet_RowCounter]["TransactionDate"]);
                //Set_Calendar_Property(dtpTransferDate, Convert.ToDateTime((Session["RM_ACC_TBlanceBillTransfer_DataSet"] as DataSet).Tables[pconstDataSet_Table_BalanceBillTransfer].Rows[pvarDataSet_RowCounter]["TransactionDate"]));
              
                txtReferenceEntryNumber.Text = (Session["RM_ACC_TBlanceBillTransfer_DataSet"] as DataSet).Tables[pconstDataSet_Table_BalanceBillTransfer].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"].ToString();
              
                dtpEntryDate.SelectedDate = Convert.ToDateTime((Session["RM_ACC_TBlanceBillTransfer_DataSet"] as DataSet).Tables[pconstDataSet_Table_BalanceBillTransfer].Rows[pvarDataSet_RowCounter]["EntryDate"]);
                //Set_Calendar_Property(dtpEntryDate, Convert.ToDateTime((Session["RM_ACC_TBlanceBillTransfer_DataSet"] as DataSet).Tables[pconstDataSet_Table_BalanceBillTransfer].Rows[pvarDataSet_RowCounter]["EntryDate"]));
              

                hdfIssuingSalesmanID.Value = (Session["RM_ACC_TBlanceBillTransfer_DataSet"] as DataSet).Tables[pconstDataSet_Table_BalanceBillTransfer].Rows[pvarDataSet_RowCounter]["FromSalesPersonEmployeeID"].ToString();
                txtIssuingSalesmanCode.Text = (Session["RM_ACC_TBlanceBillTransfer_DataSet"] as DataSet).Tables[pconstDataSet_Table_BalanceBillTransfer].Rows[pvarDataSet_RowCounter]["FromSalesPersonEmployeeCode"].ToString();
                txtIssuingSalesman.Text = (Session["RM_ACC_TBlanceBillTransfer_DataSet"] as DataSet).Tables[pconstDataSet_Table_BalanceBillTransfer].Rows[pvarDataSet_RowCounter]["FromSalesPersonEmployee"].ToString();

                hdfReceivingSalesmanID.Value = (Session["RM_ACC_TBlanceBillTransfer_DataSet"] as DataSet).Tables[pconstDataSet_Table_BalanceBillTransfer].Rows[pvarDataSet_RowCounter]["ToSalesPersonEmployeeID"].ToString();
                txtReceivingSalesman.Text = (Session["RM_ACC_TBlanceBillTransfer_DataSet"] as DataSet).Tables[pconstDataSet_Table_BalanceBillTransfer].Rows[pvarDataSet_RowCounter]["ToSalesPersonEmployeeCode"].ToString();
                txtReceivingSalesmanDescription.Text = (Session["RM_ACC_TBlanceBillTransfer_DataSet"] as DataSet).Tables[pconstDataSet_Table_BalanceBillTransfer].Rows[pvarDataSet_RowCounter]["ToSalesPersonEmployee"].ToString();


                txtRemark.Text = (Session["RM_ACC_TBlanceBillTransfer_DataSet"] as DataSet).Tables[pconstDataSet_Table_BalanceBillTransfer].Rows[pvarDataSet_RowCounter]["Remark"].ToString();

                lblCreatedBy.Text = (Session["RM_ACC_TBlanceBillTransfer_DataSet"] as DataSet).Tables[pconstDataSet_Table_BalanceBillTransfer].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = (Session["RM_ACC_TBlanceBillTransfer_DataSet"] as DataSet).Tables[pconstDataSet_Table_BalanceBillTransfer].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Session["RM_ACC_TBlanceBillTransfer_DataSet"] as DataSet).Tables[pconstDataSet_Table_BalanceBillTransfer].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Session["RM_ACC_TBlanceBillTransfer_DataSet"] as DataSet).Tables[pconstDataSet_Table_BalanceBillTransfer].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());
                lblAuthorizedBy.Text = (Session["RM_ACC_TBlanceBillTransfer_DataSet"] as DataSet).Tables[pconstDataSet_Table_BalanceBillTransfer].Rows[pvarDataSet_RowCounter]["AuthorizedBy"].ToString();
                lblAuthorizationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Session["RM_ACC_TBlanceBillTransfer_DataSet"] as DataSet).Tables[pconstDataSet_Table_BalanceBillTransfer].Rows[pvarDataSet_RowCounter]["AuthorizationDate"].ToString());

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TBalanceBillTransfer)] = null;
                ActivateRelatedButtons();
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["BalanceBillTransferID"]), Convert.ToInt32(ViewState["ReferenceID"]), (byte)BL_Common.Common.Enum_SituationID.None, false);

                txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Session["RM_ACC_TBlanceBillTransfer_DataSet"] as DataSet).Tables[pconstDataSet_Table_BalanceBillTransfer].Rows.Count.ToString());

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBillTransferNumber);

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
            finally
            {
                objLogin_Information = null;
            }
        }

        #endregion

        #region Update_Into_DataSet

        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (Session["RM_ACC_TBlanceBillTransfer_DataSet"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes

                Sql_MyDataSet.Tables[pconstDataSet_Table_BalanceBillTransfer].Rows[pvarDataSet_RowCounter]["StatusID"] = cmbStatus.SelectedValue.ToString();
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_BalanceBillTransfer].Rows[pvarDataSet_RowCounter]["Transactionnumber"] = txtBillTransferNumber.Text.Trim();
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_BalanceBillTransfer].Rows[pvarDataSet_RowCounter]["Transactiondate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpTransferDate.SelectedDate.ToString()));
                Sql_MyDataSet.Tables[pconstDataSet_Table_BalanceBillTransfer].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"] = txtReferenceEntryNumber.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_BalanceBillTransfer].Rows[pvarDataSet_RowCounter]["EntryDate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString()));
                Sql_MyDataSet.Tables[pconstDataSet_Table_BalanceBillTransfer].Rows[pvarDataSet_RowCounter]["FromSalesPersonEmployeeID"] = hdfIssuingSalesmanID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_BalanceBillTransfer].Rows[pvarDataSet_RowCounter]["FromSalesPersonEmployeeCode"] = txtIssuingSalesmanCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_BalanceBillTransfer].Rows[pvarDataSet_RowCounter]["FromSalesPersonEmployee"] = txtIssuingSalesman.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_BalanceBillTransfer].Rows[pvarDataSet_RowCounter]["ToSalesPersonEmployeeID"] = hdfReceivingSalesmanID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_BalanceBillTransfer].Rows[pvarDataSet_RowCounter]["ToSalesPersonEmployeeCode"] = txtReceivingSalesman.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_BalanceBillTransfer].Rows[pvarDataSet_RowCounter]["ToSalesPersonEmployee"] = txtReceivingSalesmanDescription.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_BalanceBillTransfer].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemark.Text.Trim();

                Sql_MyDataSet.AcceptChanges();
                Session["RM_ACC_TBlanceBillTransfer_DataSet"] = Sql_MyDataSet;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                varReturnVal = false;
            }
            finally
            {
                Sql_MyDataSet = null;
            }

            return varReturnVal;
        }


        #endregion
        #region Update_Into_Detail_DataSet //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                for (int i = 0; i < grdInvoiceInformation.Items.Count; i++)
                {
                    (Session["RM_ACC_TBlanceBillTransfer_Details"] as DataSet).Tables[0].Rows[(grdInvoiceInformation.PageSize * grdInvoiceInformation.CurrentPageIndex) + i][pconst_grdInvoiceInformation_Select] = (grdInvoiceInformation.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked;
                    (Session["RM_ACC_TBlanceBillTransfer_Details"] as DataSet).Tables[0].Rows[(grdInvoiceInformation.PageSize * grdInvoiceInformation.CurrentPageIndex) + i][pconst_grdInvoiceInformation_Balance] = (grdInvoiceInformation.Items[i][pconst_grdInvoiceInformation_Balance].Controls[0] as RadNumericTextBox).Text;
                    (Session["RM_ACC_TBlanceBillTransfer_Details"] as DataSet).Tables[0].Rows[(grdInvoiceInformation.PageSize * grdInvoiceInformation.CurrentPageIndex) + i][pconst_grdInvoiceInformation_InvoiceValue] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (grdInvoiceInformation.Items[i][pconst_grdInvoiceInformation_InvoiceValue].Controls[0] as TextBox).Text);
                    (Session["RM_ACC_TBlanceBillTransfer_Details"] as DataSet).Tables[0].Rows[(grdInvoiceInformation.PageSize * grdInvoiceInformation.CurrentPageIndex) + i][pconst_grdInvoiceInformation_CompanyDecision] = Convert.ToBoolean((grdInvoiceInformation.Items[i][pconst_grdInvoiceInformation_CompanyDecision].Controls[0] as CheckBox).Checked);
                    (Session["RM_ACC_TBlanceBillTransfer_Details"] as DataSet).Tables[0].Rows[(grdInvoiceInformation.PageSize * grdInvoiceInformation.CurrentPageIndex) + i][pconst_grdInvoiceInformation_FromEmpCommissionPercentage] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (grdInvoiceInformation.Items[i][pconst_grdInvoiceInformation_FromEmpCommissionPercentage].Controls[0] as TextBox).Text);
                }

                Session["RM_ACC_TBlanceBillTransfer_Details"] = (Session["RM_ACC_TBlanceBillTransfer_Details"] as DataSet);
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

        #region Delete_From_DataSet

        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;
            try
            {
                Sql_MyDataSet.Tables[pconstDataSet_Table_BalanceBillTransfer].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                varReturnVal = false;
            }
            return varReturnVal;
        }

        #endregion

        #region Set_Grid_Value_From_DataSet

        private void Set_Grid_Value_From_DataSet(int varBalanceBillTransferID, int varReferenceID, byte varSituationID, bool varFromPageLoad)
        {
            if (Search_Detail_Information(varBalanceBillTransferID, varReferenceID, varSituationID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                grdInvoiceInformation.VirtualItemCount = (Session["RM_ACC_TBlanceBillTransfer_Details"] as DataSet).Tables[0].Rows.Count;
                grdInvoiceInformation.CurrentPageIndex = 0;
                grdInvoiceInformation.DataSource = (DataSet)Session["RM_ACC_TBlanceBillTransfer_Details"];
                grdInvoiceInformation.DataBind();
                ViewState["BalanceBillTransferDetail_Edit_Row"] = true;
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varBalanceBillTransferID, int varReferenceID, byte varSituationID, bool varFromPageLoad)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {

                if (varFromPageLoad == true && varBalanceBillTransferID == 0 && varSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdInvoiceInformation);
                    Session["RM_ACC_TBlanceBillTransfer_Details"] = SQL_MyDataSet_Detail_Information;
                    Session["RM_ACC_TBlanceBillTransfer_Details_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varBalanceBillTransferID == 0 && varFromPageLoad == false && varSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                {
                    (Session["RM_ACC_TBlanceBillTransfer_Details"] as DataSet).Tables[0].Rows.Clear();
                    Session["RM_ACC_TBlanceBillTransfer_Details_Original"] = (Session["RM_ACC_TBlanceBillTransfer_Details"] as DataSet).Copy();
                }
                else
                {
                    objWS_Account = new WS_DentaSoft.WS_Account();

                    returnVal = objWS_Account.RM_ACC_TBalanceBillTransfer_Search_Detail_Information(Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(ViewState["BalanceBillTransferID"]), Convert.ToInt32(hdfIssuingSalesmanID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfIssuingSalesmanID.Value), Convert.ToInt32(hdfOrgunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrgunitID.Value), Convert.ToInt32(hdfSalesTerritoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesTerritoryID.Value), Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), txtCustomername.Text.Trim(), Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue), txtDocumentNoFrom.Text.Trim(), txtDocumentNoTo.Text.Trim(), Convert.ToDateTime(dtpDocumentDateFrom.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpDocumentDateFrom.SelectedDate.ToString()))), Convert.ToDateTime(dtpDocumentDateTo.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpDocumentDateTo.SelectedDate.ToString()))), varSituationID, out SQL_MyDataSet_Detail_Information);
                    if (returnVal == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        if (varSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                        {
                            CheckForExistingDataAndAddNew(SQL_MyDataSet_Detail_Information);
                        }
                        else
                        {
                            Session["RM_ACC_TBlanceBillTransfer_Details"] = SQL_MyDataSet_Detail_Information;
                        }
                    }
                    //if (varSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                    //{
                    //    (Session["RM_ACC_TBlanceBillTransfer_Details"] as DataSet).Tables[0].Merge(SQL_MyDataSet_Detail_Information.Tables[0]);
                    //}
                    //else
                    //{
                    //    Session["RM_ACC_TBlanceBillTransfer_Details"] = SQL_MyDataSet_Detail_Information;
                    //}
                    //Session["RM_ACC_TBlanceBillTransfer_Details"] = SQL_MyDataSet_Detail_Information;
                    //Session["RM_ACC_TBlanceBillTransfer_Details_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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
        private void CheckForExistingDataAndAddNew(DataSet SQL_MyDataSet_Detail_Information)
        {
            DataRow dr_Old;
            DataRow[] dr_New = null;
            short varRefDocSoftwareSubComponentID;
            int varRefDocId, varRefDocRefID;
            DataSet SQL_MyDataSet_Detail_Information_Old = (Session["RM_ACC_TBlanceBillTransfer_Details"] as DataSet).Copy();
            if (SQL_MyDataSet_Detail_Information_Old.Tables[0].Rows.Count > 0)//&& SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {

                    varRefDocSoftwareSubComponentID = Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceInformation_RefDocSoftwareSubComponentID]);
                    varRefDocId = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceInformation_RefDocID]);
                    varRefDocRefID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceInformation_RefDocReferenceID]);

                    if (SQL_MyDataSet_Detail_Information_Old.Tables[0].Select("RefDocSoftwareSubComponentID =" + varRefDocSoftwareSubComponentID + " and RefDocID=" + varRefDocId + " and RefDocReferenceID=" + varRefDocRefID).Length == 0)
                    {
                        dr_New = SQL_MyDataSet_Detail_Information.Tables[0].Select("RefDocSoftwareSubComponentID =" + varRefDocSoftwareSubComponentID + " and RefDocID=" + varRefDocId + " and RefDocReferenceID=" + varRefDocRefID);
                        dr_Old = SQL_MyDataSet_Detail_Information_Old.Tables[0].NewRow();
                        for (int j = 0; j < dr_New[0].ItemArray.Length; j++)
                        {
                            dr_Old[j] = dr_New[0].ItemArray[j];
                        }
                        SQL_MyDataSet_Detail_Information_Old.Tables[0].Rows.Add(dr_Old);
                    }
                }
                Session["RM_ACC_TBlanceBillTransfer_Details"] = SQL_MyDataSet_Detail_Information_Old;
            }
            else
            {
                Session["RM_ACC_TBlanceBillTransfer_Details"] = SQL_MyDataSet_Detail_Information;
            }


        }

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TBalanceBillTransfer, txtBillTransferNumber, txtBillTransferNumber.ID, imgbtnBillTransferNumber.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnit.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, txtIssuingSalesmanCode, txtIssuingSalesmanCode.ID, imgbtnIssuingSalesman.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtIssuingSalesmanCode, txtIssuingSalesmanCode.ID, imgbtnIssuingSalesman.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtReceivingSalesman, txtReceivingSalesman.ID, imgbtnReceivingSalesman.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, txtReceivingSalesman, txtReceivingSalesman.ID, imgbtnReceivingSalesman.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrgunit, txtOrgunit.ID, imgbtnOrgunit.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnCustomer.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnCustomer.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesTerritory, txtSalesTerritoryCode, txtSalesTerritoryCode.ID, imgbtnsalesterritorycode.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtCustomername, txtCustomername.ID, imgbtnCustomerName.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomername, txtCustomername.ID, imgbtnCustomerName.ID, "", 0, "");
            // By Vikram
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtNumberingType, txtNumberingType.ID, "NOBUTTON", "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TBalanceBillTransfer);
        }

        #region Set_MultiLanguage_Attribute

        //protected void Set_MultiLanguage_Attribute()
        //{
        //    btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TBalanceBillTransfer) + ",'" + ViewState["BalanceBillTransferID"].ToString() + "','" + ViewState["ReferenceID"] + "',0,true,0)");
        //    // btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip) + ",'" + ViewState["PackSlipID"].ToString() + "','" + ViewState["PackSlipReferenceID"] + "',0,true,0)");
        //}

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TBalanceBillTransfer) + ",'" + ViewState["BalanceBillTransferID"].ToString() + "','" + ViewState["ReferenceID"] + "',0,true,0)", true);
        }

        #endregion

        #region Activate_Related_Buttons

        private void ActivateRelatedButtons()
        {
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                //lnkbtnUploadDocument.Enabled = true;
                //lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_ScanDocument('" + Convert.ToInt32(ViewState["BalanceBillTransferID"]) + "','" + Convert.ToInt32(ViewState["ReferenceID"]) + "'," + (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TBalanceBillTransfer + "," + 0 + ")");
                string pattern = "[\\~#%&*{}/:<>?|\"-]";
                string replacement = "-";
                Regex regEx = new Regex(pattern);
                string varCode = Regex.Replace(regEx.Replace(txtBillTransferNumber.Text.Trim(), replacement), @"\s+", " ");
                lnkbtnUploadDocument.Enabled = true;
                string varFormName = "BALANCE TRANSFER DOCUMENTS";
                int varFolderID = (int)BL_Common.Common.Enum_FolderID.BalanceTransfer;
                lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_PP_TDocuments(" + Convert.ToInt32(ViewState["BalanceBillTransferID"]) + " ,'" + Server.UrlEncode(varCode).Replace("'", "\\'") + "','" + Server.UrlEncode("").Replace("'", "\\'") + "','" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TBalanceBillTransfer + "','" + Convert.ToString(Path.GetFileNameWithoutExtension(Page.AppRelativeVirtualPath)) + "','" + Convert.ToString(Guid.NewGuid()) + "','" + varFormName + "'," + varFolderID + ")");

            }
            else
            {
                lnkbtnUploadDocument.Enabled = false;
                lnkbtnUploadDocument.Attributes.Remove("OnClick");
            }
        }
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            if (!Page.IsPostBack)
            {
                objWS_Account = new WS_DentaSoft.WS_Account();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_Account.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TBalanceBillTransfer, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["RM_ACC_TBlanceBillTransfer_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TBalanceBillTransfer, hlnkHelp);
                    //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmBalanceBillTransfer);

                    //*** Screen wise changes set focus on first control of page.
                    //$$$ If code generation setting is automatic.

                    Set_Validator_Error_Message();

                    Set_Default_Value_In_Controls(true);

                    ViewState["StatusID"] = cmbStatus.SelectedValue;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["Detail_Info_Changed"] = false;

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;

                    ViewState["BalanceBillTransferID"] = 0;
                    ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;

                    ViewState["UpdateRefrenceData"] = false;

                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["BalanceBillTransferID"]), Convert.ToInt32(ViewState["ReferenceID"]), (byte)BL_Common.Common.Enum_SituationID.None, true);

                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdInvoiceInformation, null);

                    if ((objLogin_Information.MultiLanguageSupported == false) || (objLogin_Information.OrganizationLanguageID == objLogin_Information.LoginLanguageID))
                    {
                        grdInvoiceInformation.Columns[pconst_grdInvoiceInformation_ColIndex_Customer1].Visible = false;
                    }

                    Set_Atribute_For_Search_Component_And_Link_Window();
                    SetCustomerControl();
                    ActivateRelatedButtons();
                    Set_Operation_Button();

                    Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                    if (Request["TransactionNumber"] != null)
                    {
                        ViewState["Search_From_TextChange"] = true;
                        txtBillTransferNumber.Text = Request["TransactionNumber"].ToString();
                        btnSearch_Click(sender, e);
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                    Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                }
                finally
                {
                    objWS_Account = null;
                }
            }
        }

        #region Set_Default_Value_In_Controls

        protected void Set_Default_Value_In_Controls(bool varSearchNumberingSystem)
        {
            Fill_Combo();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
            cmbCustomerType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Onetimeregular);
            // cmbCustomerType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TBalanceBillTransfer, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_onetimeregular);
            cmbCustomerType.SelectedValue = "1";
            Set_Value_To_DateTime_Controls();
            SetLoginOrganizationUnitDetail();
            RefDocumentType_Changed();

        }

        #endregion

        #region Set DateTime Controls
        public void Set_Value_To_DateTime_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            dtpTransferDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            dtpEntryDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);

            //Set_Calendar_Property(dtpTransferDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
            //Set_Calendar_Property(dtpEntryDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));

        }
        #endregion

        #region SetLoginOrganizationUnitDetail

        private void SetLoginOrganizationUnitDetail()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOrganizationUnitID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                hdfOUCalendarStartingDate.Value = objLogin_Information.LoginOUCalenderStartingDate.ToString();
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TBalanceBillTransfer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    txtNumberingType.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    Set_Numbering_System_ViewState();
                }

                //  Set_Focus_To_Next_Control(txtOrganizationUnitCode);

            }
            else
            {
                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnit.Text = "";
                hdfOrganizationUnitID.Value = "";
                hdfOUCalendarStartingDate.Value = "";
                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationUnit.Enabled = true;
                cmbNumberingType.Items.Clear();
                txtNumberingType.Text = "";
                //   Set_Focus_To_Next_Control(txtOrganizationUnitCode);
            }
        }

        #endregion

        #region Numbering_Type_Defined

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Numbering_Type_Defined()
        {
            if (cmbNumberingType.Items.Count == BL_Common.Common.Const_Numberingsystem_ItemCount)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumberingSystemNotExists]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            else
            {
                if (cmbNumberingType.Items.Count == 1 && cmbNumberingType.Items[0].Text == "")
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumberingSystemNotExists]["Description"].ToString());
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
        }

        #endregion

        private void Set_Numbering_System_ViewState()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            txtNumberingType.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
            if (cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                //Set_Focus_To_Next_Control(cmbNumberingType);
            }
            else if (Convert.ToInt32(cmbNumberingType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))
            {
                ViewState["AutomaticNumberingSystem"] = false;
                lblBillTransferNumber.Font.Bold = true;
                rqfvBillTransferNumber.Enabled = true;
            }
            else
            {
                hdfEffectiveFrom.Value = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text;
                hdfEffectiveTo.Value = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text;
                ViewState["AutomaticNumberingSystem"] = true;
                lblBillTransferNumber.Font.Bold = false;
                rqfvBillTransferNumber.Enabled = false;
            }
            //  Set_Focus_To_Next_Control(cmbNumberingType);
        }

        # region Fill_Combo

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TBalanceBillTransfer), objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCustomerType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Onetimeregular, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (byte)objLogin_Information.LoginLanguageID, true);
            if (objLogin_Information.LoginCompanyNatureID == Convert.ToByte(BL_Common.Common.Auto_FI_NatureOfBusiness.RealEstate))
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbRefDocType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TBalanceBillTransfer, Convert.ToInt16(BL_Common.Common.Const_Zero_Value_In_String_DataType), objLogin_Information.LoginLanguageID, true);//Software Subcomponet ID is required            
            }
            else
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbRefDocType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TBalanceBillTransfer, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TBalanceBillTransfer, objLogin_Information.LoginLanguageID, true);
            }

        }

        #endregion

        # region Combo_SelectedindexChange

        protected void cmbCustomerType_SelectedIndexChanged(object sender, EventArgs e)
        {
            SetCustomerControl();

        }

        protected void cmbRefDocType_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefDocumentType_Changed();
        }

        protected void cmbNumberingType_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtNumberingType.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
            Set_Numbering_System_ViewState();
        }

        public void RefDocumentType_Changed()
        {
            if ((cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue) != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {

                txtDocumentNoFrom.ReadOnly = false;

                imgbtnDocumentFrom.Enabled = true;
                txtDocumentNoTo.ReadOnly = false;
                imgbtnDocumentTo.Enabled = true;
                dtpDocumentDateFrom.Enabled = true;
                dtpDocumentDateTo.Enabled = true;
                txtDocumentNoFrom.Text = "";
                txtDocumentNoTo.Text = "";
                dtpDocumentDateFrom.SelectedDate = null;
                dtpDocumentDateTo.SelectedDate = null;
            }
            else
            {
                txtDocumentNoFrom.ReadOnly = true;
                imgbtnDocumentFrom.Enabled = false;
                txtDocumentNoTo.ReadOnly = true;
                imgbtnDocumentTo.Enabled = false;
                dtpDocumentDateFrom.Enabled = false;
                dtpDocumentDateTo.Enabled = false;
                txtDocumentNoFrom.Text = "";
                txtDocumentNoTo.Text = "";
                dtpDocumentDateFrom.SelectedDate = null;
                dtpDocumentDateTo.SelectedDate = null;
            }
            if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, txtDocumentNoFrom, txtDocumentNoFrom.ID, imgbtnDocumentFrom.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, txtDocumentNoTo, txtDocumentNoTo.ID, imgbtnDocumentTo.ID, "", 0, "");

            }
            else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice, txtDocumentNoFrom, txtDocumentNoFrom.ID, imgbtnDocumentFrom.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice, txtDocumentNoTo, txtDocumentNoTo.ID, imgbtnDocumentTo.ID, "", 0, "");

            }
            else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSale))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.OU_TDirectSale, txtDocumentNoFrom, txtDocumentNoFrom.ID, imgbtnDocumentFrom.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.OU_TDirectSale, txtDocumentNoTo, txtDocumentNoTo.ID, imgbtnDocumentTo.ID, "", 0, "");

            }
            else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Credit_Note))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn, txtDocumentNoFrom, txtDocumentNoFrom.ID, imgbtnDocumentFrom.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn, txtDocumentNoTo, txtDocumentNoTo.ID, imgbtnDocumentTo.ID, "", 0, "");
                //txtDocumentNoFrom.Attributes.Remove("onkeydown");
                //txtDocumentNoTo.Attributes.Remove("onkeydown");

            }
            else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerCreditNote_WOI))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv, txtDocumentNoFrom, txtDocumentNoFrom.ID, imgbtnDocumentFrom.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv, txtDocumentNoTo, txtDocumentNoTo.ID, imgbtnDocumentTo.ID, "", 0, "");
            }
            else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitNote_WOI))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv, txtDocumentNoFrom, txtDocumentNoFrom.ID, imgbtnDocumentFrom.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv, txtDocumentNoTo, txtDocumentNoTo.ID, imgbtnDocumentTo.ID, "", 0, "");
            }
            else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt, txtDocumentNoFrom, txtDocumentNoFrom.ID, imgbtnDocumentFrom.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt, txtDocumentNoTo, txtDocumentNoTo.ID, imgbtnDocumentTo.ID, "", 0, "");

            }
            else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RE_TContract))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RE_TContract, txtDocumentNoFrom, txtDocumentNoFrom.ID, imgbtnDocumentFrom.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RE_TContract, txtDocumentNoTo, txtDocumentNoTo.ID, imgbtnDocumentTo.ID, "", 0, "");

            }
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNoFrom);

        }


        # endregion

        private void SetCustomerControl()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
            {
                hdfCustomerID.Value = "";
                //hdfCustomerBranchID.Value = "";
                lblCustomerCode.Font.Bold = false;
                //lblCustomerBranch.Font.Bold = false;
                txtCustomerCode.Text = "";
                txtCustomerDescription.Text = "";
                //txtCustomerBranchCode.Text = "";
                // txtCustomerBranch.Text = "";
                txtCustomerCode.ReadOnly = true;
                //txtCustomerBranchCode.ReadOnly = true;
                imgbtnCustomer.Enabled = false;
                imgbtnCustomerName.Enabled = true;
                //imgbtnCustomerBranch.Enabled = false;

                txtCustomername.ReadOnly = false;
                lblCustomername.Font.Bold = true;



                txtCustomername.ReadOnly = false;
                imgbtnCustomerName.Enabled = true;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomername);



            }
            else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular))
            {


                lblCustomerCode.Font.Bold = true;
                //lblCustomerBranch.Font.Bold = true;

                txtCustomerCode.ReadOnly = false;
                //txtCustomerBranchCode.ReadOnly = false;
                imgbtnCustomer.Enabled = true;
                //imgbtnCustomerBranch.Enabled = true;

                txtCustomername.Text = "";
                txtCustomername.ReadOnly = true;
                lblCustomername.Font.Bold = false;
                imgbtnCustomerName.Enabled = false;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);

            }
            else
            {

                hdfCustomerID.Value = "";
                txtCustomerCode.Text = "";
                txtCustomerDescription.Text = "";
                txtCustomerCode.ReadOnly = true;
                imgbtnCustomer.Enabled = false;

                txtCustomername.Text = "";
                txtCustomername.ReadOnly = true;
                imgbtnCustomerName.Enabled = false;
            }
        }


        protected void Set_Focus_To_Next_Control(object sender)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (sender == txtOrganizationUnitCode || sender == imgbtnOrganizationUnit)
            {
                if (txtOrganizationUnitCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else if ((cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingType.SelectedValue == "") && (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                }
                else if (cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingType.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtBillTransferNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBillTransferNumber);
                }
                else if (dtpTransferDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpTransferDate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (txtIssuingSalesmanCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIssuingSalesmanCode);
                }
                else if (txtReceivingSalesman.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingSalesman);
                }
                else if (cmbCustomerType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
                }
                else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time) && txtCustomername.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomername);
                }
                else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular) && txtCustomerCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                else if (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                }
                else if (txtDocumentNoFrom.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNoFrom);
                }
                else if (txtDocumentNoTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNoTo);
                }
                else if (dtpDocumentDateFrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDateFrom);
                }
                else if (dtpDocumentDateTo.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDateTo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == cmbNumberingType)
            {
                if ((cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingType.SelectedValue == "") && (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                }
                else if (cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingType.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtBillTransferNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBillTransferNumber);
                }
                else if (dtpTransferDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpTransferDate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (txtIssuingSalesmanCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIssuingSalesmanCode);
                }
                else if (txtReceivingSalesman.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingSalesman);
                }
                else if (cmbCustomerType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
                }
                else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time) && txtCustomername.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomername);
                }
                else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular) && txtCustomerCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                else if (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                }
                else if (txtDocumentNoFrom.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNoFrom);
                }
                else if (txtDocumentNoTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNoTo);
                }
                else if (dtpDocumentDateFrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDateFrom);
                }
                else if (dtpDocumentDateTo.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDateTo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == txtBillTransferNumber || sender == imgbtnBillTransferNumber)
            {
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtBillTransferNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBillTransferNumber);
                }
                else if (dtpTransferDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpTransferDate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (txtIssuingSalesmanCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIssuingSalesmanCode);
                }
                else if (txtReceivingSalesman.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingSalesman);
                }
                else if (cmbCustomerType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
                }
                else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time) && txtCustomername.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomername);
                }
                else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular) && txtCustomerCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                else if (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                }
                else if (txtDocumentNoFrom.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNoFrom);
                }
                else if (txtDocumentNoTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNoTo);
                }
                else if (dtpDocumentDateFrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDateFrom);
                }
                else if (dtpDocumentDateTo.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDateTo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == dtpTransferDate)
            {
                if (dtpTransferDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpTransferDate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (txtIssuingSalesmanCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIssuingSalesmanCode);
                }
                else if (txtReceivingSalesman.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingSalesman);
                }
                else if (cmbCustomerType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
                }
                else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time) && txtCustomername.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomername);
                }
                else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular) && txtCustomerCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                else if (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                }
                else if (txtDocumentNoFrom.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNoFrom);
                }
                else if (txtDocumentNoTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNoTo);
                }
                else if (dtpDocumentDateFrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDateFrom);
                }
                else if (dtpDocumentDateTo.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDateTo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == cmbStatus)
            {
                if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (txtIssuingSalesmanCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIssuingSalesmanCode);
                }
                else if (txtReceivingSalesman.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingSalesman);
                }
                else if (cmbCustomerType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
                }
                else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time) && txtCustomername.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomername);
                }
                else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular) && txtCustomerCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                else if (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                }
                else if (txtDocumentNoFrom.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNoFrom);
                }
                else if (txtDocumentNoTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNoTo);
                }
                else if (dtpDocumentDateFrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDateFrom);
                }
                else if (dtpDocumentDateTo.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDateTo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == dtpEntryDate)
            {
                if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (txtIssuingSalesmanCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIssuingSalesmanCode);
                }
                else if (txtReceivingSalesman.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingSalesman);
                }
                else if (cmbCustomerType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
                }
                else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time) && txtCustomername.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomername);
                }
                else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular) && txtCustomerCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                else if (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                }
                else if (txtDocumentNoFrom.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNoFrom);
                }
                else if (txtDocumentNoTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNoTo);
                }
                else if (dtpDocumentDateFrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDateFrom);
                }
                else if (dtpDocumentDateTo.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDateTo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == txtIssuingSalesmanCode || sender == imgbtnIssuingSalesman)
            {
                if (txtIssuingSalesmanCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIssuingSalesmanCode);
                }
                else if (txtReceivingSalesman.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingSalesman);
                }
                else if (cmbCustomerType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
                }
                else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time) && txtCustomername.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomername);
                }
                else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular) && txtCustomerCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                else if (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                }
                else if (txtDocumentNoFrom.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNoFrom);
                }
                else if (txtDocumentNoTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNoTo);
                }
                else if (dtpDocumentDateFrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDateFrom);
                }
                else if (dtpDocumentDateTo.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDateTo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == txtReceivingSalesman || sender == imgbtnReceivingSalesman)
            {
                if (txtReceivingSalesman.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingSalesman);
                }
                else if (cmbCustomerType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
                }
                else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time) && txtCustomername.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomername);
                }
                else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular) && txtCustomerCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                else if (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                }
                else if (txtDocumentNoFrom.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNoFrom);
                }
                else if (txtDocumentNoTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNoTo);
                }
                else if (dtpDocumentDateFrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDateFrom);
                }
                else if (dtpDocumentDateTo.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDateTo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == cmbCustomerType)
            {
                if (cmbCustomerType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
                }
                else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time) && txtCustomername.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomername);
                }
                else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular) && txtCustomerCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                else if (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                }
                else if (txtDocumentNoFrom.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNoFrom);
                }
                else if (txtDocumentNoTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNoTo);
                }
                else if (dtpDocumentDateFrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDateFrom);
                }
                else if (dtpDocumentDateTo.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDateTo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == txtCustomerCode || sender == imgbtnCustomer)
            {
                if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular) && txtCustomerCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                else if (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                }
                else if (txtDocumentNoFrom.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNoFrom);
                }
                else if (txtDocumentNoTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNoTo);
                }
                else if (dtpDocumentDateFrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDateFrom);
                }
                else if (dtpDocumentDateTo.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDateTo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == cmbRefDocType)
            {
                if (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                }
                else if (txtDocumentNoFrom.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNoFrom);
                }
                else if (txtDocumentNoTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNoTo);
                }
                else if (dtpDocumentDateFrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDateFrom);
                }
                else if (dtpDocumentDateTo.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDateTo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == txtDocumentNoFrom)
            {
                if (txtDocumentNoFrom.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNoFrom);
                }
                else if (txtDocumentNoTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNoTo);
                }
                else if (dtpDocumentDateFrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDateFrom);
                }
                else if (dtpDocumentDateTo.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDateTo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == txtDocumentNoTo)
            {
                if (txtDocumentNoTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNoTo);
                }
                else if (dtpDocumentDateFrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDateFrom);
                }
                else if (dtpDocumentDateTo.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDateTo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }

            else if (sender == dtpDocumentDateFrom)
            {
                if (dtpDocumentDateFrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDateFrom);
                }
                else if (dtpDocumentDateTo.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDateTo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == dtpDocumentDateTo)
            {
                if (dtpDocumentDateTo.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDateTo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
        }



        #region  Grid Related Code..

        protected void grdInvoiceInformation_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                if (Session["RM_ACC_TBlanceBillTransfer_Details"] != null)
                {
                    foreach (DataRow row in (Session["RM_ACC_TBlanceBillTransfer_Details"] as DataSet).Tables[0].Rows)
                    {
                        row[pconst_grdInvoiceInformation_Select] = true;
                    }
                }
                foreach (GridDataItem dataItem in grdInvoiceInformation.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                    dataItem.Selected = true;
                }
                //ViewState["BalanceBillTransferDetail_Edit_Row"] = true;
            }
            else
            {
                if (Session["RM_ACC_TBlanceBillTransfer_Details"] != null)
                {
                    foreach (DataRow row in (Session["RM_ACC_TBlanceBillTransfer_Details"] as DataSet).Tables[0].Rows)
                    {
                        row[pconst_grdInvoiceInformation_Select] = false;
                    }
                }

                foreach (GridDataItem dataItem in grdInvoiceInformation.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    dataItem.Selected = false;

                }
                //ViewState["BalanceBillTransferDetail_Edit_Row"] = true;
            }
        }

        protected void grdInvoiceInformation_ToggleRowSelection(object sender, EventArgs e)
        {
            if (grdInvoiceInformation.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex].Edit == true)
            {
                //  ViewState["CreditDocumentTypeID"] = (grdInvoiceInformation.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdDocumentInformation_CreditDocumentTypeID].Controls[0] as RadNumericTextBox).Text;
            }
            else
            {
                // ViewState["CreditDocumentTypeID"] = grdInvoiceInformation.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdDocumentInformation_CreditDocumentTypeID].Text;
            }

            //ViewState["CreditTermDetail_Edit_Row"] = true;
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }

        private void SetSelectColumnForAttributes()
        {
            //for  Attributes//
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = Session["RM_ACC_TBlanceBillTransfer_Details"] as DataSet;
            for (int i = 0; i < grdInvoiceInformation.Items.Count; i++)
            {
                (grdInvoiceInformation.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceInformation_Select]);
            }
        }

        protected void grdInvoiceInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["BalanceBillTransferDetail_Edit_Row"]) == true)
            {
                for (int i = 0; i < grdInvoiceInformation.Items.Count; i++)
                {
                    grdInvoiceInformation.Items[i].Edit = true;
                }
                grdInvoiceInformation.Rebind();
                //SetSelectColumnForAttributes();
                ViewState["BalanceBillTransferDetail_Edit_Row"] = false;
            }

            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces,Session, false, null, grdInvoiceInformation,
           pconst_grdInvoiceInformation_InvoiceDate,
           pconst_grdInvoiceInformation_InvoiceValue,
           pconst_grdInvoiceInformation_BalanceAmountInLocal,
           pconst_grdInvoiceInformation_FromEmpCommissionPercentage,
           pconst_grdInvoiceInformation_CreationDate,
           pconst_grdInvoiceInformation_ModificationDate);
        }

        protected void grdInvoiceInformation_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            Update_Into_Detail_DataSet();
            ViewState["BalanceBillTransferDetail_Edit_Row"] = true;
            grdInvoiceInformation.Rebind();
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdInvoiceInformation);
        }


        protected void grdInvoiceInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                BL_Common.Grid_Common_Function.Set_Numeric_Fields_Attribute_For_Arabic_Conversion(Session, false, (e.Item as GridEditableItem), grdInvoiceInformation, pconst_grdInvoiceInformation_FromEmpCommissionPercentage);
                //    (item[pconst_grdDocumentInformation_SingleTransactionAmount].Controls[0] as RadNumericTextBox).MinValue = 0;
                //    (item[pconst_grdDocumentInformation_SingleTransactionAmount].Controls[0] as RadNumericTextBox).MaxValue = 922337203685477.3000;
                //    (item[pconst_grdDocumentInformation_SingleTransactionAmount].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 4;
                //    (item[pconst_grdDocumentInformation_SingleTransactionAmount].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = false;
                //    (item[pconst_grdDocumentInformation_SingleTransactionAmount].Controls[0] as RadNumericTextBox).NumberFormat.KeepNotRoundedValue = true;
                //    (item[pconst_grdDocumentInformation_SingleTransactionAmount].Controls[0] as RadNumericTextBox).NumberFormat.KeepTrailingZerosOnFocus = true;
                //    (item[pconst_grdDocumentInformation_SingleTransactionAmount].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
                //    (item[pconst_grdDocumentInformation_SingleTransactionAmount].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;
            }
        }

        protected void grdInvoiceInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdInvoiceInformation, e, BL_Common.Common.Enum_SoftwareComponent.Account);
                BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdInvoiceInformation, e);

                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, true, pconst_grdInvoiceInformation_FromEmpCommissionPercentage, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);

                if (Convert.ToBoolean((item[pconst_grdInvoiceInformation_IsTrustedCustomer].Controls[0] as CheckBox).Checked) == false
                    && Convert.ToInt16((item[pconst_grdInvoiceInformation_RefDocSoftwareSubComponentID].Controls[0] as RadNumericTextBox).Text) != Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Credit_Note)
                    && Convert.ToInt16((item[pconst_grdInvoiceInformation_RefDocSoftwareSubComponentID].Controls[0] as RadNumericTextBox).Text) != Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt)
                    && Convert.ToInt16((item[pconst_grdInvoiceInformation_RefDocSoftwareSubComponentID].Controls[0] as RadNumericTextBox).Text) != Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningBalanceDocument))
                {
                    //(item[pconst_grdInvoiceInformation_FromEmpCommissionPercentage].Controls[0] as TextBox).NumberFormat.DecimalDigits = 2;
                    //(item[pconst_grdInvoiceInformation_FromEmpCommissionPercentage].Controls[0] as TextBox).MinValue = 0;
                    //(item[pconst_grdInvoiceInformation_FromEmpCommissionPercentage].Controls[0] as TextBox).MaxValue = 100;
                    //(item[pconst_grdInvoiceInformation_FromEmpCommissionPercentage].Controls[0] as TextBox).IncrementSettings.InterceptArrowKeys = false;
                    //(item[pconst_grdInvoiceInformation_FromEmpCommissionPercentage].Controls[0] as TextBox).IncrementSettings.InterceptMouseWheel = false;
                    //(item[pconst_grdInvoiceInformation_FromEmpCommissionPercentage].Controls[0] as TextBox).ReadOnly = false;

                }
                else
                {
                    (item[pconst_grdInvoiceInformation_FromEmpCommissionPercentage].Controls[0] as TextBox).ReadOnly = true;

                }


                (item[pconst_grdInvoiceInformation_InvoiceValue].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdInvoiceInformation_InvoiceValue].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdInvoiceInformation_BalanceAmountInLocal].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdInvoiceInformation_BalanceAmountInLocal].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdInvoiceInformation_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdInvoiceInformation_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;


                //(item[pconst_grdInvoiceInformation_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdInvoiceInformation_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

               // (item[pconst_grdInvoiceInformation_ModificationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdInvoiceInformation_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
               // (item[pconst_grdInvoiceInformation_InvoiceDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdInvoiceInformation_InvoiceDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //if ((item[pconst_grdInvoiceInformation_InvoiceDate].Controls[0] as TextBox).Text != "")
                //{
                //    (item[pconst_grdInvoiceInformation_InvoiceDate].Controls[0] as TextBox).Text = Convert.ToDateTime((item[pconst_grdInvoiceInformation_InvoiceDate].Controls[0] as TextBox).Text).ToShortDateString();
                //}


                //BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces,Session, false, item, grdInvoiceInformation,
                //   pconst_grdInvoiceInformation_InvoiceDate,
                //   pconst_grdInvoiceInformation_InvoiceValue,
                //   pconst_grdInvoiceInformation_BalanceAmountInLocal,
                //   pconst_grdInvoiceInformation_FromEmpCommissionPercentage,
                //   pconst_grdInvoiceInformation_CreationDate,
                //   pconst_grdInvoiceInformation_ModificationDate);



                //    (item[pconst_grdDocumentInformation_SingleTransactionAmount].Controls[0] as RadNumericTextBox).MinValue = 0;
                //    (item[pconst_grdDocumentInformation_SingleTransactionAmount].Controls[0] as RadNumericTextBox).MaxValue = 922337203685477.3000;
                //    (item[pconst_grdDocumentInformation_SingleTransactionAmount].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 4;
                //    (item[pconst_grdDocumentInformation_SingleTransactionAmount].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = false;
                //    (item[pconst_grdDocumentInformation_SingleTransactionAmount].Controls[0] as RadNumericTextBox).NumberFormat.KeepNotRoundedValue = true;
                //    (item[pconst_grdDocumentInformation_SingleTransactionAmount].Controls[0] as RadNumericTextBox).NumberFormat.KeepTrailingZerosOnFocus = true;
                //    (item[pconst_grdDocumentInformation_SingleTransactionAmount].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
                //    (item[pconst_grdDocumentInformation_SingleTransactionAmount].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;
            }
        }

        protected void grdInvoiceInformation_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdInvoiceInformation.DataSource = (Session["RM_ACC_TBlanceBillTransfer_Details"] as DataSet);
            }
        }

        #endregion


        #region Insert_Record

        private int Insert_Record(bool varFromAuthorized, out string varBillTransferNumber)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            objWS_Account = new WS_DentaSoft.WS_Account();

            int varBillTransferID = 0;
            int varBillTransferReferenceID = 0;
            int varError_Number = 0;
            varBillTransferNumber = "";

            try
            {

                varError_Number = objWS_Account.RM_ACC_TBalanceBillTransfer_Insert(
                    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                    Convert.ToByte(cmbStatus.SelectedValue),
                    Convert.ToInt32(cmbNumberingType.SelectedValue),
                    txtBillTransferNumber.Text,
                    Convert.ToDateTime(dtpTransferDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpTransferDate.SelectedDate.ToString()))),
                    txtReferenceEntryNumber.Text, Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString()))),
                    Convert.ToInt32(hdfIssuingSalesmanID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfIssuingSalesmanID.Value),
                    Convert.ToInt32(hdfReceivingSalesmanID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingSalesmanID.Value),
                    txtRemark.Text,
                    Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]),
                    out varBillTransferNumber, out varBillTransferID, out varBillTransferReferenceID,
                    (Session["RM_ACC_TBlanceBillTransfer_Details"] as DataSet),
                    ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TBalanceBillTransfer)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TBalanceBillTransfer)] as DataSet).Copy()),
                    varFromAuthorized);

                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    ViewState["FromAuthorized"] = varFromAuthorized;
                    ViewState["BillTransferNumber"] = varBillTransferNumber;
                    BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Additional_Info]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                    ViewState["ConfirmationPostBack_Save"] = true;
                }
                else
                {
                    if (varFromAuthorized == false)
                    {
                        if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBillTransferNumber);
                        }
                        //else if (varError_Number == BL_Common.Common.Const_Primary_Key_Violation)
                        //{
                        //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PrimaryKeyContraintFail]["Description"].ToString());
                        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBillTransferNumber);
                        //}
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                
                   varError_Number = -1;
                   ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
            }
            finally
            {
                objWS_Account = null;
            }
            return varError_Number;
        }

        #endregion

        #region Update_Record

        private int Update_Record(bool varFromAuthorized)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            objWS_Account = new WS_DentaSoft.WS_Account();
            int varError_Number = 0;
            DataSet Sql_MyDataSet = new DataSet();
            Sql_MyDataSet = (Session["SD_TPackSlip_DataSet"] as DataSet);

            try
            {
                varError_Number = objWS_Account.RM_ACC_TBalanceBillTransfer_Update(
                    Convert.ToInt32(ViewState["BalanceBillTransferID"].ToString()),
                    Convert.ToInt32(ViewState["ReferenceID"].ToString()),
                    txtBillTransferNumber.Text,
                    Convert.ToDateTime(dtpTransferDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpTransferDate.SelectedDate.ToString()))),
                    txtReferenceEntryNumber.Text, Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString()))),
                    Convert.ToInt32(hdfIssuingSalesmanID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfIssuingSalesmanID.Value),
                    Convert.ToInt32(hdfReceivingSalesmanID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingSalesmanID.Value),
                    txtRemark.Text,
                    Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]),
                    Convert.ToBoolean(ViewState["UpdateReferenceData"]),
                    (Session["RM_ACC_TBlanceBillTransfer_Details"] as DataSet),
                     ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TBalanceBillTransfer)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TBalanceBillTransfer)] as DataSet).Copy()),
                    varFromAuthorized);

                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    if (Update_Into_DataSet())
                    {
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();
                        Session[BL_Common.Common.Const_ItemAttribute_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip)] = null;
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();

                    }
                    //$$$ If update into dataset is not sucessful
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                    }
                }
                else
                {
                    if (varFromAuthorized == false)
                    {
                        if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBillTransferNumber);
                        }
                        //else if (varError_Number == BL_Common.Common.Const_Primary_Key_Violation)
                        //{
                        //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PrimaryKeyContraintFail]["Description"].ToString());
                        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPackSlipNumber);
                        //}
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                        }
                    }
                }
            }
            catch(Exception ex)
            {
                varError_Number = -1;
                ajxmngr.Alert(ex.Message);
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
            }
            finally
            {
                objWS_Account = null;
            }
            return varError_Number;
        }

        #endregion

        #region Cancel_Record

        protected void Cancel_Record()
        {
            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip, Convert.ToInt32(ViewState["PackSlipID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["PackSlipID"]), Convert.ToInt32(ViewState["PackSlipReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["PackSlipReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), 0, false, 0, null, null) == 0)
            {
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                if (Update_Into_DataSet() == true)
                {
                    Set_Control_Value_From_DataSet();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelSuccessful]["Description"].ToString();
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                }
            }
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelFail]["Description"].ToString());
            }
            Set_Operation_Button();
        }

        #endregion

        #region Operation Button

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                objWS_Account = new WS_DentaSoft.WS_Account();

                if (Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        string varBillTransferNumber;
                        int varError_Number = 0;

                        try
                        {
                            switch (Convert.ToByte(cmbStatus.SelectedValue))
                            {
                                case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                                    {
                                        if ((bool)ViewState["ScreenInEditMode"] == true)
                                        {
                                            varError_Number = Update_Record(false);
                                            if (varError_Number == 0)
                                            {
                                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                            }
                                            else
                                            {
                                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBillTransferNumber);
                                            }
                                            // Set_Focus_Page_Load();
                                        }
                                        else
                                        {
                                            varError_Number = Insert_Record(false, out varBillTransferNumber);
                                        }
                                    }
                                    break;
                                case (byte)BL_Common.Common.Enum_Common_Status.Authorize:
                                    {
                                        Update_Record(true);
                                        if (varError_Number == 0)
                                        {
                                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedSuccessfully]["Description"].ToString();
                                        }
                                        else
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedFailed]["Description"].ToString());
                                        }
                                    }
                                    break;
                                case (byte)BL_Common.Common.Enum_Common_Status.Canceled:
                                    {
                                        Cancel_Record();
                                    }
                                    break;

                            }
                        }
                        catch (Exception ex)
                        {
                            if ((bool)ViewState["ScreenInEditMode"] == true)
                            {
                                ajxmngr.Alert(ex.Message);
                                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                            }
                            else
                            {
                                ajxmngr.Alert(ex.Message);
                                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                            }
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                        }
                        finally
                        {
                            objWS_Account = null;
                        }
                    }
                }
            }
        }

        protected void btnSaveAndAuthorize_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        int varError_Number = 0;
                        string varBillTransferNumber = "";
                        try
                        {
                            switch (Convert.ToByte(cmbStatus.SelectedValue))
                            {
                                case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                                    if ((bool)ViewState["ScreenInEditMode"] == true)
                                    {
                                        varError_Number = Update_Record(true);
                                        if (varError_Number == 0)
                                        {
                                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Sucessful]["Description"].ToString();
                                        }
                                        else
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Fail]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBillTransferNumber);
                                        }
                                    }
                                    else
                                    {
                                        varError_Number = Insert_Record(true, out varBillTransferNumber);
                                        if (varError_Number == 0)
                                        {
                                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + varBillTransferNumber;
                                        }
                                        else
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Fail]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBillTransferNumber);
                                        }
                                    }
                                    break;

                            }
                        }
                        catch (Exception ex)
                        {
                            ajxmngr.Alert(ex.Message);
                            // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendmentFail]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSaveAndAuthorize);
                        }
                        finally
                        {
                            objWS_Account = null;
                        }
                    }
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();

            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {

                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_Account.RM_ACC_TBalanceBillTransfer_Search(Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType), Convert.ToInt32(hdfBillTransferNumber.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBillTransferNumber.Value), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Const_Zero_Value_In_String_DataType), Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType), txtBillTransferNumber.Text, objLogin_Information.NullDate, "", objLogin_Information.NullDate, Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType), Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType), "", out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {

                    SearchResult = objWS_Account.RM_ACC_TBalanceBillTransfer_Search(
                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                        Convert.ToInt32(hdfBillTransferNumber.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBillTransferNumber.Value),
                        objLogin_Information.LoginReferenceID,
                        Convert.ToByte(cmbStatus.SelectedValue),
                        Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue),
                        txtBillTransferNumber.Text,
                        Convert.ToDateTime(dtpTransferDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpTransferDate.SelectedDate.ToString()))),
                        txtReferenceEntryNumber.Text,
                        Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString()))),
                        Convert.ToInt32(hdfIssuingSalesmanID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfIssuingSalesmanID.Value),
                        Convert.ToInt32(hdfReceivingSalesmanID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingSalesmanID.Value),
                        txtRemark.Text,
                        out Sql_MyDataSet, out SQL_MyDataAdapter);
                }

                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["RM_ACC_TBlanceBillTransfer_DataSet"] = Sql_MyDataSet;
                    Session["RM_ACC_TBlanceBillTransfer_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_BalanceBillTransfer].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBillTransferNumber);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSearch);
            }
            finally
            {
                objWS_Account = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            //if (Convert.ToBoolean(ViewState["Delete_Confirmation"]) == false)
            //{
            //    BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteConfirmation]["Description"].ToString(), btnDelete.ID, hdfSoftwareSubComponentID.ID);
            //    ViewState["Delete_Confirmation"] = true;
            //    return;
            //}
            //if (Convert.ToBoolean(ViewState["Delete_Confirmation"]) == true)
            //{
            //    ViewState["Delete_Confirmation"] = false;
            //    if ((hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1] == "" ? false : Convert.ToBoolean(hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1])) == false)
            //    {
            //        hdfSoftwareSubComponentID.Value = "";
            //        return;
            //    }
            //    hdfSoftwareSubComponentID.Value = "";
            //    objWS_Account = new WS_MetaCube.WS_Account();
            //    int varError_Number = 0;

            //    DataSet Sql_MyDataSet = new DataSet();

            //    try
            //    {
            //        Sql_MyDataSet = (Session["RM_ACC_TBlanceBillTransfer_DataSet"] as DataSet);
            //        int varTotalCount = (Session["RM_ACC_TBlanceBillTransfer_DataSet"] as DataSet).Tables[pconstDataSet_Table_BalanceBillTransfer].Rows.Count;
            //        int varDeletedBalanceBillTransferID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_BalanceBillTransfer].Rows[(int)ViewState["DataSet_RowCounter"]]["PackSlipID"]);
            //        int varDeletedReferenceID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_BalanceBillTransfer].Rows[(int)ViewState["DataSet_RowCounter"]]["ReferenceID"]);


            //        if (Delete_From_DataSet(Sql_MyDataSet))
            //        {
            //            varError_Number = objWS_Account.RM_ACC_TBalanceBillTransfer_Delete(varDeletedBalanceBillTransferID, varDeletedReferenceID);

            //            if (varError_Number == 0)
            //            {
            //                Sql_MyDataSet.AcceptChanges();
            //                Session["RM_ACC_TBlanceBillTransfer_DataSet"] = Sql_MyDataSet;

            //                if ((varTotalCount == 1) && ((int)ViewState["DataSet_RowCounter"] == BL_Common.Common.Const_On_First_Record))
            //                {
            //                    Clear_Page_Control();
            //                    Set_Operation_Button();
            //                }
            //                else
            //                {
            //                    if (varTotalCount == ((int)ViewState["DataSet_RowCounter"] + 1))
            //                    {
            //                        ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
            //                    }
            //                    Set_Control_Value_From_DataSet();
            //                    Set_Navigate_Button();
            //                }
            //                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
            //            }
            //            else
            //            {
            //                if (varError_Number == BL_Common.Common.Const_Foreign_Key_Violation)
            //                {
            //                    Sql_MyDataSet.RejectChanges();
            //                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString());
            //                }
            //                else
            //                {
            //                    Sql_MyDataSet.RejectChanges();
            //                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
            //                }
            //            }
            //        }
            //        else
            //        {
            //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
            //        }
            //    }
            //    catch
            //    {
            //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
            //    }
            //    finally
            //    {
            //        objWS_Account = null;
            //        Sql_MyDataSet = null;
            //    }
            //}
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            {
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["RM_ACC_TBlanceBillTransfer_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);


                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_BalanceBillTransfer].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["RM_ACC_TBlanceBillTransfer_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_BalanceBillTransfer].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();

                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();
                    }
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    }
                }
                else
                {
                    Clear_Page_Control(true);
                    Set_Operation_Button();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnRefresh);
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();
            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_sd_TBalance_Bill_Transfer.rpt"));
            if (objWS_Report.Balance_Bill_Transfer(Session, this, myReportDocument, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TBalanceBillTransfer, Convert.ToInt32(ViewState["BalanceBillTransferID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["BalanceBillTransferID"]), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"])) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                return;
            }

        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
                Set_Operation_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
            }
        }

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //if (grdInvoiceInformation.Items.Count != 0)
            //{
            //    BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
            //    ViewState["ConfirmationPostBack_getdetail"] = true;
            //    return;
            //}
            try
            {
                //if (cmbRefDocType.SelectedValue == "" || cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                //{
                //    ajxmngr.Alert((Session["RM_ACC_TBlanceBillTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                //}

                //else 
                if (Convert.ToInt32(hdfIssuingSalesmanID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfIssuingSalesmanID.Value) != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
                {
                    Set_Grid_Value_From_DataSet(0, objLogin_Information.LoginReferenceID, (byte)BL_Common.Common.Enum_SituationID.One, false);

                }
                else
                {
                    ajxmngr.Alert((Session["RM_ACC_TBlanceBillTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIssuingSalesmanCode);
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
            }
        }

        #endregion

        #region Navigation Button

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);

                Set_Control_Value_From_DataSet();
                Set_Operation_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //  ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnPrevious);
            }
        }

        protected void lnkbtnNext_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] + 1);
                Set_Control_Value_From_DataSet();
                Set_Operation_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnNext);
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            try
            {
                varMoveToRecordCounter = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRecord.Text)) - 1;


                if (((varMoveToRecordCounter + 1) <= (Session["RM_ACC_TBlanceBillTransfer_DataSet"] as DataSet).Tables[pconstDataSet_Table_BalanceBillTransfer].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRecord.Text)) - 1;
                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveDesiredRecord]["Description"].ToString();
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TotalCountExceed]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRecord);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnGo);
            }
        }

        #endregion

        # region imgbtn Click

        protected void imgbtnOrganizationUnit_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }

        protected void imgbtnOrgunit_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrgunit_TextChanged(sender, e);
        }

        protected void imgbtnIssuingSalesman_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtIssuingSalesmanCode_TextChanged(sender, e);
        }

        protected void imgbtnReceivingSalesman_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtReceivingSalesman_TextChanged(sender, e);
        }

        protected void imgbtnCustomer_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerCode_TextChanged(sender, e);
        }

        protected void imgbtnsalesterritorycode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSalesTerritoryCode_TextChanged(sender, e);
        }

        protected void imgbtnCustomerName_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerName_TextChanged(sender, e);
        }

        protected void imgbtnDocumentFrom_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDocumentNoFrom_TextChanged(sender, e);
        }

        protected void imgbtnDocumentTo_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDocumentNoTo_TextChanged(sender, e);
        }

        protected void imgbtnBillTransferNumber_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TBalanceBillTransfer, txtBillTransferNumber.Text.Trim(), true, true, txtBillTransferNumber.ID, out My_DataRow);

            if (My_DataRow["ID"].ToString() != "")
            {
                hdfBillTransferNumber.Value = My_DataRow["ID"].ToString();
                txtBillTransferNumber.Text = My_DataRow["TransactionNumber"].ToString();
                if (My_DataRow["TransactionDate"].ToString() != "")
                {
                    dtpTransferDate.SelectedDate = Convert.ToDateTime(My_DataRow["TransactionDate"]);
                }
                else
                {
                    dtpTransferDate.SelectedDate = null;
                }

                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
            }
            else
            {
                // Set_Focus_To_Next_Control(txtInvoiceNumber);
            }
            ViewState["ImageButtonClicked"] = false;
        }


        # endregion

        # region textchange

        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            if ((grdInvoiceInformation.Items.Count != 0))
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_OrganizationUnit"] = true;
                return;
            }
            Search_OrganizationUnit();
        }

        protected void Search_OrganizationUnit()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), txtOrganizationUnitCode.Text, false, true, BL_Common.Common.Enum_SituationID.None);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtOrganizationUnitCode.Text.Trim());

            hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();
            hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();

            if (My_DataRow["ID"].ToString() != "")
            {

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TBalanceBillTransfer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);

                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    txtNumberingType.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    Set_Numbering_System_ViewState();
                    Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                }
                else
                {
                    txtNumberingType.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }

            }
            else
            {
                if (cmbNumberingType.Items.Count != 0)
                {
                    cmbNumberingType.Items.Clear();
                    txtNumberingType.Text = "";
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
            ViewState["OrganizationUnitID"] = hdfOrganizationUnitID.Value;
            ViewState["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;
            ViewState["OrganizationUnit"] = txtOrganizationUnit.Text;
            ViewState["OUCalendarStartingDate"] = hdfOUCalendarStartingDate.Value;

            ViewState["ImageButtonClicked"] = false;
        }

        protected void txtOrgunit_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator,(short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrgunit.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrgunit.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrgunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrgunitID.Value), txtOrgunit.Text, false, true, BL_Common.Common.Enum_SituationID.None);

            hdfOrgunitID.Value = My_DataRow["ID"].ToString();
            txtOrgunit.Text = My_DataRow["Code"].ToString();
            txtOrgunitDec.Text = My_DataRow["Description"].ToString();


            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesTerritoryCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrgunit);
            }

            ViewState["ImageButtonClicked"] = false;
        }

        protected void txtIssuingSalesmanCode_TextChanged(object sender, EventArgs e)
        {
            if ((grdInvoiceInformation.Items.Count != 0))
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_FromSalesman"] = true;
                return;
            }

            Search_FromSalesMan();
        }

        protected void Search_FromSalesMan()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Four, false, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, txtIssuingSalesmanCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtIssuingSalesmanCode.ID, out My_DataRow, objLogin_Information.LoginReferenceID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? Convert.ToString(objLogin_Information.LoginOrganizationUnitID) : hdfOrganizationUnitID.Value), objLogin_Information.LoginWarehouseID, Convert.ToInt32(hdfIssuingSalesmanID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfIssuingSalesmanID.Value), txtIssuingSalesmanCode.Text.Trim(), 0, Convert.ToInt32(hdfReceivingSalesmanID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingSalesmanID.Value), objLogin_Information.NullDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.Four));
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtIssuingSalesmanCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtIssuingSalesmanCode.ID, out My_DataRow);
            hdfIssuingSalesmanID.Value = My_DataRow["ID"].ToString();
            txtIssuingSalesmanCode.Text = My_DataRow["Code"].ToString();
            txtIssuingSalesman.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;

            ViewState["FromSalesManID"] = hdfIssuingSalesmanID.Value;
            ViewState["FromSalesManCode"] = txtIssuingSalesmanCode.Text;
            ViewState["FromSalesMan"] = txtIssuingSalesman.Text;

            Set_Focus_To_Next_Control(txtIssuingSalesmanCode);
        }

        protected void txtReceivingSalesman_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


            DataRow My_DataRow;
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Four, false, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, txtReceivingSalesman.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtReceivingSalesman.ID, out My_DataRow, objLogin_Information.LoginReferenceID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? Convert.ToString(objLogin_Information.LoginOrganizationUnitID) : hdfOrganizationUnitID.Value), objLogin_Information.LoginWarehouseID, Convert.ToInt32(hdfReceivingSalesmanID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingSalesmanID.Value), txtReceivingSalesman.Text.Trim(), 0, Convert.ToInt32(hdfIssuingSalesmanID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfIssuingSalesmanID.Value), objLogin_Information.NullDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.Four));
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtReceivingSalesman.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtReceivingSalesman.ID, out My_DataRow);
            hdfReceivingSalesmanID.Value = My_DataRow["ID"].ToString();
            txtReceivingSalesman.Text = My_DataRow["Code"].ToString();
            txtReceivingSalesmanDescription.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;

            Set_Focus_To_Next_Control(txtReceivingSalesman);
        }

        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;

            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, 0, 0, txtCustomerCode.Text.Trim(), 0, 0, 0, 0, false, true, BL_Common.Common.Enum_SituationID.None);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, txtCustomerCode.Text.Trim(), false, false, true, 0, 0, (byte)BL_Common.Common.Enum_Auto_sd_natureofbusiness.Trader_Sale);
            hdfCustomerID.Value = My_DataRow["ID"].ToString();
            txtCustomerCode.Text = My_DataRow["Code"].ToString();
            txtCustomerDescription.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;            


            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrgunit);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
        }

        //protected void txtCustomername_TextChanged(object sender, EventArgs e)
        //{
        //    DataRow My_DataRow;
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtCustomername.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomername.ID, out My_DataRow, objLogin_Information.LoginCompanyID, 0, 0, txtCustomername.Text.Trim(), 0, 0, 0, 0, true, true, BL_Common.Common.Enum_SituationID.Two);
        //    txtCustomername.Text = My_DataRow["CustomerName"].ToString();
        //    ViewState["CustomerName"] = txtCustomername.Text.ToString();
        //    ViewState["ImageButtonClicked"] = false;


        //}

        protected void txtCustomerName_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtCustomername.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomername.ID, out My_DataRow, objLogin_Information.LoginCompanyID, 0, 0, txtCustomername.Text.Trim(), 0, 0, 0, 0, true, true, BL_Common.Common.Enum_SituationID.Two);
            txtCustomername.Text = My_DataRow["CustomerName"].ToString();
            ViewState["CustomerName"] = txtCustomername.Text.ToString();
            ViewState["ImageButtonClicked"] = false;
            //if (txtCustomername.Text == "")
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTermCode);
            //}
            //else
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);

            //}
        }

        protected void txtSalesTerritoryCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesTerritory, txtSalesTerritoryCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSalesTerritoryCode.ID, out My_DataRow);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtIssuingSalesmanCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtIssuingSalesmanCode.ID, out My_DataRow);
            hdfSalesTerritoryID.Value = My_DataRow["ID"].ToString();
            txtSalesTerritoryCode.Text = My_DataRow["Code"].ToString();
            txtSalesTerritoryDescription.Text = My_DataRow["Description"].ToString();

            ViewState["ImageButtonClicked"] = false;


            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesTerritoryCode);
            }

        }

        protected void txtDocumentNoFrom_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;


            if (Convert.ToInt16(cmbRefDocType.SelectedValue) != Convert.ToInt16(BL_Common.Common.Const_Zero_Value_In_String_DataType))
            {
                //if (Convert.ToInt16(cmbRefDocType.SelectedValue) != Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RE_TContract))
                //{
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TBalanceBillTransfer, txtDocumentNoFrom.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDocumentNoFrom.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrgunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrgunitID.Value), Convert.ToInt32(hdfFromRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfFromRefDocID.Value), objLogin_Information.LoginReferenceID, BL_Common.Common.Enum_Common_Status.Authorize, txtDocumentNoFrom.Text.Trim(), Convert.ToInt16(cmbRefDocType.SelectedValue), Convert.ToInt32(hdfIssuingSalesmanID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfIssuingSalesmanID.Value), (byte)BL_Common.Common.Enum_SituationID.Two);
                //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtIssuingSalesmanCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtIssuingSalesmanCode.ID, out My_DataRow);
                hdfFromRefDocID.Value = My_DataRow["ID"].ToString();
                hdfFromRefDocReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                txtDocumentNoFrom.Text = My_DataRow["Transactionnumber"].ToString();
                if (My_DataRow["TransactionDate"].ToString() != "")
                {
                    dtpDocumentDateFrom.SelectedDate = Convert.ToDateTime(My_DataRow["TransactionDate"]);
                }
                else
                {
                    dtpDocumentDateFrom.SelectedDate = null;
                }

                if (My_DataRow["ID"].ToString() != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNoFrom);
                }
                //}   commented as --- now re_tcontract is also included in balance bill quick search...
                //else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RE_TContract))
                //{
                //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.RealEstate, (short)BL_Common.Common.Enum_SoftwareSubComponent.RE_TContract, txtDocumentNoFrom.Text.Trim(), true, true, txtDocumentNoFrom.ID, out My_DataRow, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtDocumentNoFrom.Text.Trim(), BL_Common.Common.Enum_SituationID.None);

                //    hdfFromRefDocID.Value = My_DataRow["ID"].ToString();
                //    hdfFromRefDocReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                //    txtDocumentNoFrom.Text = My_DataRow["Transactionnumber"].ToString();
                //    if (My_DataRow["TransactionDate"].ToString() != "")
                //    {
                //        dtpDocumentDateFrom.SelectedDate= Convert.ToDateTime(My_DataRow["TransactionDate"].ToString());
                //    }
                //    else
                //    {
                //        dtpDocumentDateFrom.SelectedDate = null;
                //    }

                //    if (My_DataRow["ID"].ToString() != "")
                //    {
                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                //    }
                //    else
                //    {
                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNoFrom);
                //    }

                //}

            }
            //else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice))
            //{
            //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice, txtDocumentNoFrom.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDocumentNoFrom.ID, out My_DataRow, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID,0,0, objLogin_Information.LoginReferenceID, BL_Common.Common.Enum_Common_Status.Authorize, txtDocumentNoFrom.Text.Trim(), 0,0,"", BL_Common.Common.Enum_SituationID.None);
            //    hdfFromRefDocID.Value = My_DataRow["ID"].ToString();
            //    hdfFromRefDocReferenceID.Value = My_DataRow["ReferenceID"].ToString();
            //    txtDocumentNoFrom.Text = My_DataRow["Transactionnumber"].ToString();
            //    if (My_DataRow["TransactionDate"].ToString() != "")
            //    {
            //        dtpDocumentDateFrom.SelectedDate= Convert.ToDateTime(My_DataRow["TransactionDate"].ToString());
            //    }
            //    else
            //    {
            //        dtpDocumentDateFrom.SelectedDate = null;
            //    }

            //    if (My_DataRow["ID"].ToString() != "")
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
            //    }
            //    else
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNoFrom);
            //    }

           // }
            else
            {
                ajxmngr.Alert((Session["RM_ACC_TBlanceBillTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
            }


            ViewState["ImageButtonClicked"] = false;

        }

        protected void txtDocumentNoTo_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            if (Convert.ToInt16(cmbRefDocType.SelectedValue) != Convert.ToInt16(BL_Common.Common.Const_Zero_Value_In_String_DataType))
            {
                if (Convert.ToInt16(cmbRefDocType.SelectedValue) != Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RE_TContract))
                {
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TBalanceBillTransfer, txtDocumentNoTo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDocumentNoTo.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrgunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrgunitID.Value), Convert.ToInt32(hdfToRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfToRefDocID.Value), objLogin_Information.LoginReferenceID, BL_Common.Common.Enum_Common_Status.Authorize, txtDocumentNoTo.Text.Trim(), Convert.ToInt16(cmbRefDocType.SelectedValue), Convert.ToInt32(hdfIssuingSalesmanID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfIssuingSalesmanID.Value), (byte)BL_Common.Common.Enum_SituationID.Two);

                    hdfToRefDocID.Value = My_DataRow["ID"].ToString();
                    hdfToRefDocReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                    txtDocumentNoTo.Text = My_DataRow["Transactionnumber"].ToString();
                    if (My_DataRow["TransactionDate"].ToString() != "")
                    {
                        dtpDocumentDateTo.SelectedDate = Convert.ToDateTime(My_DataRow["TransactionDate"]);
                    }
                    else
                    {
                        dtpDocumentDateTo.SelectedDate = null;
                    }

                    if (My_DataRow["ID"].ToString() != "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNoFrom);
                    }
                }
                else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RE_TContract))
                {
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.RealEstate, (short)BL_Common.Common.Enum_SoftwareSubComponent.RE_TContract, txtDocumentNoTo.Text.Trim(), true, true, txtDocumentNoTo.ID, out My_DataRow, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtDocumentNoTo.Text.Trim(), BL_Common.Common.Enum_SituationID.None);
                    hdfToRefDocID.Value = My_DataRow["ID"].ToString();
                    hdfToRefDocReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                    txtDocumentNoTo.Text = My_DataRow["Transactionnumber"].ToString();
                    if (My_DataRow["TransactionDate"].ToString() != "")
                    {
                        dtpDocumentDateTo.SelectedDate = Convert.ToDateTime(My_DataRow["TransactionDate"]);
                    }
                    else
                    {
                       dtpDocumentDateTo.SelectedDate = null;
                    }

                    if (My_DataRow["ID"].ToString() != "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNoTo);
                    }
                }


            }
            //else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice))
            //{
            //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice, txtDocumentNoFrom.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDocumentNoFrom.ID, out My_DataRow, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, 0, 0, BL_Common.Common.Enum_Common_Status.Authorize, txtDocumentNoFrom.Text.Trim(), 0, 0, "", BL_Common.Common.Enum_SituationID.None);
            //    hdfFromRefDocID.Value = My_DataRow["ID"].ToString();
            //    hdfFromRefDocReferenceID.Value = My_DataRow["ReferenceID"].ToString();
            //    txtDocumentNoFrom.Text = My_DataRow["Transactionnumber"].ToString();
            //    if (My_DataRow["TransactionDate"].ToString() != "")
            //    {
            //        dtpDocumentDateTo.SelectedDate= Convert.ToDateTime(My_DataRow["TransactionDate"].ToString());
            //    }
            //    else
            //    {
            //       dtpDocumentDateTo.SelectedDate = null;
            //    }
            //    if (My_DataRow["ID"].ToString() != "")
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
            //    }
            //    else
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNoFrom);
            //    }

            //}
            else
            {
                ajxmngr.Alert((Session["RM_ACC_TBlanceBillTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
            }

            ViewState["ImageButtonClicked"] = false;

        }

        # endregion

        #region Search_For_NumberingSystem
        protected void Search_For_NumberingSystem()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TBalanceBillTransfer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);

            if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                txtNumberingType.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                Set_Numbering_System_ViewState();
                Set_Focus_To_Next_Control(txtOrganizationUnitCode);
            }
            else
            {
                txtNumberingType.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }

        }
        #endregion


        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


            switch (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                //By Vikram
                #region ForNumberingSystem

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForNumberingSystem:
                    {
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbNumberingType.ID, false);

                        if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                        {
                            Search_For_NumberingSystem();
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                        }

                        if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TBalanceBillTransfer), (Session["RM_ACC_TBlanceBillTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        {
                            Set_Operation_Button();
                        }

                    }
                    break;

                #endregion

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                    {
                        BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TBalanceBillTransfer);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForConfirmationMessage:
                    {

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Save"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSave.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                txtBillTransferNumber.Text = ViewState["BillTransferNumber"].ToString();
                                ViewState["Search_From_TextChange"] = true;
                                btnSearch_Click(sender, e);
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["BillTransferNumber"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["BillTransferNumber"];
                                }
                            }
                            else
                            {
                                Clear_Page_Control(true);
                                Set_Operation_Button();
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["BillTransferNumber"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["BillTransferNumber"];
                                }
                            }
                            ViewState["BillTransferNumber"] = "";
                            ViewState["ConfirmationPostBack_Save"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_OrganizationUnit"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSave.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                ViewState["UpdateReferenceData"] = true;
                                Set_Grid_Value_From_DataSet(0, 0, (byte)BL_Common.Common.Enum_SituationID.None, true);
                                Search_OrganizationUnit();
                            }
                            else
                            {
                                hdfOrganizationUnitID.Value = Convert.ToString(ViewState["OrganizationUnitID"]);
                                txtOrganizationUnitCode.Text = Convert.ToString(ViewState["OrganizationUnitCode"]);
                                txtOrganizationUnit.Text = Convert.ToString(ViewState["OrganizationUnit"]);
                                hdfOUCalendarStartingDate.Value = Convert.ToString(ViewState["OUCalendarStartingDate"]);
                            }
                            ViewState["ConfirmationPostBack_OrganizationUnit"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_FromSalesman"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSave.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                ViewState["UpdateReferenceData"] = true;
                                Set_Grid_Value_From_DataSet(0, 0, (byte)BL_Common.Common.Enum_SituationID.None, true);
                                Search_FromSalesMan();
                            }
                            else
                            {
                                hdfIssuingSalesmanID.Value = Convert.ToString(ViewState["FromSalesManID"]);
                                txtIssuingSalesmanCode.Text = Convert.ToString(ViewState["FromSalesManCode"]);
                                txtIssuingSalesman.Text = Convert.ToString(ViewState["FromSalesMan"]);
                            }
                            ViewState["ConfirmationPostBack_FromSalesman"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                    }
                    break;

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);
                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            if (varSearchComponent.Length > 1)
                            {
                                switch (Convert.ToInt16(varSearchComponent[1]))
                                {
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser:
                                        {

                                            if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfOrganizationUnitID);
                                                varControlArrayList.Add(txtOrganizationUnitCode);
                                                varControlArrayList.Add(txtOrganizationUnit);
                                                varControlArrayList.Add(hdfOUCalendarStartingDate);

                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_20, varSearchComponent.Length);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (hdfOrganizationUnitID.Value != "")
                                                {

                                                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TBalanceBillTransfer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);


                                                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                    {
                                                        txtNumberingType.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                                        Set_Numbering_System_ViewState();
                                                        Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                                                    }
                                                    else
                                                    {
                                                        txtNumberingType.Text = "";
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                                                    }
                                                }
                                                else
                                                {
                                                    if (cmbNumberingType.Items.Count != 0)
                                                    {
                                                        cmbNumberingType.Items.Clear();
                                                        txtNumberingType.Text = "";
                                                    }
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                                                }
                                            }
                                            if (varSearchComponent[2].ToString() == txtOrgunit.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfOrgunitID);
                                                varControlArrayList.Add(txtOrgunit);
                                                varControlArrayList.Add(txtOrgunitDec);
                                                varControlArrayList.Add(null);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);

                                                if (hdfOrganizationUnitID.Value != "")
                                                {

                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                                                }
                                            }

                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:

                                        {
                                            if (varSearchComponent[2].ToString() == txtIssuingSalesmanCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfIssuingSalesmanID);
                                                varControlArrayList.Add(txtIssuingSalesmanCode);
                                                varControlArrayList.Add(txtIssuingSalesman);

                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                Set_Focus_To_Next_Control(txtIssuingSalesmanCode);

                                            }
                                            if (varSearchComponent[2].ToString() == txtReceivingSalesman.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfReceivingSalesmanID);
                                                varControlArrayList.Add(txtReceivingSalesman);
                                                varControlArrayList.Add(txtReceivingSalesmanDescription);

                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                Set_Focus_To_Next_Control(txtReceivingSalesman);
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch:
                                        {
                                            if (varSearchComponent[2].ToString() == txtCustomerCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfCustomerID);
                                                varControlArrayList.Add(txtCustomerCode);
                                                varControlArrayList.Add(txtCustomerDescription);

                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                                if (Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value) != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrgunit);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                                }
                                            }

                                            if (varSearchComponent[2].ToString() == txtCustomername.ID.ToString())
                                            {
                                                varControlArrayList.Add(txtCustomername);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                ViewState["CustomerName"] = txtCustomername.Text.ToString();

                                                if (txtCustomername.Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrgunit);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomername);
                                                }
                                            }
                                        }
                                        break;
                                    //case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice:
                                    //case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice:
                                    //    {
                                    //        if (varSearchComponent[2].ToString() == txtDocumentNoFrom.ID.ToString())
                                    //        {
                                    //            varControlArrayList.Add(hdfFromRefDocID);
                                    //            varControlArrayList.Add(hdfFromRefDocReferenceID);
                                    //            varControlArrayList.Add(txtDocumentNoFrom);
                                    //            varControlArrayList.Add(dtpDocumentDateFrom);


                                    //            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                    //            if (Convert.ToInt32(hdfFromRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfFromRefDocID.Value) != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
                                    //            {
                                    //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                                    //            }
                                    //            else
                                    //            {
                                    //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNoFrom);
                                    //            }
                                    //        }

                                    //        if (varSearchComponent[2].ToString() == txtDocumentNoTo.ID.ToString())
                                    //        {
                                    //            varControlArrayList.Add(hdfToRefDocID);
                                    //            varControlArrayList.Add(hdfToRefDocReferenceID);
                                    //            varControlArrayList.Add(txtDocumentNoTo);
                                    //            varControlArrayList.Add(dtpDocumentDateTo);


                                    //                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);


                                    //            if (Convert.ToInt32(hdfToRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfToRefDocID.Value) != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
                                    //            {
                                    //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                                    //            }
                                    //            else
                                    //            {
                                    //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNoTo);
                                    //            }
                                    //        }
                                    //    }
                                    //    break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TBalanceBillTransfer:
                                        {
                                            if (varSearchComponent[2].ToString() == txtBillTransferNumber.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfBillTransferNumber);
                                                varControlArrayList.Add(txtBillTransferNumber);
                                                varControlArrayList.Add(dtpTransferDate);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (hdfBillTransferNumber.Value != "")
                                                {
                                                    ViewState["Search_From_TextChange"] = true;
                                                    btnSearch_Click(sender, e);
                                                }
                                                else
                                                {
                                                    Set_Focus_To_Next_Control(txtBillTransferNumber);
                                                }
                                            }
                                            if (varSearchComponent[2].ToString() == txtDocumentNoFrom.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfFromRefDocID);
                                                varControlArrayList.Add(hdfFromRefDocReferenceID);
                                                varControlArrayList.Add(txtDocumentNoFrom);
                                                varControlArrayList.Add(dtpDocumentDateFrom);


                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                                if (Convert.ToInt32(hdfFromRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfFromRefDocID.Value) != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNoFrom);
                                                }
                                            }

                                            if (varSearchComponent[2].ToString() == txtDocumentNoTo.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfToRefDocID);
                                                varControlArrayList.Add(hdfToRefDocReferenceID);
                                                varControlArrayList.Add(txtDocumentNoTo);
                                                varControlArrayList.Add(dtpDocumentDateTo);

                                               //=======================================================================================================================
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                //=========================================================================================================

                                                if (Convert.ToInt32(hdfToRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfToRefDocID.Value) != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNoTo);
                                                }
                                            }

                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesTerritory:
                                        {
                                            if (varSearchComponent[2].ToString() == txtSalesTerritoryCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfSalesTerritoryID);
                                                varControlArrayList.Add(txtSalesTerritoryCode);
                                                varControlArrayList.Add(txtSalesTerritoryDescription);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (Convert.ToInt32(hdfSalesTerritoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesTerritoryID.Value) != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesTerritoryCode);
                                                }
                                            }

                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.RE_TContract:
                                        {
                                            if (varSearchComponent[2].ToString() == txtDocumentNoFrom.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfFromRefDocID);
                                                varControlArrayList.Add(hdfFromRefDocReferenceID);
                                                varControlArrayList.Add(txtDocumentNoFrom);
                                                varControlArrayList.Add(dtpDocumentDateFrom);
                                                varControlArrayList.Add(null);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);

                                                if (Convert.ToInt32(hdfFromRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfFromRefDocID.Value) != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNoFrom);
                                                }
                                            }
                                            if (varSearchComponent[2].ToString() == txtDocumentNoTo.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfToRefDocID);
                                                varControlArrayList.Add(hdfToRefDocReferenceID);
                                                varControlArrayList.Add(txtDocumentNoTo);
                                                varControlArrayList.Add(dtpDocumentDateTo);
                                                varControlArrayList.Add(null);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);

                                                if (Convert.ToInt32(hdfToRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfToRefDocID.Value) != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNoTo);
                                                }
                                            }
                                        }
                                        break;


                                }
                                Session[BL_Common.Common.Const_Search_Component_Session] = null;
                                hdfSoftwareSubComponentID.Value = "";
                            }
                        }
                    }
                    break;
            }
        }

        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        //>>


        protected void ValidateSelectedDate_TextChanged(object sender, EventArgs e)
        {
            try
            {
                System.DateTime varSelectedDate;
                if (System.DateTime.TryParse(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (sender as TextBox).Text), out varSelectedDate) == false)
                {
                    (sender as TextBox).Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                }
                else
                {
                    (sender as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(varSelectedDate).ToShortDateString());
                    //Set_Calendar_Property(sender, varSelectedDate);
                    Set_Focus_To_Next_Control((sender as TextBox));
                }
            }
            catch
            {
                (sender as TextBox).Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                throw;
            }
        }

        //protected void calTransferDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceTransferDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calTransferDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(dtpTransferDate);
        //}

        //protected void calEntryDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceEntryDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calEntryDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(dtpEntryDate);
        //}
        //protected void calDocumentDateFrom_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceDocumentDateFrom.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calDocumentDateFrom.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(dtpDocumentDateFrom);
        //}
        //protected void calDocumentDateTo_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceDocumentDateTo.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calDocumentDateTo.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(dtpDocumentDateTo);
        //}

        //private void Set_Calendar_Property(object sender, DateTime varDate)
        //{
        //    if ((sender as TextBox).ID == dtpTransferDate.ID)
        //    {
        //        calTransferDate.VisibleDate = varDate;
        //        calTransferDate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == dtpEntryDate.ID)
        //    {
        //        calEntryDate.VisibleDate = varDate;
        //        calEntryDate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == dtpDocumentDateFrom.ID)
        //    {
        //        calDocumentDateFrom.VisibleDate = varDate;
        //        calDocumentDateFrom.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == dtpDocumentDateTo.ID)
        //    {
        //        calDocumentDateTo.VisibleDate = varDate;
        //        calDocumentDateTo.SelectedDate = varDate;
        //    }

        //}


    }
}
