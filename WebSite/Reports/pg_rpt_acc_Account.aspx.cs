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
using CrystalDecisions.CrystalReports.Engine;
using System.IO;

namespace DentaSoft.Reports
{
    public partial class pg_rpt_acc_Account : System.Web.UI.Page
    {
        #region Varibles_Declaration

        //*** Changes required if module is different
        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;
        WS_MetaCube.WS_SalesDistribution objWS_SalesDistribution;
        //WS_DentaSoft.WS_Admin objWS_Admin;
        WS_DentaSoft.WS_Account objWS_Account;
        WS_DentaSoft.WS_Reports objWS_Report;
        WS_MetaCube.WS_Controlling objWS_Controlling;
        WS_DentaSoft.WS_Admin objWS_Admin;

        const byte pconstDataSet_Table_AccountSubGroup = 0;
        const byte pconstDataSet_Table_AccountSubGroup_Detail = 0;

        const byte pconstDataSet_Table_GeneralLedgerAccount = 0;
        const byte pconstDataSet_Table_GeneralLedgerAccount_Detail = 0;

        const byte pconstDataSet_Table_GeneralLedgerAccount_AccountTypeWise = 0;
        const byte pconstDataSet_Table_GeneralLedgerAccount_Detail_AccountTypeWise = 0;

        const byte pconstDataSet_Table_Customer = 0;
        const byte pconstDataSet_Table_Customer_Detail = 0;

        const byte pconstDataSet_Table_CostCenter = 0;
        const byte pconstDataSet_Table_CostCenter_Detail = 0;

        const byte pconstDataSet_Table_Supplier = 0;
        const byte pconstDataSet_Table_Supplier_Detail = 0;

        const byte pconstDataSet_Table_OU = 0;
        const byte pconstDataSet_Table_OU_Detail = 0;

        const string pconst_grdAccountSubGroupInformation_Select = "Select";
        const string pconst_grdAccountSubGroupInformation_AccountSubGroupID = "AccountGroupID";
        const string pconst_grdAccountSubGroupInformation_AccountSubGroupCode = "Code";
        const string pconst_grdAccountSubGroupInformation_AccountSubGroup = "Description";
        const string pconst_grdAccountSubGroupInformation_AccountSubGroup1 = "Description1";

        const int pconst_grdAccountSubGroupInformation_ColIndex_Select = 0;
        const int pconst_grdAccountSubGroupInformation_ColIndex_AccountSubGroupID = 1;
        const int pconst_grdAccountSubGroupInformation_ColIndex_AccountSubGroupCode = 2;
        const int pconst_grdAccountSubGroupInformation_ColIndex_AccountSubGroup = 3;
        const int pconst_grdAccountSubGroupInformation_ColIndex_AccountSubGroup1 = 4;

        const string pconst_grdGeneralLedgerAccountInformation_Select = "Select";
        const string pconst_grdGeneralLedgerAccountInformation_GeneralLedgerAccountID = "GeneralLedgerAccountID";
        const string pconst_grdGeneralLedgerAccountInformation_GeneralLedgerAccountCode = "Code";
        const string pconst_grdGeneralLedgerAccountInformation_GeneralLedgerAccount = "Description";
        const string pconst_grdGeneralLedgerAccountInformation_GeneralLedgerAccount1 = "Description1";

        const int pconst_grdGeneralLedgerAccountInformation_ColIndex_Select = 0;
        const int pconst_grdGeneralLedgerAccountInformation_ColIndex_GeneralLedgerAccountID = 1;
        const int pconst_grdGeneralLedgerAccountInformation_ColIndex_GeneralLedgerAccountCode = 2;
        const int pconst_grdGeneralLedgerAccountInformation_ColIndex_GeneralLedgerAccount = 3;
        const int pconst_grdGeneralLedgerAccountInformation_ColIndex_GeneralLedgerAccount1 = 4;

        const string pconst_grdGeneralLedgerAccountInformationAccountTypeWise_Select = "Select";
        const string pconst_grdGeneralLedgerAccountInformationAccountTypeWise_GeneralLedgerAccountID = "GeneralLedgerAccountID";
        const string pconst_grdGeneralLedgerAccountInformationAccountTypeWise_GeneralLedgerAccountCode = "Code";
        const string pconst_grdGeneralLedgerAccountInformationAccountTypeWise_GeneralLedgerAccount = "Description";
        const string pconst_grdGeneralLedgerAccountInformationAccountTypeWise_GeneralLedgerAccount1 = "Description1";

        const int pconst_grdGeneralLedgerAccountInformationAccountTypeWise_ColIndex_Select = 0;
        const int pconst_grdGeneralLedgerAccountInformationAccountTypeWise_ColIndex_GeneralLedgerAccountID = 1;
        const int pconst_grdGeneralLedgerAccountInformationAccountTypeWise_ColIndex_GeneralLedgerAccountCode = 2;
        const int pconst_grdGeneralLedgerAccountInformationAccountTypeWise_ColIndex_GeneralLedgerAccount = 3;
        const int pconst_grdGeneralLedgerAccountInformationAccountTypeWise_ColIndex_GeneralLedgerAccount1 = 4;


        const string pconst_grdCustomerInformation_Select = "Select";
        const string pconst_grdCustomerInformation_CustomerID = "CustomerID";
        const string pconst_grdCustomerInformation_CustomerCode = "Code";
        const string pconst_grdCustomerInformation_Customer = "Description";
        const string pconst_grdCustomerInformation_Customer1 = "Description1";

        const int pconst_grdCustomerInformation_ColIndex_Select = 0;
        const int pconst_grdCustomerInformation_ColIndex_CustomerID = 1;
        const int pconst_grdCustomerInformation_ColIndex_CustomerCode = 2;
        const int pconst_grdCustomerInformation_ColIndex_Customer = 3;
        const int pconst_grdCustomerInformation_ColIndex_Customer1 = 4;

        const string pconst_grdSupplierInformation_Select = "Select";
        const string pconst_grdSupplierInformation_SupplierID = "SupplierID";
        const string pconst_grdSupplierInformation_SupplierCode = "Code";
        const string pconst_grdSupplierInformation_Supplier = "Description";
        const string pconst_grdSupplierInformation_Supplier1 = "Description1";

        const int pconst_grdSupplierInformation_ColIndex_Select = 0;
        const int pconst_grdSupplierInformation_ColIndex_SupplierID = 1;
        const int pconst_grdSupplierInformation_ColIndex_SupplierCode = 2;
        const int pconst_grdSupplierInformation_ColIndex_Supplier = 3;
        const int pconst_grdSupplierInformation_ColIndex_Supplier1 = 4;

        const string pconst_grdCostCenterInformation_Select = "Select";
        const string pconst_grdCostCenterInformation_CostCenterID = "CostCenterID";
        const string pconst_grdCostCenterInformation_CostCenterCode = "Code";
        const string pconst_grdCostCenterInformation_CostCenter = "Description";
        const string pconst_grdCostCenterInformation_CostCenter1 = "Description1";

        const int pconst_grdCostCenterInformation_ColIndex_Select = 0;
        const int pconst_grdCostCenterInformation_ColIndex_CostCenterID = 1;
        const int pconst_grdCostCenterInformation_ColIndex_CostCenterCode = 2;
        const int pconst_grdCostCenterInformation_ColIndex_CostCenter = 3;
        const int pconst_grdCostCenterInformation_ColIndex_CostCenter1 = 4;

        const string pconst_grdOrganizationUnitInformation_Select = "Select";
        const string pconst_grdOrganizationUnitInformation_OrganizationUnitID = "OrganizationUnitID";
        const string pconst_grdOrganizationUnitInformation_OrganizationUnitCode = "Code";
        const string pconst_grdOrganizationUnitInformation_OrganizationUnit = "Description";
        const string pconst_grdOrganizationUnitInformation_OrganizationUnit1 = "Description1";

        const int pconst_grdOrganizationUnitInformation_ColIndex_Select = 0;
        const int pconst_grdOrganizationUnitInformation_ColIndex_OrganizationUnitID = 1;
        const int pconst_grdOrganizationUnitInformation_ColIndex_OrganizationUnitCode = 2;
        const int pconst_grdOrganizationUnitInformation_ColIndex_OrganizationUnit = 3;
        const int pconst_grdOrganizationUnitInformation_ColIndex_OrganizationUnit1 = 4;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                rqfvCurrency.ErrorMessage = (Session["RPT_RPT_ACC_Account_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString();
                rqfvReport.ErrorMessage = (Session["RPT_RPT_ACC_Account_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvReportType.ErrorMessage = (Session["RPT_RPT_ACC_Account_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvGeneralLedgerAccount.ErrorMessage = (Session["RPT_RPT_ACC_Account_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvGLAccount.ErrorMessage = (Session["RPT_RPT_ACC_Account_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvAccountSubGroup.ErrorMessage = (Session["RPT_RPT_ACC_Account_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                //cvFromToDate.ErrorMessage = (Session["RPT_RPT_ACC_Account_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                rqfvSelectionTypeAccountSubGroup.ErrorMessage = (Session["RPT_RPT_ACC_Account_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                rqfvSelectionTypeGeneralLedgerAccount.ErrorMessage = (Session["RPT_RPT_ACC_Account_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                rqfvChequeStatus.ErrorMessage = (Session["RPT_RPT_ACC_Account_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                rqfvChartOfAccount.ErrorMessage = (Session["RPT_RPT_ACC_Account_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString();
                rqfvSelectLevel.ErrorMessage = (Session["RPT_RPT_ACC_Account_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString();
                rqfvGeneralLedgerAccountWithoutGrid.ErrorMessage = (Session["RPT_RPT_ACC_Account_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvCustomer.ErrorMessage = (Session["RPT_RPT_ACC_Account_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString();
                rqfvSupplier.ErrorMessage = (Session["RPT_RPT_ACC_Account_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString();
                rqfvAccountGroupCode.ErrorMessage = (Session["RPT_RPT_ACC_Account_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString();
                rqfvCostCenterWithSelection.ErrorMessage = (Session["RPT_RPT_ACC_Account_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString();
                rqfvOrganizationunit.ErrorMessage = (Session["RPT_RPT_ACC_Account_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString();
                rqfvYearsRecord.ErrorMessage = (Session["RPT_RPT_ACC_Account_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString();
                //rqfvParentCostCenterCode.ErrorMessage = (Session["RPT_RPT_ACC_Account_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            try
            {
                //if ((pnlChartOfAccount.Visible == true) && (pnlCompanyInformation.Visible == true))
                //{
                //    if ((hdfChartOfAccountID.Value == "") && (hdfCompanyID.Value == ""))
                //    {
                //        ajxmngr.Alert((Session["RPT_RPT_ACC_Account_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtChartOfAccountCode);
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }
                //}
                if (pnlDuration.Visible)
                {
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


                    if ((dtpStartingDate.SelectedDate == null) || (dtpEndingDate.SelectedDate == null))
                    {
                        ajxmngr.Alert((Session["RPT_RPT_ACC_Account_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                        if (dtpStartingDate.SelectedDate == null)
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEndingDate);
                        }
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    else if ((dtpStartingDate.SelectedDate == null) && (dtpEndingDate.SelectedDate == null))
                    {
                        ajxmngr.Alert((Session["RPT_RPT_ACC_Account_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (dtpStartingDate.SelectedDate != null && dtpEndingDate.SelectedDate != null)
                    {
                        if (Convert.ToDateTime(dtpStartingDate.SelectedDate).Date > Convert.ToDateTime(dtpEndingDate.SelectedDate).Date)
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEndingDate);
                            ajxmngr.Alert((Session["RPT_RPT_ACC_Account_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                    }


                    //if (dtpStartingDate.SelectedDate != null)
                    //{
                    //    if (Convert.ToDateTime(dtpStartingDate.SelectedDate).Date < objLogin_Information.LoginFinYearStartingDate.Date || Convert.ToDateTime(dtpStartingDate.SelectedDate).Date > objLogin_Information.LoginFinYearEndingDate.Date)
                    //    {
                    //        //ajxmngr.Alert(lblCust.Text + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_FinacialYearDateViolation]["Description"].ToString());
                    //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Custom_Range_From_Date_FinacialYearDateViolation]["Description"].ToString());
                    //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
                    //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //    }
                    //}
                    //if (dtpEndingDate.SelectedDate != null)
                    //{
                    //    if (Convert.ToDateTime(dtpEndingDate.SelectedDate).Date < objLogin_Information.LoginFinYearStartingDate.Date || Convert.ToDateTime(dtpEndingDate.SelectedDate).Date > objLogin_Information.LoginFinYearEndingDate.Date)
                    //    {
                    //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Custom_Range_To_Date_FinacialYearDateViolation]["Description"].ToString());
                    //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEndingDate);
                    //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //    }
                    //}

                    //if (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpStartingDate.SelectedDate)).Date < Convert.ToDateTime(dtpEndingDate.SelectedDate).Date)
                    //{

                    //}
                }
                if (pnlAccountSubGroupInformation.Visible == true)
                {
                    if (Convert.ToByte(cmbSelectionTypeAccountSubGroup.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
                    {
                        if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["ACC_MAccountSubGroup_Detail_DataSet"] as DataSet).Tables[0], pconst_grdAccountSubGroupInformation_Select) == false)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAccountSubGroupInformation);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }
                if (pnlGeneralLedgerAccountInformation.Visible == true)
                {
                    if (Convert.ToByte(cmbSelectionTypeGeneralLedgerAccount.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
                    {
                        if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["ACC_MGeneralLedgerAccount_Detail_DataSet"] as DataSet).Tables[0], pconst_grdGeneralLedgerAccountInformation_Select) == false)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdGeneralLedgerAccountInformation);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }
                if (pnlGeneralLedgerAccountInformationAccountTypeWise.Visible == true)
                {
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["ACC_MGeneralLedgerAccount_Detail_DataSet_AccountTypeWise"] as DataSet).Tables[0], pconst_grdGeneralLedgerAccountInformationAccountTypeWise_Select) == false)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdGeneralLedgerAccountInformationAccountTypeWise);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                //if (pnlDuration.Visible == true)
                //{


                //}
                //if (Convert.ToInt16(cmbReport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Cost_Center_Statement))
                //{                    
                //    if (chkIncludeBalanceUnderBranchCostCenter.Checked == true)
                //    {
                //        if (Convert.ToInt32(hdfParentCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentCostCenterID.Value) == 0 &&
                //             Convert.ToInt32(hdfCostCenterIDWithSelection.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCostCenterIDWithSelection.Value) == 0)
                //        {
                //            ajxmngr.Alert((Session["RPT_RPT_ACC_Account_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParentCostCenterCode);
                //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //        }
                //    }
                //}

                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
        }
        #endregion

        #region Set_Duration_Information

        public void Set_Duration_Default_Value()
        {
            DateTime varStartDate, varEndDate;
            BL_Common.Form_Common_Method.Get_StartAndEndDate(Session, Convert.ToByte(cmbDuration.SelectedValue), out varStartDate, out varEndDate);
            dtpStartingDate.SelectedDate = Convert.ToDateTime(varStartDate.ToShortDateString());
            dtpEndingDate.SelectedDate = Convert.ToDateTime(varEndDate.ToShortDateString());
            //Set_Calendar_Property(dtpStartingDate, varStartDate);
            //Set_Calendar_Property(dtpEndingDate, varEndDate);
        }

        public void OptionDuration_Change()
        {
            if (optDuration.Checked == true)
            {
                cmbDuration.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Purchase, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration);
                DateTime varStartDate, varEndDate;
                BL_Common.Form_Common_Method.Get_StartAndEndDate(Session, Convert.ToByte(cmbDuration.SelectedValue), out varStartDate, out varEndDate);
                dtpStartingDate.SelectedDate = Convert.ToDateTime(varStartDate.ToShortDateString());
                dtpEndingDate.SelectedDate = Convert.ToDateTime(varEndDate.ToShortDateString());

                //Set_Calendar_Property(dtpStartingDate, varStartDate);
                //Set_Calendar_Property(dtpEndingDate, varEndDate);
            }
            else if (optCustomRange.Checked == true)
            {
                dtpStartingDate.Enabled = true;
                dtpEndingDate.Enabled = true;
                cmbDuration.Enabled = false;
                cmbDuration.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            }
        }

        public void Set_Duration_Information(bool varSetOptionButtonValue)
        {
            if (varSetOptionButtonValue == true)
            {
                optDuration.Checked = true;
                cmbDuration.Enabled = true;
                //cmbDuration.SelectedValue = Convert.ToString(BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration));
                cmbDuration.SelectedValue = "13";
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
                    cmbDuration.SelectedValue = "13";
                    //cmbDuration.SelectedValue = Convert.ToString(BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration));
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

        #region Fill_Combo
        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDuration, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_CustomerStatement, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Fill_TreeView(Session, (RadTreeView)cmbReport.Items[0].FindControl("rdtrvwReport"), BL_Common.Common.Enum_SoftwareSubComponent.Auto_softwaresubcomponent_usage_user_wise, objLogin_Information.LoginLanguageID, Convert.ToInt32(BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.Account_Report), objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginRoleID, objLogin_Information.LoginUserID, false, false);


            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReportType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.RPT_ACC_Account, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSelectionTypeAccountSubGroup, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, false);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSelectionTypeGeneralLedgerAccount, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, false);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNatureOfBusiness, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_FI_NatureOfBusiness, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbChequeStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_fi_acc_BankChequeStatus, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, false);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAccountType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_fi_acc_report_bankcash, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSelectionTypeSupplier, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, false);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSelectionTypeOrganizationUnit, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, false);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSelectionTypeCustomer, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, false);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSelectionTypeCostCenter, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, false);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDocumenttype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Fi_Acc_DocumentType, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbpartytype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SoftwareSubcomponent_usage, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.Party_Type, false, false);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_admin_currency, BL_Common.Common.Enum_ComboListType.Clt_Boundid);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbgroupby, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_groupby_sortby, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.Asset_Initial_Balance, BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.Groupby, objLogin_Information.LoginLanguageID, false);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbRetirementType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_fi_aa_retirementtype, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);

        }

        #endregion

        protected void Set_Default_Value_To_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            cmbDuration.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_ACC_Account, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration);
            //cmbReportType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_ACC_Account, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType);
            cmbSelectionTypeAccountSubGroup.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_ACC_Account, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType);
            cmbSelectionTypeGeneralLedgerAccount.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_ACC_Account, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType);
            cmbSelectionTypeCostCenter.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_ACC_Account, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType);
            cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
            cmbgroupby.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_ACC_Account, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_groupby_sortby);
            cmbRetirementType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_ACC_Account, BL_Common.Common.Enum_SoftwareSubComponent.Auto_fi_aa_retirementtype);
            cmbSelectionTypeOrganizationUnit.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_ACC_Account, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType);
        }

        #region Set_Default_Panel_On_PageLoad
        protected void Set_Default_Panel_On_PageLoad()
        {
            pnlBr1.Visible = true;
            pnlBr2.Visible = false;
            pnlBr3.Visible = false;
            pnlReportType.Visible = false;

            rqfvGeneralLedgerAccountWithoutGrid.Enabled = false;
            pnlCompanyChartOfAccountSelection.Visible = false;

            pnlOption.Visible = false;
            pnlSupplierInformation.Visible = false;
            pnlNonItemBasedInvoice.Visible = false;
            pnlPartytype.Visible = false;
            pnlParentCostCenter.Visible = false;
            pnlCostCenterWithSelection.Visible = false;
            pnlCustomerInformation.Visible = false;
            pnlAccountGroup.Visible = false;
            rqfvAccountGroupCode.Enabled = false;
            pnlAccountSubGroupInformation.Visible = false;
            pnlLedgerGroup.Visible = false;
            pnlGeneralLedgerAccountInformation.Visible = false;
            pnlGeneralLedgerAccountInformationWithoutGrid.Visible = false;
            pnlChequeStatus.Visible = false;
            pnlCostCenterInformation.Visible = false;
            pnlSoftwareSubComponentInformation.Visible = false;
            pnlAccountTypeInformation.Visible = false;
            pnlGeneralLedgerAccountInformationAccountTypeWise.Visible = false;
            pnlOptionYear.Visible = false;
            pnlChequeStatus.Visible = false;
            pnlDuration.Visible = false;
            pnlReportTitle.Visible = false;
            rqfvSelectLevel.Enabled = false;
            pnlSelectLevel.Visible = false;
            rqfvYearsRecord.Enabled = false;
            pnlShowYearsOfRecord.Visible = false;
            pnlKPIButtons.Visible = false;
            pnlAdvancePaymentRegister.Visible = false;
            pnlIncludeZeroInformation.Visible = false;
            pnlIndividualPages.Visible = false;
            pnlIncludeZeroBalance.Visible = false;
            pnlAssetStatus.Visible = false;
            pnlIncludeBalanceUnderBranchCostCenter.Visible = false;
            pnlInformationInLocalCurrency.Visible = false;
            //Nikhil
            pnlAccountInformation.Visible = false;
            rqfvGLAccount.Enabled = false;
            rqfvCurrency.Enabled = false;
            pnlCurrency.Visible = false;
            pnlAssetInitialBalance.Visible = false;
            pnlGroupby.Visible = false;
            pnlRetirementType.Visible = false;
            pnlAsOnDate.Visible = false;
            pnlOUInformation.Visible = false;
            //Nikhil
            //cmbReportType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Sales, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType);
            cmbReportType.Enabled = false;
            rqfvReportType.Enabled = false;
            pnlReportType.Visible = false;

            Set_Control_SelectionTypeAccountSubGroup();
            Set_Control_SelectionTypeGeneralLedgerAccount();
            Set_Control_SelectionTypeCustomer();
            Set_Control_SelectionTypeSupplier();
            Set_Control_SelectionTypeCostCenter();
        }

        #endregion

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information_AccountSubGroup = new DataSet();
            DataSet SQL_MyDataSet_Detail_Information_GeneralLedgerAccount = new DataSet();
            DataSet SQL_MyDataSet_Detail_Information_GeneralLedgerAccount_AccountTypeWise = new DataSet();
            DataSet SQL_MyDataSet_Detail_Information_Supplier = new DataSet();
            DataSet SQL_MyDataSet_Detail_Information_Customer = new DataSet();
            DataSet SQL_MyDataSet_Detail_Information_CostCenter = new DataSet();

            try
            {
                if (grdAccountSubGroupInformation.Items.Count > 0)
                {
                    SQL_MyDataSet_Detail_Information_AccountSubGroup = (DataSet)Session["ACC_MAccountSubGroup_Detail_DataSet"];
                    for (int i = 0; i < grdAccountSubGroupInformation.Items.Count; i++)
                    {
                        SQL_MyDataSet_Detail_Information_AccountSubGroup.Tables[pconstDataSet_Table_AccountSubGroup].Rows[i][pconst_grdAccountSubGroupInformation_Select] = (grdAccountSubGroupInformation.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked;
                    }
                    Session["ACC_MAccountSubGroup_Detail_DataSet"] = SQL_MyDataSet_Detail_Information_AccountSubGroup;
                }
                if (grdGeneralLedgerAccountInformation.Items.Count > 0)
                {
                    SQL_MyDataSet_Detail_Information_GeneralLedgerAccount = (DataSet)Session["ACC_MGeneralLedgerAccount_Detail_DataSet"];
                    for (int i = 0; i < grdGeneralLedgerAccountInformation.Items.Count; i++)
                    {
                        SQL_MyDataSet_Detail_Information_GeneralLedgerAccount.Tables[pconstDataSet_Table_GeneralLedgerAccount].Rows[i][pconst_grdGeneralLedgerAccountInformation_Select] = (grdGeneralLedgerAccountInformation.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked;
                    }
                    Session["ACC_MGeneralLedgerAccount_Detail_DataSet"] = SQL_MyDataSet_Detail_Information_GeneralLedgerAccount;
                }
                if (grdGeneralLedgerAccountInformationAccountTypeWise.Items.Count > 0)
                {
                    SQL_MyDataSet_Detail_Information_GeneralLedgerAccount_AccountTypeWise = (DataSet)Session["ACC_MGeneralLedgerAccount_Detail_DataSet_AccountTypeWise"];
                    for (int i = 0; i < grdGeneralLedgerAccountInformationAccountTypeWise.Items.Count; i++)
                    {
                        SQL_MyDataSet_Detail_Information_GeneralLedgerAccount_AccountTypeWise.Tables[pconstDataSet_Table_GeneralLedgerAccount].Rows[i][pconst_grdGeneralLedgerAccountInformationAccountTypeWise_Select] = (grdGeneralLedgerAccountInformationAccountTypeWise.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked;
                    }
                    Session["ACC_MGeneralLedgerAccount_Detail_DataSet_AccountTypeWise"] = SQL_MyDataSet_Detail_Information_GeneralLedgerAccount_AccountTypeWise;
                }
                if (grdCustomerInformation.Items.Count > 0)
                {
                    SQL_MyDataSet_Detail_Information_Customer = (DataSet)Session["SD_MCustomer_Detail_DataSet"];
                    for (int i = 0; i < grdCustomerInformation.Items.Count; i++)
                    {
                        SQL_MyDataSet_Detail_Information_Customer.Tables[pconstDataSet_Table_Customer].Rows[i][pconst_grdCustomerInformation_Select] = (grdCustomerInformation.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked;
                    }
                    Session["SD_MCustomer_Detail_DataSet"] = SQL_MyDataSet_Detail_Information_Customer;
                }
                if (grdSupplierInformation.Items.Count > 0)
                {
                    SQL_MyDataSet_Detail_Information_Supplier = (DataSet)Session["MM_MSupplier_Detail_DataSet"];
                    for (int i = 0; i < grdSupplierInformation.Items.Count; i++)
                    {
                        SQL_MyDataSet_Detail_Information_Supplier.Tables[pconstDataSet_Table_Supplier].Rows[i][pconst_grdSupplierInformation_Select] = (grdSupplierInformation.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked;
                    }
                    Session["MM_MSupplier_Detail_DataSet"] = SQL_MyDataSet_Detail_Information_Supplier;
                }
                if (grdCostCenterInformation.Items.Count > 0)
                {
                    SQL_MyDataSet_Detail_Information_CostCenter = (DataSet)Session["CTRL_MCostCenter_Detail_DataSet"];
                    for (int i = 0; i < grdCostCenterInformation.Items.Count; i++)
                    {
                        SQL_MyDataSet_Detail_Information_CostCenter.Tables[pconstDataSet_Table_CostCenter].Rows[i][pconst_grdCostCenterInformation_Select] = (grdCostCenterInformation.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked;
                    }
                    Session["CTRL_MCostCenter_Detail_DataSet"] = SQL_MyDataSet_Detail_Information_CostCenter;
                }


                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information_AccountSubGroup = null;
                SQL_MyDataSet_Detail_Information_GeneralLedgerAccount = null;
                SQL_MyDataSet_Detail_Information_GeneralLedgerAccount_AccountTypeWise = null;
            }
            return returnVal;
        }

        #region Search_Detail_Information_OUWise

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_OUWise
            (
            int varOrganizationUnitID,
            bool varFromPageLoad
            )
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information_OU = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            try
            {
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information_OU = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdOrganizationUnitInformation);
                    Session["LO_MOrganizationUnit_Detail_DataSet"] = SQL_MyDataSet_Detail_Information_OU.Copy();
                    (Session["LO_MOrganizationUnit_Detail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                }
                else
                {
                    SqlDataAdapter SQL_My_DataAdapter;
                    objWS_Admin = new WS_DentaSoft.WS_Admin();

                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information_OU = objWS_Admin.Admin_MOrganizationUnit_WithUser_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_OrganizationUnitPerformanceAnalysis, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, "", out SQL_My_DataAdapter);
                    //SearchResult = objWS_Admin.Admin_MOrganizationUnit_QuickSearch(objLogin_Information.LoginCompanyID, varOrganizationUnitID, "", false, true,
                    //Convert.ToByte(BL_Common.Common.Enum_SituationID.Four), out SQL_MyDataSet_Detail_Information_OU, out SQL_My_DataAdapter);
                    Session["LO_MOrganizationUnit_Detail_DataSet"] = SQL_MyDataSet_Detail_Information_OU;
                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information_OU = null;
            }
            return returnVal;
        }

        #endregion

        #region Search_Detail_Information_Customer

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_Customer
            (
            RadGrid varGridName,
            int varCustomerCategoryID,
            int varCustomerGroupID,
            bool varFromPageLoad
            )
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information_Customer = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information_Customer = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(varGridName);

                    Session["SD_MCustomer_Detail_DataSet"] = SQL_MyDataSet_Detail_Information_Customer.Copy();
                    (Session["SD_MCustomer_Detail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                }
                else
                {
                    SqlDataAdapter SQL_My_DataAdapter;
                    BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
                    objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();

                    //*** Screen wise changes for parameter
                    SearchResult = objWS_SalesDistribution.SD_MCustomer_QuickSearch(objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, 0, "", 0, 0,
                        varCustomerGroupID, varCustomerCategoryID, false, true, Convert.ToByte(BL_Common.Common.Enum_SituationID.Four), out SQL_MyDataSet_Detail_Information_Customer, out SQL_My_DataAdapter);
                    Session["SD_MCustomer_Detail_DataSet"] = SQL_MyDataSet_Detail_Information_Customer;
                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information_Customer = null;
            }
            return returnVal;
        }



        #endregion

        #region Set_Grid_Value_From_DataSet_Customer

        private void Set_Grid_Value_From_DataSet_Customer
            (
            RadGrid varGridName,
            int varCustomerCategoryID,
            int varCustomerGroupID,
            bool varFromPageLoad
            )
        {
            try
            {
                if (Search_Detail_Information_Customer(varGridName, varCustomerCategoryID, varCustomerGroupID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    if (varGridName == grdCustomerInformation)
                    {
                        grdCustomerInformation.DataSource = (Session["SD_MCustomer_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_Customer_Detail];
                        grdCustomerInformation.DataBind();
                    }

                    //ViewState["CustomerInformation_Edit_Row"] = true;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information_Supplier

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_Supplier
            (
            int varSupplierCategoryID,
            int varSupplierGroupID,
            bool varFromPageLoad
            )
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information_Supplier = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information_Supplier = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdSupplierInformation);
                    Session["MM_MSupplier_Detail_DataSet"] = SQL_MyDataSet_Detail_Information_Supplier.Copy();
                    (Session["MM_MSupplier_Detail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                }
                else
                {
                    SqlDataAdapter SQL_My_DataAdapter;
                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                    BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

                    //*** Screen wise changes for parameter
                    SearchResult = objWS_MaterialManagement.Supplier_QuickSearch(objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, "", false, true, 0, 0,
                        varSupplierCategoryID, varSupplierGroupID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Four), out SQL_MyDataSet_Detail_Information_Supplier, out SQL_My_DataAdapter);
                    Session["MM_MSupplier_Detail_DataSet"] = SQL_MyDataSet_Detail_Information_Supplier;
                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information_Supplier = null;
            }
            return returnVal;
        }

        #endregion

        #region Set_Grid_Value_From_DataSet_Supplier

        private void Set_Grid_Value_From_DataSet_Supplier
            (
            int varSupplierCategoryID,
            int varSupplierGroupID,
            bool varFromPageLoad
            )
        {
            try
            {
                if (Search_Detail_Information_Supplier(varSupplierCategoryID, varSupplierGroupID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdSupplierInformation.DataSource = (Session["MM_MSupplier_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_Supplier_Detail];
                    grdSupplierInformation.DataBind();
                    //ViewState["SupplierInformation_Edit_Row"] = true;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information_AccountSubGroup

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_AccountSubGroup
            (
            int varChartOfAccountID,
            int varAccountGroupID,
            bool varFromPageLoad
            )
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information_AccountSubGroup = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information_AccountSubGroup = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdAccountSubGroupInformation);
                    Session["ACC_MAccountSubGroup_Detail_DataSet"] = SQL_MyDataSet_Detail_Information_AccountSubGroup.Copy();
                    (Session["ACC_MAccountSubGroup_Detail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                }
                else
                {
                    SqlDataAdapter SQL_My_DataAdapter;
                    BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
                    objWS_Account = new WS_DentaSoft.WS_Account();

                    //*** Screen wise changes for parameter
                    SearchResult = objWS_Account.Acc_MAccountGroup_QuickSearch(varAccountGroupID, varChartOfAccountID, "", Convert.ToByte(BL_Common.Common.Enum_SituationID.Three), out SQL_MyDataSet_Detail_Information_AccountSubGroup, out SQL_My_DataAdapter);
                    Session["ACC_MAccountSubGroup_Detail_DataSet"] = SQL_MyDataSet_Detail_Information_AccountSubGroup;
                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information_AccountSubGroup = null;
            }
            return returnVal;
        }

        #endregion

        #region Set_Grid_Value_From_DataSet_AccountSubGroup

        private void Set_Grid_Value_From_DataSet_AccountSubGroup
            (
            int varChartOfAccountID,
            int varAccountGroupID,
            bool varFromPageLoad
            )
        {
            try
            {
                if (Search_Detail_Information_AccountSubGroup(varChartOfAccountID, varAccountGroupID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdAccountSubGroupInformation.DataSource = (Session["ACC_MAccountSubGroup_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_AccountSubGroup_Detail];
                    grdAccountSubGroupInformation.VirtualItemCount = (Session["ACC_MAccountSubGroup_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_AccountSubGroup_Detail].Rows.Count;
                    grdAccountSubGroupInformation.DataBind();
                    //ViewState["AccountSubGroupInformation_Edit_Row"] = true;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information_GeneralLedgerAccount

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_GeneralLedgerAccount
            (
            int varCompanyID,
            int varChartOfAccountID,
            int varAccountGroupID,
            bool varFromPageLoad
            )
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information_GeneralLedgerAccount = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information_GeneralLedgerAccount = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdGeneralLedgerAccountInformation);
                    Session["ACC_MGeneralLedgerAccount_Detail_DataSet"] = SQL_MyDataSet_Detail_Information_GeneralLedgerAccount.Copy();
                    (Session["ACC_MGeneralLedgerAccount_Detail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                }
                else
                {
                    SqlDataAdapter SQL_My_DataAdapter;
                    BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
                    objWS_Account = new WS_DentaSoft.WS_Account();

                    //*** Screen wise changes for parameter
                    SearchResult = objWS_Account.ACC_MGeneralLedgerAccount_QuickSearch(varCompanyID, "", Convert.ToDateTime(objLogin_Information.NullDate), varChartOfAccountID, 0, 0, 0, varAccountGroupID, 0, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Eighteen), out SQL_MyDataSet_Detail_Information_GeneralLedgerAccount, out SQL_My_DataAdapter);
                    Session["ACC_MGeneralLedgerAccount_Detail_DataSet"] = SQL_MyDataSet_Detail_Information_GeneralLedgerAccount;
                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information_GeneralLedgerAccount = null;
            }
            return returnVal;
        }

        #endregion

        #region Set_Grid_Value_From_DataSet_OUWise

        private void Set_Grid_Value_From_DataSet_OUWise
            (
            int varOrganizationUnitID,
            bool varFromPageLoad
            )
        {
            try
            {
                if (Search_Detail_Information_OUWise(varOrganizationUnitID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdOrganizationUnitInformation.DataSource = (Session["LO_MOrganizationUnit_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_OU_Detail];
                    grdOrganizationUnitInformation.VirtualItemCount = (Session["LO_MOrganizationUnit_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_OU_Detail].Rows.Count;
                    grdOrganizationUnitInformation.DataBind();

                    //ViewState["ItemInformation_Edit_Row"] = true;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Grid_Value_From_DataSet_GeneralLedgerAccount

        private void Set_Grid_Value_From_DataSet_GeneralLedgerAccount
            (
            int varCompanyID,
            int varChartOfAccountID,
            int varAccountGroupID,
            bool varFromPageLoad
            )
        {
            try
            {
                if (Search_Detail_Information_GeneralLedgerAccount(varCompanyID, varChartOfAccountID, varAccountGroupID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdGeneralLedgerAccountInformation.DataSource = (Session["ACC_MGeneralLedgerAccount_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_GeneralLedgerAccount_Detail];
                    grdGeneralLedgerAccountInformation.VirtualItemCount = (Session["ACC_MGeneralLedgerAccount_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_GeneralLedgerAccount_Detail].Rows.Count;
                    grdGeneralLedgerAccountInformation.DataBind();
                    //ViewState["GeneralLedgerAccountInformation_Edit_Row"] = true;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information_GeneralLedgerAccount_AccountTypeWise

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_GeneralLedgerAccount_AccountTypeWise
            (
            int varCompanyID,
            int varChartOfAccountID,
            BL_Common.Common.Enum_SituationID varSituationID,
            bool varFromPageLoad
            )
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information_GeneralLedgerAccount_AccountTypeWise = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information_GeneralLedgerAccount_AccountTypeWise = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdGeneralLedgerAccountInformationAccountTypeWise);
                    Session["ACC_MGeneralLedgerAccount_Detail_DataSet_AccountTypeWise"] = SQL_MyDataSet_Detail_Information_GeneralLedgerAccount_AccountTypeWise.Copy();
                    (Session["ACC_MGeneralLedgerAccount_Detail_DataSet_AccountTypeWise"] as DataSet).Tables[0].Rows.Clear();
                }
                else
                {
                    SqlDataAdapter SQL_My_DataAdapter;
                    BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
                    objWS_Account = new WS_DentaSoft.WS_Account();

                    //*** Screen wise changes for parameter
                    SearchResult = objWS_Account.ACC_MGeneralLedgerAccount_QuickSearch(varCompanyID, "", Convert.ToDateTime(objLogin_Information.NullDate), varChartOfAccountID, 0, 0, 0, 0, 0, 0, 0, Convert.ToByte(varSituationID), out SQL_MyDataSet_Detail_Information_GeneralLedgerAccount_AccountTypeWise, out SQL_My_DataAdapter);
                    Session["ACC_MGeneralLedgerAccount_Detail_DataSet_AccountTypeWise"] = SQL_MyDataSet_Detail_Information_GeneralLedgerAccount_AccountTypeWise;
                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information_GeneralLedgerAccount_AccountTypeWise = null;
            }
            return returnVal;
        }

        #endregion

        #region Set_Grid_Value_From_DataSet_GeneralLedgerAccount_AccountTypeWise

        private void Set_Grid_Value_From_DataSet_GeneralLedgerAccount_AccountTypeWise
            (
            int varCompanyID,
            int varChartOfAccountID,
            BL_Common.Common.Enum_SituationID varSituationID,
            bool varFromPageLoad
            )
        {
            try
            {
                if (Search_Detail_Information_GeneralLedgerAccount_AccountTypeWise(varCompanyID, varChartOfAccountID, varSituationID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdGeneralLedgerAccountInformationAccountTypeWise.DataSource = (Session["ACC_MGeneralLedgerAccount_Detail_DataSet_AccountTypeWise"] as DataSet).Tables[pconstDataSet_Table_GeneralLedgerAccount_Detail_AccountTypeWise];
                    grdGeneralLedgerAccountInformationAccountTypeWise.VirtualItemCount = (Session["ACC_MGeneralLedgerAccount_Detail_DataSet_AccountTypeWise"] as DataSet).Tables[pconstDataSet_Table_GeneralLedgerAccount_Detail_AccountTypeWise].Rows.Count;
                    grdGeneralLedgerAccountInformationAccountTypeWise.DataBind();
                    //ViewState["GeneralLedgerAccount_AccountTypeWiseInformation_Edit_Row"] = true;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information_CostCenter

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_CostCenter
            (
            RadGrid varGridName,
            bool varFromPageLoad
            )
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information_CostCenter = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information_CostCenter = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(varGridName);

                    Session["CTRL_MCostCenter_Detail_DataSet"] = SQL_MyDataSet_Detail_Information_CostCenter.Copy();
                    (Session["CTRL_MCostCenter_Detail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                }
                else
                {
                    SqlDataAdapter SQL_My_DataAdapter;
                    BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
                    objWS_Controlling = new WS_MetaCube.WS_Controlling();

                    //*** Screen wise changes for parameter
                    SearchResult = objWS_Controlling.CTRL_MCostCenter_QuickSearch("", 0, Convert.ToInt32(hdfParentCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentCostCenterID.Value),
                        0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Three), out SQL_MyDataSet_Detail_Information_CostCenter, out SQL_My_DataAdapter);
                    Session["CTRL_MCostCenter_Detail_DataSet"] = SQL_MyDataSet_Detail_Information_CostCenter;
                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information_CostCenter = null;
            }
            return returnVal;
        }



        #endregion

        #region Set_Grid_Value_From_DataSet_CostCenter

        private void Set_Grid_Value_From_DataSet_CostCenter
            (
            RadGrid varGridName,
            bool varFromPageLoad
            )
        {
            try
            {
                if (Search_Detail_Information_CostCenter(varGridName, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    if (varGridName == grdCostCenterInformation)
                    {
                        grdCostCenterInformation.DataSource = (Session["CTRL_MCostCenter_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_CostCenter_Detail];
                        grdCostCenterInformation.DataBind();
                    }

                    //ViewState["CostCenterInformation_Edit_Row"] = true;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MPurchaseTypeAccountDefination, txtPurchaseTypecode, txtPurchaseTypecode.ID, imgbtnPurchaseType.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchaseCategory, txtPurchasecategorycode, txtPurchasecategorycode.ID, imgbtnPurchaseCategory.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnCustomer.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomerGroup, txtCustomerGroupCode, txtCustomerGroupCode.ID, imgbtnCustomerGroup.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomerCategory, txtCustomerCategoryCode, txtCustomerCategoryCode.ID, imgbtnCustomerCategory.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MAccountGroup, txtAccountGroupCode, txtAccountGroupCode.ID, imgbtnAccountGroup.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.Acc_MAccountGroup, txtAccountSubGroupCode, txtAccountSubGroupCode.ID, imgbtnAccountSubGroup.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanyCode, txtCompanyCode.ID, imgbtnCompany.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount, txtChartOfAccountCode, txtChartOfAccountCode.ID, imgbtnChartOfAccount.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Controlling, BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter, txtCostCenterCode, txtCostCenterCode.ID, imgbtnCostCenter.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Controlling, BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenterGroup, txtCostCenterGroupCode, txtCostCenterGroupCode.ID, imgbtnCostCenterGroup.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, txtGeneralLedgerAccountCode, txtGeneralLedgerAccountCode.ID, imgbtnGeneralLedgerAccount.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, txtGeneralLedgerAccountCode, txtGeneralLedgerAccountCode.ID, imgbtnGeneralLedgerAccount.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, txtGeneralLedgerAccountCode, txtGeneralLedgerAccountCode.ID, imgbtnGeneralLedgerAccount.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, txtAccountCode, txtAccountCode.ID, imgbtnAccount.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, txtAccountCode, txtAccountCode.ID, imgbtnAccount.ID, "", 0, "");

            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, txtGeneralLedgerAccountCodeWithoutGrid, txtGeneralLedgerAccountCodeWithoutGrid.ID, imgbtnGeneralLedgerAccountWithoutGrid.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, txtGeneralLedgerAccountCodeWithoutGrid, txtGeneralLedgerAccountCodeWithoutGrid.ID, imgbtnGeneralLedgerAccountWithoutGrid.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtSupplierCode, txtSupplierCode.ID, imgbtnSupplier.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplierGroup, txtSupplierGroupCode, txtSupplierGroupCode.ID, imgbtnSupplierGroup.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplierCategory, txtSupplierCategoryCode, txtSupplierCategoryCode.ID, imgbtnSupplierCategory.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Controlling, BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter, txtParentCostCenterCode, txtParentCostCenterCode.ID, imgbtnParentCostCenter.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Controlling, BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter, txtCostCenterCodeWithSelection, txtCostCenterCodeWithSelection.ID, imgbtnCostCenterWithSelection.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtPaymentTypeCode, txtPaymentTypeCode.ID, imgbtnPaymentTypeCode.ID, "", 0, "", Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SundryPaymentType));
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtAIBCompanyCode, txtAIBCompanyCode.ID, imgbtnAIBCompany.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MAssetClassDefination, txtAssetClassCode, txtAssetClassCode.ID, imgbtnAssetClassCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetLocation, txtAssetLocationCode, txtAssetLocationCode.ID, imgbtnAssetLocation.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationCategory, txtDepreciationCategoryCode, txtDepreciationCategoryCode.ID, imgbtnDepreciationCategoryCode.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnit.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationRuleSetUp, txtDepreciationRuleCode, txtDepreciationRuleCode.ID, imgbtnDepreciationRule.ID, "", 0, "");
        }
        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                hdfPurchaseCategoryID.Value = "";
                txtPurchasecategorycode.Text = "";
                txtPurchaseCategory.Text = "";
                txtPurchaseTypecode.Text = "";
                txtPurchaseType.Text = "";
                hdfPurchaseTypeID.Value = "";
                txtPaymentTypeCode.Text = "";
                txtPaymentTypeDescription.Text = "";
                hdfPaymentTypeID.Value = "";

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Panel_On_PageLoad();
                    cmbReport.SelectedItem.Text = "";
                    Set_Default_Value_To_Combo();
                }

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    cmbNatureOfBusiness.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                }
                else if ((arrArgumentClearPage.GetUpperBound(0) == -1) && (pnlCompanyChartOfAccountSelection.Visible == false))
                {
                    cmbNatureOfBusiness.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                }

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    hdfChartOfAccountID.Value = "";
                    txtChartOfAccountCode.Text = "";
                    txtChartOfAccount.Text = "";
                }
                else if ((arrArgumentClearPage.GetUpperBound(0) == -1) && (pnlCompanyChartOfAccountSelection.Visible == false))
                {
                    hdfChartOfAccountID.Value = "";
                    txtChartOfAccountCode.Text = "";
                    txtChartOfAccount.Text = "";
                }

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    hdfCompanyID.Value = "";
                    hdfCalendarID.Value = "";
                    hdfPayrollCalendarID.Value = "";
                    txtCompanyCode.Text = "";
                    txtCompany.Text = "";
                    hdfCompanyChartOfAccountID.Value = "";
                }
                else if ((arrArgumentClearPage.GetUpperBound(0) == -1) && (pnlCompanyChartOfAccountSelection.Visible == false))
                {
                    hdfCompanyID.Value = "";
                    hdfCalendarID.Value = "";
                    hdfPayrollCalendarID.Value = "";
                    txtCompanyCode.Text = "";
                    txtCompany.Text = "";
                    hdfCompanyChartOfAccountID.Value = "";
                }

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    hdfCostCenterID.Value = "";
                    txtCostCenterCode.Text = "";
                    txtCostCenter.Text = "";
                }
                else if ((arrArgumentClearPage.GetUpperBound(0) == -1) && (pnlCostCenterInformation.Visible == false))
                {
                    hdfCostCenterID.Value = "";
                    txtCostCenterCode.Text = "";
                    txtCostCenter.Text = "";
                }

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    hdfParentCostCenterID.Value = "";
                    txtParentCostCenterCode.Text = "";
                    txtParentCostCenter.Text = "";
                }
                else if ((arrArgumentClearPage.GetUpperBound(0) == -1) && (pnlParentCostCenter.Visible == false))
                {
                    hdfParentCostCenterID.Value = "";
                    txtParentCostCenterCode.Text = "";
                    txtParentCostCenter.Text = "";
                }

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    hdfCostCenterIDWithSelection.Value = "";
                    txtCostCenterCodeWithSelection.Text = "";
                    txtCostCenterWithSelection.Text = "";
                }
                else if ((arrArgumentClearPage.GetUpperBound(0) == -1) && (pnlCostCenterWithSelection.Visible == false))
                {
                    hdfCostCenterIDWithSelection.Value = "";
                    txtCostCenterCodeWithSelection.Text = "";
                    txtCostCenterWithSelection.Text = "";
                }

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    txtYearsRecord.Text = "1";
                }
                else if ((arrArgumentClearPage.GetUpperBound(0) == -1) && (pnlShowYearsOfRecord.Visible == false))
                {
                    txtYearsRecord.Text = "1";
                }

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    optAccountGroup.Checked = true;
                    optGeneralLedger.Checked = false;
                }
                else if ((arrArgumentClearPage.GetUpperBound(0) == -1) && (pnlOption.Visible == false))
                {
                    optAccountGroup.Checked = true;
                    optGeneralLedger.Checked = false;
                }

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    hdfAccountGroupID.Value = "";
                    txtAccountGroupCode.Text = "";
                    txtAccountGroup.Text = "";
                    rqfvAccountGroupCode.Enabled = false;
                }
                else if ((arrArgumentClearPage.GetUpperBound(0) == -1) && (pnlAccountGroup.Visible == false))
                {
                    hdfAccountGroupID.Value = "";
                    txtAccountGroupCode.Text = "";
                    txtAccountGroup.Text = "";
                    rqfvAccountGroupCode.Enabled = false;
                }

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    hdfAccountSubGroupID.Value = "";
                    txtAccountSubGroupCode.Text = "";
                    txtAccountSubGroup.Text = "";

                    cmbSelectionTypeAccountSubGroup.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_ACC_Account, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType);
                    Set_Grid_Value_From_DataSet_AccountSubGroup(0, 0, true);
                }
                else if ((arrArgumentClearPage.GetUpperBound(0) == -1) && (pnlAccountSubGroupInformation.Visible == false))
                {
                    hdfAccountSubGroupID.Value = "";
                    txtAccountSubGroupCode.Text = "";
                    txtAccountSubGroup.Text = "";

                    cmbSelectionTypeAccountSubGroup.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_ACC_Account, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType);
                    Set_Grid_Value_From_DataSet_AccountSubGroup(0, 0, true);
                }

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    chkLedgerGroup.Checked = false;
                    LedgerGroupChanged();
                }
                else if ((arrArgumentClearPage.GetUpperBound(0) == -1) && (pnlLedgerGroup.Visible == false))
                {
                    chkLedgerGroup.Checked = false;
                    LedgerGroupChanged();
                }

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    hdfGeneralLedgerAccountID.Value = "";
                    txtGeneralLedgerAccountCode.Text = "";
                    txtGeneralLedgerAccount.Text = "";

                    cmbSelectionTypeGeneralLedgerAccount.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_ACC_Account, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType);
                    Set_Grid_Value_From_DataSet_GeneralLedgerAccount(0, 0, 0, true);
                }
                else if ((arrArgumentClearPage.GetUpperBound(0) == -1) && (pnlGeneralLedgerAccountInformation.Visible == false))
                {
                    hdfGeneralLedgerAccountID.Value = "";
                    txtGeneralLedgerAccountCode.Text = "";
                    txtGeneralLedgerAccount.Text = "";

                    cmbSelectionTypeGeneralLedgerAccount.SelectedValue = "1";// BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_ACC_Account, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType);
                    Set_Grid_Value_From_DataSet_GeneralLedgerAccount(0, 0, 0, true);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGeneralLedgerAccountCode);
                };

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    hdfOrganizationUnitID.Value = "";
                    txtOrganizationUnitCode.Text = "";
                    txtOrganizationUnit.Text = "";

                    cmbSelectionTypeOrganizationUnit.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_ACC_Account, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType);
                    Set_Grid_Value_From_DataSet_OUWise(0, true);
                }
                else if ((arrArgumentClearPage.GetUpperBound(0) == -1) && (pnlOUInformation.Visible == false))
                {
                    hdfOrganizationUnitID.Value = "";
                    txtOrganizationUnitCode.Text = "";
                    txtOrganizationUnit.Text = "";

                    cmbSelectionTypeOrganizationUnit.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_ACC_Account, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType);
                    Set_Grid_Value_From_DataSet_OUWise(0, true);
                }

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    hdfGeneralLedgerAccountIDWithoutGrid.Value = "";
                    txtGeneralLedgerAccountCodeWithoutGrid.Text = "";
                    txtGeneralLedgerAccountWithoutGrid.Text = "";
                }
                else if ((arrArgumentClearPage.GetUpperBound(0) == -1) && (pnlGeneralLedgerAccountInformationWithoutGrid.Visible == false))
                {
                    hdfGeneralLedgerAccountIDWithoutGrid.Value = "";
                    txtGeneralLedgerAccountCodeWithoutGrid.Text = "";
                    txtGeneralLedgerAccountWithoutGrid.Text = "";
                }

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    hdfAccountID.Value = "";
                    txtAccountCode.Text = "";
                    txtAccount.Text = "";
                    chkLedgerGroupWithoutOptBtn.Checked = false;
                }
                else if ((arrArgumentClearPage.GetUpperBound(0) == -1) && (pnlAccountInformation.Visible == false))
                {
                    hdfAccountID.Value = "";
                    txtAccountCode.Text = "";
                    txtAccount.Text = "";
                    chkLedgerGroupWithoutOptBtn.Checked = false;
                }


                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    hdfAIBCompanyID.Value = "";
                    txtAIBCompany.Text = "";
                    txtAIBCompanyCode.Text = "";

                    hdfAssetClassID.Value = "";
                    txtAssetClassCode.Text = "";
                    txtAssetClassDescription.Text = "";

                    hdfAssetLocationID.Value = "";
                    txtAssetLocation.Text = "";
                    txtAssetLocationCode.Text = "";

                    hdfDepreciationCategoryID.Value = "";
                    hdfAssetClassDefinationID.Value = "";
                    txtDepreciationCategoryCode.Text = "";
                    txtDepreciationCategoryDescription.Text = "";

                    //hdfDepreciationRuleID.Value = "";
                    //txtDepreciationRuleCode.Text = "";
                    //txtDepreciationRuleDesc.Text = "";
                }
                else if ((arrArgumentClearPage.GetUpperBound(0) == -1) && (pnlAssetInitialBalance.Visible == false))
                {
                    hdfAIBCompanyID.Value = "";
                    txtAIBCompany.Text = "";
                    txtAIBCompanyCode.Text = "";

                    hdfAssetClassID.Value = "";
                    txtAssetClassCode.Text = "";
                    txtAssetClassDescription.Text = "";

                    hdfAssetLocationID.Value = "";
                    txtAssetLocation.Text = "";
                    txtAssetLocationCode.Text = "";

                    hdfDepreciationCategoryID.Value = "";
                    hdfAssetClassDefinationID.Value = "";
                    txtDepreciationCategoryCode.Text = "";
                    txtDepreciationCategoryDescription.Text = "";

                    //hdfDepreciationRuleID.Value = "";
                    //txtDepreciationRuleCode.Text = "";
                    //txtDepreciationRuleDesc.Text = "";
                }

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    cmbChequeStatus.SelectedValue = "3";
                }
                else if ((arrArgumentClearPage.GetUpperBound(0) == -1) && (pnlChequeStatus.Visible == false))
                {
                    cmbChequeStatus.SelectedValue = "3";
                }
                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    cmbRetirementType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                }
                else if ((arrArgumentClearPage.GetUpperBound(0) == -1) && (pnlRetirementType.Visible == false))
                {
                    cmbRetirementType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                }

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    dtpAsOnDate.SelectedDate = null;
                }
                else if ((arrArgumentClearPage.GetUpperBound(0) == -1) && (pnlAsOnDate.Visible == false))
                {
                    dtpAsOnDate.SelectedDate = null;
                }

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    hdfCostCenterGroupID.Value = "";
                    txtCostCenterGroupCode.Text = "";
                    txtCostCenterGroup.Text = "";
                    hdfCostCenterID.Value = "";
                    txtCostCenterCode.Text = "";
                    txtCostCenter.Text = "";
                }
                else if ((arrArgumentClearPage.GetUpperBound(0) == -1) && (pnlCostCenterInformation.Visible == false))
                {
                    hdfCostCenterGroupID.Value = "";
                    txtCostCenterGroupCode.Text = "";
                    txtCostCenterGroup.Text = "";
                    hdfCostCenterID.Value = "";
                    txtCostCenterCode.Text = "";
                    txtCostCenter.Text = "";
                }

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    cmbAccountType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    AccountTypeChanged();
                }
                else if ((arrArgumentClearPage.GetUpperBound(0) == -1) && (pnlAccountTypeInformation.Visible == false))
                {
                    cmbAccountType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    AccountTypeChanged();
                }

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    optBeforeYearEnd.Checked = true;
                    optAfterYearEnd.Checked = false;
                }
                else if ((arrArgumentClearPage.GetUpperBound(0) == -1) && (pnlOptionYear.Visible == false))
                {
                    optBeforeYearEnd.Checked = true;
                    optAfterYearEnd.Checked = false;
                }

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    txtReportTitle.Text = "";
                }
                else if ((arrArgumentClearPage.GetUpperBound(0) == -1) && (pnlReportTitle.Visible == false))
                {
                    txtReportTitle.Text = "";
                }

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    txtSelectLevel.Text = "4";
                }
                else if ((arrArgumentClearPage.GetUpperBound(0) == -1) && (pnlSelectLevel.Visible == false))
                {
                    txtSelectLevel.Text = "4";
                }

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
                }
                else if ((arrArgumentClearPage.GetUpperBound(0) == -1) && (pnlCurrency.Visible == false))
                {
                    cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
                }

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    cmbgroupby.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                }
                else if ((arrArgumentClearPage.GetUpperBound(0) == -1) && (pnlGroupby.Visible == false))
                {
                    cmbgroupby.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                }

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    chkDspInformationInLocalCurrency.Checked = false;
                }
                else if ((arrArgumentClearPage.GetUpperBound(0) == -1) && (pnlInformationInLocalCurrency.Visible == false))
                {
                    chkDspInformationInLocalCurrency.Checked = false;
                }
                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    chkIncludeBalanceUnderBranchCostCenter.Checked = false;
                }
                else if ((arrArgumentClearPage.GetUpperBound(0) == -1) && (pnlIncludeBalanceUnderBranchCostCenter.Visible == false))
                {
                    chkIncludeBalanceUnderBranchCostCenter.Checked = false;
                }

                //Set_Calendar_Property(txtAsOnDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(dtpStartingDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(dtpEndingDate, objLogin_Information.ServerDate);

                //if (
                //Convert.ToInt16(cmbReport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Yearly_Summary_Activity)
                //|| Convert.ToInt16(cmbReport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Account_Breakdown)
                //)
                //{
                //    Group_GLChanged_For_TextChange();
                //}
                //else
                //{
                //    Group_GLChanged();
                //}
                Set_Control_SelectionTypeAccountSubGroup();
                Set_Control_SelectionTypeGeneralLedgerAccount();
                Set_Control_SelectionTypeCustomer();
                Set_Control_SelectionTypeSupplier();
                Set_Control_SelectionTypeCostCenter();
                Set_Control_SelectionTypeOU();

                chkIncludeZeroInformation.Checked = true;
                chkIndividualPages.Checked = false;
                chkIncludeZeroBalance.Checked = true;

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Duration_Information(true);
                }
                else if ((arrArgumentClearPage.GetUpperBound(0) == -1) && (pnlDuration.Visible == false))
                {
                    Set_Duration_Information(true);
                }

                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReport);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGeneralLedgerAccountCode);

            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReport);
            }
        }

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            if (!Page.IsPostBack)
            {
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                    SQL_MyScreenInitialInformation_DataSet = objWS_MaterialManagement.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.RPT_ACC_Account);
                    Session["RPT_RPT_ACC_Account_Detail_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    ViewState["ReportTypeID"] = Convert.ToInt16(Request.QueryString["ReportTypeID"]);
                    //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmAccount);

                    Set_Validator_Error_Message();
                    Fill_Combo();
                    //cmbReport.Enabled = false;
                    Set_Default_Value_To_Combo();
                    Set_Duration_Information(true);
                    Set_Default_Panel_On_PageLoad();
                    Set_Atribute_For_Search_Component_And_Link_Window();

                    SelectionTypeAccountSubGroupChange();
                    SelectionTypeGeneralLedgerAccountChange();
                    SelectionTypeCustomerChange();
                    SelectionTypeSupplierChange();
                    SelectionTypeCostCenterChange();
                    SelectionTypeOUChange();
                    Set_Grid_Value_From_DataSet_AccountSubGroup(0, 0, true);
                    Set_Grid_Value_From_DataSet_GeneralLedgerAccount(0, 0, 0, true);
                    Set_Grid_Value_From_DataSet_GeneralLedgerAccount_AccountTypeWise(0, 0, BL_Common.Common.Enum_SituationID.None, true);
                    Set_Grid_Value_From_DataSet_Customer(grdCustomerInformation, 0, 0, true);
                    Set_Grid_Value_From_DataSet_Supplier(0, 0, true);
                    Set_Grid_Value_From_DataSet_CostCenter(grdCostCenterInformation, true);
                    Set_Grid_Value_From_DataSet_OUWise(0, true);

                    if (Request["SoftwareSubComponentID"] != null)
                    {
                        if ((cmbReport.Items[0].FindControl("rdtrvwReport") as RadTreeView).FindNodeByValue(Convert.ToInt16(Request["SoftwareSubComponentID"]).ToString()) != null)
                        {
                            cmbReport.SelectedItem.Text = Convert.ToInt16(Request["SoftwareSubComponentID"]).ToString();

                            (cmbReport.Items[0].FindControl("rdtrvwReport") as RadTreeView).FindNodeByValue(Convert.ToInt16(Request["SoftwareSubComponentID"]).ToString()).ExpandParentNodes();
                            (cmbReport.Items[0].FindControl("rdtrvwReport") as RadTreeView).FindNodeByValue(Convert.ToInt16(Request["SoftwareSubComponentID"]).ToString()).Selected = true;

                            RadTreeNodeEventArgs tre = new RadTreeNodeEventArgs((cmbReport.Items[0].FindControl("rdtrvwReport") as RadTreeView).FindNodeByValue(Convert.ToInt16(Request["SoftwareSubComponentID"]).ToString()));
                            NodeClick_Click((cmbReport.Items[0].FindControl("rdtrvwReport") as RadTreeView), tre);
                        }
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Report_NoRightForViewReport]["Description"].ToString());
                        }
                    }
                    else
                    {
                        int SSCID = 0;
                        if (Convert.ToInt32(ViewState["ReportTypeID"] == null ? "0" : ViewState["ReportTypeID"]) == 1)
                        {
                            lblScreenInformation.Text = "ACCOUNT LEDGER STATEMENT";
                            SSCID = (short)BL_Common.Common.Enum_SoftwareSubComponent.Ledger_Statement;
                        }
                        else if (Convert.ToInt32(ViewState["ReportTypeID"] == null ? "0" : ViewState["ReportTypeID"]) == 2)
                        {
                            lblScreenInformation.Text = "BANK RECONCILIATION REPORT";
                            SSCID = (short)BL_Common.Common.Enum_SoftwareSubComponent.Bank_Reconciliation;
                        }

                        //cmbReport.SelectedItem.Text = SSCID.ToString();

                        (cmbReport.Items[0].FindControl("rdtrvwReport") as RadTreeView).FindNodeByValue(SSCID.ToString()).ExpandParentNodes();
                        (cmbReport.Items[0].FindControl("rdtrvwReport") as RadTreeView).FindNodeByValue(SSCID.ToString()).Selected = true;

                        RadTreeNodeEventArgs tre = new RadTreeNodeEventArgs((cmbReport.Items[0].FindControl("rdtrvwReport") as RadTreeView).FindNodeByValue(Convert.ToInt16(SSCID).ToString()));
                        NodeClick_Click((cmbReport.Items[0].FindControl("rdtrvwReport") as RadTreeView), tre);
                        cmbReport.Enabled = false;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGeneralLedgerAccountCode);
                    }

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        if (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                        {
                            grdAccountSubGroupInformation.Columns[pconst_grdAccountSubGroupInformation_ColIndex_AccountSubGroup1].Visible = true;
                            grdCustomerInformation.Columns[pconst_grdCustomerInformation_ColIndex_Customer1].Visible = true;
                            grdSupplierInformation.Columns[pconst_grdSupplierInformation_ColIndex_Supplier1].Visible = true;
                            grdGeneralLedgerAccountInformation.Columns[pconst_grdGeneralLedgerAccountInformation_ColIndex_GeneralLedgerAccount1].Visible = true;
                            grdGeneralLedgerAccountInformationAccountTypeWise.Columns[pconst_grdGeneralLedgerAccountInformationAccountTypeWise_ColIndex_GeneralLedgerAccount1].Visible = true;
                            grdCostCenterInformation.Columns[pconst_grdCostCenterInformation_ColIndex_CostCenter1].Visible = true;
                            grdOrganizationUnitInformation.Columns[pconst_grdOrganizationUnitInformation_ColIndex_OrganizationUnit1].Visible = true;
                        }
                        else
                        {
                            grdAccountSubGroupInformation.Columns[pconst_grdAccountSubGroupInformation_ColIndex_AccountSubGroup1].Visible = false;
                            grdCustomerInformation.Columns[pconst_grdCustomerInformation_ColIndex_Customer1].Visible = false;
                            grdSupplierInformation.Columns[pconst_grdSupplierInformation_ColIndex_Supplier1].Visible = false;
                            grdGeneralLedgerAccountInformation.Columns[pconst_grdGeneralLedgerAccountInformation_ColIndex_GeneralLedgerAccount1].Visible = false;
                            grdGeneralLedgerAccountInformationAccountTypeWise.Columns[pconst_grdGeneralLedgerAccountInformationAccountTypeWise_ColIndex_GeneralLedgerAccount1].Visible = false;
                            grdCostCenterInformation.Columns[pconst_grdCostCenterInformation_ColIndex_CostCenter1].Visible = false;
                            grdOrganizationUnitInformation.Columns[pconst_grdOrganizationUnitInformation_ColIndex_OrganizationUnit1].Visible = false;
                        }
                    }
                    else
                    {
                        grdAccountSubGroupInformation.Columns[pconst_grdAccountSubGroupInformation_ColIndex_AccountSubGroup1].Visible = false;
                        grdCustomerInformation.Columns[pconst_grdCustomerInformation_ColIndex_Customer1].Visible = false;
                        grdSupplierInformation.Columns[pconst_grdSupplierInformation_ColIndex_Supplier1].Visible = false;
                        grdGeneralLedgerAccountInformation.Columns[pconst_grdGeneralLedgerAccountInformation_ColIndex_GeneralLedgerAccount1].Visible = false;
                        grdGeneralLedgerAccountInformationAccountTypeWise.Columns[pconst_grdGeneralLedgerAccountInformationAccountTypeWise_ColIndex_GeneralLedgerAccount1].Visible = false;
                        grdCostCenterInformation.Columns[pconst_grdCostCenterInformation_ColIndex_CostCenter1].Visible = false;
                        grdOrganizationUnitInformation.Columns[pconst_grdOrganizationUnitInformation_ColIndex_OrganizationUnit1].Visible = false;
                    }

                    //rqfvReport.Enabled = false;
                    //rqfvReportType.Enabled = false;
                    //rqfvGeneralLedgerAccount.Enabled = false;
                    //rqfvAccountSubGroup.Enabled = false;
                    //cvFromToDate.Enabled = false;
                    //rqfvSelectionTypeAccountSubGroup.Enabled = false;
                    //rqfvSelectionTypeGeneralLedgerAccount.Enabled = false;
                    //rqfvChequeStatus.Enabled = false;

                    //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    chkDspInformationInLocalCurrency.Checked = true;
                    if (chkDspInformationInLocalCurrency.Checked)
                    {
                        lblCurrency.Font.Bold = false;
                        cmbCurrency.Enabled = false;
                        rqfvCurrency.Enabled = false;
                        cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
                    }
                    else
                    {
                        lblCurrency.Font.Bold = true;
                        cmbCurrency.Enabled = true;
                        rqfvCurrency.Enabled = true;
                        cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
                    }

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGeneralLedgerAccountCode);
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReport);
                }
                finally
                {
                    objWS_MaterialManagement = null;
                }
            }
        }

        #region Report_SelectedIndexChanged
        protected void cmbDocumenttype_SelectedIndexChanged(object sender, EventArgs e)
        {



        }
        protected void cmbpartytype_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (Convert.ToInt16(cmbpartytype.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier))
            //{
            //    pnlSupplierInformation.Visible = true;
            //    pnlCustomerInformation.Visible = false;
            //    Set_Grid_Value_From_DataSet_Supplier(0, 0, true);
            //    Set_Control_SelectionTypeSupplier();
            //}
            //else if (Convert.ToInt16(cmbpartytype.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer))
            //{
            //    pnlSupplierInformation.Visible = false;
            //    pnlCustomerInformation.Visible = true;
            //    Set_Grid_Value_From_DataSet_Customer(grdCustomerInformation, 0, 0, true);
            //    Set_Control_SelectionTypeCustomer();
            //}
            setPartyTypeInformation();
        }

        private void setPartyTypeInformation()
        {
            if (Convert.ToInt16(cmbpartytype.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier))
            {

                Set_Grid_Value_From_DataSet_Supplier(0, 0, true);

                pnlSupplierInformation.Visible = true;

                pnlCustomerInformation.Visible = false;
                Set_Control_SelectionTypeSupplier();
            }
            else if (Convert.ToInt16(cmbpartytype.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer))
            {
                Set_Grid_Value_From_DataSet_Customer(grdCustomerInformation, 0, 0, true);
                pnlSupplierInformation.Visible = false;
                pnlCustomerInformation.Visible = true;
                Set_Control_SelectionTypeCustomer();
            }
        }

        protected void NodeClick_Click(object sender, RadTreeNodeEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            RadTreeNodeCollection nextNode = e.Node.Nodes;
            RadTreeView treeViewNumberingSystem = (RadTreeView)cmbReport.Items[0].FindControl("rdtrvwReport");

            if (nextNode.Count == 0)
            {
                cmbReport.SelectedItem.Text = e.Node.Text;
                cmbReport.SelectedItem.Value = e.Node.Value;
            }
            else
            {
                cmbReport.SelectedItem.Text = "";
                cmbReport.SelectedItem.Value = "";
            }

            if (Convert.ToInt32(ViewState["ReportTypeID"] == null ? "0" : ViewState["ReportTypeID"]) == 1)
            {
                txtGeneralLedgerAccountCode.Visible = true;
                imgbtnGeneralLedgerAccount.Visible = true;
                txtGeneralLedgerAccount.Visible = true;
                lblGeneralLedgerAccount.Visible = true;
                LabelOrderby.Visible = true;
                cmbOrderBy.Visible = true;
                chkShowRemarkParticular.Visible = true;
            }
            else if (Convert.ToInt32(ViewState["ReportTypeID"] == null ? "0" : ViewState["ReportTypeID"]) == 2)
            {
                txtGeneralLedgerAccountCode.Visible = false;
                imgbtnGeneralLedgerAccount.Visible = false;
                txtGeneralLedgerAccount.Visible = false;
                lblGeneralLedgerAccount.Visible = false;
                LabelOrderby.Visible = false;
                cmbOrderBy.Visible = false;
                chkShowRemarkParticular.Visible = false;
            }

            Clear_Page_Control();

            btnPrint.Visible = true;
            pnlCompanyChartOfAccountSelection.Visible = true;
            lblNatureOfBusiness.Visible = true;
            cmbNatureOfBusiness.Visible = true;
            lblChartOfAccount.Visible = true;
            txtChartOfAccountCode.Visible = true;
            imgbtnChartOfAccount.Visible = true;
            txtChartOfAccount.Visible = true;
            pnlCompanyChartOfAccountSelection.Visible = false;

            pnlAccountSubGroupInformation.Visible = false;
            pnlGeneralLedgerAccountInformation.Visible = false;
            pnlGeneralLedgerAccountInformationAccountTypeWise.Visible = false;
            pnlSupplierInformation.Visible = false;
            pnlNonItemBasedInvoice.Visible = false;
            pnlPartytype.Visible = false;
            pnlParentCostCenter.Visible = false;
            pnlCostCenterWithSelection.Visible = false;
            pnlCustomerInformation.Visible = false;
            pnlGeneralLedgerAccountInformationWithoutGrid.Visible = false;
            pnlAccountGroup.Visible = false;
            rqfvAccountGroupCode.Enabled = false;
            pnlAccountInformation.Visible = false;
            rqfvGLAccount.Enabled = false;
            optAccountGroup.Visible = true;
            optGeneralLedger.Visible = true;
            pnlCurrency.Visible = false;
            pnlAssetInitialBalance.Visible = false;
            rqfvCurrency.Enabled = false;
            //rqfvParentCostCenterCode.Enabled = false;
            pnlInformationInLocalCurrency.Visible = false;
            pnlIncludeBalanceUnderBranchCostCenter.Visible = false;
            pnlReportTitle.Visible = false;
            pnlAssetInitialBalance.Visible = false;
            pnlGroupby.Visible = false;
            pnlRetirementType.Visible = false;
            pnlAsOnDate.Visible = false;
            pnlOUInformation.Visible = false;

            hdfChartOfAccountID.Value = objLogin_Information.LoginCompanyChartOfAccountID.ToString();
            txtChartOfAccountCode.Text = objLogin_Information.LoginCompanyChartOfAccountCode;
            txtChartOfAccount.Text = objLogin_Information.LoginCompanyChartOfAccount;

            hdfCompanyID.Value = objLogin_Information.LoginCompanyID.ToString();
            txtCompanyCode.Text = objLogin_Information.LoginCompanyCode;
            txtCompany.Text = objLogin_Information.LoginCompany;
            hdfCalendarID.Value = objLogin_Information.LoginFinancialYearID.ToString();
            hdfPayrollCalendarID.Value = objLogin_Information.LoginPayrollCalendarID.ToString();
            hdfCompanyChartOfAccountID.Value = objLogin_Information.LoginCompanyChartOfAccountID.ToString();

            hdfAIBCompanyID.Value = objLogin_Information.LoginCompanyID.ToString();
            txtAIBCompanyCode.Text = objLogin_Information.LoginCompanyCode;
            txtAIBCompany.Text = objLogin_Information.LoginCompany;

            cmbNatureOfBusiness.SelectedValue = Convert.ToString(objLogin_Information.LoginCompanyNatureID);

            //Depericiation
            if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Depericiation))
            {
                pnlBr1.Visible = true;
                pnlBr2.Visible = true;
                pnlBr3.Visible = false;
                pnlBr4.Visible = true;

                cmbReportType.Enabled = false;
                rqfvReportType.Enabled = false;
                pnlReportType.Visible = false;
                rqfvGeneralLedgerAccountWithoutGrid.Enabled = false;
                pnlCompanyChartOfAccountSelection.Visible = true;

                pnlOption.Visible = false;
                pnlAccountGroup.Enabled = true;
                pnlAccountGroup.Visible = false;
                rqfvAccountGroupCode.Enabled = false;
                pnlAccountSubGroupInformation.Visible = false;
                pnlLedgerGroup.Visible = false;
                pnlGeneralLedgerAccountInformation.Visible = false;
                pnlGeneralLedgerAccountInformationWithoutGrid.Visible = false;
                pnlChequeStatus.Visible = false;
                pnlCostCenterInformation.Visible = false;
                pnlSoftwareSubComponentInformation.Visible = false;
                pnlAccountTypeInformation.Visible = false;
                pnlGeneralLedgerAccountInformationAccountTypeWise.Visible = false;
                pnlOptionYear.Visible = true;
                //Nikhil
                pnlAccountInformation.Visible = false;
                pnlAssetInitialBalance.Visible = false;
                rqfvGLAccount.Enabled = false;
                pnlInformationInLocalCurrency.Visible = false;
                pnlIncludeBalanceUnderBranchCostCenter.Visible = false;
                rqfvCurrency.Enabled = false;
                pnlCurrency.Visible = false;
                pnlGroupby.Visible = false;
                pnlRetirementType.Visible = false;
                pnlOUInformation.Visible = false;
                rqfvOrganizationunit.Enabled = false;
                //Nikhil
                //pnlAsOnDateInformation.Visible = true;
                rqfvChequeStatus.Enabled = false;
                pnlChequeStatus.Visible = false;
                pnlDuration.Visible = true;
                cmbDuration.SelectedValue = "13";
                //cmbDuration.SelectedValue = Convert.ToString(BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.Depericiation, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration));
                Set_Duration_Default_Value();
                pnlAssetInitialBalance.Visible = false;
                pnlReportTitle.Visible = false;
                rqfvSelectLevel.Enabled = false;
                pnlSelectLevel.Visible = false;
                rqfvYearsRecord.Enabled = false;
                pnlShowYearsOfRecord.Visible = false;
                pnlKPIButtons.Visible = false;
                pnlAdvancePaymentRegister.Visible = false;
                pnlIncludeZeroInformation.Visible = false;
                pnlIndividualPages.Visible = false;
                pnlIncludeZeroBalance.Visible = false;
                pnlAssetStatus.Visible = false;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNatureOfBusiness);
            }
            //Debit_Credit_Note
            else if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Debit_Credit_Note))
            {
                pnlBr1.Visible = true;
                pnlBr2.Visible = false;
                pnlBr3.Visible = false;
                pnlBr4.Visible = true;

                cmbReportType.Enabled = false;
                rqfvReportType.Enabled = false;
                pnlReportType.Visible = false;
                rqfvGeneralLedgerAccountWithoutGrid.Enabled = true;
                pnlCompanyChartOfAccountSelection.Visible = true;

                pnlOption.Visible = false;
                pnlPartytype.Visible = false;
                pnlParentCostCenter.Visible = false;
                pnlCostCenterWithSelection.Visible = false;
                pnlCustomerInformation.Visible = false;
                pnlSupplierInformation.Visible = false;
                pnlNonItemBasedInvoice.Visible = false;
                pnlAccountGroup.Enabled = true;
                pnlAccountGroup.Visible = false;
                rqfvAccountGroupCode.Enabled = false;

                //Nikhil
                pnlAccountInformation.Visible = false;
                pnlAssetInitialBalance.Visible = false;
                rqfvGLAccount.Enabled = false;
                pnlInformationInLocalCurrency.Visible = false;
                pnlIncludeBalanceUnderBranchCostCenter.Visible = false;
                rqfvCurrency.Enabled = true;
                pnlCurrency.Visible = true;
                InformationInLocalCurrency();
                pnlAssetInitialBalance.Visible = false;
                pnlGroupby.Visible = false;
                pnlRetirementType.Visible = false;
                pnlOUInformation.Visible = false;
                rqfvOrganizationunit.Enabled = false;
                //Nikhil

                pnlAccountSubGroupInformation.Visible = false;
                pnlLedgerGroup.Visible = false;
                pnlGeneralLedgerAccountInformation.Visible = false;
                pnlGeneralLedgerAccountInformationWithoutGrid.Visible = true;
                pnlChequeStatus.Visible = false;
                pnlCostCenterInformation.Visible = false;
                pnlSoftwareSubComponentInformation.Visible = false;
                pnlAccountTypeInformation.Visible = false;
                pnlGeneralLedgerAccountInformationAccountTypeWise.Visible = false;
                pnlOptionYear.Visible = false;
                rqfvChequeStatus.Enabled = false;
                pnlChequeStatus.Visible = false;
                pnlDuration.Visible = true;
                pnlReportTitle.Visible = false;
                pnlSelectLevel.Visible = false;
                rqfvYearsRecord.Enabled = false;
                pnlShowYearsOfRecord.Visible = false;
                pnlKPIButtons.Visible = false;
                pnlAdvancePaymentRegister.Visible = false;
                pnlIncludeZeroInformation.Visible = false;
                pnlIndividualPages.Visible = false;
                pnlIncludeZeroBalance.Visible = false;
                pnlAssetStatus.Visible = false;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNatureOfBusiness);
            }
            //Asset Initial Balance
            else if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Asset_Initial_Balance))
            {
                pnlBr1.Visible = true;
                pnlBr2.Visible = false;
                pnlBr3.Visible = false;
                pnlBr4.Visible = true;

                cmbReportType.Enabled = false;
                rqfvReportType.Enabled = false;
                pnlReportType.Visible = false;
                rqfvGeneralLedgerAccountWithoutGrid.Enabled = false;
                pnlCompanyChartOfAccountSelection.Visible = false;

                pnlOption.Visible = false;
                pnlPartytype.Visible = false;
                pnlParentCostCenter.Visible = false;
                pnlCostCenterWithSelection.Visible = false;
                pnlCustomerInformation.Visible = false;
                pnlSupplierInformation.Visible = false;
                pnlNonItemBasedInvoice.Visible = false;
                pnlAccountGroup.Enabled = false;
                pnlAccountGroup.Visible = false;
                rqfvAccountGroupCode.Enabled = false;

                //Nikhil
                pnlAccountInformation.Visible = false;
                pnlAssetInitialBalance.Visible = false;
                rqfvGLAccount.Enabled = false;
                pnlInformationInLocalCurrency.Visible = false;
                pnlIncludeBalanceUnderBranchCostCenter.Visible = false;
                //rqfvCurrency.Enabled = true;
                pnlCurrency.Visible = true;
                InformationInLocalCurrency();
                rqfvCurrency.Enabled = false;
                lblCurrency.Font.Bold = false;
                pnlAssetInitialBalance.Visible = true;
                pnlGroupby.Visible = true;
                cmbgroupby.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.Asset_Initial_Balance, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_groupby_sortby);
                pnlRetirementType.Visible = false;
                pnlOUInformation.Visible = false;
                rqfvOrganizationunit.Enabled = false;
                //Nikhil

                pnlAccountSubGroupInformation.Visible = false;
                pnlLedgerGroup.Visible = false;
                pnlGeneralLedgerAccountInformation.Visible = false;
                pnlGeneralLedgerAccountInformationWithoutGrid.Visible = false;
                pnlChequeStatus.Visible = false;
                pnlCostCenterInformation.Visible = false;
                pnlSoftwareSubComponentInformation.Visible = false;
                pnlAccountTypeInformation.Visible = false;
                pnlGeneralLedgerAccountInformationAccountTypeWise.Visible = false;
                pnlOptionYear.Visible = false;
                rqfvChequeStatus.Enabled = false;
                pnlChequeStatus.Visible = false;
                pnlDuration.Visible = false;
                pnlReportTitle.Visible = false;
                pnlSelectLevel.Visible = false;
                rqfvYearsRecord.Enabled = false;
                pnlShowYearsOfRecord.Visible = false;
                pnlKPIButtons.Visible = false;
                pnlAdvancePaymentRegister.Visible = false;
                pnlIncludeZeroInformation.Visible = false;
                pnlIndividualPages.Visible = false;
                pnlIncludeZeroBalance.Visible = false;
                pnlAssetStatus.Visible = false;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNatureOfBusiness);
            }
            //Assets
            else if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Assets))
            {
                pnlBr1.Visible = true;
                pnlBr2.Visible = false;
                pnlBr3.Visible = false;
                pnlBr4.Visible = true;

                cmbReportType.Enabled = false;
                rqfvReportType.Enabled = false;
                pnlReportType.Visible = false;
                rqfvGeneralLedgerAccountWithoutGrid.Enabled = false;
                pnlCompanyChartOfAccountSelection.Visible = false;

                pnlOption.Visible = false;
                pnlPartytype.Visible = false;
                pnlParentCostCenter.Visible = false;
                pnlCostCenterWithSelection.Visible = false;
                pnlCustomerInformation.Visible = false;
                pnlSupplierInformation.Visible = false;
                pnlNonItemBasedInvoice.Visible = false;
                pnlAccountGroup.Enabled = false;
                pnlAccountGroup.Visible = false;
                rqfvAccountGroupCode.Enabled = false;

                //Nikhil
                pnlAccountInformation.Visible = false;
                pnlAssetInitialBalance.Visible = false;
                rqfvGLAccount.Enabled = false;
                pnlInformationInLocalCurrency.Visible = false;
                pnlIncludeBalanceUnderBranchCostCenter.Visible = false;
                //rqfvCurrency.Enabled = true;
                pnlCurrency.Visible = true;
                InformationInLocalCurrency();
                rqfvCurrency.Enabled = false;
                lblCurrency.Font.Bold = false;
                pnlAssetInitialBalance.Visible = true;
                pnlGroupby.Visible = true;
                cmbgroupby.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.Asset_Initial_Balance, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_groupby_sortby);
                pnlRetirementType.Visible = false;
                pnlOUInformation.Visible = false;
                rqfvOrganizationunit.Enabled = false;
                //Nikhil

                pnlAccountSubGroupInformation.Visible = false;
                pnlLedgerGroup.Visible = false;
                pnlGeneralLedgerAccountInformation.Visible = false;
                pnlGeneralLedgerAccountInformationWithoutGrid.Visible = false;
                pnlChequeStatus.Visible = false;
                pnlCostCenterInformation.Visible = false;
                pnlSoftwareSubComponentInformation.Visible = false;
                pnlAccountTypeInformation.Visible = false;
                pnlGeneralLedgerAccountInformationAccountTypeWise.Visible = false;
                pnlOptionYear.Visible = false;
                rqfvChequeStatus.Enabled = false;
                pnlChequeStatus.Visible = false;
                pnlDuration.Visible = true;
                cmbDuration.SelectedValue = "13";
                //cmbDuration.SelectedValue = Convert.ToString(BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.Depericiation, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration));
                Set_Duration_Default_Value();
                pnlReportTitle.Visible = false;
                pnlSelectLevel.Visible = false;
                rqfvYearsRecord.Enabled = false;
                pnlShowYearsOfRecord.Visible = false;
                pnlKPIButtons.Visible = false;
                pnlAdvancePaymentRegister.Visible = false;
                pnlIncludeZeroInformation.Visible = false;
                pnlIndividualPages.Visible = false;
                pnlIncludeZeroBalance.Visible = false;
                pnlAssetStatus.Visible = true;
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAssetStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_fi_aa_disposaltype, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, false, true);

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNatureOfBusiness);
            }
            //Asset Depriciation
            else if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Asset_Depriciation))
            {
                pnlBr1.Visible = true;
                pnlBr2.Visible = false;
                pnlBr3.Visible = false;
                pnlBr4.Visible = true;

                cmbReportType.Enabled = false;
                rqfvReportType.Enabled = false;
                pnlReportType.Visible = false;
                rqfvGeneralLedgerAccountWithoutGrid.Enabled = false;
                pnlCompanyChartOfAccountSelection.Visible = false;

                pnlOption.Visible = false;
                pnlPartytype.Visible = false;
                pnlParentCostCenter.Visible = false;
                pnlCostCenterWithSelection.Visible = false;
                pnlCustomerInformation.Visible = false;
                pnlSupplierInformation.Visible = false;
                pnlNonItemBasedInvoice.Visible = false;
                pnlAccountGroup.Enabled = false;
                pnlAccountGroup.Visible = false;
                rqfvAccountGroupCode.Enabled = false;

                //Nikhil
                pnlAccountInformation.Visible = false;
                pnlAssetInitialBalance.Visible = false;
                rqfvGLAccount.Enabled = false;
                pnlInformationInLocalCurrency.Visible = false;
                pnlIncludeBalanceUnderBranchCostCenter.Visible = false;
                //rqfvCurrency.Enabled = true;
                pnlCurrency.Visible = true;
                InformationInLocalCurrency();
                rqfvCurrency.Enabled = false;
                lblCurrency.Font.Bold = false;
                pnlAssetInitialBalance.Visible = true;
                pnlGroupby.Visible = false;
                //cmbgroupby.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.Asset_Initial_Balance, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_groupby_sortby);
                pnlRetirementType.Visible = false;
                pnlOUInformation.Visible = false;
                rqfvOrganizationunit.Enabled = false;
                //Nikhil

                pnlAccountSubGroupInformation.Visible = false;
                pnlLedgerGroup.Visible = false;
                pnlGeneralLedgerAccountInformation.Visible = false;
                pnlGeneralLedgerAccountInformationWithoutGrid.Visible = false;
                pnlChequeStatus.Visible = false;
                pnlCostCenterInformation.Visible = false;
                pnlSoftwareSubComponentInformation.Visible = false;
                pnlAccountTypeInformation.Visible = false;
                pnlGeneralLedgerAccountInformationAccountTypeWise.Visible = false;
                pnlOptionYear.Visible = false;
                rqfvChequeStatus.Enabled = false;
                pnlChequeStatus.Visible = false;
                pnlDuration.Visible = true;
                cmbDuration.SelectedValue = "13";
                //cmbDuration.SelectedValue = Convert.ToString(BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.Depericiation, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration));
                Set_Duration_Default_Value();
                pnlReportTitle.Visible = false;
                pnlSelectLevel.Visible = false;
                rqfvYearsRecord.Enabled = false;
                pnlShowYearsOfRecord.Visible = false;
                pnlKPIButtons.Visible = false;
                pnlAdvancePaymentRegister.Visible = false;
                pnlIncludeZeroInformation.Visible = false;
                pnlIndividualPages.Visible = false;
                pnlIncludeZeroBalance.Visible = false;
                pnlAssetStatus.Visible = false;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNatureOfBusiness);
            }
            //Asset Assignmetn
            else if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Asset_Assignment))
            {
                pnlBr1.Visible = true;
                pnlBr2.Visible = false;
                pnlBr3.Visible = false;
                pnlBr4.Visible = true;

                cmbReportType.Enabled = false;
                rqfvReportType.Enabled = false;
                pnlReportType.Visible = false;
                rqfvGeneralLedgerAccountWithoutGrid.Enabled = false;
                pnlCompanyChartOfAccountSelection.Visible = false;

                pnlOption.Visible = false;
                pnlPartytype.Visible = false;
                pnlParentCostCenter.Visible = false;
                pnlCostCenterWithSelection.Visible = false;
                pnlCustomerInformation.Visible = false;
                pnlSupplierInformation.Visible = false;
                pnlNonItemBasedInvoice.Visible = false;
                pnlAccountGroup.Enabled = false;
                pnlAccountGroup.Visible = false;
                rqfvAccountGroupCode.Enabled = false;

                //Nikhil
                pnlAccountInformation.Visible = false;
                pnlAssetInitialBalance.Visible = false;
                rqfvGLAccount.Enabled = false;
                pnlInformationInLocalCurrency.Visible = false;
                pnlIncludeBalanceUnderBranchCostCenter.Visible = false;
                //rqfvCurrency.Enabled = true;
                pnlCurrency.Visible = true;
                InformationInLocalCurrency();
                rqfvCurrency.Enabled = false;
                lblCurrency.Font.Bold = false;
                pnlAssetInitialBalance.Visible = true;
                pnlGroupby.Visible = false;
                pnlRetirementType.Visible = false;
                pnlAsOnDate.Visible = true;
                dtpAsOnDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
                //Set_Calendar_Property(txtAsOnDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));

                //cmbgroupby.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.Asset_Initial_Balance, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_groupby_sortby);
                pnlOUInformation.Visible = false;
                rqfvOrganizationunit.Enabled = false;
                //Nikhil

                pnlAccountSubGroupInformation.Visible = false;
                pnlLedgerGroup.Visible = false;
                pnlGeneralLedgerAccountInformation.Visible = false;
                pnlGeneralLedgerAccountInformationWithoutGrid.Visible = false;
                pnlChequeStatus.Visible = false;
                pnlCostCenterInformation.Visible = false;
                pnlSoftwareSubComponentInformation.Visible = false;
                pnlAccountTypeInformation.Visible = false;
                pnlGeneralLedgerAccountInformationAccountTypeWise.Visible = false;
                pnlOptionYear.Visible = false;
                rqfvChequeStatus.Enabled = false;
                pnlChequeStatus.Visible = false;
                pnlDuration.Visible = false; cmbDuration.SelectedValue = "13";
                //cmbDuration.SelectedValue = Convert.ToString(BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.Depericiation, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_duration));
                Set_Duration_Default_Value();
                pnlReportTitle.Visible = false;
                pnlSelectLevel.Visible = false;
                rqfvYearsRecord.Enabled = false;
                pnlShowYearsOfRecord.Visible = false;
                pnlKPIButtons.Visible = false;
                pnlAdvancePaymentRegister.Visible = false;
                pnlIncludeZeroInformation.Visible = false;
                pnlIndividualPages.Visible = false;
                pnlIncludeZeroBalance.Visible = false;
                pnlAssetStatus.Visible = false;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNatureOfBusiness);
            }
            //Asset Disposal
            else if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Asset_Disposal))
            {
                pnlBr1.Visible = true;
                pnlBr2.Visible = false;
                pnlBr3.Visible = false;
                pnlBr4.Visible = true;

                cmbReportType.Enabled = false;
                rqfvReportType.Enabled = false;
                pnlReportType.Visible = false;
                rqfvGeneralLedgerAccountWithoutGrid.Enabled = false;
                pnlCompanyChartOfAccountSelection.Visible = false;

                pnlOption.Visible = false;
                pnlPartytype.Visible = false;
                pnlParentCostCenter.Visible = false;
                pnlCostCenterWithSelection.Visible = false;
                pnlCustomerInformation.Visible = false;
                pnlSupplierInformation.Visible = false;
                pnlNonItemBasedInvoice.Visible = false;
                pnlAccountGroup.Enabled = false;
                pnlAccountGroup.Visible = false;
                rqfvAccountGroupCode.Enabled = false;

                //Nikhil
                pnlAccountInformation.Visible = false;
                pnlAssetInitialBalance.Visible = false;
                rqfvGLAccount.Enabled = false;
                pnlInformationInLocalCurrency.Visible = false;
                pnlIncludeBalanceUnderBranchCostCenter.Visible = false;
                //rqfvCurrency.Enabled = true;
                pnlCurrency.Visible = true;
                InformationInLocalCurrency();
                rqfvCurrency.Enabled = false;
                lblCurrency.Font.Bold = false;
                pnlAssetInitialBalance.Visible = true;
                pnlGroupby.Visible = false;
                //cmbgroupby.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.Asset_Initial_Balance, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_groupby_sortby);
                pnlRetirementType.Visible = true;
                cmbRetirementType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_ACC_Account, BL_Common.Common.Enum_SoftwareSubComponent.Auto_fi_aa_retirementtype);
                pnlOUInformation.Visible = false;
                rqfvOrganizationunit.Enabled = false;
                //Nikhil

                pnlAccountSubGroupInformation.Visible = false;
                pnlLedgerGroup.Visible = false;
                pnlGeneralLedgerAccountInformation.Visible = false;
                pnlGeneralLedgerAccountInformationWithoutGrid.Visible = false;
                pnlChequeStatus.Visible = false;
                pnlCostCenterInformation.Visible = false;
                pnlSoftwareSubComponentInformation.Visible = false;
                pnlAccountTypeInformation.Visible = false;
                pnlGeneralLedgerAccountInformationAccountTypeWise.Visible = false;
                pnlOptionYear.Visible = false;
                rqfvChequeStatus.Enabled = false;
                pnlChequeStatus.Visible = false;
                pnlDuration.Visible = true;
                Set_Duration_Default_Value();
                pnlReportTitle.Visible = false;
                pnlSelectLevel.Visible = false;
                rqfvYearsRecord.Enabled = false;
                pnlShowYearsOfRecord.Visible = false;
                pnlKPIButtons.Visible = false;
                pnlAdvancePaymentRegister.Visible = false;
                pnlIncludeZeroInformation.Visible = false;
                pnlIndividualPages.Visible = false;
                pnlIncludeZeroBalance.Visible = false;
                pnlAssetStatus.Visible = false;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNatureOfBusiness);
            }
            //else if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Asset_Initial_Balance))
            //{
            //    pnlBr1.Visible = true;
            //    pnlBr2.Visible = false;
            //    pnlBr3.Visible = false;
            //    pnlBr4.Visible = true;

            //    cmbReportType.Enabled = false;
            //    rqfvReportType.Enabled = false;
            //    pnlReportType.Visible = false;
            //    rqfvGeneralLedgerAccountWithoutGrid.Enabled = false;
            //    pnlCompanyChartOfAccountSelection.Visible = false;

            //    pnlOption.Visible = false;
            //    pnlPartytype.Visible = false;
            //    pnlParentCostCenter.Visible = false;
            //    pnlCostCenterWithSelection.Visible = false;
            //    pnlCustomerInformation.Visible = false;
            //    pnlSupplierInformation.Visible = false;
            //    pnlAccountGroup.Enabled = false;
            //    pnlAccountGroup.Visible = false;
            //    rqfvAccountGroupCode.Enabled = false;

            //    //Nikhil
            //    pnlAccountInformation.Visible = false;
            //    pnlAssetInitialBalance.Visible = true;
            //    rqfvGLAccount.Enabled = false;
            //    pnlInformationInLocalCurrency.Visible = false;
            //    pnlIncludeBalanceUnderBranchCostCenter.Visible = false;
            //    rqfvCurrency.Enabled = true;
            //    pnlCurrency.Visible = true;
            //    //Nikhil

            //    pnlAccountSubGroupInformation.Visible = false;
            //    pnlLedgerGroup.Visible = false;
            //    pnlGeneralLedgerAccountInformation.Visible = false;
            //    pnlGeneralLedgerAccountInformationWithoutGrid.Visible = true;
            //    pnlChequeStatus.Visible = false;
            //    pnlCostCenterInformation.Visible = false;
            //    pnlSoftwareSubComponentInformation.Visible = false;
            //    pnlAccountTypeInformation.Visible = false;
            //    pnlGeneralLedgerAccountInformationAccountTypeWise.Visible = false;
            //    pnlOptionYear.Visible = false;
            //    rqfvChequeStatus.Enabled = false;
            //    pnlChequeStatus.Visible = false;
            //    pnlDuration.Visible = true;
            //    pnlReportTitle.Visible = false;
            //    pnlSelectLevel.Visible = false;
            //    pnlIncludeZeroInformation.Visible = false;
            //    pnlIndividualPages.Visible = false;
            //    pnlIncludeZeroBalance.Visible = false;

            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNatureOfBusiness);
            //}
            else if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Pending_Advance_Debit_Credit_Note))
            {
                pnlBr1.Visible = true;
                pnlBr2.Visible = false;
                pnlBr3.Visible = false;
                pnlBr4.Visible = true;

                cmbReportType.Enabled = false;
                rqfvReportType.Enabled = false;
                pnlReportType.Visible = false;
                rqfvGeneralLedgerAccountWithoutGrid.Enabled = false;
                pnlCompanyChartOfAccountSelection.Visible = false;

                pnlOption.Visible = false;
                pnlPartytype.Visible = true;

                pnlParentCostCenter.Visible = false;
                pnlCostCenterWithSelection.Visible = false;
                pnlCustomerInformation.Visible = false;
                pnlSupplierInformation.Visible = false;
                pnlNonItemBasedInvoice.Visible = false;
                pnlAccountGroup.Enabled = false;
                pnlAccountGroup.Visible = false;
                rqfvAccountGroupCode.Enabled = false;

                //Nikhil
                pnlAccountInformation.Visible = false;
                pnlAssetInitialBalance.Visible = false;
                rqfvGLAccount.Enabled = false;
                pnlInformationInLocalCurrency.Visible = false;
                pnlIncludeBalanceUnderBranchCostCenter.Visible = false;
                rqfvCurrency.Enabled = false;
                pnlCurrency.Visible = false;
                pnlAssetInitialBalance.Visible = false;
                pnlGroupby.Visible = false;
                pnlRetirementType.Visible = false;
                pnlOUInformation.Visible = false;
                rqfvOrganizationunit.Enabled = false;
                //Nikhil

                pnlAccountSubGroupInformation.Visible = false;
                pnlLedgerGroup.Visible = false;
                pnlGeneralLedgerAccountInformation.Visible = false;
                pnlGeneralLedgerAccountInformationWithoutGrid.Visible = false;
                pnlChequeStatus.Visible = false;
                pnlCostCenterInformation.Visible = false;
                pnlSoftwareSubComponentInformation.Visible = false;
                pnlAccountTypeInformation.Visible = false;
                pnlGeneralLedgerAccountInformationAccountTypeWise.Visible = false;
                pnlOptionYear.Visible = false;
                rqfvChequeStatus.Enabled = false;
                pnlChequeStatus.Visible = false;
                pnlDuration.Visible = true;
                pnlReportTitle.Visible = false;
                pnlSelectLevel.Visible = false;
                rqfvYearsRecord.Enabled = false;
                pnlShowYearsOfRecord.Visible = false;
                pnlKPIButtons.Visible = false;
                pnlAdvancePaymentRegister.Visible = false;
                pnlIncludeZeroInformation.Visible = false;
                pnlIndividualPages.Visible = false;
                pnlIncludeZeroBalance.Visible = false;
                pnlAssetStatus.Visible = false;

                rqfvReportType.Enabled = false;
                rqfvChartOfAccount.Enabled = false;
                rqfvAccountSubGroup.Enabled = false;
                rqfvGeneralLedgerAccount.Enabled = false;
                rqfvSelectionTypeAccountSubGroup.Enabled = false;
                rqfvSelectionTypeGeneralLedgerAccount.Enabled = false;
                rqfvGeneralLedgerAccountWithoutGrid.Enabled = false;
                rqfvChequeStatus.Enabled = false;
                rqfvSelectLevel.Enabled = false;

                setPartyTypeInformation();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNatureOfBusiness);
            }





            //Balance_Sheet
            else if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Balance_Sheet))
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReportType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.Balance_Sheet, objLogin_Information.LoginLanguageID, false);
                cmbReportType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(e.Node.Value), BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType);

                pnlBr1.Visible = true;
                pnlBr2.Visible = false;
                pnlBr3.Visible = false;
                pnlBr4.Visible = true;

                pnlReportType.Visible = true;
                cmbReportType.Enabled = true;
                rqfvReportType.Enabled = true;
                rqfvGeneralLedgerAccountWithoutGrid.Enabled = false;
                pnlCompanyChartOfAccountSelection.Visible = true;

                pnlOption.Visible = false;
                pnlPartytype.Visible = false;
                pnlParentCostCenter.Visible = false;
                pnlCostCenterWithSelection.Visible = false;
                pnlCustomerInformation.Visible = false;
                pnlSupplierInformation.Visible = false;
                pnlNonItemBasedInvoice.Visible = false;
                pnlAccountGroup.Enabled = true;
                pnlAccountGroup.Visible = false;
                rqfvAccountGroupCode.Enabled = false;

                //Nikhil
                pnlAccountInformation.Visible = false;
                pnlAssetInitialBalance.Visible = false;
                rqfvGLAccount.Enabled = false;
                pnlInformationInLocalCurrency.Visible = false;
                pnlIncludeBalanceUnderBranchCostCenter.Visible = false;
                rqfvCurrency.Enabled = false;
                pnlCurrency.Visible = false;
                pnlAssetInitialBalance.Visible = false;
                pnlGroupby.Visible = false;
                pnlRetirementType.Visible = false;
                pnlOUInformation.Visible = false;
                rqfvOrganizationunit.Enabled = false;
                //Nikhil

                pnlAccountSubGroupInformation.Visible = false;
                pnlLedgerGroup.Visible = false;
                pnlGeneralLedgerAccountInformation.Visible = false;
                pnlGeneralLedgerAccountInformationWithoutGrid.Visible = false;
                pnlChequeStatus.Visible = false;
                pnlCostCenterInformation.Visible = false;
                pnlSoftwareSubComponentInformation.Visible = false;
                pnlAccountTypeInformation.Visible = false;
                pnlGeneralLedgerAccountInformationAccountTypeWise.Visible = false;
                pnlOptionYear.Visible = false;
                //pnlAsOnDateInformation.Visible = true;
                rqfvChequeStatus.Enabled = false;
                pnlChequeStatus.Visible = false;
                pnlDuration.Visible = true;
                cmbDuration.SelectedValue = "13";
                //cmbDuration.SelectedValue = Convert.ToString(BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.Balance_Sheet, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration));
                Set_Duration_Default_Value();

                pnlReportTitle.Visible = false;
                rqfvSelectLevel.Enabled = true;
                pnlSelectLevel.Visible = true;
                rqfvYearsRecord.Enabled = false;
                pnlShowYearsOfRecord.Visible = false;
                pnlKPIButtons.Visible = false;
                pnlAdvancePaymentRegister.Visible = false;
                txtSelectLevel.Text = "4";
                pnlIncludeZeroInformation.Visible = true;
                pnlIndividualPages.Visible = true;
                pnlIncludeZeroBalance.Visible = false;
                pnlAssetStatus.Visible = false;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNatureOfBusiness);
            }
            //Income_Expenditure
            else if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Income_Expenditure))
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReportType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.Income_Expenditure, objLogin_Information.LoginLanguageID, false);
                cmbReportType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(e.Node.Value), BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType);

                pnlBr1.Visible = true;
                pnlBr2.Visible = false;
                pnlBr3.Visible = false;
                pnlBr4.Visible = true;

                pnlReportType.Visible = true;
                cmbReportType.Enabled = true;
                rqfvReportType.Enabled = true;
                rqfvGeneralLedgerAccountWithoutGrid.Enabled = false;
                pnlCompanyChartOfAccountSelection.Visible = true;

                pnlOption.Visible = false;
                pnlPartytype.Visible = false;
                pnlParentCostCenter.Visible = false;
                pnlCostCenterWithSelection.Visible = false;
                pnlCustomerInformation.Visible = false;
                pnlSupplierInformation.Visible = false;
                pnlNonItemBasedInvoice.Visible = false;
                pnlAccountGroup.Enabled = true;
                pnlAccountGroup.Visible = false;
                rqfvAccountGroupCode.Enabled = false;

                //Nikhil
                pnlAccountInformation.Visible = false;
                pnlAssetInitialBalance.Visible = false;
                rqfvGLAccount.Enabled = false;
                pnlInformationInLocalCurrency.Visible = false;
                pnlIncludeBalanceUnderBranchCostCenter.Visible = false;
                rqfvCurrency.Enabled = false;
                pnlCurrency.Visible = false;
                pnlAssetInitialBalance.Visible = false;
                pnlGroupby.Visible = false;
                pnlRetirementType.Visible = false;
                pnlOUInformation.Visible = false;
                rqfvOrganizationunit.Enabled = false;
                //Nikhil

                pnlAccountSubGroupInformation.Visible = false;
                pnlLedgerGroup.Visible = false;
                pnlGeneralLedgerAccountInformation.Visible = false;
                pnlGeneralLedgerAccountInformationWithoutGrid.Visible = false;
                pnlChequeStatus.Visible = false;
                pnlCostCenterInformation.Visible = false;
                pnlSoftwareSubComponentInformation.Visible = false;
                pnlAccountTypeInformation.Visible = false;
                pnlGeneralLedgerAccountInformationAccountTypeWise.Visible = false;
                pnlOptionYear.Visible = false;
                rqfvChequeStatus.Enabled = false;
                pnlChequeStatus.Visible = false;
                pnlDuration.Visible = true;
                pnlReportTitle.Visible = false;
                rqfvSelectLevel.Enabled = true;
                pnlSelectLevel.Visible = true;
                rqfvYearsRecord.Enabled = false;
                pnlShowYearsOfRecord.Visible = false;
                pnlKPIButtons.Visible = false;
                pnlAdvancePaymentRegister.Visible = false;
                pnlIncludeZeroInformation.Visible = true;
                pnlIncludeZeroBalance.Visible = false;
                pnlAssetStatus.Visible = false;

                ReportType_Income_Expenditure_Change();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNatureOfBusiness);
            }
            //Trial_Balance
            else if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Trial_Balance))
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReportType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.Trial_Balance, objLogin_Information.LoginLanguageID, false);
                cmbReportType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(e.Node.Value), BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType);

                pnlBr1.Visible = true;
                pnlBr2.Visible = false;
                pnlBr3.Visible = false;
                pnlBr4.Visible = true;

                pnlReportType.Visible = true;
                cmbReportType.Enabled = true;
                rqfvReportType.Enabled = true;
                rqfvGeneralLedgerAccountWithoutGrid.Enabled = false;
                pnlCompanyChartOfAccountSelection.Visible = true;

                pnlOption.Visible = false;
                pnlPartytype.Visible = false;
                pnlParentCostCenter.Visible = false;
                pnlCostCenterWithSelection.Visible = false;
                pnlCustomerInformation.Visible = false;
                pnlSupplierInformation.Visible = false;
                pnlNonItemBasedInvoice.Visible = false;
                pnlAccountGroup.Enabled = true;
                pnlAccountGroup.Visible = false;
                rqfvAccountGroupCode.Enabled = false;

                //Nikhil
                pnlAccountInformation.Visible = false;
                pnlAssetInitialBalance.Visible = false;
                rqfvGLAccount.Enabled = false;
                pnlInformationInLocalCurrency.Visible = true;
                pnlIncludeBalanceUnderBranchCostCenter.Visible = false;

                pnlCurrency.Visible = true;
                InformationInLocalCurrency();
                pnlAssetInitialBalance.Visible = false;
                pnlGroupby.Visible = false;
                pnlRetirementType.Visible = false;
                pnlOUInformation.Visible = false;
                rqfvOrganizationunit.Enabled = false;
                //Nikhil

                pnlAccountSubGroupInformation.Visible = false;
                pnlLedgerGroup.Visible = false;
                pnlGeneralLedgerAccountInformation.Visible = false;
                pnlGeneralLedgerAccountInformationWithoutGrid.Visible = false;
                pnlChequeStatus.Visible = false;
                pnlCostCenterInformation.Visible = false;
                pnlSoftwareSubComponentInformation.Visible = false;
                pnlAccountTypeInformation.Visible = false;
                pnlGeneralLedgerAccountInformationAccountTypeWise.Visible = false;
                pnlOptionYear.Visible = false;
                rqfvChequeStatus.Enabled = false;
                pnlChequeStatus.Visible = false;
                pnlDuration.Visible = true;
                pnlReportTitle.Visible = false;
                rqfvSelectLevel.Enabled = true;
                pnlSelectLevel.Visible = true;
                rqfvYearsRecord.Enabled = false;
                pnlShowYearsOfRecord.Visible = false;
                pnlKPIButtons.Visible = false;
                pnlAdvancePaymentRegister.Visible = false;
                pnlIncludeZeroInformation.Visible = true;
                pnlIndividualPages.Visible = true;
                pnlIncludeZeroBalance.Visible = false;
                pnlAssetStatus.Visible = false;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNatureOfBusiness);
            }
            //Account_Cash_Flow
            //Account_Day_Book
            else if (
                Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Account_Cash_Flow)
                || Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Account_Day_Book)
                )
            {
                pnlBr1.Visible = true;
                pnlBr2.Visible = true;
                pnlBr3.Visible = false;
                pnlBr4.Visible = true;

                cmbReportType.Enabled = false;
                rqfvReportType.Enabled = false;
                pnlReportType.Visible = false;
                rqfvGeneralLedgerAccountWithoutGrid.Enabled = false;
                pnlCompanyChartOfAccountSelection.Visible = true;

                pnlOption.Visible = false;
                pnlPartytype.Visible = false;
                pnlParentCostCenter.Visible = false;
                pnlCostCenterWithSelection.Visible = false;
                pnlCustomerInformation.Visible = false;
                pnlSupplierInformation.Visible = false;
                pnlNonItemBasedInvoice.Visible = false;
                pnlAccountGroup.Enabled = true;
                pnlAccountGroup.Visible = false;
                rqfvAccountGroupCode.Enabled = false;

                //Nikhil
                pnlAccountInformation.Visible = false;
                pnlAssetInitialBalance.Visible = false;
                rqfvGLAccount.Enabled = false;
                pnlInformationInLocalCurrency.Visible = false;
                pnlIncludeBalanceUnderBranchCostCenter.Visible = false;
                rqfvCurrency.Enabled = false;
                pnlCurrency.Visible = false;
                pnlAssetInitialBalance.Visible = false;
                pnlGroupby.Visible = false;
                pnlRetirementType.Visible = false;
                pnlOUInformation.Visible = false;
                rqfvOrganizationunit.Enabled = false;
                //Nikhil

                pnlAccountSubGroupInformation.Visible = false;
                pnlLedgerGroup.Visible = false;
                pnlGeneralLedgerAccountInformation.Visible = false;

                if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Account_Day_Book))
                {
                    rqfvGeneralLedgerAccountWithoutGrid.Enabled = true;
                    pnlGeneralLedgerAccountInformationWithoutGrid.Visible = true;
                    pnlSoftwareSubComponentInformation.Visible = true;
                    pnlGeneralLedgerAccountInformationAccountTypeWise.Visible = false;
                }
                else
                {
                    rqfvGeneralLedgerAccountWithoutGrid.Enabled = false;
                    pnlGeneralLedgerAccountInformationWithoutGrid.Visible = false;
                    pnlSoftwareSubComponentInformation.Visible = false;
                    pnlGeneralLedgerAccountInformationAccountTypeWise.Visible = true;
                }
                pnlAccountTypeInformation.Visible = true;
                pnlChequeStatus.Visible = false;
                pnlCostCenterInformation.Visible = false;
                pnlOptionYear.Visible = false;
                rqfvChequeStatus.Enabled = false;
                pnlChequeStatus.Visible = false;
                pnlDuration.Visible = true;
                pnlReportTitle.Visible = false;
                rqfvSelectLevel.Enabled = false;
                pnlSelectLevel.Visible = false;
                rqfvYearsRecord.Enabled = false;
                pnlShowYearsOfRecord.Visible = false;
                pnlKPIButtons.Visible = false;
                pnlAdvancePaymentRegister.Visible = false;
                pnlIncludeZeroInformation.Visible = false;
                pnlIndividualPages.Visible = false;
                pnlIncludeZeroBalance.Visible = false;
                pnlAssetStatus.Visible = false;

                AccountTypeChanged();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNatureOfBusiness);
            }
            //Cost_Center_Statement
            //else if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Cost_Center_Statement))
            //{
            //    pnlBr1.Visible = true;
            //    pnlBr2.Visible = false;
            //    pnlBr3.Visible = false;
            //    pnlBr4.Visible = true;

            //    cmbReportType.Enabled = false;
            //    rqfvReportType.Enabled = false;
            //    pnlReportType.Visible = false;
            //    rqfvGeneralLedgerAccountWithoutGrid.Enabled = false;
            //    pnlCompanyChartOfAccountSelection.Visible = true;

            //    pnlOption.Visible = false;
            //    pnlPartytype.Visible = false;
            //    pnlCustomerInformation.Visible = false;
            //    pnlSupplierInformation.Visible = false;

            //    pnlAccountGroup.Enabled = true;
            //    pnlAccountGroup.Visible = false;
            //    rqfvAccountGroupCode.Enabled = false;

            //    //Nikhil
            //    pnlAccountInformation.Visible = false;
            //    pnlAssetInitialBalance.Visible = false;
            //    rqfvGLAccount.Enabled = false;
            //    pnlInformationInLocalCurrency.Visible = false;
            //    rqfvCurrency.Enabled = false;
            //    pnlCurrency.Visible = false;
            //    //Nikhil

            //    pnlAccountSubGroupInformation.Visible = false;
            //    pnlLedgerGroup.Visible = false;
            //    pnlGeneralLedgerAccountInformation.Visible = false;
            //    pnlGeneralLedgerAccountInformationWithoutGrid.Visible = false;
            //    pnlChequeStatus.Visible = false;
            //    pnlCostCenterInformation.Visible = false;
            //    pnlSoftwareSubComponentInformation.Visible = false;
            //    pnlAccountTypeInformation.Visible = false;
            //    pnlGeneralLedgerAccountInformationAccountTypeWise.Visible = false;
            //    pnlOptionYear.Visible = false;
            //    rqfvChequeStatus.Enabled = false;
            //    pnlChequeStatus.Visible = false;
            //    pnlDuration.Visible = true;
            //    pnlReportTitle.Visible = false;
            //    rqfvSelectLevel.Enabled = false;
            //    pnlSelectLevel.Visible = false;
            //    pnlIncludeZeroInformation.Visible = true;
            //    pnlIndividualPages.Visible = false;
            //    pnlIncludeZeroBalance.Visible = false;

            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNatureOfBusiness);
            //}
            //Ledger_Statement
            else if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Ledger_Statement))
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReportType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.Ledger_Statement, objLogin_Information.LoginLanguageID, false);
                cmbReportType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(e.Node.Value), BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType);

                pnlBr1.Visible = true;
                pnlBr2.Visible = true;
                pnlBr3.Visible = false;
                pnlBr4.Visible = true;

                pnlReportType.Visible = true;
                cmbReportType.Enabled = true;
                rqfvReportType.Enabled = true;
                rqfvGeneralLedgerAccountWithoutGrid.Enabled = false;
                pnlCompanyChartOfAccountSelection.Visible = true;

                pnlAccountGroup.Visible = true;
                pnlOption.Visible = true;
                optAccountGroup.Checked = false;
                optGeneralLedger.Checked = true;
                Group_GLChanged();

                //Nikhil
                pnlAccountInformation.Visible = false;
                pnlAssetInitialBalance.Visible = false;
                rqfvGLAccount.Enabled = false;
                pnlInformationInLocalCurrency.Visible = true;
                pnlIncludeBalanceUnderBranchCostCenter.Visible = false;

                pnlCurrency.Visible = true;
                InformationInLocalCurrency();
                pnlAssetInitialBalance.Visible = false;
                pnlGroupby.Visible = false;
                pnlRetirementType.Visible = false;
                pnlOUInformation.Visible = false;
                rqfvOrganizationunit.Enabled = false;
                //Nikhil

                pnlPartytype.Visible = false;
                pnlParentCostCenter.Visible = false;
                pnlCostCenterWithSelection.Visible = false;
                pnlCustomerInformation.Visible = false;
                pnlSupplierInformation.Visible = false;
                pnlNonItemBasedInvoice.Visible = false;
                pnlAccountGroup.Enabled = true;
                pnlAccountGroup.Visible = true;
                rqfvAccountGroupCode.Enabled = false;

                pnlAccountSubGroupInformation.Visible = false;
                pnlGeneralLedgerAccountInformation.Visible = true;
                pnlGeneralLedgerAccountInformationWithoutGrid.Visible = false;
                pnlChequeStatus.Visible = false;
                pnlCostCenterInformation.Visible = false;
                pnlSoftwareSubComponentInformation.Visible = false;
                pnlAccountTypeInformation.Visible = false;
                pnlGeneralLedgerAccountInformationAccountTypeWise.Visible = false;
                pnlOptionYear.Visible = false;
                rqfvChequeStatus.Enabled = false;
                pnlChequeStatus.Visible = false;
                pnlDuration.Visible = true;
                pnlReportTitle.Visible = false;
                rqfvSelectLevel.Enabled = false;
                pnlSelectLevel.Visible = false;
                rqfvYearsRecord.Enabled = false;
                pnlShowYearsOfRecord.Visible = false;
                pnlKPIButtons.Visible = false;
                pnlAdvancePaymentRegister.Visible = false;
                pnlIncludeZeroInformation.Visible = true;
                pnlIndividualPages.Visible = true;
                pnlIncludeZeroBalance.Visible = false;
                pnlAssetStatus.Visible = false;
                //  trAccount.Visible = true;
                txtGeneralLedgerAccountCode.Enabled = true;
                imgbtnGeneralLedgerAccount.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGeneralLedgerAccountCode);

            }
            //Yearly_Summary_Activity
            //Account_Balance_Comparision
            //Account_Balance_Age
            //Account_Balance
            //Account_Breakdown
            else if (
                Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Yearly_Summary_Activity)
                || Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Account_Balance)
                || Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Account_Breakdown)
                )
            {
                pnlBr1.Visible = true;
                pnlBr2.Visible = true;
                pnlBr3.Visible = false;
                pnlBr4.Visible = true;
                pnlAccountGroup.Enabled = true;
                rqfvGeneralLedgerAccountWithoutGrid.Enabled = false;

                if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Account_Balance))
                {
                    pnlReportType.Visible = true;
                    cmbReportType.Enabled = true;
                    rqfvReportType.Enabled = true;
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReportType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.Account_Balance, objLogin_Information.LoginLanguageID, false);
                    cmbReportType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.Account_Balance, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType);
                }
                else
                {
                    cmbReportType.Enabled = false;
                    rqfvReportType.Enabled = false;
                    pnlReportType.Visible = false;
                }

                pnlCompanyChartOfAccountSelection.Visible = true;

                if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Account_Balance))
                {
                    pnlOption.Visible = false;

                    optAccountGroup.Checked = false;
                    optGeneralLedger.Checked = true;
                    Group_GLChanged();
                    optAccountGroup.Visible = false;
                    optGeneralLedger.Visible = false;
                }
                else if (
                    Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Account_Breakdown)
                    )
                {
                    pnlAccountGroup.Visible = true;
                    pnlOption.Visible = false;
                    optAccountGroup.Checked = false;
                    optGeneralLedger.Checked = true;
                    //Group_GLChanged_For_TextChange();
                    Group_GLChanged();
                    pnlLedgerGroup.Visible = false;
                    Set_Control_SelectionTypeAccountSubGroup();
                    Set_Control_SelectionTypeGeneralLedgerAccount();
                }
                else if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Yearly_Summary_Activity))
                {
                    pnlAccountGroup.Visible = false;
                    pnlOption.Visible = true;
                    optAccountGroup.Checked = false;
                    optGeneralLedger.Checked = true;
                    pnlDuration.Visible = false;
                    Group_GLChanged();
                    Set_Control_SelectionTypeAccountSubGroup();
                    Set_Control_SelectionTypeGeneralLedgerAccount();
                }
                else
                {
                    pnlOption.Visible = false;
                    pnlAccountGroup.Visible = false;
                    rqfvGLAccount.Enabled = false;
                    rqfvAccountGroupCode.Enabled = false;
                    pnlAccountSubGroupInformation.Visible = false;
                    pnlLedgerGroup.Visible = false;
                }
                //pnlLedgerGroup.Visible = true;
                //Nikhil
                //pnlLedgerGroup.Visible = false;
                //Nikhil
                if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Yearly_Summary_Activity))
                {
                    rqfvCurrency.Enabled = true;
                    pnlCurrency.Visible = true;
                }
                else
                {
                    rqfvCurrency.Enabled = false;
                    pnlCurrency.Visible = false;
                }
                InformationInLocalCurrency();
                pnlInformationInLocalCurrency.Visible = false;
                pnlIncludeBalanceUnderBranchCostCenter.Visible = false;

                pnlGeneralLedgerAccountInformation.Visible = false;
                //}
                //else
                //{
                //    optAccountGroup.Checked = true;
                //    optGeneralLedger.Checked = false;
                //    pnlOption.Visible = false;
                //    Group_GLChanged();
                //    pnlLedgerGroup.Visible = false;
                //    pnlGeneralLedgerAccountInformation.Visible = true;
                //    pnlGeneralLedgerAccountInformationWithoutGrid.Visible = false;
                //}
                if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Account_Balance))
                {
                    pnlAccountGroup.Visible = true;
                }

                pnlCostCenterInformation.Visible = false;
                rqfvChequeStatus.Enabled = false;
                pnlChequeStatus.Visible = false;
                pnlSoftwareSubComponentInformation.Visible = false;
                pnlAccountTypeInformation.Visible = false;
                pnlGeneralLedgerAccountInformationAccountTypeWise.Visible = false;
                pnlOptionYear.Visible = false;
                pnlChequeStatus.Visible = false;
                pnlDuration.Visible = true;
                pnlAssetInitialBalance.Visible = false;
                pnlGroupby.Visible = false;
                pnlRetirementType.Visible = false;
                if (Convert.ToByte(cmbReportType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_MM_ReportType.Comparative) && Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Account_Balance))
                {
                    pnlDuration.Visible = false;
                    pnlReportTitle.Visible = true;
                    pnlIncludeZeroInformation.Visible = true;
                    pnlIncludeZeroBalance.Visible = false;
                }
                else
                {
                    pnlDuration.Visible = true;
                    pnlReportTitle.Visible = false;
                    pnlIncludeZeroInformation.Visible = false;
                    pnlIncludeZeroBalance.Visible = true;
                }
                if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Yearly_Summary_Activity))
                {
                    pnlIncludeZeroBalance.Visible = false;
                    pnlDuration.Visible = false;
                }
                rqfvSelectLevel.Enabled = false;
                pnlSelectLevel.Visible = false;
                rqfvYearsRecord.Enabled = false;
                pnlShowYearsOfRecord.Visible = false;
                pnlKPIButtons.Visible = false;
                pnlAdvancePaymentRegister.Visible = false;

                if (
                        (
                        Convert.ToByte(cmbReportType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_MM_ReportType.Age)
                        || cmbReportType.SelectedValue == "" || cmbReportType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType
                        )
                        &&
                        (
                        Convert.ToInt16(e.Node.Value) != Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Yearly_Summary_Activity)
                        )
                    )
                {
                    pnlIndividualPages.Visible = true;
                }
                else
                {
                    pnlIndividualPages.Visible = false;
                }
                if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Account_Balance))
                {
                    ReportType_AccountBalance_Change();
                }
                else if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Account_Breakdown))
                {
                    ReportType_AccountBreakDown_Change();
                }

                pnlAssetStatus.Visible = false;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNatureOfBusiness);
            }
            //Account_Activity
            //Bank_Reconciliation
            //Cash_Bank_Book
            else if (
                   Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Account_Activity)
                || Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Bank_Reconciliation)
                || Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Cash_Bank_Book)
                )
            {
                pnlBr1.Visible = true;
                pnlBr2.Visible = true;
                pnlBr3.Visible = false;
                pnlBr4.Visible = true;

                cmbReportType.Enabled = false;
                rqfvReportType.Enabled = false;
                pnlReportType.Visible = false;
                pnlAccountGroup.Enabled = true;

                rqfvGeneralLedgerAccountWithoutGrid.Enabled = false;
                pnlCompanyChartOfAccountSelection.Visible = true;

                if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Account_Activity))
                {
                    pnlAccountGroup.Visible = true;
                    pnlOption.Visible = true;
                    optAccountGroup.Checked = false;
                    optGeneralLedger.Checked = true;
                    Group_GLChanged();
                }
                else
                {
                    pnlAccountGroup.Visible = false;
                    optAccountGroup.Checked = true;
                    optGeneralLedger.Checked = false;
                    pnlOption.Visible = false;
                    Group_GLChanged();
                }
                //pnlAccountSubGroupInformation.Visible = false;
                //pnlLedgerGroup.Visible = false;

                //pnlGeneralLedgerAccountInformation.Visible = false;
                if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Account_Activity))
                {
                    rqfvGeneralLedgerAccountWithoutGrid.Enabled = false;
                    pnlGeneralLedgerAccountInformationWithoutGrid.Visible = false;

                    pnlInformationInLocalCurrency.Visible = true;
                    rqfvCurrency.Enabled = true;
                    pnlCurrency.Visible = true;
                }
                else
                {
                    rqfvGeneralLedgerAccountWithoutGrid.Enabled = true;
                    pnlGeneralLedgerAccountInformationWithoutGrid.Visible = true;

                    pnlInformationInLocalCurrency.Visible = false;
                    rqfvCurrency.Enabled = false;
                    pnlCurrency.Visible = false;
                }

                if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Bank_Reconciliation))
                {
                    rqfvChequeStatus.Enabled = true;
                    pnlChequeStatus.Visible = true;
                }
                else
                {
                    rqfvChequeStatus.Enabled = false;
                    pnlChequeStatus.Visible = false;
                }

                //if (
                //    Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Account_Activity)
                //    || Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Yearly_Summary_Activity)
                //)
                //{
                //    pnlCostCenterInformation.Visible = true;
                //}
                //else
                //{
                //    pnlCostCenterInformation.Visible = false;
                //}

                //Nikhil
                pnlAccountInformation.Visible = false;
                pnlAssetInitialBalance.Visible = false;
                pnlIncludeBalanceUnderBranchCostCenter.Visible = false;
                rqfvGLAccount.Enabled = false; ;
                InformationInLocalCurrency();
                pnlAssetInitialBalance.Visible = false;
                pnlGroupby.Visible = false;
                pnlRetirementType.Visible = false;
                //Nikhil
                pnlCostCenterInformation.Visible = false;
                pnlSoftwareSubComponentInformation.Visible = false;
                pnlAccountTypeInformation.Visible = false;
                pnlGeneralLedgerAccountInformationAccountTypeWise.Visible = false;
                pnlOptionYear.Visible = false;
                pnlOUInformation.Visible = false;
                rqfvOrganizationunit.Enabled = false;
                //pnlChequeStatus.Visible = false;

                if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Yearly_Summary_Activity))
                {
                    pnlDuration.Visible = false;
                }
                else
                {
                    pnlDuration.Visible = true;
                }
                pnlReportTitle.Visible = false;
                rqfvSelectLevel.Enabled = false;
                pnlSelectLevel.Visible = false;
                rqfvYearsRecord.Enabled = false;
                pnlShowYearsOfRecord.Visible = false;
                pnlKPIButtons.Visible = false;
                pnlAdvancePaymentRegister.Visible = false;
                if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Account_Activity))
                {
                    pnlIncludeZeroInformation.Visible = true;
                    pnlIndividualPages.Visible = true;
                }
                else
                {
                    pnlIncludeZeroInformation.Visible = false;
                    pnlIndividualPages.Visible = false;
                }

                pnlIncludeZeroBalance.Visible = false;
                pnlAssetStatus.Visible = false;
                //   trAccount.Visible = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNatureOfBusiness);

                txtGeneralLedgerAccountCode.Enabled = false;
                imgbtnGeneralLedgerAccount.Enabled = false;
            }
            //Cost_Center_Statement
            else if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Cost_Center_Statement))
            {
                pnlBr1.Visible = true;
                pnlBr2.Visible = false;
                pnlBr3.Visible = false;
                pnlBr4.Visible = false;

                rqfvGeneralLedgerAccountWithoutGrid.Enabled = false;
                pnlCompanyChartOfAccountSelection.Visible = true;

                pnlOption.Visible = true;
                pnlPartytype.Visible = false;
                pnlParentCostCenter.Visible = true;
                //rqfvParentCostCenterCode.Enabled = true;
                pnlCostCenterWithSelection.Visible = true;
                pnlCustomerInformation.Visible = false;
                pnlSupplierInformation.Visible = false;
                pnlNonItemBasedInvoice.Visible = false;
                pnlAccountGroup.Visible = false;
                rqfvAccountGroupCode.Enabled = false;
                pnlAccountSubGroupInformation.Visible = false;
                pnlLedgerGroup.Visible = false;
                pnlGeneralLedgerAccountInformation.Visible = false;
                pnlGeneralLedgerAccountInformationWithoutGrid.Visible = false;
                rqfvChequeStatus.Enabled = false;
                pnlChequeStatus.Visible = false;
                pnlCostCenterInformation.Visible = false;
                pnlSoftwareSubComponentInformation.Visible = false;
                pnlAccountTypeInformation.Visible = false;
                pnlGeneralLedgerAccountInformationAccountTypeWise.Visible = false;
                pnlOptionYear.Visible = false;
                pnlChequeStatus.Visible = false;
                pnlDuration.Visible = true;
                pnlReportTitle.Visible = false;
                rqfvSelectLevel.Enabled = false;
                pnlSelectLevel.Visible = false;
                rqfvYearsRecord.Enabled = false;
                pnlShowYearsOfRecord.Visible = false;
                pnlKPIButtons.Visible = false;
                pnlAdvancePaymentRegister.Visible = false;
                pnlIncludeZeroInformation.Visible = true;
                pnlIndividualPages.Visible = true;
                pnlIncludeZeroBalance.Visible = false;
                pnlAssetStatus.Visible = false;

                //Nikhil
                pnlAccountInformation.Visible = true;
                pnlAssetInitialBalance.Visible = false;
                rqfvGLAccount.Enabled = true;
                Group_GLChanged();
                pnlInformationInLocalCurrency.Visible = false;
                pnlIncludeBalanceUnderBranchCostCenter.Visible = true;
                chkIncludeBalanceUnderBranchCostCenter.Checked = true;
                pnlCurrency.Visible = true;
                rqfvCurrency.Enabled = true;
                InformationInLocalCurrency();
                pnlAssetInitialBalance.Visible = false;
                pnlGroupby.Visible = false;
                pnlRetirementType.Visible = false;
                pnlOUInformation.Visible = false;
                rqfvOrganizationunit.Enabled = false;
                //Nikhil
                //  cmbReportType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_SD_Sales, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType);
                cmbReportType.SelectedValue = "3";
                cmbReportType.Enabled = false;
                rqfvReportType.Enabled = false;
                pnlReportType.Visible = false;
                // trAccount.Visible = false;
                txtGeneralLedgerAccountCode.Enabled = false;
                imgbtnGeneralLedgerAccount.Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCostCenterCodeWithSelection);
            }
            else if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.OrganizationUnit_Statement))
            {
                pnlBr1.Visible = true;
                pnlBr2.Visible = false;
                pnlBr3.Visible = false;
                pnlBr4.Visible = false;

                rqfvGeneralLedgerAccountWithoutGrid.Enabled = false;
                pnlCompanyChartOfAccountSelection.Visible = false;

                pnlOption.Visible = false;
                pnlPartytype.Visible = false;
                pnlParentCostCenter.Visible = false;
                //rqfvParentCostCenterCode.Enabled = true;
                pnlCostCenterWithSelection.Visible = false;
                pnlCustomerInformation.Visible = false;
                pnlSupplierInformation.Visible = false;
                pnlNonItemBasedInvoice.Visible = false;
                pnlAccountGroup.Visible = false;
                rqfvAccountGroupCode.Enabled = false;
                pnlAccountSubGroupInformation.Visible = false;
                pnlLedgerGroup.Visible = false;
                pnlGeneralLedgerAccountInformation.Visible = false;
                pnlGeneralLedgerAccountInformationWithoutGrid.Visible = false;
                rqfvChequeStatus.Enabled = false;
                pnlChequeStatus.Visible = false;
                pnlCostCenterInformation.Visible = false;
                pnlSoftwareSubComponentInformation.Visible = false;
                pnlAccountTypeInformation.Visible = false;
                pnlGeneralLedgerAccountInformationAccountTypeWise.Visible = false;
                pnlOptionYear.Visible = false;
                pnlChequeStatus.Visible = false;
                pnlDuration.Visible = true;
                pnlReportTitle.Visible = false;
                rqfvSelectLevel.Enabled = false;
                pnlSelectLevel.Visible = false;
                rqfvYearsRecord.Enabled = false;
                pnlShowYearsOfRecord.Visible = false;
                pnlKPIButtons.Visible = false;
                pnlAdvancePaymentRegister.Visible = false;
                pnlIncludeZeroInformation.Visible = false;
                pnlIndividualPages.Visible = false;
                pnlIncludeZeroBalance.Visible = false;
                pnlAssetStatus.Visible = false;

                //Nikhil
                pnlAccountInformation.Visible = false;
                pnlAssetInitialBalance.Visible = false;
                rqfvGLAccount.Enabled = false;
                Group_GLChanged();
                pnlInformationInLocalCurrency.Visible = false;
                pnlIncludeBalanceUnderBranchCostCenter.Visible = false;
                chkIncludeBalanceUnderBranchCostCenter.Checked = false;
                pnlCurrency.Visible = false;
                rqfvCurrency.Enabled = false;
                InformationInLocalCurrency();
                pnlAssetInitialBalance.Visible = false;
                pnlGroupby.Visible = false;
                pnlRetirementType.Visible = false;
                pnlOUInformation.Visible = true;
                rqfvOrganizationunit.Enabled = true;
                //Nikhil
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReportType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.OrganizationUnit_Statement, objLogin_Information.LoginLanguageID, false);
                cmbReportType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.OrganizationUnit_Statement, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType);
                cmbReportType.Enabled = true;
                rqfvReportType.Enabled = true;
                pnlReportType.Visible = true;
            }
            else if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Interim_Profitability))
            {
                pnlBr1.Visible = true;
                pnlBr2.Visible = false;
                pnlBr3.Visible = false;
                pnlBr4.Visible = false;

                rqfvGeneralLedgerAccountWithoutGrid.Enabled = false;
                pnlCompanyChartOfAccountSelection.Visible = true;

                pnlOption.Visible = false;
                pnlPartytype.Visible = false;
                pnlParentCostCenter.Visible = false;
                pnlCostCenterWithSelection.Visible = false;
                pnlCustomerInformation.Visible = false;
                pnlSupplierInformation.Visible = false;
                pnlNonItemBasedInvoice.Visible = false;
                pnlAccountGroup.Visible = false;
                rqfvAccountGroupCode.Enabled = false;
                pnlAccountSubGroupInformation.Visible = false;
                pnlLedgerGroup.Visible = false;
                pnlGeneralLedgerAccountInformation.Visible = false;
                pnlGeneralLedgerAccountInformationWithoutGrid.Visible = false;
                rqfvChequeStatus.Enabled = false;
                pnlChequeStatus.Visible = false;
                pnlCostCenterInformation.Visible = false;
                pnlSoftwareSubComponentInformation.Visible = false;
                pnlAccountTypeInformation.Visible = false;
                pnlGeneralLedgerAccountInformationAccountTypeWise.Visible = false;
                pnlOptionYear.Visible = false;
                pnlChequeStatus.Visible = false;
                pnlDuration.Visible = false;
                pnlReportTitle.Visible = false;
                rqfvSelectLevel.Enabled = false;
                pnlSelectLevel.Visible = false;
                rqfvYearsRecord.Enabled = false;
                pnlShowYearsOfRecord.Visible = false;
                pnlKPIButtons.Visible = false;
                pnlAdvancePaymentRegister.Visible = false;
                pnlIncludeZeroInformation.Visible = false;
                pnlIndividualPages.Visible = false;
                pnlIncludeZeroBalance.Visible = false;
                pnlAssetStatus.Visible = false;

                //Nikhil
                pnlAccountInformation.Visible = false;
                pnlAssetInitialBalance.Visible = false;
                rqfvGLAccount.Enabled = false;
                pnlInformationInLocalCurrency.Visible = false;
                pnlIncludeBalanceUnderBranchCostCenter.Visible = false;
                rqfvCurrency.Enabled = false;
                pnlCurrency.Visible = false;
                pnlAssetInitialBalance.Visible = false;
                pnlGroupby.Visible = false;
                pnlRetirementType.Visible = false;
                pnlOUInformation.Visible = false;
                rqfvOrganizationunit.Enabled = false;
                //Nikhil

                pnlReportType.Visible = true;
                cmbReportType.Enabled = true;
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReportType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.Interim_Profitability, objLogin_Information.LoginLanguageID, true);
                cmbReportType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.Interim_Profitability, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType);

                rqfvReportType.Enabled = true;

            }
            else if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Sales_KPI))
            {
                pnlBr1.Visible = true;
                pnlBr2.Visible = false;
                pnlBr3.Visible = false;
                pnlBr4.Visible = false;

                rqfvGeneralLedgerAccountWithoutGrid.Enabled = false;
                pnlCompanyChartOfAccountSelection.Visible = true;

                lblNatureOfBusiness.Visible = false;
                cmbNatureOfBusiness.Visible = false;
                lblChartOfAccount.Visible = false;
                txtChartOfAccountCode.Visible = false;
                imgbtnChartOfAccount.Visible = false;
                txtChartOfAccount.Visible = false;

                pnlOption.Visible = false;
                pnlPartytype.Visible = false;
                pnlParentCostCenter.Visible = false;
                pnlCostCenterWithSelection.Visible = false;
                pnlCustomerInformation.Visible = false;
                pnlSupplierInformation.Visible = false;
                pnlNonItemBasedInvoice.Visible = false;
                pnlAccountGroup.Visible = false;
                rqfvAccountGroupCode.Enabled = false;
                pnlAccountSubGroupInformation.Visible = false;
                pnlLedgerGroup.Visible = false;
                pnlGeneralLedgerAccountInformation.Visible = false;
                pnlGeneralLedgerAccountInformationWithoutGrid.Visible = false;
                rqfvChequeStatus.Enabled = false;
                pnlChequeStatus.Visible = false;
                pnlCostCenterInformation.Visible = false;
                pnlSoftwareSubComponentInformation.Visible = false;
                pnlAccountTypeInformation.Visible = false;
                pnlGeneralLedgerAccountInformationAccountTypeWise.Visible = false;
                pnlOptionYear.Visible = false;
                pnlChequeStatus.Visible = false;
                pnlDuration.Visible = false;
                pnlReportTitle.Visible = false;
                rqfvSelectLevel.Enabled = false;
                pnlSelectLevel.Visible = false;
                pnlShowYearsOfRecord.Visible = true;
                pnlKPIButtons.Visible = true;
                pnlAdvancePaymentRegister.Visible = false;
                rqfvYearsRecord.Enabled = true;
                pnlIncludeZeroInformation.Visible = false;
                pnlIndividualPages.Visible = false;
                pnlIncludeZeroBalance.Visible = false;
                pnlAssetStatus.Visible = false;

                //Nikhil
                pnlAccountInformation.Visible = false;
                pnlAssetInitialBalance.Visible = false;
                rqfvGLAccount.Enabled = false;
                pnlInformationInLocalCurrency.Visible = false;
                pnlIncludeBalanceUnderBranchCostCenter.Visible = false;
                rqfvCurrency.Enabled = false;
                pnlCurrency.Visible = false;
                pnlAssetInitialBalance.Visible = false;
                pnlGroupby.Visible = false;
                pnlRetirementType.Visible = false;
                pnlOUInformation.Visible = false;
                rqfvOrganizationunit.Enabled = false;
                //Nikhil
                cmbReportType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_SD_Sales, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType);
                cmbReportType.Enabled = false;
                rqfvReportType.Enabled = false;
                pnlReportType.Visible = false;
                btnPrint.Visible = false;
            }
            else if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_ACC_Advance_Payment_Register))
            {
                pnlBr1.Visible = true;
                pnlBr2.Visible = false;
                pnlBr3.Visible = false;
                pnlBr4.Visible = false;

                rqfvGeneralLedgerAccountWithoutGrid.Enabled = false;
                pnlCompanyChartOfAccountSelection.Visible = true;

                lblNatureOfBusiness.Visible = false;
                cmbNatureOfBusiness.Visible = false;
                lblChartOfAccount.Visible = false;
                txtChartOfAccountCode.Visible = false;
                imgbtnChartOfAccount.Visible = false;
                txtChartOfAccount.Visible = false;

                pnlOption.Visible = false;
                pnlPartytype.Visible = false;
                pnlParentCostCenter.Visible = false;
                pnlCostCenterWithSelection.Visible = false;
                pnlCustomerInformation.Visible = false;
                pnlSupplierInformation.Visible = false;
                pnlNonItemBasedInvoice.Visible = false;
                pnlAccountGroup.Visible = false;
                rqfvAccountGroupCode.Enabled = false;
                pnlAccountSubGroupInformation.Visible = false;
                pnlLedgerGroup.Visible = false;
                pnlGeneralLedgerAccountInformation.Visible = false;
                pnlGeneralLedgerAccountInformationWithoutGrid.Visible = false;
                rqfvChequeStatus.Enabled = false;
                pnlChequeStatus.Visible = false;
                pnlCostCenterInformation.Visible = false;
                pnlSoftwareSubComponentInformation.Visible = false;
                pnlAccountTypeInformation.Visible = false;
                pnlGeneralLedgerAccountInformationAccountTypeWise.Visible = false;
                pnlOptionYear.Visible = false;
                pnlChequeStatus.Visible = false;
                pnlDuration.Visible = true;
                pnlAdvancePaymentRegister.Visible = true;
                pnlReportTitle.Visible = false;
                rqfvSelectLevel.Enabled = false;
                pnlSelectLevel.Visible = false;
                pnlShowYearsOfRecord.Visible = false;
                pnlKPIButtons.Visible = false;
                rqfvYearsRecord.Enabled = false;
                pnlIncludeZeroInformation.Visible = false;
                pnlIndividualPages.Visible = false;
                pnlIncludeZeroBalance.Visible = false;
                pnlAssetStatus.Visible = false;

                //Nikhil
                pnlAccountInformation.Visible = false;
                pnlAssetInitialBalance.Visible = false;
                rqfvGLAccount.Enabled = false;
                pnlInformationInLocalCurrency.Visible = false;
                pnlIncludeBalanceUnderBranchCostCenter.Visible = false;
                rqfvCurrency.Enabled = false;
                pnlCurrency.Visible = false;
                pnlAssetInitialBalance.Visible = false;
                pnlGroupby.Visible = false;
                pnlRetirementType.Visible = false;
                pnlOUInformation.Visible = false;
                rqfvOrganizationunit.Enabled = false;
                //Nikhil
                cmbReportType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_SD_Sales, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType);
                cmbReportType.Enabled = false;
                rqfvReportType.Enabled = false;
                pnlReportType.Visible = false;
            }
            else if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_ACC_Non_Item_Based_Invoice))
            {
                pnlBr1.Visible = true;
                pnlBr2.Visible = false;
                pnlBr3.Visible = false;
                pnlBr4.Visible = false;

                rqfvGeneralLedgerAccountWithoutGrid.Enabled = false;
                pnlCompanyChartOfAccountSelection.Visible = false;

                lblNatureOfBusiness.Visible = false;
                cmbNatureOfBusiness.Visible = false;
                lblChartOfAccount.Visible = false;
                txtChartOfAccountCode.Visible = false;
                imgbtnChartOfAccount.Visible = false;
                txtChartOfAccount.Visible = false;

                pnlOption.Visible = false;
                pnlPartytype.Visible = false;
                pnlParentCostCenter.Visible = false;
                pnlCostCenterWithSelection.Visible = false;
                pnlCustomerInformation.Visible = false;
                pnlSupplierInformation.Visible = false;
                pnlNonItemBasedInvoice.Visible = true;
                pnlAccountGroup.Visible = false;
                rqfvAccountGroupCode.Enabled = false;
                pnlAccountSubGroupInformation.Visible = false;
                pnlLedgerGroup.Visible = false;
                pnlGeneralLedgerAccountInformation.Visible = false;
                pnlGeneralLedgerAccountInformationWithoutGrid.Visible = false;
                rqfvChequeStatus.Enabled = false;
                pnlChequeStatus.Visible = false;
                pnlCostCenterInformation.Visible = false;
                pnlSoftwareSubComponentInformation.Visible = false;
                pnlAccountTypeInformation.Visible = false;
                pnlGeneralLedgerAccountInformationAccountTypeWise.Visible = false;
                pnlOptionYear.Visible = false;
                pnlChequeStatus.Visible = false;
                pnlDuration.Visible = true;
                pnlAdvancePaymentRegister.Visible = false;
                pnlReportTitle.Visible = false;
                rqfvSelectLevel.Enabled = false;
                pnlSelectLevel.Visible = false;
                pnlShowYearsOfRecord.Visible = false;
                pnlKPIButtons.Visible = false;
                rqfvYearsRecord.Enabled = false;
                pnlIncludeZeroInformation.Visible = false;
                pnlIndividualPages.Visible = false;
                pnlIncludeZeroBalance.Visible = false;
                pnlAssetStatus.Visible = false;

                //Nikhil
                pnlAccountInformation.Visible = false;
                pnlAssetInitialBalance.Visible = false;
                rqfvGLAccount.Enabled = false;
                pnlInformationInLocalCurrency.Visible = false;
                pnlIncludeBalanceUnderBranchCostCenter.Visible = false;
                rqfvCurrency.Enabled = false;
                pnlCurrency.Visible = false;
                pnlAssetInitialBalance.Visible = false;
                pnlGroupby.Visible = false;
                pnlRetirementType.Visible = false;
                pnlOUInformation.Visible = false;
                rqfvOrganizationunit.Enabled = false;
                //Nikhil
                cmbReportType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_SD_Sales, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType);
                cmbReportType.Enabled = false;
                rqfvReportType.Enabled = false;
                pnlReportType.Visible = false;
            }
            else
            {
                pnlBr1.Visible = true;
                pnlBr2.Visible = false;
                pnlBr3.Visible = false;
                pnlBr4.Visible = false;

                rqfvGeneralLedgerAccountWithoutGrid.Enabled = false;
                pnlCompanyChartOfAccountSelection.Visible = false;

                pnlOption.Visible = false;
                pnlPartytype.Visible = false;
                pnlParentCostCenter.Visible = false;
                pnlCostCenterWithSelection.Visible = false;
                pnlCustomerInformation.Visible = false;
                pnlSupplierInformation.Visible = false;
                pnlNonItemBasedInvoice.Visible = false;
                pnlAccountGroup.Visible = false;
                rqfvAccountGroupCode.Enabled = false;
                pnlAccountSubGroupInformation.Visible = false;
                pnlLedgerGroup.Visible = false;
                pnlGeneralLedgerAccountInformation.Visible = false;
                pnlGeneralLedgerAccountInformationWithoutGrid.Visible = false;
                rqfvChequeStatus.Enabled = false;
                pnlChequeStatus.Visible = false;
                pnlCostCenterInformation.Visible = false;
                pnlSoftwareSubComponentInformation.Visible = false;
                pnlAccountTypeInformation.Visible = false;
                pnlGeneralLedgerAccountInformationAccountTypeWise.Visible = false;
                pnlOptionYear.Visible = false;
                pnlChequeStatus.Visible = false;
                pnlDuration.Visible = false;
                pnlReportTitle.Visible = false;
                rqfvSelectLevel.Enabled = false;
                pnlSelectLevel.Visible = false;
                rqfvYearsRecord.Enabled = false;
                pnlShowYearsOfRecord.Visible = false;
                pnlKPIButtons.Visible = false;
                pnlAdvancePaymentRegister.Visible = false;
                pnlIncludeZeroInformation.Visible = false;
                pnlIndividualPages.Visible = false;
                pnlIncludeZeroBalance.Visible = false;
                pnlAssetStatus.Visible = false;

                //Nikhil
                pnlAccountInformation.Visible = false;
                pnlAssetInitialBalance.Visible = false;
                rqfvGLAccount.Enabled = false;
                pnlInformationInLocalCurrency.Visible = false;
                pnlIncludeBalanceUnderBranchCostCenter.Visible = false;
                rqfvCurrency.Enabled = false;
                pnlCurrency.Visible = false;
                pnlAssetInitialBalance.Visible = false;
                pnlGroupby.Visible = false;
                pnlRetirementType.Visible = false;
                pnlOUInformation.Visible = false;
                rqfvOrganizationunit.Enabled = false;
                //Nikhil
                cmbReportType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_SD_Sales, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType);
                cmbReportType.Enabled = false;
                rqfvReportType.Enabled = false;
                pnlReportType.Visible = false;
            }

            Set_Control_SelectionTypeAccountSubGroup();
            Set_Control_SelectionTypeGeneralLedgerAccount();
            Set_Control_SelectionTypeCustomer();
            Set_Control_SelectionTypeSupplier();
            Set_Control_SelectionTypeCostCenter();
            Set_Control_SelectionTypeOU();
        }
        #endregion

        protected void lnkSalesKPI_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                RadTreeView treeViewNumberingSystem = (RadTreeView)cmbReport.Items[0].FindControl("rdtrvwReport");
                objWS_Report = new WS_DentaSoft.WS_Reports();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                ReportDocument myReportDocument = new ReportDocument();

                switch (Convert.ToInt16(treeViewNumberingSystem.SelectedValue))
                {
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Sales_KPI:
                        {
                            myReportDocument.Load(Server.MapPath("rpt_KPI_Sale.rpt"));
                            if (objWS_Report.Sales_KPI(
                                Session, this, myReportDocument,
                                Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), txtCompanyCode.Text.Trim(), txtCompany.Text.Trim(), Convert.ToInt32(hdfCalendarID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCalendarID.Value), Convert.ToInt32(txtYearsRecord.Text)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReport);
                                return;
                            }
                        }
                        break;
                }
            }
        }

        protected void lnkHRKPI_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                RadTreeView treeViewNumberingSystem = (RadTreeView)cmbReport.Items[0].FindControl("rdtrvwReport");
                objWS_Report = new WS_DentaSoft.WS_Reports();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                ReportDocument myReportDocument = new ReportDocument();

                switch (Convert.ToInt16(treeViewNumberingSystem.SelectedValue))
                {
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Sales_KPI:
                        {
                            myReportDocument.Load(Server.MapPath("rpt_KPI_HR.rpt"));
                            if (objWS_Report.HR_KPI(
                                Session, this, myReportDocument,
                                Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), txtCompanyCode.Text.Trim(), txtCompany.Text.Trim(), Convert.ToInt32(hdfCalendarID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCalendarID.Value), Convert.ToInt32(hdfPayrollCalendarID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPayrollCalendarID.Value), Convert.ToInt32(txtYearsRecord.Text)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReport);
                                return;
                            }
                        }
                        break;
                }
            }
        }

        protected void lnkFinanceKPI_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                RadTreeView treeViewNumberingSystem = (RadTreeView)cmbReport.Items[0].FindControl("rdtrvwReport");
                objWS_Report = new WS_DentaSoft.WS_Reports();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                ReportDocument myReportDocument = new ReportDocument();

                switch (Convert.ToInt16(treeViewNumberingSystem.SelectedValue))
                {
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Sales_KPI:
                        {
                            myReportDocument.Load(Server.MapPath("rpt_KPI_Finance.rpt"));
                            if (objWS_Report.Finance_KPI(
                                Session, this, myReportDocument,
                                Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), txtCompanyCode.Text.Trim(), txtCompany.Text.Trim(), Convert.ToInt32(hdfCalendarID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCalendarID.Value), Convert.ToInt32(hdfCompanyChartOfAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyChartOfAccountID.Value), Convert.ToInt32(txtYearsRecord.Text)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReport);
                                return;
                            }
                        }
                        break;
                }
            }
        }

        #region ReportType_SelectedIndexChanged

        protected void cmbReportType_SelectedIndexChanged(object sender, EventArgs e)
        {
            RadTreeView treeViewNumberingSystem = (RadTreeView)cmbReport.Items[0].FindControl("rdtrvwReport");

            if (Convert.ToInt16(treeViewNumberingSystem.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Income_Expenditure))
            {
                ReportType_Income_Expenditure_Change();
            }
            else if (Convert.ToInt16(treeViewNumberingSystem.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Account_Breakdown))
            {
                ReportType_AccountBreakDown_Change();
            }
            else if (Convert.ToInt16(treeViewNumberingSystem.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Account_Balance))
            {
                ReportType_AccountBalance_Change();
            }
        }
        #endregion

        protected void ReportType_Income_Expenditure_Change()
        {
            if (Convert.ToByte(cmbReportType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_MM_ReportType.Statement))
            {
                pnlIndividualPages.Visible = false;
            }
            else
            {
                pnlIndividualPages.Visible = true;
            }
        }

        protected void ReportType_AccountBreakDown_Change()
        {
            RadTreeView treeViewNumberingSystem = (RadTreeView)cmbReport.Items[0].FindControl("rdtrvwReport");
            if (Convert.ToInt16(treeViewNumberingSystem.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Account_Breakdown))
            {
                pnlGeneralLedgerAccountInformation.Visible = false;
                //pnlGeneralLedgerAccountInformationWithoutGrid.Visible = true;
                //rqfvGeneralLedgerAccountWithoutGrid.Enabled = true;
                pnlCostCenterInformation.Visible = false;
            }
            else
            {
                pnlGeneralLedgerAccountInformation.Visible = true;
                //rqfvGeneralLedgerAccountWithoutGrid.Enabled = false;
                //pnlGeneralLedgerAccountInformationWithoutGrid.Visible = false;
                pnlCostCenterInformation.Visible = true;
            }
        }

        protected void ReportType_AccountBalance_Change()
        {
            if (Convert.ToString(cmbReportType.SelectedValue) == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_MM_ReportType.General)))
            {
                pnlGeneralLedgerAccountInformation.Visible = true;
                pnlOption.Visible = true;
                optAccountGroup.Checked = false;
                optGeneralLedger.Checked = true;
                Group_GLChanged();

                pnlDuration.Visible = true;
                pnlReportTitle.Visible = false;
                pnlIncludeZeroInformation.Visible = false;
                pnlIndividualPages.Visible = true;
                pnlIncludeZeroBalance.Visible = true;
                pnlReportTitle.Visible = false;

                optAccountGroup.Visible = false;
                optGeneralLedger.Visible = false;
            }
            else if (Convert.ToString(cmbReportType.SelectedValue) == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_MM_ReportType.Age)))
            {
                pnlGeneralLedgerAccountInformation.Visible = true;
                pnlOption.Visible = true;
                optAccountGroup.Checked = false;
                optGeneralLedger.Checked = true;
                Group_GLChanged();

                pnlDuration.Visible = true;
                pnlReportTitle.Visible = false;
                pnlIncludeZeroInformation.Visible = false;
                pnlIndividualPages.Visible = true;
                pnlIncludeZeroBalance.Visible = true;
                pnlReportTitle.Visible = false;

                optAccountGroup.Visible = false;
                optGeneralLedger.Visible = false;
            }
            else if (Convert.ToString(cmbReportType.SelectedValue) == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_MM_ReportType.Comparative)))
            {
                pnlOption.Visible = true;
                optAccountGroup.Checked = false;
                optGeneralLedger.Checked = true;
                Group_GLChanged();

                pnlDuration.Visible = false;
                pnlReportTitle.Visible = true;
                pnlIncludeZeroInformation.Visible = true;
                pnlIndividualPages.Visible = false;
                pnlIncludeZeroBalance.Visible = false;
                pnlReportTitle.Visible = true;

                optAccountGroup.Visible = true;
                optGeneralLedger.Visible = true;
            }
        }

        #region SelectionType_SelectedIndexChanged

        protected void cmbSelectionTypeAccountSubGroup_SelectedIndexChanged(object sender, EventArgs e)
        {
            SelectionTypeAccountSubGroupChange();
            if (Convert.ToByte(cmbSelectionTypeAccountSubGroup.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Single))
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAccountSubGroupCode);
            }
            else if (Convert.ToByte(cmbSelectionTypeAccountSubGroup.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.All))
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSelectionTypeAccountSubGroup);
            }
            else if (Convert.ToByte(cmbSelectionTypeAccountSubGroup.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetailAccountSubGroup);
            }
        }

        protected void SelectionTypeAccountSubGroupChange()
        {
            hdfAccountSubGroupID.Value = "";
            txtAccountSubGroupCode.Text = "";
            txtAccountSubGroup.Text = "";

            Set_Grid_Value_From_DataSet_AccountSubGroup(0, 0, true);

            Set_Control_SelectionTypeAccountSubGroup();
        }

        protected void Set_Control_SelectionTypeAccountSubGroup()
        {
            if (pnlAccountSubGroupInformation.Visible == true)
            {
                if (Convert.ToByte(cmbSelectionTypeAccountSubGroup.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Single))
                {
                    lblAccountSubGroup.Font.Bold = true;
                    rqfvAccountSubGroup.Enabled = true;
                    txtAccountSubGroupCode.ReadOnly = false;
                    imgbtnAccountSubGroup.Enabled = true;
                    grdAccountSubGroupInformation.Enabled = false;
                    btnGetDetailAccountSubGroup.Enabled = false;
                }
                else if (Convert.ToByte(cmbSelectionTypeAccountSubGroup.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.All))
                {
                    lblAccountSubGroup.Font.Bold = false;
                    rqfvAccountSubGroup.Enabled = false;
                    txtAccountSubGroupCode.ReadOnly = true;
                    imgbtnAccountSubGroup.Enabled = false;
                    grdAccountSubGroupInformation.Enabled = false;
                    btnGetDetailAccountSubGroup.Enabled = false;
                }
                else if (Convert.ToByte(cmbSelectionTypeAccountSubGroup.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
                {
                    lblAccountSubGroup.Font.Bold = false;
                    rqfvAccountSubGroup.Enabled = false;
                    txtAccountSubGroupCode.ReadOnly = true;
                    imgbtnAccountSubGroup.Enabled = false;
                    grdAccountSubGroupInformation.Enabled = true;
                    btnGetDetailAccountSubGroup.Enabled = true;
                }
                else
                {
                    lblAccountSubGroup.Font.Bold = false;
                    rqfvAccountSubGroup.Enabled = false;
                    txtAccountSubGroupCode.ReadOnly = false;
                    imgbtnAccountSubGroup.Enabled = true;
                    grdAccountSubGroupInformation.Enabled = true;
                    btnGetDetailAccountSubGroup.Enabled = true;
                }
            }
            else
            {
                lblAccountSubGroup.Font.Bold = false;
                rqfvAccountSubGroup.Enabled = false;
                txtAccountSubGroupCode.ReadOnly = false;
                imgbtnAccountSubGroup.Enabled = true;
                grdAccountSubGroupInformation.Enabled = true;
                btnGetDetailAccountSubGroup.Enabled = true;
            }
        }

        protected void cmbSelectionTypeGeneralLedgerAccount_SelectedIndexChanged(object sender, EventArgs e)
        {
            SelectionTypeGeneralLedgerAccountChange();
            if (Convert.ToByte(cmbSelectionTypeGeneralLedgerAccount.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Single))
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGeneralLedgerAccountCode);
            }
            else if (Convert.ToByte(cmbSelectionTypeGeneralLedgerAccount.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.All))
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSelectionTypeGeneralLedgerAccount);
            }
            else if (Convert.ToByte(cmbSelectionTypeGeneralLedgerAccount.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetailGeneralLedgerAccount);
            }
        }

        protected void SelectionTypeGeneralLedgerAccountChange()
        {

            hdfGeneralLedgerAccountID.Value = "";
            txtGeneralLedgerAccountCode.Text = "";
            txtGeneralLedgerAccount.Text = "";

            Set_Grid_Value_From_DataSet_GeneralLedgerAccount(0, 0, 0, true);

            Set_Control_SelectionTypeGeneralLedgerAccount();
        }




        protected void Set_Control_SelectionTypeGeneralLedgerAccount()
        {
            RadTreeView treeViewNumberingSystem = (RadTreeView)cmbReport.Items[0].FindControl("rdtrvwReport");

            if (pnlGeneralLedgerAccountInformation.Visible == true)
            {
                if (Convert.ToByte(cmbSelectionTypeGeneralLedgerAccount.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Single))
                {
                    lblGeneralLedgerAccount.Font.Bold = true;
                    rqfvGeneralLedgerAccount.Enabled = true;
                    txtGeneralLedgerAccountCode.ReadOnly = false;
                    imgbtnGeneralLedgerAccount.Enabled = true;
                    grdGeneralLedgerAccountInformation.Enabled = false;
                    btnGetDetailGeneralLedgerAccount.Enabled = false;

                    //New Requirement *Nikhil*
                    rqfvAccountGroupCode.Enabled = false;
                    lblAccountGroup.Font.Bold = false;
                    //
                }
                else if (Convert.ToByte(cmbSelectionTypeGeneralLedgerAccount.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.All))
                {
                    lblGeneralLedgerAccount.Font.Bold = false;
                    rqfvGeneralLedgerAccount.Enabled = false;
                    txtGeneralLedgerAccountCode.ReadOnly = true;
                    imgbtnGeneralLedgerAccount.Enabled = false;
                    grdGeneralLedgerAccountInformation.Enabled = false;
                    btnGetDetailGeneralLedgerAccount.Enabled = false;

                    //New Requirement *Nikhil*
                    if (Convert.ToInt16(treeViewNumberingSystem.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Cost_Center_Statement))
                    {
                        rqfvAccountGroupCode.Enabled = false;
                        lblAccountGroup.Font.Bold = false;
                    }
                    else
                    {
                        rqfvAccountGroupCode.Enabled = true;
                        lblAccountGroup.Font.Bold = true;
                    }
                    //
                }
                else if (Convert.ToByte(cmbSelectionTypeGeneralLedgerAccount.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
                {
                    lblGeneralLedgerAccount.Font.Bold = false;
                    rqfvGeneralLedgerAccount.Enabled = false;
                    txtGeneralLedgerAccountCode.ReadOnly = true;
                    imgbtnGeneralLedgerAccount.Enabled = false;
                    grdGeneralLedgerAccountInformation.Enabled = true;
                    btnGetDetailGeneralLedgerAccount.Enabled = true;

                    //New Requirement *Nikhil*
                    if (Convert.ToInt16(treeViewNumberingSystem.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Cost_Center_Statement))
                    {
                        rqfvAccountGroupCode.Enabled = false;
                        lblAccountGroup.Font.Bold = false;
                    }
                    else
                    {
                        rqfvAccountGroupCode.Enabled = true;
                        lblAccountGroup.Font.Bold = true;
                    }
                    //
                }
                else
                {
                    lblGeneralLedgerAccount.Font.Bold = false;
                    rqfvGeneralLedgerAccount.Enabled = false;
                    txtGeneralLedgerAccountCode.ReadOnly = false;
                    imgbtnGeneralLedgerAccount.Enabled = true;
                    grdGeneralLedgerAccountInformation.Enabled = true;
                    btnGetDetailGeneralLedgerAccount.Enabled = true;

                    //New Requirement *Nikhil*
                    if (Convert.ToInt16(treeViewNumberingSystem.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Cost_Center_Statement))
                    {
                        rqfvAccountGroupCode.Enabled = false;
                        lblAccountGroup.Font.Bold = false;
                    }
                    {
                        rqfvAccountGroupCode.Enabled = true;
                        lblAccountGroup.Font.Bold = true;
                    }
                    //
                }
            }
            else
            {
                lblGeneralLedgerAccount.Font.Bold = false;
                rqfvGeneralLedgerAccount.Enabled = false;
                txtGeneralLedgerAccountCode.ReadOnly = false;
                imgbtnGeneralLedgerAccount.Enabled = true;
                grdGeneralLedgerAccountInformation.Enabled = true;
                btnGetDetailGeneralLedgerAccount.Enabled = true;
            }
        }

        protected void cmbSelectionTypeCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {
            SelectionTypeCustomerChange();
            if (Convert.ToByte(cmbSelectionTypeCustomer.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Single))
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
            else if (Convert.ToByte(cmbSelectionTypeCustomer.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.All))
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSelectionTypeCustomer);
            }
            else if (Convert.ToByte(cmbSelectionTypeCustomer.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetailCustomer);
            }
        }

        protected void SelectionTypeCustomerChange()
        {
            hdfCustomerID.Value = "";
            txtCustomerCode.Text = "";
            txtCustomer.Text = "";

            Set_Grid_Value_From_DataSet_Customer(grdCustomerInformation, 0, 0, true);

            Set_Control_SelectionTypeCustomer();
        }

        protected void Set_Control_SelectionTypeOU()
        {
            if (pnlOUInformation.Visible == true)
            {
                if (Convert.ToByte(cmbSelectionTypeOrganizationUnit.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Single))
                {
                    lblOrganizationUnit.Font.Bold = true;
                    rqfvOrganizationunit.Enabled = true;
                    txtOrganizationUnitCode.ReadOnly = false;
                    imgbtnOrganizationUnit.Enabled = true;
                    grdOrganizationUnitInformation.Enabled = false;
                    btnGetDetailOrganizationUnit.Enabled = false;
                }
                else if (Convert.ToByte(cmbSelectionTypeOrganizationUnit.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.All))
                {
                    lblOrganizationUnit.Font.Bold = false;
                    rqfvOrganizationunit.Enabled = false;
                    txtOrganizationUnitCode.ReadOnly = true;
                    imgbtnOrganizationUnit.Enabled = false;
                    grdOrganizationUnitInformation.Enabled = false;
                    btnGetDetailOrganizationUnit.Enabled = false;
                }
                else if (Convert.ToByte(cmbSelectionTypeOrganizationUnit.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
                {
                    lblOrganizationUnit.Font.Bold = false;
                    rqfvOrganizationunit.Enabled = false;
                    txtOrganizationUnitCode.ReadOnly = true;
                    imgbtnOrganizationUnit.Enabled = false;
                    grdOrganizationUnitInformation.Enabled = true;
                    btnGetDetailOrganizationUnit.Enabled = true;
                }
            }
            else
            {
                lblOrganizationUnit.Font.Bold = false;
                rqfvOrganizationunit.Enabled = false;
                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationUnit.Enabled = true;
                grdOrganizationUnitInformation.Enabled = true;
                btnGetDetailOrganizationUnit.Enabled = true;
            }
        }


        protected void Set_Control_SelectionTypeCustomer()
        {
            if (pnlCustomerInformation.Visible == true)
            {
                if (Convert.ToByte(cmbSelectionTypeCustomer.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Single))
                {
                    lblCustomer.Font.Bold = true;
                    rqfvCustomer.Enabled = true;
                    txtCustomerCode.ReadOnly = false;
                    imgbtnCustomer.Enabled = true;
                    grdCustomerInformation.Enabled = false;
                    btnGetDetailCustomer.Enabled = false;
                }
                else if (Convert.ToByte(cmbSelectionTypeCustomer.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.All))
                {
                    lblCustomer.Font.Bold = false;
                    rqfvCustomer.Enabled = false;
                    txtCustomerCode.ReadOnly = true;
                    imgbtnCustomer.Enabled = false;
                    grdCustomerInformation.Enabled = false;
                    btnGetDetailCustomer.Enabled = false;
                }
                else if (Convert.ToByte(cmbSelectionTypeCustomer.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
                {
                    lblCustomer.Font.Bold = false;
                    rqfvCustomer.Enabled = false;
                    txtCustomerCode.ReadOnly = true;
                    imgbtnCustomer.Enabled = false;
                    grdCustomerInformation.Enabled = true;
                    btnGetDetailCustomer.Enabled = true;
                }
            }
            else
            {
                lblCustomer.Font.Bold = false;
                rqfvCustomer.Enabled = false;
                txtCustomerCode.ReadOnly = false;
                imgbtnCustomer.Enabled = true;
                grdCustomerInformation.Enabled = true;
                btnGetDetailCustomer.Enabled = true;
            }
        }

        protected void cmbSelectionTypeCostCenter_SelectedIndexChanged(object sender, EventArgs e)
        {
            SelectionTypeCostCenterChange();
            if (Convert.ToByte(cmbSelectionTypeCostCenter.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Single))
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCostCenterCode);
            }
            else if (Convert.ToByte(cmbSelectionTypeCostCenter.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.All))
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSelectionTypeCostCenter);
            }
            else if (Convert.ToByte(cmbSelectionTypeCostCenter.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetailCostCenter);
            }
        }

        protected void SelectionTypeCostCenterChange()
        {
            hdfCostCenterIDWithSelection.Value = "";
            txtCostCenterCodeWithSelection.Text = "";
            txtCostCenterWithSelection.Text = "";

            Set_Grid_Value_From_DataSet_CostCenter(grdCostCenterInformation, true);

            Set_Control_SelectionTypeCostCenter();
        }

        protected void Set_Control_SelectionTypeCostCenter()
        {
            if (pnlCostCenterWithSelection.Visible == true)
            {
                if (Convert.ToByte(cmbSelectionTypeCostCenter.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Single))
                {
                    lblCostCenterWithSelection.Font.Bold = true;
                    rqfvCostCenterWithSelection.Enabled = true;
                    txtCostCenterCodeWithSelection.ReadOnly = false;
                    imgbtnCostCenterWithSelection.Enabled = true;
                    grdCostCenterInformation.Enabled = false;
                    btnGetDetailCostCenter.Enabled = false;
                }
                else if (Convert.ToByte(cmbSelectionTypeCostCenter.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.All))
                {
                    lblCostCenterWithSelection.Font.Bold = true;
                    rqfvCostCenterWithSelection.Enabled = false;
                    txtCostCenterCodeWithSelection.ReadOnly = false;
                    imgbtnCostCenterWithSelection.Enabled = true;
                    grdCostCenterInformation.Enabled = false;
                    btnGetDetailCostCenter.Enabled = false;
                }
                else if (Convert.ToByte(cmbSelectionTypeCostCenter.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
                {
                    lblCostCenterWithSelection.Font.Bold = true;
                    rqfvCostCenterWithSelection.Enabled = false;
                    txtCostCenterCodeWithSelection.ReadOnly = false;
                    imgbtnCostCenterWithSelection.Enabled = true;
                    grdCostCenterInformation.Enabled = true;
                    btnGetDetailCostCenter.Enabled = true;
                }
            }
            else
            {
                lblCostCenterWithSelection.Font.Bold = true;
                rqfvCostCenterWithSelection.Enabled = false;
                txtCostCenterCodeWithSelection.ReadOnly = false;
                imgbtnCostCenterWithSelection.Enabled = true;
                grdCostCenterInformation.Enabled = true;
                btnGetDetailCostCenter.Enabled = true;
            }
        }

        protected void cmbSelectionTypeOrganizationUnit_SelectedIndexChanged(object sender, EventArgs e)
        {
            SelectionTypeOUChange();
            if (Convert.ToByte(cmbSelectionTypeOrganizationUnit.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Single))
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
            else if (Convert.ToByte(cmbSelectionTypeOrganizationUnit.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.All))
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSelectionTypeOrganizationUnit);
            }
            else if (Convert.ToByte(cmbSelectionTypeOrganizationUnit.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetailOrganizationUnit);
            }
        }
        protected void SelectionTypeOUChange()
        {
            hdfOrganizationUnitID.Value = "";
            txtOrganizationUnitCode.Text = "";
            txtOrganizationUnit.Text = "";

            ViewState["OrganizationUnit"] = 0;
            Set_Grid_Value_From_DataSet_OUWise(0, true);

            Set_Control_SelectionTypeOU();
        }


        protected void cmbSelectionTypeSupplier_SelectedIndexChanged(object sender, EventArgs e)
        {
            SelectionTypeSupplierChange();
        }

        protected void SelectionTypeSupplierChange()
        {
            hdfSupplierID.Value = "";
            txtSupplierCode.Text = "";
            txtSupplier.Text = "";

            ViewState["SupplierCategory"] = 0;
            ViewState["SupplierGroup"] = 0;

            Set_Grid_Value_From_DataSet_Supplier(Convert.ToInt32(ViewState["SupplierCategory"]), Convert.ToInt32(ViewState["SupplierGroup"]), true);

            Set_Control_SelectionTypeSupplier();
        }

        protected void Set_Control_SelectionTypeSupplier()
        {
            if (pnlSupplierInformation.Visible == true)
            {
                if (Convert.ToByte(cmbSelectionTypeSupplier.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Single))
                {
                    lblSupplier.Font.Bold = true;
                    rqfvSupplier.Enabled = true;
                    txtSupplierCode.ReadOnly = false;
                    imgbtnSupplier.Enabled = true;
                    grdSupplierInformation.Enabled = false;
                    btnGetDetailSupplier.Enabled = false;
                }
                else if (Convert.ToByte(cmbSelectionTypeSupplier.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.All))
                {
                    lblSupplier.Font.Bold = false;
                    rqfvSupplier.Enabled = false;
                    txtSupplierCode.ReadOnly = true;
                    imgbtnSupplier.Enabled = false;
                    grdSupplierInformation.Enabled = false;
                    btnGetDetailSupplier.Enabled = false;
                }
                else if (Convert.ToByte(cmbSelectionTypeSupplier.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
                {
                    lblSupplier.Font.Bold = false;
                    rqfvSupplier.Enabled = false;
                    txtSupplierCode.ReadOnly = true;
                    imgbtnSupplier.Enabled = false;
                    grdSupplierInformation.Enabled = true;
                    btnGetDetailSupplier.Enabled = true;
                }
            }
            else
            {
                lblSupplier.Font.Bold = false;
                rqfvSupplier.Enabled = false;
                txtSupplierCode.ReadOnly = false;
                imgbtnSupplier.Enabled = true;
                grdSupplierInformation.Enabled = true;
                btnGetDetailSupplier.Enabled = true;
            }
        }


        #endregion


        #region Text_Change

        protected void imgbtnCompany_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCompanyCode_TextChanged(sender, e);
        }

        protected void txtCompanyCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages],
                ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false,
                (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany,
                txtCompanyCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCompanyCode.ID, out My_DataRow,
                0, 0, txtCompanyCode.Text.Trim(), false, true,
                Convert.ToInt32(hdfChartOfAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartOfAccountID.Value),
                Convert.ToByte(cmbNatureOfBusiness.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNatureOfBusiness.SelectedValue),
                BL_Common.Common.Enum_SituationID.None);

            ViewState["ImageButtonClicked"] = false;

            hdfCompanyID.Value = My_DataRow["ID"].ToString();
            txtCompanyCode.Text = My_DataRow["Code"].ToString();
            txtCompany.Text = My_DataRow["Description"].ToString();
            hdfChartOfAccountID.Value = My_DataRow["ChartofaccountID"].ToString();
            txtChartOfAccountCode.Text = My_DataRow["ChartofaccountCode"].ToString();
            txtChartOfAccount.Text = My_DataRow["Chartofaccount"].ToString();
            hdfCalendarID.Value = My_DataRow["CalendarID"].ToString();
            hdfPayrollCalendarID.Value = My_DataRow["PayrollCalendarID"].ToString();
            hdfCompanyChartOfAccountID.Value = My_DataRow["ChartofaccountID"].ToString();

            if (My_DataRow["ID"].ToString() != "")
            {
                rqfvChartOfAccount.Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
            }
            else
            {
                rqfvChartOfAccount.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
            }

            hdfAccountGroupID.Value = "";
            txtAccountGroupCode.Text = "";
            txtAccountGroup.Text = "";

            hdfAccountSubGroupID.Value = "";
            txtAccountSubGroupCode.Text = "";
            txtAccountSubGroup.Text = "";

            hdfGeneralLedgerAccountID.Value = "";
            txtGeneralLedgerAccountCode.Text = "";
            txtGeneralLedgerAccount.Text = "";

            hdfGeneralLedgerAccountIDWithoutGrid.Value = "";
            txtGeneralLedgerAccountCodeWithoutGrid.Text = "";
            txtGeneralLedgerAccountWithoutGrid.Text = "";

            Set_Grid_Value_From_DataSet_AccountSubGroup(0, 0, true);
            Set_Grid_Value_From_DataSet_GeneralLedgerAccount(0, 0, 0, true);
            Set_Grid_Value_From_DataSet_GeneralLedgerAccount_AccountTypeWise(0, 0, BL_Common.Common.Enum_SituationID.None, true);
        }

        protected void imgbtnChartOfAccount_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtChartOfAccountCode_TextChanged(sender, e);
        }

        protected void txtChartOfAccountCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount, txtChartOfAccountCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtChartOfAccountCode.ID, out My_DataRow, 0, txtChartOfAccountCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);
            ViewState["ImageButtonClicked"] = false;
            hdfChartOfAccountID.Value = My_DataRow["ID"].ToString();
            txtChartOfAccountCode.Text = My_DataRow["Code"].ToString();
            txtChartOfAccount.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtChartOfAccountCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtChartOfAccountCode);
            }

            hdfAccountGroupID.Value = "";
            txtAccountGroupCode.Text = "";
            txtAccountGroup.Text = "";

            hdfAccountSubGroupID.Value = "";
            txtAccountSubGroupCode.Text = "";
            txtAccountSubGroup.Text = "";

            hdfGeneralLedgerAccountID.Value = "";
            txtGeneralLedgerAccountCode.Text = "";
            txtGeneralLedgerAccount.Text = "";

            hdfGeneralLedgerAccountIDWithoutGrid.Value = "";
            txtGeneralLedgerAccountCodeWithoutGrid.Text = "";
            txtGeneralLedgerAccountWithoutGrid.Text = "";

            Set_Grid_Value_From_DataSet_AccountSubGroup(0, 0, true);
            Set_Grid_Value_From_DataSet_GeneralLedgerAccount(0, 0, 0, true);
            Set_Grid_Value_From_DataSet_GeneralLedgerAccount_AccountTypeWise(0, 0, BL_Common.Common.Enum_SituationID.None, true);
        }

        protected void imgbtnAccountGroup_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtAccountGroupCode_TextChanged(sender, e);
        }

        protected void txtAccountGroupCode_TextChanged(object sender, EventArgs e)
        {
            hdfAccountSubGroupID.Value = "";
            txtAccountSubGroupCode.Text = "";
            txtAccountSubGroup.Text = "";

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataRow My_DataRow;
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Four, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MAccountGroup, txtAccountGroupCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtAccountGroupCode.ID, out My_DataRow,
            //      0, Convert.ToInt32(hdfChartOfAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartOfAccountID.Value), txtAccountGroupCode.Text.Trim(), BL_Common.Common.Enum_SituationID.Four);

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MAccountGroup, txtAccountGroupCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtAccountGroupCode.ID, out My_DataRow);

            ViewState["ImageButtonClicked"] = false;

            hdfAccountGroupID.Value = My_DataRow["ID"].ToString();
            txtAccountGroupCode.Text = My_DataRow["Code"].ToString();
            txtAccountGroup.Text = My_DataRow["Description"].ToString();
            if (My_DataRow["Code"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAccountGroupCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAccountGroupCode);
            }
            Set_Grid_Value_From_DataSet_AccountSubGroup(0, 0, true);
        }

        protected void imgbtnAccountSubGroup_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtAccountSubGroupCode_TextChanged(sender, e);
        }

        protected void txtAccountSubGroupCode_TextChanged(object sender, EventArgs e)
        {
            if (hdfAccountGroupID.Value != "")
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Four, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MAccountGroup, txtAccountSubGroupCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtAccountSubGroupCode.ID, out My_DataRow,
                      Convert.ToInt32(hdfAccountGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAccountGroupID.Value), Convert.ToInt32(hdfChartOfAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartOfAccountID.Value), txtAccountSubGroupCode.Text.Trim(), BL_Common.Common.Enum_SituationID.Four);

                ViewState["ImageButtonClicked"] = false;

                hdfAccountSubGroupID.Value = My_DataRow["ID"].ToString();
                txtAccountSubGroupCode.Text = My_DataRow["Code"].ToString();
                txtAccountSubGroup.Text = My_DataRow["Description"].ToString();

                if (hdfAccountSubGroupID.Value != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAccountSubGroupCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAccountSubGroupCode);
                }
            }
            else
            {
                ajxmngr.Alert((Session["RPT_RPT_ACC_Account_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAccountGroupCode);
            }
        }

        protected void imgbtnGeneralLedgerAccount_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtGeneralLedgerAccountCode_TextChanged(sender, e);
        }
        protected void imgbtnAccount_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtAccountCode_TextChanged(sender, e);
        }


        protected void txtGeneralLedgerAccountCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;

            if (chkLedgerGroup.Checked == true)
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccountGroup, txtGeneralLedgerAccountCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGeneralLedgerAccountCode.ID, out My_DataRow);

                hdfGeneralLedgerAccountID.Value = My_DataRow["ID"].ToString();
                txtGeneralLedgerAccountCode.Text = My_DataRow["Code"].ToString();
                txtGeneralLedgerAccount.Text = My_DataRow["Description"].ToString();
            }
            else
            {
                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Six, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, txtGeneralLedgerAccountCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGeneralLedgerAccountCode.ID, out My_DataRow,
                //    Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), txtGeneralLedgerAccountCode.Text.ToString(), Convert.ToDateTime(objLogin_Information.NullDate), Convert.ToInt32(hdfChartOfAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartOfAccountID.Value), 0, 0, 0, Convert.ToInt32(hdfAccountGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAccountGroupID.Value), 0, 0, 0, BL_Common.Common.Enum_SituationID.Six);

                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch_New, txtGeneralLedgerAccountCode.Text.ToString(), false,
                Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGeneralLedgerAccountCode.ID.ToString(), out My_DataRow,
                objLogin_Information.LoginCompanyID, txtGeneralLedgerAccountCode.Text.ToString(),
                objLogin_Information.LoginCompanyChartOfAccountID, 0, BL_Common.Common.Enum_SituationID.One,
                 Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                 objLogin_Information.LoginRoleID,
                 objLogin_Information.LoginUserID);

                hdfGeneralLedgerAccountID.Value = My_DataRow["ID"].ToString();
                txtGeneralLedgerAccountCode.Text = My_DataRow["Code"].ToString();
                txtGeneralLedgerAccount.Text = My_DataRow["Description"].ToString();
            }
            ViewState["ImageButtonClicked"] = false;

            if (hdfGeneralLedgerAccountID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGeneralLedgerAccountCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGeneralLedgerAccountCode);
            }
        }


        protected void imgbtnAssetClassCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtAssetClassCode_TextChanged(sender, e);
        }

        protected void txtAssetClassCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MAssetClassDefination, txtAssetClassCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtAssetClassCode.ID, out My_DataRow);
            hdfAssetClassID.Value = My_DataRow["ID"].ToString();
            txtAssetClassCode.Text = My_DataRow["Code"].ToString();
            txtAssetClassDescription.Text = My_DataRow["Description"].ToString();

            if (hdfAssetClassID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetLocationCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetClassCode);
            }

            ViewState["ImageButtonClicked"] = false;

        }

        protected void imgbtnAIBCompany_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtAIBCompanyCode_TextChanged(sender, e);
        }

        protected void txtAIBCompanyCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages],
                ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false,
                (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany,
                txtAIBCompanyCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtAIBCompanyCode.ID, out My_DataRow,
                0, 0, txtAIBCompanyCode.Text.Trim(), false, true,
                0,
                0,
                BL_Common.Common.Enum_SituationID.None);

            ViewState["ImageButtonClicked"] = false;

            hdfAIBCompanyID.Value = My_DataRow["ID"].ToString();
            txtAIBCompanyCode.Text = My_DataRow["Code"].ToString();
            txtAIBCompany.Text = My_DataRow["Description"].ToString();

            if (hdfCompanyID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetClassCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
            }

        }


        protected void imgbtnAssetLocation_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtAssetLocation_TextChanged(sender, e);
        }

        protected void txtAssetLocation_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetLocation, txtAssetLocationCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtAssetLocationCode.ID, out My_DataRow);
            hdfAssetLocationID.Value = My_DataRow["ID"].ToString();
            txtAssetLocationCode.Text = My_DataRow["Code"].ToString();
            txtAssetLocation.Text = My_DataRow["Description"].ToString();

            if (hdfAssetLocationID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepreciationCategoryCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetLocationCode);
            }

            ViewState["ImageButtonClicked"] = false;
        }

        protected void imgbtnDepreciationCategoryCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDepreciationCategoryCode_TextChanged(sender, e);
        }

        protected void txtDepreciationCategoryCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationCategory, txtDepreciationCategoryCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDepreciationCategoryCode.ID, out My_DataRow);

            hdfDepreciationCategoryID.Value = My_DataRow["ID"].ToString();
            txtDepreciationCategoryCode.Text = My_DataRow["Code"].ToString();
            txtDepreciationCategoryDescription.Text = My_DataRow["Description"].ToString();

            if (hdfDepreciationCategoryID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbgroupby);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepreciationCategoryCode);
            }

            ViewState["ImageButtonClicked"] = false;
        }


        //protected void imgbtnDepreciationRule_Click(object sender, EventArgs e)
        //{
        //    ViewState["ImageButtonClicked"] = true;
        //    txtDepreciationRule_TextChanged(sender, e);
        //}

        //protected void txtDepreciationRule_TextChanged(object sender, EventArgs e)
        //{
        //    DataRow My_DataRow;
        //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationRuleSetUp, txtDepreciationRuleCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDepreciationRuleCode.ID, out My_DataRow);

        //    hdfDepreciationRuleID.Value = My_DataRow["ID"].ToString();
        //    txtDepreciationRuleCode.Text = My_DataRow["Code"].ToString();
        //    txtDepreciationRuleDesc.Text = My_DataRow["Description"].ToString();

        //    if (hdfDepreciationRuleID.Value != "")
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbgroupby);
        //    }
        //    else
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepreciationRuleCode);
        //    }

        //    ViewState["ImageButtonClicked"] = false;
        //}

        protected void txtAccountCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;

            if (chkLedgerGroupWithoutOptBtn.Checked == true)
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccountGroup, txtAccountCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtAccountCode.ID, out My_DataRow);

                hdfAccountID.Value = My_DataRow["ID"].ToString();
                txtAccountCode.Text = My_DataRow["Code"].ToString();
                txtAccount.Text = My_DataRow["Description"].ToString();
            }
            else
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, txtAccountCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtAccountCode.ID, out My_DataRow,
                    Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), txtAccountCode.Text.ToString(), Convert.ToDateTime(objLogin_Information.NullDate), Convert.ToInt32(hdfChartOfAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartOfAccountID.Value), 0, 0, 0, 0, 0, 0, 0, BL_Common.Common.Enum_SituationID.None);

                hdfAccountID.Value = My_DataRow["ID"].ToString();
                txtAccountCode.Text = My_DataRow["Code"].ToString();
                txtAccount.Text = My_DataRow["Description"].ToString();
            }
            ViewState["ImageButtonClicked"] = false;

            if (hdfAccountID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAccountCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAccountCode);
            }
        }

        protected void imgbtnGeneralLedgerAccountWithoutGrid_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtGeneralLedgerAccountCodeWithoutGrid_TextChanged(sender, e);
        }

        protected void txtGeneralLedgerAccountCodeWithoutGrid_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;

            if (Convert.ToInt16(cmbReport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Cash_Bank_Book))
            {
                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Thirteen, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, txtGeneralLedgerAccountCodeWithoutGrid.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGeneralLedgerAccountCodeWithoutGrid.ID.ToString(), out My_DataRow,
                //    Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), txtGeneralLedgerAccountCodeWithoutGrid.Text.ToString(), Convert.ToDateTime(objLogin_Information.NullDate), Convert.ToInt32(hdfChartOfAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartOfAccountID.Value), 0, 0, 0, 0, 0, 0, 0, BL_Common.Common.Enum_SituationID.Seventeen);

                //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch, txtGeneralLedgerAccountCodeWithoutGrid.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGeneralLedgerAccountCodeWithoutGrid.ID.ToString(),
                //    out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, txtGeneralLedgerAccountCodeWithoutGrid.Text.ToString(), objLogin_Information.LoginCompanyChartOfAccountID, 0, false, 0, 0, 0);

                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance,
                    (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch, txtGeneralLedgerAccountCodeWithoutGrid.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGeneralLedgerAccountCodeWithoutGrid.ID.ToString(), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, txtGeneralLedgerAccountCodeWithoutGrid.Text.ToString(), objLogin_Information.LoginCompanyChartOfAccountID, Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.Bank_Cash_PTT_Account), false, 0, 0, 0);


                hdfGeneralLedgerAccountIDWithoutGrid.Value = My_DataRow["ID"].ToString();
                txtGeneralLedgerAccountCodeWithoutGrid.Text = My_DataRow["Code"].ToString();
                txtGeneralLedgerAccountWithoutGrid.Text = My_DataRow["Description"].ToString();
            }
            else if (Convert.ToInt16(cmbReport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Bank_Reconciliation))
            {
                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Forteen, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, txtGeneralLedgerAccountCodeWithoutGrid.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGeneralLedgerAccountCodeWithoutGrid.ID.ToString(), out My_DataRow,
                //Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), txtGeneralLedgerAccountCodeWithoutGrid.Text.ToString(), Convert.ToDateTime(objLogin_Information.NullDate), Convert.ToInt32(hdfChartOfAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartOfAccountID.Value), 0, 0, 0, 0, 0, 0, 0, BL_Common.Common.Enum_SituationID.Forteen);
                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Four, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, txtGeneralLedgerAccountCodeWithoutGrid.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGeneralLedgerAccountCodeWithoutGrid.ID.ToString(), out My_DataRow, objLogin_Information.LoginCompanyID, txtGeneralLedgerAccountCodeWithoutGrid.Text.ToString(), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, 0, 0, 0, 0, 0, 0, BL_Common.Common.Enum_SituationID.Four);


                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch, txtGeneralLedgerAccountCodeWithoutGrid.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGeneralLedgerAccountCodeWithoutGrid.ID.ToString(), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID,
                    objLogin_Information.LoginCompanyID, txtGeneralLedgerAccountCodeWithoutGrid.Text.ToString(),
                    objLogin_Information.LoginCompanyChartOfAccountID, Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.Bank_Cash_PTT_Account), false, 0, 0, 0);

                hdfGeneralLedgerAccountIDWithoutGrid.Value = My_DataRow["ID"].ToString();
                txtGeneralLedgerAccountCodeWithoutGrid.Text = My_DataRow["Code"].ToString();
                txtGeneralLedgerAccountWithoutGrid.Text = My_DataRow["Description"].ToString();
            }
            else
            {
                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Thirteen, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, txtGeneralLedgerAccountCodeWithoutGrid.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGeneralLedgerAccountCodeWithoutGrid.ID.ToString(), out My_DataRow,
                //    objLogin_Information.LoginCompanyID, txtGeneralLedgerAccountCodeWithoutGrid.Text.ToString(), Convert.ToDateTime(objLogin_Information.NullDate), objLogin_Information.LoginCompanyChartOfAccountID, 0, 0, 0, 0, 0, 0, 0, BL_Common.Common.Enum_SituationID.Thirteen);

                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch, txtGeneralLedgerAccountCodeWithoutGrid.Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), txtGeneralLedgerAccountCodeWithoutGrid.ID.ToString(),
                   out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, txtGeneralLedgerAccountCodeWithoutGrid.Text.ToString(), objLogin_Information.LoginCompanyChartOfAccountID, 0, false, 0, 0, 0);

                hdfGeneralLedgerAccountIDWithoutGrid.Value = My_DataRow["ID"].ToString();
                txtGeneralLedgerAccountCodeWithoutGrid.Text = My_DataRow["Code"].ToString();
                txtGeneralLedgerAccountWithoutGrid.Text = My_DataRow["Description"].ToString();
            }
            ViewState["ImageButtonClicked"] = false;

            if (hdfGeneralLedgerAccountIDWithoutGrid.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGeneralLedgerAccountCodeWithoutGrid);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGeneralLedgerAccountCodeWithoutGrid);
            }
        }

        protected void imgbtnOrganizationunit_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }

        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, txtOrganizationUnitCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.Two);
            ViewState["ImageButtonClicked"] = false;
            hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetailOrganizationUnit);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        #region Text_Change [Cost Center]

        protected void imgbtnCostCenterCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCostCenterCode_TextChanged(sender, e);
        }

        protected void txtCostCenterCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Controlling, (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter, txtCostCenterCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCostCenterCode.ID, out My_DataRow, txtCostCenterCode.Text.Trim(), Convert.ToInt32(hdfCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCostCenterID.Value), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, BL_Common.Common.Enum_SituationID.Two);
            ViewState["ImageButtonClicked"] = false;
            hdfCostCenterID.Value = My_DataRow["ID"].ToString();
            txtCostCenterCode.Text = My_DataRow["Code"].ToString();
            txtCostCenter.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["Description"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCostCenterCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCostCenterGroupCode);
            }
        }

        protected void imgbtnParentCostCenterCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtParentCostCenterCode_TextChanged(sender, e);
        }

        protected void txtParentCostCenterCode_TextChanged(object sender, EventArgs e)
        {
            hdfCostCenterIDWithSelection.Value = "";
            txtCostCenterCodeWithSelection.Text = "";
            txtCostCenterWithSelection.Text = "";

            Set_Grid_Value_From_DataSet_CostCenter(grdCostCenterInformation, true);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Four, false, (short)BL_Common.Common.Enum_SoftwareComponent.Controlling, (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter, txtParentCostCenterCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtParentCostCenterCode.ID, out My_DataRow, txtParentCostCenterCode.Text.Trim(), 0, 0, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, BL_Common.Common.Enum_SituationID.Four);
            ViewState["ImageButtonClicked"] = false;
            hdfParentCostCenterID.Value = My_DataRow["ID"].ToString();
            txtParentCostCenterCode.Text = My_DataRow["Code"].ToString();
            txtParentCostCenter.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["Description"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParentCostCenterCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParentCostCenterCode);
            }
        }

        protected void imgbtnCostCenterCodeWithSelection_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCostCenterCodeWithSelection_TextChanged(sender, e);
        }

        protected void txtCostCenterCodeWithSelection_TextChanged(object sender, EventArgs e)
        {
            //if (hdfParentCostCenterID.Value != "")
            //{
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Four, false, (short)BL_Common.Common.Enum_SoftwareComponent.Controlling, (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter, txtCostCenterCodeWithSelection.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCostCenterCodeWithSelection.ID, out My_DataRow, txtCostCenterCodeWithSelection.Text.Trim(), 0, Convert.ToInt32(hdfParentCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentCostCenterID.Value), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, BL_Common.Common.Enum_SituationID.Four);
            ViewState["ImageButtonClicked"] = false;
            hdfCostCenterIDWithSelection.Value = My_DataRow["ID"].ToString();
            txtCostCenterCodeWithSelection.Text = My_DataRow["Code"].ToString();
            txtCostCenterWithSelection.Text = My_DataRow["Description"].ToString();

            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCostCenterCodeWithSelection);
            //}
            //else
            //{
            //    ajxmngr.Alert((Session["RPT_RPT_ACC_Account_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString());
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParentCostCenterCode);
            //}
        }

        protected void imgbtnCostCenterGroupCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCostCenterGroupCode_TextChanged(sender, e);
        }

        protected void txtCostCenterGroupCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Controlling, (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenterGroup, txtCostCenterGroupCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCostCenterGroupCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfCostCenterGroupID.Value = My_DataRow["ID"].ToString();
            txtCostCenterGroupCode.Text = My_DataRow["Code"].ToString();
            txtCostCenterGroup.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["Description"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCostCenterGroupCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCostCenterGroupCode);
            }
        }
        #endregion

        #region Text_Change [Customer]
        protected void imgbtnCustomer_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerCode_TextChanged(sender, e);
        }

        protected void imgbtnCustomerCategory_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerCategoryCode_TextChanged(sender, e);
        }

        protected void imgbtnCustomerGroup_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerGroupCode_TextChanged(sender, e);
        }

        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            /*BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Five, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer,
                txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, 0, txtCustomerCode.Text.Trim(), 0, 0, Convert.ToInt32(hdfCustomerGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerGroupID.Value), Convert.ToInt32(hdfCustomerCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerCategoryID.Value), false, true, BL_Common.Common.Enum_SituationID.Five);

            ViewState["ImageButtonClicked"] = false;

            hdfCustomerID.Value = My_DataRow["ID"].ToString();
            txtCustomerCode.Text = My_DataRow["Code"].ToString();
            txtCustomer.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() != "")
            {
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCustomerInformation);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }*/

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


            DataRow My_DataRow = null;
            //sudhir
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, txtCustomerCode.Text.Trim(), 0, 0, 0, 0, false, true, BL_Common.Common.Enum_SituationID.None);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, txtCustomerCode.Text.Trim(), false, false, true, 0, 0, (byte)BL_Common.Common.Enum_Auto_sd_natureofbusiness.Trader_Sale);

            hdfCustomerID.Value = My_DataRow["ID"].ToString();
            txtCustomerCode.Text = My_DataRow["Code"].ToString();
            txtCustomer.Text = My_DataRow["Description"].ToString();

            ViewState["ImageButtonClicked"] = false;
        }

        protected void txtCustomerCategoryCode_TextChanged(object sender, EventArgs e)
        {
            hdfCustomerID.Value = "";
            txtCustomerCode.Text = "";
            txtCustomer.Text = "";

            Set_Grid_Value_From_DataSet_Customer(grdCustomerInformation, 0, 0, true);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomerCategory, txtCustomerCategoryCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCategoryCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;

            hdfCustomerCategoryID.Value = My_DataRow["ID"].ToString();
            txtCustomerCategoryCode.Text = My_DataRow["Code"].ToString();
            txtCustomerCategory.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSelectionTypeCustomer);
            }
            else
            {

            }
        }

        protected void txtCustomerGroupCode_TextChanged(object sender, EventArgs e)
        {
            hdfCustomerID.Value = "";
            txtCustomerCode.Text = "";
            txtCustomer.Text = "";

            Set_Grid_Value_From_DataSet_Customer(grdCustomerInformation, 0, 0, true);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomerGroup, txtCustomerGroupCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerGroupCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;

            hdfCustomerGroupID.Value = My_DataRow["ID"].ToString();
            txtCustomerGroupCode.Text = My_DataRow["Code"].ToString();
            txtCustomerGroup.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCategoryCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerGroupCode);
            }
        }

        #endregion

        #region Text_Change [Supplier]
        protected void imgbtnSupplier_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSupplierCode_TextChanged(sender, e);
        }

        protected void imgbtnSupplierCategory_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSupplierCategoryCode_TextChanged(sender, e);
        }

        protected void imgbtnSupplierGroup_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSupplierGroupCode_TextChanged(sender, e);
        }

        protected void txtSupplierCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Five, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtSupplierCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSupplierCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, txtSupplierCode.Text.Trim(), false, true, 0, 0, Convert.ToInt32(hdfSupplierCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierCategoryID.Value), Convert.ToInt32(hdfSupplierGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierGroupID.Value), BL_Common.Common.Enum_SituationID.Five);
            ViewState["ImageButtonClicked"] = false;

            hdfSupplierID.Value = My_DataRow["ID"].ToString();
            txtSupplierCode.Text = My_DataRow["Code"].ToString();
            txtSupplier.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, optDuration);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
            }
        }

        protected void txtSupplierCategoryCode_TextChanged(object sender, EventArgs e)
        {
            hdfSupplierID.Value = "";
            txtSupplierCode.Text = "";
            txtSupplier.Text = "";

            ViewState["SupplierCategory"] = 0;
            ViewState["SupplierGroup"] = 0;

            Set_Grid_Value_From_DataSet_Supplier(Convert.ToInt32(ViewState["SupplierCategory"]), Convert.ToInt32(ViewState["SupplierGroup"]), true);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplierCategory, txtSupplierCategoryCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSupplierCategoryCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;

            hdfSupplierCategoryID.Value = My_DataRow["ID"].ToString();
            txtSupplierCategoryCode.Text = My_DataRow["Code"].ToString();
            txtSupplierCategory.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSelectionTypeSupplier);
            }
            else
            {
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCode);
            }
        }


        protected void txtSupplierGroupCode_TextChanged(object sender, EventArgs e)
        {
            hdfSupplierID.Value = "";
            txtSupplierCode.Text = "";
            txtSupplier.Text = "";

            ViewState["SupplierCategory"] = 0;
            ViewState["SupplierGroup"] = 0;

            Set_Grid_Value_From_DataSet_Supplier(Convert.ToInt32(ViewState["SupplierCategory"]), Convert.ToInt32(ViewState["SupplierGroup"]), true);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplierGroup, txtSupplierGroupCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSupplierGroupCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;

            hdfSupplierGroupID.Value = My_DataRow["ID"].ToString();
            txtSupplierGroupCode.Text = My_DataRow["Code"].ToString();
            txtSupplierGroup.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCategoryCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierGroupCode);
            }
        }

        #endregion

        #endregion

        #region Grid_Event [AccountSubGroup]

        private void SetSelectColumn_AccountSubGroup()
        {
            DataSet SQL_MyDataSet_Detail_Information_AccountSubGroup = new DataSet();
            SQL_MyDataSet_Detail_Information_AccountSubGroup = Session["ACC_MAccountGroup_Detail_DataSet"] as DataSet;
            for (int i = 0; i < grdAccountSubGroupInformation.MasterTableView.Items.Count; i++)
            {
                (grdAccountSubGroupInformation.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information_AccountSubGroup.Tables[0].Rows[i][pconst_grdAccountSubGroupInformation_ColIndex_Select]);
            }
        }

        protected void grdAccountSubGroupInformation_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }

        protected void grdAccountSubGroupInformation_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdAccountSubGroupInformation.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                    dataItem.Selected = true;
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdAccountSubGroupInformation.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    dataItem.Selected = false;
                }
            }
        }

        protected void grdAccountSubGroupInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["AccountSubGroupInformation_Edit_Row"]) == true)
            {
                for (int i = 0; i < grdAccountSubGroupInformation.Items.Count; i++)
                {
                    grdAccountSubGroupInformation.Items[i].Edit = true;
                }
                grdAccountSubGroupInformation.Rebind();
                SetSelectColumn_AccountSubGroup();
                ViewState["AccountSubGroupInformation_Edit_Row"] = false;
            }
        }

        #endregion

        #region Grid_Event [GeneralLedgerAccount]

        private void SetSelectColumn_GeneralLedgerAccount()
        {
            DataSet SQL_MyDataSet_Detail_Information_GeneralLedgerAccount = new DataSet();
            SQL_MyDataSet_Detail_Information_GeneralLedgerAccount = Session["ACC_MGeneralLedgerAccount_Detail_DataSet"] as DataSet;
            for (int i = 0; i < grdGeneralLedgerAccountInformation.MasterTableView.Items.Count; i++)
            {
                (grdGeneralLedgerAccountInformation.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information_GeneralLedgerAccount.Tables[0].Rows[i][pconst_grdGeneralLedgerAccountInformation_ColIndex_Select]);
            }
        }

        protected void grdGeneralLedgerAccountInformation_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }

        protected void grdGeneralLedgerAccountInformation_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdGeneralLedgerAccountInformation.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                    dataItem.Selected = true;
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdGeneralLedgerAccountInformation.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    dataItem.Selected = false;
                }
            }
        }

        protected void grdGeneralLedgerAccountInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["GeneralLedgerAccountInformation_Edit_Row"]) == true)
            {
                for (int i = 0; i < grdGeneralLedgerAccountInformation.Items.Count; i++)
                {
                    grdGeneralLedgerAccountInformation.Items[i].Edit = true;
                }
                grdGeneralLedgerAccountInformation.Rebind();
                SetSelectColumn_GeneralLedgerAccount();
                ViewState["GeneralLedgerAccountInformation_Edit_Row"] = false;
            }
        }

        #endregion

        #region Grid_Event [GeneralLedgerAccount AccountTypeWise]

        private void SetSelectColumn_GeneralLedgerAccount_AccountTypeWise()
        {
            DataSet SQL_MyDataSet_Detail_Information_GeneralLedgerAccount_AccountTypeWise = new DataSet();
            SQL_MyDataSet_Detail_Information_GeneralLedgerAccount_AccountTypeWise = Session["ACC_MGeneralLedgerAccount_Detail_DataSet_AccountTypeWise"] as DataSet;
            for (int i = 0; i < grdGeneralLedgerAccountInformationAccountTypeWise.MasterTableView.Items.Count; i++)
            {
                (grdGeneralLedgerAccountInformationAccountTypeWise.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information_GeneralLedgerAccount_AccountTypeWise.Tables[0].Rows[i][pconst_grdGeneralLedgerAccountInformationAccountTypeWise_ColIndex_Select]);
            }
        }

        protected void grdGeneralLedgerAccountInformationAccountTypeWise_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }

        protected void grdGeneralLedgerAccountInformationAccountTypeWise_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdGeneralLedgerAccountInformationAccountTypeWise.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                    dataItem.Selected = true;
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdGeneralLedgerAccountInformationAccountTypeWise.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    dataItem.Selected = false;
                }
            }
        }

        protected void grdGeneralLedgerAccountInformationAccountTypeWise_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["GeneralLedgerAccountInformationAccountTypeWise_Edit_Row"]) == true)
            {
                for (int i = 0; i < grdGeneralLedgerAccountInformationAccountTypeWise.Items.Count; i++)
                {
                    grdGeneralLedgerAccountInformationAccountTypeWise.Items[i].Edit = true;
                }
                grdGeneralLedgerAccountInformationAccountTypeWise.Rebind();
                SetSelectColumn_GeneralLedgerAccount_AccountTypeWise();
                ViewState["GeneralLedgerAccountInformationAccountTypeWise_Edit_Row"] = false;
            }
        }

        #endregion

        #region Grid_Event [Customer]

        private void SetSelectColumn_Customer()
        {
            DataSet SQL_MyDataSet_Detail_Information_Customer = new DataSet();
            SQL_MyDataSet_Detail_Information_Customer = Session["SD_MCustomer_Detail_DataSet"] as DataSet;
            for (int i = 0; i < grdCustomerInformation.MasterTableView.Items.Count; i++)
            {
                (grdCustomerInformation.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information_Customer.Tables[0].Rows[i][pconst_grdCustomerInformation_ColIndex_Select]);
            }
        }

        protected void grdCustomerInformation_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }

        protected void grdCustomerInformation_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdCustomerInformation.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                    dataItem.Selected = true;
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdCustomerInformation.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    dataItem.Selected = false;
                }
            }
        }

        protected void grdCustomerInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["CustomerInformation_Edit_Row"]) == true)
            {
                for (int i = 0; i < grdCustomerInformation.Items.Count; i++)
                {
                    grdCustomerInformation.Items[i].Edit = true;
                }
                grdCustomerInformation.Rebind();
                SetSelectColumn_Customer();
                ViewState["CustomerInformation_Edit_Row"] = false;
            }
        }


        #endregion

        #region Grid_Event [Supplier]

        private void SetSelectColumn_Supplier()
        {
            DataSet SQL_MyDataSet_Detail_Information_Supplier = new DataSet();
            SQL_MyDataSet_Detail_Information_Supplier = Session["MM_MSupplier_Detail_DataSet"] as DataSet;
            for (int i = 0; i < grdSupplierInformation.MasterTableView.Items.Count; i++)
            {
                (grdSupplierInformation.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information_Supplier.Tables[0].Rows[i][pconst_grdSupplierInformation_ColIndex_Select]);
            }
        }

        protected void grdSupplierInformation_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }

        protected void grdSupplierInformation_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdSupplierInformation.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                    dataItem.Selected = true;
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdSupplierInformation.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    dataItem.Selected = false;
                }
            }
        }

        protected void grdSupplierInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["SupplierInformation_Edit_Row"]) == true)
            {
                for (int i = 0; i < grdSupplierInformation.Items.Count; i++)
                {
                    grdSupplierInformation.Items[i].Edit = true;
                }
                grdSupplierInformation.Rebind();
                SetSelectColumn_Supplier();
                ViewState["SupplierInformation_Edit_Row"] = false;
            }
        }


        #endregion

        #region Grid_Event [OU]

        private void SetSelectColumn_OrganizationUnit()
        {
            DataSet SQL_MyDataSet_Detail_Information_OrganizationUnit = new DataSet();
            SQL_MyDataSet_Detail_Information_OrganizationUnit = Session["LO_MOrganizationUnit_Detail_DataSet"] as DataSet;
            for (int i = 0; i < grdOrganizationUnitInformation.MasterTableView.Items.Count; i++)
            {
                (grdOrganizationUnitInformation.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information_OrganizationUnit.Tables[0].Rows[i][pconst_grdOrganizationUnitInformation_ColIndex_Select]);
            }
        }

        protected void grdOrganizationUnitInformation_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }

        protected void grdOrganizationUnitInformation_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdOrganizationUnitInformation.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                    dataItem.Selected = true;
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdOrganizationUnitInformation.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    dataItem.Selected = false;
                }
            }
        }

        protected void grdOrganizationUnitInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["OrganizationUnitInformation_Edit_Row"]) == true)
            {
                for (int i = 0; i < grdOrganizationUnitInformation.Items.Count; i++)
                {
                    grdOrganizationUnitInformation.Items[i].Edit = true;
                }
                grdOrganizationUnitInformation.Rebind();
                SetSelectColumn_OrganizationUnit();
                ViewState["OrganizationUnitInformation_Edit_Row"] = false;
            }
        }
        #endregion


        #region Grid_Event [CostCenter]

        private void SetSelectColumn_CostCenter()
        {
            DataSet SQL_MyDataSet_Detail_Information_CostCenter = new DataSet();
            SQL_MyDataSet_Detail_Information_CostCenter = Session["CTRL_MCostCenter_Detail_DataSet"] as DataSet;
            for (int i = 0; i < grdCostCenterInformation.MasterTableView.Items.Count; i++)
            {
                (grdCostCenterInformation.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information_CostCenter.Tables[0].Rows[i][pconst_grdCostCenterInformation_ColIndex_Select]);
            }
        }

        protected void grdCostCenterInformation_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }

        protected void grdCostCenterInformation_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdCostCenterInformation.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                    dataItem.Selected = true;
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdCostCenterInformation.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    dataItem.Selected = false;
                }
            }
        }

        protected void grdCostCenterInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["CostCenterInformation_Edit_Row"]) == true)
            {
                for (int i = 0; i < grdCostCenterInformation.Items.Count; i++)
                {
                    grdCostCenterInformation.Items[i].Edit = true;
                }
                grdCostCenterInformation.Rebind();
                SetSelectColumn_CostCenter();
                ViewState["CostCenterInformation_Edit_Row"] = false;
            }
        }


        #endregion


        protected void chkLedgerGroup_CheckedChanged(object sender, EventArgs e)
        {
            LedgerGroupChanged();
            if (chkLedgerGroup.Checked)
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccountGroup, txtGeneralLedgerAccountCode, txtGeneralLedgerAccountCode.ID, imgbtnGeneralLedgerAccount.ID, "", 0, "");
            }
            else
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, txtGeneralLedgerAccountCode, txtGeneralLedgerAccountCode.ID, imgbtnGeneralLedgerAccount.ID, "", 0, "");
            }
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAccountCode);
        }

        protected void chkLedgerGroupWithoutOptBtn_CheckedChanged(object sender, EventArgs e)
        {
            LedgerGroupChanged();
            if (chkLedgerGroupWithoutOptBtn.Checked)
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccountGroup, txtAccountCode, txtAccountCode.ID, imgbtnAccount.ID, "", 0, "");
            }
            else
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, txtAccountCode, txtAccountCode.ID, imgbtnAccount.ID, "", 0, "");
            }
        }

        protected void chkDspInformationInLocalCurrency_CheckedChanged(object sender, EventArgs e)
        {
            InformationInLocalCurrency();
        }


        protected void chkIncludeBalanceUnderBranchCostCenter_CheckedChanged(object sender, EventArgs e)
        {

        }


        protected void InformationInLocalCurrency()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (pnlCurrency.Visible)
            {
                if (chkDspInformationInLocalCurrency.Checked)
                {
                    lblCurrency.Font.Bold = false;
                    cmbCurrency.Enabled = false;
                    rqfvCurrency.Enabled = false;
                    cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
                }
                else
                {
                    lblCurrency.Font.Bold = true;
                    cmbCurrency.Enabled = true;
                    rqfvCurrency.Enabled = true;
                    cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
                }
            }

        }
        protected void LedgerGroupWithoutOptBtnChanged()
        {
            if (pnlAccountInformation.Visible == true)
            {
                if (chkLedgerGroupWithoutOptBtn.Checked == true)
                {
                    hdfAccountID.Value = "";
                    txtAccountCode.Text = "";
                    txtAccount.Text = "";

                    //pnlAccountGroup.Enabled = false;

                    cmbSelectionTypeGeneralLedgerAccount.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_ACC_Account, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType);
                    SelectionTypeGeneralLedgerAccountChange();
                    //SelectionTypeGLAccountChange();
                    //cmbSelectionTypeGeneralLedgerAccount.Enabled = false;
                }
                else
                {

                    //   pnlAccountGroup.Enabled = true;
                    SelectionTypeGeneralLedgerAccountChange();
                    //SelectionTypeGLAccountChange();
                    //cmbSelectionTypeGeneralLedgerAccount.Enabled = true;
                }
            }
        }

        protected void LedgerGroupChanged()
        {
            if (pnlLedgerGroup.Visible == true || pnlAccountInformation.Visible)
            {
                if (chkLedgerGroup.Checked == true || chkLedgerGroupWithoutOptBtn.Checked == true)
                {
                    //Nikhil
                    if (Convert.ToInt16(cmbReport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Yearly_Summary_Activity)
                        || Convert.ToInt16(cmbReport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Cost_Center_Statement))
                    {
                        txtAccount.Text = "";
                        txtAccountCode.Text = "";
                        hdfAccountID.Value = "";
                        txtAccountGroupCode.Text = "";
                        hdfAccountGroupID.Value = "";
                        txtAccountGroup.Text = "";
                        pnlAccountGroup.Visible = false;
                    }
                    else
                    //Nikhil
                    {
                        optIndividual.Checked = true;
                        optConsolidated.Checked = false;
                        optIndividual.Enabled = true;
                        optConsolidated.Enabled = true;

                        hdfAccountGroupID.Value = "";
                        txtAccountGroupCode.Text = "";
                        txtAccountGroup.Text = "";

                        hdfGeneralLedgerAccountID.Value = "";
                        txtGeneralLedgerAccountCode.Text = "";
                        txtGeneralLedgerAccount.Text = "";

                        pnlAccountGroup.Visible = true;
                        pnlAccountGroup.Enabled = false;
                        rqfvAccountGroupCode.Enabled = false;

                    }
                    if (chkLedgerGroup.Checked)
                    {
                        BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccountGroup, txtGeneralLedgerAccountCode, txtGeneralLedgerAccountCode.ID, imgbtnGeneralLedgerAccount.ID, "", 0, "");
                    }

                    if (chkLedgerGroupWithoutOptBtn.Checked)
                    {
                        BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccountGroup, txtAccountCode, txtAccountCode.ID, imgbtnAccount.ID, "", 0, "");
                    }
                    cmbSelectionTypeGeneralLedgerAccount.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_ACC_Account, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType);
                    SelectionTypeGeneralLedgerAccountChange();
                    cmbSelectionTypeGeneralLedgerAccount.Enabled = false;
                }
                else
                {
                    optIndividual.Checked = false;
                    optConsolidated.Checked = false;
                    optIndividual.Enabled = false;
                    optConsolidated.Enabled = false;
                    txtAccount.Text = "";
                    txtAccountCode.Text = "";
                    hdfAccountID.Value = "";
                    txtAccountGroupCode.Text = "";
                    hdfAccountGroupID.Value = "";
                    txtAccountGroup.Text = "";
                    hdfGeneralLedgerAccountID.Value = "";
                    txtGeneralLedgerAccountCode.Text = "";
                    txtGeneralLedgerAccount.Text = "";
                    if (Convert.ToInt16(cmbReport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Yearly_Summary_Activity)
                        | Convert.ToInt16(cmbReport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Cost_Center_Statement))
                    {
                        pnlAccountGroup.Visible = false;
                        rqfvAccountGroupCode.Enabled = false;
                    }
                    else
                    {
                        pnlAccountGroup.Visible = true;
                        pnlAccountGroup.Enabled = true;
                        rqfvAccountGroupCode.Enabled = true;

                    }
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, txtGeneralLedgerAccountCode, txtGeneralLedgerAccountCode.ID, imgbtnGeneralLedgerAccount.ID, "", 0, "");
                    //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, txtGeneralLedgerAccountCode, txtGeneralLedgerAccountCode.ID, imgbtnGeneralLedgerAccount.ID, "", 0, "");
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, txtAccountCode, txtAccountCode.ID, imgbtnAccount.ID, "", 0, "");

                    SelectionTypeGeneralLedgerAccountChange();
                    cmbSelectionTypeGeneralLedgerAccount.Enabled = true;
                }
            }
        }



        protected void cmbAccountType_SelectedIndexChanged(object sender, EventArgs e)
        {
            AccountTypeChanged();
        }

        protected void AccountTypeChanged()
        {
            Set_Grid_Value_From_DataSet_GeneralLedgerAccount_AccountTypeWise(0, 0, BL_Common.Common.Enum_SituationID.None, true);
        }

        protected void optAccountGroup_CheckedChanged(object sender, EventArgs e)
        {
            //if (
            //    Convert.ToInt16(cmbReport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Account_Breakdown)
            //    )
            //{
            //    hdfAccountGroupID.Value = "";
            //    txtAccountGroupCode.Text = "";
            //    txtAccountGroup.Text = "";

            //    hdfGeneralLedgerAccountIDWithoutGrid.Value = "";
            //    txtGeneralLedgerAccountCodeWithoutGrid.Text = "";
            //    txtGeneralLedgerAccountWithoutGrid.Text = "";

            //    Group_GLChanged_For_TextChange();
            //}
            if (
            Convert.ToInt16(cmbReport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Account_Breakdown)
            )
            {
                Group_GLChanged();
                Set_Control_SelectionTypeAccountSubGroup();
                Set_Control_SelectionTypeGeneralLedgerAccount();
            }
            else if (
            Convert.ToInt16(cmbReport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Yearly_Summary_Activity)
            )
            {
                Group_GLChanged();
                Set_Control_SelectionTypeAccountSubGroup();
                Set_Control_SelectionTypeGeneralLedgerAccount();
            }
            else
            {
                Group_GLChanged();
                Set_Control_SelectionTypeAccountSubGroup();
                Set_Control_SelectionTypeGeneralLedgerAccount();
            }
        }

        protected void optGeneralLedger_CheckedChanged(object sender, EventArgs e)
        {
            //if (
            //    Convert.ToInt16(cmbReport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Account_Breakdown)
            //    )
            //{
            //    hdfAccountGroupID.Value = "";
            //    txtAccountGroupCode.Text = "";
            //    txtAccountGroup.Text = "";

            //    hdfGeneralLedgerAccountIDWithoutGrid.Value = "";
            //    txtGeneralLedgerAccountCodeWithoutGrid.Text = "";
            //    txtGeneralLedgerAccountWithoutGrid.Text = "";

            //    Group_GLChanged_For_TextChange();
            //}
            if (Convert.ToInt16(cmbReport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Account_Breakdown))
            {
                Group_GLChanged();
                Set_Control_SelectionTypeAccountSubGroup();
                Set_Control_SelectionTypeGeneralLedgerAccount();
            }
            else
            {
                Group_GLChanged();
                Set_Control_SelectionTypeAccountSubGroup();
                Set_Control_SelectionTypeGeneralLedgerAccount();
            }
        }

        protected void Group_GLChanged_For_TextChange()
        {
            if (pnlOption.Visible == true)
            {
                if (optAccountGroup.Checked == true)
                {
                    pnlAccountGroup.Visible = true;
                    optIndividual.Visible = true;
                    optConsolidated.Visible = true;
                    pnlGeneralLedgerAccountInformationWithoutGrid.Visible = false;

                    pnlAccountSubGroupInformation.Visible = false;
                    pnlGeneralLedgerAccountInformation.Visible = false;
                }
                else if (optGeneralLedger.Checked == true)
                {
                    pnlAccountGroup.Visible = false;
                    optIndividual.Visible = false;
                    optConsolidated.Visible = false;
                    pnlGeneralLedgerAccountInformationWithoutGrid.Visible = true;

                    pnlAccountSubGroupInformation.Visible = false;
                    pnlGeneralLedgerAccountInformation.Visible = false;
                }
            }
            else
            {
                optIndividual.Visible = true;
                optConsolidated.Visible = true;
                pnlAccountGroup.Visible = false;
                pnlGeneralLedgerAccountInformationWithoutGrid.Visible = false;
            }
        }
        protected void Group_GLChanged()
        {
            optIndividual.Visible = true;
            optConsolidated.Visible = true;

            if ((pnlOption.Visible == true)
                && (Convert.ToInt16(cmbReport.SelectedValue) != Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Yearly_Summary_Activity))
                && (Convert.ToInt16(cmbReport.SelectedValue) != Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Account_Breakdown))
                && (Convert.ToInt16(cmbReport.SelectedValue) != Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Cost_Center_Statement)))
            {
                if (optAccountGroup.Checked == true)
                {
                    rqfvAccountGroupCode.Enabled = true;
                    lblAccountGroup.Font.Bold = true;
                    pnlAccountSubGroupInformation.Visible = true;
                    pnlGeneralLedgerAccountInformation.Visible = false;
                    chkLedgerGroup.Checked = false;
                    LedgerGroupChanged();
                    pnlLedgerGroup.Visible = false;
                }
                else if (optGeneralLedger.Checked == true)
                {
                    rqfvAccountGroupCode.Enabled = true;
                    lblAccountGroup.Font.Bold = true;
                    pnlAccountSubGroupInformation.Visible = false;
                    pnlGeneralLedgerAccountInformation.Visible = true;
                    pnlLedgerGroup.Visible = true;
                    LedgerGroupChanged();
                }
            }
            else if ((Convert.ToInt16(cmbReport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Account_Breakdown)))
            {
                if (optAccountGroup.Checked == true)
                {
                    rqfvAccountGroupCode.Enabled = true;
                    lblAccountGroup.Font.Bold = true;
                    pnlAccountSubGroupInformation.Visible = false;
                    pnlGeneralLedgerAccountInformation.Visible = false;
                    chkLedgerGroup.Checked = false;
                    pnlLedgerGroup.Visible = false;
                    LedgerGroupChanged();
                }
                else if (optGeneralLedger.Checked == true)
                {
                    rqfvAccountGroupCode.Enabled = true;
                    lblAccountGroup.Font.Bold = true;
                    pnlAccountSubGroupInformation.Visible = false;
                    pnlGeneralLedgerAccountInformation.Visible = false;
                    pnlLedgerGroup.Visible = true;
                    LedgerGroupChanged();
                }
            }
            else if (Convert.ToInt16(cmbReport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Yearly_Summary_Activity))
            //|| Convert.ToInt16(cmbReport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Cost_Center_Statement))
            {
                if (optAccountGroup.Checked == true)
                {
                    rqfvAccountGroupCode.Enabled = true;
                    lblAccount.Font.Bold = true;
                    rqfvGLAccount.Enabled = false;
                    lblAccountGroup.Font.Bold = true;
                    pnlAccountGroup.Visible = true;
                    pnlAccountSubGroupInformation.Visible = false;
                    pnlGeneralLedgerAccountInformation.Visible = false;
                    chkLedgerGroup.Checked = false;
                    pnlLedgerGroup.Visible = false;
                    pnlAccountInformation.Visible = false;
                    LedgerGroupChanged();
                }
                else if (optGeneralLedger.Checked == true)
                {
                    rqfvAccountGroupCode.Enabled = false;
                    lblAccountGroup.Font.Bold = false;
                    pnlAccountSubGroupInformation.Visible = false;
                    pnlGeneralLedgerAccountInformation.Visible = false;
                    //pnlLedgerGroup.Visible = ttue;
                    //Nikhik
                    lblAccount.Font.Bold = true;
                    rqfvGLAccount.Enabled = true;
                    pnlLedgerGroup.Visible = false;
                    pnlAccountInformation.Visible = true;
                    pnlAccountGroup.Visible = false;
                    //Nikhil
                    LedgerGroupChanged();
                }
            }
            else if (Convert.ToInt16(cmbReport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Cost_Center_Statement))
            {
                if (optAccountGroup.Checked == true)
                {
                    rqfvAccountGroupCode.Enabled = false;
                    lblAccount.Font.Bold = false;
                    rqfvGLAccount.Enabled = false;
                    lblAccountGroup.Font.Bold = false;
                    pnlAccountGroup.Visible = true;
                    pnlAccountSubGroupInformation.Visible = false;
                    pnlGeneralLedgerAccountInformation.Visible = false;
                    chkLedgerGroup.Checked = false;
                    pnlLedgerGroup.Visible = false;
                    pnlAccountInformation.Visible = false;
                    LedgerGroupChanged();
                }
                else if (optGeneralLedger.Checked == true)
                {
                    rqfvAccountGroupCode.Enabled = false;
                    lblAccountGroup.Font.Bold = false;
                    pnlAccountSubGroupInformation.Visible = false;
                    pnlGeneralLedgerAccountInformation.Visible = false;
                    //pnlLedgerGroup.Visible = ttue;
                    //Nikhik
                    lblAccount.Font.Bold = false;
                    rqfvGLAccount.Enabled = false;
                    pnlLedgerGroup.Visible = false;
                    pnlAccountInformation.Visible = true;
                    pnlAccountGroup.Visible = false;
                    //Nikhil
                    LedgerGroupChanged();
                }
            }
            else
            {
                rqfvAccountGroupCode.Enabled = false;
                lblAccount.Font.Bold = false;
                rqfvGLAccount.Enabled = false;
                lblAccountGroup.Font.Bold = false;
                pnlAccountSubGroupInformation.Visible = false;
                pnlGeneralLedgerAccountInformationWithoutGrid.Visible = false;
                chkLedgerGroup.Checked = false;
                pnlLedgerGroup.Visible = false;
                pnlAccountInformation.Visible = false;
                //Nikhil
                pnlAccountGroup.Visible = false;
                //Nikhil
                LedgerGroupChanged();
            }
        }

        #region Print_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Print_Validation(BL_Common.Common.Enum_SoftwareSubComponent enum_SoftwareSubcomponentID)
        {
            objWS_Admin = new WS_DentaSoft.WS_Admin();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                switch (enum_SoftwareSubcomponentID)
                {
                    case BL_Common.Common.Enum_SoftwareSubComponent.Account_Balance:
                    case BL_Common.Common.Enum_SoftwareSubComponent.Cost_Center_Statement:
                        {
                            if (objWS_Admin.Check_Systemconfiguration_MPhase(Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt16(BL_Common.Common.Enum_SituationID.None)) == false)
                            {
                                ajxmngr.Alert((Session["RPT_RPT_ACC_Account_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReport);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }

                            if (hdfCostCenterIDWithSelection.Value == "" || hdfCostCenterIDWithSelection.Value == "0")
                            {
                                ajxmngr.Alert("Please Provide Cost Center");
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCostCenterCodeWithSelection);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                        break;
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                objWS_Admin = null;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }
        #endregion

        #region Operation_Button

        protected void btnPrint_Click(object sender, EventArgs e)
        {

            if (Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {

                    try
                    {
                        RadTreeView treeViewNumberingSystem = (RadTreeView)cmbReport.Items[0].FindControl("rdtrvwReport");

                        BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                        objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                        objWS_Report = new WS_DentaSoft.WS_Reports();

                        ReportDocument myReportDocument = new ReportDocument();

                        switch (Convert.ToInt16(treeViewNumberingSystem.SelectedValue))
                        {
                            case (short)BL_Common.Common.Enum_SoftwareSubComponent.Cost_Center_Statement:
                                {
                                    if (Print_Validation(BL_Common.Common.Enum_SoftwareSubComponent.Cost_Center_Statement) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                    {
                                        int varID = 0;
                                        string varCode, varDesc;

                                        if (optAccountGroup.Checked)
                                        {
                                            varID = Convert.ToInt32(hdfAccountGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAccountGroupID.Value);
                                            varCode = txtAccountGroupCode.Text.Trim();
                                            varDesc = txtAccountGroup.Text.Trim();
                                        }
                                        else
                                        {
                                            varID = Convert.ToInt32(hdfAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAccountID.Value);
                                            varCode = txtAccountCode.Text.Trim();
                                            varDesc = txtAccount.Text.Trim();
                                        }
                                        // Old Code
                                        //myReportDocument.Load(Server.MapPath("rpt_acc_Cost_Center_Statement.rpt"));
                                        //if (objWS_Report.Cost_Center_Statement(Session, this, myReportDocument, 0,
                                        //    Convert.ToByte(cmbNatureOfBusiness.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNatureOfBusiness.SelectedValue), cmbNatureOfBusiness.SelectedItem.Text.Trim(),
                                        //    Convert.ToInt32(hdfChartOfAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartOfAccountID.Value), txtChartOfAccountCode.Text.Trim(), txtChartOfAccount.Text.Trim(),
                                        //    Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), txtCompanyCode.Text.Trim(), txtCompany.Text.Trim(),
                                        //    Convert.ToInt32(hdfParentCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentCostCenterID.Value), txtParentCostCenterCode.Text.Trim(), txtParentCostCenter.Text.Trim(),
                                        //    Convert.ToInt32(hdfCostCenterIDWithSelection.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCostCenterIDWithSelection.Value),
                                        //    Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                                        //    Convert.ToByte(cmbSelectionTypeCostCenter.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeCostCenter.SelectedValue), Convert.ToString(cmbSelectionTypeCostCenter.SelectedItem.Text.Trim()),
                                        //    Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartingDate.SelectedDate)), Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEndingDate.SelectedDate)),
                                        //    optAccountGroup.Checked, chkLedgerGroupWithoutOptBtn.Checked,
                                        //    varID, varCode, varDesc,
                                        //    !(chkIncludeBalanceUnderBranchCostCenter.Checked), false, chkIncludeZeroInformation.Checked, chkDspInformationInLocalCurrency.Checked, chkIndividualPages.Checked,
                                        //    Convert.ToString((Session["CTRL_MCostCenter_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["CTRL_MCostCenter_Detail_DataSet"] as DataSet).Tables[0].TableName),
                                        //    (Session["CTRL_MCostCenter_Detail_DataSet"] as DataSet)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                        //{
                                        //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbChequeStatus);
                                        //    return;
                                        //}

                                        myReportDocument.Load(Server.MapPath(@"~/Reports1/rpt_acc_CostCenterStatement.rpt"));
                                        if (objWS_Report.Cost_Center_Statement_New(Session, this, myReportDocument,
                                           Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
                                            Convert.ToInt32(hdfCostCenterIDWithSelection.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCostCenterIDWithSelection.Value),
                                            txtCostCenterCodeWithSelection.Text,
                                            Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartingDate.SelectedDate)), Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEndingDate.SelectedDate)),
                                            0) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbChequeStatus);
                                            return;
                                        }
                                    }

                                }
                                break;

                            #region Cash_Bank_Book & Bank Reconcilation
                            case (short)BL_Common.Common.Enum_SoftwareSubComponent.Cash_Bank_Book:
                                {
                                    lblMessage.Text = "Cash_Bank_Book";
                                    myReportDocument.Load(Server.MapPath("rpt_acc_CashBankBook.rpt"));
                                    lblMessage.Text = "Load Report";
                                    if (objWS_Report.Cash_Bank_Book_Bank_Reconcilation(Session, this, myReportDocument,
                                        Convert.ToByte(cmbNatureOfBusiness.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNatureOfBusiness.SelectedValue), Convert.ToInt16(cmbReport.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReport.SelectedValue),
                                        cmbNatureOfBusiness.SelectedItem.Text.Trim(),
                                        Convert.ToInt32(hdfChartOfAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartOfAccountID.Value),
                                        txtChartOfAccountCode.Text.Trim(), txtChartOfAccount.Text.Trim(),
                                        Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
                                        txtCompanyCode.Text.Trim()
                                        , txtCompany.Text.Trim(), Convert.ToInt32(hdfAccountGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAccountGroupID.Value),
                                        txtAccountGroupCode.Text.Trim(), txtAccountGroup.Text.Trim(),
                                        Convert.ToInt32(hdfGeneralLedgerAccountIDWithoutGrid.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType :
                                        hdfGeneralLedgerAccountIDWithoutGrid.Value), txtGeneralLedgerAccountCodeWithoutGrid.Text.Trim(),
                                        txtGeneralLedgerAccountWithoutGrid.Text.Trim(), Convert.ToByte(cmbChequeStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbChequeStatus.SelectedValue), Convert.ToString(cmbChequeStatus.SelectedItem.Text.Trim()), Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartingDate.SelectedDate)), Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEndingDate.SelectedDate)),
                                        Convert.ToString((Session["ACC_MAccountSubGroup_Detail_DataSet"] as DataSet).DataSetName),
                                        Convert.ToString((Session["ACC_MAccountSubGroup_Detail_DataSet"] as DataSet).Tables[0].TableName),
                                        (Session["ACC_MAccountSubGroup_Detail_DataSet"] as DataSet)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbChequeStatus);
                                        return;
                                    }
                                    lblMessage.Text = "success";

                                }
                                break;
                            case (short)BL_Common.Common.Enum_SoftwareSubComponent.Bank_Reconciliation:
                                {
                                    myReportDocument.Load(Server.MapPath("rpt_acc_BankReconciliation.rpt"));
                                    if (objWS_Report.Accountwise_Bank_Reconcilation(Session, this, myReportDocument, Convert.ToByte(cmbNatureOfBusiness.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNatureOfBusiness.SelectedValue), cmbNatureOfBusiness.SelectedItem.Text.Trim(), Convert.ToInt32(hdfChartOfAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartOfAccountID.Value), txtChartOfAccountCode.Text.Trim(), txtChartOfAccount.Text.Trim(), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), txtCompanyCode.Text.Trim()
                                        , txtCompany.Text.Trim(), Convert.ToInt32(hdfAccountGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAccountGroupID.Value), txtAccountGroupCode.Text.Trim(), txtAccountGroup.Text.Trim(), Convert.ToInt32(hdfGeneralLedgerAccountIDWithoutGrid.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGeneralLedgerAccountIDWithoutGrid.Value), txtGeneralLedgerAccountWithoutGrid.Text.Trim(), txtGeneralLedgerAccountWithoutGrid.Text.Trim(), Convert.ToByte(cmbChequeStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbChequeStatus.SelectedValue), Convert.ToString(cmbChequeStatus.SelectedItem.Text.Trim()), Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartingDate.SelectedDate)), Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEndingDate.SelectedDate))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbChequeStatus);
                                        return;
                                    }

                                }
                                break;
                            #endregion

                            #region Yearly_Summary_Activity
                            case (short)BL_Common.Common.Enum_SoftwareSubComponent.Yearly_Summary_Activity:
                                {
                                    int varID = 0;
                                    string varCode, varDesc;

                                    if (optAccountGroup.Checked)
                                    {
                                        varID = Convert.ToInt32(hdfAccountGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAccountGroupID.Value);
                                        varCode = txtAccountGroupCode.Text.Trim();
                                        varDesc = txtAccountGroup.Text.Trim();
                                    }
                                    else
                                    {
                                        varID = Convert.ToInt32(hdfAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAccountID.Value);
                                        varCode = txtAccountCode.Text.Trim();
                                        varDesc = txtAccount.Text.Trim();
                                    }
                                    myReportDocument.Load(Server.MapPath("rpt_acc_YearlySummaryActivity.rpt"));
                                    if (objWS_Report.Yearly_summary_activity(
                                        Session, this, myReportDocument,
                                        Convert.ToByte(cmbNatureOfBusiness.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNatureOfBusiness.SelectedValue), cmbNatureOfBusiness.SelectedItem.Text.Trim(),
                                        Convert.ToInt32(hdfChartOfAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartOfAccountID.Value), txtChartOfAccountCode.Text.Trim(), txtChartOfAccount.Text.Trim(),
                                        Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), txtCompanyCode.Text.Trim(), txtCompany.Text.Trim(),
                                        varID, varCode, varDesc, Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), cmbCurrency.SelectedItem.Text.Trim(),
                                        optAccountGroup.Checked, chkLedgerGroup.Checked
                                        ) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReport);
                                        return;
                                    }

                                }
                                break;
                            #endregion

                            #region Interim_Profitability
                            case (short)BL_Common.Common.Enum_SoftwareSubComponent.Interim_Profitability:
                                {
                                    switch (Convert.ToInt16(cmbReportType.SelectedValue))
                                    {
                                        case (short)BL_Common.Common.Enum_Auto_MM_ReportType.Summary:
                                            {
                                                myReportDocument.Load(Server.MapPath("rpt_acc_Interim_Profitability_Summary.rpt"));
                                                if (objWS_Report.Interim_Profitability(
                                                    Session, this, myReportDocument,
                                                    Convert.ToByte(cmbNatureOfBusiness.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNatureOfBusiness.SelectedValue), cmbNatureOfBusiness.SelectedItem.Text.Trim(),
                                                    Convert.ToInt32(hdfChartOfAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartOfAccountID.Value), txtChartOfAccountCode.Text.Trim(), txtChartOfAccount.Text.Trim(),
                                                    Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), txtCompanyCode.Text.Trim(), txtCompany.Text.Trim(),
                                                    true) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                                {
                                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReport);
                                                    return;
                                                }
                                            }
                                            break;
                                        case (short)BL_Common.Common.Enum_Auto_MM_ReportType.Detail:
                                            {
                                                myReportDocument.Load(Server.MapPath("rpt_acc_Interim_Profitability_Detail.rpt"));
                                                if (objWS_Report.Interim_Profitability(
                                                    Session, this, myReportDocument,
                                                    Convert.ToByte(cmbNatureOfBusiness.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNatureOfBusiness.SelectedValue), cmbNatureOfBusiness.SelectedItem.Text.Trim(),
                                                    Convert.ToInt32(hdfChartOfAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartOfAccountID.Value), txtChartOfAccountCode.Text.Trim(), txtChartOfAccount.Text.Trim(),
                                                    Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), txtCompanyCode.Text.Trim(), txtCompany.Text.Trim(),
                                                    false) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                                {
                                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReport);
                                                    return;
                                                }
                                            }
                                            break;
                                    }

                                }
                                break;
                            #endregion

                            #region Account_balance
                            case (short)BL_Common.Common.Enum_SoftwareSubComponent.Account_Balance:
                                {
                                    switch (Convert.ToInt16(cmbReportType.SelectedValue))
                                    {
                                        case (short)BL_Common.Common.Enum_Auto_MM_ReportType.General:
                                            {
                                                myReportDocument.Load(Server.MapPath("rpt_acc_AccountBalance_General.rpt"));
                                                if (objWS_Report.Account_blance_general(Session, this, myReportDocument, Convert.ToByte(cmbNatureOfBusiness.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNatureOfBusiness.SelectedValue), cmbNatureOfBusiness.SelectedItem.Text.Trim(), Convert.ToInt32(hdfChartOfAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartOfAccountID.Value), txtChartOfAccountCode.Text.Trim(), txtChartOfAccount.Text.Trim(), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), txtCompanyCode.Text.Trim()
                                                   , txtCompany.Text.Trim(), Convert.ToBoolean(chkLedgerGroup.Checked), Convert.ToBoolean(optConsolidated.Checked), Convert.ToInt32(hdfAccountGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAccountGroupID.Value), Convert.ToInt32(hdfGeneralLedgerAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGeneralLedgerAccountID.Value), Convert.ToInt32(hdfGeneralLedgerAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGeneralLedgerAccountID.Value), txtAccountGroupCode.Text.Trim(), txtAccountGroup.Text.Trim(), Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartingDate.SelectedDate)), Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEndingDate.SelectedDate)), Convert.ToBoolean(chkIncludeZeroBalance.Checked), Convert.ToByte(cmbSelectionTypeGeneralLedgerAccount.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeGeneralLedgerAccount.SelectedValue), cmbSelectionTypeGeneralLedgerAccount.Text.Trim(), Convert.ToString((Session["ACC_MAccountSubGroup_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["ACC_MAccountSubGroup_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["ACC_MAccountSubGroup_Detail_DataSet"] as DataSet)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                                {
                                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbChequeStatus);
                                                    return;
                                                }
                                            }
                                            break;
                                        case (short)BL_Common.Common.Enum_Auto_MM_ReportType.Age:
                                            {
                                                if (Print_Validation(BL_Common.Common.Enum_SoftwareSubComponent.Account_Balance) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                {
                                                    myReportDocument.Load(Server.MapPath("rpt_acc_AccountBalance_Age.rpt"));

                                                    // Session["ACC_MAccountSubGroup_Detail_DataSet"]
                                                    if (objWS_Report.Account_Balance_Age(Session, this, myReportDocument, Convert.ToByte(cmbReportType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReportType.SelectedValue), cmbReportType.SelectedItem.Text.Trim(), Convert.ToByte(cmbNatureOfBusiness.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNatureOfBusiness.SelectedValue), cmbNatureOfBusiness.SelectedItem.Text.Trim(), Convert.ToInt32(hdfChartOfAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartOfAccountID.Value), txtChartOfAccountCode.Text.Trim(), txtChartOfAccount.Text.Trim(), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), txtCompanyCode.Text.Trim()
                                                        , txtCompany.Text.Trim(), Convert.ToInt32(hdfGeneralLedgerAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGeneralLedgerAccountID.Value), txtAccountGroupCode.Text.Trim(), txtAccountGroup.Text.Trim(), Convert.ToInt32(hdfGeneralLedgerAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGeneralLedgerAccountID.Value), txtGeneralLedgerAccountCode.Text.Trim(), txtGeneralLedgerAccount.Text.Trim(), Convert.ToByte(cmbSelectionTypeGeneralLedgerAccount.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeGeneralLedgerAccount.SelectedValue), cmbSelectionTypeGeneralLedgerAccount.Text.Trim(), (optGeneralLedger.Checked == true ? optGeneralLedger.Text.Trim() : optAccountGroup.Text.Trim()), Convert.ToBoolean(chkLedgerGroup.Checked), Convert.ToBoolean(optConsolidated.Checked), Convert.ToInt32(hdfAccountGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAccountGroupID.Value), Convert.ToInt32(hdfGeneralLedgerAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGeneralLedgerAccountID.Value), Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartingDate.SelectedDate)), Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEndingDate.SelectedDate)), Convert.ToBoolean(chkIncludeZeroBalance.Checked), Convert.ToString((Session["ACC_MGeneralLedgerAccount_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["ACC_MGeneralLedgerAccount_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["ACC_MGeneralLedgerAccount_Detail_DataSet"] as DataSet)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                                    //Session["ACC_MGeneralLedgerAccount_Detail_DataSet"]
                                                    {
                                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNatureOfBusiness);
                                                        return;
                                                    }
                                                }
                                            }
                                            break;
                                        case (short)BL_Common.Common.Enum_Auto_MM_ReportType.Comparative:
                                            {
                                                myReportDocument.Load(Server.MapPath("rpt_acc_AccountBalance_Comparative.rpt"));
                                                if (optAccountGroup.Checked == true)
                                                {
                                                    if (objWS_Report.Account_Balance_Comparative(Session, this, myReportDocument, Convert.ToByte(cmbReportType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReportType.SelectedValue), cmbReportType.SelectedItem.Text.Trim(), Convert.ToByte(cmbNatureOfBusiness.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNatureOfBusiness.SelectedValue), cmbNatureOfBusiness.SelectedItem.Text.Trim(), Convert.ToInt32(hdfChartOfAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartOfAccountID.Value), txtChartOfAccountCode.Text.Trim(), txtChartOfAccount.Text.Trim(), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), txtCompanyCode.Text.Trim(),
                                                        txtCompany.Text.Trim(), Convert.ToInt32(hdfAccountGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAccountGroupID.Value), txtAccountGroupCode.Text.Trim(), txtAccountGroup.Text.Trim(), Convert.ToInt32(hdfAccountSubGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAccountSubGroupID.Value), Convert.ToInt32(hdfGeneralLedgerAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGeneralLedgerAccountID.Value), txtGeneralLedgerAccountCode.Text.Trim(), txtGeneralLedgerAccount.Text.Trim(), Convert.ToByte(cmbSelectionTypeAccountSubGroup.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeAccountSubGroup.SelectedValue), cmbSelectionTypeAccountSubGroup.Text.Trim(), (optGeneralLedger.Checked == true ? optGeneralLedger.Text.Trim() : optAccountGroup.Text.Trim()), chkIncludeZeroInformation.Checked, optAccountGroup.Checked, chkLedgerGroup.Checked, optConsolidated.Checked,
                                                        Convert.ToInt32(hdfAccountGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAccountGroupID.Value), Convert.ToInt32(hdfGeneralLedgerAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGeneralLedgerAccountID.Value), Convert.ToString((Session["ACC_MAccountSubGroup_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["ACC_MAccountSubGroup_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["ACC_MAccountSubGroup_Detail_DataSet"] as DataSet)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                                    {
                                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                                                        return;
                                                    }
                                                }
                                                else if (optGeneralLedger.Checked == true)
                                                {
                                                    if (objWS_Report.Account_Balance_Comparative(Session, this, myReportDocument, Convert.ToByte(cmbReportType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReportType.SelectedValue), cmbReportType.SelectedItem.Text.Trim(), Convert.ToByte(cmbNatureOfBusiness.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNatureOfBusiness.SelectedValue), cmbNatureOfBusiness.SelectedItem.Text.Trim(), Convert.ToInt32(hdfChartOfAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartOfAccountID.Value), txtChartOfAccountCode.Text.Trim(), txtChartOfAccount.Text.Trim(), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), txtCompanyCode.Text.Trim(),
                                                        txtCompany.Text.Trim(), Convert.ToInt32(hdfAccountGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAccountGroupID.Value), txtAccountGroupCode.Text.Trim(), txtAccountGroup.Text.Trim(), Convert.ToInt32(hdfAccountSubGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAccountSubGroupID.Value), Convert.ToInt32(hdfGeneralLedgerAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGeneralLedgerAccountID.Value), txtGeneralLedgerAccountCode.Text.Trim(), txtGeneralLedgerAccount.Text.Trim(), Convert.ToByte(cmbSelectionTypeGeneralLedgerAccount.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeGeneralLedgerAccount.SelectedValue), cmbSelectionTypeGeneralLedgerAccount.Text.Trim(), (optGeneralLedger.Checked == true ? optGeneralLedger.Text.Trim() : optAccountGroup.Text.Trim()), chkIncludeZeroInformation.Checked, optAccountGroup.Checked, chkLedgerGroup.Checked, optConsolidated.Checked,
                                                        Convert.ToInt32(hdfAccountGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAccountGroupID.Value), Convert.ToInt32(hdfGeneralLedgerAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGeneralLedgerAccountID.Value), Convert.ToString((Session["ACC_MGeneralLedgerAccount_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["ACC_MGeneralLedgerAccount_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["ACC_MGeneralLedgerAccount_Detail_DataSet"] as DataSet)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                                    {
                                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                                                        return;
                                                    }
                                                }
                                            }
                                            break;

                                    }

                                }
                                break;
                            #endregion

                            #region Account_breakdown
                            case (short)BL_Common.Common.Enum_SoftwareSubComponent.Account_Breakdown:
                                {
                                    myReportDocument.Load(Server.MapPath("rpt_acc_AccountBreakdown.rpt"));

                                    if (objWS_Report.Account_breakdown(Session, this, myReportDocument, Convert.ToByte(cmbNatureOfBusiness.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNatureOfBusiness.SelectedValue), cmbNatureOfBusiness.SelectedItem.Text.Trim(), Convert.ToInt32(hdfChartOfAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartOfAccountID.Value), txtChartOfAccountCode.Text.Trim(), txtChartOfAccount.Text.Trim(), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), txtCompanyCode.Text.Trim()
                                        , txtCompany.Text.Trim(), Convert.ToInt32(hdfAccountGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAccountGroupID.Value), txtAccountGroupCode.Text.Trim(), txtAccountGroup.Text.Trim(), 0, "", "", Convert.ToBoolean(optAccountGroup.Checked), Convert.ToBoolean(chkLedgerGroup.Checked), Convert.ToBoolean(optConsolidated.Checked), Convert.ToBoolean(chkIncludeZeroBalance.Checked), Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartingDate.SelectedDate)), Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEndingDate.SelectedDate))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbChequeStatus);
                                        return;
                                    }

                                }
                                break;
                            #endregion

                            #region Ledger_Statement & Account_Activity
                            case (short)BL_Common.Common.Enum_SoftwareSubComponent.Account_Activity:
                            case (short)BL_Common.Common.Enum_SoftwareSubComponent.Ledger_Statement:
                                {
                                    //switch (Convert.ToInt16(cmbReportType.SelectedValue)) 
                                    //{
                                    //    case (short)BL_Common.Common.enum_:
                                    //        {
                                    //   myReportDocument.Load(Server.MapPath("rpt_acc_LedgerStatement_And_AccountActivity.rpt"));

                                    if (Convert.ToInt16(cmbReport.SelectedValue == "" ? "0" : cmbReport.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.Ledger_Statement
                                        && Convert.ToInt16(cmbReportType.SelectedValue == "" ? "0" : cmbReportType.SelectedValue)
                                        == Convert.ToInt16(BL_Common.Common.Enum_Auto_MM_ReportType.Detail)
                                        )
                                    {
                                        // myReportDocument.Load(Server.MapPath(@"~/Reports1/rpt_acc_LedgerStatement.rpt"));
                                        if (Convert.ToBoolean(chkShowRemarkParticular.Checked) == true)
                                        {
                                            myReportDocument.Load(Server.MapPath(@"~/Reports1/rpt_acc_LedgerStatement_New_WithR.rpt"));
                                        }
                                        else
                                        {
                                            myReportDocument.Load(Server.MapPath(@"~/Reports1/rpt_acc_LedgerStatement_new.rpt"));
                                        }

                                        if (objWS_Report.Ledger_Statement_Detail_Account_Activity_New(Session, this, myReportDocument, Convert.ToInt16(cmbReport.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReport.SelectedValue), Convert.ToInt16(cmbReportType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReportType.SelectedValue), Convert.ToInt16(cmbReport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Ledger_Statement) ? true : false, Convert.ToBoolean(optConsolidated.Checked), Convert.ToInt16(cmbReport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Ledger_Statement) ? true : false, Convert.ToByte(cmbNatureOfBusiness.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNatureOfBusiness.SelectedValue), cmbNatureOfBusiness.SelectedItem.Text.Trim(), Convert.ToInt32(hdfChartOfAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartOfAccountID.Value), txtChartOfAccountCode.Text.Trim(), txtChartOfAccount.Text.Trim(),
                                          Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
                                          txtCompanyCode.Text.Trim(), txtCompany.Text.Trim(),
                                          Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                                          Convert.ToInt32(hdfAccountGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAccountGroupID.Value),
                                          txtAccountGroupCode.Text.Trim(), txtAccountGroup.Text.Trim(),
                                          Convert.ToInt32(hdfGeneralLedgerAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGeneralLedgerAccountID.Value),
                                          txtGeneralLedgerAccountCode.Text.Trim(), txtGeneralLedgerAccount.Text.Trim(),
                                          Convert.ToByte(cmbSelectionTypeGeneralLedgerAccount.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeGeneralLedgerAccount.SelectedValue),
                                          cmbSelectionTypeGeneralLedgerAccount.Text.Trim(),
                                          Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartingDate.SelectedDate)),
                                          Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEndingDate.SelectedDate)),
                                          optAccountGroup.Checked, chkLedgerGroup.Checked, Convert.ToBoolean(chkIncludeZeroInformation.Checked), Convert.ToBoolean(chkIndividualPages.Checked), Convert.ToBoolean(chkDspInformationInLocalCurrency.Checked),
                                          Convert.ToString((Session["ACC_MGeneralLedgerAccount_Detail_DataSet"] as DataSet).DataSetName),
                                          Convert.ToString((Session["ACC_MGeneralLedgerAccount_Detail_DataSet"] as DataSet).Tables[0].TableName),
                                          (Session["ACC_MGeneralLedgerAccount_Detail_DataSet"] as DataSet), Convert.ToInt32(cmbOrderBy.SelectedValue), Convert.ToBoolean(chkShowRemarkParticular.Checked),
                                          Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)
) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)



                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbChequeStatus);
                                            return;
                                        }
                                    }
                                    else
                                    {
                                        myReportDocument.Load(Server.MapPath("rpt_acc_LedgerStatement_And_AccountActivity.rpt"));

                                        if (optGeneralLedger.Checked)
                                        {

                                            if (objWS_Report.Ledger_Statement_Detail_Account_Activity(Session, this, myReportDocument, Convert.ToInt16(cmbReport.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReport.SelectedValue), Convert.ToInt16(cmbReportType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReportType.SelectedValue), Convert.ToInt16(cmbReport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Ledger_Statement) ? true : false, Convert.ToBoolean(optConsolidated.Checked), Convert.ToInt16(cmbReport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Ledger_Statement) ? true : false, Convert.ToByte(cmbNatureOfBusiness.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNatureOfBusiness.SelectedValue), cmbNatureOfBusiness.SelectedItem.Text.Trim(), Convert.ToInt32(hdfChartOfAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartOfAccountID.Value), txtChartOfAccountCode.Text.Trim(), txtChartOfAccount.Text.Trim(),
                                            Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
                                            txtCompanyCode.Text.Trim(), txtCompany.Text.Trim(),
                                            Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                                            Convert.ToInt32(hdfAccountGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAccountGroupID.Value),
                                            txtAccountGroupCode.Text.Trim(), txtAccountGroup.Text.Trim(),
                                            Convert.ToInt32(hdfGeneralLedgerAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGeneralLedgerAccountID.Value),
                                            txtGeneralLedgerAccountCode.Text.Trim(), txtGeneralLedgerAccount.Text.Trim(),
                                            Convert.ToByte(cmbSelectionTypeGeneralLedgerAccount.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeGeneralLedgerAccount.SelectedValue),
                                            cmbSelectionTypeGeneralLedgerAccount.Text.Trim(),
                                            Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartingDate.SelectedDate)),
                                            Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEndingDate.SelectedDate)),
                                            optAccountGroup.Checked, chkLedgerGroup.Checked, Convert.ToBoolean(chkIncludeZeroInformation.Checked), Convert.ToBoolean(chkIndividualPages.Checked), Convert.ToBoolean(chkDspInformationInLocalCurrency.Checked),
                                            Convert.ToString((Session["ACC_MGeneralLedgerAccount_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["ACC_MGeneralLedgerAccount_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["ACC_MGeneralLedgerAccount_Detail_DataSet"] as DataSet),
                                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                            {
                                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbChequeStatus);
                                                return;
                                            }


                                            //ACC_MGeneralLedgerAccount_Detail_DataSet

                                        }
                                        if (optAccountGroup.Checked)
                                        {
                                            if (objWS_Report.Ledger_Statement_Detail_Account_Activity(Session, this, myReportDocument, Convert.ToInt16(cmbReport.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReport.SelectedValue), Convert.ToInt16(cmbReportType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReportType.SelectedValue), Convert.ToInt16(cmbReport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Ledger_Statement) ? true : false, Convert.ToBoolean(optConsolidated.Checked), Convert.ToInt16(cmbReport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Ledger_Statement) ? true : false, Convert.ToByte(cmbNatureOfBusiness.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNatureOfBusiness.SelectedValue), cmbNatureOfBusiness.SelectedItem.Text.Trim(), Convert.ToInt32(hdfChartOfAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartOfAccountID.Value), txtChartOfAccountCode.Text.Trim(), txtChartOfAccount.Text.Trim(),
                                                Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
                                                txtCompanyCode.Text.Trim(), txtCompany.Text.Trim(),
                                                Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                                                Convert.ToInt32(hdfAccountGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAccountGroupID.Value),
                                                txtAccountGroupCode.Text.Trim(), txtAccountGroup.Text.Trim(),
                                                Convert.ToInt32(hdfAccountSubGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAccountSubGroupID.Value),
                                                txtAccountSubGroupCode.Text.Trim(), txtAccountSubGroup.Text.Trim(),
                                                Convert.ToByte(cmbSelectionTypeAccountSubGroup.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeAccountSubGroup.SelectedValue),
                                                cmbSelectionTypeAccountSubGroup.Text.Trim(),
                                                Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartingDate.SelectedDate)),
                                                Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEndingDate.SelectedDate)),
                                                optAccountGroup.Checked, chkLedgerGroup.Checked, Convert.ToBoolean(chkIncludeZeroInformation.Checked), Convert.ToBoolean(chkIndividualPages.Checked), Convert.ToBoolean(chkDspInformationInLocalCurrency.Checked),
                                                Convert.ToString((Session["ACC_MAccountSubGroup_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["ACC_MAccountSubGroup_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["ACC_MAccountSubGroup_Detail_DataSet"] as DataSet),
                                                Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                            {
                                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbChequeStatus);
                                                return;
                                            }
                                        }
                                    }

                                    //        }
                                    //}
                                }
                                break;
                            #endregion

                            #region Debit_Credit_note
                            case (short)BL_Common.Common.Enum_SoftwareSubComponent.Debit_Credit_Note:
                                {
                                    myReportDocument.Load(Server.MapPath("rpt_acc_DebitCreditNote.rpt"));
                                    if (objWS_Report.Debit_Credit_Note(Session, this, myReportDocument,
                                            Convert.ToInt32(hdfChartOfAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartOfAccountID.Value),
                                            txtChartOfAccountCode.Text.Trim(), txtChartOfAccount.Text.Trim(),
                                            Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
                                            txtCompanyCode.Text.Trim(), txtCompany.Text.Trim(),
                                            Convert.ToByte(cmbNatureOfBusiness.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNatureOfBusiness.SelectedValue),
                                            Convert.ToInt32(hdfGeneralLedgerAccountIDWithoutGrid.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGeneralLedgerAccountIDWithoutGrid.Value),
                                            txtGeneralLedgerAccountCodeWithoutGrid.Text.Trim(), txtGeneralLedgerAccountWithoutGrid.Text.Trim(),
                                            Convert.ToString(cmbNatureOfBusiness.SelectedItem.Text.Trim()),
                                            Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                                            cmbCurrency.SelectedItem.Text.Trim(),
                                            Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartingDate.SelectedDate)), Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEndingDate.SelectedDate)), Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbChequeStatus);
                                        return;
                                    }
                                }
                                break;
                            #endregion

                            //Region to be merged[Nikhil]
                            #region Income_Expenditure

                            case (short)BL_Common.Common.Enum_SoftwareSubComponent.Income_Expenditure:
                                {
                                    switch (Convert.ToInt16(cmbReportType.SelectedValue))
                                    {
                                        case (short)BL_Common.Common.Enum_Auto_MM_ReportType.Standard:
                                            {
                                                myReportDocument.Load(Server.MapPath("rpt_acc_IncomeExpenditure_Standard.rpt"));
                                                if (objWS_Report.Income_Expenditure_Standard_InTerim_Statement(Session, this, myReportDocument, Convert.ToByte(cmbNatureOfBusiness.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNatureOfBusiness.SelectedValue), cmbNatureOfBusiness.SelectedItem.Text.Trim(), Convert.ToInt32(hdfChartOfAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartOfAccountID.Value), txtChartOfAccountCode.Text.Trim(), txtChartOfAccount.Text.Trim(),
                                                    Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), txtCompanyCode.Text.Trim(), txtCompany.Text.Trim(), Convert.ToByte(cmbReportType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReportType.SelectedValue), cmbReportType.SelectedItem.Text.Trim(), Convert.ToByte(txtSelectLevel.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtSelectLevel.Text.Trim()), Convert.ToByte(BL_Common.Common.Enum_SituationID.None), Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartingDate.SelectedDate)), Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEndingDate.SelectedDate)), Convert.ToBoolean(chkIncludeZeroInformation.Checked), Convert.ToBoolean(chkIndividualPages.Checked)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                                {
                                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReportType);
                                                    return;
                                                }
                                            }
                                            break;
                                        case (short)BL_Common.Common.Enum_Auto_MM_ReportType.Interim:
                                            {
                                                myReportDocument.Load(Server.MapPath("rpt_acc_IncomeExpenditure_Interim.rpt"));
                                                if (objWS_Report.Income_Expenditure_Standard_InTerim_Statement(Session, this, myReportDocument, Convert.ToByte(cmbNatureOfBusiness.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNatureOfBusiness.SelectedValue), cmbNatureOfBusiness.SelectedItem.Text.Trim(), Convert.ToInt32(hdfChartOfAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartOfAccountID.Value), txtChartOfAccountCode.Text.Trim(), txtChartOfAccount.Text.Trim(),
                                                    Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), txtCompanyCode.Text.Trim(), txtCompany.Text.Trim(), Convert.ToByte(cmbReportType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReportType.SelectedValue), cmbReportType.SelectedItem.Text.Trim(), Convert.ToByte(txtSelectLevel.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtSelectLevel.Text.Trim()), Convert.ToByte(BL_Common.Common.Enum_SituationID.One), Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartingDate.SelectedDate)), Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEndingDate.SelectedDate)), Convert.ToBoolean(chkIncludeZeroInformation.Checked), Convert.ToBoolean(chkIndividualPages.Checked)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                                {
                                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReportType);
                                                    return;
                                                }
                                            }
                                            break;
                                        case (short)BL_Common.Common.Enum_Auto_MM_ReportType.Statement:
                                            {
                                                myReportDocument.Load(Server.MapPath("rpt_acc_IncomeExpenditure_Statement.rpt"));
                                                if (objWS_Report.Income_Expenditure_Standard_InTerim_Statement(Session, this, myReportDocument, Convert.ToByte(cmbNatureOfBusiness.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNatureOfBusiness.SelectedValue), cmbNatureOfBusiness.SelectedItem.Text.Trim(), Convert.ToInt32(hdfChartOfAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartOfAccountID.Value), txtChartOfAccountCode.Text.Trim(), txtChartOfAccount.Text.Trim(),
                                                    Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), txtCompanyCode.Text.Trim(), txtCompany.Text.Trim(), Convert.ToByte(cmbReportType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReportType.SelectedValue), cmbReportType.SelectedItem.Text.Trim(), Convert.ToByte(txtSelectLevel.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtSelectLevel.Text.Trim()), Convert.ToByte(BL_Common.Common.Enum_SituationID.None), Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartingDate.SelectedDate)), Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEndingDate.SelectedDate)), Convert.ToBoolean(chkIncludeZeroInformation.Checked), false) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                                {
                                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReportType);
                                                    return;
                                                }
                                            }
                                            break;
                                        case (short)BL_Common.Common.Enum_Auto_MM_ReportType.Comparative:
                                            {
                                                myReportDocument.Load(Server.MapPath("rpt_acc_IncomeExpenditure_Comparative.rpt"));
                                                if (objWS_Report.Income_Expenditure_Comparative(Session, this, myReportDocument, Convert.ToByte(cmbNatureOfBusiness.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNatureOfBusiness.SelectedValue), cmbNatureOfBusiness.SelectedItem.Text.Trim(), Convert.ToInt32(hdfChartOfAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartOfAccountID.Value), txtChartOfAccountCode.Text.Trim(), txtChartOfAccount.Text.Trim(),
                                                    Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), txtCompanyCode.Text.Trim(), txtCompany.Text.Trim(), Convert.ToByte(cmbReportType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReportType.SelectedValue), cmbReportType.SelectedItem.Text.Trim(), Convert.ToByte(txtSelectLevel.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtSelectLevel.Text.Trim()), Convert.ToByte(BL_Common.Common.Enum_SituationID.None), Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartingDate.SelectedDate)), Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEndingDate.SelectedDate)), Convert.ToBoolean(chkIncludeZeroInformation.Checked), Convert.ToBoolean(chkIndividualPages.Checked)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                                {
                                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReportType);
                                                    return;
                                                }
                                            }
                                            break;
                                    }
                                }
                                break;
                            #endregion

                            #region Balance_Sheet
                            case (short)BL_Common.Common.Enum_SoftwareSubComponent.Balance_Sheet:
                                {
                                    switch (Convert.ToInt16(cmbReportType.SelectedValue))
                                    {
                                        case (short)BL_Common.Common.Enum_Auto_MM_ReportType.Standard:
                                            {
                                                myReportDocument.Load(Server.MapPath("rpt_acc_BalanceSheet_Standard.rpt"));
                                                if (objWS_Report.Balance_Sheet(Session, this, myReportDocument, Convert.ToInt32(hdfChartOfAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartOfAccountID.Value), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToByte(cmbNatureOfBusiness.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNatureOfBusiness.SelectedValue), Convert.ToByte(cmbReportType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReportType.SelectedValue), Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartingDate.SelectedDate)), Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEndingDate.SelectedDate)), Convert.ToBoolean(chkIncludeZeroInformation.Checked), Convert.ToBoolean(chkIndividualPages.Checked), Convert.ToByte(txtSelectLevel.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtSelectLevel.Text.Trim()), Convert.ToByte(BL_Common.Common.Enum_SituationID.None), Convert.ToString(cmbReportType.SelectedItem.Text.Trim()), Convert.ToString(cmbNatureOfBusiness.SelectedItem.Text.Trim()), txtChartOfAccountCode.Text.Trim(), txtChartOfAccount.Text.Trim(), txtCompanyCode.Text.Trim(), txtCompany.Text.Trim()) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                                {
                                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbChequeStatus);
                                                    return;
                                                }
                                            }
                                            break;
                                        case (short)BL_Common.Common.Enum_Auto_MM_ReportType.Standard_Detail:
                                            {
                                                myReportDocument.Load(Server.MapPath("rpt_Acc_Balance_Sheet_Detail.rpt"));
                                                if (objWS_Report.Balance_Sheet(Session, this, myReportDocument, Convert.ToInt32(hdfChartOfAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartOfAccountID.Value), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToByte(cmbNatureOfBusiness.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNatureOfBusiness.SelectedValue), Convert.ToByte(cmbReportType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReportType.SelectedValue), Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartingDate.SelectedDate)), Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEndingDate.SelectedDate)), Convert.ToBoolean(chkIncludeZeroInformation.Checked), Convert.ToBoolean(chkIndividualPages.Checked), Convert.ToByte(txtSelectLevel.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtSelectLevel.Text.Trim()), Convert.ToByte(BL_Common.Common.Enum_SituationID.None), Convert.ToString(cmbReportType.SelectedItem.Text.Trim()), Convert.ToString(cmbNatureOfBusiness.SelectedItem.Text.Trim()), txtChartOfAccountCode.Text.Trim(), txtChartOfAccount.Text.Trim(), txtCompanyCode.Text.Trim(), txtCompany.Text.Trim()) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                                {
                                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbChequeStatus);
                                                    return;
                                                }
                                            }
                                            break;
                                        case (short)BL_Common.Common.Enum_Auto_MM_ReportType.Interim:
                                            {
                                                myReportDocument.Load(Server.MapPath("rpt_acc_BalanceSheet_Interim.rpt"));
                                                if (objWS_Report.Balance_Sheet(Session, this, myReportDocument, Convert.ToInt32(hdfChartOfAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartOfAccountID.Value), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToByte(cmbNatureOfBusiness.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNatureOfBusiness.SelectedValue), Convert.ToByte(cmbReportType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReportType.SelectedValue), Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartingDate.SelectedDate)), Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEndingDate.SelectedDate)), Convert.ToBoolean(chkIncludeZeroInformation.Checked), Convert.ToBoolean(chkIndividualPages.Checked), Convert.ToByte(txtSelectLevel.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtSelectLevel.Text.Trim()), Convert.ToByte(BL_Common.Common.Enum_SituationID.None), Convert.ToString(cmbReportType.SelectedItem.Text.Trim()), Convert.ToString(cmbNatureOfBusiness.SelectedItem.Text.Trim()), txtChartOfAccountCode.Text.Trim(), txtChartOfAccount.Text.Trim(), txtCompanyCode.Text.Trim(), txtCompany.Text.Trim()) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                                {
                                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbChequeStatus);
                                                    return;
                                                }
                                            }
                                            break;
                                        case (short)BL_Common.Common.Enum_Auto_MM_ReportType.Comparative:
                                            {
                                                myReportDocument.Load(Server.MapPath("rpt_acc_BalanceSheet _Comparative.rpt"));
                                                if (objWS_Report.Balance_Sheet_Camparitive(Session, this, myReportDocument, Convert.ToInt32(hdfChartOfAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartOfAccountID.Value), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToByte(cmbNatureOfBusiness.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNatureOfBusiness.SelectedValue), Convert.ToByte(cmbReportType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReportType.SelectedValue), Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartingDate.SelectedDate)), Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEndingDate.SelectedDate)), chkIncludeZeroInformation.Checked, Convert.ToBoolean(chkIndividualPages.Checked), Convert.ToByte(txtSelectLevel.Text.Trim()), Convert.ToByte(BL_Common.Common.Enum_SituationID.None), Convert.ToString(cmbReportType.SelectedItem.Text.Trim()), Convert.ToString(cmbNatureOfBusiness.SelectedItem.Text.Trim()), txtChartOfAccountCode.Text.Trim(), txtChartOfAccount.Text.Trim(), txtCompanyCode.Text.Trim(), txtCompany.Text.Trim()) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                                {
                                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbChequeStatus);
                                                    return;
                                                }
                                            }
                                            break;
                                    }

                                }
                                break;
                            #endregion

                            #region Trial_balance_standard_Comparative
                            case (short)BL_Common.Common.Enum_SoftwareSubComponent.Trial_Balance:
                                {
                                    switch (Convert.ToInt16(cmbReportType.SelectedValue))
                                    {
                                        case (short)BL_Common.Common.Enum_Auto_MM_ReportType.Standard:
                                            {
                                                myReportDocument.Load(Server.MapPath("rpt_acc_TrialBalance_Standard.rpt"));
                                                if (objWS_Report.Trial_Balance_Standard(Session, this, myReportDocument, Convert.ToInt32(hdfChartOfAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartOfAccountID.Value), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToByte(cmbNatureOfBusiness.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNatureOfBusiness.SelectedValue), Convert.ToByte(cmbReportType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReportType.SelectedValue), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), cmbCurrency.SelectedItem.Text.Trim(), Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartingDate.SelectedDate)), Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEndingDate.SelectedDate)), Convert.ToBoolean(chkIncludeZeroInformation.Checked), Convert.ToBoolean(chkIndividualPages.Checked), Convert.ToBoolean(chkDspInformationInLocalCurrency.Checked), Convert.ToByte(txtSelectLevel.Text.Trim()), (byte)BL_Common.Common.Enum_SituationID.None, Convert.ToByte(txtSelectLevel.Text.Trim()), cmbReportType.Text.Trim(), cmbNatureOfBusiness.SelectedItem.Text.Trim(), txtChartOfAccountCode.Text.Trim(), txtChartOfAccount.Text.Trim(), txtCompanyCode.Text.Trim(), txtCompany.Text.Trim()) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                                {
                                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbChequeStatus);
                                                    return;
                                                }
                                            }
                                            break;
                                        case (short)BL_Common.Common.Enum_Auto_MM_ReportType.Comparative:
                                            {
                                                myReportDocument.Load(Server.MapPath("rpt_acc_TrialBalance_Comparative.rpt"));
                                                if (objWS_Report.Trial_Balance_Comparative(Session, this, myReportDocument, Convert.ToInt32(hdfChartOfAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartOfAccountID.Value), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToByte(cmbNatureOfBusiness.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNatureOfBusiness.SelectedValue), Convert.ToByte(cmbReportType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReportType.SelectedValue), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), cmbCurrency.SelectedItem.Text.Trim(), Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartingDate.SelectedDate)), Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEndingDate.SelectedDate)), Convert.ToBoolean(chkIncludeZeroInformation.Checked), Convert.ToBoolean(chkIndividualPages.Checked), Convert.ToBoolean(chkDspInformationInLocalCurrency.Checked), Convert.ToByte(txtSelectLevel.Text.Trim()), (byte)BL_Common.Common.Enum_SituationID.None, Convert.ToByte(txtSelectLevel.Text.Trim()), cmbReportType.Text.Trim(), cmbNatureOfBusiness.SelectedItem.Text.Trim(), txtChartOfAccountCode.Text.Trim(), txtChartOfAccount.Text.Trim(), txtCompanyCode.Text.Trim(), txtCompany.Text.Trim()) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                                {
                                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbChequeStatus);
                                                    return;
                                                }
                                            }
                                            break;
                                    }
                                }

                                break;


                            #endregion

                            #region Pending_Advance_Debit_Credit_Note
                            case (short)BL_Common.Common.Enum_SoftwareSubComponent.Pending_Advance_Debit_Credit_Note:
                                {
                                    myReportDocument.Load(Server.MapPath("rpt_acc_Pending_Advance_Debit_Credit_Note.rpt"));

                                    if (Convert.ToInt16(cmbpartytype.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier))
                                    {
                                        if (objWS_Report.Pending_Advance_Debit_Credit_Note(Session, this, myReportDocument, Convert.ToInt16(cmbpartytype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbpartytype.SelectedValue), Convert.ToInt16(cmbDocumenttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDocumenttype.SelectedValue), Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), Convert.ToByte(cmbSelectionTypeSupplier.SelectedValue), Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartingDate.SelectedDate)), Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEndingDate.SelectedDate)), Convert.ToInt32(hdfSupplierGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierGroupID.Value), Convert.ToInt32(hdfSupplierCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierCategoryID.Value), Convert.ToString((Session["MM_MSupplier_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["MM_MSupplier_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["MM_MSupplier_Detail_DataSet"] as DataSet), Convert.ToString(cmbSelectionTypeCustomer.SelectedItem.Text.Trim()), Convert.ToString(cmbSelectionTypeSupplier.SelectedItem.Text.Trim()), Convert.ToInt16(cmbpartytype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbpartytype.SelectedValue), txtSupplierGroupCode.Text.Trim(), txtSupplierGroup.Text.Trim(), txtSupplierCategoryCode.Text.Trim(), txtSupplierCategory.Text.Trim(), txtCustomerGroupCode.Text.Trim(), txtCustomerGroup.Text.Trim(), txtCustomerCategoryCode.Text.Trim(), txtCustomerCategory.Text.Trim(), Convert.ToString(cmbpartytype.SelectedItem.Text)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbChequeStatus);
                                            return;
                                        }
                                    }
                                    else if (Convert.ToInt16(cmbpartytype.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer))
                                    {
                                        if (objWS_Report.Pending_Advance_Debit_Credit_Note(Session, this, myReportDocument, Convert.ToInt16(cmbpartytype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbpartytype.SelectedValue), Convert.ToInt16(cmbDocumenttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDocumenttype.SelectedValue), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToByte(cmbSelectionTypeCustomer.SelectedValue), Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartingDate.SelectedDate)), Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEndingDate.SelectedDate)), Convert.ToInt32(hdfCustomerGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerGroupID.Value), Convert.ToInt32(hdfCustomerCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerCategoryID.Value), Convert.ToString((Session["SD_MCustomer_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["SD_MCustomer_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["SD_MCustomer_Detail_DataSet"] as DataSet), Convert.ToString(cmbSelectionTypeCustomer.SelectedItem.Text.Trim()), Convert.ToString(cmbSelectionTypeSupplier.SelectedItem.Text.Trim()), Convert.ToInt16(cmbpartytype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbpartytype.SelectedValue), txtSupplierGroupCode.Text.Trim(), txtSupplierGroup.Text.Trim(), txtSupplierCategoryCode.Text.Trim(), txtSupplierCategory.Text.Trim(), txtCustomerGroupCode.Text.Trim(), txtCustomerGroup.Text.Trim(), txtCustomerCategoryCode.Text.Trim(), txtCustomerCategory.Text.Trim(), Convert.ToString(cmbpartytype.SelectedItem.Text)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbChequeStatus);
                                            return;
                                        }
                                    }

                                }
                                break;


                            #endregion

                            #region Cash_Flow
                            case (short)BL_Common.Common.Enum_SoftwareSubComponent.Account_Cash_Flow:
                                {
                                    myReportDocument.Load(Server.MapPath("rpt_acc_CashFlow.rpt"));
                                    if (objWS_Report.Cash_Flow(Session, this, myReportDocument, Convert.ToInt32(hdfChartOfAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartOfAccountID.Value), txtChartOfAccountCode.Text.Trim(), txtChartOfAccount.Text.Trim(), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), txtCompanyCode.Text.Trim()
                                        , txtCompany.Text.Trim(), Convert.ToByte(cmbNatureOfBusiness.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNatureOfBusiness.SelectedValue), cmbNatureOfBusiness.SelectedItem.Text.Trim(), chkIncludeZeroInformation.Checked, Convert.ToByte(cmbAccountType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAccountType.SelectedValue), cmbAccountType.Text.Trim(), Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartingDate.SelectedDate)), Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEndingDate.SelectedDate)), Convert.ToString((Session["ACC_MGeneralLedgerAccount_Detail_DataSet_AccountTypeWise"] as DataSet).DataSetName), Convert.ToString((Session["ACC_MGeneralLedgerAccount_Detail_DataSet_AccountTypeWise"] as DataSet).Tables[0].TableName), (Session["ACC_MGeneralLedgerAccount_Detail_DataSet_AccountTypeWise"] as DataSet)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbChequeStatus);
                                        return;
                                    }

                                }
                                break;
                            #endregion

                            #region Asset_Information
                            case (short)BL_Common.Common.Enum_SoftwareSubComponent.Assets:
                                {
                                    myReportDocument.Load(Server.MapPath("rpt_acc_MAsset_Information.rpt"));
                                    if (objWS_Report.Asset_Information
                                            (
                                                Session, this, myReportDocument,
                                                Convert.ToInt32(hdfAIBCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAIBCompanyID.Value),
                                                txtAIBCompanyCode.Text.Trim(), txtAIBCompany.Text.Trim(),
                                                Convert.ToInt32(hdfAssetClassID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAssetClassID.Value),
                                                txtAssetClassCode.Text.Trim(), txtAssetClassDescription.Text.Trim(),
                                                Convert.ToInt32(hdfAssetLocationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAssetLocationID.Value),
                                                txtAssetLocationCode.Text.Trim(), txtAssetLocation.Text.Trim(),
                                                Convert.ToInt32(hdfDepreciationCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepreciationCategoryID.Value),
                                                txtDepreciationCategoryCode.Text.Trim(), txtDepreciationCategoryDescription.Text.Trim(),
                                                Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                                                cmbCurrency.SelectedItem.Text.Trim(),
                                                Convert.ToByte(cmbgroupby.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbgroupby.SelectedValue),
                                                cmbgroupby.SelectedItem.Text.Trim(), Convert.ToByte(cmbAssetStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAssetStatus.SelectedValue), cmbAssetStatus.SelectedItem.Text.Trim(),
                                                Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartingDate.SelectedDate)),
                                                Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEndingDate.SelectedDate)),
                                                false
                                             ) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful
                                        )
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetClassCode);
                                        return;
                                    }

                                }
                                break;
                            #endregion

                            #region Asset_Initial_Balance
                            case (short)BL_Common.Common.Enum_SoftwareSubComponent.Asset_Initial_Balance:
                                {
                                    myReportDocument.Load(Server.MapPath("rpt_acc_MAsset_Initial_Balance.rpt"));
                                    if (objWS_Report.Asset_Initial_Balance
                                            (
                                                Session, this, myReportDocument,
                                                Convert.ToInt32(hdfAIBCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAIBCompanyID.Value),
                                                txtAIBCompanyCode.Text.Trim(), txtAIBCompany.Text.Trim(),
                                                Convert.ToInt32(hdfAssetClassID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAssetClassID.Value),
                                                txtAssetClassCode.Text.Trim(), txtAssetClassDescription.Text.Trim(),
                                                Convert.ToInt32(hdfAssetLocationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAssetLocationID.Value),
                                                txtAssetLocationCode.Text.Trim(), txtAssetLocation.Text.Trim(),
                                                Convert.ToInt32(hdfDepreciationCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepreciationCategoryID.Value),
                                                txtDepreciationCategoryCode.Text.Trim(), txtDepreciationCategoryDescription.Text.Trim(),
                                                Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                                                cmbCurrency.SelectedItem.Text.Trim(),
                                                Convert.ToByte(cmbgroupby.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbgroupby.SelectedValue),
                                                cmbgroupby.SelectedItem.Text.Trim(),
                                                false
                                             ) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful
                                        )
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetClassCode);
                                        return;
                                    }

                                }
                                break;
                            #endregion

                            #region Asset_Assignment
                            case (short)BL_Common.Common.Enum_SoftwareSubComponent.Asset_Assignment:
                                {
                                    myReportDocument.Load(Server.MapPath("rpt_acc_MAsset_Assignment.rpt"));
                                    if (objWS_Report.Asset_Assignment
                                            (
                                                Session, this, myReportDocument,
                                                Convert.ToInt32(hdfAIBCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAIBCompanyID.Value),
                                                txtAIBCompanyCode.Text.Trim(), txtAIBCompany.Text.Trim(),
                                                Convert.ToInt32(hdfAssetClassID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAssetClassID.Value),
                                                txtAssetClassCode.Text.Trim(), txtAssetClassDescription.Text.Trim(),
                                                Convert.ToInt32(hdfAssetLocationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAssetLocationID.Value),
                                                txtAssetLocationCode.Text.Trim(), txtAssetLocation.Text.Trim(),
                                                Convert.ToInt32(hdfDepreciationCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepreciationCategoryID.Value),
                                                txtDepreciationCategoryCode.Text.Trim(), txtDepreciationCategoryDescription.Text.Trim(),
                                                Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                                                cmbCurrency.SelectedItem.Text.Trim(),
                                                Convert.ToDateTime(dtpAsOnDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpAsOnDate.SelectedDate)),
                                                false
                                             ) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful
                                        )
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetClassCode);
                                        return;
                                    }

                                }
                                break;
                            #endregion
                            #region Asset_Assignment
                            case (short)BL_Common.Common.Enum_SoftwareSubComponent.Asset_Disposal:
                                {
                                    myReportDocument.Load(Server.MapPath("rpt_acc_MAsset_Disposal.rpt"));
                                    if (objWS_Report.Asset_Disposal
                                            (
                                                Session, this, myReportDocument,
                                                Convert.ToInt32(hdfAIBCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAIBCompanyID.Value),
                                                txtAIBCompanyCode.Text.Trim(), txtAIBCompany.Text.Trim(),
                                                Convert.ToInt32(hdfAssetClassID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAssetClassID.Value),
                                                txtAssetClassCode.Text.Trim(), txtAssetClassDescription.Text.Trim(),
                                                Convert.ToInt32(hdfAssetLocationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAssetLocationID.Value),
                                                txtAssetLocationCode.Text.Trim(), txtAssetLocation.Text.Trim(),
                                                Convert.ToInt32(hdfDepreciationCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepreciationCategoryID.Value),
                                                txtDepreciationCategoryCode.Text.Trim(), txtDepreciationCategoryDescription.Text.Trim(),
                                                Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                                                cmbCurrency.SelectedItem.Text.Trim(),
                                                Convert.ToByte(cmbRetirementType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRetirementType.SelectedValue),
                                                cmbRetirementType.SelectedItem.Text.Trim(),
                                                Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartingDate.SelectedDate)),
                                                Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEndingDate.SelectedDate)),
                                                false
                                             ) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful
                                        )
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetClassCode);
                                        return;
                                    }

                                }
                                break;
                            #endregion

                            #region OUStatement
                            case (short)BL_Common.Common.Enum_SoftwareSubComponent.OrganizationUnit_Statement:
                                {
                                    if (Convert.ToByte(cmbReportType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_MM_ReportType.Summary))
                                    {
                                        myReportDocument.Load(Server.MapPath("rpt_acc_OuWise_Statement_Summary.rpt"));
                                    }
                                    else if (Convert.ToByte(cmbReportType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_MM_ReportType.Detail))
                                    {
                                        myReportDocument.Load(Server.MapPath("rpt_acc_OuWise_Statement_Detail.rpt"));
                                    }

                                    if (objWS_Report.OUStatement
                                            (
                                                Session, this, myReportDocument,
                                                Convert.ToByte(cmbSelectionTypeOrganizationUnit.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeOrganizationUnit.SelectedValue),
                                                cmbSelectionTypeOrganizationUnit.SelectedItem.Text.Trim(),
                                                Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                                                Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartingDate.SelectedDate)),
                                                Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEndingDate.SelectedDate)),
                                                Convert.ToByte(cmbReportType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_MM_ReportType.Summary) ? true : false,
                                                (Session["LO_MOrganizationUnit_Detail_DataSet"] as DataSet).DataSetName, (Session["LO_MOrganizationUnit_Detail_DataSet"] as DataSet).Tables[0].TableName, (Session["LO_MOrganizationUnit_Detail_DataSet"] as DataSet)
                                                , Convert.ToByte(cmbReportType.SelectedValue)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful
                                        )
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReportType);
                                        return;
                                    }

                                }
                                break;
                            #endregion

                            #region Advance_Payment_Register
                            case (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_ACC_Advance_Payment_Register:
                                {
                                    myReportDocument.Load(Server.MapPath("rpt_acc_AdvancePayment_Register.rpt"));

                                    if (objWS_Report.Advance_Payment_Register
                                            (
                                                Session, this, myReportDocument,
                                                Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
                                                txtCompanyCode.Text.Trim(), txtCompany.Text.Trim(),
                                                Convert.ToInt32(hdfPaymentTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPaymentTypeID.Value),
                                                txtPaymentTypeCode.Text.Trim(), txtPaymentTypeDescription.Text.Trim(),
                                                Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartingDate.SelectedDate)),
                                                Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEndingDate.SelectedDate))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful
                                        )
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReportType);
                                        return;
                                    }

                                }
                                break;
                            #endregion


                            #region Non_Item_Based_Invoice_Register
                            case (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_ACC_Non_Item_Based_Invoice:
                                {
                                    myReportDocument.Load(Server.MapPath("rpt_acc_NonItemBasedInvoice_Register.rpt"));

                                    if (objWS_Report.Non_Item_Based_Invoice_Register
                                            (
                                                Session, this, myReportDocument,
                                                Convert.ToInt32(hdfPurchaseCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchaseCategoryID.Value),
                                                txtPurchasecategorycode.Text.Trim(), txtPurchaseCategory.Text.Trim(),
                                                Convert.ToInt32(hdfPurchaseTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchaseTypeID.Value),
                                                txtPurchaseTypecode.Text.Trim(), txtPurchaseType.Text.Trim(),
                                                Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartingDate.SelectedDate)),
                                                Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEndingDate.SelectedDate))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful
                                        )
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReportType);
                                        return;
                                    }

                                }
                                break;
                                #endregion
                        }
                    }
                    catch (Exception ex)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Print_Fail]["Description"].ToString() + "\n" + ex.Message + "\n" + ex.InnerException);
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                    }


                }
            }

        }
        #endregion

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control(true);
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
            }
        }

        protected void btnGetDetailGeneralLedgerAccount_Click(object sender, EventArgs e)
        {
            try
            {
                Set_Grid_Value_From_DataSet_GeneralLedgerAccount(Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
                                                Convert.ToInt32(hdfChartOfAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartOfAccountID.Value), Convert.ToInt32(hdfAccountGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAccountGroupID.Value), false);
            }
            catch
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetailGeneralLedgerAccount);
            }
        }

        protected void btnGetDetailAccountSubGroup_Click(object sender, EventArgs e)
        {
            if (hdfAccountGroupID.Value != "")
            {
                try
                {
                    Set_Grid_Value_From_DataSet_AccountSubGroup(Convert.ToInt32(hdfChartOfAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartOfAccountID.Value), Convert.ToInt32(hdfAccountGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAccountGroupID.Value), false);
                }
                catch
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetailAccountSubGroup);
                }
            }
            else
            {
                ajxmngr.Alert((Session["RPT_RPT_ACC_Account_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAccountGroupCode);
            }
        }

        protected void btnGetDetailGeneralLedgerAccountAccountTypeWise_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbAccountType.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_bankcash.Bank)))
                {
                    Set_Grid_Value_From_DataSet_GeneralLedgerAccount_AccountTypeWise(Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfChartOfAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartOfAccountID.Value), BL_Common.Common.Enum_SituationID.Eleven, false);
                }
                else if (cmbAccountType.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_bankcash.Cash)))
                {
                    Set_Grid_Value_From_DataSet_GeneralLedgerAccount_AccountTypeWise(Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfChartOfAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartOfAccountID.Value), BL_Common.Common.Enum_SituationID.Twelve, false);
                }
                else
                {
                    Set_Grid_Value_From_DataSet_GeneralLedgerAccount_AccountTypeWise(Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfChartOfAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartOfAccountID.Value), BL_Common.Common.Enum_SituationID.Sixteen, false);
                }
            }
            catch
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetailGeneralLedgerAccountAccountTypeWise);
            }
        }
        protected void btnGetDetailSupplier_Click(object sender, EventArgs e)
        {
            try
            {
                Set_Grid_Value_From_DataSet_Supplier(Convert.ToInt32(hdfSupplierCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierCategoryID.Value), Convert.ToInt32(hdfSupplierGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierGroupID.Value), false);
            }
            catch
            {
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetailItem);
            }
        }

        protected void btnGetDetailCustomer_Click(object sender, EventArgs e)
        {
            try
            {
                Set_Grid_Value_From_DataSet_Customer(grdCustomerInformation, Convert.ToInt32(hdfCustomerCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerCategoryID.Value), Convert.ToInt32(hdfCustomerGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerGroupID.Value), false);
            }
            catch
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetailCustomer);
            }
        }

        protected void btnGetDetailCostCenter_Click(object sender, EventArgs e)
        {
            try
            {
                Set_Grid_Value_From_DataSet_CostCenter(grdCostCenterInformation, false);
            }
            catch
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetailCostCenter);
            }
        }

        protected void btnGetDetailOrganizationUnit_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            {
                Set_Grid_Value_From_DataSet_OUWise(objLogin_Information.LoginOrganizationUnitID, false);
            }
            catch
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetailOrganizationUnit);
            }
        }

        //#endregion

        protected void optDurationOption_CheckedChanged(object sender, EventArgs e)
        {
            Set_Duration_Information(false);
        }

        protected void cmbDuration_SelectedIndexChanged(object sender, EventArgs e)
        {
            Set_Duration_Information(false);
        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_ACC_Account);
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MPurchaseTypeAccountDefination:
                                    {
                                        if (varSearchComponent[2].ToString() == txtPurchaseTypecode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfPurchaseTypeID);
                                            varControlArrayList.Add(txtPurchaseTypecode);
                                            varControlArrayList.Add(txtPurchaseType);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfPurchaseTypeID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseTypecode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, optDuration);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchaseCategory:
                                    {
                                        if (varSearchComponent[2].ToString() == txtPurchasecategorycode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfPurchaseCategoryID);
                                            varControlArrayList.Add(txtPurchasecategorycode);
                                            varControlArrayList.Add(txtPurchaseCategory);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfPurchaseCategoryID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasecategorycode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseTypecode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype:
                                    {
                                        if (varSearchComponent[2].ToString() == txtPaymentTypeCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfPaymentTypeID);
                                            varControlArrayList.Add(txtPaymentTypeCode);
                                            varControlArrayList.Add(txtPaymentTypeDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfPaymentTypeID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPaymentTypeCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, optDuration);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCompanyCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCompanyID);
                                            varControlArrayList.Add(txtCompanyCode);
                                            varControlArrayList.Add(txtCompany);
                                            varControlArrayList.Add(hdfChartOfAccountID);
                                            varControlArrayList.Add(txtChartOfAccountCode);
                                            varControlArrayList.Add(txtChartOfAccount);
                                            varControlArrayList.Add(hdfCalendarID);
                                            varControlArrayList.Add(hdfPayrollCalendarID);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_7, varSearchComponent.Length);
                                            hdfCompanyChartOfAccountID.Value = hdfChartOfAccountID.Value;
                                            if (hdfCompanyID.Value != "")
                                            {
                                                rqfvChartOfAccount.Enabled = false;
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                                            }
                                            else
                                            {
                                                rqfvChartOfAccount.Enabled = true;
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                                            }
                                            hdfAccountGroupID.Value = "";
                                            txtAccountGroupCode.Text = "";
                                            txtAccountGroup.Text = "";

                                            hdfAccountSubGroupID.Value = "";
                                            txtAccountSubGroupCode.Text = "";
                                            txtAccountSubGroup.Text = "";

                                            hdfGeneralLedgerAccountID.Value = "";
                                            txtGeneralLedgerAccountCode.Text = "";
                                            txtGeneralLedgerAccount.Text = "";

                                            hdfGeneralLedgerAccountIDWithoutGrid.Value = "";
                                            txtGeneralLedgerAccountCodeWithoutGrid.Text = "";
                                            txtGeneralLedgerAccountWithoutGrid.Text = "";

                                            Set_Grid_Value_From_DataSet_AccountSubGroup(0, 0, true);
                                            Set_Grid_Value_From_DataSet_GeneralLedgerAccount(0, 0, 0, true);
                                            Set_Grid_Value_From_DataSet_GeneralLedgerAccount_AccountTypeWise(0, 0, BL_Common.Common.Enum_SituationID.None, true);
                                        }
                                        if (varSearchComponent[2].ToString() == txtAIBCompanyCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfAIBCompanyID);
                                            varControlArrayList.Add(txtAIBCompanyCode);
                                            varControlArrayList.Add(txtAIBCompany);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfAIBCompanyID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetClassCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAIBCompanyCode);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount:
                                    {
                                        if (varSearchComponent[2].ToString() == txtChartOfAccountCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfChartOfAccountID);
                                            varControlArrayList.Add(txtChartOfAccountCode);
                                            varControlArrayList.Add(txtChartOfAccount);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfChartOfAccountID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtChartOfAccountCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtChartOfAccountCode);
                                            }

                                            hdfAccountGroupID.Value = "";
                                            txtAccountGroupCode.Text = "";
                                            txtAccountGroup.Text = "";

                                            hdfAccountSubGroupID.Value = "";
                                            txtAccountSubGroupCode.Text = "";
                                            txtAccountSubGroup.Text = "";

                                            hdfGeneralLedgerAccountID.Value = "";
                                            txtGeneralLedgerAccountCode.Text = "";
                                            txtGeneralLedgerAccount.Text = "";

                                            hdfGeneralLedgerAccountIDWithoutGrid.Value = "";
                                            txtGeneralLedgerAccountCodeWithoutGrid.Text = "";
                                            txtGeneralLedgerAccountWithoutGrid.Text = "";

                                            Set_Grid_Value_From_DataSet_AccountSubGroup(0, 0, true);
                                            Set_Grid_Value_From_DataSet_GeneralLedgerAccount(0, 0, 0, true);
                                            Set_Grid_Value_From_DataSet_GeneralLedgerAccount_AccountTypeWise(0, 0, BL_Common.Common.Enum_SituationID.None, true);
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MAccountGroup:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MAccountGroup:
                                    {
                                        if (varSearchComponent[2].ToString() == txtAccountGroupCode.ID.ToString())
                                        {
                                            hdfAccountSubGroupID.Value = "";
                                            txtAccountSubGroupCode.Text = "";
                                            txtAccountSubGroup.Text = "";

                                            Set_Grid_Value_From_DataSet_AccountSubGroup(0, 0, true);

                                            varControlArrayList.Add(hdfAccountGroupID);
                                            varControlArrayList.Add(txtAccountGroupCode);
                                            varControlArrayList.Add(txtAccountGroup);

                                            //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfAccountGroupID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAccountGroupCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAccountGroupCode);
                                            }
                                        }
                                        else if (varSearchComponent[2].ToString() == txtAccountSubGroupCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfAccountSubGroupID);
                                            varControlArrayList.Add(txtAccountSubGroupCode);
                                            varControlArrayList.Add(txtAccountSubGroup);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfAccountSubGroupID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAccountSubGroupCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAccountSubGroupCode);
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
                                            varControlArrayList.Add(txtCustomer);
                                            ViewState["Customer"] = txtCustomerCode.Text;

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_17, varSearchComponent.Length);
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch_New:
                                    {
                                        if (varSearchComponent[2].ToString() == txtGeneralLedgerAccountCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfGeneralLedgerAccountID);
                                            varControlArrayList.Add(txtGeneralLedgerAccountCode);
                                            varControlArrayList.Add(txtGeneralLedgerAccount);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfGeneralLedgerAccountID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGeneralLedgerAccountCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGeneralLedgerAccountCode);
                                            }
                                        }
                                        else if (varSearchComponent[2].ToString() == txtAccountCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfAccountID);
                                            varControlArrayList.Add(txtAccountCode);
                                            varControlArrayList.Add(txtAccount);

                                            // BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfAccountID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAccountCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAccountCode);
                                            }
                                        }
                                        else if (varSearchComponent[2].ToString() == txtGeneralLedgerAccountCodeWithoutGrid.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfGeneralLedgerAccountIDWithoutGrid);
                                            varControlArrayList.Add(txtGeneralLedgerAccountCodeWithoutGrid);
                                            varControlArrayList.Add(txtGeneralLedgerAccountWithoutGrid);

                                            //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfGeneralLedgerAccountIDWithoutGrid.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGeneralLedgerAccountCodeWithoutGrid);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGeneralLedgerAccountCodeWithoutGrid);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MAssetClassDefination:
                                    {
                                        if (varSearchComponent[2].ToString() == txtAssetClassCode.ID.ToString())
                                        {

                                            varControlArrayList.Add(hdfAssetClassID);
                                            varControlArrayList.Add(txtAssetClassCode);
                                            varControlArrayList.Add(txtAssetClassDescription);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfAssetClassID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetLocationCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetClassCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationRuleSetUp:
                                    {
                                        //if (varSearchComponent[2].ToString() == txtDepreciationRuleCode.ID.ToString())
                                        //{

                                        //    varControlArrayList.Add(hdfDepreciationRuleID);
                                        //    varControlArrayList.Add(txtDepreciationRuleCode);
                                        //    varControlArrayList.Add(txtDepreciationRuleDesc);
                                        //    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                        //    if (hdfDepreciationRuleID.Value != "")
                                        //    {
                                        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbgroupby);
                                        //    }
                                        //    else
                                        //    {
                                        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepreciationRuleCode);
                                        //    }
                                        //}
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetLocation:
                                    {
                                        if (varSearchComponent[2].ToString() == txtAssetLocationCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfAssetLocationID);
                                            varControlArrayList.Add(txtAssetLocationCode);
                                            varControlArrayList.Add(txtAssetLocation);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if ((hdfAssetLocationID.Value != ""))
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepreciationCategoryCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetLocationCode);
                                            }
                                        }

                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationCategory:
                                    {
                                        if (varSearchComponent[2].ToString() == txtDepreciationCategoryCode.ID.ToString())
                                        {

                                            varControlArrayList.Add(hdfDepreciationCategoryID);
                                            varControlArrayList.Add(txtDepreciationCategoryCode);
                                            varControlArrayList.Add(txtDepreciationCategoryDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            if (hdfDepreciationCategoryID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbgroupby);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepreciationCategoryCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccountGroup:
                                    {
                                        if (varSearchComponent[2].ToString() == txtGeneralLedgerAccountCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfGeneralLedgerAccountID);
                                            varControlArrayList.Add(txtGeneralLedgerAccountCode);
                                            varControlArrayList.Add(txtGeneralLedgerAccount);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfGeneralLedgerAccountID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGeneralLedgerAccountCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGeneralLedgerAccountCode);

                                            }
                                        }
                                        else if (varSearchComponent[2].ToString() == txtAccountCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfAccountID);
                                            varControlArrayList.Add(txtAccountCode);
                                            varControlArrayList.Add(txtAccount);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfAccountID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAccountCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAccountCode);

                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCostCenterCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCostCenterID);
                                            varControlArrayList.Add(txtCostCenterCode);
                                            varControlArrayList.Add(txtCostCenter);

                                            //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfCostCenterID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCostCenterCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCostCenterCode);
                                            }
                                        }
                                        else if (varSearchComponent[2].ToString() == txtCostCenterCodeWithSelection.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCostCenterIDWithSelection);
                                            varControlArrayList.Add(txtCostCenterCodeWithSelection);
                                            varControlArrayList.Add(txtCostCenterWithSelection);
                                            //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfCostCenterIDWithSelection.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCostCenterCodeWithSelection);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCostCenterCodeWithSelection);
                                            }
                                        }
                                        else if (varSearchComponent[2].ToString() == txtParentCostCenterCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfParentCostCenterID);
                                            varControlArrayList.Add(txtParentCostCenterCode);
                                            varControlArrayList.Add(txtParentCostCenter);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            if (hdfParentCostCenterID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParentCostCenterCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParentCostCenterCode);
                                            }
                                            hdfCostCenterIDWithSelection.Value = "";
                                            txtCostCenterCodeWithSelection.Text = "";
                                            txtCostCenterWithSelection.Text = "";

                                        }

                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenterGroup:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCostCenterGroupCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCostCenterGroupID);
                                            varControlArrayList.Add(txtCostCenterGroupCode);
                                            varControlArrayList.Add(txtCostCenterGroup);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfCostCenterGroupID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCostCenterGroupCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCostCenterGroupCode);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit:
                                    {
                                        if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfOrganizationUnitID);
                                            varControlArrayList.Add(txtOrganizationUnitCode);
                                            varControlArrayList.Add(txtOrganizationUnit);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfOrganizationUnitID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetailOrganizationUnit);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                            }
                                        }
                                    }
                                    break;

                                #region Case_Customer

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCustomerCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCustomerID);
                                            varControlArrayList.Add(txtCustomerCode);
                                            varControlArrayList.Add(txtCustomer);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfCustomerID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomerGroup:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCustomerGroupCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCustomerGroupID);
                                            varControlArrayList.Add(txtCustomerGroupCode);
                                            varControlArrayList.Add(txtCustomerGroup);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfCustomerGroupID.Value != "")
                                            {
                                                hdfCustomerID.Value = "";
                                                txtCustomerCode.Text = "";
                                                txtCustomer.Text = "";

                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCategoryCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerGroupCode);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomerCategory:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCustomerCategoryCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCustomerCategoryID);
                                            varControlArrayList.Add(txtCustomerCategoryCode);
                                            varControlArrayList.Add(txtCustomerCategory);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfCustomerCategoryID.Value != "")
                                            {
                                                hdfCustomerID.Value = "";
                                                txtCustomerCode.Text = "";
                                                txtCustomer.Text = "";

                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSelectionTypeCustomer);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCategoryCode);
                                            }
                                        }
                                    }
                                    break;

                                #endregion


                                #region Case_Supplier

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier:
                                    {
                                        if (varSearchComponent[2].ToString() == txtSupplierCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfSupplierID);
                                            varControlArrayList.Add(txtSupplierCode);
                                            varControlArrayList.Add(txtSupplier);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfSupplierID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, optDuration);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplierGroup:
                                    {
                                        if (varSearchComponent[2].ToString() == txtSupplierGroupCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfSupplierGroupID);
                                            varControlArrayList.Add(txtSupplierGroupCode);
                                            varControlArrayList.Add(txtSupplierGroup);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfSupplierGroupID.Value != "")
                                            {
                                                hdfSupplierID.Value = "";
                                                txtSupplierCode.Text = "";
                                                txtSupplier.Text = "";

                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCategoryCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierGroupCode);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplierCategory:
                                    {
                                        if (varSearchComponent[2].ToString() == txtSupplierCategoryCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfSupplierCategoryID);
                                            varControlArrayList.Add(txtSupplierCategoryCode);
                                            varControlArrayList.Add(txtSupplierCategory);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfSupplierCategoryID.Value != "")
                                            {
                                                hdfSupplierID.Value = "";
                                                txtSupplierCode.Text = "";
                                                txtSupplier.Text = "";

                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSelectionTypeSupplier);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCategoryCode);
                                            }
                                        }
                                    }
                                    break;

                                    #endregion
                            }
                        }
                        Session[BL_Common.Common.Const_Search_Component_Session] = null;
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
            }
        }

        //protected void calAsOnDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceAsOnDate.Commit(calAsOnDate.SelectedDate.ToShortDateString());
        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
        //}
        //protected void calStartingDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceStartingDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calStartingDate.SelectedDate.ToShortDateString()));
        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEndingDate);
        //}
        //protected void calEndingDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceEndingDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calEndingDate.SelectedDate.ToShortDateString()));
        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
        //}

        //private void //Set_Calendar_Property(object sender, DateTime varDate)
        //{
        //    if ((sender as TextBox).ID == txtAsOnDate.ID)
        //    {
        //        calAsOnDate.VisibleDate = varDate;
        //        calAsOnDate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == dtpStartingDate.ID)
        //    {
        //        calStartingDate.VisibleDate = varDate;
        //        calStartingDate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == dtpEndingDate.ID)
        //    {
        //        calEndingDate.VisibleDate = varDate;
        //        calEndingDate.SelectedDate = varDate;
        //    }
        //}

        //protected void ValidateSelectedDate_TextChanged(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        System.DateTime varSelectedDate;
        //        if (System.DateTime.TryParse(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (sender as TextBox).Text), out varSelectedDate) == false)
        //        {
        //            (sender as TextBox).Text = "";
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
        //        }
        //        else
        //        {
        //            (sender as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(varSelectedDate).ToShortDateString());
        //            if ((sender as TextBox).ID == txtAsOnDate.ID || (sender as TextBox).ID == dtpEndingDate.ID)
        //            {
        //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
        //            }
        //            else if ((sender as TextBox).ID == dtpStartingDate.ID)
        //            {
        //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEndingDate);
        //            }
        //            //Set_Calendar_Property(sender as TextBox, varSelectedDate);
        //        }
        //    }
        //    catch
        //    {
        //        (sender as TextBox).Text = "";
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
        //        throw;
        //    }
        //}


        protected void imgbtnPaymentTypeCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPaymentTypeCode_TextChanged(sender, e);
        }

        protected void txtPaymentTypeCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtPaymentTypeCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPaymentTypeCode.ID, out My_DataRow, 0, BL_Common.Common.Enum_SoftwareSubComponent.SundryPaymentType, txtPaymentTypeCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);
            ViewState["ImageButtonClicked"] = false;
            hdfPaymentTypeID.Value = My_DataRow["ID"].ToString();
            txtPaymentTypeCode.Text = My_DataRow["Code"].ToString();
            txtPaymentTypeDescription.Text = My_DataRow["Description"].ToString();
            if (My_DataRow["ID"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPaymentTypeCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, optDuration);
            }
        }

        protected void imgbtnPurchaseCategory_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPurchasecategorycode_TextChanged(sender, e);
        }


        protected void imgbtnPurchaseType_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPurchaseTypecode_TextChanged(sender, e);
        }
        protected void txtPurchasecategorycode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchaseCategory, txtPurchasecategorycode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPurchasecategorycode.ID, out My_DataRow);
            hdfPurchaseCategoryID.Value = My_DataRow["ID"].ToString();
            txtPurchasecategorycode.Text = My_DataRow["Code"].ToString();
            txtPurchaseCategory.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (hdfPurchaseCategoryID.Value == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasecategorycode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseTypecode);
            }
        }

        protected void txtPurchaseTypecode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MPurchaseTypeAccountDefination, txtPurchaseTypecode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPurchaseTypecode.ID, out My_DataRow, 0, txtPurchaseTypecode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);
            hdfPurchaseTypeID.Value = My_DataRow["ID"].ToString();
            txtPurchaseTypecode.Text = My_DataRow["Code"].ToString();
            txtPurchaseType.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["ID"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseTypecode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, optDuration);
            }

        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                string LedgerCode;
                int LedgerID;


                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                objWS_Report = new WS_DentaSoft.WS_Reports();
                DataSet My_DataSet = new DataSet();

                My_DataSet = objWS_Report.GetLedgerDetails();

                for (int i = 0; i <= My_DataSet.Tables[0].Rows.Count; i++)
                {
                    LedgerCode = My_DataSet.Tables[0].Rows[i]["Code"].ToString();
                    LedgerID = Convert.ToInt32(My_DataSet.Tables[0].Rows[i]["ID"]);

                    ReportDocument myReportDocument = new ReportDocument();


                    myReportDocument.Load(Server.MapPath(@"~/Reports1/rpt_acc_LedgerStatement_new.rpt"));


                    myReportDocument = objWS_Report.Ledger_Statement_Detail_Account_Activity_New_Export(Session, this, myReportDocument, Convert.ToInt16(cmbReport.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReport.SelectedValue), Convert.ToInt16(cmbReportType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReportType.SelectedValue), Convert.ToInt16(cmbReport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Ledger_Statement) ? true : false, Convert.ToBoolean(optConsolidated.Checked), Convert.ToInt16(cmbReport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Ledger_Statement) ? true : false, Convert.ToByte(cmbNatureOfBusiness.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNatureOfBusiness.SelectedValue), cmbNatureOfBusiness.SelectedItem.Text.Trim(), Convert.ToInt32(hdfChartOfAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartOfAccountID.Value), txtChartOfAccountCode.Text.Trim(), txtChartOfAccount.Text.Trim(),
                      Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
                      txtCompanyCode.Text.Trim(), txtCompany.Text.Trim(),
                      Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                      Convert.ToInt32(hdfAccountGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAccountGroupID.Value),
                      txtAccountGroupCode.Text.Trim(), txtAccountGroup.Text.Trim(),
                      Convert.ToInt32(LedgerID),
                      LedgerCode.ToString(), LedgerCode.ToString(),
                      Convert.ToByte(cmbSelectionTypeGeneralLedgerAccount.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeGeneralLedgerAccount.SelectedValue),
                      cmbSelectionTypeGeneralLedgerAccount.Text.Trim(),
                      Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartingDate.SelectedDate)),
                      Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEndingDate.SelectedDate)),
                      optAccountGroup.Checked, chkLedgerGroup.Checked, Convert.ToBoolean(chkIncludeZeroInformation.Checked), Convert.ToBoolean(chkIndividualPages.Checked), Convert.ToBoolean(chkDspInformationInLocalCurrency.Checked),
                      Convert.ToString((Session["ACC_MGeneralLedgerAccount_Detail_DataSet"] as DataSet).DataSetName),
                      Convert.ToString((Session["ACC_MGeneralLedgerAccount_Detail_DataSet"] as DataSet).Tables[0].TableName),
                      (Session["ACC_MGeneralLedgerAccount_Detail_DataSet"] as DataSet), Convert.ToInt32(cmbOrderBy.SelectedValue), Convert.ToBoolean(chkShowRemarkParticular.Checked),
                      Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)
                        );


                    var varServerFolderPath = @"C:\Ledger_Export\";
                    var varServerFileName = varServerFolderPath + LedgerCode + ".pdf";


                    if (File.Exists(varServerFileName))
                        File.Delete(varServerFileName);

                    if (!System.IO.Directory.Exists(varServerFolderPath))
                    {
                        System.IO.Directory.CreateDirectory(varServerFolderPath);
                    }


                    myReportDocument.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, varServerFileName);
                    myReportDocument.Close();
                    myReportDocument.Dispose();
                    ajxmngr.Alert("Ledger Export Successfully.");
                }
            }
            catch (Exception ex)
            {
                //ex.Message;
                throw;
            }
        }
    }
}
