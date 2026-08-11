using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Data;
using System.Data.SqlClient;

namespace WS_DentaSoft
{//
    public class WS_Account : System.Web.Services.WebService
    {
        #region Get_Screen_Initial_Information

        [WebMethod]
        public DataSet Get_Screen_Initial_Information
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            byte varLoginLanguageID,
                int varLoginUserID,
                byte varRoleTypeID
            )
        {
            DataSet Sql_MyDataSet;
            BL_Common.Common clsCommon = new BL_Common.Common();

            Sql_MyDataSet = clsCommon.Get_Screen_Initial_Information(Session, (short)varSoftwareSubComponentID,
                varLoginLanguageID,
                varLoginUserID,
                varRoleTypeID);

            return Sql_MyDataSet;
        }

        #endregion

        #region RM_ACC_MRiskCategory
        //Checked.
        //change AutomaticNumberingSystem variable name, variable name should same as procedure's paramenter name
        [WebMethod]
        public int RM_ACC_MRiskCategory_Insert
            (
                string varCode,
                string varDescription,
                bool varAutomaticNumberingSystem,
                out string varRiskCategoryCode
            )
        {
            BL_Account.Account.Initialize_ClsRM_ACC_MRiskCategory();

            return BL_Account.Account.ClsRM_ACC_MRiskCategory.Insert(Session, varCode, varDescription, varAutomaticNumberingSystem, out varRiskCategoryCode);
        }

        [WebMethod]
        public int RM_ACC_MRiskCategory_Update
            (int varRiskCategoryID,
                string varCode,
                string varDescription,
                bool varAutomaticNumberingSystem)
        {
            BL_Account.Account.Initialize_ClsRM_ACC_MRiskCategory();
            return BL_Account.Account.ClsRM_ACC_MRiskCategory.Update(Session, varRiskCategoryID, varCode, varDescription, varAutomaticNumberingSystem);
        }

        [WebMethod]
        public int RM_ACC_MRiskCategory_Delete
            (int varRiskCategoryID)
        {
            BL_Account.Account.Initialize_ClsRM_ACC_MRiskCategory();
            return BL_Account.Account.ClsRM_ACC_MRiskCategory.Delete(varRiskCategoryID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful RM_ACC_MRiskCategory_Search
            (
                string varCode,
                string varDescription,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {

            BL_Account.Account.Initialize_ClsRM_ACC_MRiskCategory();
            return BL_Account.Account.ClsRM_ACC_MRiskCategory.Search(Session, varCode, varDescription, varForQuickSearch, out returnDataSet, out returnDataAdapter);

        }

        #endregion

        #region RM_ACC_TCustomerDebitCreditNote

        [WebMethod]
        public int RM_ACC_TCustomerDebitCreditNote_Insert
            (
                int varLoginOrganizationUnitID,
                byte varStatusID,
                short varCreditDebitID,
                int varNumberingsystemID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varPurposeUserDefineTypeID,
                int varCustomerNoteTypeUserDefineTypeID,
                bool varAutoAdjust,
                int varSalesPersonEmployeeID,
                byte varOneTimeRegularID,
                int varCustomerID,
                string varCustomerName,
                string varCustomerNoteNumber,
                DateTime varCustomerNoteDate,
                int varPayTermID,
                byte varCurrencyID,
                decimal varExhangeRate,
                decimal varBasicAmount,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                int varSaleTypeGroupID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_OtherLanguage_Information,
                DataSet SQL_MyDataSet_CostCenterDetail_Information,
                out string varCustomerDebitCreditTransactionNumber,
                DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
                decimal varBaseAmount,
                decimal varTaxChargesAmount,
                decimal varDiscountAmount,
                decimal varNetAmount,
                decimal varAdjustmentAmount,
                decimal varGSTAmount
            )
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TCustomerDebitCreditNote();
            return BL_Account.Account.ClsRM_ACC_TCustomerDebitCreditNote.Insert(Session, varLoginOrganizationUnitID, varStatusID, varCreditDebitID, varNumberingsystemID, varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varPurposeUserDefineTypeID, varCustomerNoteTypeUserDefineTypeID, varAutoAdjust, varSalesPersonEmployeeID, varOneTimeRegularID, varCustomerID, varCustomerName, varCustomerNoteNumber, varCustomerNoteDate, varPayTermID, varCurrencyID, varExhangeRate, varBasicAmount, varRemark, varAutomaticNumberingSystem, varIsAuthorize, varSaleTypeGroupID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_OtherLanguage_Information, SQL_MyDataSet_CostCenterDetail_Information, out varCustomerDebitCreditTransactionNumber, SQL_MyDataSet_InvoiceTCDDetail_Information, varBaseAmount,
                 varTaxChargesAmount,
                 varDiscountAmount,
                 varNetAmount,
                 varAdjustmentAmount, varGSTAmount);
        }


        [WebMethod]
        public int RM_ACC_TCustomerDebitCreditNote_HSN_Insert
    (
        int varLoginOrganizationUnitID,
        byte varStatusID,
        short varCreditDebitID,
        int varNumberingsystemID,
        string varTransactionNumber,
        DateTime varTransactionDate,
        string varReferenceEntryNumber,
        DateTime varEntryDate,
        int varPurposeUserDefineTypeID,
        int varCustomerNoteTypeUserDefineTypeID,
        bool varAutoAdjust,
        int varSalesPersonEmployeeID,
        byte varOneTimeRegularID,
        int varCustomerID,
        string varCustomerName,
        string varCustomerNoteNumber,
        DateTime varCustomerNoteDate,
        int varPayTermID,
        byte varCurrencyID,
        decimal varExhangeRate,
        decimal varBasicAmount,
        string varRemark,
        bool varAutomaticNumberingSystem,
        bool varIsAuthorize,
        int varSaleTypeGroupID,
        DataSet SQL_MyDataSet_Detail_Information,
        DataSet SQL_MyDataSet_OtherLanguage_Information,
        DataSet SQL_MyDataSet_CostCenterDetail_Information,
        out string varCustomerDebitCreditTransactionNumber,
        DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
        decimal varBaseAmount,
        decimal varTaxChargesAmount,
        decimal varDiscountAmount,
        decimal varNetAmount,
        decimal varAdjustmentAmount,
        decimal varGSTAmount,
        int varReferenceDocumentType,
        bool chkGenerateGSTAmt,
            int varcategory,
            decimal varBulkDiscountPerc,
             int varsubcategory,
              int varseccondarycategory,
              decimal varGSTAmount_SC_IGST,
                decimal varGSTAmount_SC_CGST,
                decimal varGSTAmount_SC_SGST,
            bool varChkCoupon,
            string varCDI_TransactionNumber,
            DataSet SQL_MyDataSet_CouponCode_Information
    )
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TCustomerDebitCreditNote();
            return BL_Account.Account.ClsRM_ACC_TCustomerDebitCreditNote.Insert_HSN(Session, varLoginOrganizationUnitID, varStatusID, varCreditDebitID, varNumberingsystemID, varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varPurposeUserDefineTypeID, varCustomerNoteTypeUserDefineTypeID, varAutoAdjust, varSalesPersonEmployeeID, varOneTimeRegularID, varCustomerID, varCustomerName, varCustomerNoteNumber, varCustomerNoteDate, varPayTermID, varCurrencyID, varExhangeRate, varBasicAmount, varRemark, varAutomaticNumberingSystem, varIsAuthorize, varSaleTypeGroupID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_OtherLanguage_Information, SQL_MyDataSet_CostCenterDetail_Information, out varCustomerDebitCreditTransactionNumber, SQL_MyDataSet_InvoiceTCDDetail_Information, varBaseAmount,
                 varTaxChargesAmount,
                 varDiscountAmount,
                 varNetAmount,
                 varAdjustmentAmount, varGSTAmount, varReferenceDocumentType, chkGenerateGSTAmt, varcategory, varBulkDiscountPerc, varsubcategory, varseccondarycategory, varGSTAmount_SC_IGST, varGSTAmount_SC_CGST, varGSTAmount_SC_SGST, varChkCoupon, varCDI_TransactionNumber, SQL_MyDataSet_CouponCode_Information);
        }

        [WebMethod]
        public int RM_ACC_TCustomerDebitCreditNote_Update
            (
            int varCustomerDebitCreditNoteID,
            int varReferenceID,
            byte varStatusID,
            short varCreditDebitID,
            string varTransactionNumber,
            DateTime varTransactionDate,
            string varReferenceEntryNumber,
            DateTime varEntryDate,
            int varPurposeUserDefineTypeID,
            int varCustomerNoteTypeUserDefineTypeID,
            bool varAutoAdjust,
            int varSalesPersonEmployeeID,
            byte varOneTimeRegularID,
            int varCustomerID,
            string varCustomerName,
            string varCustomerNoteNumber,
            DateTime varCustomerNoteDate,
            int varPayTermID,
            byte varCurrencyID,
            decimal varExhangeRate,
            decimal varBasicAmount,
            string varRemark,
            bool varAutomaticNumberingSystem,
            bool varUpdateReferenceData,
            bool varIsAuthorize,
            int varSaleTypeGroupID,
            DataSet SQL_MyDataSet_Detail_Information,
            DataSet SQL_MyDataSet_otherLanguage_Information,
            DataSet SQL_MyDataSet_CostCenterDetail_Information,
            DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
            decimal varBaseAmount,
            decimal varTaxChargesAmount,
            decimal varDiscountAmount,
            decimal varNetAmount,
            decimal varAdjustmentAmount,
            decimal varGSTAmount
            )
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TCustomerDebitCreditNote();
            return BL_Account.Account.ClsRM_ACC_TCustomerDebitCreditNote.Update(Session, varCustomerDebitCreditNoteID, varReferenceID, varStatusID, varCreditDebitID, varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varPurposeUserDefineTypeID, varCustomerNoteTypeUserDefineTypeID, varAutoAdjust, varSalesPersonEmployeeID, varOneTimeRegularID, varCustomerID, varCustomerName, varCustomerNoteNumber, varCustomerNoteDate, varPayTermID, varCurrencyID, varExhangeRate, varBasicAmount, varRemark, varAutomaticNumberingSystem, varUpdateReferenceData, varIsAuthorize, varSaleTypeGroupID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_otherLanguage_Information, SQL_MyDataSet_CostCenterDetail_Information, SQL_MyDataSet_InvoiceTCDDetail_Information, varBaseAmount,
                 varTaxChargesAmount,
                 varDiscountAmount,
                 varNetAmount,
                 varAdjustmentAmount, varGSTAmount);//, SQL_MyDataSet_Detail_Information);

        }


        [WebMethod]
        public int RM_ACC_TCustomerDebitCreditNote_HSN_Update
            (
            int varCustomerDebitCreditNoteID,
            int varReferenceID,
            byte varStatusID,
            short varCreditDebitID,
            string varTransactionNumber,
            DateTime varTransactionDate,
            string varReferenceEntryNumber,
            DateTime varEntryDate,
            int varPurposeUserDefineTypeID,
            int varCustomerNoteTypeUserDefineTypeID,
            bool varAutoAdjust,
            int varSalesPersonEmployeeID,
            byte varOneTimeRegularID,
            int varCustomerID,
            string varCustomerName,
            string varCustomerNoteNumber,
            DateTime varCustomerNoteDate,
            int varPayTermID,
            byte varCurrencyID,
            decimal varExhangeRate,
            decimal varBasicAmount,
            string varRemark,
            bool varAutomaticNumberingSystem,
            bool varUpdateReferenceData,
            bool varIsAuthorize,
            int varSaleTypeGroupID,
            DataSet SQL_MyDataSet_Detail_Information,
            DataSet SQL_MyDataSet_otherLanguage_Information,
            DataSet SQL_MyDataSet_CostCenterDetail_Information,
            DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
            decimal varBaseAmount,
            decimal varTaxChargesAmount,
            decimal varDiscountAmount,
            decimal varNetAmount,
            decimal varAdjustmentAmount,
            decimal varGSTAmount,
            int varReferenceDocumentType,
            int varcategory,
            int varsubcategory,
            int varseccondarycategory,
            decimal varGSTAmount_SC_IGST,
            decimal varGSTAmount_SC_CGST,
            decimal varGSTAmount_SC_SGST
            )
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TCustomerDebitCreditNote();
            return BL_Account.Account.ClsRM_ACC_TCustomerDebitCreditNote.Update_HSN(Session, varCustomerDebitCreditNoteID, varReferenceID, varStatusID, varCreditDebitID, varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varPurposeUserDefineTypeID, varCustomerNoteTypeUserDefineTypeID, varAutoAdjust, varSalesPersonEmployeeID, varOneTimeRegularID, varCustomerID, varCustomerName, varCustomerNoteNumber, varCustomerNoteDate, varPayTermID, varCurrencyID, varExhangeRate, varBasicAmount, varRemark, varAutomaticNumberingSystem, varUpdateReferenceData, varIsAuthorize, varSaleTypeGroupID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_otherLanguage_Information, SQL_MyDataSet_CostCenterDetail_Information, SQL_MyDataSet_InvoiceTCDDetail_Information, varBaseAmount,
                 varTaxChargesAmount,
                 varDiscountAmount,
                 varNetAmount,
                 varAdjustmentAmount, varGSTAmount, varReferenceDocumentType, varcategory
                 , varsubcategory,
               varseccondarycategory, varGSTAmount_SC_IGST, varGSTAmount_SC_CGST, varGSTAmount_SC_SGST);//, SQL_MyDataSet_Detail_Information);

        }

        [WebMethod]
        public int RM_ACC_TCustomerDebitCreditNote_Delete
            (int varCustomerDebitCreditNoteID,
                int varReferenceID)
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TCustomerDebitCreditNote();
            return BL_Account.Account.ClsRM_ACC_TCustomerDebitCreditNote.Delete(varCustomerDebitCreditNoteID, varReferenceID);
        }

        [WebMethod]
        public int RM_ACC_TCustomerDebitCreditNote_HSN_Delete
            (int varCustomerDebitCreditNoteID,
                int varReferenceID)
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TCustomerDebitCreditNote();
            return BL_Account.Account.ClsRM_ACC_TCustomerDebitCreditNote.Delete_HSN(varCustomerDebitCreditNoteID, varReferenceID);
        }


        [WebMethod]
        public string Chk_RM_acc_tcustomercreditnote_HSN_Check_Barcode
           (
                 int varItemConsumptionReturnID,
                int varReferenceID,
                int varLoginOUID,
                int varSituationID
           )
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TCustomerDebitCreditNote();
            return BL_Account.Account.ClsRM_ACC_TCustomerDebitCreditNote.RM_acc_tcustomercreditnote_HSN_Check_Barcode(
               varItemConsumptionReturnID, varReferenceID, varLoginOUID, varSituationID
                );
        }


        [WebMethod]
        public byte RM_ACC_TCustomerDebitCreditNote_SavingValidations
            (
                int varCompanyID,
                int varOrganizationUnitID,
                DateTime varTransactionDate,
                int varParentPaytermID,
                int varCustomerID,
                int varPaytermID,
                int varPurposeTypeID,
                int varCustomerNoteTypeID,
                byte varCurrencyID,
                byte varOneTimeRegularID,
            int varReferenceID,
                decimal varExchangeRate,
                int varPageOrganizationUnitID
            )
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TCustomerDebitCreditNote();
            BL_Account.Account.Initialize_ClsACC_MPayTerm();
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();
            BL_Admin.Admin.Initialize_ClsAdmin_MUserDefinedType();
            //    BL_Finance.Finance.Initialize_ClsFI_MCompany();
            BL_Admin.Admin.Initialize_ClsAdmin_MCompany();
            BL_Account.Account.Initialize_ClsFI_ACC_MExchangeRate();

            if (varCompanyID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MCompany.Check_Admin_MCompany_Deactivate(varCompanyID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company;
                }
            }

            if (varOrganizationUnitID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_LO_morganizationunit_deactivate(varOrganizationUnitID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour;
                }
            }

            if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MCustomerGroupAccountDefination, varCustomerID, varReferenceID, 0, 0, 0, 0, varCurrencyID, varOneTimeRegularID, varTransactionDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Customer_Receivable_Account, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo;
            }

            if (varPaytermID != 0)
            {
                if (BL_Account.Account.ClsACC_MPayTerm.Check_Acc_mpayterm_Deactivated(varParentPaytermID, varPaytermID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven;
                }
            }


            //newlyadded
            if (varPurposeTypeID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MUserDefinedType.Check_UserDefineType_Deactivate((short)BL_Common.Common.Enum_SoftwareSubComponent.CustomerDebitCreditNote_Purpose, varPurposeTypeID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirty;
                }
            }
            //newlyadded
            if (varCustomerNoteTypeID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MUserDefinedType.Check_UserDefineType_Deactivate((short)BL_Common.Common.Enum_SoftwareSubComponent.CustomerDebitCreditNote_CustomerNoteType, varCustomerNoteTypeID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne;
                }
            }

            int varError_Number = 0;
            decimal ActualExchangeRate, varToleranceLimit, varTolerancePercentage;

            varError_Number = BL_Account.Account.ClsFI_ACC_MExchangeRate.Get_ExchangeRateDetail(Session, varTransactionDate, varCurrencyID, out ActualExchangeRate, out varTolerancePercentage, out varToleranceLimit);

            if ((varToleranceLimit != 0) || (varTolerancePercentage != 0))
            {
                if (varToleranceLimit != 0)
                {
                    if ((Convert.ToDecimal(varExchangeRate) > (ActualExchangeRate + varToleranceLimit)) || (Convert.ToDecimal(varExchangeRate) < (ActualExchangeRate - varToleranceLimit)))
                    {
                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ExchangeRate_OutSideToleranceLimit;
                    }
                }
                else
                {
                    if ((Convert.ToDecimal(varExchangeRate) > (((ActualExchangeRate / 100) * varTolerancePercentage) + ActualExchangeRate)) || (Convert.ToDecimal(varExchangeRate) < ((ActualExchangeRate - (ActualExchangeRate / 100) * varTolerancePercentage))))
                    {
                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ExchangeRate_OutSideTolerancePercent;
                    }
                }
            }

            return 0;
        }

        [WebMethod]
        public byte RM_ACC_TCustomerDebitCreditNote_SavingValidations_Detail
            (
            DateTime varTransactionDate,
            short varCustomerCreditDebitSoftwareSubComponentID,
            int varSalesPersonEmployeeID,
            short varRefDocSoftwaresubcomponentID,
            int varRefDocID,
            int varRefDocReferenceID,
            decimal varRefDocAmount,
            decimal varDebitCreditNoteAmount,
            short varNoteType,
            int varReferenceID,
            byte varCurrencyID,
            int varGeneralLedgerID,
            int varCompanyID,
            byte varStatusID,
            byte varSituationID,//used in check function,
            int varPageOrganizationUnitID
            )
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TCustomerDebitCreditNote();
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();
            byte varReturnValue = 0;
            //pending
            //if (varNoteType == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Credit_Note))
            //{
            //    if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MExpenseType, varRefDocID, varReferenceID, 0, 0, 0, 0, varCurrencyID, 0, varTransactionDate, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
            //    {
            //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortySeven;
            //    }

            //}
            //else if (varNoteType == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Debit_Note))
            //{
            //   // if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_mi, varRefDocID, varReferenceID, 0, 0, 0, 0, varCurrencyID, 0, varTransactionDate, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
            //    {
            //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortySeven;
            //    }
            //}



            if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, varGeneralLedgerID, 0, 0, varReferenceID, 0, varCompanyID, 0, 0, varCurrencyID, 0, varTransactionDate, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Four), varPageOrganizationUnitID) == Convert.ToByte(BL_Common.Common.Enum_SituationID.Three))
            {
                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Account_NotAllowed_ForSelectedCurrency;
            }
            if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, varGeneralLedgerID, 0, 0, varReferenceID, 0, varCompanyID, 0, 0, varCurrencyID, 0, varTransactionDate, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Four), varPageOrganizationUnitID) == Convert.ToByte(BL_Common.Common.Enum_SituationID.Two))
            {
                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Account_InvalidUserRights;
            }
            if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, varGeneralLedgerID, 0, 0, varReferenceID, 0, varCompanyID, 0, 0, varCurrencyID, 0, varTransactionDate, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Five), varPageOrganizationUnitID) == Convert.ToByte(BL_Common.Common.Enum_SituationID.Four))
            {
                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_General_Ledger_Account;
            }

            if (varRefDocSoftwaresubcomponentID != 0)
            {
                varReturnValue = BL_Account.Account.ClsRM_ACC_TCustomerDebitCreditNote.check_RM_ACC_TCustomerDebitCreditNote(varCustomerCreditDebitSoftwareSubComponentID, varSalesPersonEmployeeID, varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, varRefDocAmount, varDebitCreditNoteAmount, varSituationID);
                if (varReturnValue != 0)
                {
                    if (varReturnValue == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix;
                    }
                    if (varReturnValue == Convert.ToByte(BL_Common.Common.Enum_SituationID.Two))
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight;
                    }
                    if (varReturnValue == Convert.ToByte(BL_Common.Common.Enum_SituationID.Four))
                    {
                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_SalesPesron_ForInvoice;
                    }
                }
            }

            //For Gl Checking [Income/Expense]
            if (varNoteType == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Debit_Note))
            {
                if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, varGeneralLedgerID, 0, 0, 0, 0, 0, 0, 0, 0, 0, varTransactionDate, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Six), varPageOrganizationUnitID) == Convert.ToByte(BL_Common.Common.Enum_SituationID.Five))
                {
                    //Income Error
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive;
                }
            }
            if (varNoteType == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Credit_Note))
            {
                //if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, varGeneralLedgerID, 0, 0, 0, 0, 0, 0, 0, 0, 0, varTransactionDate, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Seven)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.Six))
                //{
                //    //Expense Error
                //    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFour;
                //}
            }
            if (varStatusID == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse))
            {
                if (varRefDocSoftwaresubcomponentID != 0)
                {
                    varReturnValue = BL_Account.Account.ClsRM_ACC_TCustomerDebitCreditNote.check_RM_ACC_TCustomerDebitCreditNote(varCustomerCreditDebitSoftwareSubComponentID, varSalesPersonEmployeeID, varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, varRefDocAmount, varDebitCreditNoteAmount, varSituationID);
                    if (varReturnValue != 0)
                    {
                        return varReturnValue;
                    }
                }
            }


            //if (varRefDocSoftwaresubcomponentID != 0)
            //{


            //    if (BL_Account.Account.ClsRM_ACC_TCustomerDebitCreditNote.check_RM_ACC_TCustomerDebitCreditNote_RefDocNo_Deactivate(varTransactionDate, varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
            //    {
            //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix;
            //    }


            //    if (varNoteType == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Debit_Note))
            //        if (BL_Account.Account.ClsRM_ACC_TCustomerDebitCreditNote.check_RM_ACC_TCustomerDebitCreditNote_RefDocNo_Deactivate(varTransactionDate, varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) == true)
            //        {
            //            return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight;
            //        }


            //}

            return 0;
        }


        [WebMethod]
        public string RM_ACC_TCustomerDebitCreditNote_SavingValidations_Detail_Delete
           (
           DateTime varTransactionDate,
           short varCustomerCreditDebitSoftwareSubComponentID,
           int varSalesPersonEmployeeID,
           short varRefDocSoftwaresubcomponentID,
           int varRefDocID,
           int varRefDocReferenceID,
           decimal varRefDocAmount,
           decimal varDebitCreditNoteAmount,
           short varNoteType,
           int varReferenceID,
           byte varCurrencyID,
           int varGeneralLedgerID,
           int varCompanyID,
           byte varStatusID,
           byte varSituationID//used in check function
           )
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TCustomerDebitCreditNote();
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();
            string varReturnValue = "";

            if (varStatusID == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse))
            {
                if (varRefDocSoftwaresubcomponentID != 0)
                {
                    varReturnValue = BL_Account.Account.ClsRM_ACC_TCustomerDebitCreditNote.check_RM_ACC_TCustomerDebitCreditNote_Delete(varCustomerCreditDebitSoftwareSubComponentID, varSalesPersonEmployeeID, varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, varRefDocAmount, varDebitCreditNoteAmount, varSituationID);
                    if (varReturnValue != "")
                    {
                        return varReturnValue;
                    }
                }
            }
            return varReturnValue;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful RM_ACC_TCustomerDebitCreditNote_Search
            (
                int varLoginOrganizationUnitID,
                int varCustomerDebitCreditNoteID,
                byte varStatusID,
                short varCreditDebitID,
                int varNumberingsystemID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                string varReversalTransactionNumber,
                DateTime varReversalTransactionDate,
                int varPurposeUserDefineTypeID,
                int varCustomerNoteTypeUserDefineTypeID,
                int varSalesPersonEmployeeID,
                byte varOneTimeRegularID,
                int varCustomerID,
                string varCustomerName,
                string varCustomerNoteNumber,
                DateTime varCustomerNoteDate,
                int varPayTermID,
                byte varCurrencyID,
                string varRemark,
                string varReversalRemark,
                int varSaleTypeID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TCustomerDebitCreditNote();
            return BL_Account.Account.ClsRM_ACC_TCustomerDebitCreditNote.Search(Session, varLoginOrganizationUnitID, varCustomerDebitCreditNoteID, varStatusID, varCreditDebitID, varNumberingsystemID, varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varReversalTransactionNumber, varReversalTransactionDate, varPurposeUserDefineTypeID, varCustomerNoteTypeUserDefineTypeID, varSalesPersonEmployeeID, varOneTimeRegularID, varCustomerID, varCustomerName, varCustomerNoteNumber, varCustomerNoteDate, varPayTermID, varCurrencyID, varRemark, varReversalRemark, varSaleTypeID, out returnDataSet, out returnDataAdapter);
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful RM_ACC_TCustomerDebitCreditNote_HSN_Search
    (
        int varLoginOrganizationUnitID,
        int varCustomerDebitCreditNoteID,
        byte varStatusID,
        short varCreditDebitID,
        int varNumberingsystemID,
        string varTransactionNumber,
        DateTime varTransactionDate,
        string varReferenceEntryNumber,
        DateTime varEntryDate,
        string varReversalTransactionNumber,
        DateTime varReversalTransactionDate,
        int varPurposeUserDefineTypeID,
        int varCustomerNoteTypeUserDefineTypeID,
        int varSalesPersonEmployeeID,
        byte varOneTimeRegularID,
        int varCustomerID,
        string varCustomerName,
        string varCustomerNoteNumber,
        DateTime varCustomerNoteDate,
        int varPayTermID,
        byte varCurrencyID,
        string varRemark,
        string varReversalRemark,
        int varSaleTypeID,
        out DataSet returnDataSet,
        out SqlDataAdapter returnDataAdapter)
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TCustomerDebitCreditNote();
            return BL_Account.Account.ClsRM_ACC_TCustomerDebitCreditNote.Search_HSN(Session, varLoginOrganizationUnitID, varCustomerDebitCreditNoteID, varStatusID, varCreditDebitID, varNumberingsystemID, varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varReversalTransactionNumber, varReversalTransactionDate, varPurposeUserDefineTypeID, varCustomerNoteTypeUserDefineTypeID, varSalesPersonEmployeeID, varOneTimeRegularID, varCustomerID, varCustomerName, varCustomerNoteNumber, varCustomerNoteDate, varPayTermID, varCurrencyID, varRemark, varReversalRemark, varSaleTypeID, out returnDataSet, out returnDataAdapter);

        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful RM_ACC_TCustomerDebitCreditNote_Search_Detail_Information
            (
                short varCustomerCreditDebitSoftwareSubComponentID,
                int varCustomerDebitCreditNoteDetailID,
                int varReferenceID,
                int varCustomerDebitCreditNoteID,
            int varSalesPersonEmployeeID,
                byte varOneTimeRegularID,
                int varCustomerID,
                string varCustomer,
                short varRefDocSoftwareSubcomponentID,
                string varFromRefDocNo,
                string varToRefDocNo,
                DateTime varFromRefDocDate,
                DateTime varToRefDocDate,
                byte varCurrencyID,
                decimal varFromDocAmount,
                decimal varToDocAmount,
                int varDefaultGeneralLedgerID,
                bool varAutoAdjust,
                byte varSituationID,
                DataSet varDataSet,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TCustomerDebitCreditNote();
            return BL_Account.Account.ClsRM_ACC_TCustomerDebitCreditNote.Search_Detail_Information(Session, varCustomerCreditDebitSoftwareSubComponentID, varCustomerDebitCreditNoteDetailID, varReferenceID, varCustomerDebitCreditNoteID, varSalesPersonEmployeeID, varOneTimeRegularID, varCustomerID, varCustomer, varRefDocSoftwareSubcomponentID, varFromRefDocNo, varToRefDocNo, varFromRefDocDate, varToRefDocDate, varCurrencyID, varFromDocAmount, varToDocAmount, varDefaultGeneralLedgerID, varAutoAdjust, varSituationID, varDataSet, out returnDataSet, out returnDataAdapter);

        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful RM_ACC_TCustomerCreditNote_Hsn_Search_Detail_Information
    (
        short varCustomerCreditDebitSoftwareSubComponentID,
        int varCustomerDebitCreditNoteDetailID,
        int varReferenceID,
        int varCustomerDebitCreditNoteID,
        int varSalesPersonEmployeeID,
        byte varOneTimeRegularID,
        int varCustomerID,
        string varCustomer,
        short varRefDocSoftwareSubcomponentID,
        string varFromRefDocNo,
        string varToRefDocNo,
        DateTime varFromRefDocDate,
        DateTime varToRefDocDate,
        byte varCurrencyID,
        decimal varFromDocAmount,
        decimal varToDocAmount,
        int varDefaultGeneralLedgerID,
        bool varAutoAdjust,
        byte varSituationID,
        DataSet varDataSet,
        out DataSet returnDataSet,
        out SqlDataAdapter returnDataAdapter,
        int varCategoryID,
        string varImpNo 
    )
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TCustomerDebitCreditNote();
            return BL_Account.Account.ClsRM_ACC_TCustomerDebitCreditNote.Search_Detail_Information_HSN(Session, varCustomerCreditDebitSoftwareSubComponentID, varCustomerDebitCreditNoteDetailID, varReferenceID, varCustomerDebitCreditNoteID, varSalesPersonEmployeeID, varOneTimeRegularID, varCustomerID, varCustomer, varRefDocSoftwareSubcomponentID, varFromRefDocNo, varToRefDocNo, varFromRefDocDate, varToRefDocDate, varCurrencyID, varFromDocAmount, varToDocAmount, varDefaultGeneralLedgerID, varAutoAdjust, varSituationID, varDataSet, out returnDataSet, out returnDataAdapter, varCategoryID, varImpNo);

        }

        [WebMethod]
        public DataSet View_UnusedCouponCodes
            (
                int varCustomerID,
                string varTransactionNo,
                int varCustomerCreditNoteID,
                int varReferenceID,
                out DataSet SearchResult
            )
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TCustomerDebitCreditNote();
            return BL_Account.Account.ClsRM_ACC_TCustomerDebitCreditNote.View_UnusedCouponCodes(varCustomerID, varTransactionNo, varCustomerCreditNoteID, varReferenceID, out SearchResult);
        }

        [WebMethod]
        public string Check_CreditNote_Available(int varRefdocID, int varRefdocReferenceID, int varRefdocSSCID)
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TCustomerDebitCreditNote();
            return BL_Account.Account.ClsRM_ACC_TCustomerDebitCreditNote.Check_CreditNote_Available(varRefdocID, varRefdocReferenceID, varRefdocSSCID);
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful RM_ACC_TCustomerDebitCreditNote_QuickSearch
            (
                int varCompanyID,
                int varOrganizationUnitID,
                int varCustomerDebitCreditNoteID,
                int varReferenceID,
                byte varStatusID,
                short varCustomerCreditDebitSoftwareSubComponentID,
                string varTransactionnumber,
                byte varOneTimeRegularID,
                int varCustomerID,
            string varCustomerName,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TCustomerDebitCreditNote();
            return BL_Account.Account.ClsRM_ACC_TCustomerDebitCreditNote.QuickSearch(Session, varCompanyID, varOrganizationUnitID,
                varCustomerDebitCreditNoteID, varReferenceID, varStatusID, varCustomerCreditDebitSoftwareSubComponentID,
                varTransactionnumber, varOneTimeRegularID, varCustomerID, varCustomerName, varSituationID, out returnDataSet, out returnDataAdapter);
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful RM_ACC_TCustomerCreditNote_QuickSearch
    (
        int varCompanyID,
        int varOrganizationUnitID,
        int varCustomerDebitCreditNoteID,
        int varReferenceID,
        byte varStatusID,
        short varCustomerCreditDebitSoftwareSubComponentID,
        string varTransactionnumber,
        byte varOneTimeRegularID,
        int varCustomerID,
    string varCustomerName,
        byte varSituationID,
        out DataSet returnDataSet,
        out SqlDataAdapter returnDataAdapter)
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TCustomerDebitCreditNote();
            return BL_Account.Account.ClsRM_ACC_TCustomerDebitCreditNote.QuickSearch_HSN(Session, varCompanyID, varOrganizationUnitID,
                varCustomerDebitCreditNoteID, varReferenceID, varStatusID, varCustomerCreditDebitSoftwareSubComponentID,
                varTransactionnumber, varOneTimeRegularID, varCustomerID, varCustomerName, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        #endregion

        #region RM_ACC_MCreditRepresentativeGroup

        [WebMethod]
        public int RM_ACC_MCreditRepresentativeGroup_Insert
            (
                string varCode,
                string varDescription,
                bool varAutomaticNumberingSystem,
                out string varCreditRepresentativeGroupCode)
        {

            BL_Account.Account.Initialize_ClsRM_ACC_MCreditRepresentativeGroup();
            return BL_Account.Account.ClsRM_ACC_MCreditRepresentativeGroup.Insert(Session, varCode, varDescription, varAutomaticNumberingSystem, out varCreditRepresentativeGroupCode);
        }

        [WebMethod]
        public int RM_ACC_MCreditRepresentativeGroup_Update
            (
                int varCreditRepresentativeGroupID,
                string varCode,
                string varDescripiton,
                bool varAutomaticNumberingSystem)
        {
            BL_Account.Account.Initialize_ClsRM_ACC_MCreditRepresentativeGroup();
            return BL_Account.Account.ClsRM_ACC_MCreditRepresentativeGroup.Update(Session, varCreditRepresentativeGroupID, varCode, varDescripiton, varAutomaticNumberingSystem);
        }

        [WebMethod]
        public int RM_ACC_MCreditRepresentativeGroup_Delete
           (int varCreditRepresentativeGroupID)
        {
            BL_Account.Account.Initialize_ClsRM_ACC_MCreditRepresentativeGroup();
            return BL_Account.Account.ClsRM_ACC_MCreditRepresentativeGroup.Delete(varCreditRepresentativeGroupID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful RM_ACC_MCreditRepresentativeGroup_Search
            (
                string varCode,
                string varDescription,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {

            BL_Account.Account.Initialize_ClsRM_ACC_MCreditRepresentativeGroup();
            return BL_Account.Account.ClsRM_ACC_MCreditRepresentativeGroup.Search(Session, varCode, varDescription, out returnDataSet, out returnDataAdapter);

        }

        #endregion

        #region Acc_MPayTerm
        [WebMethod]
        public int Acc_MPayTerm_Insert
            (
                byte varStatusID,
                int varParentPayTermID,
                string varCode,
                string varDescription,
                bool varDeactivate,
                byte varAmendmentNo,
                decimal varCreditDays,
                //bool varIsLastAmendment,
                bool varIsForSupplier,
            bool varIsForCustomer,
                bool varAutomaticNumberingSystem,
                out string varPayTermCode,
                out int varPayTermID,
                out int varOutPutParentPayTermID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                bool varAmend,
            bool varAuthorize
            //params SqlTransaction[] sqlTransaction
            )
        {
            BL_Account.Account.Initialize_ClsACC_MPayTerm();
            return BL_Account.Account.ClsACC_MPayTerm.Insert(Session, varStatusID, varParentPayTermID, varCode, varDescription, varDeactivate,
                varAmendmentNo, varCreditDays, varIsForSupplier, varIsForCustomer, varAutomaticNumberingSystem, out varPayTermCode, out varPayTermID, out varOutPutParentPayTermID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, varAmend, varAuthorize);
        }

        [WebMethod]
        public int Acc_MPayTerm_Update
            (
                int varPayTermID,
                int varParentPayTermID,
                string varCode,
                string varDescription,
                bool varDeactivate,
                decimal varCreditDays,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                bool varAuthorize
            )
        {
            BL_Account.Account.Initialize_ClsACC_MPayTerm();
            return BL_Account.Account.ClsACC_MPayTerm.Update(Session, varPayTermID, varParentPayTermID, varCode, varDescription, varDeactivate, varCreditDays, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, varAuthorize);
        }

        [WebMethod]
        public int Acc_MPayTerm_Delete
            (
                int varPayTermID,
                int varParentPayTermID
            )
        {
            BL_Account.Account.Initialize_ClsACC_MPayTerm();
            return BL_Account.Account.ClsACC_MPayTerm.Delete(varPayTermID, varParentPayTermID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Acc_MPayTerm_Search
            (
                string varCode,
                string varDescription,
                byte varStatusID,
                byte varAmendmentNo,
                bool varAmendmentNoWise,
                bool varDeactivate,
                bool varShowAll,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {
            BL_Account.Account.Initialize_ClsACC_MPayTerm();
            return BL_Account.Account.ClsACC_MPayTerm.Search(Session, varCode, varDescription, varStatusID, varAmendmentNo, varAmendmentNoWise, varDeactivate, varShowAll, out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        public DataSet Acc_MPayTerm_Search_Detail_Information
            (
                int varPayTermDetailID,
                int varPayTermID
            )
        {
            DataSet Sql_MyDataSet;
            BL_Account.Account.Initialize_ClsACC_MPayTerm();
            Sql_MyDataSet = BL_Account.Account.ClsACC_MPayTerm.Search_Detail_Information(Session, varPayTermDetailID, varPayTermID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Acc_MPayTerm_QuickSearch
            (
                int varParentPayTermID,
                int varPayTermID,
                string varCodeDescription,
                byte varCurrencyID,
                byte varStatusID,
                bool varIsForSupplier,
                bool varIsForCustomer,
                bool varDeactivate,
                bool varShowAll,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {

            BL_Account.Account.Initialize_ClsACC_MPayTerm();
            return BL_Account.Account.ClsACC_MPayTerm.QuickSearch(Session, varParentPayTermID, varPayTermID, varCodeDescription, varCurrencyID, varStatusID, varIsForSupplier, varIsForCustomer, varDeactivate, varShowAll, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public bool Check_Acc_mpayterm_Deactivatee
            (
              int varParentPayTermID,
              int varPayTermID
            )
        {
            BL_Account.Account.Initialize_ClsACC_MPayTerm();
            return BL_Account.Account.ClsACC_MPayTerm.Check_Acc_mpayterm_Deactivated(varParentPayTermID, varPayTermID);
        }


        //public int Acc_MPayTerm_Update_Common_Version
        //    (
        //    short 
        //    
        //    string varCode,
        //    string varDescription,
        //    short varVersionNo,
        //    bool varIsVersionNo,
        //    bool varIsForSupplier,
        //    bool varIsForCustomer,
        //    //DateTime varEffectiveFrom,
        //    //DateTime varEffectiveTo,
        //    short varCreatedByID,
        //    short varModifyByID,
        //    bool varAutomaticNumberingSystem,
        //    string varTransactionnumber,
        //    DataSet SQL_MyDataSet_Detail_Information,
        //    out string varTransactionnumberCode,
        //    out int varPayTermID)
        //{
        //    BL_Account.Account.Initialize_ClsACC_MPayTerm();
        //    return BL_Account.Account.ClsACC_MPayTerm.Update_Common_Version((short)  varCode, varDescription, varVersionNo,
        //        varIsVersionNo, varIsForSupplier, varIsForCustomer, varCreatedByID, varModifyByID, varAutomaticNumberingSystem,
        //        varTransactionnumber, SQL_MyDataSet_Detail_Information, out 
        //            varTransactionnumberCode, out varPayTermID);
        //}

        #endregion

        #region Acc_MGeneralLedgerAccount
        [WebMethod]
        public int Acc_MGeneralLedgerAccount_Insert
            (
                int varAccountGroupID,
                string varCode,
                string varDescription,
                string varLegacyCode,
                bool varPreExist,
                byte varControlAccountTypeID,
                byte varPostingAccountTypeID,
                string varParticulars,
                bool varSummaryAccount,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_Detail_Information,
                out string varGeneralLedgerAccountCode,
                out int varGeneralLedgerAccountID)
        {

            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();
            return BL_Account.Account.ClsACC_MGeneralLedgerAccount.Insert(Session, varAccountGroupID, varCode, varDescription,
                varLegacyCode, varPreExist, varControlAccountTypeID, varPostingAccountTypeID, varParticulars, varSummaryAccount,
                varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_Detail_Information, out varGeneralLedgerAccountCode, out varGeneralLedgerAccountID);
        }

        [WebMethod]
        public int Acc_MGeneralLedgerAccount_Update
            (
                int varGeneralLedgerAccountID,
                int varAccountGroupID,
                string varCode,
                string varDescription,
                string varLegacyCode,
                bool varSummaryAccount,
                byte varControlAccountTypeID,
                byte varPostingAccountTypeID,
                string varParticulars,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_Detail_Information)
        {
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();
            return BL_Account.Account.ClsACC_MGeneralLedgerAccount.Update(Session, varGeneralLedgerAccountID, varAccountGroupID,
                    varCode, varDescription, varLegacyCode, varSummaryAccount, varControlAccountTypeID, varPostingAccountTypeID,
                    varParticulars, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_Detail_Information);
        }

        //Grid New Code
        [WebMethod]
        public DataSet ACC_MGeneralLedgerAccount_Search_Detail_Information
            (
                int varGeneralLedgerAccountID,
                int varKPIID
            )
        {
            DataSet Sql_MyDataSet;
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();
            Sql_MyDataSet = BL_Account.Account.ClsACC_MGeneralLedgerAccount.Search_Detail_Information(Session, varGeneralLedgerAccountID, varKPIID);
            return Sql_MyDataSet;
        }
        //Grid New Code


        [WebMethod]
        public int Acc_MGeneralLedgerAccount_Delete
            (int varGeneralLedgerAccountID)
        {
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();
            return BL_Account.Account.ClsACC_MGeneralLedgerAccount.Delete(varGeneralLedgerAccountID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Acc_MGeneralLedgerAccount_Search
            (
                int varChartOfAccountID,
                int varAccountGroupID,
                string varCode,
                string varDescription,
                string varLegacyCode,
                byte varControlAccountTypeID,
                byte varPostingAccountTypeID,
                string varParticulars,
                bool varSummaryAccount,
                bool varPreExist,
                bool varShowAll,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {

            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();
            return BL_Account.Account.ClsACC_MGeneralLedgerAccount.Search(Session, varChartOfAccountID, varAccountGroupID, varCode, varDescription, varLegacyCode, varControlAccountTypeID, varPostingAccountTypeID, varParticulars, varSummaryAccount,
                varPreExist, varShowAll, out returnDataSet, out returnDataAdapter);

        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful ACC_MGeneralLedgerAccount_QuickSearch
            (
                int varCompanyID,
                string varCodeDescription,
                DateTime varTransactionDate,
                int varChartOfAccountID,
                byte varControlAccountTypeID,
                byte varPostingAccountTypeID,
                byte varAccountDefinationUsageTypeID,
                int varParentAccountGroup1ID,
                int varParentAccountGroup2ID,
                int varParentAccountGroup3ID,
                int varExpenseTypeAccountDefinationID,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();
            return BL_Account.Account.ClsACC_MGeneralLedgerAccount.QuickSearch(Session, varCompanyID, varCodeDescription, varTransactionDate, varChartOfAccountID, varControlAccountTypeID, varPostingAccountTypeID, varAccountDefinationUsageTypeID, varParentAccountGroup1ID, varParentAccountGroup2ID, varParentAccountGroup3ID, varExpenseTypeAccountDefinationID, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        //[WebMethod]
        //public bool Check_Account_Group_Control_Posting_AccountTypeIsValid
        //    (
        //      int varAccountGroupID,
        //      int varChartOfAccountID,
        //      byte varControlAccountTypeID,
        //      byte varPostingAccountTypeID)
        //{
        //    bool retValue;
        //    BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();
        //    retValue = BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Account_Group_Control_Posting_AccountTypeIsValid(varAccountGroupID, varChartOfAccountID, varControlAccountTypeID, varPostingAccountTypeID);
        //    return retValue;
        //}

        //[WebMethod]
        //public bool Check_ACC_MAccountgroup_IsLastNode
        //    (
        //        int varAccountGroupID, int varChartofaccountID
        //    )
        //{
        //    BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();
        //    return BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_ACC_MAccountgroup_IsLastNode(varAccountGroupID, varChartofaccountID);
        //}

        [WebMethod]
        public bool Check_ACC_MGeneralLedgerAccount_deactivate
            (
               int varCompanyID,
               int varGeneralLedgerAccountID
            )
        {
            bool retValue;
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();
            retValue = BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_ACC_MGeneralLedgerAccount_deactivate(varCompanyID, varGeneralLedgerAccountID);
            return retValue;
        }

        [WebMethod]
        public bool Check_ACC_MGeneralLedgerAccount_KPI
            (
                byte varKPIID,
                int varAccountGroupID,
                int varChartOfAccountID,
                byte varControlAccountTypeID,
                byte varPostingAccountTypeID,
                byte varSituationID
            )
        {
            bool retValue;
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();
            retValue = BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_ACC_MGeneralLedgerAccount_KPI(varKPIID, varAccountGroupID,
                varChartOfAccountID, varControlAccountTypeID, varPostingAccountTypeID, varSituationID);
            return retValue;
        }

        [WebMethod]
        public bool Check_GL_Available
            (
            int varCompanyID,
            int varGeneralLedgerAccountID,
            byte varControlAccountTypeID,
            byte varPostingAccountTypeID,
            byte varSituationID
            )
        {
            bool retValue;
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();
            retValue = BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_GL_Available(Session, varCompanyID, varGeneralLedgerAccountID, varControlAccountTypeID, varPostingAccountTypeID, varSituationID);
            return retValue;
        }

        [WebMethod]
        public decimal Acc_MGeneralLedgerAccount_Get_Ledger_Opening_Closing
            (
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varCompanyID,
                int varChartOfAccountID,
                byte varCurrencyID,
                byte varOneTimeRegularID,
                byte varAccountDefinationUsageTypeID,
                DateTime varTransactionDate,
                byte varCreditDebitID,
                byte varSituationID
            )
        {
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();
            return BL_Account.Account.ClsACC_MGeneralLedgerAccount.Get_Ledger_Opening_Closing(Session, varRefDocSoftwareSubComponentID, varRefDocID,
                varCompanyID, varChartOfAccountID, varCurrencyID, varOneTimeRegularID, varAccountDefinationUsageTypeID, varTransactionDate, varCreditDebitID,
                varSituationID);
        }

        [WebMethod]
        public byte ACC_MGeneralLedgerAccount_SavingValidations
            (
              int varAccountGroupID,
              int varChartofaccountID,
              byte varControlAccountTypeID,
              byte varPostingAccountTypeID,
             bool varScreenInEditMode
              )
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MChartOfAccount();
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();

            if (varScreenInEditMode == false)
            {
                if (BL_Finance.Finance.ClsFI_ACC_MChartOfAccount.FI_MChartOfAccount_IsDeactivate(varChartofaccountID))
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six;
                }
            }

            if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_ACC_MAccountgroup_IsLastNode(varAccountGroupID, varChartofaccountID) == false)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven;
            }

            if (varControlAccountTypeID != Convert.ToByte(BL_Common.Common.Const_Zero_Value_In_String_DataType) || varPostingAccountTypeID != Convert.ToByte(BL_Common.Common.Const_Zero_Value_In_String_DataType))
            {
                if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Account_Group_Control_Posting_AccountTypeIsValid(varAccountGroupID, varChartofaccountID, varControlAccountTypeID, varPostingAccountTypeID) == false)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five;
                }
            }

            return 0;
        }


        [WebMethod]
        public DataSet Get_GLDetailStatement
            (
             string varGLCode,
             string varGLDesc,
             int varSituationID,
             DateTime varFromDate,
             DateTime varToDate,
              bool varShowRemarkParticular
            )
        {
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();
            return BL_Account.Account.ClsACC_MGeneralLedgerAccount.Get_GLDetailStatement(Session, varGLCode, varGLDesc, varSituationID, varFromDate, varToDate, varShowRemarkParticular);
        }
        #endregion

        #region ACC_MGeneralLedgerAccount_Grouping

        [WebMethod]
        public int ACC_MGeneralLedgerAccount_Grouping_Insert
            (
                string varCode,
                string varDescription,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                out string varGeneralLedgerGroupingCode)
        {
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount_Grouping();
            return BL_Account.Account.ClsACC_MGeneralLedgerAccount_Grouping.Insert(Session, varCode, varDescription, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, out varGeneralLedgerGroupingCode);
        }

        [WebMethod]
        public int ACC_MGeneralLedgerAccount_Grouping_Update
            (
            int varItemAccountDefinationID,
            string varCode,
            string varDescripiton,
            bool varAutomaticNumberingSystem,
            DataSet SQL_MyDataSet_Detail_Information,
            DataSet SQL_MyDataSet_LanguageSetting_Information
            )
        {
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount_Grouping();
            return BL_Account.Account.ClsACC_MGeneralLedgerAccount_Grouping.Update(Session, varItemAccountDefinationID, varCode, varDescripiton, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int ACC_MGeneralLedgerAccount_Grouping_Delete
            (int varItemAccountDefinationCodeID)
        {
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount_Grouping();
            return BL_Account.Account.ClsACC_MGeneralLedgerAccount_Grouping.Delete(varItemAccountDefinationCodeID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful ACC_MGeneralLedgerAccount_Grouping_Search
            (
            string varCode,
            string varDescription,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter)
        {

            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount_Grouping();
            return BL_Account.Account.ClsACC_MGeneralLedgerAccount_Grouping.Search(Session, varCode, varDescription, out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        public DataSet ACC_MGeneralLedgerAccount_Grouping_Search_Detail_Information
               (
                    int varItemAccountDefinationDetailID,
                     int varItemAccountDefinationID)
        {
            DataSet Sql_MyDataSet;
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount_Grouping();
            Sql_MyDataSet = BL_Account.Account.ClsACC_MGeneralLedgerAccount_Grouping.Search_Detail_Information(Session, varItemAccountDefinationDetailID, varItemAccountDefinationID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful ACC_MGeneralLedgerAccount_Grouping_QuickSearch
            (
                string varCodeDescription,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount_Grouping();
            return BL_Account.Account.ClsACC_MGeneralLedgerAccount_Grouping.QuickSearch(Session, varCodeDescription, varSituationID, out returnDataSet, out returnDataAdapter);
        }


        [WebMethod]
        public bool ACC_MGeneralLedgerAccount_Grouping_SavingValidations
            (
                int varCompanyID,
               int varGeneralLedgerAccountID)
        {
            bool retValue;
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();
            retValue = BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_ACC_MGeneralLedgerAccount_deactivate(varCompanyID, varGeneralLedgerAccountID);
            return retValue;
        }


        #endregion

        # region Acc_MGeneralLedgerAccount_CompanyConfiguration

        [WebMethod]
        public int Acc_MGeneralLedgerAccount_CompanyConfiguration_Insert
            (
                int varGeneralLedgerAccountID,
                int varCompanyID,
                int varAuthorizationGroupID,
                byte varCurrencyID,
                bool varBlockForPosting,
                bool varOnlyBalanceInLocalCurrency,
                bool varAvailableForJournalVoucher,
                bool varAllowGeneralLedgerEntryInOtherCurrency,
                bool varIsCostCenterMandatory,
                int varInterestIndicatorID,
                decimal varFrequency,
                byte varDurationID,
                DateTime varDateOfLastInterestRun,
                DataSet SQL_MyDataSet_DetailInformation
            )
        {
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount_CompanyConfiguration();
            return BL_Account.Account.ClsACC_MGeneralLedgerAccount_CompanyConfiguration.Insert(Session, varGeneralLedgerAccountID, varCompanyID, varAuthorizationGroupID, varCurrencyID, varBlockForPosting, varOnlyBalanceInLocalCurrency, varAvailableForJournalVoucher, varAllowGeneralLedgerEntryInOtherCurrency,
                varIsCostCenterMandatory, varInterestIndicatorID, varFrequency, varDurationID, varDateOfLastInterestRun, SQL_MyDataSet_DetailInformation);
        }

        [WebMethod]
        public int Acc_MGeneralLedgerAccount_CompanyConfiguration_Update
            (
               int varGeneralLedgerAccountID,
                int varCompanyID,
                int varAuthorizationGroupID,
                byte varCurrencyID,
                bool varBlockForPosting,
                bool varOnlyBalanceInLocalCurrency,
                bool varAvailableForJournalVoucher,
                bool varAllowGeneralLedgerEntryInOtherCurrency,
                bool varIsCostCenterMandatory,
                int varInterestIndicatorID,
                decimal varFrequency,
                byte varDurationID,
                DateTime varDateOfLastInterestRun,
                DataSet SQL_MyDataSet_DetailInformation
            )
        {
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount_CompanyConfiguration();
            return BL_Account.Account.ClsACC_MGeneralLedgerAccount_CompanyConfiguration.Update(Session, varGeneralLedgerAccountID, varCompanyID, varAuthorizationGroupID, varCurrencyID, varBlockForPosting, varOnlyBalanceInLocalCurrency, varAvailableForJournalVoucher, varAllowGeneralLedgerEntryInOtherCurrency,
                    varIsCostCenterMandatory, varInterestIndicatorID, varFrequency, varDurationID, varDateOfLastInterestRun, SQL_MyDataSet_DetailInformation);
        }

        [WebMethod]
        public int Acc_MGeneralLedgerAccount_CompanyConfiguration_Delete
            (int varGeneralLedgerAccountID,
                int varCompanyID
            )
        {
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount_CompanyConfiguration();
            return BL_Account.Account.ClsACC_MGeneralLedgerAccount_CompanyConfiguration.Delete(varGeneralLedgerAccountID, varCompanyID);
        }

        [WebMethod]
        public DataSet Acc_MGeneralLedgerAccount_CompanyConfiguration_Search
            (
                int varGeneralLedgerAccountID,
                int varCompanyID,
                out SqlDataAdapter returnDataAdapter
            )
        {
            DataSet Sql_MyDataSet;
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount_CompanyConfiguration();
            Sql_MyDataSet = BL_Account.Account.ClsACC_MGeneralLedgerAccount_CompanyConfiguration.Search(Session, varGeneralLedgerAccountID, varCompanyID, out returnDataAdapter);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet Acc_MGeneralLedgerAccount_CompanyConfiguration_Search_Detail_Information
            (
                int varGeneralLedgerAccountID,
                int varCompanyID
            )
        {
            DataSet Sql_MyDataSet;
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount_CompanyConfiguration();
            Sql_MyDataSet = BL_Account.Account.ClsACC_MGeneralLedgerAccount_CompanyConfiguration.Search_Detail_Information(Session, varGeneralLedgerAccountID, varCompanyID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public byte ACC_MGeneralLedgerAccount_CompanyConfiguration_Saving_Validation
            (
             int varGeneralLedgerAccountID,
             int varCalendarID,
             int varCompanyID
            )
        {
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount_CompanyConfiguration();
            if (BL_Account.Account.ClsACC_MGeneralLedgerAccount_CompanyConfiguration.Check_Acc_MGeneralLedgerAccount_AvailabilityRule(varGeneralLedgerAccountID, varCalendarID, varCompanyID) == false)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen;
            }

            return 0;
        }


        #endregion

        #region Acc_MAccountGroup

        [WebMethod]
        public int Acc_MAccountGroup_Insert
            (
                string varCode,
                string varDescription,
                string varLegacycode,
                int varParentgroupID,
                string varParticular,
                bool varIsPrimary,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                out int varAccountGroupID,
                out string varAccountGroupCode,
                out int varChartOfAccountReferenceID
           )
        {
            BL_Account.Account.Initialize_ClsMAccountGroup();
            return BL_Account.Account.ClsMAccountGroup.Insert(Session, varCode, varDescription, varLegacycode, varParentgroupID, varParticular, varIsPrimary, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information, out varAccountGroupID, out varAccountGroupCode, out varChartOfAccountReferenceID);
        }

        [WebMethod]
        public int Acc_MAccountGroup_Update
            (
                int varAccountGroupID,
                string varCode,
                string varDescription,
                string varLegacycode,
                int varChartOfAccountReferenceID,
                int varParentgroupID,
                string varParticular,
                bool varIsPrimary,
            bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_LanguageSetting_Information
            )
        {
            BL_Account.Account.Initialize_ClsMAccountGroup();
            return BL_Account.Account.ClsMAccountGroup.Update(Session, varAccountGroupID, varCode, varDescription, varLegacycode, varChartOfAccountReferenceID, varParentgroupID, varParticular, varIsPrimary, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int Acc_MAccountGroup_Delete
            (int varAccountGroupID)
        {
            BL_Account.Account.Initialize_ClsMAccountGroup();
            return BL_Account.Account.ClsMAccountGroup.Delete(Session, varAccountGroupID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Acc_MAccountGroup_Search
            (
                int varAccountGroupID,
                string varLegacycode,
                string varCode,
                string varDescription,
                int varParentgroupID,
                string varParticular,
                bool varPreExist,
                bool varIsPrimary,
                bool varShowAll,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {
            BL_Account.Account.Initialize_ClsMAccountGroup();
            return BL_Account.Account.ClsMAccountGroup.Search(Session, varAccountGroupID, varLegacycode, varCode, varDescription, varParentgroupID, varParticular, varPreExist, varIsPrimary, varShowAll, out returnDataSet, out returnDataAdapter);
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Acc_MAccountGroup_QuickSearch
            (
                int varAccountGroupID,
                int varChartOfAccountID,
                string varCodeDescription,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {
            BL_Account.Account.Initialize_ClsMAccountGroup();
            return BL_Account.Account.ClsMAccountGroup.QuickSearch(Session, varAccountGroupID, varChartOfAccountID, varCodeDescription, varSituationID, out returnDataSet, out returnDataAdapter);
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Acc_MAccountGroup_Check_Acc_MAccountGroup_IsMapped
            (
                int varAccountGroupID
            )
        {
            BL_Account.Account.Initialize_ClsMAccountGroup();
            return BL_Account.Account.ClsMAccountGroup.Check_Acc_MAccountGroup_IsMapped(Session, varAccountGroupID);
        }


        #endregion

        #region Acc_MGeneralLedgerAccount_AvailabilityRule

        [WebMethod]
        public int Acc_MGeneralLedgerAccount_AvailabilityRule_SaveDetailInformation
            (
                int varGeneralLedgerAccountID,
                DataSet SQL_MyDataSet_Detail_Information
            )
        {
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount_AvailabilityRule();
            return BL_Account.Account.ClsACC_MGeneralLedgerAccount_AvailabilityRule.SaveDetailInformation(Session, varGeneralLedgerAccountID, SQL_MyDataSet_Detail_Information);

        }

        [WebMethod]
        public DataSet Acc_MGeneralLedgerAccount_AvailabilityRule_Search_Detail_Information
            (
                int varGeneralLedgerAccountID,
                int varChartOfAccountID
                )
        {
            DataSet Sql_MyDataSet;
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount_AvailabilityRule();
            Sql_MyDataSet = BL_Account.Account.ClsACC_MGeneralLedgerAccount_AvailabilityRule.Search_Detail_Information(Session, varGeneralLedgerAccountID, varChartOfAccountID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public int Acc_MGeneralLedgerAccount_AvailabilityRule_Delete
            (
            int varGeneralLedgerAccountID

            )
        {
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount_AvailabilityRule();
            return BL_Account.Account.ClsACC_MGeneralLedgerAccount_AvailabilityRule.Delete(Session, varGeneralLedgerAccountID);
        }



        #endregion

        #region FI_Acc_MSupplierGroupAccountDefination

        [WebMethod]
        public int FI_Acc_MSupplierGroupAccountDefination_Insert
            (
                string varCode,
                string varDescription,
                int varNumberingsystemID,
                bool varOneTimeSupplier,
                bool varHasIndependentAccount,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                out string varSupplierAccountDefinationCode)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MSupplierGroupAccountDefination();
            return BL_Account.Account.ClsFI_ACC_MSupplierGroupAccountDefination.Insert(Session, varCode, varDescription, varNumberingsystemID, varOneTimeSupplier, varHasIndependentAccount, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, out varSupplierAccountDefinationCode);
        }

        [WebMethod]
        public int FI_Acc_MSupplierGroupAccountDefination_Update
            (
                int varSupplierAccountDefinationID,
                string varCode,
                string varDescription,
                int varNumberingsystemID,
                bool varOneTimeSupplier,
                bool varHasIndependentAccount,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MSupplierGroupAccountDefination();
            return BL_Account.Account.ClsFI_ACC_MSupplierGroupAccountDefination.Update(Session, varSupplierAccountDefinationID, varCode, varDescription, varNumberingsystemID, varOneTimeSupplier, varHasIndependentAccount, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int FI_Acc_MSupplierGroupAccountDefination_Delete
            (int varSupplierAccountDefinationID)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MSupplierGroupAccountDefination();
            return BL_Account.Account.ClsFI_ACC_MSupplierGroupAccountDefination.Delete(varSupplierAccountDefinationID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_Acc_MSupplierGroupAccountDefination_Search
        (
            string varCode,
            string varDescription,
            int varNumberingsystemID,
            bool varOneTimeSupplier,
            bool varShowAll,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter)
        {

            BL_Account.Account.Initialize_ClsFI_ACC_MSupplierGroupAccountDefination();
            return BL_Account.Account.ClsFI_ACC_MSupplierGroupAccountDefination.Search(Session, varCode, varDescription, varNumberingsystemID, varOneTimeSupplier, varShowAll, out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        public DataSet FI_Acc_MSupplierGroupAccountDefination_Search_Detail_Information
            (
                int varSupplierGroupAccount
            )
        {
            DataSet Sql_MyDataSet;
            BL_Account.Account.Initialize_ClsFI_ACC_MSupplierGroupAccountDefination();
            Sql_MyDataSet = BL_Account.Account.ClsFI_ACC_MSupplierGroupAccountDefination.Search_Detail_Information(Session, varSupplierGroupAccount);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public bool FI_Acc_MSupplierGroupAccountDefination_One_Time_Supplier
            (
               int varSupplierGroupAccount
            )
        {
            bool retValue;
            BL_Account.Account.Initialize_ClsFI_ACC_MSupplierGroupAccountDefination();
            retValue = BL_Account.Account.ClsFI_ACC_MSupplierGroupAccountDefination.One_Time_Supplier(varSupplierGroupAccount);
            return retValue;
        }

        [WebMethod]
        public bool FI_Acc_MSupplierGroupAccountDefination_IsMapped
            (
               int varSupplierAccountDefinationID
            )
        {
            bool retValue;
            BL_Account.Account.Initialize_ClsFI_ACC_MSupplierGroupAccountDefination();
            retValue = BL_Account.Account.ClsFI_ACC_MSupplierGroupAccountDefination.Check_For_FI_Acc_MSupplierGroupAccountDefination_IsMapped(varSupplierAccountDefinationID);
            return retValue;
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_MSupplierGroupAccountDefination_QuickSearch
            (
                int varSupplierAccountDefinationID,
                string varCodeDescription,
                bool varOneTimeSupplier,
                bool varShowAll,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MSupplierGroupAccountDefination();
            return BL_Account.Account.ClsFI_ACC_MSupplierGroupAccountDefination.QuickSearch(Session, varSupplierAccountDefinationID, varCodeDescription, varOneTimeSupplier, varShowAll, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        #endregion

        #region FI_Acc_MCustomerGroupAccountDefination

        [WebMethod]
        public int FI_Acc_MCustomerGroupAccountDefination_Insert
            (
                string varCode,
                string varDescription,
                int varNumberingsystemID,
                bool varOneTimeCustomer,
                bool varHasIndependentAccount,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                out string varCustomerAccountDefinationCode)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MCustomerGroupAccountDefination();
            return BL_Account.Account.ClsFI_ACC_MCustomerGroupAccountDefination.Insert(Session, varCode, varDescription, varNumberingsystemID, varOneTimeCustomer, varHasIndependentAccount, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, out varCustomerAccountDefinationCode);
        }

        [WebMethod]
        public int FI_Acc_MCustomerGroupAccountDefination_Update
            (
                int varCustomerAccountDefinationID,
                string varCode,
                string varDescription,
                int varNumberingsystemID,
                bool varOneTimeCustomer,
                bool varHasIndependentAccount,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MCustomerGroupAccountDefination();
            return BL_Account.Account.ClsFI_ACC_MCustomerGroupAccountDefination.Update(Session, varCustomerAccountDefinationID, varCode, varDescription, varNumberingsystemID, varOneTimeCustomer, varHasIndependentAccount, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int FI_Acc_MCustomerGroupAccountDefination_Delete
            (int varCustomerAccountDefinationID)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MCustomerGroupAccountDefination();
            return BL_Account.Account.ClsFI_ACC_MCustomerGroupAccountDefination.Delete(varCustomerAccountDefinationID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_Acc_MCustomerGroupAccountDefination_Search
        (
            string varCode,
            string varDescription,
            int varNumberingsystemID,
            bool varOneTimeCustomer,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter)
        {

            BL_Account.Account.Initialize_ClsFI_ACC_MCustomerGroupAccountDefination();
            return BL_Account.Account.ClsFI_ACC_MCustomerGroupAccountDefination.Search(Session, varCode, varDescription, varNumberingsystemID, varOneTimeCustomer, out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        public DataSet FI_Acc_MCustomerGroupAccountDefination_Search_Detail_Information
            (int varCustomerGroupAccount
            )
        {
            DataSet Sql_MyDataSet;
            BL_Account.Account.Initialize_ClsFI_ACC_MCustomerGroupAccountDefination();
            Sql_MyDataSet = BL_Account.Account.ClsFI_ACC_MCustomerGroupAccountDefination.Search_Detail_Information(Session, varCustomerGroupAccount);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public bool FI_Acc_MCustomerGroupAccountDefination_One_Time_Customer
            (
               int varCustomerGroupAccount
            )
        {
            bool retValue;
            BL_Account.Account.Initialize_ClsFI_ACC_MCustomerGroupAccountDefination();
            retValue = BL_Account.Account.ClsFI_ACC_MCustomerGroupAccountDefination.One_Time_Customer(varCustomerGroupAccount);
            return retValue;
        }

        [WebMethod]
        public bool FI_Acc_MCustomerGroupAccountDefination_IsMapped
            (
               int varCustomerAccountDefinationID
            )
        {
            bool retValue;
            BL_Account.Account.Initialize_ClsFI_ACC_MCustomerGroupAccountDefination();
            retValue = BL_Account.Account.ClsFI_ACC_MCustomerGroupAccountDefination.Check_For_FI_Acc_MCustomerGroupAccountDefination_IsMapped(varCustomerAccountDefinationID);
            return retValue;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_MCustomerGroupAccountDefination_QuickSearch
            (
                int varCustomerAccountDefinationID,
                string varCodeDescription,
                bool varOneTimeCustomer,
                bool varShowAll,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MCustomerGroupAccountDefination();
            return BL_Account.Account.ClsFI_ACC_MCustomerGroupAccountDefination.QuickSearch(Session, varCustomerAccountDefinationID, varCodeDescription, varOneTimeCustomer, varShowAll, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        #endregion

        #region EmployeeEarningAccountDefination

        [WebMethod]
        public int FI_ACC_MEmployeeEarningAccountDefination_Insert
            (
                string varCode,
                string varDescription,
                int varSalaryHeadID,
                bool varAdvancePayment,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_DetailInformation,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                out string varSupplierAccountDefinationCode)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MEmployeeEarningAccountDefination();
            return BL_Account.Account.ClsFI_ACC_MEmployeeEarningAccountDefination.Insert(Session, varCode, varDescription, varSalaryHeadID, varAdvancePayment, varAutomaticNumberingSystem, SQL_MyDataSet_DetailInformation, SQL_MyDataSet_LanguageSetting_Information, out varSupplierAccountDefinationCode);
        }

        [WebMethod]
        public int FI_ACC_MEmployeeEarningAccountDefination_Update
            (
                int varEmployeeEarningAccountDefinationID,
                string varCode,
                string varDescription,
                int varSalaryHeadID,
                bool varAdvancePayment,
                bool varAutomaticNumberingSystem,
                bool varUpdateRefDocData,
                DataSet SQL_MyDataSet_DetailInformation,
                DataSet SQL_MyDataSet_LanguageSetting_Information)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MEmployeeEarningAccountDefination();
            return BL_Account.Account.ClsFI_ACC_MEmployeeEarningAccountDefination.Update(Session, varEmployeeEarningAccountDefinationID, varCode, varDescription, varSalaryHeadID, varAdvancePayment, varAutomaticNumberingSystem, varUpdateRefDocData, SQL_MyDataSet_DetailInformation, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int FI_ACC_MEmployeeEarningAccountDefination_Delete
            (int varSupplierAccountDefinationID)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MEmployeeEarningAccountDefination();
            return BL_Account.Account.ClsFI_ACC_MEmployeeEarningAccountDefination.Delete(varSupplierAccountDefinationID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_MEmployeeEarningAccountDefination_Search
        (
                string varCode,
                string varDescription,
                int varSalaryHead,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter)
        {

            BL_Account.Account.Initialize_ClsFI_ACC_MEmployeeEarningAccountDefination();
            return BL_Account.Account.ClsFI_ACC_MEmployeeEarningAccountDefination.Search(Session, varCode, varDescription, varSalaryHead, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public DataSet FI_ACC_MEmployeeEarningAccountDefination_Search_Detail_Information
            (
               int varEmployeeEarningAccountDefinationID,
                int varEmployeeEarningAccountDefinationDetailID
            )
        {
            DataSet Sql_MyDataSet;
            BL_Account.Account.Initialize_ClsFI_ACC_MEmployeeEarningAccountDefination();
            Sql_MyDataSet = BL_Account.Account.ClsFI_ACC_MEmployeeEarningAccountDefination.Search_Detail_Information(Session, varEmployeeEarningAccountDefinationID, varEmployeeEarningAccountDefinationDetailID);
            return Sql_MyDataSet;
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_MEmployeeEarningAccountDefination_QuickSearch
            (
                int varEmployeeEarningAccountDefinationID,
                string varCodeDescription,
                bool varAdvancePayment,
                bool varShowAll,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MEmployeeEarningAccountDefination();
            return BL_Account.Account.ClsFI_ACC_MEmployeeEarningAccountDefination.QuickSearch(Session, varEmployeeEarningAccountDefinationID, varCodeDescription, varAdvancePayment, varShowAll, varSituationID, out returnDataSet, out returnDataAdapter);
        }
        [WebMethod]
        public byte FI_ACC_MEmployeeEarningAccountDefination_SavingValidations
            (
                int varSalaryHeadID,
               int varEmployeeEarningAccountDefinationID
            )
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MEmployeeEarningAccountDefination();

            if (BL_Account.Account.ClsFI_ACC_MEmployeeEarningAccountDefination.Check_HR_MsalaryHead_Employeeearning_exist(Session, varSalaryHeadID, varEmployeeEarningAccountDefinationID) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine;
            }
            return 0;
        }

        #endregion

        #region EmployeeDeductionAccountDefination

        [WebMethod]
        public int FI_ACC_MEmployeeDeductionAccountDefination_Insert
            (
                string varCode,
                string varDescription,
                int varSalaryHeadID,
                bool varAgainstAdvancePayment,
                int varEmployeeEarningAccountDefinationID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_DetailInformation,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                out string varSupplierAccountDefinationCode)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MEmployeedeductionAccountDefination();
            return BL_Account.Account.ClsFI_ACC_MEmployeedeductionAccountDefination.Insert(Session, varCode, varDescription, varSalaryHeadID, varAgainstAdvancePayment, varEmployeeEarningAccountDefinationID, varAutomaticNumberingSystem, SQL_MyDataSet_DetailInformation, SQL_MyDataSet_LanguageSetting_Information, out varSupplierAccountDefinationCode);
        }

        [WebMethod]
        public int FI_ACC_MEmployeeDeductionAccountDefination_Update
            (
                int varEmployeeDeductionAccountDefinationID,
                string varCode,
                string varDescription,
                int varSalaryHeadID,
                bool varAgainstAdvancePayment,
                int varEmployeeEarningAccountDefinationID,
                bool varAutomaticNumberingSystem,
                bool varUpdateRefDocData,
                DataSet SQL_MyDataSet_DetailInformation,
                DataSet SQL_MyDataSet_LanguageSetting_Information)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MEmployeedeductionAccountDefination();
            return BL_Account.Account.ClsFI_ACC_MEmployeedeductionAccountDefination.Update(Session, varEmployeeDeductionAccountDefinationID, varCode, varDescription, varSalaryHeadID, varAgainstAdvancePayment, varEmployeeEarningAccountDefinationID, varAutomaticNumberingSystem, varUpdateRefDocData, SQL_MyDataSet_DetailInformation, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int FI_ACC_MEmployeeDeductionAccountDefination_Delete
            (int varSupplierAccountDefinationID)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MEmployeedeductionAccountDefination();
            return BL_Account.Account.ClsFI_ACC_MEmployeedeductionAccountDefination.Delete(varSupplierAccountDefinationID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_MEmployeeDeductionAccountDefination_Search
        (
                int varEmployeeDeductionAccountDefinationID,
                string varCode,
                string varDescription,
                int varSalaryHeadID,
                int varEmployeeEarningAccountDefinationID,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter)
        {

            BL_Account.Account.Initialize_ClsFI_ACC_MEmployeedeductionAccountDefination();
            return BL_Account.Account.ClsFI_ACC_MEmployeedeductionAccountDefination.Search(Session, varEmployeeDeductionAccountDefinationID, varCode, varDescription, varSalaryHeadID, varEmployeeEarningAccountDefinationID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public DataSet FI_ACC_MEmployeeDeductionAccountDefination_Search_Detail_Information
            (
               int varEmployeeDeductionAccountDefinationID,
                int varEmployeeDeductionAccountDefinationDetailID
            )
        {
            DataSet Sql_MyDataSet;
            BL_Account.Account.Initialize_ClsFI_ACC_MEmployeedeductionAccountDefination();
            Sql_MyDataSet = BL_Account.Account.ClsFI_ACC_MEmployeedeductionAccountDefination.Search_Detail_Information(Session, varEmployeeDeductionAccountDefinationID, varEmployeeDeductionAccountDefinationDetailID);
            return Sql_MyDataSet;
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_MEmployeeDeductionAccountDefination_QuickSearch
            (
                int varEmployeeDeductionAccountDefinationID,
                string varCodeDescription,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MEmployeedeductionAccountDefination();
            return BL_Account.Account.ClsFI_ACC_MEmployeedeductionAccountDefination.QuickSearch(Session, varEmployeeDeductionAccountDefinationID, varCodeDescription, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public byte FI_ACC_MEmployeeDeductionAccountDefination_SavingValidations
            (
                int varSalaryHeadID,
               int varEmployeeDeductionAccountDefinationID
            )
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MEmployeedeductionAccountDefination();

            if (BL_Account.Account.ClsFI_ACC_MEmployeedeductionAccountDefination.Check_HR_MSalaryHead_EmployeeDeduction_exist(Session, varSalaryHeadID, varEmployeeDeductionAccountDefinationID) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine;
            }
            return 0;
        }
        #endregion

        #region FI_ACC_TBankReconciliation

        [WebMethod]
        public int FI_ACC_TBankReconciliation_Insert
            (int varOrganizationUnitID,
            byte varStatusID,
            int varNumberingsystemID,
            string varTransactionnumber,
            DateTime varTransactiondate,
            string varReferenceEntryNumber,
            DateTime varEntryDate,
            string varRemark,
            bool varAutomaticNumberingSystem,
            bool varIsAuthorize,
            out string varBankReconciliationTransactionNumber,
            DataSet SQL_MyDataSet_Detail_Information,
            DataSet SQL_MyDataSet_LanguageSetting_Information,
            string varDataBaseName,
            string varTableName,
            int varLoginUserID
           )
        {
            BL_Account.Account.Initialize_ClsFI_ACC_TBankReconciliation();
            return BL_Account.Account.ClsFI_ACC_TBankReconciliation.Insert(Session, varOrganizationUnitID, varStatusID, varNumberingsystemID, varTransactionnumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, varRemark, varAutomaticNumberingSystem, varIsAuthorize, out varBankReconciliationTransactionNumber, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, varDataBaseName, varTableName, varLoginUserID);
        }

        [WebMethod]
        public int FI_ACC_TBankReconciliation_Update
            (int varBankReconciliationID,
            int varReferenceID,
            string varTransactionnumber,
            DateTime varTransactiondate,
            string varReferenceEntryNumber,
            DateTime varEntryDate,
            string varRemark,
            bool varAutomaticNumberingSystem,
            bool varIsAuthorize,
            DataSet SQL_MyDataSet_Detail_Information,
            DataSet SQL_MyDataSet_LanguageSetting_Information,
            string varDataBaseName,
            string varTableName,
            int varLoginUserID)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_TBankReconciliation();
            return BL_Account.Account.ClsFI_ACC_TBankReconciliation.Update(Session, varBankReconciliationID, varReferenceID, varTransactionnumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, varRemark, varAutomaticNumberingSystem, varIsAuthorize, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, varDataBaseName, varTableName, varLoginUserID);
        }

        [WebMethod]
        public int FI_ACC_TBankReconciliation_Delete
            (int varBankReconciliationID, int varReferenceID)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_TBankReconciliation();
            return BL_Account.Account.ClsFI_ACC_TBankReconciliation.Delete(varBankReconciliationID, varReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_TBankReconciliation_Search
        (int varOrganizationUnitID,
        int varBankReconciliationID,
        int varCashReconciliationID,
        byte varStatusID,
        int varNumberingsystemID,
        string varTransactionnumber,
        DateTime varTransactiondate,
        string varReferenceEntryNumber,
        DateTime varEntryDate,
        string varRemark,
        out DataSet returnDataSet,
        out SqlDataAdapter returnDataAdapter)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_TBankReconciliation();
            return BL_Account.Account.ClsFI_ACC_TBankReconciliation.Search(Session, varOrganizationUnitID, varBankReconciliationID, varCashReconciliationID, varStatusID, varNumberingsystemID, varTransactionnumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, varRemark, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_TBankReconciliation_Search_Detail_Information
            (int varOrganizationUnitID,
            int varBankReconciliationDetailID,
            int varReferenceID,
            int varBankReconciliationID,
            int varCashReconciliationID,
            int varBankDetailID,
            int varCaseDetailID,
            byte varBankTypeID,
            byte varOptionID,
            int varCalendarID,
            DateTime varEffectiveFrom,
            DateTime varEffectiveTo,
            DateTime varTransactionDateFrom,
            DateTime varTransactionDateTo,
            bool varGetDetail,
            int varReceiptRoute,
            DataSet varDataSet,
            string varRefdocNumber,
            DateTime varRefdocdate,
            decimal varAmount,
            string varInstrumentNumber,
            DataTable BankReco,
            bool varFromAttach,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter
            )
        {
            BL_Account.Account.Initialize_ClsFI_ACC_TBankReconciliation();
            return BL_Account.Account.ClsFI_ACC_TBankReconciliation.Search_Detail_Information(Session, varOrganizationUnitID, varBankReconciliationDetailID, varReferenceID, varBankReconciliationID, varCashReconciliationID, varBankDetailID, varCaseDetailID, varBankTypeID, varOptionID, varCalendarID, varEffectiveFrom, varEffectiveTo, varGetDetail, varReceiptRoute, varTransactionDateFrom, varTransactionDateTo, varDataSet, varRefdocNumber, varRefdocdate, varAmount, varInstrumentNumber, BankReco, varFromAttach, out returnDataSet, out returnDataAdapter);
        }


        [WebMethod]
        public DataSet FI_ACC_TBankReconciliation_Search_Detail_Information_Excel
            (string varFileType,
               string varFilePath
            )
        {
            BL_Account.Account.Initialize_ClsFI_ACC_TBankReconciliation();
            return BL_Account.Account.ClsFI_ACC_TBankReconciliation.Search_Detail_Information_Excel(varFileType, varFilePath, Session);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_TBankReconciliation_QuickSearch
        (int varOrganizationUnitID,
        int varBankReconciliationID,
        byte varStatusID,
        string varTransactionnumber,
        byte varSituationID,
        out SqlDataAdapter returnDataAdapter,
        out DataSet Sql_MyDataSet)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_TBankReconciliation();
            return BL_Account.Account.ClsFI_ACC_TBankReconciliation.QuickSearch(Session, varOrganizationUnitID, varBankReconciliationID, varStatusID, varTransactionnumber, varSituationID, out returnDataAdapter, out Sql_MyDataSet);
        }

        public byte FI_ACC_TBankReconciliation_SavingValidations
           (
              int varOrganizationUnitID
           )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();

            if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_LO_morganizationunit_deactivate(varOrganizationUnitID) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven;
            }

            return 0;
        }

        [WebMethod]
        public string FI_ACC_TBankReconciliation_SavingValidationDetail
            (
                short varRefDocSoftwaresubcomponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                int varSituationID
            )
        {
            string retValue;

            BL_Account.Account.Initialize_ClsFI_ACC_TBankReconciliation();
            retValue = BL_Account.Account.ClsFI_ACC_TBankReconciliation.Check_FI_ACC_TBankReconciliation(varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, varSituationID);
            return retValue;
        }

        [WebMethod]
        public bool Check_FI_ACC_TBankReconciliation_Update
            (
                string varInvoiceNo
            )
        {
            bool retValue;

            BL_Account.Account.Initialize_ClsFI_ACC_TBankReconciliation();
            retValue = BL_Account.Account.ClsFI_ACC_TBankReconciliation.Check_FI_ACC_TBankReconciliation_Update(varInvoiceNo);
            return retValue;
        }


        [WebMethod]
        public DataSet FI_ACC_TBankReconciliation_Search_Detail_Update
          (
            string varInvoiceNo
          )
        {
            BL_Account.Account.Initialize_ClsFI_ACC_TBankReconciliation();
            return BL_Account.Account.ClsFI_ACC_TBankReconciliation.FI_ACC_TBankReconciliation_Search_Detail_Update(varInvoiceNo);
        }

        [WebMethod]
        public int FI_ACC_TBankReconciliation_Save_Detail_Update
         (
            System.Web.SessionState.HttpSessionState Session,
             DataSet varDataset,
             int varModifybyID
         )
        {
            BL_Account.Account.Initialize_ClsFI_ACC_TBankReconciliation();

            return BL_Account.Account.ClsFI_ACC_TBankReconciliation.FI_ACC_TBankReconciliation_Search_Detail_Save(Session, varDataset, varModifybyID);

        }



        #endregion



        #region RM_ACC_TCustomerDebitCreditNoteWOInvoice

        [WebMethod]
        public int RM_ACC_TCustomerDebitCreditNoteWOInvoice_Insert
            (
                int varNumberingsystemID,
                int varOrganizationUnitID,
                byte varStatusID,
                short varCustomerCreditDebitSoftwareSubComponentID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNo,
                DateTime varReferenceEntryDate,
                string varReversalTransactionNumber,
                DateTime varReversalTransactionDate,
                string varRemark,
                string varReversalRemark,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_CostCenterDetail_Information,
                out string varCustomerDebitCreditNoteWOInvNo,
                DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
                decimal varBaseAmount,
                decimal varTaxChargesAmount,
                decimal varDiscountAmount,
                decimal varNetAmount,
                decimal varAdjustmentAmount)
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TCustomerDebitCreditNoteWOInvoice();
            return BL_Account.Account.ClsRM_ACC_TCustomerDebitCreditNoteWOInvoice.Insert(Session, varNumberingsystemID, varOrganizationUnitID, varStatusID, varCustomerCreditDebitSoftwareSubComponentID, varTransactionNumber,
                                            varTransactionDate, varReferenceEntryNo, varReferenceEntryDate, varReversalTransactionNumber, varReversalTransactionDate, varRemark, varReversalRemark,
                                            varAutomaticNumberingSystem, varIsAuthorize, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_CostCenterDetail_Information,
                                            out varCustomerDebitCreditNoteWOInvNo, SQL_MyDataSet_InvoiceTCDDetail_Information, varBaseAmount, varTaxChargesAmount, varDiscountAmount, varNetAmount,
                 varAdjustmentAmount);
        }

        [WebMethod]
        public int RM_ACC_TCustomerDebitCreditNoteWOInvoice_Update
            (
                int varCustomerDebitCreditNoteWOInvID,
                int varReferenceID,
                int varNumberingsystemID,
                int varOrganizationUnitID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNo,
                DateTime varReferenceEntryDate,
                string varReversalTransactionNumber,
                DateTime varReversalTransactionDate,
                string varRemark,
                string varReversalRemark,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_CostCenterDetail_Information,
                DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
                decimal varBaseAmount,
                decimal varTaxChargesAmount,
                decimal varDiscountAmount,
                decimal varNetAmount,
                decimal varAdjustmentAmount,
                int varNoteType
            )
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TCustomerDebitCreditNoteWOInvoice();
            return BL_Account.Account.ClsRM_ACC_TCustomerDebitCreditNoteWOInvoice.Update(Session, varCustomerDebitCreditNoteWOInvID, varReferenceID, varNumberingsystemID, varOrganizationUnitID, varTransactionNumber,
                                        varTransactionDate, varReferenceEntryNo, varReferenceEntryDate, varReversalTransactionNumber, varReversalTransactionDate,
                                        varRemark, varReversalRemark, varAutomaticNumberingSystem, varIsAuthorize,
                                        SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_CostCenterDetail_Information, SQL_MyDataSet_InvoiceTCDDetail_Information, varBaseAmount, varTaxChargesAmount, varDiscountAmount, varNetAmount,
                 varAdjustmentAmount, varNoteType);
        }

        [WebMethod]
        public int RM_ACC_TCustomerDebitCreditNoteWOInvoice_Delete
            (int varJournalVoucherID, int varReferenceID)
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TCustomerDebitCreditNoteWOInvoice();
            return BL_Account.Account.ClsRM_ACC_TCustomerDebitCreditNoteWOInvoice.Delete(varJournalVoucherID, varReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful RM_ACC_TCustomerDebitCreditNoteWOInvoice_Search
        (
                int varCustomerDebitCreditNoteWOInvID,
                short varCustomerCreditDebitSoftwareSubComponentID,
                int varNumberingsystemID,
                int varOrganizationUnitID,
                byte varStatusID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNo,
                DateTime varReferenceEntryDate,
                string varReversalTransactionNumber,
                DateTime varReversalTransactionDate,
                string varRemark,
                string varReversalRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TCustomerDebitCreditNoteWOInvoice();
            return BL_Account.Account.ClsRM_ACC_TCustomerDebitCreditNoteWOInvoice.Search(Session, varCustomerDebitCreditNoteWOInvID, varCustomerCreditDebitSoftwareSubComponentID, varNumberingsystemID, varOrganizationUnitID, varStatusID,
                                        varTransactionNumber, varTransactionDate, varReferenceEntryNo, varReferenceEntryDate, varReversalTransactionNumber, varReversalTransactionDate, varRemark,
                                        varReversalRemark, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public DataSet RM_ACC_TCustomerDebitCreditNoteWOInvoice_Search_Detail_Information
            (
               int varOrganizationUnitID,
               int varCustomerDebitCreditNoteWOInvDetailID,
               int varReferenceID,
               int varCustomerDebitCreditNoteWOInvID
            )
        {
            DataSet Sql_MyDataSet;
            BL_Account.Account.Initialize_ClsRM_ACC_TCustomerDebitCreditNoteWOInvoice();
            Sql_MyDataSet = BL_Account.Account.ClsRM_ACC_TCustomerDebitCreditNoteWOInvoice.Search_Detail_Information(Session, varOrganizationUnitID, varCustomerDebitCreditNoteWOInvDetailID,
                                    varReferenceID, varCustomerDebitCreditNoteWOInvID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful RM_ACC_TCustomerDebitCreditNoteWOInvoice_QuickSearch
        (
                int varCompanyID,
                int varOrganizationUnitID,
                int varCustomerDebitCreditNoteWOInvID,
                byte varStatusID,
                short varCustomerCreditDebitSoftwareSubComponentID,
                string varTransactionnumber,
                int varCustomerID,
                byte varSituationID,
                out SqlDataAdapter returnDataAdapter,
                out DataSet returnDataSet)
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TCustomerDebitCreditNoteWOInvoice();
            return BL_Account.Account.ClsRM_ACC_TCustomerDebitCreditNoteWOInvoice.QuickSearch(Session, varCompanyID, varOrganizationUnitID, varCustomerDebitCreditNoteWOInvID, varStatusID,
                                                    varCustomerCreditDebitSoftwareSubComponentID, varTransactionnumber, varCustomerID, varSituationID, out returnDataAdapter, out returnDataSet);
        }

        [WebMethod]
        public byte RM_ACC_TCustomerDebitCreditNoteWOInvoice_SavingValidations
            (
                int varOrganizationUnitID
            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();

            if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_LO_morganizationunit_deactivate(varOrganizationUnitID) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen;
            }

            return 0;
        }

        [WebMethod]
        public string Check_RM_acc_tcustomerdebitcreditnotewoinv
            (
            int varCustomerDebitCreditNoteWOInvID,
            int varReferenceID,
            byte varSituationID
            )
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TCustomerDebitCreditNoteWOInvoice();

            return BL_Account.Account.ClsRM_ACC_TCustomerDebitCreditNoteWOInvoice.Check_RM_acc_tcustomerdebitcreditnotewoinv(varCustomerDebitCreditNoteWOInvID, varReferenceID, varSituationID);
        }

        public byte RM_ACC_TCustomerDebitCreditNoteWOInvoice_SavingValidationsDetail
                    (
                        byte varOneTimeRegularID,
                        int varCustomerID,
                        DateTime varTransactionDate,
                        int varReferenceID,
                        int varGeneralLedgerAccountID,
                        int varCompanyID,
                        int varPurposeTypeID,
                        int varCustomerNoteTypeID,
                        byte varCurrencyID,
                        int varPageOrganizationUnitID
                    )
        {
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();

            if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_ACC_MGeneralLedgerAccount_deactivate(varCompanyID, varGeneralLedgerAccountID) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen;
            }

            if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MCustomerGroupAccountDefination, varCustomerID, varReferenceID, 0, 0, 0, 0, varCurrencyID, varOneTimeRegularID, varTransactionDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Customer_Receivable_Account, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo;
            }

            //newlyadded
            if (varPurposeTypeID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MUserDefinedType.Check_UserDefineType_Deactivate((short)BL_Common.Common.Enum_SoftwareSubComponent.CustomerDebitCreditNote_Purpose, varPurposeTypeID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree;
                }
            }
            //newlyadded
            if (varCustomerNoteTypeID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MUserDefinedType.Check_UserDefineType_Deactivate((short)BL_Common.Common.Enum_SoftwareSubComponent.CustomerDebitCreditNote_CustomerNoteType, varCustomerNoteTypeID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFour;
                }
            }


            return 0;
        }

        #endregion


        #region PM_ACC_TSupplierDebitCreditNoteWOInvoice

        [WebMethod]
        public int PM_ACC_TSupplierDebitCreditNoteWOInvoice_Insert
            (
                int varNumberingsystemID,
                int varOrganizationUnitID,
                byte varStatusID,
                short varSupplierCreditDebitSoftwareSubComponentID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNo,
                DateTime varReferenceEntryDate,
                string varReversalTransactionNumber,
                DateTime varReversalTransactionDate,
                string varRemark,
                string varReversalRemark,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                int varPurchaseCategoryID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_CostCenterDetail_Information,
                out string varSupplierDebitCreditNoteWOInvNo,
                DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
                decimal varBaseAmount,
                decimal varTaxChargesAmount,
                decimal varDiscountAmount,
                decimal varNetAmount,
                decimal varAdjustmentAmount)
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TSupplierDebitCreditNoteWOInvoice();
            return BL_Account.Account.ClsPM_ACC_TSupplierDebitCreditNoteWOInvoice.Insert(Session, varNumberingsystemID, varOrganizationUnitID, varStatusID, varSupplierCreditDebitSoftwareSubComponentID, varTransactionNumber,
                                            varTransactionDate, varReferenceEntryNo, varReferenceEntryDate, varReversalTransactionNumber, varReversalTransactionDate, varRemark, varReversalRemark,
                                            varAutomaticNumberingSystem, varIsAuthorize, varPurchaseCategoryID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_CostCenterDetail_Information,
                                            out varSupplierDebitCreditNoteWOInvNo, SQL_MyDataSet_InvoiceTCDDetail_Information, varBaseAmount, varTaxChargesAmount, varDiscountAmount, varNetAmount, varAdjustmentAmount);
        }

        [WebMethod]
        public int PM_ACC_TSupplierDebitCreditNoteWOInvoice_Update
            (
                int varSupplierDebitCreditNoteWOInvID,
                int varReferenceID,
                int varNumberingsystemID,
                int varOrganizationUnitID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNo,
                DateTime varReferenceEntryDate,
                string varReversalTransactionNumber,
                DateTime varReversalTransactionDate,
                string varRemark,
                string varReversalRemark,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                int varPurchaseCategoryID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_CostCenterDetail_Information,
                DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
                decimal varBaseAmount,
                decimal varTaxChargesAmount,
                decimal varDiscountAmount,
                decimal varNetAmount,
                decimal varAdjustmentAmount
            )
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TSupplierDebitCreditNoteWOInvoice();
            return BL_Account.Account.ClsPM_ACC_TSupplierDebitCreditNoteWOInvoice.Update(Session, varSupplierDebitCreditNoteWOInvID, varReferenceID, varNumberingsystemID, varOrganizationUnitID, varTransactionNumber,
                                        varTransactionDate, varReferenceEntryNo, varReferenceEntryDate, varReversalTransactionNumber, varReversalTransactionDate,
                                        varRemark, varReversalRemark, varAutomaticNumberingSystem, varIsAuthorize, varPurchaseCategoryID,
                                        SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_CostCenterDetail_Information, SQL_MyDataSet_InvoiceTCDDetail_Information, varBaseAmount,
                 varTaxChargesAmount,
                 varDiscountAmount,
                 varNetAmount,
                 varAdjustmentAmount);


        }

        [WebMethod]
        public int PM_ACC_TSupplierDebitCreditNoteWOInvoice_Delete
            (int varJournalVoucherID, int varReferenceID)
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TSupplierDebitCreditNoteWOInvoice();
            return BL_Account.Account.ClsPM_ACC_TSupplierDebitCreditNoteWOInvoice.Delete(varJournalVoucherID, varReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PM_ACC_TSupplierDebitCreditNoteWOInvoice_Search
        (
                int varSupplierDebitCreditNoteWOInvID,
                short varSupplierCreditDebitSoftwareSubComponentID,
                int varNumberingsystemID,
                int varOrganizationUnitID,
                byte varStatusID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNo,
                DateTime varReferenceEntryDate,
                string varReversalTransactionNumber,
                DateTime varReversalTransactionDate,
                string varRemark,
                string varReversalRemark,
                int varNoteType,
                int varPurchaseCategoryID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TSupplierDebitCreditNoteWOInvoice();
            return BL_Account.Account.ClsPM_ACC_TSupplierDebitCreditNoteWOInvoice.Search(Session, varSupplierDebitCreditNoteWOInvID, varSupplierCreditDebitSoftwareSubComponentID, varNumberingsystemID, varOrganizationUnitID, varStatusID,
                                        varTransactionNumber, varTransactionDate, varReferenceEntryNo, varReferenceEntryDate, varReversalTransactionNumber, varReversalTransactionDate, varRemark,
                                        varReversalRemark, varNoteType, varPurchaseCategoryID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public DataSet PM_ACC_TSupplierDebitCreditNoteWOInvoice_Search_Detail_Information
            (
               int varOrganizationUnitID,
               int varSupplierDebitCreditNoteWOInvDetailID,
               int varReferenceID,
               int varSupplierDebitCreditNoteWOInvID
            )
        {
            DataSet Sql_MyDataSet;
            BL_Account.Account.Initialize_ClsPM_ACC_TSupplierDebitCreditNoteWOInvoice();
            Sql_MyDataSet = BL_Account.Account.ClsPM_ACC_TSupplierDebitCreditNoteWOInvoice.Search_Detail_Information(Session, varOrganizationUnitID, varSupplierDebitCreditNoteWOInvDetailID,
                                    varReferenceID, varSupplierDebitCreditNoteWOInvID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PM_ACC_TSupplierDebitCreditNoteWOInvoice_QuickSearch
        (
                int varCompanyID,
                int varOrganizationUnitID,
                int varSupplierDebitCreditNoteWOInvID,
                byte varStatusID,
                short varSupplierCreditDebitSoftwareSubComponentID,
                string varTransactionnumber,
                byte varSituationID,
                out SqlDataAdapter returnDataAdapter,
                out DataSet returnDataSet)
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TSupplierDebitCreditNoteWOInvoice();
            return BL_Account.Account.ClsPM_ACC_TSupplierDebitCreditNoteWOInvoice.QuickSearch(Session, varCompanyID, varOrganizationUnitID, varSupplierDebitCreditNoteWOInvID, varStatusID,
                                                    varSupplierCreditDebitSoftwareSubComponentID, varTransactionnumber, varSituationID, out returnDataAdapter, out returnDataSet);
        }

        [WebMethod]
        public byte PM_ACC_TSupplierDebitCreditNoteWOInvoice_SavingValidations
            (
                int varOrganizationUnitID
            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();

            if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_LO_morganizationunit_deactivate(varOrganizationUnitID) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen;
            }

            return 0;

        }

        [WebMethod]
        public string Check_PM_acc_tsupplierdebitcreditnotewoinv
            (
            int varSupplierDebitCreditNoteWOInvID,
            int varReferenceID,
            byte varSituationID
            )
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TSupplierDebitCreditNoteWOInvoice();

            return BL_Account.Account.ClsPM_ACC_TSupplierDebitCreditNoteWOInvoice.Check_PM_acc_tsupplierdebitcreditnotewoinv(varSupplierDebitCreditNoteWOInvID, varReferenceID, varSituationID);
        }





        public byte PM_ACC_TSupplierDebitCreditNoteWOInvoice_SavingValidationsDetail
                    (
                        byte varOneTimeRegularID,
                        int varSupplierID,
                        DateTime varTransactionDate,
                        int varReferenceID,
                        int varGeneralLedgerAccountID,
                        int varCompanyID,
                        int varPurposeTypeID,
                        int varSupplierNoteTypeID,
                        byte varCurrencyID,
                        int varPageOrganizationUnitID
                    )
        {
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();

            if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_ACC_MGeneralLedgerAccount_deactivate(varCompanyID, varGeneralLedgerAccountID) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen;
            }

            //if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MSupplierGroupAccountDefination, varSupplierID, varReferenceID, 0, 0, 0, 0, varCurrencyID, varOneTimeRegularID, varTransactionDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Supplier_Receivable_Account, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
            //{
            //    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo;
            //}

            if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MSupplierGroupAccountDefination), varSupplierID, varReferenceID, 0, 0, 0, 0, varCurrencyID, varOneTimeRegularID, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Supplier_Payable_Account), 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo;
            }

            //newlyadded
            if (varPurposeTypeID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MUserDefinedType.Check_UserDefineType_Deactivate((short)BL_Common.Common.Enum_SoftwareSubComponent.SupplierDebitCreditNote_Purpose, varPurposeTypeID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree;
                }
            }
            //newlyadded
            if (varSupplierNoteTypeID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MUserDefinedType.Check_UserDefineType_Deactivate((short)BL_Common.Common.Enum_SoftwareSubComponent.SupplierDebitCreditNote_SupplierNoteType, varSupplierNoteTypeID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFour;
                }
            }


            return 0;
        }

        #endregion

        #region FI_ACC_TJournalVouchers

        [WebMethod]
        public int FI_ACC_TJournalVouchers_Insert
            (
                int varNumberingsystemID,
                int varOrganizationUnitID,
                byte varStatusID,
                string varVoucherNo,
                DateTime varJournalVoucherDate,
                string varReferenceEntryNo,
                DateTime varReferenceEntryDate,
                string varReversalTransactionNumber,
                DateTime varReversalTransactionDate,
                string varRemark,
                string varReversalRemark,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_CostCenterDetail_Information,
                out string varJournalVoucherNo)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_TJournalVouchers();
            return BL_Account.Account.ClsFI_ACC_TJournalVouchers.Insert(Session, varNumberingsystemID, varOrganizationUnitID, varStatusID, varVoucherNo, varJournalVoucherDate,
            varReferenceEntryNo, varReferenceEntryDate, varReversalTransactionNumber, varReversalTransactionDate, varRemark, varReversalRemark,
            varAutomaticNumberingSystem, varIsAuthorize, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_CostCenterDetail_Information, out varJournalVoucherNo);
        }

        [WebMethod]
        public int FI_ACC_TJournalVouchers_Update
            (
                int varJournalVoucherID,
                int varReferenceID,
                int varNumberingsystemID,
                int varOrganizationUnitID,
                string varJournalVoucherNo,
                DateTime varJournalVoucherDate,
                string varReferenceEntryNo,
                DateTime varReferenceEntryDate,
                string varReversalTransactionNumber,
                DateTime varReversalTransactionDate,
                string varRemark,
                string varReversalRemark,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_CostCenterDetail_Information)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_TJournalVouchers();
            return BL_Account.Account.ClsFI_ACC_TJournalVouchers.Update(Session, varJournalVoucherID, varReferenceID, varNumberingsystemID, varOrganizationUnitID,
            varJournalVoucherNo, varJournalVoucherDate, varReferenceEntryNo, varReferenceEntryDate, varReversalTransactionNumber, varReversalTransactionDate,
            varRemark, varReversalRemark, varAutomaticNumberingSystem, varIsAuthorize, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_CostCenterDetail_Information);
        }

        [WebMethod]
        public int FI_ACC_TJournalVouchers_Delete
            (int varJournalVoucherID, int varReferenceID)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_TJournalVouchers();
            return BL_Account.Account.ClsFI_ACC_TJournalVouchers.Delete(varJournalVoucherID, varReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_TJournalVouchers_Search
        (

            int varJournalVoucherID,
            int varNumberingsystemID,
            int varOrganizationUnitID,
            byte varStatusID,
            string varJournalVoucherNo,
            DateTime varJournalVoucherDate,
            string varReferenceEntryNo,
            DateTime varReferenceEntryDate,
            string varReversalTransactionNumber,
            DateTime varReversalTransactionDate,
            string varRemark,
            string varReversalRemark,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_TJournalVouchers();
            return BL_Account.Account.ClsFI_ACC_TJournalVouchers.Search(Session, varJournalVoucherID, varNumberingsystemID, varOrganizationUnitID, varStatusID,
            varJournalVoucherNo, varJournalVoucherDate, varReferenceEntryNo, varReferenceEntryDate, varReversalTransactionNumber,
            varReversalTransactionDate, varRemark, varReversalRemark, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public DataSet FI_ACC_TJournalVouchers_Search_Detail_Information
            (
                int varOrganizationUnitID,
                int varJournalVoucherDetailID,
                int varReferenceID,
                int varJournalVoucherID
            )
        {
            DataSet Sql_MyDataSet;
            BL_Account.Account.Initialize_ClsFI_ACC_TJournalVouchers();
            Sql_MyDataSet = BL_Account.Account.ClsFI_ACC_TJournalVouchers.Search_Detail_Information(Session, varOrganizationUnitID, varJournalVoucherDetailID, varReferenceID, varJournalVoucherID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_TJournalVouchers_QuickSearch
        (
                int varCompanyID,
                int varOrganizationUnitID,
                int varJournalVoucherID,
                byte varStatusID,
                string varTransactionnumber,
                short varRefDocSoftwaresubcomponentID,
                byte varSituationID,
                out SqlDataAdapter returnDataAdapter,
                out DataSet Sql_MyDataSet)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_TJournalVouchers();
            return BL_Account.Account.ClsFI_ACC_TJournalVouchers.QuickSearch(Session, varCompanyID, varOrganizationUnitID, varJournalVoucherID, varStatusID, varTransactionnumber, varRefDocSoftwaresubcomponentID, varSituationID, out returnDataAdapter, out Sql_MyDataSet);
        }

        [WebMethod]
        public byte FI_ACC_TJournalVoucher_SavingValidations
            (
                int varOrganizationUnitID
            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();

            if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_LO_morganizationunit_deactivate(varOrganizationUnitID) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen;
            }
            return 0;
        }

        [WebMethod]
        public bool FI_ACC_TJournalVoucher_Check_BankCash
            (
                int varGeneralLedgerAccountID,
                byte varBankCashID,
                byte varSituationID
            )
        {
            BL_Account.Account.Initialize_ClsFI_ACC_TJournalVouchers();
            return BL_Account.Account.ClsFI_ACC_TJournalVouchers.Check_GL_Is_Bank_Cash(Session, varGeneralLedgerAccountID, varBankCashID, varSituationID);
        }
        //[WebMethod]
        //public byte Check_FI_ACC_TJournalVoucher
        //    (
        //    int varGeneralLedgerAccountID,
        //    byte varSituationID
        //    )
        //{
        //    BL_Account.Account.Initialize_ClsFI_ACC_TJournalVouchers();

        //    if (BL_Account.Account.ClsFI_ACC_TJournalVouchers.Check_FI_ACC_TJournalVoucher(Session, varGeneralLedgerAccountID, varSituationID) == false)
        //    {
        //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen;
        //    }
        //    return 0;
        //}

        //public byte FI_ACC_TJournalVoucher_SavingValidations_Detail
        //            (
        //                int varGeneralLedgerAccountID,
        //                int varCompanyID,
        //                DateTime varVoucherDate,
        //                byte varCurrencyID,
        //                decimal varExchangeRate
        //            )
        //{
        //    int varError_Number = 0;
        //    decimal ActualExchangeRate, varToleranceLimit, varTolerancePercentage;

        //    BL_Account.Account.Initialize_ClsFI_ACC_MExchangeRate();
        //    BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();

        //    if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_ACC_MGeneralLedgerAccount_deactivate(varCompanyID, varGeneralLedgerAccountID) == true)
        //    {
        //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen;
        //    }

        //    varError_Number = BL_Account.Account.ClsFI_ACC_MExchangeRate.Get_ExchangeRateDetail(Session, varVoucherDate, varCurrencyID, out ActualExchangeRate, out varTolerancePercentage, out varToleranceLimit);

        //    if ((varToleranceLimit != 0) || (varTolerancePercentage != 0))
        //    {
        //        if (varToleranceLimit != 0)
        //        {
        //            if ((Convert.ToDecimal(varExchangeRate) > (ActualExchangeRate + varToleranceLimit)) || (Convert.ToDecimal(varExchangeRate) < (ActualExchangeRate - varToleranceLimit)))
        //            {
        //                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven;
        //            }
        //        }
        //        else
        //        {
        //            if ((Convert.ToDecimal(varExchangeRate) > (((ActualExchangeRate / 100) * varTolerancePercentage) + ActualExchangeRate)) || (Convert.ToDecimal(varExchangeRate) < ((ActualExchangeRate - (ActualExchangeRate / 100) * varTolerancePercentage))))
        //            {
        //                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven;
        //            }
        //        }
        //    }
        //    return 0;
        //}

        #endregion



        #region FI_ACC_TCrossCompanyAdjustment

        [WebMethod]
        public int FI_ACC_TCrossCompanyAdjustment_Insert
            (
                int varOrganizationUnitID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varGeneralLedgerAccountID,
                byte varCurrencyID,
                decimal varExchangeRate,
                decimal varAmount,
                string varReversalTransactionNumber,
                DateTime varReversalTransactionDate,
                string varRemark,
                string varReversalRemark,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                byte varCreditDebitID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                out string varCrossCompanyAdjustmentNo)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_TCrossCompanyAdjustment();
            return BL_Account.Account.ClsFI_ACC_TCrossCompanyAdjustment.Insert(Session, varOrganizationUnitID, varStatusID, varNumberingsystemID, varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varGeneralLedgerAccountID, varCurrencyID, varExchangeRate, varAmount, varReversalTransactionNumber, varReversalTransactionDate, varRemark, varReversalRemark, varAutomaticNumberingSystem, varIsAuthorize, varCreditDebitID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, out varCrossCompanyAdjustmentNo);
        }

        [WebMethod]
        public int FI_ACC_TCrossCompanyAdjustment_Update
            (
                int varCrossCompanyAdjustmentID,
                int varReferenceID,
                int varNumberingsystemID,
                string varCrossCompanyAdjustmentNo,
                DateTime varCrossCompanyAdjustmentDate,
                string varReferenceEntryNumber,
                DateTime varReferenceEntryDate,
                int varGeneralLedgerAccountID,
                byte varCurrencyID,
                decimal varExchangeRate,
                decimal varAmount,
                string varReversalTransactionNumber,
                DateTime varReversalTransactionDate,
                string varRemark,
                string varReversalRemark,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                byte varCreditDebitID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_TCrossCompanyAdjustment();
            return BL_Account.Account.ClsFI_ACC_TCrossCompanyAdjustment.Update(Session, varCrossCompanyAdjustmentID, varReferenceID, varNumberingsystemID, varCrossCompanyAdjustmentNo, varCrossCompanyAdjustmentDate, varReferenceEntryNumber, varReferenceEntryDate, varGeneralLedgerAccountID, varCurrencyID, varExchangeRate, varAmount, varReversalTransactionNumber, varReversalTransactionDate, varRemark, varReversalRemark, varAutomaticNumberingSystem, varIsAuthorize, varCreditDebitID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int FI_ACC_TCrossCompanyAdjustments_Delete
            (int varCrossCompanyAdjustmentID, int varReferenceID)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_TCrossCompanyAdjustment();
            return BL_Account.Account.ClsFI_ACC_TCrossCompanyAdjustment.Delete(varCrossCompanyAdjustmentID, varReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_TCrossCompanyAdjustment_Search
        (
                int varOrganizationUnitID,
                int varCrossCompanyAdjustmentID,
                byte varStatusID,
                int varNumberingsystemID,
                string varCrossCompanyAdjustmentNo,
                DateTime varCrossCompanyAdjustmentDate,
                string varReferenceEntryNumber,
                DateTime varReferenceEntryDate,
                byte varCurrencyID,
                byte varDebitCreditID,
                int varGeneralLedgerAccountID,
                string varReversalTransactionNumber,
                DateTime varReversalTransactionDate,
                string varRemark,
                string varReversalRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_TCrossCompanyAdjustment();
            return BL_Account.Account.ClsFI_ACC_TCrossCompanyAdjustment.Search(Session, varOrganizationUnitID, varCrossCompanyAdjustmentID, varStatusID, varNumberingsystemID, varCrossCompanyAdjustmentNo, varCrossCompanyAdjustmentDate, varReferenceEntryNumber, varReferenceEntryDate, varCurrencyID, varDebitCreditID, varGeneralLedgerAccountID, varReversalTransactionNumber, varReversalTransactionDate, varRemark, varReversalRemark, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public DataSet FI_ACC_TCrossCompanyAdjustment_Search_Detail_Information
            (
               int varOrganizationUnitID,
               int varCrossCompanyAdjustmentDetailID,
               int varReferenceID,
               int varCrossCompanyAdjustmentID
            )
        {
            DataSet Sql_MyDataSet;
            BL_Account.Account.Initialize_ClsFI_ACC_TCrossCompanyAdjustment();
            Sql_MyDataSet = BL_Account.Account.ClsFI_ACC_TCrossCompanyAdjustment.Search_Detail_Information(Session, varOrganizationUnitID, varCrossCompanyAdjustmentDetailID, varReferenceID, varCrossCompanyAdjustmentID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_TCrossCompanyAdjustment_QuickSearch
        (
                int varCompanyID,
                int varOrganizationUnitID,
                int varCrossCompanyAdjustmentID,
                byte varStatusID,
                string varTransactionnumber,
                short varRefDocSoftwaresubcomponentID,
                byte varSituationID,
                out SqlDataAdapter returnDataAdapter,
                out DataSet returnDataSet)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_TCrossCompanyAdjustment();
            return BL_Account.Account.ClsFI_ACC_TCrossCompanyAdjustment.QuickSearch(Session, varCompanyID, varOrganizationUnitID, varCrossCompanyAdjustmentID, varStatusID, varTransactionnumber, varRefDocSoftwaresubcomponentID, varSituationID, out returnDataAdapter, out returnDataSet);
        }

        [WebMethod]
        public byte FI_ACC_TCrossCompanyAdjustment_SavingValidations
            (
                int varOrganizationUnitID,
                int varGeneralLedgerID,
                int varReferenceID,
                byte varCurrencyID,
                DateTime varTransactionDate,
                int varPageOrganizationUnitID

            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_LO_morganizationunit_deactivate(varOrganizationUnitID) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit;
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company]["Description"].ToString());

            }
            if (varGeneralLedgerID != 0)
            {
                BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();
                byte return_val = BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, Convert.ToInt32(varGeneralLedgerID), 0, 0, varReferenceID, objLogin_Information.LoginFinancialYearID, objLogin_Information.LoginCompanyID, 0, varOrganizationUnitID, Convert.ToByte(varCurrencyID), 0, varTransactionDate, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Four), varPageOrganizationUnitID);
                switch (return_val)
                {
                    case (byte)BL_Common.Common.Enum_SituationID.Two:
                        {
                            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Account_InvalidUserRights;
                        }
                    case (byte)BL_Common.Common.Enum_SituationID.Three:
                        {
                            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Account_NotAllowed_ForSelectedCurrency;
                        }
                }
                BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();
                return_val = BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, Convert.ToInt32(varGeneralLedgerID), 0, 0, varReferenceID, objLogin_Information.LoginFinancialYearID, objLogin_Information.LoginCompanyID, 0, varOrganizationUnitID, Convert.ToByte(varCurrencyID), 0, varTransactionDate, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Five), varPageOrganizationUnitID);
                switch (return_val)
                {
                    case (byte)BL_Common.Common.Enum_SituationID.Four:
                        {
                            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_General_Ledger_Account;
                        }
                }

            }
            return 0;
        }


        #endregion


        #region FI_ACC_TRecurringVoucherTemplate

        [WebMethod]
        public int FI_ACC_TRecurringVoucherTemplate_Insert
            (
                int varNumberingsystemID,
                int varOrganizationUnitID,
                string varTemplateNo,
                string varTemplateDescription,
                byte varDurationID,
                int varRecuVoucNumberingsystemID,
                DateTime varEffectiveFrom,
                DateTime varEffectiveTo,
                string varRemark,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                out string varTemplateCode)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_TRecurringVoucherTemplate();
            return BL_Account.Account.ClsFI_ACC_TRecurringVoucherTemplate.Insert(Session, varNumberingsystemID, varOrganizationUnitID, varTemplateNo, varTemplateDescription, varDurationID, varRecuVoucNumberingsystemID,
            varEffectiveFrom, varEffectiveTo, varRemark, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, out varTemplateCode);
        }

        [WebMethod]
        public int FI_ACC_TRecurringVoucherTemplate_Update
           (
            int varRecurringVoucherID,
            int varReferenceID,
            string varTemplateNo,
            string varTemplateDescription,
            byte varDurationID,
            int varRecuVoucNumberingsystemID,
            DateTime varEffectiveFrom,
            DateTime varEffectiveTo,
            string varRemark,
            bool varAutomaticNumberingSystem,
            DataSet SQL_MyDataSet_Detail_Information,
            DataSet SQL_MyDataSet_LanguageSetting_Information
            )
        {
            BL_Account.Account.Initialize_ClsFI_ACC_TRecurringVoucherTemplate();
            return BL_Account.Account.ClsFI_ACC_TRecurringVoucherTemplate.Update(Session, varRecurringVoucherID, varReferenceID, varTemplateNo, varTemplateDescription, varDurationID, varRecuVoucNumberingsystemID, varEffectiveFrom, varEffectiveTo, varRemark, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int FI_ACC_TRecurringVoucherTemplate_Delete
            (int varRecurringVoucherID, int varReferenceID)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_TRecurringVoucherTemplate();
            return BL_Account.Account.ClsFI_ACC_TRecurringVoucherTemplate.Delete(varRecurringVoucherID, varReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_TRecurringVoucherTemplate_Search
        (
                int varRecurringVoucherID,
                int varNumberingsystemID,
                int varOrganizationUnitID,
                string varTemplateNo,
                string varTemplateDescription,
                byte varDurationID,
                int varRecuVoucNumberingsystemID,
                DateTime varEffectiveFrom,
                DateTime varEffectiveTo,
                string varRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_TRecurringVoucherTemplate();
            return BL_Account.Account.ClsFI_ACC_TRecurringVoucherTemplate.Search(Session, varRecurringVoucherID, varNumberingsystemID, varOrganizationUnitID,
            varTemplateNo, varTemplateDescription, varDurationID, varRecuVoucNumberingsystemID, varEffectiveFrom,
            varEffectiveTo, varRemark, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public DataSet FI_ACC_TRecurringVoucherTemplate_Search_Detail_Information
            (
                int varRecurringVoucherDetailID,
                int varReferenceID,
                int varRecurringVoucherID
            )
        {
            DataSet Sql_MyDataSet;
            BL_Account.Account.Initialize_ClsFI_ACC_TRecurringVoucherTemplate();
            Sql_MyDataSet = BL_Account.Account.ClsFI_ACC_TRecurringVoucherTemplate.Search_Detail_Information(Session, varRecurringVoucherDetailID, varReferenceID, varRecurringVoucherID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful TRecurringVoucherTemplate_QuickSearch
        (
                int varCompanyID,
                int varOrganizationUnitID,
                int varRecurringVoucherID,
                string varTransactionnumber,
                short varRefDocSoftwaresubcomponentID,
                byte varSituationID,
                out SqlDataAdapter returnDataAdapter,
                out DataSet Sql_MyDataSet)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_TRecurringVoucherTemplate();
            return BL_Account.Account.ClsFI_ACC_TRecurringVoucherTemplate.QuickSearch(Session, varCompanyID, varOrganizationUnitID, varRecurringVoucherID, varTransactionnumber, varRefDocSoftwaresubcomponentID, varSituationID, out returnDataAdapter, out Sql_MyDataSet);
        }

        [WebMethod]
        public byte FI_ACC_TRecurringVoucherTemplate_SavingValidations
            (
                int varOrganizationUnitID
            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();

            if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_LO_morganizationunit_deactivate(varOrganizationUnitID) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen;
            }
            return 0;
        }

        public byte FI_ACC_TRecurringVoucherTemplate_SavingValidations_Detail
            (
                        int varGeneralLedgerAccountID,
                        int varCompanyID,
                        DateTime varVoucherDate,
                        byte varCurrencyID,
                        decimal varExchangeRate
            )
        {
            int varError_Number = 0;
            decimal ActualExchangeRate, varToleranceLimit, varTolerancePercentage;
            BL_Account.Account.Initialize_ClsFI_ACC_MExchangeRate();
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();

            if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_ACC_MGeneralLedgerAccount_deactivate(varCompanyID, varGeneralLedgerAccountID) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen;
            }

            varError_Number = BL_Account.Account.ClsFI_ACC_MExchangeRate.Get_ExchangeRateDetail(Session, varVoucherDate, varCurrencyID, out ActualExchangeRate, out varTolerancePercentage, out varToleranceLimit);

            if ((varToleranceLimit != 0) || (varTolerancePercentage != 0))
            {
                if (varToleranceLimit != 0)
                {
                    if ((Convert.ToDecimal(varExchangeRate) > (ActualExchangeRate + varToleranceLimit)) || (Convert.ToDecimal(varExchangeRate) < (ActualExchangeRate - varToleranceLimit)))
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen;
                    }
                }
                else
                {
                    if ((Convert.ToDecimal(varExchangeRate) > (((ActualExchangeRate / 100) * varTolerancePercentage) + ActualExchangeRate)) || (Convert.ToDecimal(varExchangeRate) < ((ActualExchangeRate - (ActualExchangeRate / 100) * varTolerancePercentage))))
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen;
                    }
                }
            }
            return 0;
        }


        #endregion

        #region FI_ACC_TContra

        [WebMethod]
        public int FI_ACC_TContra_Insert
            (
            int varNumberingsystemID,
            int varOrganizationUnitID,
            byte varStatusID,
            string varVoucherNo,
            DateTime varContraDate,
            string varReferenceEntryNo,
            DateTime varReferenceEntryDate,
            string varReversalTransactionNumber,
            DateTime varReversalTransactionDate,
            string varRemark,
            string varReversalRemark,
            bool varAutomaticNumberingSystem,
            bool varIsAuthorize,
            DataSet SQL_MyDataSet_Detail_Information,
            DataSet SQL_MyDataSet_LanguageSetting_Information,
            DataSet SQL_MyDataSet_CostCenterDetail_Information,
            out string varContraNo)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_TContra();
            return BL_Account.Account.ClsFI_ACC_TContra.Insert(Session, varNumberingsystemID, varOrganizationUnitID, varStatusID, varVoucherNo, varContraDate,
                                                                         varReferenceEntryNo, varReferenceEntryDate, varReversalTransactionNumber, varReversalTransactionDate, varRemark, varReversalRemark,
                                                                         varAutomaticNumberingSystem, varIsAuthorize, SQL_MyDataSet_Detail_Information,
                                                                         SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_CostCenterDetail_Information, out varContraNo);
        }

        [WebMethod]
        public int FI_ACC_TContra_Update
            (
            int varContraID,
            int varReferenceID,
            int varNumberingsystemID,
            int varOrganizationUnitID,
            string varContraNo,
            DateTime varContraDate,
            string varReferenceEntryNo,
            DateTime varReferenceEntryDate,
            string varReversalTransactionNumber,
            DateTime varReversalTransactionDate,
            string varRemark,
            string varReversalRemark,
            bool varAutomaticNumberingSystem,
            bool varIsAuthorize,
            DataSet SQL_MyDataSet_Detail_Information,
            DataSet SQL_MyDataSet_LanguageSetting_Information,
            DataSet SQL_MyDataSet_CostCenterDetail_Information)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_TContra();
            return BL_Account.Account.ClsFI_ACC_TContra.Update(Session, varContraID, varReferenceID, varNumberingsystemID, varOrganizationUnitID,
                                                                        varContraNo, varContraDate, varReferenceEntryNo, varReferenceEntryDate, varReversalTransactionNumber, varReversalTransactionDate,
                                                                        varRemark, varReversalRemark, varAutomaticNumberingSystem, varIsAuthorize,
                                                                        SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_CostCenterDetail_Information);
        }

        [WebMethod]
        public int FI_ACC_TContra_Delete
            (int varContraID, int varReferenceID)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_TContra();
            return BL_Account.Account.ClsFI_ACC_TContra.Delete(varContraID, varReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_TContra_Search
        (
            int varContraID,
            int varNumberingsystemID,
            int varOrganizationUnitID,
            byte varStatusID,
            string varContraNo,
            DateTime varContraDate,
            string varReferenceEntryNo,
            DateTime varReferenceEntryDate,
            string varReversalTransactionNumber,
            DateTime varReversalTransactionDate,
            string varRemark,
            string varReversalRemark,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_TContra();
            return BL_Account.Account.ClsFI_ACC_TContra.Search(Session, varContraID, varNumberingsystemID, varOrganizationUnitID, varStatusID,
                                                                                    varContraNo, varContraDate, varReferenceEntryNo, varReferenceEntryDate, varReversalTransactionNumber,
                                                                                    varReversalTransactionDate, varRemark, varReversalRemark, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public DataSet FI_ACC_Contra_Search_Detail_Information
            (
                int varContraDetailID,
                int varContraID,
                int varReferenceID,
                int varOrganizationUnit
            )
        {
            DataSet Sql_MyDataSet = null;
            BL_Account.Account.Initialize_ClsFI_ACC_TContra();
            Sql_MyDataSet = BL_Account.Account.ClsFI_ACC_TContra.Search_Detail_Information(Session,
                                 varContraDetailID, varContraID, varReferenceID, varOrganizationUnit);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_Contra_QuickSearch
        (
                int varCompanyID,
                int varOrganizationUnitID,
                int varContraID,
                byte varStatusID,
                string varTransactionnumber,
                byte varSituationID,
                out SqlDataAdapter returnDataAdapter,
                out DataSet Sql_MyDataSet)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_TContra();
            return BL_Account.Account.ClsFI_ACC_TContra.QuickSearch(Session, varCompanyID, varOrganizationUnitID, varContraID, varStatusID, varTransactionnumber, varSituationID, out returnDataAdapter, out Sql_MyDataSet);
        }

        [WebMethod]
        public byte FI_ACC_TContra_SavingValidations
            (
                int varOrganizationUnitID
            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();

            if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_LO_morganizationunit_deactivate(varOrganizationUnitID) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen;
            }
            return 0;
        }
        [WebMethod]
        public string FI_ACC_TContra_SavingValidations_Reverse
            (
               int varContraID,
               int varReferenceID
            )
        {

            BL_Account.Account.Initialize_ClsFI_ACC_TBankReconciliation();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            return BL_Account.Account.ClsFI_ACC_TBankReconciliation.Check_FI_ACC_TBankReconciliation(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TContra), varContraID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two));
        }
        [WebMethod]
        public byte FI_ACC_TContra_SavingValidations_Detail
            (
                int varGeneralLedgerAccountID,
                byte varBankCashID,
                byte varSituationID
            )
        {
            BL_Account.Account.Initialize_ClsFI_ACC_TContra();
            if (BL_Account.Account.ClsFI_ACC_TContra.Check_GL_Is_Bank_Cash(Session, varGeneralLedgerAccountID, varBankCashID, varSituationID) == false)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight;
            }
            return 0;
        }

        //public byte Check_FI_ACC_TContra
        //    (
        //    int varGeneralLedgerAccountID,
        //    byte varSituationID
        //    )
        //{
        //    BL_Account.Account.Initialize_ClsFI_ACC_TContra();

        //    if (BL_Account.Account.ClsFI_ACC_TContra.Check_FI_ACC_TContra(Session, varGeneralLedgerAccountID, varSituationID) == false)
        //    {
        //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen;
        //    }
        //    return 0;
        //}

        //public byte FI_ACC_TContra_SavingValidations_Detail
        //            (
        //                int varGeneralLedgerAccountID,
        //                int varCompanyID,
        //                DateTime varVoucherDate,
        //                byte varCurrencyID,
        //                decimal varExchangeRate
        //            )
        //{
        //    int varError_Number = 0;
        //    decimal ActualExchangeRate, varToleranceLimit, varTolerancePercentage;
        //    BL_Account.Account.Initialize_ClsFI_ACC_MExchangeRate();
        //    BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();

        //    if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_ACC_MGeneralLedgerAccount_deactivate(varCompanyID, varGeneralLedgerAccountID) == true)
        //    {
        //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen;
        //    }

        //    varError_Number = BL_Account.Account.ClsFI_ACC_MExchangeRate.Get_ExchangeRateDetail(Session, varVoucherDate, varCurrencyID, out ActualExchangeRate, out varTolerancePercentage, out varToleranceLimit);

        //    if ((varToleranceLimit != 0) || (varTolerancePercentage != 0))
        //    {
        //        if (varToleranceLimit != 0)
        //        {
        //            if ((Convert.ToDecimal(varExchangeRate) > (ActualExchangeRate + varToleranceLimit)) || (Convert.ToDecimal(varExchangeRate) < (ActualExchangeRate - varToleranceLimit)))
        //            {
        //                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven;
        //            }
        //        }
        //        else
        //        {
        //            if ((Convert.ToDecimal(varExchangeRate) > (((ActualExchangeRate / 100) * varTolerancePercentage) + ActualExchangeRate)) || (Convert.ToDecimal(varExchangeRate) < ((ActualExchangeRate - (ActualExchangeRate / 100) * varTolerancePercentage))))
        //            {
        //                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven;
        //            }
        //        }
        //    }
        //    return 0;
        //}

        #endregion

        #region FI_ACC_Update_FormDetail

        [WebMethod]
        public DataSet Update_FormDetail
            (
                int varPageID,
                DateTime varStartDate,
                DateTime varEndDate,
                int varOUID,
                int varLoginCompanyID
            )
        {
            DataSet Sql_MyDataSet = null;
            BL_Account.Account.Initialize_ClsFI_ACC_Update_FormDetail();
            Sql_MyDataSet = BL_Account.Account.ClsFI_ACC_Update_FormDetail.Search_Detail_Information(varPageID, varStartDate, varEndDate, varOUID, varLoginCompanyID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet Update_Form_Row
            (
                int varPageID,
                string varTransactionNumber,
                int varReferenceID,
                DateTime varFormIssueDate,
                string varFormSerialNo
            )
        {
            DataSet Sql_MyDataSet = null;
            BL_Account.Account.Initialize_ClsFI_ACC_Update_FormDetail();
            Sql_MyDataSet = BL_Account.Account.ClsFI_ACC_Update_FormDetail.Update_Detail_Information(varPageID, varTransactionNumber, varReferenceID, varFormIssueDate, varFormSerialNo);
            return Sql_MyDataSet;
        }

        #endregion
        //#region FI_ACC_TBankCreditDetails

        //[WebMethod]
        //public int FI_ACC_TBankCreditDetails_Insert
        //    (
        //        short varBankCreditTypeSoftwarewsubcomponentID,
        //        byte varStatusID,
        //        int varNumberingsystemID,
        //        string varTransactionNumber,
        //        DateTime varTransactionDate,
        //        string varReferenceEntryNo,
        //        DateTime varReferenceEntryDate,
        //        byte varCurrencyID,
        //        decimal varExchangeRate,
        //        decimal varAmount,
        //        int varSupplierID,
        //        int varBankDetailID,
        //        DateTime varRequestDate,
        //        string varRequestNo,
        //        DateTime varIssueDate,
        //        decimal varUsancePeriod,
        //        DateTime varMaturityDate,
        //        string varRemark,
        //        bool varAutomaticNumberingSystem,
        //        bool varIsAuthorize,
        //        DataSet SQL_MyDataSet_LanguageSetting_Information,
        //        out string varBankCreditDetailTransactionNumber,
        //        out int varBankCreditDetailID,
        //        out int varBankCreditDetailReferenceID)
        //{
        //    BL_Account.Account.Initialize_ClsFI_ACC_TBankCreditDetail();
        //    return BL_Account.Account.ClsFI_ACC_TBankCreditDetail.Insert(Session,
        //        varBankCreditTypeSoftwarewsubcomponentID, varStatusID,
        //        varNumberingsystemID, varTransactionNumber, varTransactionDate, varReferenceEntryNo,
        //        varReferenceEntryDate, varCurrencyID, varExchangeRate, varAmount, varSupplierID, varBankDetailID,
        //        varRequestDate, varRequestNo, varIssueDate, varUsancePeriod, varMaturityDate, varRemark,
        //        varAutomaticNumberingSystem, varIsAuthorize, SQL_MyDataSet_LanguageSetting_Information,
        //        out varBankCreditDetailTransactionNumber, out varBankCreditDetailID, out varBankCreditDetailReferenceID);
        //}

        //[WebMethod]
        //public int FI_ACC_TBankCreditDetails_Update
        //    (
        //    int varReferenceID,
        //    int varBankCreditDetailID,
        //    string varTransactionNumber,
        //    DateTime varTransactionDate,
        //    string varReferenceEntryNo,
        //    DateTime varReferenceEntryDate,
        //    byte varCurrencyID,
        //    decimal varExchangeRate,
        //    decimal varAmount,
        //    int varSupplierID,
        //    int varBankDetailID,
        //    DateTime varRequestDate,
        //    string varRequestNo,
        //    DateTime varIssueDate,
        //    decimal varUsancePeriod,
        //    DateTime varMaturityDate,
        //    string varRemark,
        //    bool varAutomaticNumberingSystem,
        //    bool varIsAuthorize,
        //    DataSet SQL_MyDataSet_LanguageSetting_Information
        //    )
        //{
        //    BL_Account.Account.Initialize_ClsFI_ACC_TBankCreditDetail();
        //    return BL_Account.Account.ClsFI_ACC_TBankCreditDetail.Update(Session,
        //        varReferenceID, varBankCreditDetailID, varTransactionNumber, varTransactionDate,
        //        varReferenceEntryNo, varReferenceEntryDate, varCurrencyID, varExchangeRate, varAmount,
        //        varSupplierID, varBankDetailID, varRequestDate, varRequestNo, varIssueDate, varUsancePeriod,
        //        varMaturityDate, varRemark, varAutomaticNumberingSystem, varIsAuthorize,
        //        SQL_MyDataSet_LanguageSetting_Information);
        //}

        //[WebMethod]
        //public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_TBankCreditDetails_Search
        //    (
        //        int varBankCreditDetailID,
        //        short varBankCreditTypeSoftwarewsubcomponentID,
        //        byte varStatusID,
        //        int varNumberingsystemID,
        //        string varTransactionNumber,
        //        DateTime varTransactionDate,
        //        string varReferenceEntryNo,
        //        DateTime varReferenceEntryDate,
        //        byte varCurrencyID,
        //        int varSupplierID,
        //        int varBankDetailID,
        //        DateTime varRequestDate,
        //        string varRequestNo,
        //        DateTime varIssueDate,
        //        decimal varUsancePeriod,
        //        DateTime varMaturityDate,
        //        string varRemark,
        //        out DataSet returnDataSet,
        //        out SqlDataAdapter returnDataAdapter
        //    )
        //{
        //    BL_Account.Account.Initialize_ClsFI_ACC_TBankCreditDetail();
        //    return BL_Account.Account.ClsFI_ACC_TBankCreditDetail.Search(Session,
        //        varBankCreditDetailID, varBankCreditTypeSoftwarewsubcomponentID, varStatusID,
        //        varNumberingsystemID, varTransactionNumber, varTransactionDate, varReferenceEntryNo,
        //        varReferenceEntryDate, varCurrencyID, varSupplierID, varBankDetailID,
        //        varRequestDate, varRequestNo, varIssueDate, varUsancePeriod, varMaturityDate,
        //        varRemark, out returnDataSet, out returnDataAdapter);
        //}

        //[WebMethod]
        //public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_TBankCreditDetails_Quicksearch
        //    (
        //        short varSoftwareSubComponentID,
        //        int varBankCreditDetailID,
        //        byte varStatusID,
        //        string varTransactionnumber,
        //        byte varSituationID,
        //        out SqlDataAdapter returnDataAdapter,
        //        out DataSet returnDataSet
        //    )
        //{
        //    BL_Account.Account.Initialize_ClsFI_ACC_TBankCreditDetail();
        //    return BL_Account.Account.ClsFI_ACC_TBankCreditDetail.QuickSearch(Session,
        //        varSoftwareSubComponentID, varBankCreditDetailID, varStatusID, varTransactionnumber,
        //        varSituationID, out returnDataAdapter, out returnDataSet);
        //}


        //[WebMethod]
        //public byte FI_ACC_TBankCreditDetails_SavingValidation
        //    (
        //       int varSupplierID
        //    )
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
        //    BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier();

        //    if (varSupplierID != 0)
        //    {
        //        if (BL_MaterialManagement.MaterialManagement.ClsMM_MSupplier.Check_MM_MSupplier_Deactivated(objLogin_Information.LoginCompanyID, varSupplierID) == true)
        //        {
        //            return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen;
        //        }
        //    }

        //    return 0;
        //}

        //#endregion

        #region FI_ACC_TBankCreditDetails

        [WebMethod]
        public int FI_ACC_TBankCreditDetails_Insert
            (
                int varBankCreditTypeSoftwarewsubcomponentID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNo,
                DateTime varReferenceEntryDate,
                byte varCurrencyID,
                decimal varExchangeRate,
                decimal varAmount,
                int varSupplierID,
                int varBankDetailID,
                DateTime varRequestDate,
                string varRequestNo,
                DateTime varIssueDate,
                decimal varUsancePeriod,
                DateTime varMaturityDate,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                out string varBankCreditDetailTransactionNumber,
                out int varBankCreditDetailID,
                out int varBankCreditDetailReferenceID)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_TBankCreditDetail();
            return BL_Account.Account.ClsFI_ACC_TBankCreditDetail.Insert(Session,
                varBankCreditTypeSoftwarewsubcomponentID, varStatusID,
                varNumberingsystemID, varTransactionNumber, varTransactionDate, varReferenceEntryNo,
                varReferenceEntryDate, varCurrencyID, varExchangeRate, varAmount, varSupplierID, varBankDetailID,
                varRequestDate, varRequestNo, varIssueDate, varUsancePeriod, varMaturityDate, varRemark,
                varAutomaticNumberingSystem, varIsAuthorize, SQL_MyDataSet_LanguageSetting_Information,
                out varBankCreditDetailTransactionNumber, out varBankCreditDetailID, out varBankCreditDetailReferenceID);
        }

        [WebMethod]
        public int FI_ACC_TBankCreditDetails_Update
            (
            int varReferenceID,
            int varBankCreditDetailID,
            string varTransactionNumber,
            DateTime varTransactionDate,
            string varReferenceEntryNo,
            DateTime varReferenceEntryDate,
            byte varCurrencyID,
            decimal varExchangeRate,
            decimal varAmount,
            int varSupplierID,
            int varBankDetailID,
            DateTime varRequestDate,
            string varRequestNo,
            DateTime varIssueDate,
            decimal varUsancePeriod,
            DateTime varMaturityDate,
            string varRemark,
            bool varAutomaticNumberingSystem,
            bool varIsAuthorize,
            DataSet SQL_MyDataSet_LanguageSetting_Information
            )
        {
            BL_Account.Account.Initialize_ClsFI_ACC_TBankCreditDetail();
            return BL_Account.Account.ClsFI_ACC_TBankCreditDetail.Update(Session,
                varReferenceID, varBankCreditDetailID, varTransactionNumber, varTransactionDate,
                varReferenceEntryNo, varReferenceEntryDate, varCurrencyID, varExchangeRate, varAmount,
                varSupplierID, varBankDetailID, varRequestDate, varRequestNo, varIssueDate, varUsancePeriod,
                varMaturityDate, varRemark, varAutomaticNumberingSystem, varIsAuthorize,
                SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_TBankCreditDetails_Search
            (
                int varBankCreditDetailID,
                short varBankCreditTypeSoftwarewsubcomponentID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNo,
                DateTime varReferenceEntryDate,
                byte varCurrencyID,
                int varSupplierID,
                int varBankDetailID,
                DateTime varRequestDate,
                string varRequestNo,
                DateTime varIssueDate,
                decimal varUsancePeriod,
                DateTime varMaturityDate,
                string varRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {
            BL_Account.Account.Initialize_ClsFI_ACC_TBankCreditDetail();
            return BL_Account.Account.ClsFI_ACC_TBankCreditDetail.Search(Session,
                varBankCreditDetailID, varBankCreditTypeSoftwarewsubcomponentID, varStatusID,
                varNumberingsystemID, varTransactionNumber, varTransactionDate, varReferenceEntryNo,
                varReferenceEntryDate, varCurrencyID, varSupplierID, varBankDetailID,
                varRequestDate, varRequestNo, varIssueDate, varUsancePeriod, varMaturityDate,
                varRemark, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_TBankCreditDetails_Quicksearch
            (
                short varSoftwareSubComponentID,
                int varBankCreditDetailID,
                byte varStatusID,
                string varTransactionnumber,
                int varSupplierID,
                byte varCurrencyID,
                DateTime varRefDocTransactionDate,
                byte varSituationID,
                out SqlDataAdapter returnDataAdapter,
                out DataSet returnDataSet
            )
        {
            BL_Account.Account.Initialize_ClsFI_ACC_TBankCreditDetail();
            return BL_Account.Account.ClsFI_ACC_TBankCreditDetail.QuickSearch(Session,
                varSoftwareSubComponentID, varBankCreditDetailID, varStatusID, varTransactionnumber, varSupplierID, varCurrencyID, varRefDocTransactionDate,
                varSituationID, out returnDataAdapter, out returnDataSet);
        }


        [WebMethod]
        public byte FI_ACC_TBankCreditDetails_SavingValidation
            (
               int varSupplierID
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier();

            if (varSupplierID != 0)
            {
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MSupplier.Check_MM_MSupplier_Deactivated(objLogin_Information.LoginCompanyID, varSupplierID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen;
                }
            }

            return 0;
        }

        #endregion

        //#region FI_ACC_TBankCreditDetails_InvoiceDetail

        //[WebMethod]
        //public DataSet FI_ACC_TBankCreditDetails_InvoiceDetail_SearchDetail
        //    (
        //        byte varOrganizationLanguageID,
        //        byte varLoginLanguageid,
        //        int varBankCreditDetailID,
        //        short varRefDocSoftwaresubcomponentID,
        //        string varRefDocNoFrom,
        //        string varRefDocNoTo,
        //        DateTime varRefDocDateFrom,
        //        DateTime varRefDocDateTo
        //    )
        //{
        //    DataSet Sql_MyDataSet;
        //    BL_Account.Account.Initialize_ClsFI_ACC_TBankCreditDetail_InvoiceDetail();
        //    Sql_MyDataSet = BL_Account.Account.ClsFI_ACC_TBankCreditDetail_InvoiceDetail.Search_Detail_Information
        //       (varOrganizationLanguageID, varLoginLanguageid, varBankCreditDetailID,
        //           varRefDocSoftwaresubcomponentID, varRefDocNoFrom, varRefDocNoTo,
        //           varRefDocDateFrom, varRefDocDateTo);
        //    return Sql_MyDataSet;
        //}


        //[WebMethod]
        //public int FI_ACC_TBankCreditDetails_InvoiceDetail_SaveDetail
        //    (
        //        int varBankCreditDetailID,
        //        short varCreatedbyID,
        //        DataSet SQL_MyDataSet_Detail_Information
        //    )
        //{
        //    BL_Account.Account.Initialize_ClsFI_ACC_TBankCreditDetail_InvoiceDetail();
        //    return BL_Account.Account.ClsFI_ACC_TBankCreditDetail_InvoiceDetail.Save_Detail_Information
        //        (varBankCreditDetailID, varCreatedbyID, SQL_MyDataSet_Detail_Information);
        //}

        //[WebMethod]
        //public decimal Get_FI_acc_tbankcreditdetail_balanceamount
        //    (int varBankCreditDetailID)
        //{
        //    BL_Account.Account.Initialize_ClsFI_ACC_TBankCreditDetail_InvoiceDetail();
        //    return BL_Account.Account.ClsFI_ACC_TBankCreditDetail_InvoiceDetail.Get_FI_acc_tbankcreditdetail_balanceamount
        //        (varBankCreditDetailID);
        //}
        //#endregion

        #region FI_ACC_TBankCreditDetails_InvoiceDetail

        [WebMethod]
        public DataSet FI_ACC_TBankCreditDetails_InvoiceDetail_SearchDetail
            (
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varBankCreditDetailID,
                int varBankCreditDetailReferenceID,
                short varRefDocSoftwaresubcomponentID,
                string varRefDocNoFrom,
                string varRefDocNoTo,
                DateTime varRefDocDateFrom,
                DateTime varRefDocDateTo
            )
        {
            DataSet Sql_MyDataSet;
            BL_Account.Account.Initialize_ClsFI_ACC_TBankCreditDetail_InvoiceDetail();
            Sql_MyDataSet = BL_Account.Account.ClsFI_ACC_TBankCreditDetail_InvoiceDetail.Search_Detail_Information
               (varOrganizationLanguageID, varLoginLanguageid, varBankCreditDetailID, varBankCreditDetailReferenceID,
                   varRefDocSoftwaresubcomponentID, varRefDocNoFrom, varRefDocNoTo,
                   varRefDocDateFrom, varRefDocDateTo);
            return Sql_MyDataSet;
        }


        [WebMethod]
        public int FI_ACC_TBankCreditDetails_InvoiceDetail_SaveDetail
            (
                int varBankCreditDetailID,
                int varBankCreditDetailReferenceID,
                int varCreatedbyID,
                DataSet SQL_MyDataSet_Detail_Information
            )
        {
            BL_Account.Account.Initialize_ClsFI_ACC_TBankCreditDetail_InvoiceDetail();
            return BL_Account.Account.ClsFI_ACC_TBankCreditDetail_InvoiceDetail.Save_Detail_Information
                (varBankCreditDetailID, varBankCreditDetailReferenceID, varCreatedbyID, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public decimal Get_FI_acc_tbankcreditdetail_balanceamount
            (int varBankCreditDetailID)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_TBankCreditDetail_InvoiceDetail();
            return BL_Account.Account.ClsFI_ACC_TBankCreditDetail_InvoiceDetail.Get_FI_acc_tbankcreditdetail_balanceamount
                (varBankCreditDetailID);
        }
        #endregion

        #region FI_ACC_MBankDetails

        [WebMethod]
        public int FI_ACC_MBankDetails_Insert
            (
             string varBankReference,
             string varBankName,
             string varBankCleringNo,
             string varRemark,
             string varAddress,
             bool varAutomaticNumberingSystem,
             DataSet SQL_MyDataSet_Detail_Information,
             DataSet SQL_MyDataSet_LanguageSetting_Information,
             DataSet SQL_MyDataSet_LanguageSetting_Information_Detail
            )
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MBankDetails();
            return BL_Account.Account.ClsFI_ACC_MBankDetails.Insert(Session, varBankReference, varBankName,
                                                                    varBankCleringNo, varRemark, varAddress, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information,
                                                                    SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_LanguageSetting_Information_Detail);

        }

        [WebMethod]
        public int FI_ACC_MBankDetails_Update
           (
              int varBankID,
              string varBankReference,
              string varBankName,
              string varBankCleringNo,
              string varRemark,
              string varAddress,
              bool varAutomaticNumberingSystem,
              DataSet SQL_MyDataSet_Detail_Information,
              DataSet SQL_MyDataSet_LanguageSetting_Information,
              DataSet SQL_MyDataSet_LanguageSetting_Information_Detail
            )
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MBankDetails();
            return BL_Account.Account.ClsFI_ACC_MBankDetails.Update(Session, varBankID, varBankReference, varBankName,
                                                                    varBankCleringNo, varRemark, varAddress, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_LanguageSetting_Information_Detail);
        }

        [WebMethod]
        public int FI_ACC_MBankDetails_Delete
            (int varBankID)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MBankDetails();
            return BL_Account.Account.ClsFI_ACC_MBankDetails.Delete(varBankID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_MBankDetails_Search
        (
             int varBankID,
             string varBankReference,
             string varBankName,
             string varBankCleringNo,
             string varRemark,
             string varAddress,
             out DataSet returnDataSet,
             out SqlDataAdapter returnDataAdapter)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MBankDetails();
            return BL_Account.Account.ClsFI_ACC_MBankDetails.Search(Session, varBankID, varBankReference, varBankName, varBankCleringNo, varRemark, varAddress, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public DataSet FI_ACC_MBankDetails_Search_Detail_Information
            (
            int varBankDetailID,
            int varBankID
            )
        {
            DataSet Sql_MyDataSet;
            BL_Account.Account.Initialize_ClsFI_ACC_MBankDetails();
            Sql_MyDataSet = BL_Account.Account.ClsFI_ACC_MBankDetails.Search_Detail_Information(Session, varBankDetailID, varBankID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public bool Check_FI_acc_mbankdetail_mapped
            (
                int varBankDetailID
            )
        {
            bool retValue;
            BL_Account.Account.Initialize_ClsFI_ACC_MBankDetails();
            retValue = BL_Account.Account.ClsFI_ACC_MBankDetails.Check_FI_acc_mbankdetail_mapped(varBankDetailID);
            return retValue;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Check_Bank_Detail_Exist
           (
                int varBankDetailID,
                string varIFSCCode,
                string varSWIFTCode,
                string varMICRCode,
                string varIBAN,
                out bool varIFSCCode_Exists,
                out bool varSWIFTCode_Exists,
                out bool varMICRCode_Exists,
                out bool varIBAN_Exists
           )
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MBankDetails();
            return BL_Account.Account.ClsFI_ACC_MBankDetails.Check_Bank_Detail_Code(varBankDetailID, varIFSCCode, varSWIFTCode, varMICRCode, varIBAN, out varIFSCCode_Exists, out varSWIFTCode_Exists, out varMICRCode_Exists, out varIBAN_Exists);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_MBankDetails_QuickSearch
        (
                int varBankDetailID,
                int varBankID,
                string varCodeDescription,
                bool varDeactivate,
                bool varShowAll,
                byte varCurrencyID,
                byte varSituationID,
                out SqlDataAdapter returnDataAdapter,
                out DataSet returnDataSet
            )
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MBankDetails();
            return BL_Account.Account.ClsFI_ACC_MBankDetails.QuickSearch(Session, varBankDetailID, varBankID, varCodeDescription, varDeactivate, varShowAll, varCurrencyID, varSituationID, out returnDataAdapter, out returnDataSet);
        }

        [WebMethod]
        public decimal FI_ACC_MBankDetails_CreditLimit
        (
                int varBankDetailID
            )
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MBankDetails();
            return BL_Account.Account.ClsFI_ACC_MBankDetails.Get_FI_ACC_MBankDetail_CreditLimit(varBankDetailID);
        }

        #endregion

        #region FI_ACC_MEmployeeLoanTypeDefinition

        [WebMethod]
        public int FI_ACC_MEmployeeLoanTypeDefinition_Insert
            (
                string varCode,
                string varDescription,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                out string varEmployeeLoanAdvanceDefinitionCode)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MEmployeeLoanTypeDefinition();
            return BL_Account.Account.ClsFI_ACC_MEmployeeLoanTypeDefinition.Insert(Session, varCode, varDescription, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, out varEmployeeLoanAdvanceDefinitionCode);
        }

        [WebMethod]
        public int FI_ACC_MEmployeeLoanTypeDefinition_Update
            (
                int varEmployeeLoanAdvanceDefinitionID,
                string varCode,
                string varDescripiton,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MEmployeeLoanTypeDefinition();
            return BL_Account.Account.ClsFI_ACC_MEmployeeLoanTypeDefinition.Update(Session, varEmployeeLoanAdvanceDefinitionID, varCode, varDescripiton, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int FI_ACC_MEmployeeLoanTypeDefinition_Delete
            (int varEmployeeLoanDefinitionCodeID)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MEmployeeLoanTypeDefinition();
            return BL_Account.Account.ClsFI_ACC_MEmployeeLoanTypeDefinition.Delete(varEmployeeLoanDefinitionCodeID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_MEmployeeLoanTypeDefinition_Search
            (
            string varCode,
            string varDescription,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter)
        {

            BL_Account.Account.Initialize_ClsFI_ACC_MEmployeeLoanTypeDefinition();
            return BL_Account.Account.ClsFI_ACC_MEmployeeLoanTypeDefinition.Search(Session, varCode, varDescription, out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        public DataSet FI_ACC_MEmployeeLoanTypeDefinition_Search_Detail_Information
            (int varEmployeeLoanAdvanceDefinitionDetailID,
             int varEmployeeLoanAdvanceDefinitionID
            )
        {
            DataSet Sql_MyDataSet;
            BL_Account.Account.Initialize_ClsFI_ACC_MEmployeeLoanTypeDefinition();
            Sql_MyDataSet = BL_Account.Account.ClsFI_ACC_MEmployeeLoanTypeDefinition.Search_Detail_Information(Session, varEmployeeLoanAdvanceDefinitionDetailID, varEmployeeLoanAdvanceDefinitionID);
            return Sql_MyDataSet;
        }



        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_MEmployeeLoanTypeDefinition_QuickSearch
            (
                string varCodeDescription,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MEmployeeLoanTypeDefinition();
            return BL_Account.Account.ClsFI_ACC_MEmployeeLoanTypeDefinition.QuickSearch(Session, varCodeDescription, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        #endregion

        #region FI_acc_MItemAccountDefination

        [WebMethod]
        public int FI_acc_MItemAccountDefination_Insert
            (
                string varCode,
                string varDescription,
                bool varAdhocItem,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                out string varItemAccountDefinationCode)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MItemAccountDefination();
            return BL_Account.Account.clsFI_ACC_MItemAccountDefination.Insert(Session, varCode, varDescription, varAdhocItem, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, out varItemAccountDefinationCode);
        }

        [WebMethod]
        public int FI_acc_MItemAccountDefination_Update
            (
            int varItemAccountDefinationID,
            string varCode,
            string varDescripiton,
            bool varAdhocItem,
            bool varAutomaticNumberingSystem,
            DataSet SQL_MyDataSet_Detail_Information,
            DataSet SQL_MyDataSet_LanguageSetting_Information
            )
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MItemAccountDefination();
            return BL_Account.Account.clsFI_ACC_MItemAccountDefination.Update(Session, varItemAccountDefinationID, varCode, varDescripiton, varAdhocItem, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int FI_acc_MItemAccountDefination_Delete
            (int varItemAccountDefinationCodeID)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MItemAccountDefination();
            return BL_Account.Account.clsFI_ACC_MItemAccountDefination.Delete(varItemAccountDefinationCodeID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_acc_MItemAccountDefination_Search
            (
            string varCode,
            string varDescription,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter)
        {

            BL_Account.Account.Initialize_ClsFI_ACC_MItemAccountDefination();
            return BL_Account.Account.clsFI_ACC_MItemAccountDefination.Search(Session, varCode, varDescription, out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        public DataSet FI_acc_MItemAccountDefination_Search_Detail_Information
               (
                    int varItemAccountDefinationDetailID,
                     int varItemAccountDefinationID)
        {
            DataSet Sql_MyDataSet;
            BL_Account.Account.Initialize_ClsFI_ACC_MItemAccountDefination();
            Sql_MyDataSet = BL_Account.Account.clsFI_ACC_MItemAccountDefination.Search_Detail_Information(Session, varItemAccountDefinationDetailID, varItemAccountDefinationID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_MItemAccountDefination_QuickSearch
            (
                string varCodeDescription,
                bool varAdhocItem,
                bool varShowAll,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MItemAccountDefination();
            return BL_Account.Account.clsFI_ACC_MItemAccountDefination.QuickSearch(Session, varCodeDescription, varAdhocItem, varShowAll, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        //[WebMethod]
        //public bool Check_Accountdefination_GL
        //  (
        //    short varRefDocSoftwareSubComponentID,
        //    int varRefDocID,
        //    int varReferenceID,
        //    byte varCurrencyID,
        //    byte varOneTimeRegularID,
        //    DateTime varTransactionDate,
        //    byte varAccountDefinationUsageTypeID,
        //    byte varCreditDebitID,
        //    byte varSituationID
        //  )
        //{
        //    bool retValue;
        //    BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();
        //    retValue = BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(varRefDocSoftwareSubComponentID, varRefDocID, varReferenceID, varCurrencyID, varOneTimeRegularID, varTransactionDate, varAccountDefinationUsageTypeID, varCreditDebitID, varSituationID);
        //    return retValue;
        //}

        [WebMethod]
        public bool FI_Acc_MItemGroupAccountDefination_One_Time_Item
            (
               int varItemAccountDefinationID
            )
        {
            bool retValue;
            BL_Account.Account.Initialize_ClsFI_ACC_MItemAccountDefination();
            retValue = BL_Account.Account.clsFI_ACC_MItemAccountDefination.One_Time_Item(varItemAccountDefinationID);
            return retValue;
        }






        #endregion

        #region FI_ACC_MExpenseTypeAccountDefination

        [WebMethod]
        public int FI_ACC_MExpenseTypeAccountDefination_Insert
            (
                string varCode,
                string varDescription,
                int varParentTCDID,
                bool varForPurchaseCharge,
                bool varForFixedAsset,
                bool varAutomaticNumberingSystem, string txtHSNcode,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                out string varExpenseTypeAccountDefinationCode)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MExpenseTypeAccountDefination();
            return BL_Account.Account.ClsFI_ACC_MExpenseTypeAccountDefination.Insert(Session, varCode, varDescription, varParentTCDID, varForPurchaseCharge, varForFixedAsset, varAutomaticNumberingSystem, txtHSNcode, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, out varExpenseTypeAccountDefinationCode);
        }

        [WebMethod]
        public int FI_ACC_MExpenseTypeAccountDefination_Update
            (
                int varExpenseTypeAccountDefinationID,
                string varCode,
                string varDescripiton,
                int varParentTCDID,
                bool varForPurchaseCharge,
                bool varForFixedAsset,
                bool varAutomaticNumberingSystem, string varHSN,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MExpenseTypeAccountDefination();
            return BL_Account.Account.ClsFI_ACC_MExpenseTypeAccountDefination.Update(Session, varExpenseTypeAccountDefinationID, varCode, varDescripiton, varParentTCDID, varForPurchaseCharge, varForFixedAsset, varAutomaticNumberingSystem, varHSN, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int FI_ACC_MExpenseTypeAccountDefination_Delete
            (int varExpenseTypeAccountDefinationID)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MExpenseTypeAccountDefination();
            return BL_Account.Account.ClsFI_ACC_MExpenseTypeAccountDefination.Delete(varExpenseTypeAccountDefinationID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_MExpenseTypeAccountDefination_Search
            (
            int varPurchaseTypeAccountDefinationID,
            string varCode,
            string varDescription,
            int varParentTCDID,
            bool varForPurchaseCharge,
            bool varForFixedAsset,
            bool varShowAll,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter)
        {

            BL_Account.Account.Initialize_ClsFI_ACC_MExpenseTypeAccountDefination();
            return BL_Account.Account.ClsFI_ACC_MExpenseTypeAccountDefination.Search(Session, varPurchaseTypeAccountDefinationID, varCode, varDescription, varParentTCDID, varForPurchaseCharge, varForFixedAsset, varShowAll, out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        public DataSet FI_ACC_MExpenseTypeAccountDefination_Search_Detail_Information
            (int varExpenseTypeAccountDefinationDetailID,
             int varExpenseTypeAccountDefinationID
            )
        {
            DataSet Sql_MyDataSet;
            BL_Account.Account.Initialize_ClsFI_ACC_MExpenseTypeAccountDefination();
            Sql_MyDataSet = BL_Account.Account.ClsFI_ACC_MExpenseTypeAccountDefination.Search_Detail_Information(Session, varExpenseTypeAccountDefinationDetailID, varExpenseTypeAccountDefinationID);
            return Sql_MyDataSet;
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_MExpenseTypeAccountDefination_QuickSearch
            (
                int varPurchaseTypeAccountDefinationID,
                string varCodeDescription,
                bool varForFixedAsset,
                bool varShowAll,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MExpenseTypeAccountDefination();
            return BL_Account.Account.ClsFI_ACC_MExpenseTypeAccountDefination.QuickSearch(Session, varPurchaseTypeAccountDefinationID, varCodeDescription, varForFixedAsset, varShowAll, varSituationID, out returnDataSet, out returnDataAdapter);
        }


        #endregion

        #region FI_ACC_MRevenueTypeAccountDefination

        [WebMethod]
        public int FI_ACC_MRevenueTypeAccountDefination_Insert
            (
                string varCode,
                string varDescription,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                int varParentTCDID,
                out string varRevenueTypeAccountDefinationCode, string varHSNcode,
                 bool varIsCouponSales)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MRevenueTypeAccountDefination();
            return BL_Account.Account.ClsFI_ACC_MRevenueTypeAccountDefination.Insert(Session, varCode, varDescription, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, varParentTCDID, out varRevenueTypeAccountDefinationCode, varHSNcode, varIsCouponSales);
        }

        [WebMethod]
        public int FI_ACC_MRevenueTypeAccountDefination_Update
            (
                int varRevenueTypeAccountDefinationID,
                string varCode,
                string varDescripiton,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
             int varParentTCDID, string HSNcode,
            bool varIsCouponSales
            )
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MRevenueTypeAccountDefination();
            return BL_Account.Account.ClsFI_ACC_MRevenueTypeAccountDefination.Update(Session, varRevenueTypeAccountDefinationID, varCode, varDescripiton,
            varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, varParentTCDID, HSNcode, varIsCouponSales);
        }

        [WebMethod]
        public int FI_ACC_MRevenueTypeAccountDefination_Delete
            (int varRevenueTypeAccountDefinationID)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MRevenueTypeAccountDefination();
            return BL_Account.Account.ClsFI_ACC_MRevenueTypeAccountDefination.Delete(varRevenueTypeAccountDefinationID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_MRevenueTypeAccountDefination_Search
            (
            int varRevenueTypeAccountDefinationID,
            string varCode,
            string varDescription,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter)
        {

            BL_Account.Account.Initialize_ClsFI_ACC_MRevenueTypeAccountDefination();
            return BL_Account.Account.ClsFI_ACC_MRevenueTypeAccountDefination.Search(Session, varRevenueTypeAccountDefinationID, varCode, varDescription, out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        public DataSet FI_ACC_MRevenueTypeAccountDefination_Search_Detail_Information
            (int varRevenueTypeAccountDefinationDetailID,
             int varRevenueTypeAccountDefinationID
            )
        {
            DataSet Sql_MyDataSet;
            BL_Account.Account.Initialize_ClsFI_ACC_MRevenueTypeAccountDefination();
            Sql_MyDataSet = BL_Account.Account.ClsFI_ACC_MRevenueTypeAccountDefination.Search_Detail_Information(Session, varRevenueTypeAccountDefinationDetailID, varRevenueTypeAccountDefinationID);
            return Sql_MyDataSet;
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_MRevenueTypeAccountDefination_QuickSearch
            (
                int varRevenueTypeAccountDefinationID,
                string varCodeDescription,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MRevenueTypeAccountDefination();
            return BL_Account.Account.ClsFI_ACC_MRevenueTypeAccountDefination.QuickSearch(Session, varRevenueTypeAccountDefinationID, varCodeDescription, varSituationID, out returnDataSet, out returnDataAdapter);
        }


        #endregion

        #region FI_ACC_MInterestIndicator

        [WebMethod]
        public int FI_ACC_MInterestIndicator_Insert
            (
                string varCode,
                string varDescription,
                byte varPenaltyOnID,
                byte varPenaltyTypeID,
                byte varApplicabilityID,
                short varDays,
                byte varCalculateFromID,
                string varRemark,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                out string varInterestIndicatorCode,
                out int varInterestIndicatorID
            )
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MInterestIndicator();
            return BL_Account.Account.ClsFI_ACC_MInterestIndicator.Insert(Session, varCode, varDescription, varPenaltyOnID, varPenaltyTypeID,
                varApplicabilityID, varDays, varCalculateFromID, varRemark, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, out varInterestIndicatorCode, out varInterestIndicatorID);
        }

        [WebMethod]
        public int FI_ACC_MInterestIndicator_Update
            (
                int varInterestIndicatorID,
                string varCode,
                string varDescription,
                byte varPenaltyOnID,
                byte varPenaltyTypeID,
                byte varApplicabilityID,
                byte varDays,
                byte varCalculateFromID,
                string varRemark,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information
            )
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MInterestIndicator();
            return BL_Account.Account.ClsFI_ACC_MInterestIndicator.Update(Session, varInterestIndicatorID, varCode, varDescription, varPenaltyOnID, varPenaltyTypeID,
                                                                            varApplicabilityID, varDays, varCalculateFromID, varRemark, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public int FI_ACC_MInterestIndicator_Delete
            (int varInterestIndicatorID)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MInterestIndicator();
            return BL_Account.Account.ClsFI_ACC_MInterestIndicator.Delete(varInterestIndicatorID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_MInterestIndicator_Search
            (
                int varInterestIndicatorID,
                string varCode,
                string varDescription,
                byte varPenaltyOnID,
                byte varPenaltyTypeID,
                byte varApplicabilityID,
                byte varDays,
                byte varCalculateFromID,
                string varRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {

            BL_Account.Account.Initialize_ClsFI_ACC_MInterestIndicator();
            return BL_Account.Account.ClsFI_ACC_MInterestIndicator.Search(Session, varInterestIndicatorID, varCode, varDescription, varPenaltyOnID, varPenaltyTypeID,
                                                                            varApplicabilityID, varDays, varCalculateFromID, varRemark, out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        public DataSet FI_ACC_MInterestIndicator_Search_Detail_Information
            (
             int varInterestIndicatorDetailID,
             int varInterestIndicatorID)
        {
            DataSet Sql_MyDataSet;
            BL_Account.Account.Initialize_ClsFI_ACC_MInterestIndicator();
            Sql_MyDataSet = Sql_MyDataSet = BL_Account.Account.ClsFI_ACC_MInterestIndicator.Search_Detail_Information(Session, varInterestIndicatorDetailID, varInterestIndicatorID);
            return Sql_MyDataSet;
        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_MInterestIndicator_QuickSearch
            (
                int varInterestIndicatorID,
                string varCodeDescription,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MInterestIndicator();
            return BL_Account.Account.ClsFI_ACC_MInterestIndicator.QuickSearch(Session, varInterestIndicatorID, varCodeDescription, varSituationID, out returnDataSet, out returnDataAdapter);
        }


        #endregion

        #region PM_ACC_MReleaseGroup

        [WebMethod]
        public int PM_ACC_MReleaseGroup_Insert
            (
                string varCode,
                string varDescription,
                bool varAutomaticNumberingSystem,
                out string varReleaseGroupCode)
        {
            BL_Account.Account.Initialize_ClsPM_ACC_MReleaseGroup();
            return BL_Account.Account.ClsPM_ACC_MReleaseGroup.Insert(Session, varCode, varDescription, varAutomaticNumberingSystem, out varReleaseGroupCode);
        }

        [WebMethod]
        public int PM_ACC_MReleaseGroup_Update
            (int varReleaseGroupID,
                string varCode,
                string varDescription,
                bool varAutomaticNumberingSystem)
        {
            BL_Account.Account.Initialize_ClsPM_ACC_MReleaseGroup();
            return BL_Account.Account.ClsPM_ACC_MReleaseGroup.Update(Session, varReleaseGroupID, varCode, varDescription, varAutomaticNumberingSystem);
        }

        [WebMethod]
        public int PM_ACC_MReleaseGroup_Delete
            (int varReleaseGroupID)
        {
            BL_Account.Account.Initialize_ClsPM_ACC_MReleaseGroup();
            return BL_Account.Account.ClsPM_ACC_MReleaseGroup.Delete(varReleaseGroupID);
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PM_ACC_MReleaseGroup_Search
            (
                string varCode,
                string varDescription,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {

            BL_Account.Account.Initialize_ClsPM_ACC_MReleaseGroup();
            return BL_Account.Account.ClsPM_ACC_MReleaseGroup.Search(Session, varCode, varDescription, out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PM_ACC_MReleaseGroup_QuickSearch
            (
                int varReleaseGroupID,
                string varCodeDescription,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Account.Account.Initialize_ClsPM_ACC_MReleaseGroup();
            return BL_Account.Account.ClsPM_ACC_MReleaseGroup.QuickSearch(Session, varReleaseGroupID, varCodeDescription, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        #endregion

        #region FI_AA_MAssetInformation

        [WebMethod]
        public int FI_AA_MAssetInformation_Insert
            (byte varStatusID,
             int varAssetClassDefinationID,
             string varCode,
             string varDescription,
             int varNumberingsystemID,
             DateTime varCapitalizationDate,
             bool varDeactivate,
             bool IsExistingAsset,
             byte varCurrencyID,
             //int varCostCenterID,
             string varRemark,
             bool varAutomaticNumberingSystem,
             DataSet SQL_MyDataSet_Detail_Information_Document,
             DataSet SQL_MyDataSet_Detail_Information,
             DataSet SQL_MyDataSet_LanguageSetting_Information_Detail,
             DataSet SQL_MyDataSet_LanguageSetting_Information,
             bool varAuthorize,
             out string varAssetInformationCode,
             out int varAssetInformationID
            )
        {
            BL_Account.Account.Initialize_ClsFI_AA_MAssetInformation();
            return BL_Account.Account.ClsFI_AA_MAssetInformation.Insert(Session, varStatusID, varAssetClassDefinationID,
                    varCode, varDescription, varNumberingsystemID, varCapitalizationDate, varDeactivate, IsExistingAsset,
                    varCurrencyID, varRemark, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information_Document,
                    SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information_Detail, SQL_MyDataSet_LanguageSetting_Information,
                    varAuthorize, out varAssetInformationCode, out varAssetInformationID);

        }
        [WebMethod]
        public int FI_AA_MAssetInformation_Update
            (int varAssetInformationID,
            int varAssetClassDefinationID,
            string varCode,
            string varDescription,
            DateTime varCapitalizationDate,
            bool varDeactivate,
            bool IsExistingAsset,
            byte varCurrencyID,
            //int varCostCenterID,
            string varRemark,
            bool varAutomaticNumberingSystem,
            bool varAuthorize,
            DataSet SQL_MyDataSet_Detail_Information_Document,
            DataSet SQL_MyDataSet_Detail_Information,
            DataSet SQL_MyDataSet_LanguageSetting_Information_Detail,
            DataSet SQL_MyDataSet_LanguageSetting_Information

            )
        {
            BL_Account.Account.Initialize_ClsFI_AA_MAssetInformation();
            return BL_Account.Account.ClsFI_AA_MAssetInformation.Update(Session, varAssetInformationID, varAssetClassDefinationID,
                varCode, varDescription, varCapitalizationDate, varDeactivate, IsExistingAsset, varCurrencyID, varRemark,
                varAutomaticNumberingSystem, varAuthorize, SQL_MyDataSet_Detail_Information_Document,
                SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information_Detail, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int FI_AA_MAssetInformation_Delete
            (int varAssetInformationID)
        {
            BL_Account.Account.Initialize_ClsFI_AA_MAssetInformation();
            return BL_Account.Account.ClsFI_AA_MAssetInformation.Delete(varAssetInformationID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_AA_MAssetInformation_Search
            (int varAssetInformationID,
                 byte varStatusID,
                 int varAssetClassDefinationID,
                 string varCode,
                 string varDescription,
                 DateTime varCapitalizationDate,
                 bool varDeactivate,
                 bool IsExistingAsset,
                 //int varCostCenterID,
                 string varRemark,
                 bool varShowAll,
                 out DataSet returnDataSet,
                 out SqlDataAdapter returnDataAdapter)
        {

            BL_Account.Account.Initialize_ClsFI_AA_MAssetInformation();
            return BL_Account.Account.ClsFI_AA_MAssetInformation.Search(Session, varAssetInformationID, varStatusID, varAssetClassDefinationID,
                varCode, varDescription, varCapitalizationDate, varDeactivate, IsExistingAsset, varRemark, varShowAll, out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        public DataSet FI_AA_MAssetInformation_Search_Detail_Information
            (int varAssetInformationTagDetailID,
                int varAssetInformationID
               )
        {
            DataSet Sql_MyDataSet;
            BL_Account.Account.Initialize_ClsFI_AA_MAssetInformation();
            Sql_MyDataSet = BL_Account.Account.ClsFI_AA_MAssetInformation.Search_Detail_Information(Session, varAssetInformationTagDetailID, varAssetInformationID);

            return Sql_MyDataSet;
        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_AA_MAssetInformation_Search_Detail_Information_Document
            (int varAssetDocumentDetailID,
                  int varAssetInformationID,
                  short varRefDocSoftwaresubcomponentID,
                  string varRefDocNoFrom,
                  string varRefDocNoTo,
                  DateTime varRefDocDateFrom,
                  DateTime varRefDocDateTo,
                  decimal varAmountFrom,
                  byte varSearchLevelID,
                  bool varGetDetail,
                  DataSet varDataSet,
                  out DataSet returnDataSet,
                  out SqlDataAdapter returnDataAdapter
               )
        {

            BL_Account.Account.Initialize_ClsFI_AA_MAssetInformation();
            return BL_Account.Account.ClsFI_AA_MAssetInformation.Search_Detail_Information_Document(Session, varAssetDocumentDetailID, varAssetInformationID, varRefDocSoftwaresubcomponentID, varRefDocNoFrom, varRefDocNoTo, varRefDocDateFrom, varRefDocDateTo, varAmountFrom, varSearchLevelID, varGetDetail, varDataSet, out returnDataSet, out returnDataAdapter);

        }

        //public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_aa_TAssetDisposal_Search_Detail_Information
        //      (
        //         int varReferenceID,
        //        int varAssetDisposalDetailID,
        //        int varAssetDisposalID,
        //        bool varGetDetail,
        //        string varFromAssetInformationCode,
        //        string varToAssetInformationCode,
        //        int varAssetLocationID,
        //        DataSet varDataSet,
        //        out DataSet returnDataSet,
        //        out SqlDataAdapter returnDataAdapter
        //      )
        //{

        //    BL_Account.Account.Initialize_ClsFI_aa_TAssetDisposal();
        //    return BL_Account.Account.ClsFI_aa_TAssetDisposal.Search_Detail_Information(Session, varReferenceID, varAssetDisposalDetailID, varAssetDisposalID, varGetDetail, varFromAssetInformationCode, varToAssetInformationCode, varAssetLocationID, varDataSet, out returnDataSet, out returnDataAdapter);
        //    ;
        //}
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_AA_MAssetInformation_QuickSearch
            (int varAssetInformationID,
              int varCompanyID,
              int varAssetLocationID,
              string varCodeDescription,
              DateTime varTransactionDate,
              byte varStatusID,
              bool varDeactivate,
              bool varShowAll,
              byte varSituationID,
              out DataSet returnDataSet,
              out SqlDataAdapter returnDataAdapter)
        {
            BL_Account.Account.Initialize_ClsFI_AA_MAssetInformation();
            return BL_Account.Account.ClsFI_AA_MAssetInformation.QuickSearch(Session, varAssetInformationID, varCompanyID, varAssetLocationID, varCodeDescription, Convert.ToDateTime(varTransactionDate), varStatusID, varDeactivate, varShowAll, Convert.ToByte(varSituationID), out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_AA_MAssetInformation_TagDetail_QuickSearch
            (int varAssetInformationID,
              string varCodeDescription,
              int varCompanyID,
              int varAssetLocationID,
              DateTime varTransactiondate,
              bool varDisposed,
              bool varShowAll,
              byte varSituationID,
              out DataSet returnDataSet,
              out SqlDataAdapter returnDataAdapter)
        {
            BL_Account.Account.Initialize_ClsFI_AA_MAssetInformation();
            return BL_Account.Account.ClsFI_AA_MAssetInformation.TagDetail_QuickSearch(Session, varAssetInformationID, varCodeDescription, varCompanyID, varAssetLocationID, varTransactiondate, varDisposed, varShowAll, Convert.ToByte(varSituationID), out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public bool Check_FI_AA_MAssetInformation_Deactivate
            (
              int varAssetInformationID

            )
        {
            bool retValue;
            BL_Account.Account.Initialize_ClsFI_AA_MAssetInformation();
            retValue = BL_Account.Account.ClsFI_AA_MAssetInformation.Check_For_FI_AA_MAssetInformation_Deactivate(varAssetInformationID);
            return retValue;
        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Check_FI_AA_MAssetinformation
            (
                int varReferenceID,
                byte varCurrencyID,
                DateTime varTransactionDate,
                short varRefDocSoftwaresubcomponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                int varRefDocDetailID,
                decimal varAmount,
                byte varSituationID,
                out bool varValid,
                out byte varOutPutSituationID
            )
        {
            BL_Account.Account.Initialize_ClsFI_AA_MAssetInformation();
            return BL_Account.Account.ClsFI_AA_MAssetInformation.Check_FI_AA_MAssetinformation(Session, varReferenceID, varCurrencyID, varTransactionDate, varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, varRefDocDetailID, varAmount, varSituationID, out varValid, out varOutPutSituationID);
        }




        [WebMethod]
        public byte FI_AA_MAssetInformation_SavingValidations
            (
               int varAssetClassDefinationID,
               int varAssetInformationID,
               int varLoginReferenceID,
               byte varCurrencyID,
               DateTime varTransactionDate,
               byte varAccountDefinationUsageTypeID,
               int varPageOrganizationUnitID

            )
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MAssetAccountDefinition();
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();
            if (varAssetClassDefinationID != 0)
            {
                if (BL_Account.Account.ClsFI_ACC_MAssetAccountDefinition.Check_For_FI_Acc_MAssetclassdefination_Deactivate(varAssetClassDefinationID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen;
                }
            }

            //if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MPostingAccountDefination), Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_postingaccounttype.Fixed_Asset_Suspense), varLoginReferenceID, 0, 0, 0, 0, varCurrencyID, 0, varTransactionDate, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
            //{
            //    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen;
            //}
            if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MAssetClassDefination), varAssetClassDefinationID, varLoginReferenceID, 0, 0, 0, 0, varCurrencyID, 0, varTransactionDate, varAccountDefinationUsageTypeID, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One), varPageOrganizationUnitID) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen;
            }


            return 0;
        }

        #region FI_AA_MAssetassignment

        [WebMethod]
        public int FI_AA_TAssetassignment_Insert
            (int varAssetInformationID,
                byte varAmendmentNo,
                byte varStatusID,
                DateTime varAssignmentDate,
                int varCompanyID,
                int varAssetLocationID,
                DataSet SQL_MyDataSet_Detail_Information,
                bool varAuthorize,
                bool varAmend

            )
        {
            BL_Account.Account.Initialize_ClsFI_AA_TAssetAssignment();
            return BL_Account.Account.ClsFI_AA_TAssetAssignment.Insert(Session, varAssetInformationID, varAmendmentNo, varStatusID, varAssignmentDate, varCompanyID, varAssetLocationID, SQL_MyDataSet_Detail_Information, varAuthorize, varAmend);
        }
        [WebMethod]
        public int FI_AA_TAssetassignment_Update
            (int varAssetInformationID,
                byte varAmendmentNo,
                byte varStatusID,
                DateTime varAssignmentDate,
                int varCompanyID,
                int varAssetLocationID,
                bool varAuthorize,
                DataSet SQL_MyDataSet_Detail_Information


            )
        {
            BL_Account.Account.Initialize_ClsFI_AA_TAssetAssignment();
            return BL_Account.Account.ClsFI_AA_TAssetAssignment.Update(Session, varAssetInformationID, varAmendmentNo, varStatusID, varAssignmentDate, varCompanyID, varAssetLocationID, varAuthorize, SQL_MyDataSet_Detail_Information
                );
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_AA_TAssetassignment_Search
            (int varAssetInformationID,
                byte varAmendmentNo,
                bool varAmendmentWise,
                byte varStatusID,
                DateTime varAssignmentDate,
                int varCompanyID,
                int varAssetLocationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {

            BL_Account.Account.Initialize_ClsFI_AA_TAssetAssignment();
            return BL_Account.Account.ClsFI_AA_TAssetAssignment.Search(Session, varAssetInformationID, varAmendmentNo, varAmendmentWise, varStatusID, varAssignmentDate, varCompanyID, varAssetLocationID, out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        public DataSet FI_AA_TAssetassignment_Search_Detail_Information
            (int varAssetInformationID,
                byte varAmendmentNo,
                int varAssetInformationTagDetailID,
                bool varGetDetail
               )
        {
            DataSet Sql_MyDataSet;
            BL_Account.Account.Initialize_ClsFI_AA_TAssetAssignment();
            Sql_MyDataSet = BL_Account.Account.ClsFI_AA_TAssetAssignment.Search_Detail_Information(Session, varAssetInformationID, varAmendmentNo, varAssetInformationTagDetailID, varGetDetail);

            return Sql_MyDataSet;
        }

        [WebMethod]
        public byte FI_AA_TAssetAssignment_SavingValidations
            (
               int varAssetInformationID,
               int varLoginReferenceID,
               byte varCurrencyID,
               DateTime varTransactionDate,
               int varPageOrganizationUnitID
            )
        {
            BL_Account.Account.Initialize_ClsFI_AA_MAssetInformation();
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();
            if (varAssetInformationID != 0)
            {
                if (BL_Account.Account.ClsFI_AA_MAssetInformation.Check_For_FI_AA_MAssetInformation_Deactivate(varAssetInformationID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four;
                }
            }

            if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MAssetClassDefination), varAssetInformationID, varLoginReferenceID, 0, 0, 0, 0, varCurrencyID, 0, varTransactionDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Capitalization_Asset, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten;
            }
            if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MAssetClassDefination), varAssetInformationID, varLoginReferenceID, 0, 0, 0, 0, varCurrencyID, 0, varTransactionDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Cumulative_Depriciation, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven;
            }
            //if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MPostingAccountDefination), Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_postingaccounttype.Company_Receivable_Due_To_Transfer_Of_Asset), varLoginReferenceID, 0, 0, 0, 0, varCurrencyID, 0, varTransactionDate, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
            //{
            //    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen;
            //}
            //if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MPostingAccountDefination), Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_postingaccounttype.Company_Payable_Due_To_Transfer_Of_Asset), varLoginReferenceID, 0, 0, 0, 0, varCurrencyID, 0, varTransactionDate, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
            //{
            //    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen;
            //}
            return 0;
        }


        #endregion

        #endregion

        #region FI_AA_TAssetInitialBalance

        [WebMethod]
        public int FI_AA_TAssetInitialBalance_Insert
            (byte varStatusID,
             DataSet SQL_MyDataSet_Detail_Information,
             DataSet SQL_MyDataSet_LanguageSetting_Information_Detail,
             bool varAuthorize,
             out int varAssetInitialBalanceReferenceID
            )
        {
            BL_Account.Account.Initialize_ClsFI_AA_TAssetInitialBalance();
            return BL_Account.Account.ClsFI_AA_TAssetInitialBalance.Insert(Session, varStatusID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information_Detail, varAuthorize, out varAssetInitialBalanceReferenceID);

        }
        [WebMethod]
        public int FI_AA_TAssetInitialBalance_Update
            (int varReferenceID,
            bool varAuthorize,
            DataSet SQL_MyDataSet_Detail_Information,
            DataSet SQL_MyDataSet_LanguageSetting_Information_Detail

            )
        {
            BL_Account.Account.Initialize_ClsFI_AA_TAssetInitialBalance();
            return BL_Account.Account.ClsFI_AA_TAssetInitialBalance.Update(Session, varReferenceID, varAuthorize, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information_Detail);
        }

        [WebMethod]
        public int FI_AA_TAssetInitialBalance_Delete
            (
               int varReferenceID)
        {
            BL_Account.Account.Initialize_ClsFI_AA_TAssetInitialBalance();
            return BL_Account.Account.ClsFI_AA_TAssetInitialBalance.Delete(varReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_AA_TAssetInitialBalance_Search
            (int varFinancialYearID,
                 byte varStatusID,
                 out DataSet returnDataSet,
                 out SqlDataAdapter returnDataAdapter)
        {

            BL_Account.Account.Initialize_ClsFI_AA_TAssetInitialBalance();
            return BL_Account.Account.ClsFI_AA_TAssetInitialBalance.Search(Session, varFinancialYearID, varStatusID, out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        public byte FI_AA_TAssetInitialBalance_SavingValidations
            (
               DataSet varDetailDataset,
                int varPageOrganizationUnitID
            )
        {
            BL_Account.Account.Initialize_ClsFI_AA_TAssetInitialBalance();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            bool varIsValid = false;
            byte varOutPutSituationID = 0;
            string varOutputAssetDescription = "";
            string varOutputAssetTagDescription = "";

            SearchResult = BL_Account.Account.ClsFI_AA_TAssetInitialBalance.Check_FI_AA_TAssetinitialBalance(Session, objLogin_Information.LoginFinancialYearID, varDetailDataset, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), out varIsValid, out varOutputAssetDescription, out varOutputAssetTagDescription, out varOutPutSituationID, varPageOrganizationUnitID);

            if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                switch (varOutPutSituationID)
                {
                    case (byte)BL_Common.Common.Enum_SituationID.One:
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen;
                    case (byte)BL_Common.Common.Enum_SituationID.Two:
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen;
                    case (byte)BL_Common.Common.Enum_SituationID.Four:
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty;
                    case (byte)BL_Common.Common.Enum_SituationID.Five:
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne;
                    case (byte)BL_Common.Common.Enum_SituationID.Six:
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo;
                    case (byte)BL_Common.Common.Enum_SituationID.Seven:
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen;
                    case (byte)BL_Common.Common.Enum_SituationID.Eight:
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen;

                }
            }
            else
            {
                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed;
            }

            return 0;
        }



        [WebMethod]
        public DataSet FI_AA_TAssetInitialBalance_Search_Detail_Information
            (int varAssetInitialBalanceID,
                  int varReferenceID,
                  int varAssetClassDefinationID,
                  int varAssetLocationID,
                  int varCompanyID,
                  string varAssetCodeFrom,
                  string varAssetCodeTo,
                  byte varStatusID
               )
        {
            DataSet Sql_MyDataSet;
            BL_Account.Account.Initialize_ClsFI_AA_TAssetInitialBalance();
            Sql_MyDataSet = BL_Account.Account.ClsFI_AA_TAssetInitialBalance.Search_Detail_Information(Session, varAssetInitialBalanceID, varReferenceID, varAssetClassDefinationID, varAssetLocationID, varCompanyID, varAssetCodeFrom, varAssetCodeTo, varStatusID);
            return Sql_MyDataSet;
        }

        #endregion

        #region FI_ACC_MCashManagementGroup

        [WebMethod]
        public int FI_ACC_MCashManagementGroup_Insert
            (
                    string varCode,
                    string varDescription,
                    bool varAutomaticNumberingSystem,
                   out string varCashManagementGroupCode)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MCashManagementGroup();
            return BL_Account.Account.ClsFI_ACC_MCashManagementGroup.Insert(Session, varCode, varDescription, varAutomaticNumberingSystem, out varCashManagementGroupCode);
        }

        [WebMethod]
        public int FI_ACC_MCashManagementGroup_Update
            (int varCashManagementGroupID,
            string varCode,
            string varDescription,
            bool varAutomaticNumberingSystem)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MCashManagementGroup();
            return BL_Account.Account.ClsFI_ACC_MCashManagementGroup.Update(Session, varCashManagementGroupID, varCode, varDescription, varAutomaticNumberingSystem);
        }

        [WebMethod]
        public int FI_ACC_MCashManagementGroup_Delete
            (int varCashManagementGroupID)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MCashManagementGroup();
            return BL_Account.Account.ClsFI_ACC_MCashManagementGroup.Delete(varCashManagementGroupID);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_MCashManagementGroup_Search
                 (
                     string varCode,
                     string varDescription,
                     out DataSet returnDataSet,
                     out SqlDataAdapter returnDataAdapter)
        {

            BL_Account.Account.Initialize_ClsFI_ACC_MCashManagementGroup();
            return BL_Account.Account.ClsFI_ACC_MCashManagementGroup.Search(Session, varCode, varDescription, out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_MCashManagementGroup_QuickSearch
            (
                int varCashManagementGroupID,
                string varCodeDescription,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MCashManagementGroup();
            return BL_Account.Account.ClsFI_ACC_MCashManagementGroup.QuickSearch(Session, varCashManagementGroupID, varCodeDescription, varSituationID, out returnDataSet, out returnDataAdapter);
        }


        #endregion

        #region FI_acc_MAssetAccountDefinition

        [WebMethod]
        public int FI_acc_MAssetAccountDefinition_Insert
            (
                int varNumberingsystemID,
                string varCode,
                string varDescription,
                short varInventoryCycleID,
                bool varDeactivate,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                out string varAssetClassDefinationCode)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MAssetAccountDefinition();
            return BL_Account.Account.ClsFI_ACC_MAssetAccountDefinition.Insert(Session, varNumberingsystemID, varCode, varDescription, varInventoryCycleID, varDeactivate, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, out varAssetClassDefinationCode);
        }

        [WebMethod]
        public int FI_acc_MAssetAccountDefinition_Update
            (
               int varAssetClassDefinationID,
               int varNumberingsystemID,
                string varCode,
                string varDescripiton,
                short varInventoryCycleID,
                bool varDeactivate,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MAssetAccountDefinition();
            return BL_Account.Account.ClsFI_ACC_MAssetAccountDefinition.Update(Session, varAssetClassDefinationID, varNumberingsystemID, varCode, varDescripiton, varInventoryCycleID, varDeactivate, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int FI_acc_MAssetAccountDefinition_Delete
            (int varAssetClassDefinationCodeID)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MAssetAccountDefinition();
            return BL_Account.Account.ClsFI_ACC_MAssetAccountDefinition.Delete(varAssetClassDefinationCodeID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_acc_MAssetAccountDefinition_Search
            (
                int varAssetClassDefinationID,
                int varNumberingsystemID,
                string varCode,
                string varDescription,
                short varDurationID,
                bool varDeactivate,
                bool varShowAll,
                 out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {

            BL_Account.Account.Initialize_ClsFI_ACC_MAssetAccountDefinition();
            return BL_Account.Account.ClsFI_ACC_MAssetAccountDefinition.Search(Session, varAssetClassDefinationID, varNumberingsystemID, varCode, varDescription, varDurationID, varDeactivate, varShowAll, out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        public DataSet FI_acc_MAssetAccountDefinition_Search_Detail_Information
         (
            int varAssetClassDefinationDetailID,
            int varAssetClassDefinationID
        )
        {
            DataSet Sql_MyDataSet;
            BL_Account.Account.Initialize_ClsFI_ACC_MAssetAccountDefinition();
            Sql_MyDataSet = BL_Account.Account.ClsFI_ACC_MAssetAccountDefinition.Search_Detail_Information(Session, varAssetClassDefinationDetailID, varAssetClassDefinationID);
            return Sql_MyDataSet;
        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_acc_MAssetAccountDefinition_QuickSearch
            (
                 int varAssetClassDefinationID,
                 string varCodeDescription,
                 bool varDeactivate,
                 bool varShowAll,
                 byte varSituationID,
                 out DataSet returnDataSet,
                 out SqlDataAdapter returnDataAdapter)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MAssetAccountDefinition();
            return BL_Account.Account.ClsFI_ACC_MAssetAccountDefinition.FI_acc_MAssetAccountDefinition_QuickSearch(Session, varAssetClassDefinationID, varCodeDescription, varDeactivate, varShowAll, Convert.ToByte(varSituationID), out returnDataSet, out returnDataAdapter);
        }



        #endregion

        #region FI_AA_MDepreciationRuleSetUp

        [WebMethod]
        public int FI_AA_MDepreciationRulesSetUp_Insert
            (
                string varCode,
                string varDescription,
                decimal varDepreciationRate,
                byte varDepreciationMethodID,
                byte varDepreciationBasisID,
                bool varAutomaticNumberingSystem,
                out string varDepreciationRulesCode,
                DataSet SQL_MyDataSet_Detail_Information,//Grid New Code
                DataSet SQL_MyDataSet_LanguageSetting_Information
            )
        {
            BL_Account.Account.Initialize_ClsFI_AA_MDepreciationSetUp();
            return BL_Account.Account.ClsFI_AA_MDepreciationSetUp.Insert(Session, varCode, varDescription, varDepreciationRate, varDepreciationMethodID, varDepreciationBasisID, varAutomaticNumberingSystem, out varDepreciationRulesCode, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int FI_AA_MDepreciationRulesSetUp_Update
            (
                int varDepreciationRulesID,
                string varCode,
                string varDescription,
                decimal varDepreciationRate,
                byte varDepreciationMethodID,
                byte varDepreciationBasisID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information
            )
        {
            BL_Account.Account.Initialize_ClsFI_AA_MDepreciationSetUp();
            return BL_Account.Account.ClsFI_AA_MDepreciationSetUp.Update(Session, varDepreciationRulesID, varCode, varDescription, varDepreciationRate, varDepreciationMethodID, varDepreciationBasisID, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int FI_AA_MDepreciationRulesSetUp_Delete
            (int varDepreciationRulesID)
        {
            BL_Account.Account.Initialize_ClsFI_AA_MDepreciationSetUp();
            return BL_Account.Account.ClsFI_AA_MDepreciationSetUp.Delete(varDepreciationRulesID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_AA_MDepreciationRulesSetUp_Search
            (
                string varCode,
                string varDescription,
                byte varDepreciationMethodID,
                byte varDepreciationBasisID,
                int varAssetClassDefinationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {

            BL_Account.Account.Initialize_ClsFI_AA_MDepreciationSetUp();
            return BL_Account.Account.ClsFI_AA_MDepreciationSetUp.Search(Session, varCode, varDescription, varDepreciationMethodID, varDepreciationBasisID, varAssetClassDefinationID, out returnDataSet, out returnDataAdapter);

        }
        [WebMethod]
        public DataSet FI_AA_MDepreciationRulesSetUp_Search_Detail_Information
            (
                int varDepreciationRulesID
            )
        {
            DataSet Sql_MyDataSet;
            BL_Account.Account.Initialize_ClsFI_AA_MDepreciationSetUp();
            Sql_MyDataSet = BL_Account.Account.ClsFI_AA_MDepreciationSetUp.Search_Detail_Information(Session, varDepreciationRulesID);
            return Sql_MyDataSet;
        }
        [WebMethod]
        public bool FI_AA_MDepreciationRule_Check_MDepreciationRule_Mapped
            (
               int varDepreciationRulesID,
               int varAssetClassDefinationID
            )
        {
            bool retValue;
            BL_Account.Account.Initialize_ClsFI_AA_MDepreciationSetUp();
            retValue = BL_Account.Account.ClsFI_AA_MDepreciationSetUp.Check_DepreciationRule_IsMapped(varDepreciationRulesID, varAssetClassDefinationID);
            return retValue;
        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_AA_MDepreciationRule_QuickSearch
            (
                 string varCodeDescription,
                 int varAssetClassDefinationID,
                 byte varSituationID,
                 out DataSet returnDataSet,
                 out SqlDataAdapter returnDataAdapter)
        {
            BL_Account.Account.Initialize_ClsFI_AA_MDepreciationSetUp();
            return BL_Account.Account.ClsFI_AA_MDepreciationSetUp.QuickSearch(Session, varCodeDescription, varAssetClassDefinationID, Convert.ToByte(varSituationID), out returnDataSet, out returnDataAdapter);
        }

        #endregion

        #region FI_ACC_MUsageAccountDefination

        [WebMethod]
        public DataSet FI_ACC_MUsageAccountDefination_Search_Detail_Information
        (
            byte varUsageID
        )
        {
            DataSet Sql_MyDataSet;
            BL_Account.Account.Initialize_ClsFI_ACC_MUsageAccountDefination();
            Sql_MyDataSet = BL_Account.Account.ClsFI_ACC_MUsageAccountDefination.Search_Detail_Information(Session, varUsageID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public int FI_ACC_MUsageAccountDefination_Save_Detail_Information
        (
            byte varUsageID,
            DataSet SQL_MyDataSet_Detail_Information
        )
        {
            int returnVal;
            BL_Account.Account.Initialize_ClsFI_ACC_MUsageAccountDefination();
            returnVal = BL_Account.Account.ClsFI_ACC_MUsageAccountDefination.Save_Detail_Information(Session, varUsageID, SQL_MyDataSet_Detail_Information);
            return returnVal;
        }


        [WebMethod]
        public int FI_ACC_MUsageAccountDefination_Delete
        (DataSet SQL_MyDataSet_Detail_Information
        )
        {
            int returnVal;
            BL_Account.Account.Initialize_ClsFI_ACC_MUsageAccountDefination();
            returnVal = BL_Account.Account.ClsFI_ACC_MUsageAccountDefination.Delete(SQL_MyDataSet_Detail_Information);
            return returnVal;
        }

        #endregion

        #region FI_ACC_MBankCashAccountDefinition

        [WebMethod]
        public int FI_ACC_MBankCashAccountDefinition_Insert
            (
                byte varBankCashID,
                int varBankDetailID,
                int varCashDetailID,
                string varRemark,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                out string varBankCashAccountDefinitionCode)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MBankCashAccountDefinition();
            return BL_Account.Account.ClsFI_ACC_MBankCashAccountDefinition.Insert(Session, varBankCashID, varBankDetailID, varCashDetailID, varRemark, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, out varBankCashAccountDefinitionCode);
        }

        [WebMethod]
        public int FI_ACC_MBankCashAccountDefinition_Update
            (
             int varBankCashAccountDefinitionID,
             byte varBankCashID,
             int varBankDetailID,
             int varCashDetailID,
             string varRemark,
             bool varAutomaticNumberingSystem,
             DataSet SQL_MyDataSet_Detail_Information,
            DataSet SQL_MyDataSet_LanguageSetting_Information)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MBankCashAccountDefinition();
            return BL_Account.Account.ClsFI_ACC_MBankCashAccountDefinition.Update(Session, varBankCashAccountDefinitionID, varBankCashID, varBankDetailID, varCashDetailID, varRemark, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int FI_ACC_MBankCashAccountDefinition_Delete
            (int varBankCashAccountDefinitionID)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MBankCashAccountDefinition();
            return BL_Account.Account.ClsFI_ACC_MBankCashAccountDefinition.Delete(varBankCashAccountDefinitionID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_MBankCashAccountDefinition_Search
        (
                byte varBankCashID,
                int varBankDetailID,
                int varCashDetailID,
                string varRemark,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter)
        {

            BL_Account.Account.Initialize_ClsFI_ACC_MBankCashAccountDefinition();
            return BL_Account.Account.ClsFI_ACC_MBankCashAccountDefinition.Search(Session, varBankCashID, varBankDetailID, varCashDetailID, varRemark, out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        public DataSet FI_ACC_MBankCashAccountDefinition_Search_Detail_Information
            (
               int varBankCashAccountDefinitionID
            )
        {
            DataSet Sql_MyDataSet;
            BL_Account.Account.Initialize_ClsFI_ACC_MBankCashAccountDefinition();
            Sql_MyDataSet = BL_Account.Account.ClsFI_ACC_MBankCashAccountDefinition.Search_Detail_Information(Session, varBankCashAccountDefinitionID);
            return Sql_MyDataSet;
        }

        #endregion

        #region Acc_MSubledgerAccount
        //Checked Wrong speclling for particular 
        [WebMethod]
        public int Acc_MSubledgerAccount_Insert
            (
                int varChartofaccountID,
                int varAccountGroupID,
                string varCode,
                string varDescription,
                string varLegacyCode,
                byte varControlAccountTypeID,
                byte varPostingAccountTypeID,
                string varParticulars,
                bool varAutomaticNumberingSystem,
                out string varGeneralLedgerAccountCode)
        {
            BL_Account.Account.Initialize_ClsACC_MSubledgerAccount();
            return BL_Account.Account.ClsACC_MSubledgerAccount.Insert(Session, varChartofaccountID, varAccountGroupID, varCode, varDescription, varLegacyCode, varControlAccountTypeID, varPostingAccountTypeID, varParticulars, varAutomaticNumberingSystem, out varGeneralLedgerAccountCode);
        }

        [WebMethod]
        public int Acc_MSubledgerAccount_Update
            (int varSubLedgerAccountID,
            int varChartofaccountID,
            int varAccountGroupID,
            string varCode,
            string varDescription,
            string varLegacyCode,
            byte varControlAccountTypeID,
            byte varPostingAccountTypeID,
            string varParticulars,
            bool varAutomaticNumberingSystem)
        {
            BL_Account.Account.Initialize_ClsACC_MSubledgerAccount();
            return BL_Account.Account.ClsACC_MSubledgerAccount.Update(Session, varSubLedgerAccountID, varChartofaccountID, varAccountGroupID, varCode, varDescription, varLegacyCode, varControlAccountTypeID, varPostingAccountTypeID, varParticulars, varAutomaticNumberingSystem);
        }

        [WebMethod]
        public int Acc_MSubledgerAccount_Delete
            (int varSubLedgerAccountID)
        {
            BL_Account.Account.Initialize_ClsACC_MSubledgerAccount();
            return BL_Account.Account.ClsACC_MSubledgerAccount.Delete(varSubLedgerAccountID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Acc_MSubledgerAccount_Search
            (
            int varChartofaccountID,
            int varAccountGroupID,
            string varCode,
            string varDescription,
            string varLegacyCode,
            byte varControlAccountTypeID,
            byte varPostingAccountTypeID,
            string varParticulars,
            bool varForQuickSearch,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter)
        {

            BL_Account.Account.Initialize_ClsACC_MSubledgerAccount();
            return BL_Account.Account.ClsACC_MSubledgerAccount.Search(Session, varChartofaccountID, varAccountGroupID, varCode, varDescription, varLegacyCode, varControlAccountTypeID, varPostingAccountTypeID, varParticulars, varForQuickSearch, out returnDataSet, out returnDataAdapter);

        }

        #endregion

        #region Acc_MToleranceGroup
        [WebMethod]
        public int Acc_MToleranceGroup_Insert
            (
                string varCode,
                string varDescription,
                decimal varGainAmount,
                decimal varGainPercentage,
                decimal varGainAdjustmentDiscount,
                decimal varLossAmount,
                decimal varLossPercentage,
                decimal varLossAdjustmentDiscount,
                decimal varRevenueAmount,
                decimal varRevenuePercentage,
                decimal varExpenseAmount,
                decimal varExpensePercentage,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                out string varPayTermCode
            )
        {
            BL_Account.Account.Initialize_ClsAcc_MToleranceGroup();
            return BL_Account.Account.ClsAcc_MToleranceGroup.Insert(Session,
            varCode, varDescription, varGainAmount, varGainPercentage, varGainAdjustmentDiscount, varLossAmount, varLossPercentage,
            varLossAdjustmentDiscount, varRevenueAmount, varRevenuePercentage, varExpenseAmount, varExpensePercentage, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information, out varPayTermCode);
        }

        [WebMethod]
        public int Acc_MToleranceGroup_Update
            (
                int varToleranceGroupID,
                string varCode,
                string varDescription,
                decimal varGainAmount,
                decimal varGainPercentage,
                decimal varGainAdjustmentDiscount,
                decimal varLossAmount,
                decimal varLossPercentage,
                decimal varLossAdjustmentDiscount,
                decimal varRevenueAmount,
                decimal varRevenuePercentage,
                decimal varExpenseAmount,
                decimal varExpensePercentage,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_LanguageSetting_Information
            )
        {
            BL_Account.Account.Initialize_ClsAcc_MToleranceGroup();
            return BL_Account.Account.ClsAcc_MToleranceGroup.Update(Session, varToleranceGroupID, varCode, varDescription,
            varGainAmount, varGainPercentage, varGainAdjustmentDiscount, varLossAmount, varLossPercentage, varLossAdjustmentDiscount,
            varRevenueAmount, varRevenuePercentage, varExpenseAmount, varExpensePercentage, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int Acc_MToleranceGroup_Delete
            (int varToleranceGroupID)
        {
            BL_Account.Account.Initialize_ClsAcc_MToleranceGroup();
            return BL_Account.Account.ClsAcc_MToleranceGroup.Delete(varToleranceGroupID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Acc_MToleranceGroup_Search
            (
                int varToleranceGroupID,
                string varCode,
                string varDescription,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {

            BL_Account.Account.Initialize_ClsAcc_MToleranceGroup();
            return BL_Account.Account.ClsAcc_MToleranceGroup.Search(Session, varToleranceGroupID, varCode,
            varDescription, out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Acc_MToleranceGroup_QuickSearch
            (
                int varToleranceGroupID,
                int varCompanyID,
                string varCodeDescription,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Account.Account.Initialize_ClsAcc_MToleranceGroup();
            return BL_Account.Account.ClsAcc_MToleranceGroup.QuickSearch(Session, varToleranceGroupID, varCompanyID, varCodeDescription, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        #endregion

        #region FI_ACC_MTCD

        [WebMethod]
        public int FI_ACC_MTCD_Insert
            (
                byte varStatusID,
                int varParentTCDID,
                byte varTCDTaxCategoryID,
                byte varTCDSubCategoryID,
                string varCode,
                string varDescription,
                string varReversalDescription,
                bool varDeactivate,
                byte varTCDTypeID,
                byte varAmendmentNo,
                byte varTCDBasisID,
                byte varTCDAppliedOnID,
                byte varTCDAccountRuleID,
                bool varIsFixed,
                byte varCalculationTypeID,
                bool varHasEffectOnNetRate,
                bool varSupplierIsMandatory,
                decimal varValue,
                byte varRoundTypeID,
                bool varSlabBased,
                byte varSlabBasisID,
                string varRemark,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_TCDSlabDetail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                bool varAmend,
                bool varAuthorize,
                out string varTCDCode,
                out int varTCDID,
                out int varOutPutParentTCDID
                )
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MTCD();
            return BL_Account.Account.ClsFI_ACC_MTCD.Insert(Session, varStatusID, varParentTCDID, varTCDTaxCategoryID, varTCDSubCategoryID, varCode, varDescription, varReversalDescription, varDeactivate, varTCDTypeID, varAmendmentNo, varTCDBasisID, varTCDAppliedOnID, varTCDAccountRuleID, varIsFixed, varCalculationTypeID, varHasEffectOnNetRate, varSupplierIsMandatory, varValue, varRoundTypeID, varSlabBased, varSlabBasisID, varRemark, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_TCDSlabDetail_Information, SQL_MyDataSet_LanguageSetting_Information, varAmend, varAuthorize, out varTCDCode, out varTCDID, out varOutPutParentTCDID);
        }

        [WebMethod]
        public int FI_ACC_MTCD_Update
            (
                int varTCDID,
                int varParentTCDID,
                byte varTCDTaxCategoryID,
                byte varTCDSubCategoryID,
                string varCode,
                string varDescription,
                string varReversalDescription,
                bool varDeactivate,
                byte varTCDTypeID,
                byte varTCDBasisID,
                byte varTCDAppliedOnID,
                byte varTCDAccountRuleID,
                bool varIsFixed,
                byte varCalculationTypeID,
                bool varHasEffectOnNetRate,
                bool varSupplierIsMandatory,
                decimal varValue,
                byte varRoundTypeID,
                bool varSlabBased,
                byte varSlabBasisID,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varUpdateReferenceData_Slab,
                bool varUpdateReferenceData_Detail,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_TCDSlabDetail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                bool varAuthorize
            )
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MTCD();
            return BL_Account.Account.ClsFI_ACC_MTCD.Update(Session, varTCDID, varParentTCDID, varTCDTaxCategoryID, varTCDSubCategoryID, varCode, varDescription, varReversalDescription, varDeactivate, varTCDTypeID, varTCDBasisID, varTCDAppliedOnID, varTCDAccountRuleID, varIsFixed, varCalculationTypeID, varHasEffectOnNetRate, varSupplierIsMandatory, varValue, varRoundTypeID, varSlabBased, varSlabBasisID, varRemark, varAutomaticNumberingSystem, varUpdateReferenceData_Slab, varUpdateReferenceData_Detail, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_TCDSlabDetail_Information, SQL_MyDataSet_LanguageSetting_Information, varAuthorize);
        }

        [WebMethod]
        public int FI_ACC_MTCD_Delete
            (int varTCDID, int varParentTCDID)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MTCD();
            return BL_Account.Account.ClsFI_ACC_MTCD.Delete(varTCDID, varParentTCDID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_MTCD_Search
            (
                int varTCDID,
                byte varStatusID,
                byte varTCDTaxCategoryID,
                byte varTCDSubCategoryID,
                string varCode,
                string varDescription,
                string varReversalDescription,
                byte varTCDTypeID,
                byte varAmendmentNo,
                bool varAmendmentWise,
                byte varTCDBasisID,
                byte varTCDAppliedOnID,
                byte varTCDAccountRuleID,
                byte varCalculationTypeID,
                string varRemark,
                bool varDeactivate,
                bool varShowAll,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {

            BL_Account.Account.Initialize_ClsFI_ACC_MTCD();
            return BL_Account.Account.ClsFI_ACC_MTCD.Search(Session, varTCDID, varStatusID, varTCDTaxCategoryID, varTCDSubCategoryID, varCode, varDescription, varReversalDescription, varTCDTypeID, varAmendmentNo, varAmendmentWise, varTCDBasisID, varTCDAppliedOnID, varTCDAccountRuleID, varCalculationTypeID, varRemark, varDeactivate, varShowAll, out returnDataSet, out returnDataAdapter);

        }
        [WebMethod]
        public DataSet FI_ACC_MTCD_Search_Detail_Information
            (
            int varTCDID)
        {
            DataSet Sql_MyDataSet;
            BL_Account.Account.Initialize_ClsFI_ACC_MTCD();
            Sql_MyDataSet = Sql_MyDataSet = BL_Account.Account.ClsFI_ACC_MTCD.Search_Detail_Information(Session, varTCDID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_MTCD_QuickSearch
            (
                int varParentTCDID,
                int varTCDID,
                string varCodeDescription,
                byte varTCDTypeID,
                bool varDeactivate,
                bool varShowAll,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MTCD();
            return BL_Account.Account.ClsFI_ACC_MTCD.QuickSearch(Session, varParentTCDID, varTCDID, varCodeDescription, varTCDTypeID, varDeactivate, varShowAll, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public byte Check_FI_ACC_MTCD(int varParentTCDID)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MTCD();
            return BL_Account.Account.ClsFI_ACC_MTCD.Check_FI_ACC_MTCD(varParentTCDID);
        }

        #endregion

        #region FI_ACC_MTCDSlabDetail

        [WebMethod]
        public int FI_ACC_MTCDSlabDetail_Insert
            (
                byte varStatusID,
                int varTCDID,
                byte varTCDSlabBasisID,
                int varUOMID,
                byte varVersionNo,
                DateTime varEffectiveFrom,
                DateTime varEffectiveTo,
                DataSet SQL_MyDataSet_Detail_Information,
                out int varTCDSlabID)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MTCDSlabDetail();
            return BL_Account.Account.ClsFI_ACC_MTCDSlabDetail.Insert(Session, varStatusID, varTCDID, varTCDSlabBasisID, varUOMID, varVersionNo, varEffectiveFrom, varEffectiveTo, SQL_MyDataSet_Detail_Information, out varTCDSlabID);
        }

        [WebMethod]
        public int FI_ACC_MTCDSlabDetail_Update
            (
               int varTCDSlabID,
                int varTCDID,
                byte varTCDSlabBasisID,
                int varUOMID,
                byte varVersionNo,
                DateTime varEffectiveFrom,
                DateTime varEffectiveTo,
                bool FromAutorize,
                DataSet SQL_MyDataSet_Detail_Information
            )
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MTCDSlabDetail();
            return BL_Account.Account.ClsFI_ACC_MTCDSlabDetail.Update(Session, varTCDSlabID, varTCDID, varTCDSlabBasisID, varUOMID, varVersionNo, varEffectiveFrom, varEffectiveTo, FromAutorize, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public int FI_ACC_MTCDSlabDetail_Delete
            (int varTCDSlabID)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MTCDSlabDetail();
            return BL_Account.Account.ClsFI_ACC_MTCDSlabDetail.Delete(varTCDSlabID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_MTCDSlabDetail_Search
            (
                int varTCDID,
                int varVersionNo,
                bool varVersionNoWise,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {

            BL_Account.Account.Initialize_ClsFI_ACC_MTCDSlabDetail();
            return BL_Account.Account.ClsFI_ACC_MTCDSlabDetail.Search(Session, varTCDID, varVersionNo, varVersionNoWise, out returnDataSet, out returnDataAdapter);

        }
        [WebMethod]
        public DataSet FI_ACC_MTCDSlabDetail_Search_Detail_Information
            (int varTCDID)
        {
            DataSet Sql_MyDataSet;
            BL_Account.Account.Initialize_ClsFI_ACC_MTCDSlabDetail();
            Sql_MyDataSet = Sql_MyDataSet = BL_Account.Account.ClsFI_ACC_MTCDSlabDetail.Search_Detail_Information(Session, varTCDID);
            return Sql_MyDataSet;
        }


        #endregion

        #region FI_ACC_MGroupTCDDetail

        [WebMethod]
        public int FI_ACC_MGroupTCDDetail_Insert
            (
               string varCode,
               string varDescription,
               bool varDeactivate,
               bool varIsForOverhead,
               bool varAutomaticNumberingSystem,
               DataSet SQL_MyDataSet_Detail_Information,
               DataSet SQL_MyDataSet_Language_Information,
               out string varGroupTCDCode)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MGroupTCDDetail();
            return BL_Account.Account.ClsFI_ACC_MGroupTCDDetail.Insert(Session, varCode, varDescription, varDeactivate, varIsForOverhead, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_Language_Information, out varGroupTCDCode);

        }

        [WebMethod]
        public int FI_ACC_MGroupTCDDetail_Update
            (
            int varGroupTCDID,
           string varCode,
           string varDescription,
           bool varDeactivate,
           bool varAutomaticNumberingSystem,
           DataSet SQL_MyDataSet_Detail_Information,
           DataSet SQL_MyDataSet_Language_Information)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MGroupTCDDetail();
            return BL_Account.Account.ClsFI_ACC_MGroupTCDDetail.Update(Session, varGroupTCDID, varCode, varDescription, varDeactivate, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_Language_Information);

        }

        [WebMethod]
        public int FI_ACC_MGroupTCDDetail_Delete
            (int varGroupTCDCodeID)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MGroupTCDDetail();
            return BL_Account.Account.ClsFI_ACC_MGroupTCDDetail.Delete(varGroupTCDCodeID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_MGroupTCDDetail_Search
        (
           string varCode,
           string varDescription,
           bool varDeactivate,
           bool varIsForOverhead,
           bool varShowAll,
           out DataSet returnDataSet,
           out SqlDataAdapter returnDataAdapter)
        {

            BL_Account.Account.Initialize_ClsFI_ACC_MGroupTCDDetail();
            return BL_Account.Account.ClsFI_ACC_MGroupTCDDetail.Search(Session, varCode, varDescription, varDeactivate, varIsForOverhead, varShowAll, out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        //Admin_Muser_companyorganizationunit_search
        public DataSet FI_ACC_MGroupTCDDetail_Search_Detail_Information
            (
               int varGroupTCDID
            )
        {
            DataSet Sql_MyDataSet;
            BL_Account.Account.Initialize_ClsFI_ACC_MGroupTCDDetail();
            Sql_MyDataSet = BL_Account.Account.ClsFI_ACC_MGroupTCDDetail.Search_Detail_Information(Session, varGroupTCDID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_MGroupTCDDetail_QuickSearch
        (
                int varGroupTCDID,
                string varCodeDescription,
                bool varDeactivate,
                bool varShowAll,
                byte varSituationID,
               out DataSet returnDataSet,
               out SqlDataAdapter returnDataAdapter)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MGroupTCDDetail();
            return BL_Account.Account.ClsFI_ACC_MGroupTCDDetail.QuickSearch(Session, varGroupTCDID, varCodeDescription, varDeactivate, varShowAll, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public bool Check_FI_acc_mgrouptcd_Deactivate
            (
              int varGroupTCDID

            )
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MGroupTCDDetail();
            return BL_Account.Account.ClsFI_ACC_MGroupTCDDetail.Check_FI_acc_mgrouptcd_Deactivated(varGroupTCDID);
        }


        #endregion

        #region PM_acc_tsupplierdebitcreditnote

        [WebMethod]
        public int PM_acc_tsupplierdebitcreditnote_Insert
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varOrganizationUnitID,
                byte varStatusID,
                short varSupplierCreditDebitSoftwareSubComponentID,
                int varNumberingsystemID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                bool varAutoAdjust,
                string varReversalTransactionNumber,
                DateTime varReversalTransactionDate,
                int varPurposeUserDefineTypeID,
                int varSupplierNoteTypeUserDefineTypeID,
                byte varOnetimeRegularID,
                int varSupplierID,
                string varSupplierName,
                string varSupplierNoteNumber,
                DateTime varSupplierNoteDate,
                byte varCurrencyID,
                decimal varExchangeRate,
                int varPayTermID,
                //byte varPaymentReceiptModeID,
                //byte varRoundTypeID,
                string varRemark,
                string varReversalRemark,
                decimal varAmount,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                int varPurchaseCategoryID,
            decimal varBaseAmount,
                decimal varTaxChargesAmount,
                decimal varDiscountAmount,
                decimal varNetAmount,
            decimal varAdjustmentAmount,
                DataSet SQL_MyDataSet_Detail_Information,
            DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_CostCenterDetail_Information,
                out string varSupplierDebitCreditTransactionNumber
            )
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TSupplierDebitCreditNote();
            return BL_Account.Account.ClsPM_ACC_TSupplierDebitCreditNote.Insert(Session,
                (short)varSoftwareSubComponentID, varOrganizationUnitID, varStatusID,
                varSupplierCreditDebitSoftwareSubComponentID, varNumberingsystemID, varTransactionNumber,
                varTransactionDate, varReferenceEntryNumber, varEntryDate, varAutoAdjust, varPurposeUserDefineTypeID, varSupplierNoteTypeUserDefineTypeID,
                varOnetimeRegularID, varSupplierID, varSupplierName, varSupplierNoteNumber, varSupplierNoteDate, varCurrencyID,
                varExchangeRate, varPayTermID, varRemark, varAmount, varAutomaticNumberingSystem, varIsAuthorize, varPurchaseCategoryID, varBaseAmount, varTaxChargesAmount, varDiscountAmount, varNetAmount, varAdjustmentAmount,
                SQL_MyDataSet_Detail_Information, SQL_MyDataSet_InvoiceTCDDetail_Information,
                SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_CostCenterDetail_Information, out varSupplierDebitCreditTransactionNumber);
        }

        [WebMethod]
        public int PM_acc_tsupplierdebitcreditnote_Update
            (
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varSupplierDebitCreditNoteID,
                int varReferenceID,
                short varStatusID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varPurposeUserDefineTypeID,
                int varSupplierNoteTypeUserDefineTypeID,
                bool varAutoAdjust,
                int varOnetimeRegularID,
                int varSupplierID,
                string varSupplierName,
                string varSupplierNoteNumber,
                DateTime varSupplierNoteDate,
                byte varCurrencyID,
                decimal varExchangeRate,
                int varPayTermID,
                // byte varPaymentReceiptModeID,
                //byte varRoundTypeID,
                decimal varAmount,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                bool varUpdateReferenceData,
                int varPurchaseCategoryID,
            decimal varBaseAmount,
                decimal varTaxChargesAmount,
                decimal varDiscountAmount,
                decimal varNetAmount,
            decimal varAdjustmentAmount,
            DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_CostCenterDetail_Information,
                int varSupplierCreditDebitSoftwareSubComponentID
            )
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TSupplierDebitCreditNote();
            return BL_Account.Account.ClsPM_ACC_TSupplierDebitCreditNote.Update(Session,
                (short)varSoftwareSubComponentID, varSupplierDebitCreditNoteID, varReferenceID, varStatusID,
                varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate,
                varPurposeUserDefineTypeID, varSupplierNoteTypeUserDefineTypeID, varAutoAdjust, varOnetimeRegularID,
                varSupplierID, varSupplierName, varSupplierNoteNumber, varSupplierNoteDate, varCurrencyID, varExchangeRate,
                varPayTermID, varAmount, varRemark,
                varAutomaticNumberingSystem, varIsAuthorize, varUpdateReferenceData, varPurchaseCategoryID,
                varBaseAmount, varTaxChargesAmount, varDiscountAmount, varNetAmount, varAdjustmentAmount, SQL_MyDataSet_InvoiceTCDDetail_Information, SQL_MyDataSet_Detail_Information,
                SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_CostCenterDetail_Information, varSupplierCreditDebitSoftwareSubComponentID);
        }

        [WebMethod]
        public int PM_acc_tsupplierdebitcreditnote_Delete
            (int varDeletedCreditDebitID,
            int varReferenceID)
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TSupplierDebitCreditNote();
            return BL_Account.Account.ClsPM_ACC_TSupplierDebitCreditNote.Delete(varDeletedCreditDebitID, varReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PM_acc_tsupplierdebitcreditnote_Search
            (
                int varCompanyID,
                int varOrganizationUnitID,
                int varSupplierDebitCreditNoteID,
                int varReferenceID,
                byte varStatusID,
                short varSupplierCreditDebitSoftwareSubComponentID,
                int varNumberingsystemID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                string varReversalTransactionNumber,
                DateTime varReversalTransactionDate,
                int varPurposeUserDefineTypeID,
                int varSupplierNoteTypeUserDefineTypeID,
                int varOnetimeRegularID,
                int varSupplierID,
                string varSupplierName,
                string varSupplierNoteNumber,
                DateTime varSupplierNoteDate,
                byte varCurrencyID,
                int varPayTermID,
                //byte varPaymentReceiptModeID,
                //byte varRoundTypeID,
                string varRemark,
                string varReversalRemark,
                int varPurchaseCategoryID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {

            BL_Account.Account.Initialize_ClsPM_ACC_TSupplierDebitCreditNote();
            return BL_Account.Account.ClsPM_ACC_TSupplierDebitCreditNote.Search(Session,
                varCompanyID, varOrganizationUnitID, varSupplierDebitCreditNoteID,
                varReferenceID, varStatusID, varSupplierCreditDebitSoftwareSubComponentID, varNumberingsystemID,
                varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate,
                varReversalTransactionNumber, varReversalTransactionDate, varPurposeUserDefineTypeID,
                varSupplierNoteTypeUserDefineTypeID, varOnetimeRegularID, varSupplierID, varSupplierName, varSupplierNoteNumber, varSupplierNoteDate,
                varCurrencyID, varPayTermID,
                varRemark, varReversalRemark, varPurchaseCategoryID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PM_acc_tsupplierdebitcreditnote_Search_Detail_Information
            (
                int varSupplierDebitCreditNoteDetailID,
                int varReferenceID,
                short varSupplierCreditDebitSoftwareSubComponentID,
                int varSupplierDebitCreditNoteID,
                byte varOneTimeRegularID,
                int varSupplierID,
                string varSupplier,
            short varRefDocSoftwareSubcomponentID,
                string varFromRefDocNo,
                string varToRefDocNo,
                DateTime varFromRefDocDate,
                DateTime varToRefDocDate,
                byte varCurrencyID,
                decimal varFromDocAmount,
                decimal varToDocAmount,
                int varDefaultGeneralLedgerAccountID,
                bool varAutoAdjust,
                byte varSituationID,
                string varSupplierinvno,
                DataSet varDataSet,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {
            //DataSet Sql_MyDataSet;
            BL_Account.Account.Initialize_ClsPM_ACC_TSupplierDebitCreditNote();
            return BL_Account.Account.ClsPM_ACC_TSupplierDebitCreditNote.Search_Detail_Information(Session, varSupplierDebitCreditNoteDetailID, varReferenceID, varSupplierDebitCreditNoteID, varSupplierCreditDebitSoftwareSubComponentID, varRefDocSoftwareSubcomponentID, varOneTimeRegularID, varSupplierID, varSupplier, varFromRefDocNo, varToRefDocNo, varFromRefDocDate, varToRefDocDate, varCurrencyID, varFromDocAmount, varToDocAmount, varDefaultGeneralLedgerAccountID, varAutoAdjust, varSituationID, varSupplierinvno, varDataSet, out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        public byte PM_ACC_TSupplierDebitCreditNote_SavingValidations
            (
            int varOrganizationUnitID,
            DateTime varTransactionDate,
                int varParentPaytermID,
                int varPaytermID,
                int varSupplierID,
                int varReferenceID,
                byte varCurrencyID,
                byte varOneTimeRegularID,
                int varSupplierNoteTypeID,
                int varPurposeTypeID,
                int varCompanyID,
                decimal varExchangeRate,
                int varPageOrganizationUnitID
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Account.Account.Initialize_ClsPM_ACC_TSupplierDebitCreditNote();
            BL_Account.Account.Initialize_ClsACC_MPayTerm();
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier();
            BL_Admin.Admin.Initialize_ClsAdmin_MUserDefinedType();
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();
            BL_Admin.Admin.Initialize_ClsAdmin_MCompany();
            //BL_Admin.Admin.ClsAdmin_MCompany();
            BL_Account.Account.Initialize_ClsFI_ACC_MExchangeRate();

            if (varCompanyID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MCompany.Check_Admin_MCompany_Deactivate(varCompanyID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company;
                }
            }

            if (varOrganizationUnitID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_LO_morganizationunit_deactivate(varOrganizationUnitID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix;
                }
            }
            if (varPaytermID != 0)
            {
                if (BL_Account.Account.ClsACC_MPayTerm.Check_Acc_mpayterm_Deactivated(varParentPaytermID, varPaytermID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine;
                }
            }


            //newly added
            //if (varSupplierID != 0)
            //{
            //    if (BL_MaterialManagement.MaterialManagement.ClsMM_MSupplier.Check_MM_MSupplier_Deactivated(objLogin_Information.LoginCompanyID, varSupplierID) == true)
            //    {
            //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne;
            //    }
            //}
            //pending
            if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MSupplierGroupAccountDefination), varSupplierID, varReferenceID, 0, 0, 0, 0, varCurrencyID, varOneTimeRegularID, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Supplier_Payable_Account), 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFour;
            }

            //newlyadded
            if (varPurposeTypeID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MUserDefinedType.Check_UserDefineType_Deactivate((short)BL_Common.Common.Enum_SoftwareSubComponent.SupplierDebitCreditNote_Purpose, varPurposeTypeID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo;
                }
            }
            //newlyadded
            if (varSupplierNoteTypeID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MUserDefinedType.Check_UserDefineType_Deactivate((short)BL_Common.Common.Enum_SoftwareSubComponent.SupplierDebitCreditNote_SupplierNoteType, varSupplierNoteTypeID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyThree;
                }
            }

            int varError_Number = 0;
            decimal ActualExchangeRate, varToleranceLimit, varTolerancePercentage;

            varError_Number = BL_Account.Account.ClsFI_ACC_MExchangeRate.Get_ExchangeRateDetail(Session, varTransactionDate, varCurrencyID, out ActualExchangeRate, out varTolerancePercentage, out varToleranceLimit);

            if ((varToleranceLimit != 0) || (varTolerancePercentage != 0))
            {
                if (varToleranceLimit != 0)
                {
                    if ((Convert.ToDecimal(varExchangeRate) > (ActualExchangeRate + varToleranceLimit)) || (Convert.ToDecimal(varExchangeRate) < (ActualExchangeRate - varToleranceLimit)))
                    {
                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ExchangeRate_OutSideToleranceLimit;
                    }
                }
                else
                {
                    if ((Convert.ToDecimal(varExchangeRate) > (((ActualExchangeRate / 100) * varTolerancePercentage) + ActualExchangeRate)) || (Convert.ToDecimal(varExchangeRate) < ((ActualExchangeRate - (ActualExchangeRate / 100) * varTolerancePercentage))))
                    {
                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ExchangeRate_OutSideTolerancePercent;
                    }
                }
            }

            return 0;
        }


        [WebMethod]
        public byte PM_ACC_TSupplierDebitCreditNote_SavingValidations_Detail
            (
            DateTime varTransactionDate,
            short varSupplierCreditDebitSoftwareSubComponentID,
            short varRefDocSoftwaresubcomponentID,
            int varRefDocID,
            int varRefDocReferenceID,
            decimal varRefDocAmount,
            decimal varDebitCreditNoteAmount,
            short varNoteType,
            int varReferenceID,
            byte varCurrencyID,
            int varGeneralLedgerID,
            int varCompanyID,
            byte varStatusID,
            byte varSituationID,//used in check function
            int varPageOrganizationUnitID
            )
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TSupplierDebitCreditNote();
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();
            byte varReturnValue = 0;
            //pending
            //if (varNoteType == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitNote))
            //{
            //    if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MExpenseType, varRefDocID, varReferenceID, 0, 0, 0, 0, varCurrencyID, 0, varTransactionDate, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
            //    {
            //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortySeven;
            //    }

            //}
            //else if (varNoteType == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierCreditNote))
            //{
            //    if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MExpenseType, varRefDocID, varReferenceID, 0, 0, 0, 0, varCurrencyID, 0, varTransactionDate, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
            //    {
            //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortySeven;
            //    }
            //}



            //GL Checking
            if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, varGeneralLedgerID, 0, 0, varReferenceID, 0, varCompanyID, 0, 0, varCurrencyID, 0, varTransactionDate, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Four), varPageOrganizationUnitID) == Convert.ToByte(BL_Common.Common.Enum_SituationID.Three))
            {
                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Account_NotAllowed_ForSelectedCurrency;
            }
            if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, varGeneralLedgerID, 0, 0, varReferenceID, 0, varCompanyID, 0, 0, varCurrencyID, 0, varTransactionDate, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Four), varPageOrganizationUnitID) == Convert.ToByte(BL_Common.Common.Enum_SituationID.Two))
            {
                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Account_InvalidUserRights;
            }
            if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, varGeneralLedgerID, 0, 0, varReferenceID, 0, varCompanyID, 0, 0, varCurrencyID, 0, varTransactionDate, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Five), varPageOrganizationUnitID) == Convert.ToByte(BL_Common.Common.Enum_SituationID.Four))
            {
                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_General_Ledger_Account;
            }
            //GL Checking Ends

            if (varRefDocSoftwaresubcomponentID != 0)
            {
                varReturnValue = BL_Account.Account.ClsPM_ACC_TSupplierDebitCreditNote.check_PM_ACC_TSupplierDebitCreditNote_RefDocNo_Deactivate(varSupplierCreditDebitSoftwareSubComponentID, varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, varRefDocAmount, varDebitCreditNoteAmount, varSituationID);
                if (varReturnValue != 0)
                {
                    return varReturnValue;
                }
            }

            //For Gl Checking [Income/Expense]
            if (varNoteType == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitNote))
            {
                //if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, varGeneralLedgerID, 0, 0, 0, 0, 0, 0, 0, 0, 0, varTransactionDate, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Six)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.Five))
                if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, varGeneralLedgerID, 0, 0, 0, 0, 0, 0, 0, 0, 0, varTransactionDate, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Six), varPageOrganizationUnitID) == Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.Others))
                {
                    //Income Error
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySeven;
                }
            }
            if (varNoteType == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierCreditNote))
            {
                //if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, varGeneralLedgerID, 0, 0, 0, 0, 0, 0, 0, 0, 0, varTransactionDate, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Seven)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.Six))
                if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, varGeneralLedgerID, 0, 0, 0, 0, 0, 0, 0, 0, 0, varTransactionDate, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Seven), varPageOrganizationUnitID) == Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.Others))
                {
                    //Expense Error
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySix;
                }
            }
            if (varStatusID == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse))
            {
                if (varRefDocSoftwaresubcomponentID != 0)
                {
                    varReturnValue = BL_Account.Account.ClsPM_ACC_TSupplierDebitCreditNote.check_PM_ACC_TSupplierDebitCreditNote_RefDocNo_Deactivate(varSupplierCreditDebitSoftwareSubComponentID, varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, varRefDocAmount, varDebitCreditNoteAmount, varSituationID);
                    if (varReturnValue != 0)
                    {
                        return varReturnValue;
                    }
                }
            }
            return 0;
        }

        [WebMethod]
        public string PM_ACC_TSupplierDebitCreditNote_SavingValidations_Detail_Delete
            (
            DateTime varTransactionDate,
            short varSupplierCreditDebitSoftwareSubComponentID,
            short varRefDocSoftwaresubcomponentID,
            int varRefDocID,
            int varRefDocReferenceID,
            decimal varRefDocAmount,
            decimal varDebitCreditNoteAmount,
            short varNoteType,
            int varReferenceID,
            byte varCurrencyID,
            int varGeneralLedgerID,
            int varCompanyID,
            byte varStatusID,
            byte varSituationID//used in check function
            )
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TSupplierDebitCreditNote();
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();
            string varReturnValue = "";


            if (varRefDocSoftwaresubcomponentID != 0)
            {
                varReturnValue = BL_Account.Account.ClsPM_ACC_TSupplierDebitCreditNote.check_PM_ACC_TSupplierDebitCreditNote_RefDocNo_Deactivate_Delete(varSupplierCreditDebitSoftwareSubComponentID, varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, varRefDocAmount, varDebitCreditNoteAmount, varSituationID);
                if (varReturnValue != "")
                {
                    return varReturnValue;
                }
            }

            if (varStatusID == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse))
            {
                if (varRefDocSoftwaresubcomponentID != 0)
                {
                    varReturnValue = BL_Account.Account.ClsPM_ACC_TSupplierDebitCreditNote.check_PM_ACC_TSupplierDebitCreditNote_RefDocNo_Deactivate_Delete(varSupplierCreditDebitSoftwareSubComponentID, varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, varRefDocAmount, varDebitCreditNoteAmount, varSituationID);
                    if (varReturnValue != "")
                    {
                        return varReturnValue;
                    }
                }
            }
            return varReturnValue;
        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PM_ACC_TSupplierdebitcreditnote_QuickSearch
            (
                int varCompanyID,
                int varOrganizationUnitID,
                int varSupplierDebitCreditNoteID,
            int varReferenceID,
                byte varStatusID,
                int varPurchasingOrganizationID,
                short varSupplierCreditDebitSoftwareSubComponentID,
                string varTransactionnumber,
                int varOnetimeRegularID,
                int varSupplierID,
                string varSupplierName,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TSupplierDebitCreditNote();
            return BL_Account.Account.ClsPM_ACC_TSupplierDebitCreditNote.QuickSearch(Session, varCompanyID, varOrganizationUnitID,
                varSupplierDebitCreditNoteID, varReferenceID, varStatusID, varPurchasingOrganizationID, varSupplierCreditDebitSoftwareSubComponentID,
                varTransactionnumber, varOnetimeRegularID, varSupplierID, varSupplierName, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        #endregion

        #region RM_ACC_TCustomerDirectInvoice

        [WebMethod]
        public int RM_ACC_TCustomerDirectInvoice_Insert
            (
                int varOrganizationUnitID,
                int varSalesOrganizationID,
                int varDistributionChannelID,
                byte varStatusID,
                short varCustomerInvoiceCategorySoftwareSubComponentID,
                int varPurchaseCategoryID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                string varReversalTransactionNumber,
                DateTime varReversalTransactionDate,
                int varSaleTypeGroupID,
                int varSalesPersonEmployeeID,
                string varCustomerInvoiceNo,
                byte varOnetimeRegularID,
                int varCustomerID,
                int varBillingAddressClassManagementID,
                string varCustomerName,
                string varContactPerson,
                int varCustomerBranchID,
                byte varCurrencyID,
                decimal varExchangeRate,
                byte varRoundTypeID,
                byte varPenaltyTypeID,
                int varPenaltySalesPersonEmployeeID,
                decimal varPenaltyAmount,
                DateTime varPaymentDueDate,
                decimal varAmount,
                decimal varTCDAmount,
                decimal varTCDDiscountAmount,
                decimal varItemTCDAmount,
                decimal varItemTCDDiscountAmount,
                decimal varAdjustmentAmount,
                decimal varSuspenseAmount,
                decimal varOtherTCDAmount,
                int varPayTermID,
                int varGroupTCDID,
                int varOtherGroupTCDID,
                short varRefDocSoftwaresubcomponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                string varModeOfShipment,
                string varPlaceOrPortOfLoading,
                string varPortOfDestination,
                string varFinalDestination,
                string varTypesOfGoods,
                int varBankDetailID,
                decimal varNetWeight,
                decimal varGrossWeight,
                int varManufacturerSupplierID,
                bool varShipperAsManufacturer,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
                DataSet SQL_MyDataSet_InvoiceOtherTCDDetail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_AddressDetail_Information,
                out string varCustomerOrderInvoiceTransactionNumber,
                out int varCustomerDirectInvoiceID,
                out int varCustomerDirectInvoiceReferenceID,
                decimal varGSTAmount,
                int SaleOrderSourceID,
                string SaleOrderNo,
                decimal varGSTAmount_SC_IGST,
                decimal varGSTAmount_SC_CGST,
                decimal varGSTAmount_SC_SGST

            )
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TCustomerDirectInvoice();
            return BL_Account.Account.ClsRM_ACC_TCustomerDirectInvoice.Insert(Session,
                varOrganizationUnitID,
                varSalesOrganizationID,
                varDistributionChannelID,
                varStatusID,
                varCustomerInvoiceCategorySoftwareSubComponentID,
                varPurchaseCategoryID,
                varNumberingsystemID,
                varTransactionnumber,
                varTransactiondate,
                varReferenceEntryNumber,
                varEntryDate,
                varReversalTransactionNumber,
                varReversalTransactionDate,
                varSaleTypeGroupID,
                varSalesPersonEmployeeID,
                varCustomerInvoiceNo,
                varOnetimeRegularID,
                varCustomerID,
                varBillingAddressClassManagementID,
                varCustomerName,
                varContactPerson,
                varCustomerBranchID,
                varCurrencyID,
                varExchangeRate,
                varRoundTypeID,
                varPenaltyTypeID,
                varPenaltySalesPersonEmployeeID,
                varPenaltyAmount,
                varPaymentDueDate,
                varAmount,
                varTCDAmount,
                varTCDDiscountAmount,
                varItemTCDAmount,
                varItemTCDDiscountAmount,
                varAdjustmentAmount,
                varSuspenseAmount,
                varOtherTCDAmount,
                varPayTermID,
                varGroupTCDID,
                varOtherGroupTCDID,
                varRefDocSoftwaresubcomponentID,
                varRefDocID,
                varRefDocReferenceID,
                varRemark,
                varModeOfShipment,
                varPlaceOrPortOfLoading,
                varPortOfDestination,
                varFinalDestination,
                varTypesOfGoods,
                varBankDetailID,
                varNetWeight,
                varGrossWeight,
                varManufacturerSupplierID,
                varShipperAsManufacturer,
                varAutomaticNumberingSystem,
                varIsAuthorize,
                SQL_MyDataSet_Detail_Information,
                SQL_MyDataSet_InvoiceTCDDetail_Information,
                SQL_MyDataSet_InvoiceOtherTCDDetail_Information,
                SQL_MyDataSet_LanguageSetting_Information,
                SQL_MyDataSet_AddressDetail_Information,
                out varCustomerOrderInvoiceTransactionNumber,
                out varCustomerDirectInvoiceID,
                out varCustomerDirectInvoiceReferenceID,
                varGSTAmount,
                 SaleOrderSourceID, SaleOrderNo, varGSTAmount_SC_IGST,varGSTAmount_SC_CGST,varGSTAmount_SC_SGST
                );
        }

        [WebMethod]
        public int RM_ACC_TCustomerDirectInvoice_Update
            (
                int varCustomerDirectInvoiceID,
                int varReferenceID,
                int varPurchaseCategoryID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varSaleTypeGroupID,
                int varSalesPersonEmployeeID,
                string varCustomerInvoiceNo,
                byte varOnetimeRegularID,
                int varCustomerID,
                int varBillingAddressClassManagementID,
                string varCustomerName,
             string varContactPerson,
                int varCustomerBranchID,
                byte varCurrencyID,
                decimal varExchangeRate,
                byte varRoundTypeID,
                byte varPenaltyTypeID,
                int varPenaltySalesPersonEmployeeID,
                decimal varPenaltyAmount,
                DateTime varPaymentDueDate,
                decimal varAmount,
                decimal varTCDAmount,
                decimal varTCDDiscountAmount,
                decimal varItemTCDAmount,
                decimal varItemTCDDiscountAmount,
                decimal varAdjustmentAmount,
                decimal varSuspenseAmount,
                decimal varOtherTCDAmount,
                int varPayTermID,
                int varGroupTCDID,
                int varOtherGroupTCDID,
                short varRefDocSoftwaresubcomponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                string varModeOfShipment,
                string varPlaceOrPortOfLoading,
                string varPortOfDestination,
                string varFinalDestination,
                string varTypesOfGoods,
                int varBankDetailID,
                decimal varNetWeight,
                decimal varGrossWeight,
                int varManufacturerSupplierID,
                bool varShipperAsManufacturer,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varUpdateReferenceData,
                bool varIsAuthorize,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
                DataSet SQL_MyDataSet_InvoiceOtherTCDDetail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_AddressDetail_Information,
                decimal varGSTAmount,
                int SaleOrderSourceID,
                string SaleOrderNo,
                decimal varGSTAmount_SC_IGST,
                decimal varGSTAmount_SC_CGST,
                decimal varGSTAmount_SC_SGST)
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TCustomerDirectInvoice();
            return BL_Account.Account.ClsRM_ACC_TCustomerDirectInvoice.Update(Session, varCustomerDirectInvoiceID,
                varReferenceID,
                varPurchaseCategoryID,
                varTransactionnumber,
                varTransactiondate,
                varReferenceEntryNumber,
                varEntryDate,
                varSaleTypeGroupID,
                varSalesPersonEmployeeID,
                varCustomerInvoiceNo,
                varOnetimeRegularID,
                varCustomerID,
                varBillingAddressClassManagementID,
                varCustomerName,
                varContactPerson,
                varCustomerBranchID,
                varCurrencyID,
                varExchangeRate,
                varRoundTypeID,
                varPenaltyTypeID,
                varPenaltySalesPersonEmployeeID,
                varPenaltyAmount,
                varPaymentDueDate,
                varAmount,
                varTCDAmount,
                varTCDDiscountAmount,
                varItemTCDAmount,
                varItemTCDDiscountAmount,
                varAdjustmentAmount,
                varSuspenseAmount,
                varOtherTCDAmount,
                varPayTermID,
                varGroupTCDID,
                varOtherGroupTCDID,
                varRefDocSoftwaresubcomponentID,
                varRefDocID,
                varRefDocReferenceID,
                varModeOfShipment,
                varPlaceOrPortOfLoading,
                varPortOfDestination,
                varFinalDestination,
                varTypesOfGoods,
                varBankDetailID,
                varNetWeight,
                varGrossWeight,
                varManufacturerSupplierID,
                varShipperAsManufacturer,
                varRemark,
                varAutomaticNumberingSystem,
                varUpdateReferenceData,
                varIsAuthorize,
                SQL_MyDataSet_Detail_Information,
                SQL_MyDataSet_InvoiceTCDDetail_Information,
                SQL_MyDataSet_InvoiceOtherTCDDetail_Information,
                SQL_MyDataSet_LanguageSetting_Information,
                SQL_MyDataSet_AddressDetail_Information,
                varGSTAmount, SaleOrderSourceID, SaleOrderNo, varGSTAmount_SC_IGST,varGSTAmount_SC_CGST,varGSTAmount_SC_CGST);
        }

        [WebMethod]
        public int Delete_Detail_Information_ON_Customer_Chenge
            (int varReferenceID,
             int varDirectSaleID,
            int varDirectSaleDetailID)
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TCustomerDirectInvoice();
            return BL_Account.Account.ClsRM_ACC_TCustomerDirectInvoice.Detail_Information_ON_Customer_Chenge(varReferenceID, varDirectSaleID, varDirectSaleDetailID);
        }

        public int PM_acc_tCustomerDirectInvoice_Delete
            (int varDeletedCreditDebitID,
            int varReferenceID)
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TCustomerDirectInvoice();
            return BL_Account.Account.ClsRM_ACC_TCustomerDirectInvoice.Delete(varDeletedCreditDebitID, varReferenceID);
        }
        [WebMethod]
        public DataSet Get_CalculateGST(int TCDID)
        {
            DataSet Sql_MyDataSet;
            BL_Account.Account.Initialize_ClsRM_ACC_TCustomerDirectInvoice();
            Sql_MyDataSet = BL_Account.Account.ClsRM_ACC_TCustomerDirectInvoice.Get_CalculateGST(TCDID);
            return Sql_MyDataSet;          
            
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful RM_ACC_TCustomerDirectInvoice_Search
            (
                int varOrganizationUnitID,
                 int varSalesOrganizationID,
                int varDistributionChannelID,
                int varCustomerDirectInvoiceID,
                byte varStatusID,
                short varCustomerInvoiceCategorySoftwareSubComponentID,
                int varInvoiceTypeUserDefineTypeID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varSalesTypeID,
                int varSalesPersonEmployeeID,
                string varCustomerInvoiceNo,
                string varReversalTransactionnumber,
                DateTime varReversalTransactiondate,
                byte varOnetimeRegularID,
                int varCustomerID,
                string varCustomerName,
                 string varContactPerson,
                int varCustomerBranchID,
                byte varCurrencyID,
                byte varRoundTypeID,
                byte varPenaltyTypeID,
                int varPenaltySalesPersonEmployeeID,
                DateTime varPaymentDueDate,
                int varPayTermID,
                int varGroupTCDID,
                int varOtherGroupTCDID,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                string varModeOfShipment,
                string varPlaceOrPortOfLoading,
                string varPortOfDestination,
                string varFinalDestination,
                string varTypesOfGoods,
                int varBankDetailID,
                int varManufacturerSupplierID,
                string varRemark,
                string varReversalRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {

            BL_Account.Account.Initialize_ClsRM_ACC_TCustomerDirectInvoice();
            return BL_Account.Account.ClsRM_ACC_TCustomerDirectInvoice.Search(Session, varOrganizationUnitID,
            varSalesOrganizationID,
            varDistributionChannelID,
            varCustomerDirectInvoiceID,
            varStatusID,
            varCustomerInvoiceCategorySoftwareSubComponentID,
            varInvoiceTypeUserDefineTypeID,
            varNumberingsystemID,
            varTransactionnumber,
            varTransactiondate,
            varReferenceEntryNumber,
            varEntryDate,
            varSalesTypeID, varSalesPersonEmployeeID,
            varCustomerInvoiceNo,
            varReversalTransactionnumber,
            varReversalTransactiondate,
            varOnetimeRegularID,
            varCustomerID,
            varCustomerName,
            varContactPerson,
            varCustomerBranchID,
            varCurrencyID,
            varRoundTypeID,
            varPenaltyTypeID,
            varPenaltySalesPersonEmployeeID,
            varPaymentDueDate,
            varPayTermID,
            varGroupTCDID,
            varOtherGroupTCDID,
            varRefDocSoftwareSubComponentID,
            varRefDocID,
            varRefDocReferenceID,
            varModeOfShipment,
            varPlaceOrPortOfLoading,
            varPortOfDestination,
            varFinalDestination,
            varTypesOfGoods,
            varBankDetailID,
            varManufacturerSupplierID,
            varRemark, varReversalRemark,
            out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful RM_ACC_TCustomerDirectInvoice_QuickSearch
            (
                int varCompanyID,
                int varBusinessUnitID,
                int varCustomerDirectInvoiceID,
                short varCustomerInvoiceCategorySoftwareSubComponentID,
                int varReferenceID,
                byte varStatusID,
                string varTransactionnumber,
                byte varOneTimeRegularID,
                int varCustomerID,
                string varCustomer,
                int varGroupSupplierID,
                int varCalendarID,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {

            BL_Account.Account.Initialize_ClsRM_ACC_TCustomerDirectInvoice();
            return BL_Account.Account.ClsRM_ACC_TCustomerDirectInvoice.QuickSearch(Session, varCompanyID, varBusinessUnitID, varCustomerDirectInvoiceID, varCustomerInvoiceCategorySoftwareSubComponentID, varReferenceID, varStatusID,
                varTransactionnumber, varOneTimeRegularID, varCustomerID, varCustomer, varGroupSupplierID, varCalendarID, varSituationID, out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        public DataSet RM_ACC_TCustomerDirectInvoice_Search_Detail_Information
                (
                    int varOrganizationUnitID,
                    int varCustomerDirectInvoiceDetailID,
                    int varReferenceID,
                    int varCustomerDirectInvoiceID,
                    short varRefDocSoftwareSubComponentID,
                    int varRefDocID,
                    int varRefDocReferenceID,
                    byte varSituationID
                )
        {
            DataSet Sql_MyDataSet;
            BL_Account.Account.Initialize_ClsRM_ACC_TCustomerDirectInvoice();
            Sql_MyDataSet = BL_Account.Account.ClsRM_ACC_TCustomerDirectInvoice.Search_Detail_Information(
                Session, varOrganizationUnitID, varCustomerDirectInvoiceDetailID, varReferenceID, varCustomerDirectInvoiceID, varRefDocSoftwareSubComponentID,
                varRefDocID, varRefDocReferenceID, varSituationID);
            return Sql_MyDataSet;
        }





        [WebMethod]
        public byte RM_ACC_TCustomerDirectInvoice_SavingValidations
            (
               int varCustomerDirectInvoiceID,
               int varReferenceID,
               short varRefDocSoftwareSubComponentID,
               int varRefDocID,
               int varRefDocReferenceID,
               int varOrganizationUnitID,
               int varSalesOrganizationID,
               int varDistributionChannelID,
               int varCustomerID,
               int varCompanyID,
               int varPaytermID,
               int varParentPayTermID,
               int varGroupTCDID,
               int varOtherGroupTCDID,
               DateTime varTransactionDate,
               byte varCurrencyID,
               byte varOneTimeRegularID,
               int varInvoiceTypeID,
               int varSalesTypeID,
               short varSoftwaresubcomponentID,
               int varDiscountUserRoleID,
               decimal varTotalInvoiceAmount,
               decimal varTotalDiscountAmount,
               out decimal varValue,
               DataSet SQL_MyDataSet_OtherTCDDetail_Information,
               int varPageOrganizationUnitID
            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomer();
            BL_SalesDistribution.SalesDistribution.Initialize_SD_MSalesOrganization();
            BL_Account.Account.Initialize_ClsFI_ACC_MGroupTCDDetail();
            BL_Account.Account.Initialize_ClsACC_MPayTerm();
            BL_Admin.Admin.Initialize_ClsAdmin_MCompany();
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();
            varValue = 0;
            BL_Admin.Admin.Initialize_ClsAdmin_MRolePrivilege();
            BL_Admin.Admin.Initialize_ClsAdmin_MUserDefinedType();
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MSaleType();
            BL_Account.Account.Initialize_ClsRM_ACC_TCustomerDirectInvoice();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


            if (varCompanyID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MCompany.Check_Admin_MCompany_Deactivate(varCompanyID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company;
                }
            }
            if (varOrganizationUnitID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_LO_morganizationunit_deactivate(varOrganizationUnitID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit;
                }
            }
            if (varSalesOrganizationID != 0)
            {
                if (BL_SalesDistribution.SalesDistribution.ClsSD_MSalesOrganization.Check_SD_MSalesOrganization_Deactivate(varSalesOrganizationID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Sales_Organization;
                }
            }

            if (BL_Account.Account.ClsRM_ACC_TCustomerDirectInvoice.Check_For_RM_ACC_TCustomerDirectInvoice(Session, varCustomerDirectInvoiceID, varReferenceID, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID, 0, 0, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_SixtyThree;
            }

            //if (BL_Admin.Admin.ClsAdmin_MUserDefinedType.Check_UserDefineType_Deactivate(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_InvoiceType), varInvoiceTypeID) == true)
            //{
            //    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifty;
            //}
            if (varSalesTypeID != 0)
            {
                if (BL_SalesDistribution.SalesDistribution.ClsSD_MSaleType.check_SD_MSalesType(varSalesTypeID, objLogin_Information.LoginUserID, varSoftwaresubcomponentID, varCompanyID, varOrganizationUnitID, 0, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyOne;
                }
                if (BL_SalesDistribution.SalesDistribution.ClsSD_MSaleType.check_SD_MSalesType(varSalesTypeID, objLogin_Information.LoginUserID, varSoftwaresubcomponentID, varCompanyID, varOrganizationUnitID, 0, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.Two))
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forty;
                }
            }
            if (varPaytermID != 0)
            {
                if (BL_Account.Account.ClsACC_MPayTerm.Check_Acc_mpayterm_Deactivated(varParentPayTermID, varPaytermID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_PayTerm;
                }
            }
            if (varGroupTCDID != 0)
            {
                if (BL_Account.Account.ClsFI_ACC_MGroupTCDDetail.Check_FI_acc_mgrouptcd_Deactivated(varGroupTCDID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Group_TCD;
                }
                bool varIsValid;
                byte varOutPutSituationID;
                if (varDiscountUserRoleID != 0)
                {
                    BL_Admin.Admin.ClsAdmin_MRolePrivilege.Check_Admin_MRolePrivililege_Discount_Allowed(Session, varSoftwaresubcomponentID, varDiscountUserRoleID, varTotalInvoiceAmount, varTotalDiscountAmount, out varIsValid, out varValue, out varOutPutSituationID);

                    if (varIsValid == false)
                    {
                        switch (varOutPutSituationID)
                        {
                            case (byte)BL_Common.Common.Enum_SituationID.None:
                                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DiscountAmount_exceed;
                            case (byte)BL_Common.Common.Enum_SituationID.One:
                                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DiscountPercentage_Exceed;
                            case (byte)BL_Common.Common.Enum_SituationID.Two:
                                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NotAurhorizedToGiveDiscount;


                        }
                    }
                }
                else
                {
                    BL_Admin.Admin.ClsAdmin_MRolePrivilege.Check_Admin_MRolePrivililege_Discount_Allowed(Session, varSoftwaresubcomponentID, objLogin_Information.LoginRoleID, varTotalInvoiceAmount, varTotalDiscountAmount, out varIsValid, out varValue, out varOutPutSituationID);

                    if (varIsValid == false)
                    {
                        switch (varOutPutSituationID)
                        {
                            case (byte)BL_Common.Common.Enum_SituationID.None:
                                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DiscountAmount_exceed;
                            case (byte)BL_Common.Common.Enum_SituationID.One:
                                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DiscountPercentage_Exceed;
                            case (byte)BL_Common.Common.Enum_SituationID.Two:
                                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NotAurhorizedToGiveDiscount;

                        }
                    }
                }
            }

            if (varOtherGroupTCDID != 0)
            {
                bool varValueProvided = false;
                if (BL_Account.Account.ClsFI_ACC_MGroupTCDDetail.Check_FI_acc_mgrouptcd_Deactivated(varOtherGroupTCDID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyThree;
                }

                if (SQL_MyDataSet_OtherTCDDetail_Information == null && varCustomerDirectInvoiceID == 0)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyFour;
                }
                else if (SQL_MyDataSet_OtherTCDDetail_Information == null && varCustomerDirectInvoiceID != 0)
                {
                    SQL_MyDataSet_OtherTCDDetail_Information = BL_General.General.ClsCommon_TCD_Detail.Search(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice), varCustomerDirectInvoiceID, varReferenceID, varOtherGroupTCDID, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.OTHER), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

                    for (int i = 0; i < SQL_MyDataSet_OtherTCDDetail_Information.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToDecimal(SQL_MyDataSet_OtherTCDDetail_Information.Tables[0].Rows[i]["Percentage"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_OtherTCDDetail_Information.Tables[0].Rows[i]["Percentage"]) != 0 || Convert.ToDecimal(SQL_MyDataSet_OtherTCDDetail_Information.Tables[0].Rows[i]["Amount"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_OtherTCDDetail_Information.Tables[0].Rows[i]["Amount"]) != 0)
                        {
                            varValueProvided = true;
                        }
                        if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCDAccountDefination), Convert.ToInt32(SQL_MyDataSet_OtherTCDDetail_Information.Tables[0].Rows[i]["TCDID"]), varReferenceID, 0, 0, 0, 0, varCurrencyID, 0, varTransactionDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales, (byte)BL_Common.Common.Enum_DebitCredit.Credit, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                        {
                            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_For_UnAvailable_OtherTCDAccount;

                        }
                    }
                }
                else
                {
                    for (int i = 0; i < SQL_MyDataSet_OtherTCDDetail_Information.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToDecimal(SQL_MyDataSet_OtherTCDDetail_Information.Tables[0].Rows[i]["Percentage"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_OtherTCDDetail_Information.Tables[0].Rows[i]["Percentage"]) != 0 || Convert.ToDecimal(SQL_MyDataSet_OtherTCDDetail_Information.Tables[0].Rows[i]["Amount"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_OtherTCDDetail_Information.Tables[0].Rows[i]["Amount"]) != 0)
                        {
                            varValueProvided = true;
                        }
                        if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCDAccountDefination), Convert.ToInt32(SQL_MyDataSet_OtherTCDDetail_Information.Tables[0].Rows[i]["TCDID"]), varReferenceID, 0, 0, 0, 0, varCurrencyID, 0, varTransactionDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales, (byte)BL_Common.Common.Enum_DebitCredit.Credit, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                        {
                            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_For_UnAvailable_OtherTCDAccount;

                        }
                    }
                }
                if (varValueProvided == false)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyFour;
                }
            }
            //   copy
            if (varTotalInvoiceAmount != 0)
            {
                if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MCustomerGroupAccountDefination), varCustomerID, varReferenceID, objLogin_Information.LoginFinancialYearID, varCompanyID, 0, varOrganizationUnitID, varCurrencyID, varOneTimeRegularID, varTransactionDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Customer_Receivable_Account, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyFive;
                }
            }
            //  upto here


            return 0;
        }


        [WebMethod]
        public byte RM_ACC_TCustomerDirectInvoice_SavingValidations_Reverse
            (
               int varCustomerDirectInvoiceID,
               int varReferenceID,
               short varRefDocSoftwareSubComponentID,
               int varRefDocID,
               int varRefDocReferenceID
            )
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TCustomerDirectInvoice();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (BL_Account.Account.ClsRM_ACC_TCustomerDirectInvoice.Check_For_RM_ACC_TCustomerDirectInvoice(Session, varCustomerDirectInvoiceID, varReferenceID, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID, 0, 0, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Three)) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Reference_Found_For_Invoice_Reverse;
            }


            return 0;
        }


        [WebMethod]
        public string RM_ACC_TCustomerDirectInvoice_SavingValidations_Delete
            (
               int varCustomerDirectInvoiceID,
               int varReferenceID,
               short varRefDocSoftwareSubComponentID,
               int varRefDocID,
               int varRefDocReferenceID
            )
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TCustomerDirectInvoice();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            return BL_Account.Account.ClsRM_ACC_TCustomerDirectInvoice.Check_For_RM_ACC_TCustomerDirectInvoice_Delete(Session, varCustomerDirectInvoiceID, varReferenceID, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID, 0, 0, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Three));
        }

        [WebMethod]
        public int RM_ACC_TCustomerDirectInvoice_SavingValidations_Grid
            (
               int varReferenceID,
               DateTime varTransactionDate,
               byte varItemNatureID,
               int varCompanyID,
               int varOrganizationUnitID,
               decimal varRate,
               int varItemID,
               int varUOMID,
               int varStorageLocationID,
               int varCustomerDirectInvoiceID,
               short varRefDocSoftwareSubComponentID,
               int varRefDocID,
               int varRefDocReferenceID,
               int varRefDocDetailID,
               decimal varUnits,
               int varGridOrganizationUnitID,
               int varGridWarehouseID,
               short varInvoiceCategory,
               byte varCurrencyID,
               int varRevenueTypeID,
               int varPriceListID,
               int varSalesTypeID,
               int varCustomerBranchID,
               int varSalesOrganizationUnitID,
               int varDistributionChannelID,
               byte varStockTypeID,
               byte varStockSubTypeID,
               byte varStockStatusID,
               decimal varPenaltyAmount,
               byte varPenaltyType,
               int varSalesOrganizationID,
               int varSalesPersonID,
               decimal varAmount,
               decimal varDiscountAmount,
               out decimal varMinRate,
               int varPageOrganizationUnitID


            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MUOM();
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            BL_Account.Account.Initialize_ClsRM_ACC_TCustomerDirectInvoice();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MStorageLocation();
            // BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_MWarehouse();
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();
            BL_SalesDistribution.SalesDistribution.Initialize_SD_MPriceList();
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCommissionGroup();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            varMinRate = 0;
            if (varItemNatureID == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
            {
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, 0, varCompanyID, varOrganizationUnitID, 0, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Item;
                }

                if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, 0, varCompanyID, varOrganizationUnitID, 0, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) == false)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_UserRights_For_Item;
                }

                if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, 0, varCompanyID, varOrganizationUnitID, 0, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Four)) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemLocked;
                }
                if (varOrganizationUnitID != 0)
                {
                    if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, varReferenceID, varCompanyID, varOrganizationUnitID, 0, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Five)) == false)
                    {
                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_OrgUnit;
                    }
                }
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(varUOMID, varItemID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) == false)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UOM_NotConvertible;
                }

                if (varRefDocSoftwareSubComponentID == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn))
                {
                    if (BL_Account.Account.ClsRM_ACC_TCustomerDirectInvoice.Check_For_RM_ACC_TCustomerDirectInvoice(Session, varCustomerDirectInvoiceID, varReferenceID, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID, varRefDocDetailID, varItemID, varUOMID, varUnits, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) == true)
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_SixtyFive;
                    }
                }

                //For Allow Negative Stock
                BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
                decimal varTotalStock = 0;
                decimal varCostPerItem = 0;

                SearchResult = BL_MaterialManagement.MaterialManagement.ClsMM_MItem.getItemInformationAsPerSystem(Session, varCompanyID, varGridOrganizationUnitID, varGridWarehouseID, varStorageLocationID, 0, 0, varItemID, varUOMID, varStockTypeID, varStockSubTypeID, varStockStatusID, out varTotalStock, out varCostPerItem);

                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    if (Convert.ToDecimal(varUnits) > varTotalStock)
                    {
                        if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, varReferenceID, varCompanyID, varGridOrganizationUnitID, varGridWarehouseID, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.Three), Convert.ToByte(BL_Common.Common.Enum_SituationID.Seven)) == false)
                        {
                            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NotAllow_NegativeStock;
                        }
                    }

                }
            }
            if (varAmount != 0 && varDiscountAmount >= varAmount)
            {
                return (int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DiscountAmount_Item;
            }

            if (varGridOrganizationUnitID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_LO_morganizationunit_deactivate(varGridOrganizationUnitID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit;
                }
            }
            if (varGridWarehouseID != 0)
            {
                //if (BL_WarehouseManagement.WarehouseManagement.ClsWM_MWarehouse.Check_WM_MWarehouse_Deactivate(varGridWarehouseID) == true)
                //{
                //    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Warehouse;
                //}
            }
            if (varStorageLocationID != 0)
            {
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MStorageLocation.Check_MM_MStorageLocation_Deactivate(varStorageLocationID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Storage_Location;
                }
            }
            if (varUOMID != 0)
            {
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(varUOMID, varItemID, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Unit_Of_Measure;
                }
            }

            // copy

            //if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination, varItemID, varReferenceID, 0, 0, 0, 0, varCurrencyID, vatOneTimeRegularID, varInvoiceDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales_Account, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
            //{
            //    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_SixtyThree;
            //}

            // upto here

            if (varInvoiceCategory == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice_NonItemBased) && varRevenueTypeID != 0)
            {
                if (varAmount != 0)
                {
                    if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MRevenueTypeAccountDefination), varRevenueTypeID, varReferenceID, objLogin_Information.LoginFinancialYearID, varCompanyID, 0, varOrganizationUnitID, varCurrencyID, varItemNatureID, varTransactionDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Revenue_Type_Account, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyEight;
                    }
                }
            }
            if (varInvoiceCategory == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice_ItemBased))
            {
                if (varAmount != 0)
                {
                    //if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination), varItemID, varReferenceID, 0, varCompanyID, 0, varOrganizationUnitID, varCurrencyID, varItemNatureID, varTransactionDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales_Account_Credit, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                    //{
                    //    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyTwo;
                    //}
                }
                if (varOrganizationUnitID == varGridOrganizationUnitID)
                {
                    //if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination), varItemID, varReferenceID, 0, varCompanyID, 0, varOrganizationUnitID, varCurrencyID, varItemNatureID, varTransactionDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.COGS_Account_Credit, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                    //{
                    //    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortySeven;
                    //}
                    //if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination), varItemID, varReferenceID, 0, varCompanyID, 0, varOrganizationUnitID, varCurrencyID, varItemNatureID, varTransactionDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Stock_Account, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                    //{
                    //    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Account_For_Item;
                    //}
                }
                else
                {
                    if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination), varItemID, varReferenceID, objLogin_Information.LoginFinancialYearID, varCompanyID, 0, varOrganizationUnitID, varCurrencyID, varItemNatureID, varTransactionDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.COGS_Account_Credit, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One), varPageOrganizationUnitID) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortySeven;
                    }
                    if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination), varItemID, varReferenceID, 0, varCompanyID, 0, varOrganizationUnitID, varCurrencyID, varItemNatureID, varTransactionDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Pending_Stock_Issue, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One), varPageOrganizationUnitID) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyThree;
                    }

                }
            }
            if (varPriceListID != 0 && varSalesTypeID != 0)
            {
                bool varIsValid;
                int varValidPriceListID;
                byte varOutPutSituationID;
                decimal veMaxRate;
                BL_SalesDistribution.SalesDistribution.ClsSD_SD_MPriceList.Check_SD_MPricelist_Valid_New(varCustomerBranchID, varSalesTypeID, varSalesOrganizationUnitID, varDistributionChannelID, varOrganizationUnitID, 0, 0, varPriceListID, varTransactionDate, varCurrencyID, varItemID, varUOMID, varUnits, varRate, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), out varIsValid, out varValidPriceListID, out varOutPutSituationID, out veMaxRate, out varMinRate);

                if (varIsValid == false)
                {
                    switch (varOutPutSituationID)
                    {
                        case (byte)BL_Common.Common.Enum_SituationID.One:
                            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Price_List;
                        case (byte)BL_Common.Common.Enum_SituationID.Two:
                            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Currency_Mismatch;
                        case (byte)BL_Common.Common.Enum_SituationID.Three:
                            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_TransactionDate_Mismatch;
                        case (byte)BL_Common.Common.Enum_SituationID.Four:
                            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Item_UOM_Mismatch;
                        case (byte)BL_Common.Common.Enum_SituationID.Five:
                            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Units_Mismatch;
                        case (byte)BL_Common.Common.Enum_SituationID.Six:
                            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_FixRate;
                        case (byte)BL_Common.Common.Enum_SituationID.Seven:
                            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Rate_Slab_Mismatch;
                        case (byte)BL_Common.Common.Enum_SituationID.Eight:
                            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Fixed;
                    }
                }
            }
            // commission/penalty related

            if (varSalesOrganizationID != 0 && varDistributionChannelID != 0)
            {
                // check for system config parent commission group id..

                int varParentCommissionGroupID = 0, varCommissionGroupID = 0;
                byte varCommissionDependancyID = 0;
                bool varIsCommissionOnCollection, varIsCommissionOfCollectionDaysWithDueDate;

                if (BL_SalesDistribution.SalesDistribution.ClsSD_MCommissionGroup.Check_SD_Commission_Conditions_Valid(varItemID, varSalesOrganizationID, varDistributionChannelID, varSalesPersonID) == true)
                {
                    BL_SalesDistribution.SalesDistribution.ClsSD_MCommissionGroup.Get_CommissionGroupDetail(Session, varReferenceID, varCompanyID, varSalesOrganizationID, varDistributionChannelID, varTransactionDate, out varParentCommissionGroupID, out varCommissionGroupID, out varCommissionDependancyID, out varIsCommissionOnCollection, out varIsCommissionOfCollectionDaysWithDueDate);
                    if (varParentCommissionGroupID == 0)
                    {
                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CommissionGroup_NotPresent_In_System_Configuration;
                    }
                    //check for commission
                    if (varParentCommissionGroupID != 0 && varPenaltyAmount == 0)
                    {
                        if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCommissionAccountDefination), varParentCommissionGroupID, varReferenceID, objLogin_Information.LoginFinancialYearID, varCompanyID, 0, varOrganizationUnitID, Convert.ToByte(objLogin_Information.LocalCurrencyID), 0, varTransactionDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.commission_sale, Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Debit), Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                        {
                            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Debit_CommissionGroup_Account;
                        }
                        if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCommissionAccountDefination), varParentCommissionGroupID, varReferenceID, objLogin_Information.LoginFinancialYearID, varCompanyID, 0, varOrganizationUnitID, Convert.ToByte(objLogin_Information.LocalCurrencyID), 0, varTransactionDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.commission_sale, Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Credit), Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                        {
                            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Credit_CommissionGroup_Account;
                        }
                    }
                }

                if (varPenaltyAmount != 0 && varPenaltyType == Convert.ToByte(BL_Common.Common.Enum_Auto_SD_Penaltytype.Sales_Person))
                {
                    if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MUsageAccountDefination), 0, varReferenceID, objLogin_Information.LoginFinancialYearID, varCompanyID, 0, varOrganizationUnitID, Convert.ToByte(objLogin_Information.LocalCurrencyID), 0, varTransactionDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales_Person_Penalty, Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Debit), Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                    {
                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Debit_Penalty_Account;
                    }
                    if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MUsageAccountDefination), 0, varReferenceID, objLogin_Information.LoginFinancialYearID, varCompanyID, 0, varOrganizationUnitID, Convert.ToByte(objLogin_Information.LocalCurrencyID), 0, varTransactionDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales_Person_Penalty, Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Credit), Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                    {
                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Credit_Penalty_Account;
                    }
                }
            }
            return 0;
        }

        public DataSet RM_ACC_TCustomerDirectInvoice_Bulk_Invoice_Process
               (
                   DateTime varTransactiondate,
                   DateTime varFromDate,
                   DateTime varTodate,
                   int varNumberingSystemID,
                   int varSalesOrganizationUnitID,
                   int varDistributionChannelID
               )
        {
            DataSet Sql_MyDataSet;
            BL_Account.Account.Initialize_ClsRM_ACC_TCustomerDirectInvoice();
            Sql_MyDataSet = BL_Account.Account.ClsRM_ACC_TCustomerDirectInvoice.Bulk_Invoice_Process(
                Session, varTransactiondate,
                     varFromDate,
                     varTodate,
                     varNumberingSystemID, varSalesOrganizationUnitID, varDistributionChannelID);
            return Sql_MyDataSet;
        }

        #endregion

        #region RM_ACC_TCustomerOrderInvoice

        [WebMethod]
        public int RM_ACC_TCustomerOrderInvoice_Insert
            (
                 int varOrganizationUnitID,
                int varSalesOrganizationID,
                int varDistributionChannelID,
                byte varStatusID,
                byte varCustOrderInvoiceCategoryID,
                byte varCustOrderInvoiceGenerationTypeID,
                int varSaleTypeID,
                DateTime varPaymentDueDate,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                 string varReversalTransactionNumber,
                DateTime varReversalTransactionDate,
                int varSalesPersonEmployeeID,
                byte varOnetimeRegularID,
                int varCustomerID,
                string varCustomerName,
                int varCustomerBranchID,
                byte varCurrencyID,
                decimal varExchangeRate,
                byte varRoundTypeID,
                decimal varAmount,
                decimal varTCDAmount,
                decimal varTCDDiscountAmount,
                decimal varItemTCDAmount,
                decimal varItemTCDDiscountAmount,
                decimal varAdjustmentAmount,
                decimal varSuspenseAmount,
                decimal varOtherTCDAmount,
                int varPayTermID,
                int varGroupTCDID,
                int varOtherGroupTCDID,
                byte varPenaltyTypeID,
                int varPenaltySalesPersonEmployeeID,
                decimal varPenaltyAmount,
                string varRemark,
                string varModeOfShipment,
                string varPlaceOrPortOfLoading,
                string varPortOfDestination,
                string varFinalDestination,
                string varTypesOfGoods,
                int varBankDetailID,
                decimal varNetWeight,
                decimal varGrossWeight,
                int varManufacturerSupplierID,
                bool varShipperAsManufacturer,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_InvoiceOtherTCDDetail_Information,
                out string varCustomerOrderInvoiceTransactionNumber
            )
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TCustomerOrderInvoice();
            return BL_Account.Account.ClsRM_ACC_TCustomerOrderInvoice.Insert(Session, varOrganizationUnitID, varSalesOrganizationID, varDistributionChannelID,
                varStatusID, varCustOrderInvoiceCategoryID,
                varCustOrderInvoiceGenerationTypeID,
                varSaleTypeID,
                varPaymentDueDate,
                varNumberingsystemID,
                varTransactionnumber,
                varTransactiondate,
                varReferenceEntryNumber,
                varEntryDate,
                varReversalTransactionNumber,
                varReversalTransactionDate,
                varSalesPersonEmployeeID,
                varOnetimeRegularID,
                varCustomerID,
                varCustomerName,
                varCustomerBranchID,
                varCurrencyID,
                varExchangeRate,
                varRoundTypeID,
                varAmount,
                varTCDAmount,
                varTCDDiscountAmount,
                varItemTCDAmount,
                varItemTCDDiscountAmount, varAdjustmentAmount,
                varSuspenseAmount,
                varOtherTCDAmount,
                varPayTermID,
                varGroupTCDID,
                varOtherGroupTCDID,
                varPenaltyTypeID,
                varPenaltySalesPersonEmployeeID,
                varPenaltyAmount,
                varRemark,
                varModeOfShipment,
                varPlaceOrPortOfLoading,
                varPortOfDestination,
                varFinalDestination,
                varTypesOfGoods,
                varBankDetailID,
                varNetWeight,
                varGrossWeight,
                varManufacturerSupplierID,
                varShipperAsManufacturer,
                varAutomaticNumberingSystem,
                varIsAuthorize,
                SQL_MyDataSet_Detail_Information,
                SQL_MyDataSet_InvoiceTCDDetail_Information,
                SQL_MyDataSet_LanguageSetting_Information,
                SQL_MyDataSet_InvoiceOtherTCDDetail_Information,
                out varCustomerOrderInvoiceTransactionNumber

                );
        }

        [WebMethod]
        public int RM_ACC_TCustomerOrderInvoice_Update
            (
                int varCustomerOrderInvoiceID,
                int varReferenceID,
                byte varCustOrderInvoiceGenerationTypeID,
                int varSalesTypeID,
                 DateTime varPaymentDueDate,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                 string varReversalTransactionNumber,
                DateTime varReversalTransactionDate,
                int varSalesPersonEmployeeID,
                byte varOnetimeRegularID,
                int varCustomerID,
                string varCustomerName,
                int varCustomerBranchID,
                byte varCurrencyID,
                decimal varExchangeRate,
                byte varRoundTypeID,
                decimal varAmount,
                decimal varTCDAmount,
                decimal varTCDDiscountAmount,
                decimal varItemTCDAmount,
                decimal varItemTCDDiscountAmount,
                decimal varAdjustmentAmount,
                decimal varSuspenseAmount,
                decimal varOtherTCDAmount,
                int varPayTermID,
                int varGroupTCDID,
                int varOtherGroupTCDID,
                byte varPenaltyTypeID,
                int varPenaltySalesPersonEmployeeID,
                decimal varPenaltyAmount,
                string varModeOfShipment,
                string varPlaceOrPortOfLoading,
                string varPortOfDestination,
                string varFinalDestination,
                string varTypesOfGoods,
                int varBankDetailID,
                decimal varNetWeight,
                decimal varGrossWeight,
                int varManufacturerSupplierID,
                bool varShipperAsManufacturer,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                bool varUpdateReferenceData,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_InvoiceOtherTCDDetail_Information)
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TCustomerOrderInvoice();
            return BL_Account.Account.ClsRM_ACC_TCustomerOrderInvoice.Update(Session, varCustomerOrderInvoiceID,
                varReferenceID, varCustOrderInvoiceGenerationTypeID,
                varSalesTypeID,
                varPaymentDueDate,
                varTransactionnumber,
                varTransactiondate,
                varReferenceEntryNumber,
                varEntryDate,
                varReversalTransactionNumber,
                varReversalTransactionDate,
                varSalesPersonEmployeeID,
                varOnetimeRegularID,
                varCustomerID,
                varCustomerName,
                varCustomerBranchID,
                varCurrencyID,
                varExchangeRate,
                varRoundTypeID,
                varAmount,
                varTCDAmount,
                varTCDDiscountAmount,
                varItemTCDAmount,
                varItemTCDDiscountAmount, varAdjustmentAmount,
                varSuspenseAmount,
                varOtherTCDAmount,
                varPayTermID,
                varGroupTCDID,
                varOtherGroupTCDID,
                varPenaltyTypeID,
                varPenaltySalesPersonEmployeeID,
                varPenaltyAmount,
                varModeOfShipment,
                varPlaceOrPortOfLoading,
                varPortOfDestination,
                varFinalDestination,
                varTypesOfGoods,
                varBankDetailID,
                varNetWeight,
                varGrossWeight,
                varManufacturerSupplierID,
                varShipperAsManufacturer,
                varRemark,
                varAutomaticNumberingSystem,
                varIsAuthorize,
                varUpdateReferenceData,
                SQL_MyDataSet_Detail_Information,
                SQL_MyDataSet_InvoiceTCDDetail_Information,
                SQL_MyDataSet_LanguageSetting_Information,
                SQL_MyDataSet_InvoiceOtherTCDDetail_Information);
        }

        [WebMethod]
        public int RM_ACC_TCustomerOrderInvoice_Delete
            (int varCustomerOrderInvoiceID,
                int varReferenceID)
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TCustomerOrderInvoice();
            return BL_Account.Account.ClsRM_ACC_TCustomerOrderInvoice.Delete(varCustomerOrderInvoiceID, varReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful RM_ACC_TCustomerOrderInvoice_Search
            (
                int varOrganizationUnitID,
                int varSalesOrganizationID,
                int varDistributionChannelID,
                int varCustomerOrderInvoiceID,
                byte varStatusID,
                byte varCustOrderInvoiceCategoryID,
                byte varCustOrderInvoiceGenerationTypeID,
                int varSalesTypeID,
                DateTime varPaymentDueDate,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                 string varReversalTransactionNumber,
                DateTime varReversalTransactionDate,
                int varSalesPersonEmployeeID,
                byte varOnetimeRegularID,
                int varCustomerID,
                string varCustomerName,
                int varCustomerBranchID,
                byte varCurrencyID,
                byte varRoundTypeID,
                int varPayTermID,
                int varGroupTCDID,
                int varOtherGroupTCDID,
                byte varPenaltyTypeID,
                int varPenaltySalesPersonEmployeeID,
                string varModeOfShipment,
                string varPlaceOrPortOfLoading,
                string varPortOfDestination,
                string varFinalDestination,
                string varTypesOfGoods,
                int varBankDetailID,
                int varManufacturerSupplierID,
                string varRemark,
                string varReversalRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {

            BL_Account.Account.Initialize_ClsRM_ACC_TCustomerOrderInvoice();
            return BL_Account.Account.ClsRM_ACC_TCustomerOrderInvoice.Search(Session, varOrganizationUnitID, varSalesOrganizationID, varDistributionChannelID, varCustomerOrderInvoiceID, varStatusID,
             varCustOrderInvoiceCategoryID, varCustOrderInvoiceGenerationTypeID, varSalesTypeID, varPaymentDueDate, varNumberingsystemID,
            varTransactionnumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, varReversalTransactionNumber, varReversalTransactionDate, varSalesPersonEmployeeID, varOnetimeRegularID, varCustomerID,
            varCustomerName, varCustomerBranchID, varCurrencyID, varRoundTypeID, varPayTermID, varGroupTCDID, varOtherGroupTCDID, varPenaltyTypeID, varPenaltySalesPersonEmployeeID,
            varModeOfShipment, varPlaceOrPortOfLoading, varPortOfDestination, varFinalDestination, varTypesOfGoods, varBankDetailID, varManufacturerSupplierID,
            varReversalRemark, varRemark,
            out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful RM_ACC_TCustomerOrderInvoice_QuickSearch
            (
                int varCompanyID,
                int varOrganizationUnitID,
                int varCustomerOrderInvoiceID,
                int varReferenceID,
                byte varStatusID,
                string varTransactionnumber,
                byte varOneTimeRegularID,
                int varCustomerID,
                string varCustomer,
                short varCustOrderInvoiceGenerationTypeID,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {

            BL_Account.Account.Initialize_ClsRM_ACC_TCustomerOrderInvoice();
            return BL_Account.Account.ClsRM_ACC_TCustomerOrderInvoice.QuickSearch(Session, varCompanyID, varOrganizationUnitID, varCustomerOrderInvoiceID, varReferenceID, varStatusID,
                varTransactionnumber, varOneTimeRegularID, varCustomerID, varCustomer, varCustOrderInvoiceGenerationTypeID, varSituationID, out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful RM_ACC_TCustomerOrderInvoice_Search_Detail_Information
                (
                    int varCustomerOrderInvoiceDetailID,
                     int varSalesOrganizationID,
                    int varReferenceID,
                    int varCustomerOrderInvoiceID,
                    byte varOneTimeRegularID,
                    int varCustomerID,
                    string varCustomer,
                    short varRefDocSoftwareSubcomponentID,
                    string varFromRefDocNo,
                    string varToRefDocNo,
                    DateTime varFromRefDocDate,
                    DateTime varToRefDocDate,
                    byte varCurrencyID,
                    short varSaleOrderSoftwareSubcomponentID,
                    string varFromSaleOrderNo,
                    string varToSaleOrderNo,
                    bool varIncludeSalesPerson,
                    int varSalesPersonEmployeeID,
                    byte varSituationID,
                   out DataSet returnDataSet
                )
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TCustomerOrderInvoice();
            return BL_Account.Account.ClsRM_ACC_TCustomerOrderInvoice.Search_Detail_Information(Session, varCustomerOrderInvoiceDetailID, varSalesOrganizationID, varReferenceID,
                varCustomerOrderInvoiceID, varOneTimeRegularID, varCustomerID, varCustomer, varRefDocSoftwareSubcomponentID, varFromRefDocNo, varToRefDocNo, varFromRefDocDate, varToRefDocDate, varCurrencyID, varSaleOrderSoftwareSubcomponentID, varFromSaleOrderNo, varToSaleOrderNo, varIncludeSalesPerson, varSalesPersonEmployeeID, varSituationID, out returnDataSet);

        }


        [WebMethod]
        public byte RM_ACC_TCustomerOrderInvoice_SavingValidations
            (
            short varSoftwaresubcomponentID,
               int varCustomerOrderInvoiceID,
               int varReferenceID,
               int varOrganizationUnitID,
               int varCustomerID,
               int varCompanyID,
               int varPaytermID,
               int varParentPayTermID,
               int varGroupTCDID,
               int varOtherGroupTCDID,
               byte varCurrencyID,
               byte varOneTimeRegularID,
               DateTime varTransactionDate,
               DateTime varDueDate,
               decimal varTotalInvoiceAmount,
               decimal varTotalDiscountAmount,
               out decimal varValue,
               int varSalesTypeID,
               DataSet SQL_MyDataSet_OtherTCDDetail_Information,
               int varPageOrganizationUnitID
            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomer();
            BL_Account.Account.Initialize_ClsFI_ACC_MGroupTCDDetail();
            BL_Account.Account.Initialize_ClsACC_MPayTerm();
            BL_Admin.Admin.Initialize_ClsAdmin_MCompany();
            BL_Admin.Admin.Initialize_ClsAdmin_MRolePrivilege();
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MSaleType();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            varValue = 0;
            if (varCompanyID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MCompany.Check_Admin_MCompany_Deactivate(varCompanyID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company;
                }
            }
            if (varOrganizationUnitID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_LO_morganizationunit_deactivate(varOrganizationUnitID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit;
                }
            }
            if (varCustomerID != 0)
            {
                if (BL_SalesDistribution.SalesDistribution.ClsSD_MCustomer.Check_SD_MCustomer_Deactivate(varCustomerID, varCompanyID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Customer;
                }
            }
            if (varPaytermID != 0)
            {
                if (BL_Account.Account.ClsACC_MPayTerm.Check_Acc_mpayterm_Deactivated(varParentPayTermID, varPaytermID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_PayTerm;
                }
            }
            if (varSalesTypeID != 0)
            {
                if (BL_SalesDistribution.SalesDistribution.ClsSD_MSaleType.check_SD_MSalesType(varSalesTypeID, objLogin_Information.LoginUserID, varSoftwaresubcomponentID, varCompanyID, varOrganizationUnitID, 0, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyEight;
                }
                if (BL_SalesDistribution.SalesDistribution.ClsSD_MSaleType.check_SD_MSalesType(varSalesTypeID, objLogin_Information.LoginUserID, varSoftwaresubcomponentID, varCompanyID, varOrganizationUnitID, 0, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.Two))
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirty;
                }

            }
            if (varGroupTCDID != 0)
            {
                if (BL_Account.Account.ClsFI_ACC_MGroupTCDDetail.Check_FI_acc_mgrouptcd_Deactivated(varGroupTCDID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Group_TCD;
                }
                bool varIsValid;
                byte varOutPutSituationID;
                BL_Admin.Admin.ClsAdmin_MRolePrivilege.Check_Admin_MRolePrivililege_Discount_Allowed(Session, varSoftwaresubcomponentID, 0, varTotalInvoiceAmount, varTotalDiscountAmount, out varIsValid, out varValue, out varOutPutSituationID);

                if (varIsValid == false)
                {
                    switch (varOutPutSituationID)
                    {
                        case (byte)BL_Common.Common.Enum_SituationID.None:
                            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DiscountAmount_exceed;
                        case (byte)BL_Common.Common.Enum_SituationID.One:
                            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DiscountPercentage_Exceed;
                        case (byte)BL_Common.Common.Enum_SituationID.Two:
                            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NotAurhorizedToGiveDiscount;


                    }
                }

            }
            if (varDueDate != objLogin_Information.NullDate && varDueDate.Date < varTransactionDate.Date)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven;
            }
            if (varOtherGroupTCDID != 0)
            {
                bool varValueProvided = false;
                if (BL_Account.Account.ClsFI_ACC_MGroupTCDDetail.Check_FI_acc_mgrouptcd_Deactivated(varOtherGroupTCDID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo;
                }

                if (SQL_MyDataSet_OtherTCDDetail_Information == null && varCustomerOrderInvoiceID == 0)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree;
                }
                else if (SQL_MyDataSet_OtherTCDDetail_Information == null && varCustomerOrderInvoiceID != 0)
                {
                    SQL_MyDataSet_OtherTCDDetail_Information = BL_General.General.ClsCommon_TCD_Detail.Search(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt), varCustomerOrderInvoiceID, varReferenceID, varOtherGroupTCDID, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.OTHER), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

                    for (int i = 0; i < SQL_MyDataSet_OtherTCDDetail_Information.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToDecimal(SQL_MyDataSet_OtherTCDDetail_Information.Tables[0].Rows[i]["Percentage"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_OtherTCDDetail_Information.Tables[0].Rows[i]["Percentage"]) != 0 || Convert.ToDecimal(SQL_MyDataSet_OtherTCDDetail_Information.Tables[0].Rows[i]["Amount"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_OtherTCDDetail_Information.Tables[0].Rows[i]["Amount"]) != 0)
                        {
                            varValueProvided = true;
                        }
                    }
                }
                else
                {
                    for (int i = 0; i < SQL_MyDataSet_OtherTCDDetail_Information.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToDecimal(SQL_MyDataSet_OtherTCDDetail_Information.Tables[0].Rows[i]["Percentage"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_OtherTCDDetail_Information.Tables[0].Rows[i]["Percentage"]) != 0 || Convert.ToDecimal(SQL_MyDataSet_OtherTCDDetail_Information.Tables[0].Rows[i]["Amount"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_OtherTCDDetail_Information.Tables[0].Rows[i]["Amount"]) != 0)
                        {
                            varValueProvided = true;
                        }
                    }
                }
                if (varValueProvided == false)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree;
                }
            }
            // copy
            if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MCustomerGroupAccountDefination), varCustomerID, varReferenceID, objLogin_Information.LoginFinancialYearID, varCompanyID, 0, varOrganizationUnitID, varCurrencyID, varOneTimeRegularID, varTransactionDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Customer_Receivable_Account, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive;
            }
            // upto here


            return 0;
        }


        [WebMethod]
        public int RM_ACC_TCustomerOrderInvoice_SavingValidations_Grid
            (
               System.Web.SessionState.HttpSessionState Session,
               DateTime varTransactionDate,
               int varReferenceID,
               byte varItemNatureID,
               int varCompanyID,
               int varOrganizationUnitID,
               decimal varRate,
               int varItemID,
               int varUOMID,
               int varCustomerOrderInvoiceID,
               short varRefDocSoftwareSubComponentID,
               int varRefDocID,
               int varRefDocReferenceID,
               int varRefDocDetailID,
               decimal varUnits,
               byte varCurrencyID,
               decimal varPenaltyAmount,
               int varSalesOrganizationID,
               int varDistributionChannelID,
               int varSalesPersonID,
               byte varPenaltyType,
               decimal varAmount,
               decimal varDiscountAmount,int varPageOrganizationUnitID

            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MUOM();
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            BL_Account.Account.Initialize_ClsRM_ACC_TCustomerOrderInvoice();
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCommissionGroup();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (varItemNatureID == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
            {
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, 0, varCompanyID, 0, 0, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Item;
                }

                if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, 0, varCompanyID, 0, 0, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) == false)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_UserRights_For_Item;
                }

                if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, 0, varCompanyID, varOrganizationUnitID, 0, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Four)) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemLocked;
                }
                if (varOrganizationUnitID != 0)
                {
                    if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, varReferenceID, varCompanyID, varOrganizationUnitID, 0, varTransactionDate, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Five)) == false)
                    {
                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_OrgUnit;
                    }
                }
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(varUOMID, varItemID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) == false)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UOM_NotConvertible;
                }

            }

            if (BL_Account.Account.ClsRM_ACC_TCustomerOrderInvoice.Check_For_RM_ACC_TCustomerOrderInvoice(Session, varCustomerOrderInvoiceID, varReferenceID, varCompanyID, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID, varRefDocDetailID, 0, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == false)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour;
            }
            if (BL_Account.Account.ClsRM_ACC_TCustomerOrderInvoice.Check_For_RM_ACC_TCustomerOrderInvoice(Session, varCustomerOrderInvoiceID, varReferenceID, varCompanyID, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID, varRefDocDetailID, 0, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) == false)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour;
            }


            if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(varUOMID, varItemID, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Unit_Of_Measure;
            }
            // copy
            if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination), varItemID, varReferenceID, 0, varCompanyID, 0, varOrganizationUnitID, varCurrencyID, varItemNatureID, varTransactionDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales_Account_Credit, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySix;
            }
            // upto here

            // commission/penalty related

            if (varAmount != 0 && varDiscountAmount >= varAmount)
            {
                return (int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DiscountAmount_Item;
            }


            if (varSalesOrganizationID != 0 && varDistributionChannelID != 0)
            {
                // check for system config parent commission group id..

                int varParentCommissionGroupID = 0, varCommissionGroupID = 0;
                byte varCommissionDependancyID = 0;
                bool varIsCommissionOnCollection, varIsCommissionOfCollectionDaysWithDueDate;

                if (BL_SalesDistribution.SalesDistribution.ClsSD_MCommissionGroup.Check_SD_Commission_Conditions_Valid(varItemID, varSalesOrganizationID, varDistributionChannelID, varSalesPersonID) == true)
                {
                    BL_SalesDistribution.SalesDistribution.ClsSD_MCommissionGroup.Get_CommissionGroupDetail(Session, varReferenceID, varCompanyID, varSalesOrganizationID, varDistributionChannelID, varTransactionDate, out varParentCommissionGroupID, out varCommissionGroupID, out varCommissionDependancyID, out varIsCommissionOnCollection, out varIsCommissionOfCollectionDaysWithDueDate);
                    if (varParentCommissionGroupID == 0)
                    {
                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CommissionGroup_NotPresent_In_System_Configuration;
                    }
                    //check for commission
                    if (varParentCommissionGroupID != 0 && varPenaltyAmount == 0)
                    {
                        if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCommissionAccountDefination), varParentCommissionGroupID, varReferenceID, objLogin_Information.LoginFinancialYearID, varCompanyID, 0, varOrganizationUnitID, Convert.ToByte(objLogin_Information.LocalCurrencyID), 0, varTransactionDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.commission_sale, Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Debit), Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                        {
                            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Debit_CommissionGroup_Account;
                        }
                        if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCommissionAccountDefination), varParentCommissionGroupID, varReferenceID, objLogin_Information.LoginFinancialYearID, varCompanyID, 0, varOrganizationUnitID, Convert.ToByte(objLogin_Information.LocalCurrencyID), 0, varTransactionDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.commission_sale, Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Credit), Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                        {
                            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Credit_CommissionGroup_Account;
                        }
                    }
                }

                if (varPenaltyAmount != 0 && varPenaltyType == Convert.ToByte(BL_Common.Common.Enum_Auto_SD_Penaltytype.Sales_Person))
                {
                    if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MUsageAccountDefination), 0, varReferenceID, objLogin_Information.LoginFinancialYearID, varCompanyID, 0, varOrganizationUnitID, Convert.ToByte(objLogin_Information.LocalCurrencyID), 0, varTransactionDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales_Person_Penalty, Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Debit), Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                    {
                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Debit_Penalty_Account;
                    }
                    if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MUsageAccountDefination), 0, varReferenceID, objLogin_Information.LoginFinancialYearID, varCompanyID, 0, varOrganizationUnitID, Convert.ToByte(objLogin_Information.LocalCurrencyID), 0, varTransactionDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales_Person_Penalty, Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Credit), Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                    {
                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Credit_Penalty_Account;
                    }
                }
            }

            return 0;
        }

        [WebMethod]
        public byte RM_ACC_TCustomerOrderInvoice_SavingValidations_Grid_Reverse
            (
               System.Web.SessionState.HttpSessionState Session,
               int varReferenceID,
               int varCompanyID,
               int varCustomerOrderInvoiceID,
               short varRefDocSoftwareSubComponentID,
               int varRefDocID,
               int varRefDocReferenceID,
               int varRefDocDetailID

            )
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TCustomerOrderInvoice();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (BL_Account.Account.ClsRM_ACC_TCustomerOrderInvoice.Check_For_RM_ACC_TCustomerOrderInvoice(Session, varCustomerOrderInvoiceID, varReferenceID, varCompanyID, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID, varRefDocDetailID, 0, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Three)) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour;
            }

            return 0;
        }

        #endregion

        #region RM_ACC_TSundryReceipt

        [WebMethod]
        public int RM_ACC_TSundryReceipt_Insert
            (
                int varLoginOrganizationUnitID,
                byte varStatusID,
                byte varReceiptFromID,
                int varNumberingsystemID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReversalTransactionNumber,
                DateTime varReversalTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varReceiptTypeUserDefineTypeID,
                bool varIsPreReceipt,
                int varSupplierID,
                byte varCurrencyID,
                decimal varExchangeRate,
                decimal varPayAmount,
                byte varPaymentReceiptRouteID,
                int varBankDetail,
                int varCashDetail,
                byte varPaymentReceiptModeID,
                // DateTime varPostingDate,
                string varInstrumentNumber,
                DateTime varInstrumentDate,
                decimal varInstrumentAmount,
                decimal varAdjustmentAmount,
                decimal varTotalDiscountAmount,
                string varMICRNumber,
                string varBankName,
                decimal varCharge,
                string varRemark, byte varUsage,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                int varEmployeeID,
                int varCustomerID,
                //bool varIsProcess,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information_Detail,
                DataSet SQL_MyDataSet_CostCenterDetail_Information,
                out string varSundryReceiptTransactionNumber
                )
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TSundryReceipt();
            return BL_Account.Account.ClsRM_ACC_TSundryReceipt.Insert(Session, varLoginOrganizationUnitID, varStatusID, varReceiptFromID,
                varNumberingsystemID, varTransactionNumber, varTransactionDate, varReversalTransactionNumber, varReversalTransactionDate,
                varReferenceEntryNumber, varEntryDate, varReceiptTypeUserDefineTypeID, varIsPreReceipt, varSupplierID, varCurrencyID,
                varExchangeRate, varPayAmount, varPaymentReceiptRouteID, varBankDetail, varCashDetail, varPaymentReceiptModeID,
                varInstrumentNumber, varInstrumentDate, varInstrumentAmount, varAdjustmentAmount, varTotalDiscountAmount, varMICRNumber,
                varBankName, varCharge, varRemark, varUsage, varAutomaticNumberingSystem, varIsAuthorize, varEmployeeID, varCustomerID, SQL_MyDataSet_Detail_Information,
                SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_LanguageSetting_Information_Detail, SQL_MyDataSet_CostCenterDetail_Information, out varSundryReceiptTransactionNumber);//SQL_MyDataSet_Detail_Information
        }

        [WebMethod]
        public int RM_ACC_TSundryReceipt_Update
            (
                int varSundryReceiptID,
                int varReferenceID,
                string varTransactionnumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                DateTime varReferenceDocumentDate,
                int varReceiptTypeUserDefineTypeID,
                bool varIsPreReceipt,
                byte varReceiptFromID,
                int varSupplierID,
                byte varCurrencyID,
                decimal varExchangeRate,
                decimal varPayAmount,
                byte varPaymentReceiptRouteID,
                int varBankDetail,
                int varCashDetail,
                byte varPaymentReceiptModeID,
                string varInstrumentNumber,
                DateTime varInstrumentDate,
                decimal varInstrumentAmount,
                decimal varAdjustmentAmount,
                decimal varTotalDiscountAmount,
                string varMICRNumber,
                string varBankName,
                decimal varCharge,
                string varRemark, byte varUsage,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                int varEmployeeID,
                int varCustomerID,
                //bool varIsProcess,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information_Detail,
                DataSet SQL_MyDataSet_CostCenterDetail_Information)//,DataSet SQL_MyDataSet_Detail_Information)
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TSundryReceipt();
            return BL_Account.Account.ClsRM_ACC_TSundryReceipt.Update(Session, varSundryReceiptID, varReferenceID, varTransactionnumber,
                varTransactionDate, varReferenceEntryNumber, varEntryDate, varReferenceDocumentDate, varReceiptTypeUserDefineTypeID, varReceiptFromID, varIsPreReceipt,
                varSupplierID, varCurrencyID, varExchangeRate, varPayAmount, varPaymentReceiptRouteID, varBankDetail, varCashDetail,
                varPaymentReceiptModeID, varInstrumentNumber, varInstrumentDate, varInstrumentAmount, varAdjustmentAmount, varTotalDiscountAmount,
                varMICRNumber, varBankName, varCharge, varRemark, varUsage, varAutomaticNumberingSystem, varIsAuthorize, varEmployeeID, varCustomerID, SQL_MyDataSet_Detail_Information,
                SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_LanguageSetting_Information_Detail, SQL_MyDataSet_CostCenterDetail_Information);
        }

        [WebMethod]
        public int RM_ACC_TSundryReceipt_Delete
            (int varSundryReceiptID,
                int varReferenceID)
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TSundryReceipt();
            return BL_Account.Account.ClsRM_ACC_TSundryReceipt.Delete(varSundryReceiptID, varReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful RM_ACC_TSundryReceipt_Search
        (
                int varLoginOrganizationUnitID,
                int varSundryReceiptID,
                byte varStatusID,
                short varReceiptFromID,
                int varNumberingsystemID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReversalTransactionNumber,
                DateTime varReversalTransactionDate,
                //string varProcessedReversalTransactionNumber,
                //DateTime varProcessedReversalTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varReceiptTypeUserDefineTypeID,
                int varSupplierID,
                byte varCurrencyID,
                byte varPaymentReceiptRouteID,
                int varBankDetail,
                int varCashDetail,
                byte varPaymentReceiptModeID,
                string varInstrumentNumber,
                DateTime varInstrumentDate,
                string varMICRNumber,
                string varBankName,
                string varRemark,
                string varReversalRemark,
                int varCustomerID,
                //string varProcessReversalRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TSundryReceipt();
            return BL_Account.Account.ClsRM_ACC_TSundryReceipt.Search(Session, varLoginOrganizationUnitID, varSundryReceiptID, varStatusID,
                varReceiptFromID, varNumberingsystemID, varTransactionNumber, varTransactionDate, varReversalTransactionNumber,
                varReversalTransactionDate, varReferenceEntryNumber, varEntryDate, varReceiptTypeUserDefineTypeID, varSupplierID,
                varCurrencyID, varPaymentReceiptRouteID, varBankDetail, varCashDetail, varPaymentReceiptModeID, varInstrumentNumber,
                varInstrumentDate, varMICRNumber, varBankName, varRemark, varReversalRemark, varCustomerID, out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        public DataSet RM_ACC_TSundryReceipt_Search_Detail_Information
            (
                int varSundryReceiptDetailID,
                int varReferenceID,
                int varSundryReceiptID
            )
        {
            DataSet Sql_MyDataSet;
            BL_Account.Account.Initialize_ClsRM_ACC_TSundryReceipt();
            Sql_MyDataSet = BL_Account.Account.ClsRM_ACC_TSundryReceipt.Search_Detail_Information(Session, varSundryReceiptDetailID, varReferenceID, varSundryReceiptID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful RM_ACC_TSundryReceipt_QuickSearch
        (
                int varCompanyID,
                int varOrganizationUnitID,
                int varSundryreceiptID,
                byte varStatusID,
                string varTransactionnumber,
                byte varSituationID,
                out SqlDataAdapter returnDataAdapter,
                out DataSet returnDataSet)
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TSundryReceipt();
            return BL_Account.Account.ClsRM_ACC_TSundryReceipt.QuickSearch(Session, varCompanyID, varOrganizationUnitID, varSundryreceiptID, varStatusID, varTransactionnumber, varSituationID, out returnDataAdapter, out returnDataSet);
        }


        [WebMethod]
        public byte RM_ACC_TSundryReceipt_SavingValidations
         (System.Web.SessionState.HttpSessionState Session,
            byte varReceiptFrom,
            int varCompanyID,
            int varOrganizationUnitID,
            int varReceiptTypeID,
            int varSupplierID,
            int varBankID,
            int varCashID,
            DateTime varTransactionDate,
            byte varCurrencyID,
            decimal varExchangeRate,
            byte varPaymentRoute,
            int varReferenceID,
            int varPageOrganizationUnitID
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Admin.Admin.Initialize_ClsAdmin_MUserDefinedType();
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            BL_Admin.Admin.Initialize_ClsAdmin_MCompany();
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomer();
            BL_Account.Account.Initialize_ClsFI_ACC_MExchangeRate();
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier();
            BL_Account.Account.Initialize_ClsFI_ACC_MBankDetails();

            if (varOrganizationUnitID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_LO_morganizationunit_deactivate(varOrganizationUnitID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit;
                }
            }
            if (varReceiptTypeID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MUserDefinedType.Check_UserDefineType_Deactivate(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SundryReceiptType), varReceiptTypeID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forty;
                }
            }
            if (varSupplierID != 0)
            {
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MSupplier.Check_MM_MSupplier_Deactivated(varCompanyID, varSupplierID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Supplier;
                }
                //if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MSupplierGroupAccountDefination, varSupplierID, varReferenceID, 0, 0, 0, 0, varCurrencyID, vatOneTimeRegularID, varTransactionDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Supplier_Payable_Account, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MSupplierGroupAccountDefination), varSupplierID, varReferenceID, objLogin_Information.LoginFinancialYearID, varCompanyID, 0, varOrganizationUnitID, varCurrencyID, Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular), varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Supplier_Payable_Account), 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix;
                }
            }

            if (varBankID != 0)
            {
                if (BL_Account.Account.ClsFI_ACC_MBankDetails.Check_FI_ACC_MBankDetail_Deactivate(varBankID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyFour;
                }
            }

            if (varPaymentRoute == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
            {
                if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition), varBankID, varReferenceID, objLogin_Information.LoginFinancialYearID, varCompanyID, 0, varOrganizationUnitID, Convert.ToByte(objLogin_Information.LocalCurrencyID), 0, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Bank), Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Debit), Convert.ToByte(BL_Common.Common.Enum_SituationID.One), varPageOrganizationUnitID) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine;
                }
            }
            else
            {
                if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition), varCashID, varReferenceID, objLogin_Information.LoginFinancialYearID, varCompanyID, 0, varOrganizationUnitID, Convert.ToByte(objLogin_Information.LocalCurrencyID), 0, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Cash), Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Debit), Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine;
                }
            }

            int varError_Number = 0;
            decimal ActualExchangeRate, varToleranceLimit, varTolerancePercentage;

            varError_Number = BL_Account.Account.ClsFI_ACC_MExchangeRate.Get_ExchangeRateDetail(Session, varTransactionDate, varCurrencyID, out ActualExchangeRate, out varTolerancePercentage, out varToleranceLimit);

            if ((varToleranceLimit != 0) || (varTolerancePercentage != 0))
            {
                if (varToleranceLimit != 0)
                {
                    if ((Convert.ToDecimal(varExchangeRate) > (ActualExchangeRate + varToleranceLimit)) || (Convert.ToDecimal(varExchangeRate) < (ActualExchangeRate - varToleranceLimit)))
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFour;
                    }
                }
                else
                {
                    if ((Convert.ToDecimal(varExchangeRate) > (((ActualExchangeRate / 100) * varTolerancePercentage) + ActualExchangeRate)) || (Convert.ToDecimal(varExchangeRate) < ((ActualExchangeRate - (ActualExchangeRate / 100) * varTolerancePercentage))))
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFour;
                    }
                }
            }

            return 0;
        }

        [WebMethod]
        public bool Check_Acc_MGeneralLedgerAccount_CostCenter_Mandatory
            (
               int varCompanyID,
                int varGeneralLedgerAccountID,
                byte varSituationID
            )
        {
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();
            return BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Acc_MGeneralLedgerAccount_CostCenter_Mandatory(varCompanyID, varGeneralLedgerAccountID, varSituationID);
        }

        [WebMethod]
        public bool Check_Acc_MGeneralLedgerAccount_CostCenter_Mandatory_new
            (
               int varCompanyID,
                int varGeneralLedgerAccountID,
                byte varSituationID
            )
        {
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();
            return BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Acc_MGeneralLedgerAccount_CostCenter_Mandatory_new(varCompanyID, varGeneralLedgerAccountID, varSituationID);
        }


        [WebMethod]
        public bool Check_Acc_MGeneralLedgerAccount_Employee_Mandatory_new
            (
               int varCompanyID,
                string varGeneralLedgerAccountCode,
                byte varSituationID
            )
        {
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();
            return BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Acc_MGeneralLedgerAccount_Employee_Mandatory_new(varCompanyID, varGeneralLedgerAccountCode, varSituationID);
        }
        public DataSet Import_Cost_Center(string varFileType, string varFilePath, decimal varamount, int varCompanyID,
                string varGeneralLedgerAccountCode,
                byte varSituationID)
        {
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();
            return BL_Account.Account.ClsACC_MGeneralLedgerAccount.Import_Cost_Center(varFileType, varFilePath, varamount, varCompanyID, varGeneralLedgerAccountCode, varSituationID, Session);
        }

        [WebMethod]
        public byte RM_ACC_TSundryReceipt_SavingValidations_Detail
            (
               int varGeneralLedgerAccountID,
               byte varCurrencyID,
               int varReferenceID,
               int varCompanyID,
               DateTime varVoucherDate,
               decimal varExchangeRate,
               int varPageOrganizationUnitID

            )
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();
            BL_Account.Account.Initialize_ClsFI_ACC_MExchangeRate();

            if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_ACC_MGeneralLedgerAccount_deactivate(objLogin_Information.LoginCompanyID, varGeneralLedgerAccountID) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_General_Ledger_Account;
            }
            if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, varGeneralLedgerAccountID, 0, 0, varReferenceID, 0, varCompanyID, 0, 0, varCurrencyID, 0, varVoucherDate, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Four), varPageOrganizationUnitID) == Convert.ToByte(BL_Common.Common.Enum_SituationID.Three))
            {
                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Account_NotAllowed_ForSelectedCurrency;
            }
            if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, varGeneralLedgerAccountID, 0, 0, varReferenceID, 0, varCompanyID, 0, 0, varCurrencyID, 0, varVoucherDate, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Four), varPageOrganizationUnitID) == Convert.ToByte(BL_Common.Common.Enum_SituationID.Two))
            {
                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Account_InvalidUserRights;
            }
            //if (Convert.ToBoolean(BL_Common.Form_Common_Method.check_GeneralLedgerAccount_Exists(objLogin_Information.LoginReferenceID, varCurrencyID, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount), 0, varGeneralLedgerAccountID, varVoucherDate) == false))
            //{
            //    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix;
            //}

            int varError_Number = 0;
            decimal ActualExchangeRate, varToleranceLimit, varTolerancePercentage;

            varError_Number = BL_Account.Account.ClsFI_ACC_MExchangeRate.Get_ExchangeRateDetail(Session, varVoucherDate, varCurrencyID, out ActualExchangeRate, out varTolerancePercentage, out varToleranceLimit);

            if ((varToleranceLimit != 0) || (varTolerancePercentage != 0))
            {
                if (varToleranceLimit != 0)
                {
                    if ((Convert.ToDecimal(varExchangeRate) > (ActualExchangeRate + varToleranceLimit)) || (Convert.ToDecimal(varExchangeRate) < (ActualExchangeRate - varToleranceLimit)))
                    {
                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ExchangeRate_OutSideToleranceLimit;
                    }
                }
                else
                {
                    if ((Convert.ToDecimal(varExchangeRate) > (((ActualExchangeRate / 100) * varTolerancePercentage) + ActualExchangeRate)) || (Convert.ToDecimal(varExchangeRate) < ((ActualExchangeRate - (ActualExchangeRate / 100) * varTolerancePercentage))))
                    {
                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ExchangeRate_OutSideTolerancePercent;
                    }
                }
            }

            return 0;
        }


        #endregion

        #region RM_ACC_TCustomerAdvanceReceipt

        [WebMethod]
        public int RM_ACC_TCustomerAdvanceReceipt_Insert
            (
                int varOrganizationUnitID,
                short varCustomerAdvanceTypeSoftwareSubComponentID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                byte varOnetimeRegularID,
                int varCustomerID,
                string varCustomerName,
                int varCustomerBranchID,
                int varSalesPersonEmployeeID,
                byte varCurrencyID,
                decimal varExchangeRate,
                decimal varPayAmount,
                byte varPaymentReceiptRouteID,
                byte varReceiptModeID,
                int varCashDetailID,
                int varBankDetailID,
                string varInstrumentNumber,
                DateTime varInstrumentDate,
                decimal varInstrumentAmount,
                string varMICRNumber,
                string varBankName,
                decimal varCharge,
                string varRemark,
                string varReversalTransactionNumber,
                DateTime varReversalTransactionDate,
                string varReversalRemark,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_CostCenterDetail_Information,
                out string varCustomerAdvanceReceiptTransactionNumber,
                bool varIsPDC)
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TCustomerAdvanceReceipt();
            return BL_Account.Account.ClsRM_ACC_TCustomerAdvanceReceipt.Insert(Session, varOrganizationUnitID,
            varCustomerAdvanceTypeSoftwareSubComponentID, varStatusID, varNumberingsystemID, varTransactionnumber, varTransactiondate,
            varReferenceEntryNumber, varEntryDate, varOnetimeRegularID, varCustomerID, varCustomerName, varCustomerBranchID, varSalesPersonEmployeeID,
            varCurrencyID, varExchangeRate, varPayAmount, varPaymentReceiptRouteID, varReceiptModeID, varCashDetailID, varBankDetailID,
            varInstrumentNumber, varInstrumentDate, varInstrumentAmount, varMICRNumber, varBankName, varCharge, varRemark,
            varReversalTransactionNumber, varReversalTransactionDate, varReversalRemark,
            varAutomaticNumberingSystem, varIsAuthorize, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_CostCenterDetail_Information, out varCustomerAdvanceReceiptTransactionNumber, varIsPDC);//
        }

        [WebMethod]
        public int RM_ACC_TCustomerAdvanceReceipt_Update
            (int varCustomerAdvanceReceiptID,
            int varReferenceID,
            string varTransactionnumber,
            DateTime varTransactiondate,
            string varReferenceEntryNumber,
            DateTime varEntryDate,
            byte varOnetimeRegularID,
            int varCustomerID,
            string varCustomerName,
            int varCustomerBranchID,
            int varSalesPersonEmployeeID,
            byte varCurrencyID,
            decimal varExchangeRate,
            decimal varPayAmount,
            byte varPaymentReceiptRouteID,
            byte varReceiptModeID,
            int varCashDetailID,
            int varBankDetailID,
            string varInstrumentNumber,
            DateTime varInstrumentDate,
            decimal varInstrumentAmount,
            string varMICRNumber,
            string varBankName,
            decimal varCharge,
            string varRemark,
            bool varAutomaticNumberingSystem,
            bool varIsAuthorize,
            DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
            DataSet SQL_MyDataSet_CostCenterDetail_Information,
            bool varIsPDC
            )
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TCustomerAdvanceReceipt();
            return BL_Account.Account.ClsRM_ACC_TCustomerAdvanceReceipt.Update(Session, varCustomerAdvanceReceiptID,
            varReferenceID, varTransactionnumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, varOnetimeRegularID,
            varCustomerID, varCustomerName, varCustomerBranchID, varSalesPersonEmployeeID, varCurrencyID, varExchangeRate, varPayAmount, varPaymentReceiptRouteID,
            varReceiptModeID, varCashDetailID, varBankDetailID, varInstrumentNumber, varInstrumentDate, varInstrumentAmount,
            varMICRNumber, varBankName, varCharge, varRemark,
            varAutomaticNumberingSystem, varIsAuthorize,
            SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_CostCenterDetail_Information, varIsPDC);
        }

        [WebMethod]
        public int RM_ACC_TCustomerAdvanceReceipt_Delete
            (int varCustomerAdvanceReceiptID,
                int varReferenceID)
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TCustomerAdvanceReceipt();
            return BL_Account.Account.ClsRM_ACC_TCustomerAdvanceReceipt.Delete(varCustomerAdvanceReceiptID, varReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful RM_ACC_TCustomerAdvanceReceipt_Search
        (
            int varOrganizationUnitID,
            int varCustomerAdvanceID,
            byte varStatusID,
            short varCustomerAdvanceTypeSoftwareSubComponentID,
            int varNumberingsystemID,
            string varTransactionnumber,
            DateTime varTransactiondate,
            string varReferenceEntryNumber,
            DateTime varEntryDate,
            string varReversalTransactionNumber,
            DateTime varReversalTransactionDate,
            byte varOnetimeRegularID,
            int varCustomerID,
            string varCustomerName,
            int varCustomerBranchID,
            int varSalesPersonEmployeeID,
            byte varCurrencyID,
            byte varPaymentReceiptRouteID,
            byte varReceiptModeID,
            int varCashDetailID,
            int varBankDetailID,
            string varInstrumentNumber,
            DateTime varInstrumentDate,
            string varMICRNumber,
            string varBankName,
            string varRemark,
            string varReversalRemark,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter)
        {

            BL_Account.Account.Initialize_ClsRM_ACC_TCustomerAdvanceReceipt();
            return BL_Account.Account.ClsRM_ACC_TCustomerAdvanceReceipt.Search(Session, varOrganizationUnitID, varCustomerAdvanceID,
            varStatusID, varCustomerAdvanceTypeSoftwareSubComponentID, varNumberingsystemID,
            varTransactionnumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, varReversalTransactionNumber, varReversalTransactionDate,
            varOnetimeRegularID, varCustomerID, varCustomerName, varCustomerBranchID, varSalesPersonEmployeeID, varCurrencyID, varPaymentReceiptRouteID,
            varReceiptModeID, varCashDetailID, varBankDetailID, varInstrumentNumber, varInstrumentDate, varMICRNumber,
            varBankName, varRemark, varReversalRemark, out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful RM_ACC_TCustomerAdavanceReceipt_Search_Detail_Information
            (int varOrganizationUnitID,
            int varCustomerAdvanceReceiptDetailID,
            int varReferenceID,
            int varCustomerAdvanceReceiptID,
            byte varSituationID,
            byte varOnetimeRegularID,
            int varCustomerID,
            string varCustomerName,
            byte varCurrencyID,
            short varRefDocSoftwareSubComponentID,
            int varSalesOrganizationID,
            string varFromRefDocNo,
            string varToRefDocNo,
            DateTime varFromRefDocDate,
            DateTime varToRefDocDate,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter
            )
        {
            //DataSet Sql_MyDataSet;
            BL_Account.Account.Initialize_ClsRM_ACC_TCustomerAdvanceReceipt();
            return BL_Account.Account.ClsRM_ACC_TCustomerAdvanceReceipt.Search_Detail_Information(Session, varOrganizationUnitID, varCustomerAdvanceReceiptDetailID,
            varReferenceID, varCustomerAdvanceReceiptID, varSituationID, varOnetimeRegularID, varCustomerID, varCustomerName, varCurrencyID,
            varRefDocSoftwareSubComponentID, varSalesOrganizationID, varFromRefDocNo, varToRefDocNo, varFromRefDocDate,
            varToRefDocDate, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful RM_Acc_TCustomerAdvanceReceipt_QuickSearch
            (
                int varCompanyID,
                int varOrganizationUnitID,
                int varcustomerAdvanceReceiptID,
                int varReferenceID,
                byte varStatusID,
                int varSalesOrganizationID,
                short varcustomerAdvanceTypeSoftwareSubComponentID,
                string varTransactionnumber,
                byte varOneTimeRegularID,
                int varcustomerID,
                string varcustomerName,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {

            BL_Account.Account.Initialize_ClsRM_ACC_TCustomerAdvanceReceipt();
            return BL_Account.Account.ClsRM_ACC_TCustomerAdvanceReceipt.QuickSearch(Session, varCompanyID, varOrganizationUnitID,
            varcustomerAdvanceReceiptID, varReferenceID, varStatusID, varSalesOrganizationID, varcustomerAdvanceTypeSoftwareSubComponentID,
            varTransactionnumber, varOneTimeRegularID, varcustomerID, varcustomerName, varSituationID, out returnDataAdapter, out returnDataSet);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_TJournalVouchers_QuickSearch1
    (
        int varCompanyID,
        int varOrganizationUnitID,
        int varcustomerAdvanceReceiptID,
        int varReferenceID,
        byte varStatusID,
        int varSalesOrganizationID,
        short varcustomerAdvanceTypeSoftwareSubComponentID,
        string varTransactionnumber,
        byte varOneTimeRegularID,
        int varcustomerID,
        string varcustomerName,
        byte varSituationID,
        out DataSet returnDataSet,
        out SqlDataAdapter returnDataAdapter
    )
        {

            BL_Account.Account.Initialize_ClsFI_ACC_TJournalVouchers();
            return BL_Account.Account.ClsFI_ACC_TJournalVouchers.QuickSearch1(Session, varCompanyID, varOrganizationUnitID,
            varcustomerAdvanceReceiptID, varReferenceID, varStatusID, varSalesOrganizationID, varcustomerAdvanceTypeSoftwareSubComponentID,
            varTransactionnumber, varOneTimeRegularID, varcustomerID, varcustomerName, varSituationID, out returnDataAdapter, out returnDataSet);
        }

        [WebMethod]
        public byte Rm_ACC_TCustomerAdvanceReceipt_SavingValidations_Detail
         (
            int varCustomerAdvanceID,
            int varCustomerAdvanceReferenceID,
            short varRefDocSoftwaresubcomponentID,
            int varRefDocID,
            int varRefDocReferenceID,
            decimal varAmount,
            int varSituationID,
            out string varerr
            )
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TCustomerAdvanceReceipt();
            BL_Account.Account.Initialize_ClsFI_ACC_TBankReconciliation();
            varerr = BL_Account.Account.ClsFI_ACC_TBankReconciliation.Check_FI_ACC_TBankReconciliation(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt), varCustomerAdvanceID, varCustomerAdvanceReferenceID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two));


            return BL_Account.Account.ClsRM_ACC_TCustomerAdvanceReceipt.check_RM_ACC_TCustomerAdvanceReceipt_RefDocNo_Validation(varCustomerAdvanceID, varCustomerAdvanceReferenceID, varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, varAmount, varSituationID);
        }




        [WebMethod]
        public string Rm_ACC_TCustomerAdvanceReceipt_SavingValidations_Detail_Delete
         (
            int varCustomerAdvanceID,
            int varCustomerAdvanceReferenceID,
            short varRefDocSoftwaresubcomponentID,
            int varRefDocID,
            int varRefDocReferenceID,
            decimal varAmount,
            int varSituationID
            )
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TCustomerAdvanceReceipt();
            BL_Account.Account.Initialize_ClsFI_ACC_TBankReconciliation();

            return BL_Account.Account.ClsFI_ACC_TBankReconciliation.Check_FI_ACC_TBankReconciliation(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt), varCustomerAdvanceID, varCustomerAdvanceReferenceID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Five));

            //BL_Account.Account.ClsRM_ACC_TCustomerAdvanceReceipt.check_RM_ACC_TCustomerAdvanceReceipt_RefDocNo_Validation(varCustomerAdvanceID, varCustomerAdvanceReferenceID, varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, varAmount, varSituationID);
        }
        [WebMethod]
        public byte Rm_ACC_TCustomerAdvanceReceipt_SavingValidations
         (
               int varOrganizationUnitID,
               int varCustomerID,
               int varCompanyID,
               int varBankID,
               int varCashID,
               byte varCurrencyID,
               byte varOneTimeRegularID,
               byte varReceiptRouteID,
              DateTime varTransactionDate,
              int varPageOrganizationUnitID
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


            //BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MPurchasingOrganization();
            //BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier();
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            BL_Account.Account.Initialize_ClsFI_ACC_MBankDetails();
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomer();
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();

            if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_LO_morganizationunit_deactivate(varOrganizationUnitID) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen;
            }

            if (varBankID != 0)
            {
                if (BL_Account.Account.ClsFI_ACC_MBankDetails.Check_FI_ACC_MBankDetail_Deactivate(varBankID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen;
                }
            }

            if (varCustomerID != 0)
            {
                if (BL_SalesDistribution.SalesDistribution.ClsSD_MCustomer.Check_SD_MCustomer_Deactivate(varCustomerID, varCompanyID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven;
                }
            }
            if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MCustomerGroupAccountDefination), varCustomerID, objLogin_Information.LoginReferenceID, 0, 0, 0, 0, varCurrencyID, varOneTimeRegularID, varTransactionDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Customer_Receivable_Account, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                varPageOrganizationUnitID) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo;
            }

            if (varReceiptRouteID == (byte)BL_Common.Common.Enum_Auto_fi_acc_bankcash.Bank)
            {
                if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition), varBankID, objLogin_Information.LoginReferenceID, 0, 0, 0, 0, varCurrencyID, varOneTimeRegularID, varTransactionDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Bank, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One), varPageOrganizationUnitID) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyThree;
                }
            }
            else
            {
                if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition), varCashID, objLogin_Information.LoginReferenceID, 0, 0, 0, 0, varCurrencyID, varOneTimeRegularID, varTransactionDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Cash, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFour;
                }

            }
            return 0;

        }

        #endregion

        #region PM_ACC_TSupplierOrderInvoice

        [WebMethod]
        public int PM_ACC_TSupplierOrderInvoice_Insert
            (
                int varOrganizationUnitID,
                byte varStatusID,
                byte varSuppOrderInvoiceCategoryID,
                int varInvoiceTypeUserDefineTypeID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                string varSupplierInvoiceNo,
                byte varOnetimeRegularID,
                int varSupplierID,
                int varBillingAddressClassManagementID,
                string varSupplierName,
                int varSupplierBranchID,
                byte varCurrencyID,
                decimal varExchangeRate,
                decimal varDRGRExchangeRate,
                short varRefDocSoftwareSubcomponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                decimal varAmount,
                decimal varTCDAmount,
                decimal varTCDDiscountAmount,
                decimal varItemTCDAmount,
                decimal varItemTCDDiscountAmount,
                decimal varAdjustmentAmount,
                decimal varSuspenseAmount,
                decimal varOtherTCDAmount,
                int varBankCreditDetailID,
                int varBankCreditDetailReferenceID,
                int varPayTermID,
                int varGroupTCDID,
                int varOtherGroupTCDID,
                DateTime varPaymentDueDate,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
                DataSet SQL_MyDataSet_OtherInvoiceTCDDetail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_AddressDetail_Information,
                out string varSupplierOrderInvoiceTransactionNumber
         )
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TSupplierOrderInvoice();
            return BL_Account.Account.ClsPM_ACC_TSupplierOrderInvoice.Insert(Session, varOrganizationUnitID, varStatusID,
                varSuppOrderInvoiceCategoryID, varInvoiceTypeUserDefineTypeID, varNumberingsystemID, varTransactionnumber, varTransactiondate,
                varReferenceEntryNumber, varEntryDate, varSupplierInvoiceNo, varOnetimeRegularID, varSupplierID, varBillingAddressClassManagementID,
                varSupplierName, varSupplierBranchID, varCurrencyID, varExchangeRate, varDRGRExchangeRate, varRefDocSoftwareSubcomponentID, varRefDocID, varRefDocReferenceID, varAmount, varTCDAmount, varTCDDiscountAmount,
                varItemTCDAmount, varItemTCDDiscountAmount, varAdjustmentAmount, varSuspenseAmount, varOtherTCDAmount, varBankCreditDetailID,
                varBankCreditDetailReferenceID, varPayTermID, varGroupTCDID, varOtherGroupTCDID, varPaymentDueDate, varRemark, varAutomaticNumberingSystem, varIsAuthorize,
                SQL_MyDataSet_Detail_Information, SQL_MyDataSet_InvoiceTCDDetail_Information, SQL_MyDataSet_OtherInvoiceTCDDetail_Information, SQL_MyDataSet_LanguageSetting_Information,
                SQL_MyDataSet_AddressDetail_Information, out varSupplierOrderInvoiceTransactionNumber);
        }

        [WebMethod]
        public int PM_ACC_TSupplierOrderInvoice_Update
            (
                int varSupplierOrderInvoiceID,
                int varReferenceID,
                int varInvoiceTypeUserDefineTypeID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                string varSupplierInvoiceNo,
                byte varOnetimeRegularID,
                int varSupplierID,
                int varBillingAddressClassManagementID,
                string varSupplierName,
                int varSupplierBranchID,
                byte varCurrencyID,
                decimal varExchangeRate,
                decimal varDRGRExchangeRate,
                decimal varAmount,
                decimal varTCDAmount,
                decimal varTCDDiscountAmount,
                decimal varItemTCDAmount,
                decimal varItemTCDDiscountAmount,
                decimal varAdjustmentAmount,
                decimal varSuspenseAmount,
                decimal varOtherTCDAmount,
                int varBankCreditDetailID,
                int varBankCreditDetailReferenceID,
                int varPayTermID,
                DateTime varPaymentDueDate,
                int varGroupTCDID,
                int varOtherGroupTCDID,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varUpdateReferenceData,
                bool varIsAuthorize,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
                DataSet SQL_MyDataSet_OtherInvoiceTCDDetail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_AddressDetail_Information)
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TSupplierOrderInvoice();
            return BL_Account.Account.ClsPM_ACC_TSupplierOrderInvoice.Update(Session, varSupplierOrderInvoiceID, varReferenceID,
                varInvoiceTypeUserDefineTypeID, varTransactionnumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, varSupplierInvoiceNo,
                varOnetimeRegularID, varSupplierID, varBillingAddressClassManagementID, varSupplierName, varSupplierBranchID,
                varCurrencyID, varExchangeRate, varDRGRExchangeRate, varAmount, varTCDAmount, varTCDDiscountAmount, varItemTCDAmount, varItemTCDDiscountAmount,
                varAdjustmentAmount, varSuspenseAmount, varOtherTCDAmount, varBankCreditDetailID, varBankCreditDetailReferenceID, varPayTermID,
                varPaymentDueDate, varGroupTCDID, varOtherGroupTCDID, varRemark, varAutomaticNumberingSystem, varUpdateReferenceData, varIsAuthorize,
                SQL_MyDataSet_Detail_Information, SQL_MyDataSet_InvoiceTCDDetail_Information, SQL_MyDataSet_OtherInvoiceTCDDetail_Information, SQL_MyDataSet_LanguageSetting_Information,
                SQL_MyDataSet_AddressDetail_Information);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PM_ACC_TSupplierOrderInvoice_Search
        (
                int varOrganizationUnitID,
                int varSupplierOrderInvoiceID,
                byte varStatusID,
                byte varSuppOrderInvoiceCategoryID,
                int varPurchasecategoryID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                string varSupplierInvoiceNo,
                string varReversalTransactionnumber,
                DateTime varReversalTransactiondate,
                byte varOnetimeRegularID,
                int varSupplierID,
                string varSupplierName,
                int varSupplierBranchID,
                int varPayTermID,
                int varGroupTCDID,
                int varOtherGroupTCDID,
                byte varCurrencyID,
                short varRefDocSoftwareSubcomponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                int varBankCreditDetailID,
                int varBankCreditDetailReferenceID,
                DateTime varPaymentDueDate,
                string varRemark,
                string varReversalRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {

            BL_Account.Account.Initialize_ClsPM_ACC_TSupplierOrderInvoice();
            return BL_Account.Account.ClsPM_ACC_TSupplierOrderInvoice.Search(Session, varOrganizationUnitID, varSupplierOrderInvoiceID,
                varStatusID, varSuppOrderInvoiceCategoryID, varPurchasecategoryID, varNumberingsystemID, varTransactionnumber,
                varTransactiondate, varReferenceEntryNumber, varEntryDate, varSupplierInvoiceNo, varReversalTransactionnumber, varReversalTransactiondate,
                varOnetimeRegularID, varSupplierID, varSupplierName, varSupplierBranchID, varPayTermID, varGroupTCDID, varOtherGroupTCDID, varCurrencyID, varRefDocSoftwareSubcomponentID, varRefDocID, varRefDocReferenceID,
                varBankCreditDetailID, varBankCreditDetailReferenceID, varPaymentDueDate, varRemark, varReversalRemark,
                out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PM_ACC_TSupplierOrderInvoice_Search_Detail_Information
            (
                int varSupplierOrderInvoiceDetailID,
                int varReferenceID,
                int varSupplierOrderInvoiceID,
                byte varSuppOrderInvoiceCategoryID,
                int varOneTimeRegularID,
                int varSupplierID,
                string varSupplier,
                short varRefDocSoftwareSubcomponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                byte varCurrencyID,
                short varDrGrSoftwareSubcomponentID,
                string varFromDrGrNo,
                string varToDrGrNo,
                byte varSituationID,
                DataSet varDataSet,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter

            )
        {

            BL_Account.Account.Initialize_ClsPM_ACC_TSupplierOrderInvoice();
            return BL_Account.Account.ClsPM_ACC_TSupplierOrderInvoice.Search_Detail_Information(Session,
                    varSupplierOrderInvoiceDetailID, varReferenceID, varSupplierOrderInvoiceID,
                    varSuppOrderInvoiceCategoryID, varOneTimeRegularID, varSupplierID, varSupplier,
                    varRefDocSoftwareSubcomponentID, varRefDocID, varRefDocReferenceID, varCurrencyID, varDrGrSoftwareSubcomponentID, varFromDrGrNo,
                    varToDrGrNo, varSituationID, varDataSet, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PM_ACC_TSupplierOrderInvoice_QuickSearch
            (
                    int varCompanyID,
                    int varOrganizationUnitID,
                    int varWarehouseID,
                    int varSupplierOrderInvoiceID,
                    byte varStatusID,
                    byte varSuppOrderInvoiceCategoryID,
                    string varTransactionnumber,
                    int varOnetimeRegularID,
                    int varSupplierID,
                    string varSupplierName,
                    bool varBalanceAmountWise,
                    byte varSituationID,
                    out DataSet returnDataSet,
                    out SqlDataAdapter returnDataAdapter
            )
        {

            BL_Account.Account.Initialize_ClsPM_ACC_TSupplierOrderInvoice();
            return BL_Account.Account.ClsPM_ACC_TSupplierOrderInvoice.QuickSearch(Session, varCompanyID, varOrganizationUnitID, varWarehouseID,
                varSupplierOrderInvoiceID, varStatusID, varSuppOrderInvoiceCategoryID, varTransactionnumber,
                varOnetimeRegularID, varSupplierID, varSupplierName, varBalanceAmountWise, varSituationID,
                out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public byte PM_ACC_TSupplierOrderInvoice_SavingValidations_Reverse
         (int varSupplierOrderInvoiceID,
               int varReferenceID

            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Account.Account.Initialize_ClsPM_ACC_TSupplierOrderInvoice();

            if (BL_Account.Account.ClsPM_ACC_TSupplierOrderInvoice.check_PM_ACC_TSupplierOrderInvoice(varSupplierOrderInvoiceID, varReferenceID, 0, 0, 0, 0, 0, 0, 0, (byte)BL_Common.Common.Enum_SituationID.Three) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortySeven;

            }
            return 0;
        }


        [WebMethod]
        public byte PM_ACC_TSupplierOrderInvoice_SavingValidations
         (
               int varCompanyID,
               int varOrganizationUnitID,
               int varSupplierID,
               int varParentPaytermID,
               int varPaytermID,
               int varGroupTCDID,
               int varOtherGroupTCDID,
               int varReferenceID,
               byte varCurrencyID,
               DateTime varTransactionDate,
               byte varInvoiceCategoryID,
               int varPurchaseCategoryID,
               int varPageOrganizationUnitID
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier();
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            BL_Admin.Admin.Initialize_ClsAdmin_MUserDefinedType();
            BL_Account.Account.Initialize_ClsACC_MPayTerm();
            BL_Account.Account.Initialize_ClsFI_ACC_MGroupTCDDetail();
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();
            BL_Account.Account.Initialize_ClsPM_ACC_TSupplierOrderInvoice();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MPurchaseCategory();
            BL_Admin.Admin.Initialize_ClsAdmin_MCompany();

            if (varCompanyID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MCompany.Check_Admin_MCompany_Deactivate(varCompanyID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company;
                }
            }

            if (varOrganizationUnitID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_LO_morganizationunit_deactivate(varOrganizationUnitID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit;
                }
            }
            if (varSupplierID != 0)
            {
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MSupplier.Check_MM_MSupplier_Deactivated(objLogin_Information.LoginCompanyID, varSupplierID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Supplier;

                }
            }

            if (varPaytermID != 0)
            {
                if (BL_Account.Account.ClsACC_MPayTerm.Check_Acc_mpayterm_Deactivated(varParentPaytermID, varPaytermID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_PayTerm;
                }
            }
            if (varGroupTCDID != 0)
            {
                if (BL_Account.Account.ClsFI_ACC_MGroupTCDDetail.Check_FI_acc_mgrouptcd_Deactivated(varGroupTCDID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Group_TCD;
                }
            }
            if (varOtherGroupTCDID != 0)
            {
                if (BL_Account.Account.ClsFI_ACC_MGroupTCDDetail.Check_FI_acc_mgrouptcd_Deactivated(varOtherGroupTCDID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Group_TCD;
                }
            }

            if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MPostingAccountDefination),
                Convert.ToInt32(BL_Common.Common.Enum_Auto_fi_acc_postingaccounttype.Supplier_Suspense), varReferenceID, 0, 0, 0, 0, varCurrencyID, 0, varTransactionDate, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One), varPageOrganizationUnitID) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forty;
            }

            if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MSupplierGroupAccountDefination), varSupplierID, varReferenceID, 0, 0, 0, 0, varCurrencyID, Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular), varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Supplier_Payable_Account), 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                varPageOrganizationUnitID) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyOne;
            }

            if (varPurchaseCategoryID != 0)
            {
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MPurchaseCategory.check_MM_mpurchaseCategory(varPurchaseCategoryID, objLogin_Information.LoginUserID, (byte)BL_Common.Common.Enum_SituationID.One) == false)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Account_InvalidUserRights;
                }
            }
            return 0;
        }
        [WebMethod]
        public byte PM_ACC_TSupplierOrderInvoice_SavingValidations_Detail
            (
               int varSupplierOrderInvoiceID,
               int varSupplierOrderInvoiceReferenceID,
               short varRefDocSoftwaresubcomponentID,
               int varRefDocID,
               int varRefDocReferenceID,
               int varRefDocDetailID,
               decimal varSupplierOrderInvoiceUnits,
               byte varItemNatureID,
               int varCompanyID,
               int varItemID,
               int varUOMID,
               int varOrganizationUnitID,
               int varReferenceID,
               byte varCurrencyID,
               DateTime varTransactionDate,
               DateTime varRefDocDate,
               byte varInvoiceCategoryID,
               int varPageOrganizationUnitID

            )
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);



            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MUOM();
            BL_Account.Account.Initialize_ClsPM_ACC_TSupplierOrderInvoice();
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();

            if (varItemNatureID == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
            {
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, varReferenceID, varCompanyID, varOrganizationUnitID, 0, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two), Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_HundredThirtySix;
                }
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, varReferenceID, varCompanyID, varOrganizationUnitID, 0, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two), Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) == false)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_HundredFiftySix;
                }
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, varReferenceID, varCompanyID, varOrganizationUnitID, 0, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two), Convert.ToByte(BL_Common.Common.Enum_SituationID.Five)) == false)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_HundredFiftyEight;
                }
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, varReferenceID, varCompanyID, varOrganizationUnitID, 0, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two), Convert.ToByte(BL_Common.Common.Enum_SituationID.Four)) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_HundredFiftySeven;//for Item Locking
                }
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(varUOMID, varItemID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) == false)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_HundredSixty;
                }
            }

            if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(varUOMID, varItemID, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_HundredThirtySeven;
            }

            if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination), varItemID, varReferenceID, 0, 0, 0, 0, varCurrencyID, varItemNatureID, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Stock_Account), 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
            {
                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Account_For_Item;
            }

            if (BL_Account.Account.ClsPM_ACC_TSupplierOrderInvoice.check_PM_ACC_TSupplierOrderInvoice(varSupplierOrderInvoiceID, varSupplierOrderInvoiceReferenceID,
                varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, varRefDocDetailID, varItemID, varUOMID, varSupplierOrderInvoiceUnits, (byte)BL_Common.Common.Enum_SituationID.One) == false)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyFive;
            }

            if (BL_Account.Account.ClsPM_ACC_TSupplierOrderInvoice.check_PM_ACC_TSupplierOrderInvoice(varSupplierOrderInvoiceID, varSupplierOrderInvoiceReferenceID, varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, varRefDocDetailID, varItemID, varUOMID, varSupplierOrderInvoiceUnits, (byte)BL_Common.Common.Enum_SituationID.Two) == false)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortySix;
            }

            if (varRefDocDate.Date > varTransactionDate.Date)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyOne;
            }


            return 0;
        }

        #endregion

        #region PM_ACC_TSupplierDirectInvoice

        [WebMethod]
        public int PM_ACC_TSupplierDirectInvoice_Insert
            (
                int varOrganizationUnitID,
                byte varStatusID,
                short varSupplierInvoiceCategorySoftwareSubComponentID,
                int varPurchaseCategoryID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                string varSupplierInvoiceNo,
                byte varOnetimeRegularID,
                int varSupplierID,
                int varBillingAddressClassManagementID,
                string varSupplierName,
                int varSupplierBranchID,
                byte varCurrencyID,
                decimal varExchangeRate,
                decimal varAmount,
                decimal varTCDAmount,
                decimal varTCDDiscountAmount,
                decimal varItemTCDAmount,
                decimal varItemTCDDiscountAmount,
                decimal varAdjustmentAmount,
                decimal varSuspenseAmount,
                decimal varOtherTCDAmount,
                int varBankCreditDetailID,
                int varBankCreditDetailReferenceID,
                int varPayTermID,
                DateTime varPaymentDueDate,
                int varGroupTCDID,
                int varOtherGroupTCDID,
                short varRefDocSoftwaresubcomponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
                DataSet SQL_MyDataSet_InvoiceOtherTCDDetail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_AddressDetail_Information,
                decimal varTDSAmount, //added by VivEk
                byte varFormID,
                DataSet SQL_MyDataSet_CostCenterDetail_Information,
                out string varSupplierDirectInvoiceTransactionNumber,
                decimal varStockTaxAmt,
            DateTime varSupplierInvoicedate,
            bool IsRCMinvoice,
             decimal varGSTAmount

            )
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TSupplierDirectInvoice();
            return BL_Account.Account.ClsPM_ACC_TSupplierDirectInvoice.Insert(Session, varOrganizationUnitID, varStatusID,
                varSupplierInvoiceCategorySoftwareSubComponentID, varPurchaseCategoryID, varNumberingsystemID, varTransactionnumber,
                varTransactiondate, varReferenceEntryNumber, varEntryDate, varSupplierInvoiceNo, varOnetimeRegularID, varSupplierID, varBillingAddressClassManagementID, varSupplierName,
                varSupplierBranchID, varCurrencyID, varExchangeRate, varAmount, varTCDAmount, varTCDDiscountAmount, varItemTCDAmount,
                varItemTCDDiscountAmount, varAdjustmentAmount, varSuspenseAmount, varOtherTCDAmount, varBankCreditDetailID, varBankCreditDetailReferenceID, varPayTermID,
                varPaymentDueDate, varGroupTCDID, varOtherGroupTCDID, varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, varRemark, varAutomaticNumberingSystem,
                varIsAuthorize, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_InvoiceTCDDetail_Information, SQL_MyDataSet_InvoiceOtherTCDDetail_Information,
                SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_AddressDetail_Information, varTDSAmount, varFormID, SQL_MyDataSet_CostCenterDetail_Information, out varSupplierDirectInvoiceTransactionNumber, varStockTaxAmt, varSupplierInvoicedate, IsRCMinvoice, varGSTAmount);
        }

        [WebMethod]
        public int PM_ACC_TSupplierDirectInvoice_Update
            (
                int varSupplierDirectInvoiceID,
                int varReferenceID,
                int varPurchaseCategoryID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                string varSupplierInvoiceNo,
                byte varOnetimeRegularID,
                int varSupplierID,
                int varBillingAddressClassManagementID,
                string varSupplierName,
                int varSupplierBranchID,
                byte varCurrencyID,
                decimal varExchangeRate,
                decimal varAmount,
                decimal varTCDAmount,
                decimal varTCDDiscountAmount,
                decimal varItemTCDAmount,
                decimal varItemTCDDiscountAmount,
                decimal varAdjustmentAmount,
                decimal varSuspenseAmount,
                decimal varOtherTCDAmount,
                int varBankCreditDetailID,
                int varBankCreditDetailReferenceID,
                int varPayTermID,
                DateTime varPaymentDueDate,
                int varGroupTCDID,
                int varOtherGroupTCDID,
                short varRefDocSoftwaresubcomponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varUpdateReferenceData,
                bool varIsAuthorize,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
                DataSet SQL_MyDataSet_InvoiceOtherTCDDetail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_AddressDetail_Information,
                decimal varTDSAmount,
                byte varFormID,
                DataSet SQL_MyDataSet_CostCenterDetail_Information,
                decimal varStockTaxAmt,
            DateTime varSupplierInvoicedate, bool IsRCMinvoice, int varSupplierInvoiceCategorySoftwareSubComponentID,
            decimal varGSTAmount
            )
        {

            BL_Account.Account.Initialize_ClsPM_ACC_TSupplierDirectInvoice();
            return BL_Account.Account.ClsPM_ACC_TSupplierDirectInvoice.Update(Session, varSupplierDirectInvoiceID, varReferenceID,
               varPurchaseCategoryID, varTransactionnumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, varSupplierInvoiceNo,
               varOnetimeRegularID, varSupplierID, varBillingAddressClassManagementID, varSupplierName, varSupplierBranchID, varCurrencyID, varExchangeRate,
               varAmount, varTCDAmount, varTCDDiscountAmount, varItemTCDAmount, varItemTCDDiscountAmount, varAdjustmentAmount,
               varSuspenseAmount, varOtherTCDAmount, varBankCreditDetailID, varBankCreditDetailReferenceID, varPayTermID, varPaymentDueDate, varGroupTCDID, varOtherGroupTCDID,
               varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, varRemark, varAutomaticNumberingSystem,
               varUpdateReferenceData, varIsAuthorize, SQL_MyDataSet_Detail_Information,
               SQL_MyDataSet_InvoiceTCDDetail_Information,
               SQL_MyDataSet_InvoiceOtherTCDDetail_Information,
               SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_AddressDetail_Information,
               varTDSAmount, varFormID, SQL_MyDataSet_CostCenterDetail_Information, varStockTaxAmt, varSupplierInvoicedate, IsRCMinvoice, varSupplierInvoiceCategorySoftwareSubComponentID, varGSTAmount);
        }
        [WebMethod]
        public int PM_acc_tSupplierDirectInvoice_Delete
            (int varDeletedCreditDebitID,
            int varReferenceID)
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TSupplierDirectInvoice();
            return BL_Account.Account.ClsPM_ACC_TSupplierDirectInvoice.Delete(varDeletedCreditDebitID, varReferenceID);
        }

        [WebMethod]
        public int Delete_Detail_Information_ON_Supplier_Chenge
            (
            int varReferenceID,
            int varSupplierDirectInvoiceID,
            int varSupplierDirectInvoiceDetailID
            )
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TSupplierDirectInvoice();
            return BL_Account.Account.ClsPM_ACC_TSupplierDirectInvoice.Detail_Information_ON_Supplier_Chenge(varReferenceID, varSupplierDirectInvoiceID, varSupplierDirectInvoiceDetailID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PM_ACC_TSupplierDirectInvoice_Search
            (
                int varOrganizationUnitID,
                int varSupplierDirectInvoiceID,
                byte varStatusID,
                short varSupplierInvoiceCategorySoftwareSubComponentID,
                int varPurchaseCategoryID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                string varSupplierInvoiceNumber,
                string varReversalTransactionnumber,
                DateTime varReversalTransactiondate,
                byte varOnetimeRegularID,
                int varSupplierID,
                string varSupplierName,
                int varSupplierBranchID,
                byte varCurrencyID,
                int varBankCreditDetailID,
                int varPayTermID,
                DateTime varPaymentDueDate,
                int varGroupTCDID,
                int varOtherGroupTCDID,
                short varRefDocSoftwaresubcomponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                string varRemark,
                string varReversalRemark,
                byte varFormID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            returnDataSet = null;
            returnDataAdapter = null;
            BL_Account.Account.Initialize_ClsPM_ACC_TSupplierDirectInvoice();
            return BL_Account.Account.ClsPM_ACC_TSupplierDirectInvoice.Search(Session, varOrganizationUnitID, varSupplierDirectInvoiceID, varStatusID,
            varSupplierInvoiceCategorySoftwareSubComponentID, varPurchaseCategoryID, varNumberingsystemID, varTransactionnumber, varTransactiondate,
            varReferenceEntryNumber, varEntryDate, varSupplierInvoiceNumber, varReversalTransactionnumber, varReversalTransactiondate, varOnetimeRegularID,
            varSupplierID, varSupplierName, varSupplierBranchID, varCurrencyID, varBankCreditDetailID, varPayTermID, varPaymentDueDate, varGroupTCDID,
            varOtherGroupTCDID, varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, varRemark, varReversalRemark, varFormID,
            out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        //Admin_Muser_companyorganizationunit_search
        public DataSet PM_ACC_TSupplierDirectInvoice_Search_Detail_Information
            (
                int varSupplierDirectInvoiceDetailID,
                int varReferenceID,
                int varSupplierDirectInvoiceID,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                byte varSituationID
            )
        {
            DataSet Sql_MyDataSet;
            BL_Account.Account.Initialize_ClsPM_ACC_TSupplierDirectInvoice();
            Sql_MyDataSet = BL_Account.Account.ClsPM_ACC_TSupplierDirectInvoice.Search_Detail_Information(Session, varSupplierDirectInvoiceDetailID, varReferenceID, varSupplierDirectInvoiceID, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID, varSituationID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PM_ACC_TSupplierDirectInvoice_QuickSearch
            (short varSoftwareSubComponent,
                    int varCompanyID,
                    int varOrganizationUnitID,
                    int varWarehouseID,
                    int varSupplierDirectInvoiceID,
                    short varSupplierInvoiceCategorySoftwareSubComponentID,
                    byte varStatusID,
                    string varTransactionnumber,
                    int varOnetimeRegularID,
                    int varSupplierID,
                    string varSupplierName,
                    bool varBalanceAmountWise,
                    byte varSituationID,
                    out DataSet returnDataSet,
                    out SqlDataAdapter returnDataAdapter)
        {

            BL_Account.Account.Initialize_ClsPM_ACC_TSupplierDirectInvoice();
            return BL_Account.Account.ClsPM_ACC_TSupplierDirectInvoice.QuickSearch(Session, varSoftwareSubComponent, varCompanyID, varOrganizationUnitID,
                varWarehouseID, varSupplierDirectInvoiceID, varSupplierInvoiceCategorySoftwareSubComponentID, varStatusID,
                varTransactionnumber, varOnetimeRegularID, varSupplierID, varSupplierName, varBalanceAmountWise,
                varSituationID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public byte PM_ACC_TSupplierDirectInvoice_SavingValidations

         (
               int varOrganizationUnitID,
               int varSupplierID,
               int varCompanyID,
               int varParentPaytermID,
               int varPaytermID,
               int varGroupTCDID,
               int varOtherGroupTCDID,
               int varSupplierDirectInvoiceID,
               int varReferenceID,
               byte varCurrencyID,
               decimal varExchangeRate,
               byte vatOneTimeRegularID,
               DateTime varTransactionDate,
               DataSet SQL_MyDataSet_OtherTCDDetail_Information,
               decimal varNetAmount,
               int varPageOrganizationUnitID
            //  byte varAccountDefinationUsageTypeID,

            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier();
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            BL_Admin.Admin.Initialize_ClsAdmin_MUserDefinedType();
            BL_Account.Account.Initialize_ClsACC_MPayTerm();
            BL_Account.Account.Initialize_ClsFI_ACC_MGroupTCDDetail();
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();
            BL_Account.Account.Initialize_ClsFI_ACC_MExchangeRate();
            BL_Admin.Admin.Initialize_ClsAdmin_MCompany();


            //bool varValid = false;
            //bool varDeactivate = false;
            //bool varBlockPayment = false;
            //bool varIndividualPayment = false;
            //byte varOutPutSituationID = 0;

            if (varCompanyID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MCompany.Check_Admin_MCompany_Deactivate(varCompanyID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company;
                }
            }

            if (varOrganizationUnitID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_LO_morganizationunit_deactivate(varOrganizationUnitID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix;
                }
            }

            if (varNetAmount != 0)
            {
                if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MSupplierGroupAccountDefination, varSupplierID, varReferenceID, 0, 0, 0, 0, varCurrencyID, vatOneTimeRegularID, varTransactionDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Supplier_Payable_Account, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyNine;
                }
            }

            //if (varSupplierID != 0)
            //{
            //    if (BL_MaterialManagement.MaterialManagement.ClsMM_MSupplier.Check_MM_MSupplier_Valid(Session,varSupplierID,varCompanyID,varOrganizationUnitID,Convert.ToByte(BL_Common.Common.Enum_SituationID.One),out varValid,out varOutPutSituationID,out varDeactivate,out varIndividualPayment,out varBlockPayment) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            //    {
            //        if (varDeactivate)
            //        {
            //            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Supplier;
            //        }
            //    }
            //    if (BL_MaterialManagement.MaterialManagement.ClsMM_MSupplier.Check_MM_MSupplier_Valid(Session, varSupplierID, varCompanyID, varOrganizationUnitID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two), out varValid, out varOutPutSituationID, out varDeactivate, out varIndividualPayment, out varBlockPayment) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            //    {
            //        if (varValid)
            //        {
            //            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Supplier_InvalidUser_Rights;
            //        }
            //    }
            //    if (BL_MaterialManagement.MaterialManagement.ClsMM_MSupplier.Check_MM_MSupplier_Valid(Session, varSupplierID, varCompanyID, varOrganizationUnitID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Three), out varValid, out varOutPutSituationID, out varDeactivate, out varIndividualPayment, out varBlockPayment) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            //    {
            //        if (varValid)
            //        {
            //            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Supplier_Unavailable_OrgUnit;
            //        }
            //    }
            //}

            if (varPaytermID != 0)
            {
                if (BL_Account.Account.ClsACC_MPayTerm.Check_Acc_mpayterm_Deactivated(varParentPaytermID, varPaytermID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive;
                }
            }
            if (varGroupTCDID != 0)
            {
                if (BL_Account.Account.ClsFI_ACC_MGroupTCDDetail.Check_FI_acc_mgrouptcd_Deactivated(varGroupTCDID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySix;
                }
            }
            //if (varOtherGroupTCDID != 0)
            //{
            //    if (BL_Account.Account.ClsFI_ACC_MGroupTCDDetail.Check_FI_acc_mgrouptcd_Deactivated(varOtherGroupTCDID) == true)
            //    {
            //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySeven;
            //    }
            //}
            if (varOtherGroupTCDID != 0)
            {
                bool varValueProvided = false;
                if (BL_Account.Account.ClsFI_ACC_MGroupTCDDetail.Check_FI_acc_mgrouptcd_Deactivated(varOtherGroupTCDID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyNine;
                }

                if (SQL_MyDataSet_OtherTCDDetail_Information == null && varSupplierDirectInvoiceID == 0)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyEight;
                }
                else if (SQL_MyDataSet_OtherTCDDetail_Information == null && varSupplierDirectInvoiceID != 0)
                {
                    SQL_MyDataSet_OtherTCDDetail_Information = BL_General.General.ClsCommon_TCD_Detail.Search(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice), varSupplierDirectInvoiceID, varReferenceID, varOtherGroupTCDID, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.OTHER), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

                    for (int i = 0; i < SQL_MyDataSet_OtherTCDDetail_Information.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToDecimal(SQL_MyDataSet_OtherTCDDetail_Information.Tables[0].Rows[i]["Percentage"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_OtherTCDDetail_Information.Tables[0].Rows[i]["Percentage"]) != 0 || Convert.ToDecimal(SQL_MyDataSet_OtherTCDDetail_Information.Tables[0].Rows[i]["Amount"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_OtherTCDDetail_Information.Tables[0].Rows[i]["Amount"]) != 0)
                        {
                            varValueProvided = true;
                        }
                        if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCDAccountDefination), Convert.ToInt32(SQL_MyDataSet_OtherTCDDetail_Information.Tables[0].Rows[i]["TCDID"]), varReferenceID, 0, 0, 0, 0, Convert.ToByte(objLogin_Information.LocalCurrencyID), 0, varTransactionDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Purchase, (byte)BL_Common.Common.Enum_DebitCredit.Credit, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                        {
                            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_For_UnAvailable_OtherTCDAccount;

                        }
                    }
                }
                else
                {
                    for (int i = 0; i < SQL_MyDataSet_OtherTCDDetail_Information.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToDecimal(SQL_MyDataSet_OtherTCDDetail_Information.Tables[0].Rows[i]["Percentage"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_OtherTCDDetail_Information.Tables[0].Rows[i]["Percentage"]) != 0 || Convert.ToDecimal(SQL_MyDataSet_OtherTCDDetail_Information.Tables[0].Rows[i]["Amount"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_OtherTCDDetail_Information.Tables[0].Rows[i]["Amount"]) != 0)
                        {
                            varValueProvided = true;
                        }
                        if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCDAccountDefination), Convert.ToInt32(SQL_MyDataSet_OtherTCDDetail_Information.Tables[0].Rows[i]["TCDID"]), varReferenceID, 0, 0, 0, 0, Convert.ToByte(objLogin_Information.LocalCurrencyID), 0, varTransactionDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Purchase, (byte)BL_Common.Common.Enum_DebitCredit.Credit, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                        {
                            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_For_UnAvailable_OtherTCDAccount;

                        }
                    }
                }
                if (varValueProvided == false)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyEight;
                }
            }
            int varError_Number = 0;
            decimal ActualExchangeRate, varToleranceLimit, varTolerancePercentage;

            varError_Number = BL_Account.Account.ClsFI_ACC_MExchangeRate.Get_ExchangeRateDetail(Session, varTransactionDate, varCurrencyID, out ActualExchangeRate, out varTolerancePercentage, out varToleranceLimit);

            if ((varToleranceLimit != 0) || (varTolerancePercentage != 0))
            {
                if (varToleranceLimit != 0)
                {
                    if ((Convert.ToDecimal(varExchangeRate) > (ActualExchangeRate + varToleranceLimit)) || (Convert.ToDecimal(varExchangeRate) < (ActualExchangeRate - varToleranceLimit)))
                    {
                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ExchangeRate_OutSideToleranceLimit;
                    }
                }
                else
                {
                    if ((Convert.ToDecimal(varExchangeRate) > (((ActualExchangeRate / 100) * varTolerancePercentage) + ActualExchangeRate)) || (Convert.ToDecimal(varExchangeRate) < ((ActualExchangeRate - (ActualExchangeRate / 100) * varTolerancePercentage))))
                    {
                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ExchangeRate_OutSideTolerancePercent;
                    }
                }
            }

            return 0;
        }

        [WebMethod]
        public byte PM_ACC_TSupplierDirectInvoice_Purches_Suspence_check

         (
               int varItemID,
               int varReferenceID,
               byte varCurrencyID,
               DateTime varTransactionDate,
               decimal varNetRate,
               decimal varUnits,
               int varPageOrganizationUnitID
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();

            if (varNetRate * varUnits != 0)
            {
                if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MPostingAccountDefination, (byte)BL_Common.Common.Enum_Auto_fi_acc_postingaccounttype.Purchase_Suspense, varReferenceID, 0, 0, 0, 0, Convert.ToByte(objLogin_Information.LocalCurrencyID), 0, varTransactionDate, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyEight;
                }
            }

            return 0;
        }
        [WebMethod]
        public byte PM_ACC_TSupplierDirectInvoice_Stock_check

         (
               int varItemID,
               int varReferenceID,
               byte varCurrencyID,
               DateTime varTransactionDate,
               byte varItemNatureID,
               decimal varNetRate,
               decimal varUnits,
               int varPageOrganizationUnitID
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();

            if (varNetRate * varUnits != 0)
            {
                if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination, varItemID, varReferenceID, 0, 0, 0, 0, varCurrencyID, varItemNatureID, varTransactionDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Stock_Account, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortySix;
                }
            }

            return 0;
        }


        [WebMethod]
        public string PM_ACC_TSupplierDirectInvoice_RefDoc_Validation
         (
              int varSupplierDirectInvoiceID,
            int varSupplierDirectInvoiceReferenceID,
            short varRefDocSoftwaresubcomponentID,
            int varRefDocID,
            int varRefDocReferenceID,
            int varRefDocDetailID,
            int varItemID,
            int varUOMID,
            decimal varUnits,
            int varSituationID
            )
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TSupplierDirectInvoice();

            return BL_Account.Account.ClsPM_ACC_TSupplierDirectInvoice.check_PM_ACC_TSupplierDirectInvoice_RefDocNo_Validation(varSupplierDirectInvoiceID, varSupplierDirectInvoiceReferenceID, varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, varRefDocDetailID, varItemID, varUOMID, varUnits, varSituationID);
        }


        [WebMethod]
        public byte PM_ACC_TSupplierDirectInvoice_SavingValidations_Detail
            (short varRefDocSoftwaresubcomponentID,
               int varReferenceID,
               byte varCurrencyID,
               DateTime varTransactionDate,
               byte varAccountDefinationUsageTypeID,
               byte varCreditDebitID,
               int varInvoiceTypeID,
               byte varItemNatureID,
               int varCompanyID,
               int varItemID,
               int varExpenceTypeID,
               int varGroupTCDID,
               int varUOMID,
               short varInvoiceCategory,
               int varOrganizationUnitID,
               int varWarehouseID,
               int varStorageLocationID,
               decimal varNetRate,
               decimal varUnits,
               int varPageOrganizationUnitID
            )
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);



            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MUOM();
            BL_SalesDistribution.SalesDistribution.Initialize_SD_MPriceList();
            BL_Account.Account.Initialize_ClsFI_ACC_MGroupTCDDetail();
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            BL_Admin.Admin.Initialize_ClsAdmin_MCompany();
            //BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_MWarehouse();
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();



            if (varInvoiceCategory == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SupplierDirectInvoice_NonItemBased))
            {
                //if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_ACC_MGeneralLedgerAccount_deactivate(Convert.ToByte(objLogin_Information.LocalCurrencyID), varGeneralLedgerAccountID) == true)
                //{
                //    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight;
                //}

                if (varNetRate * varUnits != 0)
                {
                    if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MExpenseTypeAccountDefination, varExpenceTypeID, varReferenceID, 0, 0, 0, 0, varCurrencyID, 0, varTransactionDate, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortySeven;
                    }
                }
            }
            else
            {
                if (varItemNatureID == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
                {
                    //if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, 0, varCompanyID, 0, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Five)) == true)
                    //{
                    //    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyNine;
                    //}
                    //if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_Item_IsDeactivated(varItemID, objLogin_Information.LoginCompanyID) == true)
                    //{
                    //    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree;
                    //}
                }
                //if (varItemNatureID == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular) || varItemNatureID == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.ADHOC))
                //{
                //    if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session,0,varRefDocSoftwaresubcomponentID, varItemID, varReferenceID, 0, 0, 0, 0, varCurrencyID, varItemNatureID, varTransactionDate, varAccountDefinationUsageTypeID, varCreditDebitID, Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                //    {
                //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortySix;
                //    }
                //}


                if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(varUOMID, varItemID, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFour;
                }
                if (BL_Account.Account.ClsFI_ACC_MGroupTCDDetail.Check_FI_acc_mgrouptcd_Deactivated(varGroupTCDID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySix;
                }
                if (varOrganizationUnitID != 0)
                {
                    if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_LO_morganizationunit_deactivate(varOrganizationUnitID) == true)
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forty;
                    }
                }
                if (varWarehouseID != 0)
                {
                    //if (BL_WarehouseManagement.WarehouseManagement.ClsWM_MWarehouse.Check_WM_MWarehouse_Deactivate(varWarehouseID) == true)
                    //{
                    //    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyOne;
                    //}
                }
                if (varStorageLocationID != 0)
                {
                    if (BL_MaterialManagement.MaterialManagement.ClsMM_MStorageLocation.Check_MM_MStorageLocation_Deactivate(varStorageLocationID) == true)
                    {
                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Storage_Location;
                    }
                }


            }
            return 0;
        }



        #endregion

        #region PM_ACC_TSupplierAdvance

        [WebMethod]
        public int PM_ACC_TSupplierAdvance_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                short varSupplierAdvanceTypeSoftwareSubComponentID,
                byte varStatusID,
                int varOrganizationUnitID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                DateTime varReversalTransactionDate,
                byte varOnetimeRegularID,
                string varSupplierName,
                int varSupplierID,
                int varSupplierBranchID,
                byte varCurrencyID,
                decimal varExchangeRate,
                decimal varPayAmount,
                byte varPaymentReceiptRouteID,
                int varCashDetailID,
                int varBankDetailID,
                byte varPaymentReceiptModeID,
                string varInstrumentNumber,
                DateTime varInstrumentDate,
                decimal varBankCharges,
                DateTime varPaymentDueDate,
                string varRemark,
                string varReversalRemark,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                bool varIsProcess,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_CostCenterDetail_Information,
                out string varSupplierAdvanceTransactionNumber,
                out int varSupplierAdvanceID,
                out int varSupplierAdvanceReferenceID)
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TSupplierAdvance();
            return BL_Account.Account.ClsPM_ACC_TSupplierAdvance.Insert(Session, (short)varSoftwareSubComponentID, varSupplierAdvanceTypeSoftwareSubComponentID, varStatusID, varOrganizationUnitID, varNumberingsystemID,
                                                        varTransactionnumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, varReversalTransactionDate,
                                                        varOnetimeRegularID, varSupplierID, varSupplierName, varSupplierBranchID, varCurrencyID, varExchangeRate, varPayAmount, varPaymentReceiptRouteID, varCashDetailID, varBankDetailID, varPaymentReceiptModeID, varInstrumentNumber, varInstrumentDate, varBankCharges, varPaymentDueDate, varRemark,
                                                        varReversalRemark, varAutomaticNumberingSystem, varIsAuthorize, varIsProcess, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_CostCenterDetail_Information, out varSupplierAdvanceTransactionNumber,
                                                        out varSupplierAdvanceID, out varSupplierAdvanceReferenceID);
        }

        [WebMethod]
        public int PM_ACC_TSupplierAdvance_Update
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varSupplierAdvanceID,
                int varReferenceID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                byte varOnetimeRegularID,
                string varSupplierName,
                int varSupplierID,
                int varSupplierBranchID,
                byte varCurrencyID,
                decimal varExchangeRate,
                decimal varPayAmount,
                byte varPaymentReceiptRouteID,
                int varCashDetailID,
                int varBankDetailID,
                byte varPaymentReceiptModeID,
                string varInstrumentNumber,
                DateTime varInstrumentDate,
                decimal varBankCharges,
                DateTime varPaymentDueDate,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                bool varIsProcess,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_CostCenterDetail_Information)
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TSupplierAdvance();
            return BL_Account.Account.ClsPM_ACC_TSupplierAdvance.Update(Session, (short)varSoftwareSubComponentID, varSupplierAdvanceID, varReferenceID, varTransactionnumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, varOnetimeRegularID, varSupplierID, varSupplierName, varSupplierBranchID, varCurrencyID, varExchangeRate, varPayAmount, varPaymentReceiptRouteID, varCashDetailID, varBankDetailID, varPaymentReceiptModeID, varInstrumentNumber, varInstrumentDate, varBankCharges, varPaymentDueDate, varRemark, varAutomaticNumberingSystem, varIsAuthorize, varIsProcess, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_CostCenterDetail_Information);
        }

        [WebMethod]
        public int PM_ACC_TSupplierAdvance_Delete
            (int varSupplierAdvanceID,
                int varReferenceID)
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TSupplierAdvance();
            return BL_Account.Account.ClsPM_ACC_TSupplierAdvance.Delete(varSupplierAdvanceID, varReferenceID);
        }

        [WebMethod]
        public DataSet PM_ACC_TSupplierAdvance_Search
        (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
             int varOrganizationUnitID,
            int varSupplierAdvanceID,
                byte varStatusID,
                int varPurchasingOrganizationID,
                short varSupplierAdvanceTypeSoftwareSubComponentID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                DateTime varReversalTransactionDate,
                string varProcessReversalTransactionNumber,
                DateTime varProcessReversalTransactionDate,
                byte varOnetimeRegularID,
                string varSupplierName,
                int varSupplierID,
                int varSupplierBranchID,
                byte varCurrencyID,
                byte varPaymentReceiptRouteID,
                int varCashDetailID,
                int varBankDetailID,
                DateTime varPaymentDueDate,
                string varRemark,
                string varReversalRemark,
                string varProcessReversalRemark,
                out SqlDataAdapter returnDataAdapter)
        {
            DataSet Sql_MyDataSet;
            BL_Account.Account.Initialize_ClsPM_ACC_TSupplierAdvance();
            Sql_MyDataSet = BL_Account.Account.ClsPM_ACC_TSupplierAdvance.Search(Session, (short)varSoftwareSubComponentID, varOrganizationUnitID, varSupplierAdvanceID, varStatusID, varPurchasingOrganizationID, varSupplierAdvanceTypeSoftwareSubComponentID, varNumberingsystemID, varTransactionnumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, varReversalTransactionDate, varProcessReversalTransactionNumber, varProcessReversalTransactionDate, varOnetimeRegularID, varSupplierID, varSupplierName, varSupplierBranchID, varCurrencyID, varPaymentReceiptRouteID, varCashDetailID, varBankDetailID, varPaymentDueDate, varRemark, varReversalRemark, varProcessReversalRemark, out returnDataAdapter);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PM_ACC_TSupplierAdvance_QuickSearch
        (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varSupplierAdvanceID,
                byte varStatusID,
                int varPurchasingOrganizationID,
                short varSupplierAdvanceTypeSoftwareSubComponentID,
                string varTransactionnumber,
                byte varOneTimeRegularID,
                int varSupplierID,
                string varSupplierName,
                byte varSituationID,
                out SqlDataAdapter returnDataAdapter,
                out DataSet Sql_MyDataSet)
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TSupplierAdvance();
            return BL_Account.Account.ClsPM_ACC_TSupplierAdvance.QuickSearch(Session, (short)varSoftwareSubComponentID, varSupplierAdvanceID,
                varStatusID, varPurchasingOrganizationID, varSupplierAdvanceTypeSoftwareSubComponentID, varTransactionnumber,
                varOneTimeRegularID, varSupplierID, varSupplierName, varSituationID, out returnDataAdapter, out Sql_MyDataSet);
        }

        [WebMethod]

        public DataSet PM_ACC_TSupplierAdvance_Search_Detail_Information
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            int varSupplierAdvanceDetailID,
            int varReferenceID,
            int varSupplierAdvanceID,
            byte varSituationID,
            byte varOnetimeRegularID,
            int varSupplierID,
            string varSupplierName,
            byte varCurrencyID,
            short varRefDocSoftwareSubComponentID,
            int varPurchasingOrganizationID,
            string varFromRefDocNo,
            string varToRefDocNo,
            DateTime varFromRefDocDate,
            DateTime varToRefDocDate
            )
        {
            DataSet Sql_MyDataSet;
            BL_Account.Account.Initialize_ClsPM_ACC_TSupplierAdvance();
            Sql_MyDataSet = BL_Account.Account.ClsPM_ACC_TSupplierAdvance.Search_Detail_Information(Session, (short)varSoftwareSubComponentID, varSupplierAdvanceDetailID, varReferenceID, varSupplierAdvanceID, varSituationID, varOnetimeRegularID, varSupplierID, varSupplierName, varCurrencyID, varRefDocSoftwareSubComponentID, varPurchasingOrganizationID, varFromRefDocNo, varToRefDocNo, varFromRefDocDate, varToRefDocDate);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public byte PM_ACC_TSupplierAdvance_SavingValidationsDetail
        (
            int varSupplierAdvanceID,
            int varSupplierAdvanceReferenceID,
            short varRefDocSoftwaresubcomponentID,
            int varRefDocID,
            int varRefDocReferenceID,
            decimal varAmount,
            int varSituationID,
            int varStatusID
        )
        {

            BL_Account.Account.Initialize_ClsPM_ACC_TSupplierAdvance();
            BL_Account.Account.Initialize_ClsFI_ACC_TBankReconciliation();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            //if (BL_Account.Account.ClsFI_ACC_TBankReconciliation.Check_FI_ACC_TBankReconciliation(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance), varSupplierAdvanceID, varSupplierAdvanceReferenceID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) == true)
            //{
            //    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Reference_Found_For_Invoice_Reverse;
            //}
            if (varStatusID != (byte)BL_Common.Common.Enum_Common_Status.Process)
            {
                return BL_Account.Account.ClsPM_ACC_TSupplierAdvance.check_PM_ACC_TSupplierAdvance_RefDocNo_Validation(varSupplierAdvanceID, varSupplierAdvanceReferenceID, varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, varAmount, varSituationID);
            }
            else
            {
                return 0;
            }


        }


        [WebMethod]
        public byte PM_ACC_TSupplierAdvance_ProcessAndReverse
        (
            int varSupplierAdvanceID,
            int varSupplierAdvanceReferenceID,
            int varSituationID
        )
        {

            BL_Account.Account.Initialize_ClsPM_ACC_TSupplierAdvance();
            BL_Account.Account.Initialize_ClsFI_ACC_TBankReconciliation();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            return BL_Account.Account.ClsPM_ACC_TSupplierAdvance.check_PM_ACC_TSupplierAdvance_RefDocNo_Validation(varSupplierAdvanceID, varSupplierAdvanceReferenceID, 0, 0, 0, 0, varSituationID);


        }

        [WebMethod]
        public string PM_ACC_TSupplierAdvance_ProcessAndReverse_Delete
        (
            int varSupplierAdvanceID,
            int varSupplierAdvanceReferenceID,
            int varSituationID
        )
        {

            BL_Account.Account.Initialize_ClsPM_ACC_TSupplierAdvance();
            BL_Account.Account.Initialize_ClsFI_ACC_TBankReconciliation();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            return BL_Account.Account.ClsPM_ACC_TSupplierAdvance.check_PM_ACC_TSupplierAdvance_RefDocNo_Validation_Delete(varSupplierAdvanceID, varSupplierAdvanceReferenceID, 0, 0, 0, 0, varSituationID);


        }

        [WebMethod]
        public string PM_ACC_TSupplierAdvance_ReverseProcessed
        (
            int varSupplierAdvanceID,
            int varSupplierAdvanceReferenceID
        )
        {

            BL_Account.Account.Initialize_ClsPM_ACC_TSupplierAdvance();
            BL_Account.Account.Initialize_ClsFI_ACC_TBankReconciliation();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            return BL_Account.Account.ClsFI_ACC_TBankReconciliation.Check_FI_ACC_TBankReconciliation(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance), varSupplierAdvanceID, varSupplierAdvanceReferenceID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two));
            //{
            //    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Reference_Found_For_Invoice_Reverse;
            //}
            // return BL_Account.Account.ClsPM_ACC_TSupplierAdvance.check_PM_ACC_TSupplierAdvance_RefDocNo_Validation(varSupplierAdvanceID, varSupplierAdvanceReferenceID, 0, 0, 0, 0, varSituationID);


        }

        [WebMethod]
        public byte PM_ACC_TSupplierAdvance_SavingValidations
         (
               int varOrganizationUnitID,
               int varReferenceID,
               DateTime varTransactionDate,
               byte varCurrencyID,
               int varSupplierID,
               int varCompanyID,
               int varBankID,
               int varCashID,
               decimal varBankCharges,
               byte varPaymentRoute,
               decimal varExchangeRate,
               byte StatusID,
               byte onetimeregularSupplier,
               decimal varPaymentAmount,
               out decimal varValue,
               int varPageOrganizationUnitID


            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //bool varValid = false;
            //bool varDeactivate = false;
            //bool varBlockPayment = false;
            //bool varIndividualPayment = false;
            //byte varOutPutSituationID = 0;

            BL_Admin.Admin.Initialize_ClsAdmin_MRolePrivilege();

            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MPurchasingOrganization();
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier();
            BL_Account.Account.Initialize_ClsFI_ACC_MBankDetails();
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();
            BL_Account.Account.Initialize_ClsFI_ACC_MExchangeRate();

            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            varValue = 0;
            if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_LO_morganizationunit_deactivate(varOrganizationUnitID) == true)
            {
                //return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen;
                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit;
            }

            if (varBankID != 0)
            {
                if (BL_Account.Account.ClsFI_ACC_MBankDetails.Check_FI_ACC_MBankDetail_Deactivate(varBankID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen;
                }
            }
            if (StatusID == (byte)(BL_Common.Common.Enum_Common_Status.Process))
            {

                //if (BL_MaterialManagement.MaterialManagement.ClsMM_MSupplier.Check_MM_MSupplier_Deactivated(varCompanyID, varSupplierID) == true)
                //{
                //    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Supplier;
                //}
                //if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MSupplierGroupAccountDefination, varSupplierID, varReferenceID, 0, 0, 0, 0, varCurrencyID, vatOneTimeRegularID, varTransactionDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Supplier_Payable_Account, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MSupplierGroupAccountDefination), varSupplierID, varReferenceID, objLogin_Information.LoginFinancialYearID, varCompanyID, 0, varOrganizationUnitID, varCurrencyID, onetimeregularSupplier, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Supplier_Payable_Account), 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySix;
                }


                if (varPaymentRoute == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
                {
                    if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition), varBankID, varReferenceID, objLogin_Information.LoginFinancialYearID, varCompanyID, 0, varOrganizationUnitID, Convert.ToByte(objLogin_Information.LocalCurrencyID), 0, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Bank), Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Debit), Convert.ToByte(BL_Common.Common.Enum_SituationID.One), varPageOrganizationUnitID) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySeven;
                    }
                    if (varBankCharges != 0)
                    {
                        if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition), varBankID, varReferenceID, objLogin_Information.LoginFinancialYearID, varCompanyID, 0, varOrganizationUnitID, Convert.ToByte(objLogin_Information.LocalCurrencyID), 0, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Bank_charge), Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Debit), Convert.ToByte(BL_Common.Common.Enum_SituationID.One), varPageOrganizationUnitID) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                        {
                            return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySeven;
                        }
                    }
                }
                else
                {
                    if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition), varCashID, varReferenceID, objLogin_Information.LoginFinancialYearID, varCompanyID, 0, varOrganizationUnitID, Convert.ToByte(objLogin_Information.LocalCurrencyID), 0, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Cash), Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Debit), Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySeven;
                    }
                }


                bool varIsValid;
                byte varOutPutSituationID;
                BL_Admin.Admin.ClsAdmin_MRolePrivilege.Check_Admin_MRolePrivililege_Payment_Allowed(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance), objLogin_Information.LoginRoleID, varPaymentAmount, out varIsValid, out varValue, out varOutPutSituationID);

                if (varIsValid == false)
                {
                    switch (varOutPutSituationID)
                    {
                        case (byte)BL_Common.Common.Enum_SituationID.One:
                            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InvoicePaymentAmount_exceed;
                    }
                }

            }
            int varError_Number = 0;
            decimal ActualExchangeRate, varToleranceLimit, varTolerancePercentage;

            varError_Number = BL_Account.Account.ClsFI_ACC_MExchangeRate.Get_ExchangeRateDetail(Session, varTransactionDate, varCurrencyID, out ActualExchangeRate, out varTolerancePercentage, out varToleranceLimit);

            if ((varToleranceLimit != 0) || (varTolerancePercentage != 0))
            {
                if (varToleranceLimit != 0)
                {
                    if ((Convert.ToDecimal(varExchangeRate) > (ActualExchangeRate + varToleranceLimit)) || (Convert.ToDecimal(varExchangeRate) < (ActualExchangeRate - varToleranceLimit)))
                    {
                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ExchangeRate_OutSideToleranceLimit;
                    }
                }
                else
                {
                    if ((Convert.ToDecimal(varExchangeRate) > (((ActualExchangeRate / 100) * varTolerancePercentage) + ActualExchangeRate)) || (Convert.ToDecimal(varExchangeRate) < ((ActualExchangeRate - (ActualExchangeRate / 100) * varTolerancePercentage))))
                    {
                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ExchangeRate_OutSideTolerancePercent;
                    }
                }
            }

            return 0;
        }


        #endregion

        #region PM_ACC_TSundryPayment

        [WebMethod]
        public int PM_ACC_TSundryPayment_Insert
            (
                int varLoginOrganizationUnitID,
                byte varStatusID,
                byte varPaymentTo,
                bool varIsPrepaymentExpense,
                int varNumberingsystemID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varPayTypeUserDefineTypeID,
                int varCustomerID,
                int varSalesPersonEmployeeID,
                string varPayee,
                byte varCurrencyID,
                decimal varExchangeRate,
                decimal varPayAmount,
                byte varPaymentReceiptRouteID,
                int varBankDetail,
                int varCashDetail,
                byte varPaymentReceiptModeID,
                DateTime varPaymentDueDate,
                 string varInstrumentNumber,
                DateTime varInstrumentDate,
                decimal varAdjustmentAmount,
                decimal varTotalDiscountAmount,
                decimal varBankCharges,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                bool varIsProcess,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information_Detail,
                DataSet SQL_MyDataSet_CostCenterDetail_Information,
                out string varSundryPaymentTransactionNumber,
                int varEmployeeID,
                int varSupplierID, byte varUsage
                )
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TSundryPayment();
            return BL_Account.Account.ClsPM_ACC_TSundryPayment.Insert(Session, varLoginOrganizationUnitID, varStatusID, varPaymentTo, varIsPrepaymentExpense, varNumberingsystemID, varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varPayTypeUserDefineTypeID, varCustomerID, varSalesPersonEmployeeID, varPayee, varCurrencyID, varExchangeRate, varPayAmount, varPaymentReceiptRouteID,
                varBankDetail, varCashDetail, varPaymentReceiptModeID, varPaymentDueDate, varInstrumentNumber, varInstrumentDate, varAdjustmentAmount, varTotalDiscountAmount, varBankCharges, varRemark, varAutomaticNumberingSystem, varIsAuthorize, varIsProcess, SQL_MyDataSet_Detail_Information,
                SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_LanguageSetting_Information_Detail, SQL_MyDataSet_CostCenterDetail_Information, out varSundryPaymentTransactionNumber, varEmployeeID, varSupplierID, varUsage);//SQL_MyDataSet_Detail_Information
        }

        [WebMethod]
        public int PM_ACC_TSundryPayment_Update
            (
                int varSundryPaymentID,
                int varReferenceID,
                bool varIsPrepaymentExpense,
                string varTransactionnumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varPayTypeUserDefineTypeID,
                byte varPaymentToID,
                int varCustomerID,
                int varSalesPersonEmployeeID,
                string varPayee,
                byte varCurrencyID,
                decimal varExchangeRate,
                decimal varPayAmount,
                byte varPaymentReceiptRouteID,
                int varBankDetail,
                int varCashDetail,
                byte varPaymentReceiptModeID,
                DateTime varPaymentDueDate,
                string varInstrumentNumber,
                DateTime varInstrumentDate,
                decimal varAdjustmentAmount,
                decimal varTotalDiscountAmount,
                decimal varBankCharges,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                bool varIsProcess,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information_Detail,
                DataSet SQL_MyDataSet_CostCenterDetail_Information,
                int varEmployeeID,
                int varSupplierID,
            byte varUsage)//,DataSet SQL_MyDataSet_Detail_Information)
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TSundryPayment();
            return BL_Account.Account.ClsPM_ACC_TSundryPayment.Update(Session, varSundryPaymentID, varReferenceID, varIsPrepaymentExpense, varTransactionnumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varPayTypeUserDefineTypeID, varPaymentToID, varCustomerID, varSalesPersonEmployeeID, varPayee, varCurrencyID, varExchangeRate, varPayAmount, varPaymentReceiptRouteID, varBankDetail, varCashDetail, varPaymentReceiptModeID, varPaymentDueDate, varInstrumentNumber, varInstrumentDate, varAdjustmentAmount, varTotalDiscountAmount, varBankCharges, varRemark, varAutomaticNumberingSystem, varIsAuthorize, varIsProcess, SQL_MyDataSet_Detail_Information,
            SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_LanguageSetting_Information_Detail, SQL_MyDataSet_CostCenterDetail_Information, varEmployeeID, varSupplierID, varUsage);
        }

        [WebMethod]
        public int PM_ACC_TSundryPayment_Delete
            (int varInvoicePaymentID,
                int varReferenceID)
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TSundryPayment();
            return BL_Account.Account.ClsPM_ACC_TSundryPayment.Delete(varInvoicePaymentID, varReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PM_ACC_TSundryPayment_Search
        (
            int varLoginOrganizationUnitID,
            int varSundryPaymentID,
            byte varStatusID,
            byte varPaymentToID,
            int varNumberingsystemID,
            string varTransactionNumber,
            DateTime varTransactionDate,
            string varReferenceEntryNumber,
            DateTime varEntryDate,
            DateTime varReversalDate,
            string varProcessedReversalTransactionNumber,
            DateTime varProcessedReversalTransactionDate,
            int varPayTypeUserDefineTypeID,
            int varCustomerID,
            int varSalesPersonEmployeeID,
            string varPayee,
            byte varCurrencyID,
            byte varPaymentReceiptRouteID,
            int varBankDetail,
            int varCashDetail,
            byte varPaymentReceiptModeID,
            DateTime varPaymentDueDate,
            string varInstrumentNumber,
            DateTime varInstrumentDate,
            string varRemark,
            string varReversalRemark,
            string varProcessReversalRemark,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter
           )
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TSundryPayment();
            return BL_Account.Account.ClsPM_ACC_TSundryPayment.Search(Session, varLoginOrganizationUnitID, varSundryPaymentID, varStatusID, varPaymentToID, varNumberingsystemID, varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varReversalDate, varProcessedReversalTransactionNumber, varProcessedReversalTransactionDate, varPayTypeUserDefineTypeID, varCustomerID, varSalesPersonEmployeeID, varPayee, varCurrencyID, varPaymentReceiptRouteID,
            varBankDetail, varCashDetail, varPaymentReceiptModeID, varPaymentDueDate, varInstrumentNumber, varInstrumentDate, varRemark, varReversalRemark, varProcessReversalRemark, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public DataSet PM_ACC_TSundryPayment_Search_Detail_Information
            (
            int varSundryPaymentDetailID,
            int varReferenceID,
            int varSundryPaymentID)
        {
            DataSet Sql_MyDataSet;
            BL_Account.Account.Initialize_ClsPM_ACC_TSundryPayment();
            Sql_MyDataSet = BL_Account.Account.ClsPM_ACC_TSundryPayment.Search_Detail_Information(Session, varSundryPaymentDetailID, varReferenceID, varSundryPaymentID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public byte Check_PM_ACC_TSundryPayment_SavingValidation
         (
            int varSundryPaymentID,
            int varSundryPaymentReferenceID,
            int varSituationID,
            decimal varPaymentAmount,
            out decimal varValue,
            out string varErrormessage

            )
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Account.Account.Initialize_ClsFI_ACC_TBankReconciliation();

            varErrormessage = (BL_Account.Account.ClsFI_ACC_TBankReconciliation.Check_FI_ACC_TBankReconciliation(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment), varSundryPaymentID, varSundryPaymentReferenceID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)));


            varValue = 0;
            bool varIsValid;
            byte varOutPutSituationID;
            BL_Account.Account.Initialize_ClsPM_ACC_TSundryPayment();
            BL_Admin.Admin.Initialize_ClsAdmin_MRolePrivilege();


            BL_Admin.Admin.ClsAdmin_MRolePrivilege.Check_Admin_MRolePrivililege_Payment_Allowed(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment), objLogin_Information.LoginRoleID, varPaymentAmount, out varIsValid, out varValue, out varOutPutSituationID);

            if (varIsValid == false)
            {
                switch (varOutPutSituationID)
                {
                    case (byte)BL_Common.Common.Enum_SituationID.One:
                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InvoicePaymentAmount_exceed;
                }
            }

            return BL_Account.Account.ClsPM_ACC_TSundryPayment.check_PM_ACC_TSundryPayment_RefDocNo_Validation(varSundryPaymentID, varSundryPaymentReferenceID, varSituationID);


        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PM_ACC_TSundryPayment_QuickSearch
        (
                int varCompanyID,
                int varOrganizationUnitID,
                int varSundryPaymentID,
                byte varStatusID,
                string varTransactionnumber,
                byte varSituationID,
                out SqlDataAdapter returnDataAdapter,
                out DataSet returnDataSet)
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TSundryPayment();
            return BL_Account.Account.ClsPM_ACC_TSundryPayment.QuickSearch(Session, varCompanyID, varOrganizationUnitID, varSundryPaymentID, varStatusID, varTransactionnumber, varSituationID, out returnDataAdapter, out returnDataSet);
        }

        [WebMethod]
        public byte PM_ACC_TSundryPayment_SavingValidations
         (System.Web.SessionState.HttpSessionState Session,
            byte varPaymentTo,
            int varReferenceID,
            int varCompanyID,
            int varOrganizationUnitID,
            int varPaymentTypeID,
            byte varOneTimeCustomer,
            int varCustomerID,
            int varBankID,
            int varCashID,
            DateTime varVoucherDate,
            byte varCurrencyID,
            decimal varExchangeRate,
            byte varPaymentRoute,
            byte varStatusID,
            decimal varPaymentAmount,
            out decimal varValue,
            int varPageOrganizationUnitID

            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            varValue = 0;
            BL_Admin.Admin.Initialize_ClsAdmin_MUserDefinedType();
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            BL_Admin.Admin.Initialize_ClsAdmin_MCompany();
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomer();
            BL_Account.Account.Initialize_ClsFI_ACC_MExchangeRate();
            BL_Account.Account.Initialize_ClsFI_ACC_MBankDetails();
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();
            BL_Admin.Admin.Initialize_ClsAdmin_MRolePrivilege();
            if (varOrganizationUnitID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_LO_morganizationunit_deactivate(varOrganizationUnitID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo;
                }
            }
            if (BL_Admin.Admin.ClsAdmin_MCompany.Check_Admin_MCompany_Deactivate(varCompanyID) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive;
            }
            if (varPaymentTypeID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MUserDefinedType.Check_UserDefineType_Deactivate(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SundryPaymentType), varPaymentTypeID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySix;
                }
            }
            if (varCustomerID != 0)
            {
                if (BL_SalesDistribution.SalesDistribution.ClsSD_MCustomer.Check_SD_MCustomer_Deactivate(varCustomerID, varCompanyID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyThree;
                }
            }
            //New Code Date:21-9-2011
            if (varBankID != 0)
            {
                if (BL_Account.Account.ClsFI_ACC_MBankDetails.Check_FI_ACC_MBankDetail_Deactivate(varBankID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyOne;
                }
            }

            //if (varStatusID == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Process))
            //{
            if (varPaymentTo == Convert.ToByte(BL_Common.Common.Enum_Auto_pm_acc_paymentto.Customer))
            {
                if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MCustomerGroupAccountDefination), varCustomerID, objLogin_Information.LoginReferenceID, 0, 0, 0, 0, varCurrencyID, varOneTimeCustomer, varVoucherDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Customer_Receivable_Account, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyTwo;
                }
            }
            if (varPaymentRoute == (byte)BL_Common.Common.Enum_Auto_fi_acc_bankcash.Bank)
            {
                if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition), varBankID, objLogin_Information.LoginReferenceID, 0, 0, 0, 0, Convert.ToByte(objLogin_Information.LocalCurrencyID), varOneTimeCustomer, varVoucherDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Bank, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One), varPageOrganizationUnitID) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive;
                }
            }
            else
            {
                if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition), varCashID, objLogin_Information.LoginReferenceID, 0, 0, 0, 0, Convert.ToByte(objLogin_Information.LocalCurrencyID), varOneTimeCustomer, varVoucherDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Cash, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive;
                }
            }

            bool varIsValid;
            byte varOutPutSituationID;
            BL_Admin.Admin.ClsAdmin_MRolePrivilege.Check_Admin_MRolePrivililege_Payment_Allowed(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment), objLogin_Information.LoginRoleID, varPaymentAmount, out varIsValid, out varValue, out varOutPutSituationID);

            if (varIsValid == false)
            {
                switch (varOutPutSituationID)
                {
                    case (byte)BL_Common.Common.Enum_SituationID.One:
                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InvoicePaymentAmount_exceed;
                }
            }

            //}

            int varError_Number = 0;
            decimal ActualExchangeRate, varToleranceLimit, varTolerancePercentage;

            varError_Number = BL_Account.Account.ClsFI_ACC_MExchangeRate.Get_ExchangeRateDetail(Session, varVoucherDate, varCurrencyID, out ActualExchangeRate, out varTolerancePercentage, out varToleranceLimit);

            if ((varToleranceLimit != 0) || (varTolerancePercentage != 0))
            {
                if (varToleranceLimit != 0)
                {
                    if ((Convert.ToDecimal(varExchangeRate) > (ActualExchangeRate + varToleranceLimit)) || (Convert.ToDecimal(varExchangeRate) < (ActualExchangeRate - varToleranceLimit)))
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven;
                    }
                }
                else
                {
                    if ((Convert.ToDecimal(varExchangeRate) > (((ActualExchangeRate / 100) * varTolerancePercentage) + ActualExchangeRate)) || (Convert.ToDecimal(varExchangeRate) < ((ActualExchangeRate - (ActualExchangeRate / 100) * varTolerancePercentage))))
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven;
                    }
                }
            }

            return 0;
        }

        [WebMethod]
        public byte PM_ACC_TSundryPayment_SavingValidations_Detail
            (
               int varGeneralLedgerAccountID,
               int varReferenceID,
               byte varCurrencyID,
               int varCompanyID,
               DateTime varVoucherDate,
               decimal varExchangeRate,
               int varPageOrganizationUnitID
            )
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();
            BL_Account.Account.Initialize_ClsFI_ACC_MExchangeRate();
            if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_ACC_MGeneralLedgerAccount_deactivate(objLogin_Information.LoginCompanyID, varGeneralLedgerAccountID) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFour;
            }

            if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, varGeneralLedgerAccountID, 0, 0, varReferenceID, 0, varCompanyID, 0, 0, varCurrencyID, 0, varVoucherDate, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Four), varPageOrganizationUnitID) == Convert.ToByte(BL_Common.Common.Enum_SituationID.Three))
            {
                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Account_NotAllowed_ForSelectedCurrency;
            }
            if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, varGeneralLedgerAccountID, 0, 0, varReferenceID, 0, varCompanyID, 0, 0, varCurrencyID, 0, varVoucherDate, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Four), varPageOrganizationUnitID) == Convert.ToByte(BL_Common.Common.Enum_SituationID.Two))
            {
                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Account_InvalidUserRights;
            }
            //if (Convert.ToBoolean(BL_Common.Form_Common_Method.check_GeneralLedgerAccount_Exists(objLogin_Information.LoginReferenceID, varCurrencyID, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount), 0, varGeneralLedgerAccountID, varVoucherDate) == false))
            //{
            //    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix;
            //}

            int varError_Number = 0;
            decimal ActualExchangeRate, varToleranceLimit, varTolerancePercentage;

            varError_Number = BL_Account.Account.ClsFI_ACC_MExchangeRate.Get_ExchangeRateDetail(Session, varVoucherDate, varCurrencyID, out ActualExchangeRate, out varTolerancePercentage, out varToleranceLimit);

            if ((varToleranceLimit != 0) || (varTolerancePercentage != 0))
            {
                if (varToleranceLimit != 0)
                {
                    if ((Convert.ToDecimal(varExchangeRate) > (ActualExchangeRate + varToleranceLimit)) || (Convert.ToDecimal(varExchangeRate) < (ActualExchangeRate - varToleranceLimit)))
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven;
                    }
                }
                else
                {
                    if ((Convert.ToDecimal(varExchangeRate) > (((ActualExchangeRate / 100) * varTolerancePercentage) + ActualExchangeRate)) || (Convert.ToDecimal(varExchangeRate) < ((ActualExchangeRate - (ActualExchangeRate / 100) * varTolerancePercentage))))
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven;
                    }
                }
            }

            return 0;
        }


        #endregion

        #region PM_ACC_TSupplierAdjustmentVoucher

        [WebMethod]
        public int PM_ACC_TSupplierAdjustmentVoucher_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
               int varCompanyID,
                int varOrganizationUnitID,
                int varLoginReferenceID,
                byte varLoginLanguageID,
                byte varStatusID,
                int varPurchasingOrganizationID,
                int varNumberingsystemID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                short varDebitDocumentSoftwaresubcomponentID,
                string varReversalTransactionNumber,
                DateTime varReversalTransactionDate,
                int varOnetimeRegularID,
                int varSupplierID,
                string varSupplierName,
                byte varCurrencyID,
                decimal varExchangeRate,
                string varRemark,
                string varReversalRemark,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                DataSet SQL_MyDataSet_Detail_Information_Debit,
                DataSet SQL_MyDataSet_Detail_Information_Credit,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                out string varSupplierAdjustmentVoucherTransactionNumber
                )
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TSupplierAdjustmentVoucher();
            return BL_Account.Account.ClsPM_ACC_TSupplierAdjustmentVoucher.Insert(Session, (short)varSoftwareSubComponentID, varCompanyID,
                varOrganizationUnitID, varLoginReferenceID, varLoginLanguageID, varStatusID, varPurchasingOrganizationID, varNumberingsystemID,
                varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varDebitDocumentSoftwaresubcomponentID, varReversalTransactionNumber,
                varReversalTransactionDate, varOnetimeRegularID, varSupplierID, varSupplierName, varCurrencyID, varExchangeRate, varRemark, varReversalRemark,
                varAutomaticNumberingSystem, varIsAuthorize, SQL_MyDataSet_Detail_Information_Debit, SQL_MyDataSet_Detail_Information_Credit, SQL_MyDataSet_LanguageSetting_Information,
                out varSupplierAdjustmentVoucherTransactionNumber);
        }

        [WebMethod]
        public int PM_ACC_TSupplierAdjustmentVoucher_Update
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varSupplierAdjustmentVoucherID,
                int varReferenceID,
                byte varLoginLanguageID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                short varDebitDocumentSoftwaresubcomponentID,
                int varOnetimeRegularID,
                int varSupplierID,
                string varSupplierName,
                byte varCurrencyID,
                decimal varExchangeRate,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                bool varUpdateReferenceData,
                DataSet SQL_MyDataSet_Detail_Information_Debit,
                DataSet SQL_MyDataSet_Detail_Information_Credit,
                DataSet SQL_MyDataSet_LanguageSetting_Information)
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TSupplierAdjustmentVoucher();
            return BL_Account.Account.ClsPM_ACC_TSupplierAdjustmentVoucher.Update(Session, (short)varSoftwareSubComponentID,
                varSupplierAdjustmentVoucherID, varReferenceID, varLoginLanguageID, varTransactionNumber, varTransactionDate,
                varReferenceEntryNumber, varEntryDate, varDebitDocumentSoftwaresubcomponentID, varOnetimeRegularID, varSupplierID, varSupplierName, varCurrencyID, varExchangeRate, varRemark,
                varAutomaticNumberingSystem, varIsAuthorize, varUpdateReferenceData, SQL_MyDataSet_Detail_Information_Debit, SQL_MyDataSet_Detail_Information_Credit, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int RM_ACC_TSupplierAdjustmentVoucher_Delete
            (int varCustomerAdjustmentVoucherID,
                int varReferenceID)
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TSupplierAdjustmentVoucher();
            return BL_Account.Account.ClsPM_ACC_TSupplierAdjustmentVoucher.Delete(varCustomerAdjustmentVoucherID, varReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PM_ACC_TSupplierAdjustmentVoucher_Search
        (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varCompanyID,
                int varOrganizationUnitID,
                byte varLoginRoleTypeID,
                int varLoginUserID,
                int varSupplierAdjustmentVoucherID,
                int varReferenceID,
                byte varStatusID,
                int varPurchasingOrganizationID,
                int varNumberingsystemID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                string varReversalTransactionNumber,
                DateTime varReversalTransactionDate,
                int varOnetimeRegularID,
                int varSupplierID,
                string varSupplierName,
                byte varCurrencyID,
                string varRemark,
                string varReversalRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {

            BL_Account.Account.Initialize_ClsPM_ACC_TSupplierAdjustmentVoucher();
            return BL_Account.Account.ClsPM_ACC_TSupplierAdjustmentVoucher.Search(Session, (short)varSoftwareSubComponentID,
                varOrganizationLanguageID, varLoginLanguageid, varCompanyID, varOrganizationUnitID, varLoginRoleTypeID, varLoginUserID,
                varSupplierAdjustmentVoucherID, varReferenceID, varStatusID, varPurchasingOrganizationID, varNumberingsystemID,
                varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varReversalTransactionNumber,
                varReversalTransactionDate, varOnetimeRegularID, varSupplierID, varSupplierName, varCurrencyID, varRemark,
                varReversalRemark, out returnDataSet, out returnDataAdapter);
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PM_ACC_TSupplierAdjustmentVoucher_Search_Detail_Information
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                byte varLoginRoleTypeID,
                int varOrganizationUnitID,
                int varLoginUserid,
                int varSupplierAdjustmentVoucherDetailID,
                int varReferenceID,
                int varSupplierAdjustmentVoucherID,
                byte varSituationID,
                byte varCreditDebitID,
                short varRefDocSoftwareSubComponentID,
                short varDebitDocumentSoftwaresubcomponentID,
                int varRefDocReferenceID,
                string varRefDocNoFrom,
                string varRefDocNoTo,
                DateTime varRefDocDateFrom,
                DateTime varRefDocDateTo,
                byte varOneTimeRegularID,
                int varSupplierID,
                string varSupplier,
                byte varCurrencyID,
                DataSet varDataSet,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TSupplierAdjustmentVoucher();
            return BL_Account.Account.ClsPM_ACC_TSupplierAdjustmentVoucher.Search_Detail_Information(Session, (short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varOrganizationUnitID, varLoginUserid, varSupplierAdjustmentVoucherDetailID, varReferenceID, varSupplierAdjustmentVoucherID, varSituationID, varCreditDebitID, varRefDocSoftwareSubComponentID, varDebitDocumentSoftwaresubcomponentID, varRefDocReferenceID, varRefDocNoFrom, varRefDocNoTo, varRefDocDateFrom, varRefDocDateTo, varOneTimeRegularID, varSupplierID, varSupplier, varCurrencyID, varDataSet, out returnDataSet, out returnDataAdapter);
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PM_ACC_TSupplierAdjustmentVoucher_QuickSearch
        (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                int varCompanyID,
                int varOrganizationUnitID,
                byte varLoginRoleTypeID,
                int varLoginUserID,
                int varSupplierAdjustmentVoucherID,
                int varReferenceID,
                byte varStatusID,
                int varPurchasingOrganizationID,
                string varTransactionnumber,
                short varRefDocSoftwaresubcomponentID,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {

            BL_Account.Account.Initialize_ClsPM_ACC_TSupplierAdjustmentVoucher();
            return BL_Account.Account.ClsPM_ACC_TSupplierAdjustmentVoucher.QuickSearch(Session, (short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageID, varCompanyID, varOrganizationUnitID, varLoginRoleTypeID, varLoginUserID, varSupplierAdjustmentVoucherID, varReferenceID, varStatusID, varPurchasingOrganizationID, varTransactionnumber, varRefDocSoftwaresubcomponentID, varSituationID, out returnDataSet, out returnDataAdapter);

        }
        [WebMethod]
        public byte PM_ACC_TSupplierAdjustmentVoucher_SavingValidations
         (int varOrganizationUnitID,
               byte varOneTimeRegularID,
               int varSupplierID,
               int varReferenceID,
               byte varCurrencyID,
               DateTime varTransactionDate
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier();
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();
            BL_Account.Account.Initialize_ClsPM_ACC_TSupplierAdjustmentVoucher();

            if (varOrganizationUnitID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_LO_morganizationunit_deactivate(varOrganizationUnitID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit;
                }
            }
            if (varSupplierID != 0)
            {
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MSupplier.Check_MM_MSupplier_Deactivated(objLogin_Information.LoginCompanyID, varSupplierID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Supplier;

                }
            }

            //if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MPostingAccountDefination),
            //    Convert.ToInt32(BL_Common.Common.Enum_Auto_fi_acc_postingaccounttype.Supplier_Suspense), varReferenceID, 0, 0, 0, 0, varCurrencyID, 0, varTransactionDate, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
            //{
            //    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forty;
            //}

            //if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MSupplierGroupAccountDefination), varSupplierID, varReferenceID, 0, 0, 0, 0, varCurrencyID, Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular), varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Supplier_Payable_Account), 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
            //{
            //    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyOne;
            //}

            //if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MSupplierGroupAccountDefination), varSupplierID, varReferenceID, 0, 0, 0, 0, varCurrencyID, varOneTimeRegularID, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Supplier_Payable_Account), 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
            //{
            //    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen;
            //}

            //if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MSupplierGroupAccountDefination), varSupplierID, varReferenceID, 0, 0, 0, 0, varCurrencyID, varOneTimeRegularID, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Supplier_Prepayment_Account), 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
            //{
            //    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen;
            //}

            return 0;
        }


        [WebMethod]
        public byte PM_ACC_TSupplierAdjustmentVoucher_SavingValidations_Detail
         (int varSupplierAdjustmentVoucherID,
               int varReferenceID,
               short varRefDocSoftwaresubcomponentID,
               int varRefDocID,
               int varRefDocReferenceID,
               int varRefDocDetailID,
               byte varOneTimeRegularID,
               int varSupplierID,
               string varSupplier,
               decimal varAmount

            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


            BL_Account.Account.Initialize_ClsPM_ACC_TSupplierAdjustmentVoucher();
            byte return_val = BL_Account.Account.ClsPM_ACC_TSupplierAdjustmentVoucher.Check_PM_ACC_TSupplierAdjustmentVoucher(Session, varSupplierAdjustmentVoucherID, varReferenceID, varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, varRefDocDetailID, varOneTimeRegularID, varSupplierID, varSupplier, varAmount, Convert.ToByte(BL_Common.Common.Enum_SituationID.One));
            switch (return_val)
            {
                case (byte)BL_Common.Common.Enum_SituationID.One:
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven;
                    }

                case (byte)BL_Common.Common.Enum_SituationID.Two:
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve;
                    }
            }

            return 0;
        }
        #endregion

        #region PM_ACC_TPayByCash

        [WebMethod]
        public int PM_ACC_TPayByCash_Insert
            (
                int varNumberingsystemID,
                int varOrganizationUnitID,
                byte varStatusID,
                string varTransactionNo,
                DateTime varTransactionDate,
                string varReferenceEntryNo,
                DateTime varReferenceEntryDate,
                string varReversalTransactionNumber,
                DateTime varReversalTransactionDate,
                string varParticulars,
                string varReversalRemark,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                out string varPayByCashTransactionNumber)
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TPayByCash();
            return BL_Account.Account.clsPM_ACC_TPayByCash.Insert(Session, varNumberingsystemID, varOrganizationUnitID, varStatusID, varTransactionNo, varTransactionDate, varReferenceEntryNo, varReferenceEntryDate, varReversalTransactionNumber, varReversalTransactionDate, varParticulars, varReversalRemark, varAutomaticNumberingSystem, varIsAuthorize, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, out varPayByCashTransactionNumber);
        }

        [WebMethod]
        public int PM_ACC_TPayByCash_Update
            (
                int varPayByCashID,
                int varReferenceID,
                int varNumberingsystemID,
                int varOrganizationUnitID,
                string varTransactionNo,
                DateTime varTransactionDate,
                string varReferenceEntryNo,
                DateTime varReferenceEntryDate,
                string varReversalTransactionNumber,
                DateTime varReversalTransactionDate,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information)
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TPayByCash();
            return BL_Account.Account.clsPM_ACC_TPayByCash.Update(Session, varPayByCashID, varReferenceID, varNumberingsystemID, varOrganizationUnitID, varTransactionNo, varTransactionDate, varReferenceEntryNo, varReferenceEntryDate, varReversalTransactionNumber, varReversalTransactionDate, varRemark, varAutomaticNumberingSystem, varIsAuthorize, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PM_ACC_TPayByCash_Search
        (
                int varPayByCashID,
                byte varStatusID,
                int varNumberingsystemID,
                int varOrganizationUnitID,
                string varTransactionNo,
                DateTime varTransactionDate,
                string varReferenceEntryNo,
                DateTime varReferenceEntryDate,
                string varReversalTransactionNumber,
                DateTime varReversalTransactionDate,
                string varRemark,
                string varReversalRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TPayByCash();
            return BL_Account.Account.clsPM_ACC_TPayByCash.Search(Session, varPayByCashID, varStatusID, varNumberingsystemID, varOrganizationUnitID, varTransactionNo, varTransactionDate, varReferenceEntryNo, varReferenceEntryDate, varReversalTransactionNumber, varReversalTransactionDate, varRemark, varReversalRemark, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PM_ACC_TPayByCash_Search_Detail_Information
            (
                int varOrganizationUnit,
                int varPayByCashDetailID,
                int varReferenceID,
                int varPayByCashID,
                bool varGetDetail,
                int varGetDetailOrganizationUnitID,
                int varCashDetailID,
                int varCurrencyID,
                string varPayeeFrom,
                string varPayeeTo,
                int varRefDocSoftwareSubComponentID,
                string varRefDocNoFrom,
                string varRefDocNoTo,
                DateTime varRefDocDateFrom,
                DateTime varRefDocDateTo,
                decimal varRefDocAmountFrom,
                decimal varRefDocAmountTo,
                DataSet varDataSet,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TPayByCash();
            return BL_Account.Account.clsPM_ACC_TPayByCash.Search_Detail_Information(Session, varOrganizationUnit, varPayByCashDetailID, varReferenceID, varPayByCashID, varGetDetail, varGetDetailOrganizationUnitID, varCashDetailID, varCurrencyID, varPayeeFrom, varPayeeTo, varRefDocSoftwareSubComponentID, varRefDocNoFrom, varRefDocNoTo, varRefDocDateFrom, varRefDocDateTo, varRefDocAmountFrom, varRefDocAmountTo, varDataSet, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PM_ACC_TPayByCash_QuickSearch
        (
                int varCompanyID,
                int varOrganizationUnitID,
                int varPayByCashID,
                byte varStatusID,
                string varTransactionnumber,
                byte varSituationID,
                out SqlDataAdapter returnDataAdapter,
                out DataSet returnDataSet)
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TPayByCash();
            return BL_Account.Account.clsPM_ACC_TPayByCash.QuickSearch(Session, varCompanyID, varOrganizationUnitID, varPayByCashID, varStatusID, varTransactionnumber, varSituationID, out returnDataAdapter, out returnDataSet);
        }

        #endregion

        #region PM_ACC_TPayByBank

        [WebMethod]
        public int PM_ACC_TPayByBank_Insert
            (
                int varNumberingsystemID,
                int varOrganizationUnitID,
                byte varStatusID,
                string varTransactionNo,
                DateTime varTransactionDate,
                string varReferenceEntryNo,
                DateTime varReferenceEntryDate,
                string varReversalTransactionNumber,
                DateTime varReversalTransactionDate,
                string varParticulars,
                string varReversalRemark,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                out string varPayByBankTransactionNumber)
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TPayByBank();
            return BL_Account.Account.clsPM_ACC_TPayByBank.Insert(Session, varNumberingsystemID, varOrganizationUnitID, varStatusID, varTransactionNo, varTransactionDate, varReferenceEntryNo, varReferenceEntryDate, varReversalTransactionNumber, varReversalTransactionDate, varParticulars, varReversalRemark, varAutomaticNumberingSystem, varIsAuthorize, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, out varPayByBankTransactionNumber);
        }

        [WebMethod]
        public int PM_ACC_TPayByBank_Update
            (
                int varPayByBankID,
                int varReferenceID,
                int varNumberingsystemID,
                int varOrganizationUnitID,
                string varTransactionNo,
                DateTime varTransactionDate,
                string varReferenceEntryNo,
                DateTime varReferenceEntryDate,
                string varReversalTransactionNumber,
                DateTime varReversalTransactionDate,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information)
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TPayByBank();
            return BL_Account.Account.clsPM_ACC_TPayByBank.Update(Session, varPayByBankID, varReferenceID, varNumberingsystemID, varOrganizationUnitID, varTransactionNo, varTransactionDate, varReferenceEntryNo, varReferenceEntryDate, varReversalTransactionNumber, varReversalTransactionDate, varRemark, varAutomaticNumberingSystem, varIsAuthorize, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PM_ACC_TPayByBank_Search
        (
                int varPayByBankID,
                byte varStatusID,
                int varNumberingsystemID,
                int varOrganizationUnitID,
                string varTransactionNo,
                DateTime varTransactionDate,
                string varReferenceEntryNo,
                DateTime varReferenceEntryDate,
                string varReversalTransactionNumber,
                DateTime varReversalTransactionDate,
                string varRemark,
                string varReversalRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TPayByBank();
            return BL_Account.Account.clsPM_ACC_TPayByBank.Search(Session, varPayByBankID, varStatusID, varNumberingsystemID, varOrganizationUnitID, varTransactionNo, varTransactionDate, varReferenceEntryNo, varReferenceEntryDate, varReversalTransactionNumber, varReversalTransactionDate, varRemark, varReversalRemark, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PM_ACC_TPayByBank_Search_Detail_Information
            (
                int varOrganizationUnit,
                int varPayByBankDetailID,
                int varPayByBankID,
                bool varGetDetail,
                int varGetDetailOrganizationUnitID,
                int varBankDetailID,
                int varCurrencyID,
                string varPayeeFrom,
                string varPayeeTo,
                int varRefDocSoftwareSubComponentID,
                string varRefDocNoFrom,
                string varRefDocNoTo,
                DateTime varRefDocDateFrom,
                DateTime varRefDocDateTo,
                decimal varRefDocAmountFrom,
                decimal varRefDocAmountTo,
                DataSet varDataSet,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TPayByBank();
            return BL_Account.Account.clsPM_ACC_TPayByBank.Search_Detail_Information(Session, varOrganizationUnit, varPayByBankDetailID, varPayByBankID, varGetDetail, varGetDetailOrganizationUnitID, varBankDetailID, varCurrencyID, varPayeeFrom, varPayeeTo, varRefDocSoftwareSubComponentID, varRefDocNoFrom, varRefDocNoTo, varRefDocDateFrom, varRefDocDateTo, varRefDocAmountFrom, varRefDocAmountTo, varDataSet, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PM_ACC_TPayByBank_QuickSearch
        (
                int varCompanyID,
                int varOrganizationUnitID,
                int varPayByBankID,
                byte varStatusID,
                string varTransactionnumber,
                byte varSituationID,
                out SqlDataAdapter returnDataAdapter,
                out DataSet returnDataSet)
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TPayByBank();
            return BL_Account.Account.clsPM_ACC_TPayByBank.QuickSearch(Session, varCompanyID, varOrganizationUnitID, varPayByBankID, varStatusID, varTransactionnumber, varSituationID, out returnDataAdapter, out returnDataSet);
        }

        [WebMethod]
        public bool Check_Systemconfiguration_companywise_PaymentReceiptInstrumentExpireInMonth
            (
               DateTime varChequeDate
            )
        {
            bool retValue;
            BL_Account.Account.Initialize_ClsPM_ACC_TPayByBank();
            retValue = BL_Account.Account.clsPM_ACC_TPayByBank.Check_Systemconfiguration_companywise_PaymentReceiptInstrumentExpireInMonth(varChequeDate);
            return retValue;
        }

        #endregion

        #region SD_TBlanceBillTransfer

        public byte RM_ACC_TBlanceBillTransfer_SavingValidations
            (
               int varOrganizationUnitID,
               int varFromSlesmanID,
               int varToSlesmanID
            //int varCustomerBranchID
            )
        {

            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            BL_SalesDistribution.SalesDistribution.Initialize_SD_MSalesOrganization();
            if (varOrganizationUnitID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_LO_morganizationunit_deactivate(varOrganizationUnitID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit;
                }
            }


            return 0;
        }

        [WebMethod]
        public int RM_ACC_TBalanceBillTransfer_Insert
            (
                int varOrganizationUnitID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionNumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varFromSalesPersonEmployeeID,
                int varToSalesPersonEmployeeID,
                string varRemark,
                bool varAutomaticNumberingSystem,
                out string varBalanceBillTransferTransactionNumber,
                out int varBalanceBillTransferID,
                out int varBalanceBillTransferReferenceID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                bool varAuthorize
            )
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TBalanceBillTransfer();
            return BL_Account.Account.ClsRM_ACC_TBalanceBillTransfer.Insert(Session, varOrganizationUnitID, varStatusID, varNumberingsystemID, varTransactionNumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, varFromSalesPersonEmployeeID, varToSalesPersonEmployeeID, varRemark, varAutomaticNumberingSystem, out varBalanceBillTransferTransactionNumber, out varBalanceBillTransferID, out varBalanceBillTransferReferenceID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, varAuthorize);
        }


        [WebMethod]
        public int RM_ACC_TBalanceBillTransfer_Update
            (
               int varBalanceBillTransferID,
                int varReferenceID,
                string varTransactionNumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varFromSalesPersonEmployeeID,
                int varToSalesPersonEmployeeID,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varUpdateReferenceData,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                 bool varAuthorize
            )
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TBalanceBillTransfer();
            return BL_Account.Account.ClsRM_ACC_TBalanceBillTransfer.Update(Session, varBalanceBillTransferID, varReferenceID, varTransactionNumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, varFromSalesPersonEmployeeID, varToSalesPersonEmployeeID, varRemark, varAutomaticNumberingSystem, varUpdateReferenceData, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, varAuthorize);
        }

        [WebMethod]
        public int RM_ACC_TBalanceBillTransfer_Delete
            (int varBalanceBillTransferID,
             int varReferenceID
            )
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TBalanceBillTransfer();
            return BL_Account.Account.ClsRM_ACC_TBalanceBillTransfer.Delete(varBalanceBillTransferID, varReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful RM_ACC_TBalanceBillTransfer_Search
            (int varOrganizationLanguageID,
                int varBalanceBillTransferID,
                int varReferenceID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varFromSalesPersonEmployeeID,
                int varToSalesPersonEmployeeID,
                string varRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {

            BL_Account.Account.Initialize_ClsRM_ACC_TBalanceBillTransfer();
            return BL_Account.Account.ClsRM_ACC_TBalanceBillTransfer.Search(Session, varOrganizationLanguageID, varBalanceBillTransferID, varStatusID, varNumberingsystemID, varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varFromSalesPersonEmployeeID, varToSalesPersonEmployeeID, varRemark, out returnDataSet, out returnDataAdapter);
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful RM_ACC_TBalanceBillTransfer_Search_Detail_Information
            (
               int varBalanceBillTransferDetailID,
                int varReferenceID,
                int varBalanceBillTransferID,
                int varFromSalesPersonEmployeeID,
                int varOrganizationUnitID,
                int varSalesTerritoryID,
                byte varOneTimeRegularID,
                int varCustomerID,
                string varCustomer,
                short varRefDocSoftwareSubComponentID,
                string varFromRefDocNo,
                string varToRefDocNo,
                DateTime varFromRefDocDate,
                DateTime varToRefDocDate,
                byte varSituationID,
                out DataSet returnDataSet

             )
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TBalanceBillTransfer();
            return BL_Account.Account.ClsRM_ACC_TBalanceBillTransfer.Search_Detail_Information(Session, varBalanceBillTransferDetailID, varReferenceID, varBalanceBillTransferID, varFromSalesPersonEmployeeID, varOrganizationUnitID, varSalesTerritoryID, varOneTimeRegularID, varCustomerID, varCustomer, varRefDocSoftwareSubComponentID, varFromRefDocNo, varToRefDocNo, varFromRefDocDate, varToRefDocDate, varSituationID, out returnDataSet);

        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful RM_ACC_TBalanceBillTransfer_QuickSearch
        (int varCompanyID,
        int varOrganizationUnitID,
        int varBalanceBillTransferID,
        int varReferenceID,
        byte varStatusID,
        string varTransactionnumber,
        short varRefDocSoftwaresubcomponentID,
        int varEmployeeID,
        byte varSituationID,
        out SqlDataAdapter returnDataAdapter,
        out DataSet returnDataSet
         )
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TBalanceBillTransfer();
            return BL_Account.Account.ClsRM_ACC_TBalanceBillTransfer.QuickSearch(Session, varCompanyID, varOrganizationUnitID, varBalanceBillTransferID, varReferenceID, varStatusID, varTransactionnumber, varRefDocSoftwaresubcomponentID, varEmployeeID, varSituationID, out returnDataAdapter, out returnDataSet);
        }

        [WebMethod]
        public byte check_SD_tblancebilltransfer
            (int varFromSalesPersonEmployeeID,
            DateTime varTransactionDate,
            short varRefDocSoftwaresubcomponentID,
            int varRefDocID,
            int varRefDocReferenceID,
            int varRefDocDetailID,
            int varSituationID
            )
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TBalanceBillTransfer();
            byte return_val = BL_Account.Account.ClsRM_ACC_TBalanceBillTransfer.check_RM_ACC_TBalanceBillTransfer(varFromSalesPersonEmployeeID, varTransactionDate, varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, varRefDocDetailID, varSituationID);

            if (varSituationID == (byte)BL_Common.Common.Enum_SituationID.One)
            {
                switch (return_val)
                {
                    case (byte)BL_Common.Common.Enum_SituationID.One:
                        {
                            return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten;
                        }
                    case (byte)BL_Common.Common.Enum_SituationID.Two:
                        {
                            return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven;
                        }
                    case (byte)BL_Common.Common.Enum_SituationID.Three:
                        {
                            return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen;
                        }
                    case (byte)BL_Common.Common.Enum_SituationID.Four:
                        {
                            return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen;
                        }
                }
            }
            else if (varSituationID == (byte)BL_Common.Common.Enum_SituationID.Two)
            {
                switch (return_val)
                {
                    case (byte)BL_Common.Common.Enum_SituationID.One:
                        {
                            return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour;
                        }
                }
            }

            return 0;
        }


        //public byte SD_tpackslipdetail_COGSSuspence_check
        //   (
        //       int varReferenceID,
        //       byte varCurrencyID,
        //       DateTime varTransactionDate,
        //       short varRefDocSoftwareSubComponentID,
        //       byte varAccountDefinationUsageTypeID


        //   )
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
        //    BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();

        //    if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, (short)varRefDocSoftwareSubComponentID, varAccountDefinationUsageTypeID, varReferenceID, 0, 0, 0, 0, varCurrencyID, 0, varTransactionDate, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
        //    {
        //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyThree;
        //    }

        //    return 0;

        //}


        #endregion



        #region FI_AA_MAssetLocation

        [WebMethod]
        public int FI_AA_MAssetLocation_Insert
            (
            string varCode,
            string varDescription,
            short varAssetLocationTypeID,
            int varParentAssetLocationID,
            string varRemark,
            bool varAutomaticNumberingType,
            out string varAssetLocationCode,
            out int varAssetLocationID,
            DataSet SQL_MyDataSet_LanguageSetting_Information)
        {
            BL_Account.Account.Initialize_ClsFI_AA_MAssetLocation();
            return BL_Account.Account.clsFI_AA_MAssetLocation.Insert(Session, varCode, varDescription, varAssetLocationTypeID, varParentAssetLocationID, varRemark, varAutomaticNumberingType, out varAssetLocationCode, out varAssetLocationID, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int FI_AA_MAssetLocation_Update
          (
            int varAssetLocationID,
            string varCode,
            string varDescription,
            short varAssetLocationTypeID,
            int varParentAssetLocationID,
            string varRemark,
            bool varAutomaticNumberingSystem,
            DataSet SQL_MyDataSet_LanguageSetting_Information)
        {
            BL_Account.Account.Initialize_ClsFI_AA_MAssetLocation();
            return BL_Account.Account.clsFI_AA_MAssetLocation.Update(Session, varAssetLocationID, varCode, varDescription, varAssetLocationTypeID, varParentAssetLocationID, varRemark, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int FI_AA_MAssetLocation_Delete
            (int varAssetLocationID)
        {
            BL_Account.Account.Initialize_ClsFI_AA_MAssetLocation();
            return BL_Account.Account.clsFI_AA_MAssetLocation.Delete(varAssetLocationID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_AA_MAssetLocation_Search
            (
            int varAssetLocationID,
            string varCode,
            string varDescription,
            short varAssetLocationTypeID,
            int varParentAssetLocationID,
            string varRemark,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter)
        {
            BL_Account.Account.Initialize_ClsFI_AA_MAssetLocation();
            return BL_Account.Account.clsFI_AA_MAssetLocation.Search(Session, varAssetLocationID, varCode, varDescription, varAssetLocationTypeID, varParentAssetLocationID, varRemark, out returnDataSet, out returnDataAdapter);

        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_AA_MAssetLocation_QuickSearch
            (
              string varCodeDescription,
              int varAssetLocationID,
              short varAssetLocationTypeID,
              byte varSituationID,
              out DataSet returnDataSet,
              out SqlDataAdapter returnDataAdapter)
        {
            BL_Account.Account.Initialize_ClsFI_AA_MAssetLocation();
            return BL_Account.Account.clsFI_AA_MAssetLocation.QuickSearch(Session, varCodeDescription, varAssetLocationID, varAssetLocationTypeID, Convert.ToByte(varSituationID), out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public bool FI_AA_MAssetLocation_Check_FI_aa_massetlocation
            (
               int varOrganizationUnitID,
               int varAssetLocationID,
               short varAssetLocationTypeID,
               int varNewParentAssetLocationID,
               byte varSituationID
            )
        {
            BL_Account.Account.Initialize_ClsFI_AA_MAssetLocation();
            return BL_Account.Account.clsFI_AA_MAssetLocation.Check_FI_aa_massetlocation(varOrganizationUnitID, varAssetLocationID, varAssetLocationTypeID, varNewParentAssetLocationID, varSituationID);
        }

        #endregion

        #region FI_ACC_MCashDetail

        [WebMethod]
        public int FI_ACC_MCashDetail_Insert
            (
               string varCode,
               string varDescription,
               byte varCurrencyID,
               string varRemark,
               bool varAutomaticNumberingSystem,
               out string varCashDetailCode,
               out int varCashDetailID,
            DataSet SQL_MyDataSet_LanguageSetting_Information)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MCashDetail();
            return BL_Account.Account.clsFI_ACC_MCashDetail.Insert(Session, varCode, varDescription, varCurrencyID, varRemark, varAutomaticNumberingSystem, out varCashDetailCode, out varCashDetailID, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int FI_ACC_MCashDetail_Update
          (
            int varCashDetailID,
            string varCode,
            string varDescription,
            byte varCurrencyID,
            string varRemark,
            bool varAutomaticNumberingSystem,
            DataSet SQL_MyDataSet_LanguageSetting_Information)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MCashDetail();
            return BL_Account.Account.clsFI_ACC_MCashDetail.Update(Session, varCashDetailID, varCode, varDescription, varCurrencyID, varRemark, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int FI_ACC_MCashDetail_Delete
            (int varCashDetailID)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MCashDetail();
            return BL_Account.Account.clsFI_ACC_MCashDetail.Delete(varCashDetailID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_MCashDetail_Search
            (
            string varCode,
            string varDescription,
            byte varCurrencyID,
            string varRemark,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MCashDetail();
            return BL_Account.Account.clsFI_ACC_MCashDetail.Search(Session, varCode, varDescription, varCurrencyID, varRemark, out returnDataSet, out returnDataAdapter);

        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_MCashDetail_QuickSearch
        (
               int varCashDetailID,
               string varCodeDescription,
               byte varCurrencyID,
               byte varSituationID,
               out DataSet returnDataSet,
               out SqlDataAdapter returnDataAdapter
            )
        {

            BL_Account.Account.Initialize_ClsFI_ACC_MCashDetail();
            return BL_Account.Account.clsFI_ACC_MCashDetail.QuickSearch(Session, varCashDetailID, varCodeDescription, varCurrencyID, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        #endregion


        #region  FI_AA_MDepreciationRuleAssigment

        [WebMethod]
        public int FI_AA_MDepreciationRuleAssigment_Delete
           (int varAssetRuleAssignmentID,
            int varDepreciationCategoryID
            )
        {
            BL_Account.Account.Initialize_ClsFI_AA_MDepreciationRuleAssigment();
            return BL_Account.Account.ClsFI_AA_MDepreciationRuleAssigment.Delete(varAssetRuleAssignmentID, varDepreciationCategoryID);
        }




        [WebMethod]
        public int FI_AA_MDepreciationRuleAssigment_Save_Detail_Information
        (
            int varDepreciationCategoryID,
            DataSet SQL_MyDataSet_Detail_Information,
            DataSet SQL_MyDataSet_LanguageSetting_Information_Detail)
        {
            BL_Account.Account.Initialize_ClsFI_AA_MDepreciationRuleAssigment();
            return BL_Account.Account.ClsFI_AA_MDepreciationRuleAssigment.Save_Detail_Information(Session, varDepreciationCategoryID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information_Detail);
        }

        [WebMethod]
        public DataSet FI_AA_MDepreciationRuleAssigment_Search_Detail_Information
            (int varDepreciationCategoryID)
        {
            DataSet Sql_MyDataSet;
            BL_Account.Account.Initialize_ClsFI_AA_MDepreciationRuleAssigment();
            Sql_MyDataSet = BL_Account.Account.ClsFI_AA_MDepreciationRuleAssigment.Search_Detail_Information(Session, varDepreciationCategoryID);
            return Sql_MyDataSet;
        }


        [WebMethod]
        public bool Check_DepreciationCategory_DepreciationRule_AssetClass_Valid
            (
               int varDepreciationCategoryID,
               int varDepreciationRulesID
            )
        {
            bool retValue;
            BL_Account.Account.Initialize_ClsFI_AA_MDepreciationRuleAssigment();
            retValue = BL_Account.Account.ClsFI_AA_MDepreciationRuleAssigment.Check_DepreciationCategory_DepreciationRule_AssetClass_Valid(varDepreciationCategoryID, varDepreciationRulesID);
            return retValue;
        }

        #endregion

        #region  FI_ACC_TLedger_MonthlySummary

        [WebMethod]
        public int FI_ACC_TLedger_MonthlySummary_Save_Detail_Information
        (
            int varDepreciationCategoryID,
            DataSet SQL_MyDataSet_Detail_Information,
            DataSet SQL_MyDataSet_LanguageSetting_Information_Detail)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_TLedger_MonthlySummary();
            return BL_Account.Account.ClsFI_ACC_TLedger_MonthlySummary.Save_Detail_Information(Session, varDepreciationCategoryID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information_Detail);
        }

        [WebMethod]
        public DataSet FI_ACC_TLedger_MonthlySummary_Search_Detail_Information
            (int varDepreciationCategoryID,
            int varSitutionID,
            int varMonth)
        {
            DataSet Sql_MyDataSet;
            BL_Account.Account.Initialize_ClsFI_ACC_TLedger_MonthlySummary();
            Sql_MyDataSet = BL_Account.Account.ClsFI_ACC_TLedger_MonthlySummary.Search_Detail_Information(Session, varDepreciationCategoryID, varSitutionID, varMonth);
            return Sql_MyDataSet;
        }


        #endregion


        #region FI_AA_MDepreciationCategory

        [WebMethod]
        public int FI_AA_MDepreciationCategory_Insert
            (
                string varCode,
                string varDescription,
                int varAssetClassDefinationID,
                bool varAutomaticNumberingSystem,
                out string varDepreciationCategoryCode,
                DataSet SQL_MyDataSet_LanguageSetting_Information)
        {
            BL_Account.Account.Initialize_ClsFI_AA_MDepreciationCategory();
            return BL_Account.Account.ClsFI_AA_MDepreciationCategory.Insert(Session, varCode, varDescription, varAssetClassDefinationID,
            varAutomaticNumberingSystem, out varDepreciationCategoryCode, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int FI_AA_MDepreciationCategory_Update
            (
              int varDepreciationCategoryID,
              string varCode,
              string varDescription,
              int varAssetClassDefinationID,
              bool varAutomaticNumberingSystem,
              DataSet SQL_MyDataSet_LanguageSetting_Information)//,DataSet SQL_MyDataSet_Detail_Information)
        {
            BL_Account.Account.Initialize_ClsFI_AA_MDepreciationCategory();
            return BL_Account.Account.ClsFI_AA_MDepreciationCategory.Update(Session, varDepreciationCategoryID, varCode,
            varDescription, varAssetClassDefinationID, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int FI_AA_MDepreciationCategory_Delete
            (int varDepreciationCategoryID)
        {
            BL_Account.Account.Initialize_ClsFI_AA_MDepreciationCategory();
            return BL_Account.Account.ClsFI_AA_MDepreciationCategory.Delete(varDepreciationCategoryID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_AA_MDepreciationCategory_Search
        (
            int varDepreciationCategoryID,
            string varCode,
            string varDescription,
            int varAssetClassDefinationID,
             out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter)
        {

            BL_Account.Account.Initialize_ClsFI_AA_MDepreciationCategory();
            return BL_Account.Account.ClsFI_AA_MDepreciationCategory.Search(Session, varDepreciationCategoryID, varCode, varDescription,
            varAssetClassDefinationID, out returnDataSet, out returnDataAdapter);

        }
        [WebMethod]
        public bool FI_AA_MDepreciationCategory_Check_Depreciationcategory_Mapped
            (
               int varDepreciationCategoryID
            )
        {
            BL_Account.Account.Initialize_ClsFI_AA_MDepreciationCategory();
            return BL_Account.Account.ClsFI_AA_MDepreciationCategory.Check_Depreciationcategory_IsMapped(varDepreciationCategoryID);
        }

        [WebMethod]
        public bool Check_FI_acc_massetclassdefination_IsDeactivate
            (
               int varAssetClassDefinationID
            )
        {
            BL_Account.Account.Initialize_ClsFI_AA_MDepreciationCategory();
            return BL_Account.Account.ClsFI_AA_MDepreciationCategory.Check_FI_acc_massetclassdefination_IsDeactivate(varAssetClassDefinationID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_AA_MDepreciationCategory_QuickSearch
            (
                 int varDepreciationCategoryID,
                 string varCodeDescription,
                 short varAssetClassDefinationID,
                 byte varSituationID,
                 out DataSet returnDataSet,
                 out SqlDataAdapter returnDataAdapter)
        {
            BL_Account.Account.Initialize_ClsFI_AA_MDepreciationCategory();
            return BL_Account.Account.ClsFI_AA_MDepreciationCategory.QuickSearch(Session, varDepreciationCategoryID, varCodeDescription, varAssetClassDefinationID, Convert.ToByte(varSituationID), out returnDataSet, out returnDataAdapter);
        }


        #endregion

        #region FI_aa_tassetcapitaljournal

        [WebMethod]
        public int FI_aa_tassetcapitaljournal_Insert
            (
                int varOrganizationUnitID,
                int varNumberingsystemID,
                 byte varStatusID,
                string varTransactionNumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                string varRemark,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                 bool varAuthorize,
                out string varAssetcapitaljournalTransactionNumber,
                out int varAssetcapitaljournalID,
                out int varAssetCapitalJournalReferenceID)
        {
            BL_Account.Account.Initialize_ClsFI_aa_tassetcapitaljournal();
            return BL_Account.Account.ClsFI_aa_tassetcapitaljournal.Insert(Session, varOrganizationUnitID, varNumberingsystemID, varStatusID, varTransactionNumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, varRemark, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, varAuthorize, out varAssetcapitaljournalTransactionNumber, out varAssetcapitaljournalID, out varAssetCapitalJournalReferenceID);
        }

        [WebMethod]
        public int FI_aa_tassetcapitaljournal_Update
            (
                int varAssetCapitalJournalID,
                int varReferenceID,
                string varTransactionNumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varAuthorize,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information)
        {
            BL_Account.Account.Initialize_ClsFI_aa_tassetcapitaljournal();
            return BL_Account.Account.ClsFI_aa_tassetcapitaljournal.Update(Session, varAssetCapitalJournalID, varReferenceID, varTransactionNumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, varRemark, varAutomaticNumberingSystem, varAuthorize, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_aa_tassetcapitaljournal_Search
        (
                int varOrganizationUnitID,
                int varAssetcapitaljournalID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionNumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                string varRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {

            BL_Account.Account.Initialize_ClsFI_aa_tassetcapitaljournal();
            return BL_Account.Account.ClsFI_aa_tassetcapitaljournal.Search(Session, varOrganizationUnitID, varAssetcapitaljournalID, varStatusID, varNumberingsystemID, varTransactionNumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, varRemark, out returnDataSet, out returnDataAdapter);

        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_aa_tassetcapitaljournal_QuickSearch
            (
                int varCompanyID,
                int varOrganizationUnitID,
                int varAssetCapitalJournalID,
                int varReferenceID,
                byte varStatusID,
                string varTransactionnumber,
                short varRefDocSoftwaresubcomponentID,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {
            BL_Account.Account.Initialize_ClsFI_aa_tassetcapitaljournal();
            return BL_Account.Account.ClsFI_aa_tassetcapitaljournal.QuickSearch(Session, varCompanyID, varOrganizationUnitID, varAssetCapitalJournalID, varReferenceID, varStatusID, varTransactionnumber, varRefDocSoftwaresubcomponentID, varSituationID, out returnDataSet, out returnDataAdapter);
        }


        [WebMethod]

        public DataSet FI_aa_tassetcapitaljournal_Search_Detail_Information
            (
                    int varAssetCapitalJournalDetailID,
                    int varReferenceID,
                    int varAssetCapitalJournalID
            )
        {
            DataSet Sql_MyDataSet;
            BL_Account.Account.Initialize_ClsFI_aa_tassetcapitaljournal();
            Sql_MyDataSet = BL_Account.Account.ClsFI_aa_tassetcapitaljournal.Search_Detail_Information(Session,
                          varAssetCapitalJournalDetailID,
                          varReferenceID,
                          varAssetCapitalJournalID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public byte FI_aa_tassetcapitaljournal_SavingValidations
            (
               int varOrganizationUnitID

            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();

            if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_LO_morganizationunit_deactivate(varOrganizationUnitID) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen;
            }
            return 0;
        }

        #endregion

        #region FI_AA_TAssetDepreciationAdjustment

        [WebMethod]
        public int FI_AA_TAssetDepreciationAdjustment_Insert
            (
                int varNumberingsystemID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varCostCenterID,
                string varRemark,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                out string varAssetDepreciationAdjustmentTransactionNumber
            )
        {
            BL_Account.Account.Initialize_ClsFI_AA_TAssetDepreciationAdjustment();
            return BL_Account.Account.ClsFI_AA_TAssetDepreciationAdjustment.Insert(Session, varNumberingsystemID, varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varCostCenterID, varRemark, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, out varAssetDepreciationAdjustmentTransactionNumber);
        }
        [WebMethod]
        public int FI_AA_TAssetDepreciationAdjustment_Update
            (
                int varAssetDepreciationAdjustmentID,
                int varReferenceID,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varCostCenterID,
                string varRemark,
                DataSet SQL_MyDataSet_Detail_Information
            )
        {
            BL_Account.Account.Initialize_ClsFI_AA_TAssetDepreciationAdjustment();
            return BL_Account.Account.ClsFI_AA_TAssetDepreciationAdjustment.Update(Session, varAssetDepreciationAdjustmentID, varReferenceID, varTransactionDate, varReferenceEntryNumber, varEntryDate, varCostCenterID, varRemark, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public int FI_AA_TAssetDepreciationAdjustment_Delete
            (int varAssetDepreciationAdjustmentID,
                int varReferenceID)
        {
            BL_Account.Account.Initialize_ClsFI_AA_TAssetDepreciationAdjustment();
            return BL_Account.Account.ClsFI_AA_TAssetDepreciationAdjustment.Delete(varAssetDepreciationAdjustmentID, varReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_AA_TAssetDepreciationAdjustment_Search
            (
                int varAssetDepreciationAdjustmentID,
                int varNumberingsystemID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varCostCenterID,
                string varRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {

            BL_Account.Account.Initialize_ClsFI_AA_TAssetDepreciationAdjustment();
            return BL_Account.Account.ClsFI_AA_TAssetDepreciationAdjustment.Search(Session, varAssetDepreciationAdjustmentID, varNumberingsystemID, varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varCostCenterID, varRemark, out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        public DataSet FI_AA_TAssetDepreciationAdjustment_Search_Detail_Information
            (
                int varAssetDepreciationAdjustmentDetailID,
                int varReferenceID,
                int varAssetDepreciationAdjustmentID,
                int varAssetInformationID,
                string varFromTagDescription,
                string varToTagDescription
            )
        {
            DataSet Sql_MyDataSet;
            BL_Account.Account.Initialize_ClsFI_AA_TAssetDepreciationAdjustment();
            Sql_MyDataSet = BL_Account.Account.ClsFI_AA_TAssetDepreciationAdjustment.Search_Detail_Information(Session, varAssetDepreciationAdjustmentDetailID, varReferenceID, varAssetDepreciationAdjustmentID, varAssetInformationID, varFromTagDescription, varToTagDescription);

            return Sql_MyDataSet;
        }
        #endregion

        #region FI_aa_TAssetDisposal

        [WebMethod]
        public int FI_aa_TAssetDisposal_Insert
            (
                int varOrganizationUnitID,
                int varNumberingsystemID,
                byte varStatusID,
                string varTransactionNumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                string varRemark,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                 bool varAuthorize,
                out string varAssetDisposalTransactionNumber,
                out int varAssetDisposalID,
                out int varAssetDisposalReferenceID)
        {
            BL_Account.Account.Initialize_ClsFI_aa_TAssetDisposal();
            return BL_Account.Account.ClsFI_aa_TAssetDisposal.Insert(Session, varOrganizationUnitID, varNumberingsystemID, varStatusID, varTransactionNumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, varRemark, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, varAuthorize, out varAssetDisposalTransactionNumber, out varAssetDisposalID, out varAssetDisposalReferenceID);
        }

        [WebMethod]
        public int FI_aa_TAssetDisposal_Update
            (
                int varAssetDisposalID,
                int varReferenceID,
                string varTransactionNumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varAuthorize,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information
            )
        {
            BL_Account.Account.Initialize_ClsFI_aa_TAssetDisposal();
            return BL_Account.Account.ClsFI_aa_TAssetDisposal.Update(Session, varAssetDisposalID, varReferenceID, varTransactionNumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, varRemark, varAutomaticNumberingSystem, varAuthorize, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int FI_aa_TAssetDisposal_Delete
            (int varAssetDisposalID,
             int varReferenceID)
        {
            BL_Account.Account.Initialize_ClsFI_aa_TAssetDisposal();
            return BL_Account.Account.ClsFI_aa_TAssetDisposal.Delete(varAssetDisposalID, varReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_aa_TAssetDisposal_Search
        (
                int varOrganizationUnitID,
                int varAssetDisposalID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionNumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                string varRemark,
                string varReversalTransactionNumber,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {

            BL_Account.Account.Initialize_ClsFI_aa_TAssetDisposal();

            return BL_Account.Account.ClsFI_aa_TAssetDisposal.Search(Session, varOrganizationUnitID, varAssetDisposalID, varStatusID, varNumberingsystemID, varTransactionNumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, varRemark, varReversalTransactionNumber, out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_aa_tAssetdisposal_QuickSearch
            (
                int varCompanyID,
                int varOrganizationUnitID,
                int varAssetdisposalID,
                int varReferenceID,
                byte varStatusID,
                string varTransactionnumber,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {
            BL_Account.Account.Initialize_ClsFI_aa_TAssetDisposal();
            return BL_Account.Account.ClsFI_aa_TAssetDisposal.QuickSearch(Session, varCompanyID, varOrganizationUnitID, varAssetdisposalID, varReferenceID, varStatusID, varTransactionnumber, varSituationID, out returnDataSet, out returnDataAdapter);
        }


        [WebMethod]
        public byte FI_aa_tAssetdisposal_SavingValidations
            (
                int varOrganizationUnitID
            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();

            if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_LO_morganizationunit_deactivate(varOrganizationUnitID) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen;
            }
            return 0;
        }
        public byte FI_aa_tAssetdisposal_SavingValidationsDetail
           (
                int varAssetDisposalID,
                int varAssetDisposalReferenceID,
                int varCompanyID,
                int varAssetInformationID,
                int varAssetInformationTagDetailID,
                int varAssetLocationID,
                DateTime varTransactionDate,
                byte varSituationID
            )
        {
            BL_Account.Account.Initialize_ClsFI_aa_TAssetDisposal();

            //if (BL_Logistic.Logistic.ClsLO_MOrganizationUnit.Check_LO_morganizationunit_deactivate(varOrganizationUnitID) == true)
            //{
            //    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen;
            //}
            byte return_val = BL_Account.Account.ClsFI_aa_TAssetDisposal.Check_FI_AA_TAssetDisposal(Session, varAssetDisposalID, varAssetDisposalReferenceID, varCompanyID, varAssetInformationID, varAssetInformationTagDetailID, varAssetLocationID, varTransactionDate, varSituationID);
            switch (return_val)
            {
                case (byte)BL_Common.Common.Enum_SituationID.Six:
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine;
                    }
            }

            return 0;
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_aa_TAssetDisposal_Search_Detail_Information
               (
                  int varReferenceID,
                 int varAssetDisposalDetailID,
                 int varAssetDisposalID,
                 bool varGetDetail,
                 string varFromAssetInformationCode,
                 string varToAssetInformationCode,
                 int varAssetLocationID,
                 DataSet varDataSet,
                 out DataSet returnDataSet,
                 out SqlDataAdapter returnDataAdapter
               )
        {

            BL_Account.Account.Initialize_ClsFI_aa_TAssetDisposal();
            return BL_Account.Account.ClsFI_aa_TAssetDisposal.Search_Detail_Information(Session, varReferenceID, varAssetDisposalDetailID, varAssetDisposalID, varGetDetail, varFromAssetInformationCode, varToAssetInformationCode, varAssetLocationID, varDataSet, out returnDataSet, out returnDataAdapter);
            ;
        }

        #endregion

        #region PM_ACC_TProcessEmployeePaymentReceipt

        [WebMethod]
        public int PM_ACC_TProcessEmployeePaymentReceipt_Insert
            (
                int varOrganizationUnitID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varCalendarID,
                int varCalendarDetailID,
                byte varPaymentReceiptID,
                decimal varAmount,
                DateTime varDueDate,
                string varRemark,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_EarningRelated_Information,
                DataSet SQL_MyDataSet_DeductionRelated_Information,
                DataSet SQL_MyDataSet_ShiftOTRelated_Information,
                DataSet SQL_MyDataSet_ShiftDeductionRelated_Information,
                DataSet SQL_MyDataSet_CommissionRelated_Information,
                DataSet SQL_MyDataSet_PenaltyRelated_Information,
                DataSet SQL_MyDataSet_CostCenterDetail_Information,
                bool varAuthorize,
                string varSelectedMonth,
                string varSelectedYear,
                byte varPaymentReceiptRouteID,
                byte varPaymentReceiptModeID,
                int varBankDetailID,
                int varCashDetailID,
                string varInstrumentNumber,
                DateTime varInstrumentDate,
                byte varCurrencyID,
                decimal varExchangeRate,
                out string varProcessEmployeePaymentReceiptTransactionNumber,
                out int varProcessEmployeePaymentReceiptID,
                out int varProcessEmployeePaymentReceiptReferenceID,
                int varEmployeeCategoryID)
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TProcessEmployeePaymentReceipt();
            return BL_Account.Account.clsPM_ACC_TProcessEmployeePaymentReceipt.Insert(Session, varOrganizationUnitID, varStatusID, varNumberingsystemID, varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varCalendarID, varCalendarDetailID, varPaymentReceiptID, varAmount, varDueDate, varRemark, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_EarningRelated_Information, SQL_MyDataSet_DeductionRelated_Information, SQL_MyDataSet_ShiftOTRelated_Information, SQL_MyDataSet_ShiftDeductionRelated_Information, SQL_MyDataSet_CommissionRelated_Information, SQL_MyDataSet_PenaltyRelated_Information, SQL_MyDataSet_CostCenterDetail_Information, varAuthorize, varSelectedMonth, varSelectedYear, varPaymentReceiptRouteID, varPaymentReceiptModeID, varBankDetailID, varCashDetailID, varInstrumentNumber, varInstrumentDate, varCurrencyID, varExchangeRate, out varProcessEmployeePaymentReceiptTransactionNumber, out varProcessEmployeePaymentReceiptID, out varProcessEmployeePaymentReceiptReferenceID, varEmployeeCategoryID);
        }

        [WebMethod]
        public int PaySlip_Bill_Insert
            (
            int varEmployeeID,
            string varServerFolderPath,
            string varEmployeeCode,
            string varMonth,
            string varYear,
            int varCreatedByID
            )
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TProcessEmployeePaymentReceipt();
            return BL_Account.Account.clsPM_ACC_TProcessEmployeePaymentReceipt.PaySlip_Insert(varEmployeeID,
             varServerFolderPath,
             varEmployeeCode,
             varMonth,
             varYear, varCreatedByID);
        }

        public int PM_ACC_TProcessEmployeePaymentReceipt_Export
            (
            int varProcessEmployeePaymentReceiptID,
            int varReferenceID,
            int varEmployeeID,
            string varServerFolderPath,
            string varPassword,
             int varCreatedByID,
             string varMonth,
             int varYear
            )
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TProcessEmployeePaymentReceipt();
            return BL_Account.Account.clsPM_ACC_TProcessEmployeePaymentReceipt.PM_ACC_TProcessEmployeePaymentReceipt_Export(varProcessEmployeePaymentReceiptID,
             varReferenceID,
             varEmployeeID,
             varServerFolderPath,
             varPassword, varCreatedByID, varMonth, varYear);
        }
        [WebMethod]
        public int PM_ACC_TProcessEmployeePaymentReceipt_Update
            (
                int varProcessEmployeePaymentReceiptID,
                int varReferenceID,
                string varTransactionNumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varCalendarID,
                int varCalendarDetailID,
                byte varCalculationTypeID,
                decimal varAmount,
                DateTime varDueDate,
                string varRemark,
                string varReversalRemark,
                bool varAutomaticNumberingSystem,
                bool varAuthorize,
                bool varUpdateReferenceData,
                string varSelectedMonth,
                string varSelectedYear,
            byte varPaymentReceiptRouteID,
                byte varPaymentReceiptModeID,
                int varBankDetailID,
                int varCashDetailID,
                string varInstrumentNumber,
                DateTime varInstrumentDate,
                byte varCurrencyID,
            decimal varExchangeRate,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_EarningRelated_Information,
                DataSet SQL_MyDataSet_DeductionRelated_Information,
                DataSet SQL_MyDataSet_ShiftOTRelated_Information,
                DataSet SQL_MyDataSet_ShiftDeductionRelated_Information,
                DataSet SQL_MyDataSet_CommissionRelated_Information,
                DataSet SQL_MyDataSet_PenaltyRelated_Information,
                DataSet SQL_MyDataSet_CostCenterDetail_Information,
                int varEmployeeCategoryID
            )
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TProcessEmployeePaymentReceipt();
            return BL_Account.Account.clsPM_ACC_TProcessEmployeePaymentReceipt.Update(Session, varProcessEmployeePaymentReceiptID, varReferenceID, varTransactionNumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, varCalendarID, varCalendarDetailID, varCalculationTypeID, varAmount, varDueDate, varRemark, varReversalRemark, varAutomaticNumberingSystem, varAuthorize, varUpdateReferenceData, varSelectedMonth, varSelectedYear, varPaymentReceiptRouteID, varPaymentReceiptModeID, varBankDetailID, varCashDetailID, varInstrumentNumber, varInstrumentDate, varCurrencyID, varExchangeRate, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_EarningRelated_Information, SQL_MyDataSet_DeductionRelated_Information, SQL_MyDataSet_ShiftOTRelated_Information, SQL_MyDataSet_ShiftDeductionRelated_Information, SQL_MyDataSet_CommissionRelated_Information, SQL_MyDataSet_PenaltyRelated_Information, SQL_MyDataSet_CostCenterDetail_Information, varEmployeeCategoryID);
        }



        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PM_ACC_TProcessEmployeePaymentReceipt_Search
        (
                int varOrganizationUnitID,
                int varProcessEmployeePaymentReceiptID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionNumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                DateTime varReversalTransactionDate,
                int varCalendarID,
                int varCalendarDetailID,
                byte varPaymentReceiptID,
                string varRemark,
                string varReversalRemark,
            byte varPaymentReceiptRouteID,
                byte varPaymentReceiptModeID,
                int varBankDetailID,
                int varCashDetailID,
                string varInstrumentNumber,
                DateTime varInstrumentDate,
               byte varCurrencyID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            , int VarLoginCompanyID)
        {

            BL_Account.Account.Initialize_ClsPM_ACC_TProcessEmployeePaymentReceipt();

            return BL_Account.Account.clsPM_ACC_TProcessEmployeePaymentReceipt.Search(Session, varOrganizationUnitID, varProcessEmployeePaymentReceiptID, varStatusID, varNumberingsystemID, varTransactionNumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, varReversalTransactionDate, varCalendarID, varCalendarDetailID, varPaymentReceiptID, varRemark, varReversalRemark, varPaymentReceiptRouteID, varPaymentReceiptModeID, varBankDetailID, varCashDetailID, varInstrumentNumber, varInstrumentDate, varCurrencyID, out returnDataSet, out returnDataAdapter,VarLoginCompanyID);

        }





        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PM_ACC_TProcessEmployeePaymentReceipt_Search_Detail_Information
              (
               int varProcessEmployeePaymentReceiptDetailID,
               int varReferenceID,
               int varProcessEmployeePaymentReceiptID,
               int varEmployeeID,
               bool varIncludeCommission,
               bool varIncludeSalary,
               int varOrganizationUnitID,
               int varWarehouseID,
               int varDepartmentID,
               int varParentGradeID,
               int varParentJobID,
               int varPositionID,
               int varCalendarDetailID,
               DateTime varTransactionDate,
               byte varSituationID,
            string varSelectedMonth,
               string varSelectedYear,
               decimal varAdjustmentAmount,
               out DataSet returnDataSet,
               out SqlDataAdapter returnDataAdapter,
                byte varPaymentMode,
                int varCategory
            , int VarLoginCompanyID
              )
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TProcessEmployeePaymentReceipt();
            return BL_Account.Account.clsPM_ACC_TProcessEmployeePaymentReceipt.Search_Detail_Information(Session, varProcessEmployeePaymentReceiptDetailID, varReferenceID, varProcessEmployeePaymentReceiptID, varEmployeeID, varIncludeCommission, varIncludeSalary, varOrganizationUnitID, varWarehouseID, varDepartmentID, varParentGradeID, varParentJobID, varPositionID, varCalendarDetailID, varTransactionDate, varSituationID, varSelectedMonth, varSelectedYear, varAdjustmentAmount, out returnDataSet, out returnDataAdapter, varPaymentMode, varCategory,VarLoginCompanyID);
        }
        public DataSet Show_Earning_Detail(
            System.Web.SessionState.HttpSessionState Session,
            int varEmployee,
            string varSelectedMonth,
            string varSelectedYear,
            int varSituationID
            )
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TProcessEmployeePaymentReceipt();
            return BL_Account.Account.clsPM_ACC_TProcessEmployeePaymentReceipt.Show_Earning_Detail(Session, varEmployee, varSelectedMonth, varSelectedYear, varSituationID);
        }
        public DataSet PM_ACC_TProcessEmployeePaymentReceipt_Search_RelatedDetail_Information
              (
               int varOrganizationUnitID,
               int varProcessEmployeePaymentReceiptDetailDetaillID,
               int varReferenceID,
               int varProcessEmployeePaymentReceiptDetailID,
               byte varOtherPaymentDeductionID,
               short varRefDocSoftwaresubcomponentID,
               int varCalenderID,
               int varEmployeeID,
               int varCalenderPeriodID
              )
        {
            DataSet Sql_MyDataSet;
            BL_Account.Account.Initialize_ClsPM_ACC_TProcessEmployeePaymentReceipt();
            Sql_MyDataSet = BL_Account.Account.clsPM_ACC_TProcessEmployeePaymentReceipt.Search_RelatedDetail_Information(Session, varOrganizationUnitID, varProcessEmployeePaymentReceiptDetailDetaillID, varReferenceID, varProcessEmployeePaymentReceiptDetailID, varOtherPaymentDeductionID, varRefDocSoftwaresubcomponentID, varCalenderID, varEmployeeID, varCalenderPeriodID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PM_ACC_TProcessEmployeePaymentReceipt_QuickSearch
            (
            int varOrganizationUnitID,
            int varProcessEmployeePaymentReceiptID,
            int varReferenceID,
            byte varStatusID,
            byte varPaymentReceiptID,
            string varTransactionnumber,
            short varRefDocSoftwaresubcomponentID,
            byte varSituationID,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter
            )
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TProcessEmployeePaymentReceipt();
            return BL_Account.Account.clsPM_ACC_TProcessEmployeePaymentReceipt.QuickSearch(Session, varOrganizationUnitID, varProcessEmployeePaymentReceiptID, varReferenceID, varStatusID, varPaymentReceiptID, varTransactionnumber, varRefDocSoftwaresubcomponentID, varSituationID, out returnDataSet, out returnDataAdapter);
        }


        [WebMethod]
        public byte PM_ACC_TProcessEmployeePaymentReceipt_SavingValidations
            (
               int varOrganizationUnitID,
               int varReferenceID
            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();


            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


            if (varOrganizationUnitID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_LO_morganizationunit_deactivate(varOrganizationUnitID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit;
                }
            }

            return 0;
        }

        [WebMethod]
        public byte PM_ACC_TProcessEmployeePaymentReceipt_SavingValidations_Reverse
            (
                int varProcessEmployeePaymentReceiptID,
                int varProcessEmployeePaymentReceiptReferenceID
            )
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_Account.Account.Initialize_ClsPM_ACC_TProcessEmployeePaymentReceipt();
            byte varOutPutSituationID = 0;

            varOutPutSituationID = BL_Account.Account.clsPM_ACC_TProcessEmployeePaymentReceipt.Check_PM_ACC_TProcessEmployeePaymentReceipt(varProcessEmployeePaymentReceiptID, varProcessEmployeePaymentReceiptReferenceID, 0, 0, 0, 0, 0, 0, 0, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Four));

            if (varOutPutSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Five))
            {
                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Reference_Found_For_Invoice_Reverse;
            }
            return 0;
        }

        [WebMethod]
        public string PM_ACC_TProcessEmployeePaymentReceipt_SavingValidations_Reverse_delete
          (
             int varProcessEmployeePaymentReceiptID,
             int varReferenceID,
            out string varErrormessage
          )
        {

            BL_Account.Account.Initialize_ClsFI_ACC_TBankReconciliation();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            varErrormessage = BL_Account.Account.ClsFI_ACC_TBankReconciliation.Check_FI_ACC_TBankReconciliation(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt), varProcessEmployeePaymentReceiptID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two));
            if (varErrormessage != "")
            {
                return varErrormessage;
            }
            return varErrormessage;
        }

        [WebMethod]
        public int PM_ACC_TProcessEmployeePaymentReceipt_Delete
          (int varProcessEmployeePaymentReceiptID,
              int varReferenceID)
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TProcessEmployeePaymentReceipt();
            return BL_Account.Account.clsPM_ACC_TProcessEmployeePaymentReceipt.Delete(varProcessEmployeePaymentReceiptID, varReferenceID);
        }
        [WebMethod]
        public byte PM_ACC_TProcessEmployeePaymentReceipt_SavingValidations_Detail
            (
                int varProcessEmployeePaymentReceiptID,
                int varProcessEmployeePaymentReceiptReferenceID,
                int varCompanyID,
                int varCalendarDetailID,
                int varEmployeeID,
                decimal varSalaryAmount_ExcludingOTDed,
                DataSet SQL_MyDataSet_EarningRelated_Information,
                DataSet SQL_MyDataSet_DeductionRelated_Information,
                DataSet SQL_MyDataSet_CommissionRelated_Information,
                DataSet SQL_MyDataSet_PenaltyRelated_Information

            )
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_Account.Account.Initialize_ClsPM_ACC_TProcessEmployeePaymentReceipt();
            byte varOutPutSituationID = 0;

            // << employee salary related checking 
            if (varSalaryAmount_ExcludingOTDed != 0)
            {
                varOutPutSituationID = BL_Account.Account.clsPM_ACC_TProcessEmployeePaymentReceipt.Check_PM_ACC_TProcessEmployeePaymentReceipt(varProcessEmployeePaymentReceiptID, varProcessEmployeePaymentReceiptReferenceID, varCompanyID, varCalendarDetailID, varEmployeeID, varSalaryAmount_ExcludingOTDed, 0, 0, 0, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One));

                if (varOutPutSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen;
                }
                if (varOutPutSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Two))
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen;
                }
            }
            //>>


            //<< Earning Related Checking

            if (SQL_MyDataSet_EarningRelated_Information != null && SQL_MyDataSet_EarningRelated_Information.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < SQL_MyDataSet_EarningRelated_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_EarningRelated_Information.Tables[0].Rows[i]["Select"]) == true)
                    {
                        int varRefDocSoftwaresubcomponentID = Convert.ToInt16(SQL_MyDataSet_EarningRelated_Information.Tables[0].Rows[i]["RefDocSoftwaresubcomponentID"]);
                        int varRefDocID = Convert.ToInt16(SQL_MyDataSet_EarningRelated_Information.Tables[0].Rows[i]["RefDocID"]);
                        int varRefDocReferenceID = Convert.ToInt16(SQL_MyDataSet_EarningRelated_Information.Tables[0].Rows[i]["RefDocReferenceID"]);
                        decimal varRefDocAmount = Convert.ToDecimal(SQL_MyDataSet_EarningRelated_Information.Tables[0].Rows[i]["RefDocAmount"]);
                        decimal varAmount = Convert.ToDecimal(SQL_MyDataSet_EarningRelated_Information.Tables[0].Rows[i]["Amount"]);

                        varOutPutSituationID = BL_Account.Account.clsPM_ACC_TProcessEmployeePaymentReceipt.Check_PM_ACC_TProcessEmployeePaymentReceipt(varProcessEmployeePaymentReceiptID, varProcessEmployeePaymentReceiptReferenceID, varCompanyID, varCalendarDetailID, varEmployeeID, varSalaryAmount_ExcludingOTDed, varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, varRefDocAmount, varAmount, Convert.ToByte(BL_Common.Common.Enum_SituationID.Three));

                        if (varOutPutSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Three))
                        {
                            return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen;
                        }
                        if (varOutPutSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Four))
                        {
                            return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne;
                        }
                    }
                }

            }
            //>>

            //<< Deduction Related checking
            if (SQL_MyDataSet_DeductionRelated_Information != null && SQL_MyDataSet_DeductionRelated_Information.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < SQL_MyDataSet_DeductionRelated_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_DeductionRelated_Information.Tables[0].Rows[i]["Select"]) == true)
                    {
                        int varRefDocSoftwaresubcomponentID = Convert.ToInt16(SQL_MyDataSet_DeductionRelated_Information.Tables[0].Rows[i]["RefDocSoftwaresubcomponentID"]);
                        int varRefDocID = Convert.ToInt16(SQL_MyDataSet_DeductionRelated_Information.Tables[0].Rows[i]["RefDocID"]);
                        int varRefDocReferenceID = Convert.ToInt16(SQL_MyDataSet_DeductionRelated_Information.Tables[0].Rows[i]["RefDocReferenceID"]);
                        decimal varRefDocAmount = Convert.ToDecimal(SQL_MyDataSet_DeductionRelated_Information.Tables[0].Rows[i]["RefDocAmount"]);
                        decimal varAmount = Convert.ToDecimal(SQL_MyDataSet_DeductionRelated_Information.Tables[0].Rows[i]["Amount"]);

                        varOutPutSituationID = BL_Account.Account.clsPM_ACC_TProcessEmployeePaymentReceipt.Check_PM_ACC_TProcessEmployeePaymentReceipt(varProcessEmployeePaymentReceiptID, varProcessEmployeePaymentReceiptReferenceID, varCompanyID, varCalendarDetailID, varEmployeeID, varSalaryAmount_ExcludingOTDed, varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, varRefDocAmount, varAmount, Convert.ToByte(BL_Common.Common.Enum_SituationID.Three));

                        if (varOutPutSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Three))
                        {
                            return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty;
                        }
                        if (varOutPutSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Four))
                        {
                            return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo;
                        }
                    }
                }
            }
            //>>

            //<< Commission Related checking

            if (SQL_MyDataSet_CommissionRelated_Information != null && SQL_MyDataSet_CommissionRelated_Information.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < SQL_MyDataSet_CommissionRelated_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_CommissionRelated_Information.Tables[0].Rows[i]["Select"]) == true)
                    {
                        int varRefDocSoftwaresubcomponentID = Convert.ToInt16(SQL_MyDataSet_CommissionRelated_Information.Tables[0].Rows[i]["RefDocSoftwaresubcomponentID"]);
                        int varRefDocID = Convert.ToInt16(SQL_MyDataSet_CommissionRelated_Information.Tables[0].Rows[i]["RefDocID"]);
                        int varRefDocReferenceID = Convert.ToInt16(SQL_MyDataSet_CommissionRelated_Information.Tables[0].Rows[i]["RefDocReferenceID"]);
                        decimal varAmount = Convert.ToDecimal(SQL_MyDataSet_CommissionRelated_Information.Tables[0].Rows[i]["Amount"]);

                        varOutPutSituationID = BL_Account.Account.clsPM_ACC_TProcessEmployeePaymentReceipt.Check_PM_ACC_TProcessEmployeePaymentReceipt(varProcessEmployeePaymentReceiptID, varProcessEmployeePaymentReceiptReferenceID, varCompanyID, varCalendarDetailID, varEmployeeID, varSalaryAmount_ExcludingOTDed, varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, 0, varAmount, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two));

                        if (varOutPutSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Four))
                        {
                            return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree;
                        }
                    }
                }
            }
            //>>

            //<< Penalty Related checking
            if (SQL_MyDataSet_PenaltyRelated_Information != null && SQL_MyDataSet_PenaltyRelated_Information.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < SQL_MyDataSet_PenaltyRelated_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_PenaltyRelated_Information.Tables[0].Rows[i]["Select"]) == true)
                    {
                        int varRefDocSoftwaresubcomponentID = Convert.ToInt16(SQL_MyDataSet_PenaltyRelated_Information.Tables[0].Rows[i]["RefDocSoftwaresubcomponentID"]);
                        int varRefDocID = Convert.ToInt16(SQL_MyDataSet_PenaltyRelated_Information.Tables[0].Rows[i]["RefDocID"]);
                        int varRefDocReferenceID = Convert.ToInt16(SQL_MyDataSet_PenaltyRelated_Information.Tables[0].Rows[i]["RefDocReferenceID"]);
                        decimal varAmount = Convert.ToDecimal(SQL_MyDataSet_PenaltyRelated_Information.Tables[0].Rows[i]["Amount"]);

                        varOutPutSituationID = BL_Account.Account.clsPM_ACC_TProcessEmployeePaymentReceipt.Check_PM_ACC_TProcessEmployeePaymentReceipt(varProcessEmployeePaymentReceiptID, varProcessEmployeePaymentReceiptReferenceID, varCompanyID, varCalendarDetailID, varEmployeeID, varSalaryAmount_ExcludingOTDed, varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, 0, varAmount, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two));

                        if (varOutPutSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Four))
                        {
                            return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour;
                        }
                    }
                }
            }
            //>>

            return 0;
        }



        public int PM_ACC_TProcessEmployeePaymentReceipt_Get_Admin_mcalendardetailID
              (
               DateTime varDate
              )
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TProcessEmployeePaymentReceipt();
            return BL_Account.Account.clsPM_ACC_TProcessEmployeePaymentReceipt.Get_Admin_mcalendardetailID(Session, varDate);
        }


        #endregion

        #region FI_ACC_MScheduleVIMapping

        [WebMethod]
        public int FI_ACC_MScheduleVIMapping_Save_Detail_Information
        (
            int varChartofaccountID,
            DataSet SQL_MyDataSet_Detail_Information)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MScheduleVIMapping();
            return BL_Account.Account.ClsFI_ACC_MScheduleVIMapping.Save_Detail_Information(Session, varChartofaccountID, SQL_MyDataSet_Detail_Information);
        }


        [WebMethod]
        public DataSet FI_ACC_MScheduleVIMapping_Search_Detail_Information
            (
                int varScheduleVIMappingID,
                int varChartofaccountID,
                byte varMapUnMapID,
                int varAccountGroupID,
                short varStatementHeadingID,
                short varSchedulesID)
        {
            DataSet Sql_MyDataSet;
            BL_Account.Account.Initialize_ClsFI_ACC_MScheduleVIMapping();
            Sql_MyDataSet = BL_Account.Account.ClsFI_ACC_MScheduleVIMapping.Search_Detail_Information(Session, varScheduleVIMappingID, varChartofaccountID, varMapUnMapID, varAccountGroupID, varStatementHeadingID, varSchedulesID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet FI_ACC_MScheduleVIMapping_ScheduleDetail_Mapping
        (

            byte varScheduleDetailsID)
        {
            DataSet Sql_MyDataSet;
            BL_Account.Account.Initialize_ClsFI_ACC_MScheduleVIMapping();

            Sql_MyDataSet = BL_Account.Account.ClsFI_ACC_MScheduleVIMapping.ScheduleDetail_Mapping(Session, varScheduleDetailsID);
            return Sql_MyDataSet;
        }

        #endregion

        #region FI_ACC_TCreateInitialBalances

        [WebMethod]
        public int FI_ACC_TCreateInitialBalances_Insert
            (
               byte varStatusID,
                bool varIsAuthorize,
                DataSet SQL_MyDataSet_Detail_Information,
                out int varInitialBalanceReferenceID
               )
        {
            BL_Account.Account.Initialize_ClsFI_ACC_TCreateInitialBalances();
            return BL_Account.Account.ClsFI_ACC_TCreateInitialBalances.Insert(Session, varStatusID, varIsAuthorize, SQL_MyDataSet_Detail_Information, out varInitialBalanceReferenceID);
        }

        [WebMethod]
        public int FI_ACC_TCreateInitialBalances_Update
            (
              int varReferenceID,
                byte varStatusID,
                 bool varIsAuthorize,
                DataSet SQL_MyDataSet_Detail_Information
                )
        {
            BL_Account.Account.Initialize_ClsFI_ACC_TCreateInitialBalances();
            return BL_Account.Account.ClsFI_ACC_TCreateInitialBalances.Update(Session, varReferenceID, varStatusID, varIsAuthorize, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public int FI_ACC_TCreateInitialBalances_Delete
            (int varJournalVoucherID, int varReferenceID)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_TCreateInitialBalances();
            return BL_Account.Account.ClsFI_ACC_TCreateInitialBalances.Delete(varReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_TCreateInitialBalances_Search
        (
            int varReferenceID,
            byte varStatusID,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_TCreateInitialBalances();
            return BL_Account.Account.ClsFI_ACC_TCreateInitialBalances.Search(Session, varReferenceID, varStatusID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public DataSet FI_ACC_TCreateInitialBalances_Search_Detail_Information
            (
                int varAccountGroupID,
                byte varSituationID
            )
        {
            BL_Account.Account.Initialize_ClsFI_ACC_TCreateInitialBalances();
            return BL_Account.Account.ClsFI_ACC_TCreateInitialBalances.Search_Detail_Information(Session, varAccountGroupID, varSituationID);
        }


        #endregion

        #region FI_acc_mexchangerate

        [WebMethod]
        public int FI_acc_mexchangerate_Delete
            (
                 DateTime varAsOnDate,
                 int varFromCurrency,
                 int varToCurrency)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MExchangeRate();
            return BL_Account.Account.ClsFI_ACC_MExchangeRate.Delete(varAsOnDate, varFromCurrency, varToCurrency);
        }


        public int FI_acc_mexchangerate_Save
           (
               DateTime varAsOnDate,
               DataSet SQL_MyDataSet_Detail_Information)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MExchangeRate();
            return BL_Account.Account.ClsFI_ACC_MExchangeRate.Save_Detail_Information(Session, varAsOnDate, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_acc_mexchangerate_Search
            (
                DateTime varAsOnDate,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {

            BL_Account.Account.Initialize_ClsFI_ACC_MExchangeRate();
            return BL_Account.Account.ClsFI_ACC_MExchangeRate.Search(Session, varAsOnDate, out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Fi_Acc_mexchangerate_QuickSearch
            (DateTime varAsOnDate,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MExchangeRate();
            return BL_Account.Account.ClsFI_ACC_MExchangeRate.QuickSearch(Session, varAsOnDate, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public DateTime Check_Get_ExchangeRate_AsOnDate_Latest
            (
            )
        {
            DateTime retValue;
            BL_Account.Account.Initialize_ClsFI_ACC_MExchangeRate();
            retValue = BL_Account.Account.ClsFI_ACC_MExchangeRate.Check_Get_ExchangeRate_AsOnDate_Latest(Session);
            return retValue;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Fi_acc_mexchangerate_currency_QuickSearch
            (
            int varCurrencyID,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter)
        {

            BL_Account.Account.Initialize_ClsFI_ACC_MExchangeRate();
            return BL_Account.Account.ClsFI_ACC_MExchangeRate.ExchangeRate_Currency_QuickSearch(Session, varCurrencyID, out returnDataSet, out returnDataAdapter);
        }

        #endregion

        #region FI_ACC_MSalaryheadAccountDefination

        [WebMethod]
        public DataSet FI_ACC_MSalaryheadAccountDefination_Search_Detail_Information
        (
            int varSalaryHeadID
        )
        {
            DataSet Sql_MyDataSet;
            BL_Account.Account.Initialize_ClsFI_ACC_MSalaryheadAccountDefination();
            Sql_MyDataSet = BL_Account.Account.ClsFI_ACC_MSalaryheadAccountDefination.Search_Detail_Information(Session, varSalaryHeadID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public int FI_ACC_MSalaryheadAccountDefination_Save_Detail_Information
        (
            int varSalaryHeadID,
            DataSet SQL_MyDataSet_Detail_Information
        )
        {
            int returnVal;
            BL_Account.Account.Initialize_ClsFI_ACC_MSalaryheadAccountDefination();
            returnVal = BL_Account.Account.ClsFI_ACC_MSalaryheadAccountDefination.Save_Detail_Information(Session, varSalaryHeadID, SQL_MyDataSet_Detail_Information);
            return returnVal;
        }


        [WebMethod]
        public int FI_ACC_MSalaryheadAccountDefination_Delete
        (int varSalaryHeadID
        )
        {
            int returnVal;
            BL_Account.Account.Initialize_ClsFI_ACC_MSalaryheadAccountDefination();
            returnVal = BL_Account.Account.ClsFI_ACC_MSalaryheadAccountDefination.Delete(varSalaryHeadID);
            return returnVal;
        }
        #endregion

        #region FI_Acc_MExpenseType
        [WebMethod]
        public int FI_Acc_MExpenseType_Insert
            (
                string varCode,
                string varDescription,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                out string varExpenseTypeCode
            )
        {
            BL_Account.Account.Initialize_ClsFI_Acc_MExpenseType();
            return BL_Account.Account.ClsFI_Acc_MExpenseType.Insert(Session, varCode, varDescription, varAutomaticNumberingSystem,
            SQL_MyDataSet_Detail_Information, out varExpenseTypeCode);
        }

        [WebMethod]
        public int FI_Acc_MExpenseType_Update
            (
                int varExpenseTypeID,
                string varCode,
                string varDescription,
                DataSet SQL_MyDataSet_Detail_Information
            )
        {
            BL_Account.Account.Initialize_ClsFI_Acc_MExpenseType();
            return BL_Account.Account.ClsFI_Acc_MExpenseType.Update(Session, varExpenseTypeID,
            varCode, varDescription, SQL_MyDataSet_Detail_Information);
        }

        [WebMethod]
        public int FI_Acc_MExpenseType_Delete
            (int varExpenseTypeID)
        {
            BL_Account.Account.Initialize_ClsFI_Acc_MExpenseType();
            return BL_Account.Account.ClsFI_Acc_MExpenseType.Delete(varExpenseTypeID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_Acc_MExpenseType_Search
            (
                int varExpenseTypeID,
                string varCode,
                string varDescription,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {

            BL_Account.Account.Initialize_ClsFI_Acc_MExpenseType();
            return BL_Account.Account.ClsFI_Acc_MExpenseType.Search(Session, varExpenseTypeID, varCode, varDescription, out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        public DataSet FI_Acc_MExpenseType_Search_Detail_Information
            (
                int varExpenseTypeDetailID,
                int varExpenseTypeID
            )
        {
            DataSet Sql_MyDataSet;
            BL_Account.Account.Initialize_ClsFI_Acc_MExpenseType();
            Sql_MyDataSet = BL_Account.Account.ClsFI_Acc_MExpenseType.Search_Detail_Information(Session,
            varExpenseTypeDetailID, varExpenseTypeID);
            return Sql_MyDataSet;
        }

        #endregion

        #region RM_ACC_MCreditTerm

        [WebMethod]
        public int RM_ACC_MCreditTerm_Insert
            (
                string varCode,
                string varDescription,
                decimal varCreditLimit,
                byte varCurrencyID,
                byte varCreditTypeID,
                bool varAutoNumberingSystem,
                out string varCreditTermCode,
                out int varCreditTermID,
                DataSet SQL_MyDataSet_Detail_Information,//Grid New Code
                DataSet SQL_MyDataSet_LanguageSetting_Information
            )
        {
            BL_Account.Account.Initialize_ClsRM_ACC_MCreditTerm();
            return BL_Account.Account.ClsRM_ACC_MCreditTerm.Insert(Session, varCode, varDescription, varCreditLimit, varCurrencyID, varCreditTypeID,
                 varAutoNumberingSystem, out varCreditTermCode, out varCreditTermID,
                  SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information);
        }


        [WebMethod]
        public int RM_ACC_MCreditTerm_Update
            (
                int varCreditTermID,
                string varCode,
                string varDescription,
                decimal varCreditLimit,
                byte varCurrencyID,
                byte varCreditTypeID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information
            )
        {
            BL_Account.Account.Initialize_ClsRM_ACC_MCreditTerm();
            return BL_Account.Account.ClsRM_ACC_MCreditTerm.Update(Session,
                 varCreditTermID, varCode, varDescription, varCreditLimit, varCurrencyID, varCreditTypeID,
                 varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information,
                 SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int RM_ACC_MCreditTerm_Delete
            (int varCreditTermID
            )
        {
            BL_Account.Account.Initialize_ClsRM_ACC_MCreditTerm();
            return BL_Account.Account.ClsRM_ACC_MCreditTerm.Delete(varCreditTermID);
        }


        [WebMethod]
        public DataSet RM_ACC_MCreditTerm_Search_Detail_Information
            (
                int varCreditTermID
            )
        {
            DataSet Sql_MyDataSet;
            BL_Account.Account.Initialize_ClsRM_ACC_MCreditTerm();
            Sql_MyDataSet = BL_Account.Account.ClsRM_ACC_MCreditTerm.Search_Detail_Information(
                    Session,
                    varCreditTermID
                );
            return Sql_MyDataSet;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful RM_ACC_MCreditTerm_Search
            (
                string varCode,
                string varDescription,
                byte varCurrencyID,
                byte varCreditTypeID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {

            BL_Account.Account.Initialize_ClsRM_ACC_MCreditTerm();
            return BL_Account.Account.ClsRM_ACC_MCreditTerm.Search(Session, varCode, varDescription, varCurrencyID, varCreditTypeID,
                 out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful RM_ACC_MCreditTerm_QuickSearch
            (
                string varCodeDescription,
                byte varCurrencyID,
                byte varCreditTypeID,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {

            BL_Account.Account.Initialize_ClsRM_ACC_MCreditTerm();
            return BL_Account.Account.ClsRM_ACC_MCreditTerm.Quicksearch(Session, varCodeDescription, varCurrencyID, varCreditTypeID,
                varSituationID, out returnDataSet, out returnDataAdapter);

        }

        public bool Check_RM_ACC_MCreditTerm_IsMapped
            (
               int varCreditTermID
            )
        {
            BL_Account.Account.Initialize_ClsRM_ACC_MCreditTerm();
            return BL_Account.Account.ClsRM_ACC_MCreditTerm.Check_RM_ACC_MCreditTerm_IsMapped(varCreditTermID);
        }


        #endregion

        #region RM_ACC_TDirectSale

        [WebMethod]
        public int RM_ACC_TDirectSale_Insert
            (int varCompanyID,
                int varOrganizationUnitID,
                int varWarehouseID,
                byte varStatusID,
                int varSalesOrganizationID,
                int varDistributionChannelID,
                int varNumberingsystemID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varSalesTypeID,
                byte varCurrencyID,
                decimal varExchangeRate,
                int varGroupTCDID,
                int varOtherGroupTCDID,
                byte varRoundTypeID,
                byte varOnetimeRegularID,
                int varCustomerID,
                int varCustomerBranchID,
                string varCustomerName,
                string varContactPerson,
                string varContactNumber,
                int varAddressID,
                int varSalesPersonEmployeeID,
                int varCommissionSalesPersonEmployeeID,
                int varDirectSaleReturnID,
                int varDirectSaleReturnReferenceID,
                decimal varAmount,
                 decimal varTCDAmount,
                decimal varTCDDiscountAmount,
                decimal varItemTCDAmount,
                decimal varItemTCDDiscountAmount,
                decimal varAdjustmentAmount,
                decimal varSuspenseAmount,
                decimal varOtherTCDAmount,
                byte varPenaltyTypeID,
                int varPenaltySalesPersonEmployeeID,
                decimal varPenaltyAmount,
                DateTime varPaymentDueDate,
                bool varAllowCompleteCredit,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_Detail_Information_Receipt,
                DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
                DataSet SQL_MyDataSet_InvoiceOtherTCDDetail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_AddressDetail_Information,
                DataSet SQL_MyDataSet_CostCenterDetail_Information,
                out string varDirectSaleTransactionNumber)
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TDirectSale();
            return BL_Account.Account.ClsRM_ACC_TDirectSale.Insert(Session, varCompanyID, varOrganizationUnitID, varWarehouseID, varStatusID, varSalesOrganizationID, varDistributionChannelID, varNumberingsystemID, varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varSalesTypeID, varCurrencyID, varExchangeRate, varGroupTCDID, varOtherGroupTCDID, varRoundTypeID, varOnetimeRegularID, varCustomerID, varCustomerBranchID, varCustomerName, varContactPerson, varContactNumber, varAddressID, varSalesPersonEmployeeID, varCommissionSalesPersonEmployeeID, varDirectSaleReturnID,
               varDirectSaleReturnReferenceID, varAmount, varTCDAmount, varTCDDiscountAmount, varItemTCDAmount, varItemTCDDiscountAmount, varAdjustmentAmount, varSuspenseAmount, varOtherTCDAmount, varPenaltyTypeID, varPenaltySalesPersonEmployeeID, varPenaltyAmount, varPaymentDueDate, varAllowCompleteCredit, varRemark, varAutomaticNumberingSystem, varIsAuthorize, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_Detail_Information_Receipt, SQL_MyDataSet_InvoiceTCDDetail_Information, SQL_MyDataSet_InvoiceOtherTCDDetail_Information, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_AddressDetail_Information, SQL_MyDataSet_CostCenterDetail_Information, out varDirectSaleTransactionNumber);
        }

        [WebMethod]
        public int RM_ACC_TDirectSale_Update
            (
                int varOrganizationUnitID,
                int varWarehouseID,
                int varDirectSaleID,
                int varReferenceID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varSalesTypeID,
                byte varCurrencyID,
                decimal varExchangeRate,
                int varGroupTCDID,
                int varOtherGroupTCDID,
                byte varRoundTypeID,
                byte varOnetimeRegularID,
                int varCustomerID,
                int varCustomerBranchID,
                string varCustomerName,
                int varAddressID,
                string varContactPerson,
                string varContactNumber,
                int varSalesPersonEmployeeID,
                int varCommissionSalesPersonEmployeeID,
                int varDirectSaleReturnID,
                int varDirectSaleReturnReferenceID,
                decimal varAmount,
                decimal varTCDAmount,
                decimal varTCDDiscountAmount,
                decimal varItemTCDAmount,
                decimal varItemTCDDiscountAmount,
                decimal varAdjustmentAmount,
                decimal varSuspenseAmount,
                decimal varOtherTCDAmount,
                DateTime varPaymentDueDate,
                bool varAllowCompleteCredit,
                byte varPenaltyTypeID,
                int varPenaltySalesPersonEmployeeID,
                decimal varPenaltyAmount,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varUpdateReferenceData,
                bool varIsAuthorize,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_Detail_Information_Receipt,
                DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
                DataSet SQL_MyDataSet_InvoiceOtherTCDDetail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_AddressDetail_Information,
                DataSet SQL_MyDataSet_CostCenterDetail_Information)
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TDirectSale();
            return BL_Account.Account.ClsRM_ACC_TDirectSale.Update(Session, varOrganizationUnitID, varWarehouseID, varDirectSaleID, varReferenceID, varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varSalesTypeID, varCurrencyID, varExchangeRate, varGroupTCDID, varOtherGroupTCDID, varRoundTypeID, varOnetimeRegularID, varCustomerID, varCustomerBranchID, varCustomerName, varAddressID, varContactPerson, varContactNumber, varSalesPersonEmployeeID, varCommissionSalesPersonEmployeeID, varDirectSaleReturnID,
               varDirectSaleReturnReferenceID, varAmount, varTCDAmount, varTCDDiscountAmount, varItemTCDAmount, varItemTCDDiscountAmount, varAdjustmentAmount, varSuspenseAmount, varOtherTCDAmount, varPaymentDueDate, varAllowCompleteCredit, varPenaltyTypeID, varPenaltySalesPersonEmployeeID, varPenaltyAmount, varRemark, varAutomaticNumberingSystem, varUpdateReferenceData, varIsAuthorize, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_Detail_Information_Receipt, SQL_MyDataSet_InvoiceTCDDetail_Information, SQL_MyDataSet_InvoiceOtherTCDDetail_Information,
               SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_AddressDetail_Information, SQL_MyDataSet_CostCenterDetail_Information);
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful RM_ACC_TDirectSale_Search
        (
                short varSoftwareSubComponentID,
                int varDirectSaleID,
                int varCompanyID,
                int varOrganizationUnitID,
                int varWarehouseID,
                byte varStatusID,
                int varSalesOrganizationID,
                int varDistributionChannelID,
                int varNumberingsystemID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                string varReversalTransactionNumber,
                DateTime varReversalTransactionDate,
                int varSalesTypeID,
                byte varCurrencyID,
                int varGroupTCDID,
                int varOtherGroupTCDID,
                byte varRoundTypeID,
                byte varOnetimeRegularID,
                int varCustomerID,
                int varCustomerBranchID,
                string varCustomerName,
                string varContactPerson,
                string varContactNumber,
                int varSalesPersonEmployeeID,
                int varCommissionSalesPersonEmployeeID,
                int varDirectSaleReturnID,
                int varDirectSaleReturnReferenceID,
                byte varPenaltyTypeID,
                int varPenaltySalesPersonEmployeeID,
                string varRemark,
                string varReversalRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {

            BL_Account.Account.Initialize_ClsRM_ACC_TDirectSale();
            return BL_Account.Account.ClsRM_ACC_TDirectSale.Search(Session, varSoftwareSubComponentID, varDirectSaleID, varCompanyID, varOrganizationUnitID,
                varWarehouseID, varStatusID, varSalesOrganizationID, varDistributionChannelID, varNumberingsystemID, varTransactionNumber, varTransactionDate, varReferenceEntryNumber,
                varEntryDate, varReversalTransactionNumber, varReversalTransactionDate, varSalesTypeID, varCurrencyID, varGroupTCDID, varOtherGroupTCDID, varRoundTypeID, varOnetimeRegularID,
                varCustomerID, varCustomerBranchID, varCustomerName, varContactPerson, varContactNumber, varSalesPersonEmployeeID, varCommissionSalesPersonEmployeeID, varDirectSaleReturnID,
                varDirectSaleReturnReferenceID,
               varPenaltyTypeID, varPenaltySalesPersonEmployeeID, varRemark, varReversalRemark, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public DataSet RM_ACC_TDirectSale_Search_Detail_Information
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varDirectSaleDetailID,
                int varReferenceID,
                int varDirectSaleID,
                int varRefDocID,
                int varRefDocReferenceID,
                bool varCalculateBalanceQuantity,
                byte varSituationID
            )
        {
            DataSet Sql_MyDataSet;
            BL_Account.Account.Initialize_ClsRM_ACC_TDirectSale();
            Sql_MyDataSet = BL_Account.Account.ClsRM_ACC_TDirectSale.Search_Detail_Information(Session, (short)varSoftwareSubComponentID, varDirectSaleDetailID, varReferenceID, varDirectSaleID, varRefDocID, varRefDocReferenceID, varCalculateBalanceQuantity, varSituationID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet RM_ACC_TDirectSale_Search_Detail_Information_Receipt
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varDirectSaleReceiptID,
                int varReferenceID,
                int varDirectSaleID
            )
        {
            DataSet Sql_MyDataSet;
            BL_Account.Account.Initialize_ClsRM_ACC_TDirectSale();
            Sql_MyDataSet = BL_Account.Account.ClsRM_ACC_TDirectSale.Search_Detail_Information_Receipt(Session, (short)varSoftwareSubComponentID, varDirectSaleReceiptID, varReferenceID, varDirectSaleID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful RM_ACC_TDirectSale_QuickSearch
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                    int varCompanyID,
                    int varOrganizationUnitID,
                    int varWarehouseID,
                    int varDirectSaleID,
                    int varReferenceID,
                    byte varStatusID,
                    string varTransactionnumber,
                    byte varSituationID,
                    int varGroupSupplierID,
                    int varCalanderID,
                    out DataSet returnDataSet,
                    out SqlDataAdapter returnDataAdapter)
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TDirectSale();
            return BL_Account.Account.ClsRM_ACC_TDirectSale.QuickSearch(Session, (short)varSoftwareSubComponentID, varCompanyID, varOrganizationUnitID, varWarehouseID, varDirectSaleID, varReferenceID, varStatusID, varTransactionnumber, varSituationID, varGroupSupplierID, varCalanderID, out returnDataSet, out returnDataAdapter);
        }


        [WebMethod]
        public byte RM_ACC_TDirectSale_SavingValidations
            (
                System.Web.SessionState.HttpSessionState Session,
                bool varScreenInEditMode,
                int varDirectSaleID,
                int varReferenceID,
                int varDirectSaleReturnID,
                int varDirectSaleReturnReferenceID,
                byte varStatusID,
                short varSoftwareSubComponentID,
                int varCompanyID,
                int varOrganizationUnitID,
                int varWarehouseID,
                int varCustomerID,
                int varGroupTCDID,
                int varOtherGroupTCDID,
                int varSalesOrganizationID,
                DateTime varInvoiceDate,
                byte varCurrencyID,
                decimal varExchangeRate,
                byte varOneTimeCustomer,
                DataSet SQL_MyDataSet_OtherTCDDetail_Information,
                decimal varHeaderNetAmount,
                int varSalesTypeID,
                int varPageOrganizationUnitID
            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MUserDefinedType();
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            BL_Admin.Admin.Initialize_ClsAdmin_MCompany();
            //BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_MWarehouse();
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomer();
            BL_SalesDistribution.SalesDistribution.Initialize_SD_MSalesOrganization();
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MSaleType();
            BL_Account.Account.Initialize_ClsFI_ACC_MGroupTCDDetail();
            BL_Account.Account.Initialize_ClsFI_ACC_MExchangeRate();
            BL_Account.Account.Initialize_ClsRM_ACC_TDirectSale();
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCommissionGroup();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


            if (varCompanyID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MCompany.Check_Admin_MCompany_Deactivate(varCompanyID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company;
                }
            }
            if (varOrganizationUnitID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_LO_morganizationunit_deactivate(varOrganizationUnitID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit;
                }
            }
            if (varSalesOrganizationID != 0)
            {
                if (BL_SalesDistribution.SalesDistribution.ClsSD_MSalesOrganization.Check_SD_MSalesOrganization_Deactivate(varSalesOrganizationID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Sales_Organization;
                }

            }
            if (varWarehouseID != 0)
            {
                //if (BL_WarehouseManagement.WarehouseManagement.ClsWM_MWarehouse.Check_WM_MWarehouse_Deactivate(varWarehouseID) == true)
                //{
                //    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Warehouse;
                //}
                //if (BL_WarehouseManagement.WarehouseManagement.ClsWM_MWarehouse.Check_WM_mwarehouse_company_mapped_And_Unlocked(varWarehouseID, varCompanyID) == false)
                //{
                //    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Warehouse_Company_Unmapped_Or_Locked;
                //}

            }

            if (varGroupTCDID != 0)
            {
                if (BL_Account.Account.ClsFI_ACC_MGroupTCDDetail.Check_FI_acc_mgrouptcd_Deactivated(varGroupTCDID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Group_TCD;
                }
            }
            //if (varOtherGroupTCDID != 0)
            //{
            //    if (BL_Account.Account.ClsFI_ACC_MGroupTCDDetail.Check_FI_acc_mgrouptcd_Deactivated(varOtherGroupTCDID) == true)
            //    {
            //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo;
            //    }
            //}
            int varError_Number = 0;
            decimal ActualExchangeRate, varToleranceLimit, varTolerancePercentage;

            varError_Number = BL_Account.Account.ClsFI_ACC_MExchangeRate.Get_ExchangeRateDetail(Session, varInvoiceDate, varCurrencyID, out ActualExchangeRate, out varTolerancePercentage, out varToleranceLimit);

            if ((varToleranceLimit != 0) || (varTolerancePercentage != 0))
            {
                if (varToleranceLimit != 0)
                {
                    if ((Convert.ToDecimal(varExchangeRate) > (ActualExchangeRate + varToleranceLimit)) || (Convert.ToDecimal(varExchangeRate) < (ActualExchangeRate - varToleranceLimit)))
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyEight;
                    }
                }
                else
                {
                    if ((Convert.ToDecimal(varExchangeRate) > (((ActualExchangeRate / 100) * varTolerancePercentage) + ActualExchangeRate)) || (Convert.ToDecimal(varExchangeRate) < ((ActualExchangeRate - (ActualExchangeRate / 100) * varTolerancePercentage))))
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyEight;
                    }
                }
            }

            if (varDirectSaleReturnID != 0)
            {
                if (BL_Account.Account.ClsRM_ACC_TDirectSale.Check_RM_Acc_TDirectSale(varDirectSaleID, varReferenceID, varDirectSaleReturnID, varDirectSaleReturnReferenceID, 0, 0, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) != 0)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyEight;//REFERENCE IS NOT VALID
                }


            }

            if (varDirectSaleReturnID == 0 && varSalesTypeID != 0)
            {
                if (BL_SalesDistribution.SalesDistribution.ClsSD_MSaleType.check_SD_MSalesType(varSalesTypeID, objLogin_Information.LoginUserID, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSale), varCompanyID, varOrganizationUnitID, varWarehouseID, varInvoiceDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyFive;
                }
                if (BL_SalesDistribution.SalesDistribution.ClsSD_MSaleType.check_SD_MSalesType(varSalesTypeID, objLogin_Information.LoginUserID, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSale), varCompanyID, varOrganizationUnitID, varWarehouseID, varInvoiceDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.Two))
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighty;
                }
            }


            if (varHeaderNetAmount != 0)
            {
                if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MCustomerGroupAccountDefination), varCustomerID, varReferenceID, 0, 0, 0, 0, varCurrencyID, varOneTimeCustomer, varInvoiceDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Customer_Receivable_Account, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_SixtySeven;//Customer Receivable Account Checking
                }
            }

            if (varOtherGroupTCDID != 0)
            {
                bool varValueProvided = false;
                if (BL_Account.Account.ClsFI_ACC_MGroupTCDDetail.Check_FI_acc_mgrouptcd_Deactivated(varOtherGroupTCDID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo;
                }

                if (SQL_MyDataSet_OtherTCDDetail_Information == null && varDirectSaleID == 0)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyFour;
                }
                else if (SQL_MyDataSet_OtherTCDDetail_Information == null && varDirectSaleID != 0)
                {
                    SQL_MyDataSet_OtherTCDDetail_Information = BL_General.General.ClsCommon_TCD_Detail.Search(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSale), varDirectSaleID, varReferenceID, varOtherGroupTCDID, varInvoiceDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.OTHER), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

                    for (int i = 0; i < SQL_MyDataSet_OtherTCDDetail_Information.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToDecimal(SQL_MyDataSet_OtherTCDDetail_Information.Tables[0].Rows[i]["Percentage"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_OtherTCDDetail_Information.Tables[0].Rows[i]["Percentage"]) != 0 || Convert.ToDecimal(SQL_MyDataSet_OtherTCDDetail_Information.Tables[0].Rows[i]["Amount"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_OtherTCDDetail_Information.Tables[0].Rows[i]["Amount"]) != 0)
                        {
                            varValueProvided = true;
                        }
                        if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCDAccountDefination), Convert.ToInt32(SQL_MyDataSet_OtherTCDDetail_Information.Tables[0].Rows[i]["TCDID"]), varReferenceID, 0, 0, 0, 0, varCurrencyID, 0, varInvoiceDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales, (byte)BL_Common.Common.Enum_DebitCredit.Credit, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                        {
                            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_For_UnAvailable_OtherTCDAccount;

                        }
                    }
                }
                else
                {
                    for (int i = 0; i < SQL_MyDataSet_OtherTCDDetail_Information.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToDecimal(SQL_MyDataSet_OtherTCDDetail_Information.Tables[0].Rows[i]["Percentage"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_OtherTCDDetail_Information.Tables[0].Rows[i]["Percentage"]) != 0 || Convert.ToDecimal(SQL_MyDataSet_OtherTCDDetail_Information.Tables[0].Rows[i]["Amount"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_OtherTCDDetail_Information.Tables[0].Rows[i]["Amount"]) != 0)
                        {
                            varValueProvided = true;
                        }
                        if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCDAccountDefination), Convert.ToInt32(SQL_MyDataSet_OtherTCDDetail_Information.Tables[0].Rows[i]["TCDID"]), varReferenceID, 0, 0, 0, 0, varCurrencyID, 0, varInvoiceDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales, (byte)BL_Common.Common.Enum_DebitCredit.Credit, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                        {
                            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_For_UnAvailable_OtherTCDAccount;

                        }
                    }
                }
                if (varValueProvided == false)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_SeventyOne;
                }
            }

            return 0;
        }

        [WebMethod]
        public int RM_ACC_TDirectSale_SavingValidations_Detail
            (
               int varDirectSaleID,
               int varDirectSaleReturnID,
               int varDirectSaleReturnReferenceID,
               int varDirectSaleReturnDetailID,
               int varCompanyID,
               int varOrganizationUnitID,
               int varWarehouseID,
               int varReferenceID,
               int varItemID,
               int varUOMID,
               int varPriceListID,
               int varGroupTCDID,
               int varStorageLocationID,
               int varStorageSectionID,
               int varStorageBinID,
               DateTime varInvoiceDate,
               byte varCurrencyID,
               decimal varSaleUnits,
               decimal varBaseUOMUnits,
               decimal varRate,
               byte varStockTypeID,
               byte varStockSubTypeID,
               byte varStockStatusID,
               byte vatOneTimeRegularID,
               decimal varPenaltyAmount,
               int varSalesOrganizationID,
               int varDistributionChannelID,
               int varSalesPersonID,
               byte varPenaltyType,
               decimal varAmount,
               decimal varDiscountAmount,
               decimal varNetRateInLocal,
               int varPageOrganizationUnitID

            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MUOM();
            BL_SalesDistribution.SalesDistribution.Initialize_SD_MPriceList();
            BL_Account.Account.Initialize_ClsFI_ACC_MGroupTCDDetail();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MStorageLocation();
            //BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_MStorageSection();
            //BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_MStorageBin();
            BL_Account.Account.Initialize_ClsRM_ACC_TDirectSale();
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCommissionGroup();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (varItemID != 0)
            {
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, varReferenceID, varCompanyID, varOrganizationUnitID, varWarehouseID, varInvoiceDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.Three), Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Item;
                }
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, varReferenceID, varCompanyID, varOrganizationUnitID, varWarehouseID, varInvoiceDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.Three), Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) == false)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_UserRights_For_Item;
                }
                if (varOrganizationUnitID != 0)
                {
                    if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, varReferenceID, varCompanyID, varOrganizationUnitID, 0, varInvoiceDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.Three), Convert.ToByte(BL_Common.Common.Enum_SituationID.Five)) == false)
                    {
                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_OrgUnit;
                    }
                }
                if (varWarehouseID != 0)
                {
                    if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, varReferenceID, varCompanyID, 0, varWarehouseID, varInvoiceDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.Three), Convert.ToByte(BL_Common.Common.Enum_SituationID.Six)) == false)
                    {
                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_Warehouse;
                    }
                }
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, varReferenceID, varCompanyID, varOrganizationUnitID, varWarehouseID, varInvoiceDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.Three), Convert.ToByte(BL_Common.Common.Enum_SituationID.Four)) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemLocked;//for Item Locking
                }

                //For Allow Negative Stock
                BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
                decimal varTotalStock = 0;
                decimal varCostPerItem = 0;

                SearchResult = BL_MaterialManagement.MaterialManagement.ClsMM_MItem.getItemInformationAsPerSystem(Session, varCompanyID, varOrganizationUnitID, varWarehouseID, varStorageLocationID, varStorageSectionID, varStorageBinID, varItemID, varUOMID, varStockTypeID, varStockSubTypeID, varStockStatusID, out varTotalStock, out varCostPerItem);

                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    if (Convert.ToDecimal(varSaleUnits * varBaseUOMUnits) > varTotalStock)
                    {
                        if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, varReferenceID, varCompanyID, varOrganizationUnitID, varWarehouseID, varInvoiceDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.Three), Convert.ToByte(BL_Common.Common.Enum_SituationID.Seven)) == false)
                        {
                            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NotAllow_NegativeStock;
                        }
                    }

                }

                if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(varUOMID, varItemID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) == false)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UOM_NotConvertible;
                }
            }

            if (varAmount != 0 && varDiscountAmount >= varAmount)
            {
                return (int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DiscountAmount_Item;
            }


            if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(varUOMID, varItemID, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Unit_Of_Measure;
            }

            //if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(varUOMID, varItemID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) == false)
            //{
            //    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifty;
            //}

            //if (BL_SalesDistribution.SalesDistribution.ClsSD_SD_MPriceList.Check_SD_mpricelist_parent_Deactivated(0, varPriceListID) == true)
            //{
            //    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirty;
            //}

            if (BL_Account.Account.ClsFI_ACC_MGroupTCDDetail.Check_FI_acc_mgrouptcd_Deactivated(varGroupTCDID) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne;
            }

            if (BL_MaterialManagement.MaterialManagement.ClsMM_MStorageLocation.Check_MM_MStorageLocation_Deactivate(varStorageLocationID) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFour;
            }

            //if (BL_WarehouseManagement.WarehouseManagement.ClsWM_MStorageSection.Check_WM_MStorageSection_Deactivate(varStorageSectionID) == true)
            //{
            //    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive;
            //}

            //if (BL_WarehouseManagement.WarehouseManagement.ClsWM_MStorageBin.Check_WM_MStorageBin_Deactivate(varStorageBinID) == true)
            //{
            //    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySix;
            //}

            if (varDirectSaleReturnID != 0)
            {
                if (BL_Account.Account.ClsRM_ACC_TDirectSale.Check_RM_Acc_TDirectSale(varDirectSaleID, varReferenceID, varDirectSaleReturnID, varDirectSaleReturnReferenceID, varDirectSaleReturnDetailID, varItemID, varUOMID, varSaleUnits, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) != 0)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixty;//Sale Units Not More Than Ref. Units
                }
            }
            if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination, varItemID, varReferenceID, 0, 0, 0, 0, varCurrencyID, vatOneTimeRegularID, varInvoiceDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Stock_Account, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_SixtyOne;
            }

            if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination, varItemID, varReferenceID, 0, 0, 0, 0, varCurrencyID, vatOneTimeRegularID, varInvoiceDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.COGS_Account_Cash, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_SixtyTwo;
            }

            if (varNetRateInLocal * varSaleUnits * varBaseUOMUnits != 0)
            {
                if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination, varItemID, varReferenceID, 0, 0, 0, 0, varCurrencyID, vatOneTimeRegularID, varInvoiceDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales_Account_Cash, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_SixtyThree;
                }
            }

            // commission/penalty related

            if (varSalesOrganizationID != 0 && varDistributionChannelID != 0)
            {
                // check for system config parent commission group id..

                int varParentCommissionGroupID = 0, varCommissionGroupID = 0;
                byte varCommissionDependancyID = 0;
                bool varIsCommissionOnCollection, varIsCommissionOfCollectionDaysWithDueDate;
                if (BL_SalesDistribution.SalesDistribution.ClsSD_MCommissionGroup.Check_SD_Commission_Conditions_Valid(varItemID, varSalesOrganizationID, varDistributionChannelID, varSalesPersonID) == true)
                {
                    BL_SalesDistribution.SalesDistribution.ClsSD_MCommissionGroup.Get_CommissionGroupDetail(Session, varReferenceID, varCompanyID, varSalesOrganizationID, varDistributionChannelID, varInvoiceDate, out varParentCommissionGroupID, out varCommissionGroupID, out varCommissionDependancyID, out varIsCommissionOnCollection, out varIsCommissionOfCollectionDaysWithDueDate);
                    if (varParentCommissionGroupID == 0)
                    {
                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CommissionGroup_NotPresent_In_System_Configuration;
                    }
                    //check for commission
                    if (varParentCommissionGroupID != 0 && varPenaltyAmount == 0)
                    {
                        if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCommissionAccountDefination), varParentCommissionGroupID, varReferenceID, objLogin_Information.LoginFinancialYearID, varCompanyID, 0, varOrganizationUnitID, Convert.ToByte(objLogin_Information.LocalCurrencyID), vatOneTimeRegularID, varInvoiceDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.commission_sale, Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Debit), Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                        {
                            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Debit_CommissionGroup_Account;
                        }
                        if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCommissionAccountDefination), varParentCommissionGroupID, varReferenceID, objLogin_Information.LoginFinancialYearID, varCompanyID, 0, varOrganizationUnitID, Convert.ToByte(objLogin_Information.LocalCurrencyID), vatOneTimeRegularID, varInvoiceDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.commission_sale, Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Credit), Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                        {
                            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Credit_CommissionGroup_Account;
                        }
                    }
                }
                if (varPenaltyAmount != 0 && varPenaltyType == Convert.ToByte(BL_Common.Common.Enum_Auto_SD_Penaltytype.Sales_Person))
                {
                    if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MUsageAccountDefination), varParentCommissionGroupID, varReferenceID, objLogin_Information.LoginFinancialYearID, varCompanyID, 0, varOrganizationUnitID, Convert.ToByte(objLogin_Information.LocalCurrencyID), vatOneTimeRegularID, varInvoiceDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales_Person_Penalty, Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Debit), Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                    {
                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Debit_Penalty_Account;
                    }
                    if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MUsageAccountDefination), varParentCommissionGroupID, varReferenceID, objLogin_Information.LoginFinancialYearID, varCompanyID, 0, varOrganizationUnitID, Convert.ToByte(objLogin_Information.LocalCurrencyID), vatOneTimeRegularID, varInvoiceDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales_Person_Penalty, Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Credit), Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                    {
                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Credit_Penalty_Account;
                    }
                }
            }


            return 0;
        }

        [WebMethod]
        public byte RM_ACC_TDirectSale_SavingValidations_Reverse
            (
               int varDirectSaleID,
               int varReferenceID
            )
        {

            BL_Account.Account.Initialize_ClsFI_ACC_TBankReconciliation();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //if (BL_Account.Account.ClsFI_ACC_TBankReconciliation.Check_FI_ACC_TBankReconciliation(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSale), varDirectSaleID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) == true)
            //{
            //    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Reference_Found_For_Invoice_Reverse;
            //}

            if (BL_Account.Account.ClsRM_ACC_TDirectSale.Check_RM_Acc_TDirectSale(varDirectSaleID, varReferenceID, 0, 0, 0, 0, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Three)) != 0)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyNine;//Record can Not Be Reversed
            }


            return 0;
        }


        [WebMethod]
        public byte RM_ACC_TDirectSaleReceipt_SavingValidations_Detail
            (
               int varReferenceID,
               int varBankID,
               int varCashID,
               byte varReceiptRoute,
               byte varCurrencyID,
               byte varOneTimeCustomer,
               DateTime varInvoiceDate,
               int varPageOrganizationUnitID
            )
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MBankDetails();
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (varBankID != 0)
            {
                if (BL_Account.Account.ClsFI_ACC_MBankDetails.Check_FI_ACC_MBankDetail_Deactivate(varBankID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo;
                }
            }

            if (varReceiptRoute == (byte)BL_Common.Common.Enum_Auto_fi_acc_bankcash.Bank)
            {
                if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition), varBankID, varReferenceID, 0, 0, 0, 0, varCurrencyID, 0, varInvoiceDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Bank, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One), varPageOrganizationUnitID) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyThree;
                }
            }
            else if (varReceiptRoute == (byte)BL_Common.Common.Enum_Auto_fi_acc_bankcash.Cash)
            {
                if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition), varCashID, varReferenceID, 0, 0, 0, 0, varCurrencyID, 0, varInvoiceDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Cash, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyThree;
                }
            }

            return 0;
        }
        #endregion

        #region RM_ACC_TDirectSaleReturn

        [WebMethod]
        public int RM_ACC_TDirectSaleReturn_Insert
            (
               int varCompanyID,
                int varOrganizationUnitID,
                int varWarehouseID,
                byte varStatusID,
                int varSalesOrganizationID,
                int varDistributionChannelID,
                int varNumberingsystemID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varSalesTypeID,
                byte varCurrencyID,
                decimal varExchangeRate,
                int varGroupTCDID,
                int varOtherGroupTCDID,
                byte varRoundTypeID,
                int varDirectSaleID,
                int varDirectSaleReferenceID,
                byte varOnetimeRegularID,
                int varCustomerID,
                int varCustomerBranchID,
                string varCustomerName,
                string varContactPerson,
                string varContactNumber,
                int varAddressID,
                int varSalesSalesPersonEmployeeID,
                int varSalesReturnSalesPersonEmployeeID,
                decimal varAmount,
                decimal varTCDAmount,
                decimal varTCDDiscountAmount,
                decimal varItemTCDAmount,
                decimal varItemTCDDiscountAmount,
                decimal varAdjustmentAmount,
                decimal varSuspenseAmount,
                decimal varOtherTCDAmount,
                decimal varPaymentAmount,
                byte varPenaltyTypeID,
                int varPenaltySalesPersonEmployeeID,
                decimal varPenaltyAmount,
                DateTime varCustomerDebitCreditNoteDate,
                decimal varCustomerDebitCreditNoteAmount,
                int varCustomerDebitCreditNoteNumberingsystemID,
                byte varVoucherPaymentReceiptRouteID,
                int varVoucherBankDetailID,
                int varVoucherCashDetailID,
                string varInstrumentNumber,
                DateTime varInstrumentDate,
                byte varPaymentReceiptModeID,
                DateTime varBankDate,
                string varPayeeVoucher,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
                DataSet SQL_MyDataSet_InvoiceOtherTCDDetail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_AddressDetail_Information,
                out string varDirectSaleReturnTransactionNumber)
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TDirectSaleReturn();
            return BL_Account.Account.ClsRM_ACC_TDirectSaleReturn.Insert(Session, varCompanyID, varOrganizationUnitID, varWarehouseID, varStatusID, varSalesOrganizationID, varDistributionChannelID, varNumberingsystemID, varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varSalesTypeID, varCurrencyID, varExchangeRate, varGroupTCDID, varOtherGroupTCDID, varRoundTypeID, varDirectSaleID, varDirectSaleReferenceID, varOnetimeRegularID, varCustomerID, varCustomerBranchID, varCustomerName, varContactPerson, varContactNumber, varAddressID, varSalesSalesPersonEmployeeID, varSalesReturnSalesPersonEmployeeID, varAmount, varTCDAmount, varTCDDiscountAmount, varItemTCDAmount, varItemTCDDiscountAmount, varAdjustmentAmount, varSuspenseAmount, varOtherTCDAmount, varPaymentAmount, varPenaltyTypeID, varPenaltySalesPersonEmployeeID, varPenaltyAmount, varCustomerDebitCreditNoteDate, varCustomerDebitCreditNoteAmount, varCustomerDebitCreditNoteNumberingsystemID, varVoucherPaymentReceiptRouteID, varVoucherBankDetailID, varVoucherCashDetailID, varInstrumentNumber, varInstrumentDate, varPaymentReceiptModeID, varBankDate, varPayeeVoucher, varRemark, varAutomaticNumberingSystem, varIsAuthorize, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_InvoiceTCDDetail_Information, SQL_MyDataSet_InvoiceOtherTCDDetail_Information, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_AddressDetail_Information, out varDirectSaleReturnTransactionNumber);
        }

        [WebMethod]
        public int RM_ACC_TDirectSaleReturn_Update
            (
                int varDirectSaleReturnID,
                int varReferenceID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varSalesTypeID,
                byte varCurrencyID,
                decimal varExchangeRate,
                int varGroupTCDID,
                int varOtherGroupTCDID,
                byte varRoundTypeID,
                int varDirectSaleID,
                int varDirectSaleReferenceID,
                byte varOnetimeRegularID,
                int varCustomerID,
                int varCustomerBranchID,
                string varCustomerName,
                int varAddressID,
                string varContactPerson,
                string varContactNumber,
                int varSalesSalesPersonEmployeeID,
                int varSalesReturnSalesPersonEmployeeID,
                decimal varAmount,
                decimal varTCDAmount,
                decimal varTCDDiscountAmount,
                decimal varItemTCDAmount,
                decimal varItemTCDDiscountAmount,
                decimal varAdjustmentAmount,
                decimal varSuspenseAmount,
                decimal varOtherTCDAmount,
                decimal varPaymentAmount,
                byte varPenaltyTypeID,
                int varPenaltySalesPersonEmployeeID,
                decimal varPenaltyAmount,
                DateTime varCustomerDebitCreditNoteDate,
                decimal varCustomerDebitCreditNoteAmount,
                int varCustomerDebitCreditNoteNumberingsystemID,
                byte varVoucherPaymentReceiptRouteID,
                int varVoucherBankDetailID,
                int varVoucherCashDetailID,
                string varInstrumentNumber,
                DateTime varInstrumentDate,
                byte varPaymentReceiptModeID,
                DateTime varBankDate,
                string varPayeeVoucher,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varUpdateReferenceData,
                bool varIsAuthorize,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
                DataSet SQL_MyDataSet_InvoiceOtherTCDDetail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_AddressDetail_Information)
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TDirectSaleReturn();
            return BL_Account.Account.ClsRM_ACC_TDirectSaleReturn.Update(Session, varDirectSaleReturnID, varReferenceID, varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varSalesTypeID, varCurrencyID, varExchangeRate, varGroupTCDID, varOtherGroupTCDID, varRoundTypeID, varDirectSaleID, varDirectSaleReferenceID, varOnetimeRegularID, varCustomerID, varCustomerBranchID, varCustomerName, varAddressID, varContactPerson, varContactNumber, varSalesSalesPersonEmployeeID, varSalesReturnSalesPersonEmployeeID, varAmount, varTCDAmount, varTCDDiscountAmount, varItemTCDAmount, varItemTCDDiscountAmount, varAdjustmentAmount, varSuspenseAmount, varOtherTCDAmount, varPaymentAmount, varPenaltyTypeID, varPenaltySalesPersonEmployeeID, varPenaltyAmount, varCustomerDebitCreditNoteDate, varCustomerDebitCreditNoteAmount, varCustomerDebitCreditNoteNumberingsystemID, varVoucherPaymentReceiptRouteID, varVoucherBankDetailID, varVoucherCashDetailID, varInstrumentNumber, varInstrumentDate, varPaymentReceiptModeID, varBankDate, varPayeeVoucher, varRemark, varAutomaticNumberingSystem, varUpdateReferenceData, varIsAuthorize, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_InvoiceTCDDetail_Information, SQL_MyDataSet_InvoiceOtherTCDDetail_Information, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_AddressDetail_Information);
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful RM_ACC_TDirectSaleReturn_Search
        (
                short varSoftwareSubComponentID,
                int varDirectSaleReturnID,
                int varCompanyID,
                int varOrganizationUnitID,
                int varWarehouseID,
                byte varStatusID,
                int varSalesOrganizationID,
                int varDistributionChannelID,
                int varNumberingsystemID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                string varReversalTransactionNumber,
                DateTime varReversalTransactionDate,
                int varSalesTypeID,
                byte varCurrencyID,
                int varGroupTCDID,
                int varOtherGroupTCDID,
                byte varRoundTypeID,
                int varDirectSaleID,
                int varDirectSaleReferenceID,
                byte varOnetimeRegularID,
                int varCustomerID,
                int varCustomerBranchID,
                string varCustomerName,
                string varContactPerson,
                string varContactNumber,
                int varSalesSalesPersonEmployeeID,
                int varSalesReturnSalesPersonEmployeeID,
                byte varPenaltyTypeID,
                int varPenaltySalesPersonEmployeeID,
                DateTime varCustomerDebitCreditNoteDate,
                int varCustomerDebitCreditNoteNumberingsystemID,
                byte varVoucherPaymentReceiptRouteID,
                int varVoucherBankDetailID,
                int varVoucherCashDetailID,
                string varInstrumentNumber,
                DateTime varInstrumentDate,
                byte varPaymentReceiptModeID,
                DateTime varBankDate,
                string varPayeeVoucher,
                string varRemark,
                string varReversalRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {

            BL_Account.Account.Initialize_ClsRM_ACC_TDirectSaleReturn();
            return BL_Account.Account.ClsRM_ACC_TDirectSaleReturn.Search(Session, varSoftwareSubComponentID, varDirectSaleReturnID, varCompanyID, varOrganizationUnitID, varWarehouseID, varStatusID, varSalesOrganizationID, varDistributionChannelID, varNumberingsystemID, varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varReversalTransactionNumber, varReversalTransactionDate, varSalesTypeID, varCurrencyID, varGroupTCDID, varOtherGroupTCDID, varRoundTypeID, varDirectSaleID, varDirectSaleReferenceID, varOnetimeRegularID, varCustomerID, varCustomerBranchID, varCustomerName, varContactPerson, varContactNumber, varSalesSalesPersonEmployeeID, varSalesReturnSalesPersonEmployeeID, varPenaltyTypeID, varPenaltySalesPersonEmployeeID, varCustomerDebitCreditNoteDate, varCustomerDebitCreditNoteNumberingsystemID, varVoucherPaymentReceiptRouteID, varVoucherBankDetailID, varVoucherCashDetailID, varInstrumentNumber, varInstrumentDate, varPaymentReceiptModeID, varBankDate, varPayeeVoucher, varRemark, varReversalRemark, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public DataSet RM_ACC_TDirectSaleReturn_Search_Detail_Information
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varDirectSaleDetailID,
                int varReferenceID,
                int varDirectSaleReturnID,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                bool varCalculateBalanceQuantity,
                byte varSituationID
            )
        {
            DataSet Sql_MyDataSet;
            BL_Account.Account.Initialize_ClsRM_ACC_TDirectSaleReturn();
            Sql_MyDataSet = BL_Account.Account.ClsRM_ACC_TDirectSaleReturn.Search_Detail_Information(Session, (short)varSoftwareSubComponentID, varDirectSaleDetailID, varReferenceID, varDirectSaleReturnID, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID, varCalculateBalanceQuantity, varSituationID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful RM_ACC_TDirectSaleReturn_QuickSearch
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                    int varCompanyID,
                    int varOrganizationUnitID,
                    int varWarehouseID,
                    int varDirectSaleID,
                    int varReferenceID,
                    byte varStatusID,
                    string varTransactionnumber,
                    byte varSituationID,
                    out DataSet returnDataSet,
                    out SqlDataAdapter returnDataAdapter)
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TDirectSaleReturn();
            return BL_Account.Account.ClsRM_ACC_TDirectSaleReturn.QuickSearch(Session, (short)varSoftwareSubComponentID, varCompanyID, varOrganizationUnitID, varWarehouseID, varDirectSaleID, varReferenceID, varStatusID, varTransactionnumber, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public byte RM_ACC_TDirectSaleReturn_SavingValidations
            (
                System.Web.SessionState.HttpSessionState Session,
                bool varScreenInEditMode,
                int varDirectSaleReturnID,
                int varReferenceID,
                decimal varReturnPaymentAmount,
                decimal varReturnAmount,
                int varDirectSaleID,
                int varDirectSaleReferenceID,
                byte varStatusID,
                short varSoftwareSubComponentID,
                int varCompanyID,
                int varOrganizationUnitID,
                int varWarehouseID,
                int varCustomerID,
                int varGroupTCDID,
                int varOtherGroupTCDID,
                int varSalesOrganizationID,
                DateTime varInvoiceDate,
                byte varCurrencyID,
                decimal varExchangeRate,
                byte varPaymentRoute,
                int varBankID,
                int varCashID,
                byte varOneTimeCustomer,
                int varSalesTypeID,
                int varPageOrganizationUnitID
            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MUserDefinedType();
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            BL_Admin.Admin.Initialize_ClsAdmin_MCompany();
            //BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_MWarehouse();
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomer();
            BL_SalesDistribution.SalesDistribution.Initialize_SD_MSalesOrganization();
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MSaleType();
            BL_Account.Account.Initialize_ClsFI_ACC_MGroupTCDDetail();
            BL_Account.Account.Initialize_ClsFI_ACC_MExchangeRate();
            BL_Account.Account.Initialize_ClsRM_ACC_TDirectSaleReturn();
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();
            BL_Account.Account.Initialize_ClsFI_ACC_MBankDetails();
            BL_Account.Account.Initialize_ClsFI_ACC_MCashDetail();
            //BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_MWarehouse();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


            if (varCompanyID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MCompany.Check_Admin_MCompany_Deactivate(varCompanyID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company;
                }
            }
            if (varOrganizationUnitID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_LO_morganizationunit_deactivate(varOrganizationUnitID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit;
                }
            }
            if (varSalesOrganizationID != 0)
            {
                if (BL_SalesDistribution.SalesDistribution.ClsSD_MSalesOrganization.Check_SD_MSalesOrganization_Deactivate(varSalesOrganizationID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Sales_Organization;
                }
            }
            if (varWarehouseID != 0)
            {
                //if (BL_WarehouseManagement.WarehouseManagement.ClsWM_MWarehouse.Check_WM_MWarehouse_Deactivate(varWarehouseID) == true)
                //{
                //    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Warehouse;
                //}
                //if (BL_WarehouseManagement.WarehouseManagement.ClsWM_MWarehouse.Check_WM_mwarehouse_company_mapped_And_Unlocked(varWarehouseID, varCompanyID) == false)
                //{
                //    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Warehouse_Company_Unmapped_Or_Locked;
                //}

            }
            if (varGroupTCDID != 0)
            {
                if (BL_Account.Account.ClsFI_ACC_MGroupTCDDetail.Check_FI_acc_mgrouptcd_Deactivated(varGroupTCDID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Group_TCD;
                }
            }
            if (varOtherGroupTCDID != 0)
            {
                if (BL_Account.Account.ClsFI_ACC_MGroupTCDDetail.Check_FI_acc_mgrouptcd_Deactivated(varOtherGroupTCDID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo;
                }

            }

            int varError_Number = 0;
            decimal ActualExchangeRate, varToleranceLimit, varTolerancePercentage;

            varError_Number = BL_Account.Account.ClsFI_ACC_MExchangeRate.Get_ExchangeRateDetail(Session, varInvoiceDate, varCurrencyID, out ActualExchangeRate, out varTolerancePercentage, out varToleranceLimit);

            if ((varToleranceLimit != 0) || (varTolerancePercentage != 0))
            {
                if (varToleranceLimit != 0)
                {
                    if ((Convert.ToDecimal(varExchangeRate) > (ActualExchangeRate + varToleranceLimit)) || (Convert.ToDecimal(varExchangeRate) < (ActualExchangeRate - varToleranceLimit)))
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyEight;
                    }
                }
                else
                {
                    if ((Convert.ToDecimal(varExchangeRate) > (((ActualExchangeRate / 100) * varTolerancePercentage) + ActualExchangeRate)) || (Convert.ToDecimal(varExchangeRate) < ((ActualExchangeRate - (ActualExchangeRate / 100) * varTolerancePercentage))))
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyEight;
                    }
                }
            }
            if (varDirectSaleID != 0)
            {
                byte varOutPutID = 0;
                if (varOutPutID == BL_Account.Account.ClsRM_ACC_TDirectSaleReturn.Check_RM_Acc_TDirectSaleReturn(varDirectSaleReturnID, varReferenceID, varReturnAmount, varReturnPaymentAmount, varDirectSaleID, varDirectSaleReferenceID, 0, 0, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)))
                {
                    if (varOutPutID == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_SixtyThree;//REFERENCE IS NOT VALID    
                    }

                    if (varOutPutID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Four))
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_SeventyFive;//AMOUNT IS NOT VALID    
                    }
                }
            }
            if (varBankID != 0)
            {
                if (BL_Account.Account.ClsFI_ACC_MBankDetails.Check_FI_ACC_MBankDetail_Deactivate(varBankID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventy;
                }
            }
            if (varReturnAmount != 0)
            {
                if (varPaymentRoute == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
                {
                    if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition), varBankID, varReferenceID, objLogin_Information.LoginFinancialYearID, varCompanyID, 0, varOrganizationUnitID, varCurrencyID, 0, varInvoiceDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Bank), 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_SixtyNine;//Bank
                    }
                }
                else
                {
                    if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition), varCashID, varReferenceID, objLogin_Information.LoginFinancialYearID, varCompanyID, 0, varOrganizationUnitID, varCurrencyID, 0, varInvoiceDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Cash), 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_SixtyNine;//Cash
                    }
                }


                if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MCustomerGroupAccountDefination), varCustomerID, varReferenceID, 0, 0, 0, 0, varCurrencyID, varOneTimeCustomer, varInvoiceDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Customer_Receivable_Account, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_EightyFour;//Customer Receivable Account Checking
                }

            }
            if (varDirectSaleID == 0 && varSalesTypeID != 0)
            {
                if (BL_SalesDistribution.SalesDistribution.ClsSD_MSaleType.check_SD_MSalesType(varSalesTypeID, objLogin_Information.LoginUserID, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn), varCompanyID, varOrganizationUnitID, varWarehouseID, varInvoiceDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyFive;
                }
                if (BL_SalesDistribution.SalesDistribution.ClsSD_MSaleType.check_SD_MSalesType(varSalesTypeID, objLogin_Information.LoginUserID, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn), varCompanyID, varOrganizationUnitID, varWarehouseID, varInvoiceDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.Two))
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_EightyNine;
                }
            }

            return 0;
        }

        [WebMethod]
        public byte RM_ACC_TDirectSaleReturn_SavingValidations_Detail
            (int varDirectSaleReturnID,
               int varDirectSaleID,
               int varDirectSaleReferenceID,
               int varDirectSaleDetailID,
               int varCompanyID,
               int varOrganizationUnitID,
               int varWarehouseID,
               int varReferenceID,
               int varItemID,
               int varUOMID,
               int varPriceListID,
               int varGroupTCDID,
               int varStorageLocationID,
               int varStorageSectionID,
               int varStorageBinID,
               DateTime varInvoiceDate,
               byte varCurrencyID,
               decimal varReturnUnits,
               decimal varRate,
               byte varStockTypeID,
               byte varStockSubTypeID,
               byte varStockStatusID,
               byte vatOneTimeRegularID,
               decimal varPenaltyAmount,
               int varSalesOrganizationID,
               int varDistributionChannelID,
               int varSalesPersonID,
               byte varPenaltyType,
               int varPageOrganizationUnitID
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MUOM();
            BL_SalesDistribution.SalesDistribution.Initialize_SD_MPriceList();
            BL_Account.Account.Initialize_ClsFI_ACC_MGroupTCDDetail();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MStorageLocation();
            //BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_MStorageSection();
            //BL_WarehouseManagement.WarehouseManagement.Initialize_ClsWM_MStorageBin();
            BL_Account.Account.Initialize_ClsRM_ACC_TDirectSaleReturn();
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCommissionGroup();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (varItemID != 0)
            {
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, varReferenceID, varCompanyID, varOrganizationUnitID, varWarehouseID, varInvoiceDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.Three), Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Item;
                }
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, varReferenceID, varCompanyID, varOrganizationUnitID, varWarehouseID, varInvoiceDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.Three), Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) == false)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_UserRights_For_Item;
                }
                if (varOrganizationUnitID != 0)
                {
                    if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, varReferenceID, varCompanyID, varOrganizationUnitID, 0, varInvoiceDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.Three), Convert.ToByte(BL_Common.Common.Enum_SituationID.Five)) == false)
                    {
                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_OrgUnit;
                    }
                }
                if (varWarehouseID != 0)
                {
                    if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, varReferenceID, varCompanyID, 0, varWarehouseID, varInvoiceDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.Three), Convert.ToByte(BL_Common.Common.Enum_SituationID.Six)) == false)
                    {
                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_Warehouse;
                    }
                }
                if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, varReferenceID, varCompanyID, varOrganizationUnitID, varWarehouseID, varInvoiceDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.Three), Convert.ToByte(BL_Common.Common.Enum_SituationID.Four)) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemLocked;//for Item Locking
                }

                ////For Allow Negative Stock
                //BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
                //decimal varTotalStock = 0;
                //decimal varCostPerItem = 0;

                //SearchResult = BL_MaterialManagement.MaterialManagement.ClsMM_MItem.getItemInformationAsPerSystem(Session, varCompanyID, varOrganizationUnitID, varWarehouseID, varStorageLocationID, varStorageSectionID, varStorageBinID, varItemID, varUOMID, varStockTypeID, varStockSubTypeID, varStockStatusID, varInvoiceDate, out varTotalStock, out varCostPerItem);

                //if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                //{
                //    if (Convert.ToDecimal(varReturnUnits) > varTotalStock)
                //    {
                //        if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, varReferenceID, varCompanyID, varOrganizationUnitID, varWarehouseID, varInvoiceDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.Three), Convert.ToByte(BL_Common.Common.Enum_SituationID.Seven)) == false)
                //        {
                //            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NotAllow_NegativeStock;
                //        }
                //    }
                //}

                if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(varUOMID, varItemID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) == false)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UOM_NotConvertible;
                }
            }

            if (BL_MaterialManagement.MaterialManagement.ClsMM_MUOM.Check_For_MM_MUOM(varUOMID, varItemID, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Unit_Of_Measure;
            }


            //if (BL_SalesDistribution.SalesDistribution.ClsSD_SD_MPriceList.Check_SD_mpricelist_parent_Deactivated(0, varPriceListID) == true)
            //{
            //    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirty;
            //}

            if (BL_Account.Account.ClsFI_ACC_MGroupTCDDetail.Check_FI_acc_mgrouptcd_Deactivated(varGroupTCDID) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne;
            }

            if (BL_MaterialManagement.MaterialManagement.ClsMM_MStorageLocation.Check_MM_MStorageLocation_Deactivate(varStorageLocationID) == true)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFour;
            }

            //if (BL_WarehouseManagement.WarehouseManagement.ClsWM_MStorageSection.Check_WM_MStorageSection_Deactivate(varStorageSectionID) == true)
            //{
            //    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive;
            //}

            //if (BL_WarehouseManagement.WarehouseManagement.ClsWM_MStorageBin.Check_WM_MStorageBin_Deactivate(varStorageBinID) == true)
            //{
            //    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySix;
            //}

            //if (BL_SalesDistribution.SalesDistribution.ClsSD_SD_MPriceList.Check_SD_MPricelist_Valid(varPriceListID, varInvoiceDate, varCurrencyID, varItemID, varUOMID, varReturnUnits, varRate) == true)
            //{
            //    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyTwo;
            //}
            if (varDirectSaleID != 0)
            {
                if (BL_Account.Account.ClsRM_ACC_TDirectSaleReturn.Check_RM_Acc_TDirectSaleReturn(varDirectSaleReturnID, varReferenceID, 0, 0, varDirectSaleID, varDirectSaleReferenceID, varDirectSaleDetailID, varItemID, varUOMID, varReturnUnits, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) != 0)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_SixtyFive;//return Units Not More Than Ref. Units
                }
            }
            if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination, varItemID, varReferenceID, 0, 0, 0, 0, varCurrencyID, vatOneTimeRegularID, varInvoiceDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Stock_Account, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_SixtySix;
            }

            if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination, varItemID, varReferenceID, 0, 0, 0, 0, varCurrencyID, vatOneTimeRegularID, varInvoiceDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.COGS_Account_Cash, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_SixtySeven;
            }

            if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination, varItemID, varReferenceID, 0, 0, 0, 0, varCurrencyID, vatOneTimeRegularID, varInvoiceDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales_Return_Cash, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_SixtyEight;
            }

            // commission/penalty related

            if (varSalesOrganizationID != 0 && varDistributionChannelID != 0)
            {
                // check for system config parent commission group id..

                int varParentCommissionGroupID = 0, varCommissionGroupID = 0;
                byte varCommissionDependancyID = 0;
                bool varIsCommissionOnCollection, varIsCommissionOfCollectionDaysWithDueDate;

                if (BL_SalesDistribution.SalesDistribution.ClsSD_MCommissionGroup.Check_SD_Commission_Conditions_Valid(varItemID, varSalesOrganizationID, varDistributionChannelID, varSalesPersonID) == true)
                {
                    BL_SalesDistribution.SalesDistribution.ClsSD_MCommissionGroup.Get_CommissionGroupDetail(Session, varReferenceID, varCompanyID, varSalesOrganizationID, varDistributionChannelID, varInvoiceDate, out varParentCommissionGroupID, out varCommissionGroupID, out varCommissionDependancyID, out varIsCommissionOnCollection, out varIsCommissionOfCollectionDaysWithDueDate);
                    if (varParentCommissionGroupID == 0)
                    {
                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CommissionGroup_NotPresent_In_System_Configuration;
                    }
                    //check for commission
                    if (varParentCommissionGroupID != 0 && varPenaltyAmount == 0)
                    {
                        if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCommissionAccountDefination), varParentCommissionGroupID, varReferenceID, objLogin_Information.LoginFinancialYearID, varCompanyID, 0, varOrganizationUnitID, Convert.ToByte(objLogin_Information.LocalCurrencyID), vatOneTimeRegularID, varInvoiceDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.commission_salereturn, Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Debit), Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                        {
                            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Debit_CommissionGroup_Account;
                        }
                        if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCommissionAccountDefination), varParentCommissionGroupID, varReferenceID, objLogin_Information.LoginFinancialYearID, varCompanyID, 0, varOrganizationUnitID, Convert.ToByte(objLogin_Information.LocalCurrencyID), vatOneTimeRegularID, varInvoiceDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.commission_salereturn, Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Credit), Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                        {
                            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Credit_CommissionGroup_Account;
                        }
                    }
                }

                if (varPenaltyAmount != 0 && varPenaltyType == Convert.ToByte(BL_Common.Common.Enum_Auto_SD_Penaltytype.Sales_Person))
                {
                    if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MUsageAccountDefination), varParentCommissionGroupID, varReferenceID, objLogin_Information.LoginFinancialYearID, varCompanyID, 0, varOrganizationUnitID, Convert.ToByte(objLogin_Information.LocalCurrencyID), vatOneTimeRegularID, varInvoiceDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales_Person_Penalty, Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Debit), Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                    {
                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Debit_Penalty_Account;
                    }
                    if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MUsageAccountDefination), varParentCommissionGroupID, varReferenceID, objLogin_Information.LoginFinancialYearID, varCompanyID, 0, varOrganizationUnitID, Convert.ToByte(objLogin_Information.LocalCurrencyID), vatOneTimeRegularID, varInvoiceDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales_Person_Penalty, Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Credit), Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                    {
                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Credit_Penalty_Account;
                    }
                }
            }

            return 0;
        }


        [WebMethod]
        public byte RM_ACC_TDirectSaleReturn_SavingValidations_Detail_Reverse
            (int varDirectSaleReturnID,
               int varDirectSaleID,
               int varDirectSaleReferenceID,
               int varDirectSaleDetailID,
               int varCompanyID,
               int varOrganizationUnitID,
               int varWarehouseID,
               int varReferenceID,
               int varItemID,
               int varUOMID,
               int varPriceListID,
               int varGroupTCDID,
               int varStorageLocationID,
               int varStorageSectionID,
               int varStorageBinID,
               DateTime varInvoiceDate,
               byte varCurrencyID,
               decimal varReturnUnits,
               decimal varBaseUOMUnits,
               decimal varRate,
               byte varStockTypeID,
               byte varStockSubTypeID,
               byte varStockStatusID,
               byte vatOneTimeRegularID,
               decimal varPenaltyAmount,
               int varSalesOrganizationID,
               int varDistributionChannelID,
               int varSalesPersonID,
               byte varPenaltyType,
               decimal varReturnAmount,
               decimal varReturnPaymentAmount
            )
        {
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MItem();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_Account.Account.Initialize_ClsRM_ACC_TDirectSaleReturn();

            if (BL_Account.Account.ClsRM_ACC_TDirectSaleReturn.Check_RM_Acc_TDirectSaleReturn(varDirectSaleReturnID, varReferenceID, varReturnAmount, varReturnPaymentAmount, varDirectSaleID, varDirectSaleReferenceID, 0, 0, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Three)) != 0)
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_SixtyFour;//Record can Not Be Reversed
            }

            if (varItemID != 0)
            {
                //For Allow Negative Stock
                BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
                decimal varTotalStock = 0;
                decimal varCostPerItem = 0;

                SearchResult = BL_MaterialManagement.MaterialManagement.ClsMM_MItem.getItemInformationAsPerSystem(Session, varCompanyID, varOrganizationUnitID, varWarehouseID, varStorageLocationID, varStorageSectionID, varStorageBinID, varItemID, varUOMID, varStockTypeID, varStockSubTypeID, varStockStatusID, out varTotalStock, out varCostPerItem);

                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    if (Convert.ToDecimal(varReturnUnits * varBaseUOMUnits) > varTotalStock)
                    {
                        if (BL_MaterialManagement.MaterialManagement.ClsMM_MItem.Check_For_MM_MItem(Session, varItemID, varReferenceID, varCompanyID, varOrganizationUnitID, varWarehouseID, varInvoiceDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.Three), Convert.ToByte(BL_Common.Common.Enum_SituationID.Seven)) == false)
                        {
                            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NotAllow_NegativeStock;
                        }
                    }
                }
            }

            return 0;
        }


        #endregion

        //#region PM_ACC_TCustomerAdjustmentVoucher

        //[WebMethod]
        //public int PM_ACC_TCustomerAdjustmentVoucher_Insert
        //    (int varCompanyID,
        //        int varOrganizationUnitID,
        //        byte varStatusID,
        //        int varPurchasingOrganizationID,
        //        int varNumberingsystemID,
        //        string varTransactionNumber,
        //        DateTime varTransactionDate,
        //        string varReferenceEntryNumber,
        //        DateTime varEntryDate,
        //        string varReversalTransactionNumber,
        //        DateTime varReversalTransactionDate,
        //        int varCustomerID,
        //        byte varCurrencyID,
        //        string varRemark,
        //        string varReversalRemark,
        //        bool varAutomaticNumberingSystem,
        //        bool varIsAuthorize,
        //        DataSet SQL_MyDataSet_Detail_Information,
        //        DataSet SQL_MyDataSet_LanguageSetting_Information,
        //        out string varCustomerAdjustmentVoucherTransactionNumber
        //        )
        //{
        //    BL_Account.Account.Initialize_ClsRM_ACC_TCustomerAdjustmentVoucher();
        //    return BL_Account.Account.ClsRM_ACC_TCustomerAdjustmentVoucher.Insert(Session, varCompanyID, varOrganizationUnitID, varStatusID, varPurchasingOrganizationID, varNumberingsystemID, varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varReversalTransactionNumber, varReversalTransactionDate, varCustomerID, varCurrencyID, varRemark, varReversalRemark, varAutomaticNumberingSystem, varIsAuthorize, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, out varCustomerAdjustmentVoucherTransactionNumber);
        //}

        //[WebMethod]
        //public int PM_ACC_TCustomerAdjustmentVoucher_Update
        //    (int varCustomerAdjustmentVoucherID,
        //        int varReferenceID,
        //        string varTransactionNumber,
        //        DateTime varTransactionDate,
        //        string varReferenceEntryNumber,
        //        DateTime varEntryDate,
        //        int varCustomerID,
        //        byte varCurrencyID,
        //        string varRemark,
        //        bool varAutomaticNumberingSystem,
        //        bool varIsAuthorize,
        //        DataSet SQL_MyDataSet_Detail_Information,
        //        DataSet SQL_MyDataSet_LanguageSetting_Information)
        //{
        //    BL_Account.Account.Initialize_ClsRM_ACC_TCustomerAdjustmentVoucher();
        //    return BL_Account.Account.ClsRM_ACC_TCustomerAdjustmentVoucher.Update(Session, varCustomerAdjustmentVoucherID, varReferenceID, varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varCustomerID, varCurrencyID, varRemark, varAutomaticNumberingSystem, varIsAuthorize, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information);
        //}


        //[WebMethod]
        //public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PM_ACC_TCustomerAdjustmentVoucher_Search
        //(int varCompanyID,
        //        int varOrganizationUnitID,
        //        int varCustomerAdjustmentVoucherID,
        //        int varReferenceID,
        //        byte varStatusID,
        //        int varPurchasingOrganizationID,
        //        int varNumberingsystemID,
        //        string varTransactionNumber,
        //        DateTime varTransactionDate,
        //        string varReferenceEntryNumber,
        //        DateTime varEntryDate,
        //        string varReversalTransactionNumber,
        //        DateTime varReversalTransactionDate,
        //        int varCustomerID,
        //        byte varCurrencyID,
        //        string varRemark,
        //        string varReversalRemark,
        //        out DataSet returnDataSet,
        //        out SqlDataAdapter returnDataAdapter)
        //{

        //    BL_Account.Account.Initialize_ClsRM_ACC_TCustomerAdjustmentVoucher();
        //    return BL_Account.Account.ClsRM_ACC_TCustomerAdjustmentVoucher.Search(Session, varCompanyID, varOrganizationUnitID, varCustomerAdjustmentVoucherID, varReferenceID, varStatusID, varPurchasingOrganizationID, varNumberingsystemID, varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varReversalTransactionNumber, varReversalTransactionDate, varCustomerID, varCurrencyID, varRemark, varReversalRemark, out returnDataSet, out returnDataAdapter);

        //}


        //[WebMethod]
        //public DataSet PM_ACC_TSupplierAdjustmentVoucher_Search_Detail_Information
        //    (int varOrganizationUnitID,
        //        int varCustomerAdjustmentVoucherDetailID,
        //        int varReferenceID,
        //        int varCustomerAdjustmentVoucherID,
        //        bool varGetDetail,
        //        byte varCreditDebitID,
        //        short varRefDocSoftwareSubComponentID,
        //        int varRefDocReferenceID,
        //        string varRefDocNoFrom,
        //        string varRefDocNoTo,
        //        DateTime varRefDocDateFrom,
        //        DateTime varRefDocDateTo,
        //        int varCustomerID,
        //        byte varCurrencyID
        //    )
        //{
        //    DataSet Sql_MyDataSet;
        //    BL_Account.Account.Initialize_ClsRM_ACC_TCustomerAdjustmentVoucher();
        //    Sql_MyDataSet = BL_Account.Account.ClsRM_ACC_TCustomerAdjustmentVoucher.Search_Detail_Information(Session, varOrganizationUnitID, varCustomerAdjustmentVoucherDetailID, varReferenceID, varCustomerAdjustmentVoucherID, varGetDetail, varCreditDebitID, varRefDocSoftwareSubComponentID, varRefDocReferenceID, varRefDocNoFrom, varRefDocNoTo, varRefDocDateFrom, varRefDocDateTo, varCustomerID, varCurrencyID);
        //    return Sql_MyDataSet;
        //}


        //[WebMethod]
        //public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PM_ACC_TSupplierAdjustmentVoucher_QuickSearch
        //(int varCompanyID,
        //        int varOrganizationUnitID,
        //        int varCustomerAdjustmentVoucherID,
        //        int varReferenceID,
        //        byte varStatusID,
        //        int varPurchasingOrganizationID,
        //        string varTransactionnumber,
        //        short varRefDocSoftwaresubcomponentID,
        //        byte varSituationID,
        //        out DataSet returnDataSet,
        //        out SqlDataAdapter returnDataAdapter)
        //{

        //    BL_Account.Account.Initialize_ClsRM_ACC_TCustomerAdjustmentVoucher();
        //    return BL_Account.Account.ClsRM_ACC_TCustomerAdjustmentVoucher.QuickSearch(Session, varCompanyID, varOrganizationUnitID, varCustomerAdjustmentVoucherID, varReferenceID, varStatusID, varPurchasingOrganizationID, varTransactionnumber, varRefDocSoftwaresubcomponentID, varSituationID, out returnDataSet, out returnDataAdapter);

        //}

        //# endregion

        #region PM_ACC_TCustomerAdjustmentVoucher
        [WebMethod]
        public int RM_ACC_TCustomerAdjustmentVoucher_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
               int varCompanyID,
                int varOrganizationUnitID,
                int varLoginReferenceID,
                byte varLoginLanguageID,
                byte varStatusID,
                int varPurchasingOrganizationID,
                int varNumberingsystemID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                short varCustomerDocumentSoftwaresubcomponentID,
                string varReversalTransactionNumber,
                DateTime varReversalTransactionDate,
                int varOnetimeRegularID,
                int varCustomerID,
                string varCustomerName,
                int varSalesPersonEmployeeID,
                byte varCurrencyID,
                decimal varExchangeRate,
                string varRemark,
                string varReversalRemark,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                DataSet SQL_MyDataSet_Detail_Information_Debit,
                DataSet SQL_MyDataSet_Detail_Information_Credit,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                out string varCustomerAdjustmentVoucherTransactionNumber
                )
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TCustomerAdjustmentVoucher();
            return BL_Account.Account.ClsRM_ACC_TCustomerAdjustmentVoucher.Insert(Session, (short)varSoftwareSubComponentID, varCompanyID,
                varOrganizationUnitID, varLoginReferenceID, varLoginLanguageID, varStatusID, varPurchasingOrganizationID, varNumberingsystemID,
                varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varCustomerDocumentSoftwaresubcomponentID,
                varReversalTransactionNumber, varReversalTransactionDate, varOnetimeRegularID, varCustomerID, varCustomerName, varSalesPersonEmployeeID,
                varCurrencyID, varExchangeRate, varRemark, varReversalRemark, varAutomaticNumberingSystem, varIsAuthorize, SQL_MyDataSet_Detail_Information_Debit,
                SQL_MyDataSet_Detail_Information_Credit, SQL_MyDataSet_LanguageSetting_Information, out varCustomerAdjustmentVoucherTransactionNumber);
        }

        [WebMethod]
        public int RM_ACC_TCustomerAdjustmentVoucher_Update
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varCustomerAdjustmentVoucherID,
                int varReferenceID,
                byte varLoginLanguageID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                short varCustomerDocumentSoftwaresubcomponentID,
                int varOnetimeRegularID,
                int varCustomerID,
                string varCustomerName,
                int varSalesPersonEmployeeID,
                byte varCurrencyID,
                decimal varExchangeRate,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                bool varUpdateReferenceData,
                DataSet SQL_MyDataSet_Detail_Information_Debit,
                DataSet SQL_MyDataSet_Detail_Information_Credit,
                DataSet SQL_MyDataSet_LanguageSetting_Information)
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TCustomerAdjustmentVoucher();
            return BL_Account.Account.ClsRM_ACC_TCustomerAdjustmentVoucher.Update(Session, (short)varSoftwareSubComponentID,
                varCustomerAdjustmentVoucherID, varReferenceID, varLoginLanguageID, varTransactionNumber, varTransactionDate,
                varReferenceEntryNumber, varEntryDate, varCustomerDocumentSoftwaresubcomponentID, varOnetimeRegularID, varCustomerID,
                varCustomerName, varSalesPersonEmployeeID, varCurrencyID, varExchangeRate, varRemark, varAutomaticNumberingSystem,
                varIsAuthorize, varUpdateReferenceData, SQL_MyDataSet_Detail_Information_Debit, SQL_MyDataSet_Detail_Information_Credit, SQL_MyDataSet_LanguageSetting_Information);
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful RM_ACC_TCustomerAdjustmentVoucher_Search
        (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varCompanyID,
                int varOrganizationUnitID,
                byte varLoginRoleTypeID,
                int varLoginUserID,
                int varCustomerAdjustmentVoucherID,
                int varReferenceID,
                byte varStatusID,
                int varPurchasingOrganizationID,
                int varNumberingsystemID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                string varReversalTransactionNumber,
                DateTime varReversalTransactionDate,
                int varOnetimeRegularID,
                int varCustomerID,
                string varCustomerName,
                int varSalesPersonEmployeeID,
                byte varCurrencyID,
                string varRemark,
                string varReversalRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {

            BL_Account.Account.Initialize_ClsRM_ACC_TCustomerAdjustmentVoucher();
            return BL_Account.Account.ClsRM_ACC_TCustomerAdjustmentVoucher.Search(Session, (short)varSoftwareSubComponentID,
                varOrganizationLanguageID, varLoginLanguageid, varCompanyID, varOrganizationUnitID, varLoginRoleTypeID, varLoginUserID,
                varCustomerAdjustmentVoucherID, varReferenceID, varStatusID, varPurchasingOrganizationID, varNumberingsystemID,
                varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varReversalTransactionNumber,
                varReversalTransactionDate, varOnetimeRegularID, varCustomerID, varCustomerName, varSalesPersonEmployeeID, varCurrencyID, varRemark,
                varReversalRemark, out returnDataSet, out returnDataAdapter);
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful RM_ACC_TCustomerAdjustmentVoucher_Search_Detail_Information
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                byte varLoginRoleTypeID,
                int varOrganizationUnitID,
                int varLoginUserid,
                int varCustomerAdjustmentVoucherDetailID,
                int varReferenceID,
                int varCustomerAdjustmentVoucherID,
                byte varSituationID,
                byte varCreditDebitID,
                short varRefDocSoftwareSubComponentID,
                short varCreditDocumentSoftwareSubComponentID,
                int varRefDocReferenceID,
                string varRefDocNoFrom,
                string varRefDocNoTo,
                DateTime varRefDocDateFrom,
                DateTime varRefDocDateTo,
                byte varOneTimeRegularID,
                int varCustomerID,
                string varCustomer,
                int varSalesPersonEmployeeID,
                byte varCurrencyID,
                DataSet varDataSet,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TCustomerAdjustmentVoucher();
            return BL_Account.Account.ClsRM_ACC_TCustomerAdjustmentVoucher.Search_Detail_Information(Session, (short)varSoftwareSubComponentID, varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varOrganizationUnitID, varLoginUserid, varCustomerAdjustmentVoucherDetailID, varReferenceID, varCustomerAdjustmentVoucherID, varSituationID, varCreditDebitID, varRefDocSoftwareSubComponentID, varCreditDocumentSoftwareSubComponentID, varRefDocReferenceID, varRefDocNoFrom, varRefDocNoTo, varRefDocDateFrom, varRefDocDateTo, varOneTimeRegularID, varCustomerID, varCustomer, varSalesPersonEmployeeID, varCurrencyID, varDataSet, out returnDataSet, out returnDataAdapter);
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful RM_ACC_TCustomerAdjustmentVoucher_QuickSearch
        (int varOrganizationUnitID,
                int varCustomerAdjustmentVoucherID,
                int varReferenceID,
                byte varStatusID,
                int varPurchasingOrganizationID,
                string varTransactionnumber,
                short varRefDocSoftwaresubcomponentID,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {

            BL_Account.Account.Initialize_ClsRM_ACC_TCustomerAdjustmentVoucher();
            return BL_Account.Account.ClsRM_ACC_TCustomerAdjustmentVoucher.QuickSearch(Session, varOrganizationUnitID, varCustomerAdjustmentVoucherID, varReferenceID, varStatusID, varPurchasingOrganizationID, varTransactionnumber, varRefDocSoftwaresubcomponentID, varSituationID, out returnDataSet, out returnDataAdapter);

        }
        [WebMethod]
        public byte RM_ACC_TCustomerAdjustmentVoucher_SavingValidations
         (int varOrganizationUnitID,
               byte varOneTimeRegularID,
               int varCustomerID,
               int varReferenceID,
               byte varCurrencyID,
               DateTime varTransactionDate

            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomer();
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();
            BL_Account.Account.Initialize_ClsRM_ACC_TCustomerAdjustmentVoucher();

            if (varOrganizationUnitID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_LO_morganizationunit_deactivate(varOrganizationUnitID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit;
                }
            }


            //if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MPostingAccountDefination),
            //    Convert.ToInt32(BL_Common.Common.Enum_Auto_fi_acc_postingaccounttype.Customer_Suspense), varReferenceID, 0, 0, 0, 0, varCurrencyID, 0, varTransactionDate, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
            //{
            //    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forty;
            //}

            //if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MCustomerGroupAccountDefination), varCustomerID, varReferenceID, 0, 0, 0, 0, varCurrencyID, varOneTimeRegularID, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Customer_Receivable_Account), 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
            //{
            //    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen;
            //}

            //if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MCustomerGroupAccountDefination), varCustomerID, varReferenceID, 0, 0, 0, 0, varCurrencyID, varOneTimeRegularID, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Customer_Receivable_Account), 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
            //{
            //    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen;
            //}

            return 0;
        }
        [WebMethod]
        public int RM_ACC_TCustomerAdjustmentVoucher_Delete
            (int varCustomerAdjustmentVoucherID,
                int varReferenceID)
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TCustomerAdjustmentVoucher();
            return BL_Account.Account.ClsRM_ACC_TCustomerAdjustmentVoucher.Delete(varCustomerAdjustmentVoucherID, varReferenceID);
        }

        [WebMethod]
        public byte RM_ACC_TcustomerAdjustmentVoucher_SavingValidations_Detail
         (int varcustomerAdjustmentVoucherID,
               int varReferenceID,
               short varRefDocSoftwaresubcomponentID,
               int varRefDocID,
               int varRefDocReferenceID,
               int varRefDocDetailID,
               byte varOneTimeRegularID,
               int varcustomerID,
               string varcustomer,
               decimal varAmount

            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


            BL_Account.Account.Initialize_ClsRM_ACC_TCustomerAdjustmentVoucher();
            byte return_val = BL_Account.Account.ClsRM_ACC_TCustomerAdjustmentVoucher.Check_PM_ACC_TCustomerAdjustmentVoucher(Session, varcustomerAdjustmentVoucherID, varReferenceID, varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, varRefDocDetailID, varOneTimeRegularID, varcustomerID, varcustomer, varAmount, Convert.ToByte(BL_Common.Common.Enum_SituationID.One));
            switch (return_val)
            {
                case (byte)BL_Common.Common.Enum_SituationID.One:
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven;
                    }

                case (byte)BL_Common.Common.Enum_SituationID.Two:
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve;
                    }
            }

            return 0;
        }
        #endregion

        #region FI_ACC_MTCDAccountDefination

        [WebMethod]
        public DataSet FI_ACC_MTCDAccountDefination_Search_Detail_Information
        (
            int varTCDAccountDefinationID,
            int varParentTCDID
        )
        {
            DataSet Sql_MyDataSet;
            BL_Account.Account.Initialize_ClsFI_ACC_MTCDAccountDefination();
            Sql_MyDataSet = BL_Account.Account.ClsFI_ACC_MTCDAccountDefination.Search_Detail_Information(Session, varTCDAccountDefinationID, varParentTCDID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public int FI_ACC_MTCDAccountDefination_Save_Detail_Information
        (
            int varParentTCDID,
            DataSet SQL_MyDataSet_Detail_Information
        )
        {
            int returnVal;
            BL_Account.Account.Initialize_ClsFI_ACC_MTCDAccountDefination();
            returnVal = BL_Account.Account.ClsFI_ACC_MTCDAccountDefination.Save_Detail_Information(Session, varParentTCDID, SQL_MyDataSet_Detail_Information);
            return returnVal;
        }


        [WebMethod]
        public int FI_ACC_MTCDAccountDefination_Delete
        (int varParentTCDID
        )
        {
            int returnVal;
            BL_Account.Account.Initialize_ClsFI_ACC_MTCDAccountDefination();
            returnVal = BL_Account.Account.ClsFI_ACC_MTCDAccountDefination.Delete(varParentTCDID);
            return returnVal;
        }
        #endregion

        #region FI_ACC_MCommissionAccountDefination

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_MCommissionAccountDefination_QuickSearch
            (
                int varCommissionAccountDefinationID,
                string varCodeDescription,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MCommissionAccountDefination();
            return BL_Account.Account.ClsFI_ACC_MCommissionAccountDefination.QuickSearch(Session, varCommissionAccountDefinationID, varCodeDescription, varSituationID, out returnDataSet, out returnDataAdapter);
        }


        [WebMethod]
        public DataSet FI_ACC_MCommissionAccountDefination_Search_Detail_Information
            (
              int varCommissionAccountDefinationID,
              int varParentCommissionGroupID
            )
        {
            DataSet Sql_MyDataSet;
            BL_Account.Account.Initialize_ClsFI_ACC_MCommissionAccountDefination();
            Sql_MyDataSet = BL_Account.Account.ClsFI_ACC_MCommissionAccountDefination.Search_Detail_Information(Session, varCommissionAccountDefinationID, varParentCommissionGroupID);
            return Sql_MyDataSet;
        }


        [WebMethod]
        public int FI_ACC_MCommissionAccountDefination_Save_Detail_Information
        (
            int varParentCommissionGroupID,
            DataSet SQL_MyDataSet_Detail_Information
        )
        {
            int returnVal;
            BL_Account.Account.Initialize_ClsFI_ACC_MCommissionAccountDefination();
            returnVal = BL_Account.Account.ClsFI_ACC_MCommissionAccountDefination.Save_Detail_Information(Session, varParentCommissionGroupID, SQL_MyDataSet_Detail_Information);
            return returnVal;
        }


        [WebMethod]
        public int FI_ACC_MCommissionAccountDefination_Delete
        (int varParentCommissionGroupID,
         DataSet SQL_MyDataSet_Detail_Information

        )
        {
            int returnVal;
            BL_Account.Account.Initialize_ClsFI_ACC_MCommissionAccountDefination();
            returnVal = BL_Account.Account.ClsFI_ACC_MCommissionAccountDefination.Delete(varParentCommissionGroupID, SQL_MyDataSet_Detail_Information);
            return returnVal;
        }


        [WebMethod]
        public byte FI_ACC_MCommissionAccountDefination_SavingValidations_Grid
            (int varChartOfAccountID)
        {
            BL_Finance.Finance.Initialize_ClsFI_ACC_MChartOfAccount();

            if (BL_Finance.Finance.ClsFI_ACC_MChartOfAccount.FI_MChartOfAccount_IsDeactivate(varChartOfAccountID))
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven;
            }
            return 0;
        }



        #endregion

        #region FI_MA_MBudgetDefination

        [WebMethod]
        public int FI_MA_MBudgetDefination_Insert
            (
            int varBudgetAccountDefinationID,
            int varCompanyID,
            int varCalendarID,
            byte varStatusID,
            string varCode,
            string varDescription,
            string varBudgetName,
            int varNumberingSystemID,
            bool varDeactivate,
            bool varCarryForward,
            bool varActiveBudgetControl,
            bool varAutomaticNumberingSystem,
            bool varAmend,
            bool varAuthorize,
            DataSet SQL_MyDataSet_Detail_Information,
            DataSet SQL_MyDataSet_LanguageSetting_Information
            )
        {
            BL_Account.Account.Initialize_ClsFI_MA_MBudgetDefination();
            return BL_Account.Account.ClsFI_MA_MBudgetDefination.Insert(Session, varBudgetAccountDefinationID, varCompanyID, varCalendarID, varStatusID, varCode, varDescription, varBudgetName,
            varNumberingSystemID, varDeactivate, varCarryForward, varActiveBudgetControl, varAutomaticNumberingSystem, varAmend, varAuthorize, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int FI_MA_MBudgetDefination_Update
            (
                int varBudgetAccountDefinationID,
                int varReferenceID,
                string varCode,
                string varDescription,
                string varBudgetName,
                bool varDeactivate,
                bool varCarryForward,
                bool varActiveBudgetControl,
                bool varAutomaticNumberingSystem,
                bool varAuthorize,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information
            )
        {
            BL_Account.Account.Initialize_ClsFI_MA_MBudgetDefination();
            return BL_Account.Account.ClsFI_MA_MBudgetDefination.Update(Session, varBudgetAccountDefinationID,
            varReferenceID, varCode, varDescription, varBudgetName, varDeactivate, varCarryForward, varActiveBudgetControl, varAutomaticNumberingSystem,
            varAuthorize, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information);
        }


        [WebMethod]
        public int FI_MA_MBudgetDefination_Delete
            (int varBudgetAccountDefinationID)
        {
            BL_Account.Account.Initialize_ClsFI_MA_MBudgetDefination();
            return BL_Account.Account.ClsFI_MA_MBudgetDefination.Delete(varBudgetAccountDefinationID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_MA_MBudgetDefination_Search
            (
                int varCompanyID,
                byte varStatusID,
                int varCalendarID,
                int varCalendarDetailID,
                bool varDeactivate,
                bool varShowAll,
                out DataSet returnDataDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {
            BL_Account.Account.Initialize_ClsFI_MA_MBudgetDefination();
            return BL_Account.Account.ClsFI_MA_MBudgetDefination.FI_MA_MBudgetDefination_Search(Session, varCompanyID, varStatusID,
            varCalendarID, varCalendarDetailID, varDeactivate, varShowAll, out returnDataDataSet, out returnDataAdapter);
        }


        [WebMethod]
        public DataSet FI_MA_MBudgetDefination_Search_Detail_Information
            (
                int varBudgetAccountDefinationDetailID,
                int varReferenceID,
                int varBudgetAccountDefinationID,
                bool varGetDetail,
                string varFromGeneralLedgerAccountCode,
                string varToGeneralLedgerAccountCode,
                string varFromCostCenterCode,
                string varToCostCenterCode,
                byte varCurrencyID,
                int varAccountGroupID
            )
        {
            DataSet Sql_MyDataSet;
            BL_Account.Account.Initialize_ClsFI_MA_MBudgetDefination();
            Sql_MyDataSet = BL_Account.Account.ClsFI_MA_MBudgetDefination.Search_Detail_Information(Session, varBudgetAccountDefinationDetailID, varReferenceID, varBudgetAccountDefinationID, varGetDetail, varFromGeneralLedgerAccountCode,
            varToGeneralLedgerAccountCode, varFromCostCenterCode, varToCostCenterCode, varCurrencyID, varAccountGroupID);

            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet FI_MA_MBudgetDefination_Search_Detail_Information_CalendarDetail
            (
                int varCalendarID,
                int varBudgetAccountDefinationID
            )
        {
            BL_Account.Account.Initialize_ClsFI_MA_MBudgetDefination();
            return BL_Account.Account.ClsFI_MA_MBudgetDefination.Search_Detail_Information_CalendarDetail(Session, varCalendarID, varBudgetAccountDefinationID);
        }

        [WebMethod]
        public int Check_Fi_MA_MBudgetAccountDefination_Combination
            (
                int varReferenceID,
                int varCalendarID,
                int varCalendarDetailID,
                out bool varValid,
                out byte varSituationID
            )
        {

            BL_Account.Account.Initialize_ClsFI_MA_MBudgetDefination();

            return BL_Account.Account.ClsFI_MA_MBudgetDefination.Check_FI_MA_MBudgetAccountDefination_Combination(varReferenceID, varCalendarID, varCalendarDetailID,
            out varValid, out varSituationID);
        }

        #region FI_Acc_MPostingAccountDefination
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_Acc_MPostingAccountDefination_Search_Detail_Information
            (
                int varPostingAccountDefinationID,
                byte varControlAccountTypeID,
                byte varPostingAccountTypeID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {
            BL_Account.Account.Initialize_ClsFI_Acc_MPostingAccountDefination();
            return BL_Account.Account.ClsFI_Acc_MPostingAccountDefination.Search_Detail_Information(Session, varPostingAccountDefinationID, varControlAccountTypeID,
            varPostingAccountTypeID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public int FI_Acc_MPostingAccountDefination_Save
            (
                byte varControlAccountTypeID,
                byte varPostingAccountTypeID,
                bool varCheckDeleteID,
            DataSet SQL_MyDataSet_Detail_Information)
        {
            BL_Account.Account.Initialize_ClsFI_Acc_MPostingAccountDefination();
            return BL_Account.Account.ClsFI_Acc_MPostingAccountDefination.Save_Detail_Information(Session, varControlAccountTypeID, varPostingAccountTypeID, varCheckDeleteID,
            SQL_MyDataSet_Detail_Information);
        }
        #endregion

        #endregion

        #region PM_ACC_TInvoicePayment

        [WebMethod]
        public int PM_ACC_TInvoicePayment_Insert
            (
                int varNumberingsystemID,
                int varOrganizationUnitID,
                byte varStatusID,
                string varTransactionNo,
                DateTime varTransactionDate,
                string varReferenceEntryNo,
                DateTime varReferenceEntryDate,
                string varReversalTransactionNumber,
                DateTime varReversalTransactionDate,
                short varPartyTypeSoftwaresubcomponentID,

                byte varOneTimeRegularID,
                short varPaymentTypeSoftwaresubcomponentID,
                string varPartyInvoiceNum,
                int varPartyID,
                string varParty,
                int varSalesPersonEmployeeID,
                byte varPaymentReceiptRouteID,
                byte varPaymentReceiptModeID,
                int varBankDetailID,
                int varCashDetailID,
                string varInstrumentNumber,
                DateTime varInstrumentDate,
                byte varCurrencyID,
                decimal varExchangeRate,
                decimal varAmount,
                decimal varAdjustmentAmount,
                decimal varTotalDiscountAmount,
                decimal varBankCharges,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_CostCenterDetail_Information,
                out string varInvoicePaymentTransactionNumber)
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TInvoicePayment();
            return BL_Account.Account.clsPM_ACC_TInvoicePayment.Insert(Session, varNumberingsystemID, varOrganizationUnitID, varStatusID, varTransactionNo, varTransactionDate, varReferenceEntryNo, varReferenceEntryDate, varReversalTransactionNumber, varReversalTransactionDate, varPartyTypeSoftwaresubcomponentID, varOneTimeRegularID, varPaymentTypeSoftwaresubcomponentID, varPartyInvoiceNum, varPartyID, varParty, varSalesPersonEmployeeID, varPaymentReceiptRouteID, varPaymentReceiptModeID, varBankDetailID, varCashDetailID, varInstrumentNumber, varInstrumentDate, varCurrencyID, varExchangeRate, varAmount, varAdjustmentAmount, varTotalDiscountAmount, varBankCharges, varRemark, varAutomaticNumberingSystem, varIsAuthorize, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_CostCenterDetail_Information, out varInvoicePaymentTransactionNumber);
        }

        [WebMethod]
        public int PM_ACC_TInvoicePayment_Update
            (
                int varInvoicePaymentID,
                int varReferenceID,
                string varTransactionNo,
                DateTime varTransactionDate,
                string varReferenceEntryNo,
                DateTime varReferenceEntryDate,
                string varReversalTransactionNumber,
                DateTime varReversalTransactionDate,
                short varPartyTypeSoftwaresubcomponentID,

                byte varOneTimeRegularID,
                short varPaymentTypeSoftwaresubcomponentID,
                string varPartyInvoiceNumber,
                int varPartyID,
                string varParty,
                int varSalesPersonEmployeeID,
                byte varPaymentReceiptRouteID,
                byte varPaymentReceiptModeID,
                int varBankDetailID,
                int varCashDetailID,
                string varInstrumentNumber,
                DateTime varInstrumentDate,
                byte varCurrencyID,
                decimal varExchangeRate,
                decimal varAmount,
                decimal varAdjustmentAmount,
                decimal varTotalDiscountAmount,
                decimal varBankCharges,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                bool varUpdateReferenceData,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_CostCenterDetail_Information)
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TInvoicePayment();
            return BL_Account.Account.clsPM_ACC_TInvoicePayment.Update(Session, varInvoicePaymentID, varReferenceID, varTransactionNo, varTransactionDate, varReferenceEntryNo, varReferenceEntryDate, varReversalTransactionNumber, varReversalTransactionDate, varPartyTypeSoftwaresubcomponentID, varOneTimeRegularID, varPaymentTypeSoftwaresubcomponentID, varPartyInvoiceNumber, varPartyID, varParty, varSalesPersonEmployeeID, varPaymentReceiptRouteID, varPaymentReceiptModeID, varBankDetailID, varCashDetailID, varInstrumentNumber, varInstrumentDate, varCurrencyID, varExchangeRate, varAmount, varAdjustmentAmount, varTotalDiscountAmount, varBankCharges, varRemark, varAutomaticNumberingSystem, varIsAuthorize, varUpdateReferenceData, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_CostCenterDetail_Information);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PM_ACC_TInvoicePayment_Search
        (
                int varInvoicePaymentID,
                byte varStatusID,
                int varNumberingsystemID,
                int varOrganizationUnitID,
                string varTransactionNo,
                DateTime varTransactionDate,
                string varReferenceEntryNo,
                DateTime varReferenceEntryDate,
                string varReversalTransactionNumber,
                DateTime varReversalTransactionDate,
                short varPartyTypeSoftwaresubcomponentID,
                byte varOneTimeRegularID,
                short varPaymentTypeSoftwaresubcomponentID,
                string varPartyInvoiceNumber,
                int varPartyID,
                string varParty,
                int varSalesPersonEmployeeID,
                byte varPaymentReceiptRouteID,
                byte varPaymentReceiptModeID,
                int varBankDetailID,
                int varCashDetailID,
                string varInstrumentNumber,
                DateTime varInstrumentDate,
                byte varCurrencyID,
                string varRemark,
                string varReversalRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TInvoicePayment();
            return BL_Account.Account.clsPM_ACC_TInvoicePayment.Search(Session, varInvoicePaymentID, varStatusID, varNumberingsystemID, varOrganizationUnitID, varTransactionNo, varTransactionDate, varReferenceEntryNo, varReferenceEntryDate, varReversalTransactionNumber, varReversalTransactionDate, varPartyTypeSoftwaresubcomponentID, varOneTimeRegularID, varPaymentTypeSoftwaresubcomponentID, varPartyInvoiceNumber, varPartyID, varParty, varSalesPersonEmployeeID, varPaymentReceiptRouteID, varPaymentReceiptModeID, varBankDetailID, varCashDetailID, varInstrumentNumber, varInstrumentDate, varCurrencyID, varRemark, varReversalRemark, out returnDataSet, out returnDataAdapter);
        }


        [WebMethod]
        public int PM_ACC_TInvoicePayment_Delete
            (int varInvoicePaymentID,
                int varReferenceID)
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TInvoicePayment();
            return BL_Account.Account.clsPM_ACC_TInvoicePayment.Delete(varInvoicePaymentID, varReferenceID);
        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PM_ACC_TInvoicePayment_Search_Detail_Information
            (
                int varOrganizationUnit,
                int varPayByCashDetailID,
                int varReferenceID,
                int varInvoicePaymentID,
                byte varSituationID,
                int varGetDetailOrganizationUnitID,
                int varCurrencyID,
                short varPartyTypeSoftwaresubcomponentID,
                byte varOneTimeRegularID,
                int varPartyID,
                string varParty,
                byte varPaymentReceiptRouteID,
                byte varPaymentReceiptModeID,
                int varBankDetailID,
                int varCashDetailID,
                int varRefDocSoftwareSubComponentID,
                string varRefDocNoFrom,
                string varRefDocNoTo,
                DateTime varRefDocDateFrom,
                DateTime varRefDocDateTo,
                DateTime varRefDocDueDateFrom,
                DateTime varRefDocDueDateTo,
                decimal varRefDocAmountFrom,
                decimal varRefDocAmountTo,
                int varSalesManID,
                string varPartyinvno,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TInvoicePayment();
            return BL_Account.Account.clsPM_ACC_TInvoicePayment.Search_Detail_Information(Session, varOrganizationUnit, varPayByCashDetailID, varReferenceID, varInvoicePaymentID, varSituationID, varGetDetailOrganizationUnitID, varCurrencyID, varPartyTypeSoftwaresubcomponentID, varOneTimeRegularID, varPartyID, varParty, varPaymentReceiptRouteID, varPaymentReceiptModeID, varBankDetailID, varCashDetailID, varRefDocSoftwareSubComponentID, varRefDocNoFrom, varRefDocNoTo, varRefDocDateFrom, varRefDocDateTo, varRefDocDueDateFrom, varRefDocDueDateTo, varRefDocAmountFrom, varRefDocAmountTo, varSalesManID, varPartyinvno, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PM_ACC_TInvoicePayment_QuickSearch
        (
                int varCompanyID,
                int varOrganizationUnitID,
                int varInvoicePaymentID,
                byte varStatusID,
                string varTransactionnumber,
                byte varSituationID,
                out SqlDataAdapter returnDataAdapter,
                out DataSet returnDataSet)
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TInvoicePayment();
            return BL_Account.Account.clsPM_ACC_TInvoicePayment.QuickSearch(Session, varCompanyID, varOrganizationUnitID, varInvoicePaymentID, varStatusID, varTransactionnumber, varSituationID, out returnDataAdapter, out returnDataSet);
        }

        [WebMethod]
        public byte PM_ACC_TInvoicePayment_SavingValidations
            (
               short PartyNatureID,
               byte varPaymentRoute,
               int varBankID,
               int varCashID,
               int varOrganizationUnitID,
               int varPartyID,
               int varCompanyID,
               int varReferenceID,
               byte varCurrencyID,
               byte vatOneTimeRegularID,
               short varPaymentTypeSoftwaresubcomponentID,
               DateTime varTransactionDate,
               decimal varBankCharges,
               decimal varPaymentAmount,
               out decimal varValue,
               int varPageOrganizationUnitID
            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomer();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier();
            BL_Admin.Admin.Initialize_ClsAdmin_MCompany();
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MEmployee();
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();
            BL_Account.Account.Initialize_ClsFI_ACC_MBankDetails();
            BL_Admin.Admin.Initialize_ClsAdmin_MRolePrivilege();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            varValue = 0;
            if (varCompanyID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MCompany.Check_Admin_MCompany_Deactivate(varCompanyID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company;
                }
            }
            if (varOrganizationUnitID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_LO_morganizationunit_deactivate(varOrganizationUnitID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit;
                }
            }

            if (PartyNatureID == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer))
            {
                if (varPaymentTypeSoftwaresubcomponentID != Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RE_TContractDepositReturn))
                {
                    if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MCustomerGroupAccountDefination, varPartyID, varReferenceID, 0, 0, 0, 0, varCurrencyID, vatOneTimeRegularID, varTransactionDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Customer_Receivable_Account, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo;
                    }
                }

            }
            if (PartyNatureID == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier))
            {
                if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MSupplierGroupAccountDefination, varPartyID, varReferenceID, objLogin_Information.LoginFinancialYearID, varCompanyID, 0, varOrganizationUnitID, varCurrencyID, vatOneTimeRegularID, varTransactionDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Supplier_Payable_Account, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne;
                }

                //if (BL_MaterialManagement.MaterialManagement.ClsMM_MSupplier.Check_MM_MSupplier_Deactivated(varCompanyID, varPartyID) == true)
                //{
                //    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Supplier;
                //}
                // prepayment
                ////if (varPaymentTypeSoftwaresubcomponentID == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvance_Return))
                ////{
                ////    if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MSupplierGroupAccountDefination, varPartyID, varReferenceID, objLogin_Information.LoginFinancialYearID, varCompanyID, 0, varOrganizationUnitID, varCurrencyID, vatOneTimeRegularID, varTransactionDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Supplier_Prepayment_Account, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                ////    {
                ////        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortySeven;
                ////    }
                ////}
                ////// payable
                ////else
                ////{
                ////    if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MSupplierGroupAccountDefination, varPartyID, varReferenceID, objLogin_Information.LoginFinancialYearID, varCompanyID, 0, varOrganizationUnitID, varCurrencyID, vatOneTimeRegularID, varTransactionDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Supplier_Payable_Account, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                ////    {
                ////        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne;
                ////    }
                ////}

            }
            if (varPartyID != 0)
            {
                if (PartyNatureID == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee))
                {
                    bool varValid = false;
                    byte varOutputSituationID = 0;
                    if (BL_ProductionPlanning.ProductionPlanning.ClsPP_MEmployee.Check_HR_MEmployee_Valid(Session, varPartyID, varCompanyID, varOrganizationUnitID, 0, 0, 0, 0, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.One), out varValid, out varOutputSituationID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        if (varValid == false)
                        {
                            switch (varOutputSituationID)
                            {
                                case (byte)BL_Common.Common.Enum_SituationID.One:
                                    {
                                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_Seperated;
                                    }
                            }
                        }
                    }

                    if (BL_ProductionPlanning.ProductionPlanning.ClsPP_MEmployee.Check_HR_MEmployee_Valid(Session, varPartyID, varCompanyID, varOrganizationUnitID, 0, 0, 0, 0, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two), out varValid, out varOutputSituationID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        if (varValid == false)
                        {
                            switch (varOutputSituationID)
                            {
                                case (byte)BL_Common.Common.Enum_SituationID.Two:
                                    {
                                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotAssigned;
                                    }
                            }
                        }
                    }
                }
            }

            if (varBankID != 0)
            {
                if (BL_Account.Account.ClsFI_ACC_MBankDetails.Check_FI_ACC_MBankDetail_Deactivate(varBankID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Bank;
                }
            }

            if (varPaymentRoute == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
            {
                if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition), varBankID, varReferenceID, objLogin_Information.LoginFinancialYearID, varCompanyID, 0, varOrganizationUnitID, Convert.ToByte(objLogin_Information.LocalCurrencyID), 0, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Bank), Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Debit), Convert.ToByte(BL_Common.Common.Enum_SituationID.One), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyThree;
                }

                if (varBankCharges != 0)
                {
                    if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition), varBankID, varReferenceID, objLogin_Information.LoginFinancialYearID, varCompanyID, 0, varOrganizationUnitID, varCurrencyID, 0, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Bank_charge), 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFour;
                    }
                }
            }
            else
            {
                if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition), varCashID, varReferenceID, objLogin_Information.LoginFinancialYearID, varCompanyID, 0, varOrganizationUnitID, varCurrencyID, 0, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Cash), Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Debit), Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyThree;
                }
            }

            bool varIsValid;
            byte varOutPutSituationID;
            BL_Admin.Admin.ClsAdmin_MRolePrivilege.Check_Admin_MRolePrivililege_Payment_Allowed(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment), objLogin_Information.LoginRoleID, varPaymentAmount, out varIsValid, out varValue, out varOutPutSituationID);

            if (varIsValid == false)
            {
                switch (varOutPutSituationID)
                {
                    case (byte)BL_Common.Common.Enum_SituationID.One:
                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InvoicePaymentAmount_exceed;
                }
            }


            return 0;
        }


        [WebMethod]
        public byte PM_ACC_TInvoicePayment_SavingValidations_Reverse
            (
               int varInvoicePaymentID,
               int varReferenceID,
               decimal varPaymentAmount,
               out decimal varValue,
            out string varErrormessage
            )
        {

            varValue = 0;
            BL_Account.Account.Initialize_ClsFI_ACC_TBankReconciliation();
            BL_Admin.Admin.Initialize_ClsAdmin_MRolePrivilege();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            varErrormessage = BL_Account.Account.ClsFI_ACC_TBankReconciliation.Check_FI_ACC_TBankReconciliation(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment), varInvoicePaymentID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two));
            if (varErrormessage != "")
            {
                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Reference_Found_For_Invoice_Reverse;
            }
            bool varIsValid;
            byte varOutPutSituationID;
            BL_Admin.Admin.ClsAdmin_MRolePrivilege.Check_Admin_MRolePrivililege_Payment_Allowed(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment), objLogin_Information.LoginRoleID, varPaymentAmount, out varIsValid, out varValue, out varOutPutSituationID);

            if (varIsValid == false)
            {
                switch (varOutPutSituationID)
                {
                    case (byte)BL_Common.Common.Enum_SituationID.One:
                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InvoicePaymentAmount_exceed;
                }
            }


            return 0;
        }
        [WebMethod]
        public string PM_ACC_TInvoicePayment_SavingValidations_Reverse_delete
            (
               int varInvoicePaymentID,
               int varReferenceID,
               decimal varPaymentAmount,
               out decimal varValue,
            out string varErrormessage
            )
        {

            varValue = 0;
            BL_Account.Account.Initialize_ClsFI_ACC_TBankReconciliation();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            varErrormessage = BL_Account.Account.ClsFI_ACC_TBankReconciliation.Check_FI_ACC_TBankReconciliation(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment), varInvoicePaymentID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two));
            if (varErrormessage != "")
            {
                return varErrormessage;
            }
            return varErrormessage;
        }


        [WebMethod]
        public byte PM_ACC_TInvoicePayment_SavingValidations_Detail
            (
               int varCompanyID,
               int varInvoicePaymentID,
               int varInvoicePaymentReferenceID,
               short varRefDocSoftwaresubcomponentID,
               int varRefDocID,
               int varRefDocReferenceID,
               int varRefDocDetailID,
               decimal varRefDocAmount,
               decimal varAmount,
               DateTime varTransactionDate,
                byte varCurrencyID,
                decimal varExchangeRate,
                int varEmployeeEarningAccountDefinationID,
                int varSalesOrganizationID,
                int varDistributionChannelID,
                int varEmployeeID,
                int varContractTypeAccountDefinationID,
                int varSalesPersonEmployeeID,
                byte varStatusID,
                int varPageOrganizationUnitID

            )
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TInvoicePayment();
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();
            BL_Account.Account.Initialize_ClsPM_ACC_TProcessEmployeePaymentReceipt();
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCommissionGroup();
            BL_Account.Account.Initialize_ClsRM_ACC_TBalanceBillTransfer();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (varStatusID == (byte)BL_Common.Common.Enum_Common_Status.Authorize)
            {
                byte varOutPutSituationID = BL_Account.Account.clsPM_ACC_TInvoicePayment.Check_For_RM_ACC_TInvoicePayment(Session, varSalesPersonEmployeeID, varInvoicePaymentID, varInvoicePaymentReferenceID, varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, varRefDocDetailID, varRefDocAmount, varAmount, Convert.ToByte(BL_Common.Common.Enum_SituationID.One));

                if (varOutPutSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive;
                }
                if (varOutPutSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Two) && varInvoicePaymentID == 0)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySix;
                }
                if (varOutPutSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Three))
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_SalesPesron_ForInvoice;
                }

                if (varRefDocSoftwaresubcomponentID == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TEmployeeEarning))
                {
                    if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MEmployeeEarningAccountDefination, varEmployeeEarningAccountDefinationID, varRefDocReferenceID, objLogin_Information.LoginFinancialYearID, varCompanyID, 0, 0, varCurrencyID, 0, varTransactionDate, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySeven;
                    }
                }
                if (varRefDocSoftwaresubcomponentID == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt))
                {
                    varOutPutSituationID = 0;
                    varOutPutSituationID = BL_Account.Account.clsPM_ACC_TProcessEmployeePaymentReceipt.Check_PM_acc_TProcessEmployeePaymentReceipt_Account(Session, varRefDocReferenceID, varTransactionDate, varRefDocID, varRefDocSoftwaresubcomponentID, varRefDocReferenceID, varCurrencyID, varExchangeRate, 0);
                    {
                        if (varOutPutSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                        {
                            return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forty;
                        }
                        if (varOutPutSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Two))
                        {
                            return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySeven;
                        }
                        if (varOutPutSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Three))
                        {
                            return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyOne;
                        }
                        if (varOutPutSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Four))
                        {
                            return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyTwo;
                        }
                        if (varOutPutSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Five))
                        {
                            return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyThree;
                        }
                        if (varOutPutSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Six))
                        {
                            return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyFour;
                        }
                        if (varOutPutSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Seven))
                        {
                            return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyFive;
                        }
                    }
                }

                if (varRefDocSoftwaresubcomponentID == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RE_TContractDepositReturn))
                {
                    if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MContractTypeAccountDefination), varContractTypeAccountDefinationID, varRefDocReferenceID, objLogin_Information.LoginFinancialYearID, varCompanyID, 0, 0, varCurrencyID, 0, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Security_Deposite), 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortySix;
                    }
                }

                if (varRefDocSoftwaresubcomponentID == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RE_TRentRefund))
                {
                    if (varSalesOrganizationID != 0 && varDistributionChannelID != 0 && varEmployeeID != 0)
                    {
                        // check for system config parent commission group id..

                        int varParentCommissionGroupID = 0, varCommissionGroupID = 0;
                        byte varCommissionDependancyID = 0;
                        bool varIsCommissionOnCollection, varIsCommissionOfCollectionDaysWithDueDate;
                        BL_SalesDistribution.SalesDistribution.ClsSD_MCommissionGroup.Get_CommissionGroupDetail(Session, varRefDocReferenceID, varCompanyID, varSalesOrganizationID, varDistributionChannelID, varTransactionDate, out varParentCommissionGroupID, out varCommissionGroupID, out varCommissionDependancyID, out varIsCommissionOnCollection, out varIsCommissionOfCollectionDaysWithDueDate);
                        if (varParentCommissionGroupID == 0)
                        {
                            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CommissionGroup_NotPresent_In_System_Configuration;
                        }
                        //check for commission
                        if (varParentCommissionGroupID != 0)
                        {
                            if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCommissionAccountDefination), varParentCommissionGroupID, varRefDocReferenceID, objLogin_Information.LoginFinancialYearID, varCompanyID, 0, 0, Convert.ToByte(objLogin_Information.LocalCurrencyID), 0, varTransactionDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.commission_sale, Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Debit), Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                            {
                                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Debit_CommissionGroup_Account;
                            }
                            if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCommissionAccountDefination), varParentCommissionGroupID, varRefDocReferenceID, objLogin_Information.LoginFinancialYearID, varCompanyID, 0, 0, Convert.ToByte(objLogin_Information.LocalCurrencyID), 0, varTransactionDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.commission_sale, Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Credit), Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                            {
                                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Credit_CommissionGroup_Account;
                            }
                        }
                    }
                }

                if (varStatusID == (byte)BL_Common.Common.Enum_Common_Status.Reverse)
                {
                    varOutPutSituationID = BL_Account.Account.clsPM_ACC_TInvoicePayment.Check_For_RM_ACC_TInvoicePayment(Session, varSalesPersonEmployeeID, varInvoicePaymentID, varInvoicePaymentReferenceID, varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, varRefDocReferenceID, varRefDocAmount, varAmount, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two));

                    if (varOutPutSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Two))
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive;
                    }
                }
            }

            return 0;
        }


        #endregion


        #region FI_aa_TAssetDepreciation

        [WebMethod]
        public int FI_aa_TAssetDepreciation_Insert
            (byte varStatusID,
            int varNumberingsystemID,
            string varTransactionNumber,
            DateTime varTransactiondate,
            string varReferenceEntryNumber,
            DateTime varEntryDate,
            string varReversalTransactionNumber,
            DateTime varReversalTransactiondate,
            int varCalendarID,
            int varCalendarDetailID,
            string varRemark,
            string varReversalRemark,
            bool varAutomaticNumberingSystem,
            DataSet SQL_MyDataSet_Detail_Information,
            DataSet SQL_MyDataSet_LanguageSetting_Information,
            bool varAuthorize,
            out string varTransactionnumberCode
            )
        {

            BL_Account.Account.Initialize_ClsFI_aa_TAssetDepreciation();
            return BL_Account.Account.ClsFI_aa_TAssetDepreciation.Insert(Session, varStatusID, varNumberingsystemID, varTransactionNumber, varTransactiondate, varReferenceEntryNumber, varEntryDate,
            varReversalTransactionNumber, varReversalTransactiondate, varCalendarID, varCalendarDetailID, varRemark, varReversalRemark, varAutomaticNumberingSystem,
            SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, varAuthorize, out varTransactionnumberCode);
        }

        [WebMethod]
        public int FI_aa_TAssetDepreciation_Update
          (int varAssetDepreciationID,
            int varReferenceID,
            string varTransactionNumber,
            DateTime varTransactiondate,
            string varReferenceEntryNumber,
            DateTime varEntryDate,
            int varCalendarID,
            int varCalendarDetailID,
            string varRemark,
            bool varAutomaticNumberingSystem,
            bool varAuthorize,
            DataSet SQL_MyDataSet_Detail_Information,
            DataSet SQL_MyDataSet_LanguageSetting_Information
            )
        {
            BL_Account.Account.Initialize_ClsFI_aa_TAssetDepreciation();
            return BL_Account.Account.ClsFI_aa_TAssetDepreciation.Update(Session, varAssetDepreciationID,
            varReferenceID, varTransactionNumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, varCalendarID, varCalendarDetailID, varRemark,
            varAutomaticNumberingSystem, varAuthorize, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int FI_aa_TAssetDepreciation_Delete
            (int varAssetDepreciationID, int varReferenceID)
        {
            BL_Account.Account.Initialize_ClsFI_aa_TAssetDepreciation();
            return BL_Account.Account.ClsFI_aa_TAssetDepreciation.Delete(varAssetDepreciationID, varReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_aa_TAssetDepreciation_Search
            (
                int varAssetDepreciationID,
                int varReferenceID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                string varReversalTransactionNumber,
                DateTime varReversalTransactionDate,
                string varRemark,
                string varReversalRemark,
                int varCalendarID,
                int varCalendarDetailID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {
            BL_Account.Account.Initialize_ClsFI_aa_TAssetDepreciation();
            return BL_Account.Account.ClsFI_aa_TAssetDepreciation.Search(Session, varAssetDepreciationID, varStatusID,
            varNumberingsystemID, varTransactionNumber, varTransactionDate, varReferenceEntryNumber,
            varEntryDate, varReversalTransactionNumber, varReversalTransactionDate, varRemark, varReversalRemark, varCalendarID, varCalendarDetailID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public DataSet FI_aa_TAssetDepreciation_Search_Detail_Information
         (int varAssetDepreciationDetailID,
            int varReferenceID,
            int varAssetDepreciationID,
            bool varGetDetail,
            int varCalendarID,
            int varCalendarDetailID
            )
        {
            DataSet Sql_MyDataSet;
            BL_Account.Account.Initialize_ClsFI_aa_TAssetDepreciation();
            Sql_MyDataSet = BL_Account.Account.ClsFI_aa_TAssetDepreciation.Search_Detail_Information(Session, varAssetDepreciationDetailID, varReferenceID,
            varAssetDepreciationID, varGetDetail, varCalendarID, varCalendarDetailID);

            return Sql_MyDataSet;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_aa_TAssetDepreciation_QuickSearch
            (int varCompanyID,
             int varAssetDepreciationID,
             int varReferenceID,
             byte varStatusID,
             string varTransactionnumber,
             short varRefDocSoftwaresubcomponentID,
             byte varSituationID,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter)
        {
            BL_Account.Account.Initialize_ClsFI_aa_TAssetDepreciation();
            return BL_Account.Account.ClsFI_aa_TAssetDepreciation.QuickSearch(Session, varCompanyID, varAssetDepreciationID, varReferenceID, varStatusID, varTransactionnumber, varRefDocSoftwaresubcomponentID, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        //[WebMethod]
        //public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_aa_TAssetDepreciation_QuickSearch
        //(BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
        //        int varCompanyID,
        //        int varOrganizationUnitID,
        //        short varRequestTypeID,
        //        int varRequestID,
        //        int varReferenceID,
        //        byte varStatusID,
        //        string varTransactionnumber,
        //        byte varSituationID,
        //        out DataSet returnDataSet,
        //        out SqlDataAdapter returnDataAdapter)
        //{

        //    BL_MaterialManagement.MaterialManagement.Initialize_ClsFI_aa_TAssetDepreciation();
        //    return BL_MaterialManagement.MaterialManagement.ClsFI_aa_TAssetDepreciation.QuickSearch(Session, (short)varSoftwareSubComponentID, varCompanyID, varOrganizationUnitID,
        //       varRequestTypeID, varRequestID, varReferenceID, varStatusID, varTransactionnumber, varSituationID, out returnDataSet, out returnDataAdapter);

        //}

        //[WebMethod]
        //public byte FI_aa_TAssetDepreciation_SavingValidations
        //    (
        //        int varItemRequestID,
        //        int varReferenceID,
        //        DateTime varTransactionDate
        //    )
        //{
        //    BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_TItemRequest();
        //    if (BL_MaterialManagement.MaterialManagement.ClsMM_TItemRequest.Check_For_MM_TItemRequest(varItemRequestID, varReferenceID, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == false)
        //    {
        //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One;
        //    }
        //    return 0;
        //}

        [WebMethod]
        public byte FI_aa_TAssetDepreciation_SavingValidations
            (
               int varCompanyID,
               int varReferenceID,
               int varCalendarID,
               int varCalendarDetailID,
               byte varCurrencyID,
               DateTime varTransactionDate,
               int varPageOrganizationUnitID
            )
        {
            BL_Account.Account.Initialize_ClsFI_aa_TAssetDepreciation();


            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            bool varIsValid = false;
            byte varOutPutSituationID = 0;
            string varAssetCode = "";

            SearchResult = BL_Account.Account.ClsFI_aa_TAssetDepreciation.Check_FI_AA_TAssetDepreciation(Session, varReferenceID, varCompanyID, varCalendarID, varCalendarDetailID, varCurrencyID, varTransactionDate, out varIsValid, out varOutPutSituationID, out varAssetCode, varPageOrganizationUnitID);

            if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {

                switch (varOutPutSituationID)
                {
                    case (byte)BL_Common.Common.Enum_SituationID.One:
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine;
                    case (byte)BL_Common.Common.Enum_SituationID.Two:
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven;
                    case (byte)BL_Common.Common.Enum_SituationID.Three:
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten;

                }
            }
            else
            {
                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed;
            }
            return 0;
        }


        #endregion

        #region RM_ACC_TInvoiceReceipt

        [WebMethod]
        public int RM_ACC_TInvoiceReceipt_Insert
            (
                int varNumberingsystemID,
                int varOrganizationUnitID,
                byte varStatusID,
                string varTransactionNo,
                DateTime varTransactionDate,
                string varReferenceEntryNo,
                DateTime varReferenceEntryDate,
                string varReversalTransactionNumber,
                DateTime varReversalTransactionDate,
                short varPartyTypeSoftwaresubcomponentID,
                short varReceiptCategoryID,
                byte varOneTimeRegularID,
                int varPartyID,
                int varSalesManID,
                string varParty,
                byte varPaymentReceiptRouteID,
                byte varPaymentReceiptModeID,
                int varBankDetailID,
                int varCashDetailID,
                string varInstrumentNumber,
                DateTime varInstrumentDate,
                byte varCurrencyID,
                decimal varExchangeRate,
                decimal varAmount,
                decimal varAdjustmentAmount,
                decimal varTotalDiscountAmount,
                decimal varBankCharges,
                int varBillingAddressClassManagementID,
                int varCustomerBranchID,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                string varPartyBankname,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_CostCenterDetail_Information,
                DataSet SQL_MyDataSet_AddressDetail_Information,
                out string varInvoicePaymentTransactionNumber,
                bool varIsAdvance,
                decimal varAdvanceAmt,
                int varAdvanceNumberSys,
                bool varIsPDC)
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TInvoiceReceipt();
            return BL_Account.Account.clsRM_ACC_TInvoiceReceipt.Insert(Session, varNumberingsystemID, varOrganizationUnitID, varStatusID, varTransactionNo, varTransactionDate, varReferenceEntryNo, varReferenceEntryDate, varReversalTransactionNumber, varReversalTransactionDate, varPartyTypeSoftwaresubcomponentID, varReceiptCategoryID, varOneTimeRegularID, varPartyID, varSalesManID, varParty, varPaymentReceiptRouteID, varPaymentReceiptModeID, varBankDetailID, varCashDetailID, varInstrumentNumber, varInstrumentDate, varCurrencyID, varExchangeRate, varAmount, varAdjustmentAmount, varTotalDiscountAmount, varBankCharges, varBillingAddressClassManagementID, varCustomerBranchID, varRemark, varAutomaticNumberingSystem, varIsAuthorize, varPartyBankname, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_CostCenterDetail_Information, SQL_MyDataSet_AddressDetail_Information, out varInvoicePaymentTransactionNumber, varIsAdvance, varAdvanceAmt, varAdvanceNumberSys, varIsPDC);
        }

        [WebMethod]
        public int RM_ACC_TInvoiceReceipt_bulk_Insert
            (
                int varNumberingsystemID,
                int varOrganizationUnitID,
                byte varStatusID,
                string varTransactionNo,
                DateTime varTransactionDate,
                string varReferenceEntryNo,
                DateTime varReferenceEntryDate,
                string varReversalTransactionNumber,
                DateTime varReversalTransactionDate,
                byte varPaymentReceiptRouteID,
                byte varPaymentReceiptModeID,
                int varBankDetailID,
                int varCashDetailID,
                string varInstrumentNumber,
                DateTime varInstrumentDate,
                byte varCurrencyID,
                decimal varExchangeRate,
                decimal varAmount,
                decimal varAdjustmentAmount,
                decimal varTotalDiscountAmount,
                decimal varBankCharges,
                int varBillingAddressClassManagementID,
                int varCustomerBranchID,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                string varPartyBankname,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_CostCenterDetail_Information,
                DataSet SQL_MyDataSet_AddressDetail_Information,
                out string varInvoicePaymentTransactionNumber,
                bool varIsAdvance,
                decimal varAdvanceAmt,
                int varAdvanceNumberSys,
                int varSalesManID,
                bool varIsPDC
            )
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TInvoiceReceipt();
            return BL_Account.Account.clsRM_ACC_TInvoiceReceipt.Insert_bulk(Session, varNumberingsystemID, varOrganizationUnitID, varStatusID, varTransactionNo, varTransactionDate, varReferenceEntryNo, varReferenceEntryDate, varReversalTransactionNumber, varReversalTransactionDate, varPaymentReceiptRouteID, varPaymentReceiptModeID, varBankDetailID, varCashDetailID, varInstrumentNumber, varInstrumentDate, varCurrencyID, varExchangeRate, varAmount, varAdjustmentAmount, varTotalDiscountAmount, varBankCharges, varBillingAddressClassManagementID, varCustomerBranchID, varRemark, varAutomaticNumberingSystem, varIsAuthorize, varPartyBankname, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_CostCenterDetail_Information, SQL_MyDataSet_AddressDetail_Information, out varInvoicePaymentTransactionNumber, varIsAdvance, varAdvanceAmt, varAdvanceNumberSys, varSalesManID, varIsPDC);
        }

        [WebMethod]
        public int InvoiceReceipt_Delete
            (int varSundryPaymentID,
                int varReferenceID)
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TInvoiceReceipt();
            return BL_Account.Account.clsRM_ACC_TInvoiceReceipt.InvoiceReceipt_Delete(varSundryPaymentID, varReferenceID);
        }

        [WebMethod]
        public int InvoiceReceipt_Bulk_Delete
            (int varSundryPaymentID,
                int varReferenceID)
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TInvoiceReceipt();
            return BL_Account.Account.clsRM_ACC_TInvoiceReceipt.InvoiceReceipt_Bulk_Delete(varSundryPaymentID, varReferenceID);
        }


        [WebMethod]
        public int RM_ACC_TInvoiceReceipt_Update
            (
                int varInvoicePaymentID,
                int varReferenceID,
                string varTransactionNo,
                DateTime varTransactionDate,
                string varReferenceEntryNo,
                DateTime varReferenceEntryDate,
                string varReversalTransactionNumber,
                DateTime varReversalTransactionDate,
                short varPartyTypeSoftwaresubcomponentID,
                short varReceiptCategoryID,
                byte varOneTimeRegularID,
                int varPartyID,
                int varSalesManID,
                string varParty,
                byte varPaymentReceiptRouteID,
                byte varPaymentReceiptModeID,
                int varBankDetailID,
                int varCashDetailID,
                string varInstrumentNumber,
                DateTime varInstrumentDate,
                byte varCurrencyID,
                decimal varExchangeRate,
                decimal varAmount,
                decimal varAdjustmentAmount,
                decimal varTotalDiscountAmount,
                decimal varBankCharges,
                int varBillingAddressClassManagementID,
                int varCustomerBranchID,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                string varPartyBankname,
                bool varUpdateReferenceData,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_CostCenterDetail_Information,
                DataSet SQL_MyDataSet_AddressDetail_Information,
                bool varIsAdvance,
                decimal varAdvAmount,
                int varCustomerAdvRecID,
                int varCustomerAdvRecRefID,
                int varCustomerAdvRecDetailID,
                int varOrganizationunitID,
                int varStatus,
                int varNumberingSystem_Adv,
                string varReversalNumber,
                DateTime varReversalDate,
                bool varIsPDC)
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TInvoiceReceipt();
            return BL_Account.Account.clsRM_ACC_TInvoiceReceipt.Update(Session, varInvoicePaymentID, varReferenceID, varTransactionNo, varTransactionDate, varReferenceEntryNo, varReferenceEntryDate, varReversalTransactionNumber, varReversalTransactionDate, varPartyTypeSoftwaresubcomponentID, varReceiptCategoryID, varOneTimeRegularID, varPartyID, varSalesManID, varParty, varPaymentReceiptRouteID, varPaymentReceiptModeID, varBankDetailID, varCashDetailID, varInstrumentNumber, varInstrumentDate, varCurrencyID, varExchangeRate, varAmount, varAdjustmentAmount, varTotalDiscountAmount, varBankCharges, varBillingAddressClassManagementID, varCustomerBranchID, varRemark, varAutomaticNumberingSystem, varIsAuthorize, varPartyBankname, varUpdateReferenceData, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_CostCenterDetail_Information, SQL_MyDataSet_AddressDetail_Information, varIsAdvance,
                varAdvAmount, varCustomerAdvRecID, varCustomerAdvRecRefID, varCustomerAdvRecDetailID, varOrganizationunitID, varStatus, varNumberingSystem_Adv, varReversalNumber,
                 varReversalDate, varIsPDC);
        }
        [WebMethod]
        public int RM_ACC_TInvoiceReceipt_Update_CheckReturnReverse(int varInvoiceReceiptID, int varReferenceID, bool varCheckReturnReverse)
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TInvoiceReceipt();
            return BL_Account.Account.clsRM_ACC_TInvoiceReceipt.Update_CheckReturnReverse(varInvoiceReceiptID, varReferenceID, varCheckReturnReverse);
        }
        [WebMethod]
        public int RM_ACC_TInvoiceReceipt_Bulk_Update
            (
                int varInvoicePaymentID,
                int varReferenceID,
                string varTransactionNo,
                DateTime varTransactionDate,
                string varReferenceEntryNo,
                DateTime varReferenceEntryDate,
                string varReversalTransactionNumber,
                DateTime varReversalTransactionDate,
                int varSalesManID,
                byte varPaymentReceiptRouteID,
                byte varPaymentReceiptModeID,
                int varBankDetailID,
                int varCashDetailID,
                string varInstrumentNumber,
                DateTime varInstrumentDate,
                byte varCurrencyID,
                decimal varExchangeRate,
                decimal varAmount,
                decimal varAdjustmentAmount,
                decimal varTotalDiscountAmount,
                decimal varBankCharges,
                int varBillingAddressClassManagementID,
                int varCustomerBranchID,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                string varPartyBankname,
                bool varUpdateReferenceData,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_CostCenterDetail_Information,
                DataSet SQL_MyDataSet_AddressDetail_Information,
                bool varIsAdvance,
                decimal varAdvAmount,
                int varCustomerAdvRecID,
                int varCustomerAdvRecRefID,
                int varCustomerAdvRecDetailID,
                int varOrganizationunitID,
                int varStatus,
                int varNumberingSystem_Adv,
                string varReversalNumber,
                DateTime varReversalDate,
                bool varIsPDC
    )
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TInvoiceReceipt();
            return BL_Account.Account.clsRM_ACC_TInvoiceReceipt.Update_Bulk(Session, varInvoicePaymentID, varReferenceID, varTransactionNo, varTransactionDate, varReferenceEntryNo, varReferenceEntryDate, varReversalTransactionNumber, varReversalTransactionDate, varSalesManID, varPaymentReceiptRouteID, varPaymentReceiptModeID, varBankDetailID, varCashDetailID, varInstrumentNumber, varInstrumentDate, varCurrencyID, varExchangeRate, varAmount, varAdjustmentAmount, varTotalDiscountAmount, varBankCharges, varBillingAddressClassManagementID, varCustomerBranchID, varRemark, varAutomaticNumberingSystem, varIsAuthorize, varPartyBankname, varUpdateReferenceData, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_CostCenterDetail_Information, SQL_MyDataSet_AddressDetail_Information, varIsAdvance,
                varAdvAmount, varCustomerAdvRecID, varCustomerAdvRecRefID, varCustomerAdvRecDetailID, varOrganizationunitID, varStatus, varNumberingSystem_Adv, varReversalNumber,
                 varReversalDate, varIsPDC);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful RM_ACC_TInvoiceReceipt_Search
        (
                int varInvoicePaymentID,
                byte varStatusID,
                int varNumberingsystemID,
                int varOrganizationUnitID,
                string varTransactionNo,
                DateTime varTransactionDate,
                string varReferenceEntryNo,
                DateTime varReferenceEntryDate,
                string varReversalTransactionNumber,
                DateTime varReversalTransactionDate,
                short varPartyTypeSoftwaresubcomponentID,
                short varReceiptCategoryID,
                byte varOneTimeRegularID,
                int varPartyID,
                int varSalesManID,
                string varParty,
                byte varPaymentReceiptRouteID,
                byte varPaymentReceiptModeID,
                int varBankDetailID,
                int varCashDetailID,
                string varInstrumentNumber,
                DateTime varInstrumentDate,
                byte varCurrencyID,
                int varBillingAddressClassManagementID,
                string varRemark,
                string varReversalRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TInvoiceReceipt();
            return BL_Account.Account.clsRM_ACC_TInvoiceReceipt.Search(Session, varInvoicePaymentID, varStatusID, varNumberingsystemID, varOrganizationUnitID, varTransactionNo, varTransactionDate, varReferenceEntryNo, varReferenceEntryDate, varReversalTransactionNumber, varReversalTransactionDate, varPartyTypeSoftwaresubcomponentID, varReceiptCategoryID, varOneTimeRegularID, varPartyID, varSalesManID, varParty, varPaymentReceiptRouteID, varPaymentReceiptModeID, varBankDetailID, varCashDetailID, varInstrumentNumber, varInstrumentDate, varCurrencyID, varBillingAddressClassManagementID, varRemark, varReversalRemark, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful RM_ACC_TInvoiceReceipt_Search_bulk
        (
                int varInvoicePaymentID,
                byte varStatusID,
                int varNumberingsystemID,
                int varOrganizationUnitID,
                string varTransactionNo,
                DateTime varTransactionDate,
                string varReferenceEntryNo,
                DateTime varReferenceEntryDate,
                string varReversalTransactionNumber,
                DateTime varReversalTransactionDate,
                short varPartyTypeSoftwaresubcomponentID,
                short varReceiptCategoryID,
                byte varOneTimeRegularID,
                int varPartyID,
                int varSalesManID,
                string varParty,
                byte varPaymentReceiptRouteID,
                byte varPaymentReceiptModeID,
                int varBankDetailID,
                int varCashDetailID,
                string varInstrumentNumber,
                DateTime varInstrumentDate,
                byte varCurrencyID,
                int varBillingAddressClassManagementID,
                string varRemark,
                string varReversalRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TInvoiceReceipt();
            return BL_Account.Account.clsRM_ACC_TInvoiceReceipt.Search_bulk(Session, varInvoicePaymentID, varStatusID, varNumberingsystemID, varOrganizationUnitID, varTransactionNo, varTransactionDate, varReferenceEntryNo, varReferenceEntryDate, varReversalTransactionNumber, varReversalTransactionDate, varPartyTypeSoftwaresubcomponentID, varReceiptCategoryID, varOneTimeRegularID, varPartyID, varSalesManID, varParty, varPaymentReceiptRouteID, varPaymentReceiptModeID, varBankDetailID, varCashDetailID, varInstrumentNumber, varInstrumentDate, varCurrencyID, varBillingAddressClassManagementID, varRemark, varReversalRemark, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful RM_ACC_TInvoiceReceipt_Search_Detail_Information
            (
                int varOrganizationUnit,
                int varPayByCashDetailID,
                int varReferenceID,
                int varInvoicePaymentID,
                byte varSituationID,
                int varGetDetailOrganizationUnitID,
                int varCurrencyID,
                short varPartyTypeSoftwaresubcomponentID,
                byte varOneTimeRegularID,
                int varPartyID,
                int varSalesManID,
                string varParty,
                byte varPaymentReceiptRouteID,
                byte varPaymentReceiptModeID,
                int varBankDetailID,
                int varCashDetailID,
                int varRefDocSoftwareSubComponentID,
                string varRefDocNoFrom,
                string varRefDocNoTo,
                DateTime varRefDocDateFrom,
                DateTime varRefDocDateTo,
                 DateTime varRefDocDueDateFrom,
                DateTime varRefDocDueDateTo,
                decimal varRefDocAmountFrom,
                decimal varRefDocAmountTo,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TInvoiceReceipt();
            return BL_Account.Account.clsRM_ACC_TInvoiceReceipt.Search_Detail_Information(Session, varOrganizationUnit, varPayByCashDetailID, varReferenceID, varInvoicePaymentID, varSituationID, varGetDetailOrganizationUnitID, varCurrencyID, varPartyTypeSoftwaresubcomponentID, varOneTimeRegularID, varPartyID, varSalesManID, varParty, varPaymentReceiptRouteID, varPaymentReceiptModeID, varBankDetailID, varCashDetailID, varRefDocSoftwareSubComponentID, varRefDocNoFrom, varRefDocNoTo, varRefDocDateFrom, varRefDocDateTo, varRefDocDueDateFrom, varRefDocDueDateTo, varRefDocAmountFrom, varRefDocAmountTo, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful RM_ACC_TInvoiceReceipt_Search_Detail_Information_bulk
            (
                int varOrganizationUnit,
                int varPayByCashDetailID,
                int varReferenceID,
                int varInvoicePaymentID,
                byte varSituationID,
                int varGetDetailOrganizationUnitID,
                int varCurrencyID,
                short varPartyTypeSoftwaresubcomponentID,
                byte varOneTimeRegularID,
                int varPartyID,
                int varSalesManID,
                string varParty,
                byte varPaymentReceiptRouteID,
                byte varPaymentReceiptModeID,
                int varBankDetailID,
                int varCashDetailID,
                int varRefDocSoftwareSubComponentID,
                string varRefDocNoFrom,
                string varRefDocNoTo,
                DateTime varRefDocDateFrom,
                DateTime varRefDocDateTo,
                 DateTime varRefDocDueDateFrom,
                DateTime varRefDocDueDateTo,
                decimal varRefDocAmountFrom,
                decimal varRefDocAmountTo,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TInvoiceReceipt();
            return BL_Account.Account.clsRM_ACC_TInvoiceReceipt.Search_Detail_Information_bulk(Session, varOrganizationUnit, varPayByCashDetailID, varReferenceID, varInvoicePaymentID, varSituationID, varGetDetailOrganizationUnitID, varCurrencyID, varPartyTypeSoftwaresubcomponentID, varOneTimeRegularID, varPartyID, varSalesManID, varParty, varPaymentReceiptRouteID, varPaymentReceiptModeID, varBankDetailID, varCashDetailID, varRefDocSoftwareSubComponentID, varRefDocNoFrom, varRefDocNoTo, varRefDocDateFrom, varRefDocDateTo, varRefDocDueDateFrom, varRefDocDueDateTo, varRefDocAmountFrom, varRefDocAmountTo, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful RM_ACC_TInvoiceReceipt_Invoice_bulk
            (
                int varInvoiceID,
                string VarInvoiceNo,
                int varPartyID,
                int varSoftwareSubComponentID,
                int varReferenceID,
                int CompanyID,
                int VoucherTypeID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter,
                int varOrganizationUnitID
            )
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TInvoiceReceipt();
            return BL_Account.Account.clsRM_ACC_TInvoiceReceipt.Search_InvoiceDetail_bulk(Session, varInvoiceID, VarInvoiceNo, varPartyID, varSoftwareSubComponentID, varReferenceID, CompanyID, VoucherTypeID, out returnDataSet, out returnDataAdapter,  varOrganizationUnitID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful RM_ACC_TInvoiceReceipt_QuickSearch
        (
                int varCompanyID,
                int varOrganizationUnitID,
                int varInvoicePaymentID,
                byte varStatusID,
                string varTransactionnumber,
                byte varSituationID,
                out SqlDataAdapter returnDataAdapter,
                out DataSet returnDataSet)
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TInvoiceReceipt();
            return BL_Account.Account.clsRM_ACC_TInvoiceReceipt.QuickSearch(Session, varCompanyID, varOrganizationUnitID, varInvoicePaymentID, varStatusID, varTransactionnumber, varSituationID, out returnDataAdapter, out returnDataSet);
        }

        [WebMethod]
        public byte RM_ACC_TInvoiceReceipt_SavingValidations
            (
               short PartyNatureID,
               byte varPaymentRoute,
               int varBankID,
               int varCashID,
               int varOrganizationUnitID,
               int varPartyID,
               int varCompanyID,
               int varInvoiceReceiptID,
               int varReferenceID,
               byte varCurrencyID,
               byte vatOneTimeRegularID,
               DateTime varTransactionDate,
               decimal varBankCharges,
               int varPageOrganizationUnitID
            //,
            //   short varInvoiceCategory
            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MCompany();
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomer();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier();
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MEmployee();
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();
            BL_Account.Account.Initialize_ClsFI_ACC_MBankDetails();
            BL_Account.Account.Initialize_ClsFI_ACC_TBankReconciliation();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (varCompanyID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MCompany.Check_Admin_MCompany_Deactivate(varCompanyID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company;
                }
            }
            if (varOrganizationUnitID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_LO_morganizationunit_deactivate(varOrganizationUnitID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit;
                }
            }

            if (PartyNatureID == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer))
            {
                if (BL_SalesDistribution.SalesDistribution.ClsSD_MCustomer.Check_SD_MCustomer_Deactivate(varPartyID, varCompanyID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Customer;
                }
                if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MCustomerGroupAccountDefination, varPartyID, varReferenceID, 0, 0, 0, 0, varCurrencyID, vatOneTimeRegularID, varTransactionDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Customer_Receivable_Account, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo;
                }

            }
            if (PartyNatureID == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier))
            {
                if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MSupplierGroupAccountDefination, varPartyID, varReferenceID, objLogin_Information.LoginFinancialYearID, varCompanyID, 0, varOrganizationUnitID, varCurrencyID, vatOneTimeRegularID, varTransactionDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Supplier_Payable_Account, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne;
                }

                //if (BL_MaterialManagement.MaterialManagement.ClsMM_MSupplier.Check_MM_MSupplier_Deactivated(varCompanyID, varPartyID) == true)
                //{
                //    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Supplier;
                //}

                //if (varInvoiceCategory == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvace_Return))
                //{
                //}
                //else
                //{
                //    if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MSupplierGroupAccountDefination, varPartyID, varReferenceID, objLogin_Information.LoginFinancialYearID, varCompanyID, 0, varOrganizationUnitID, varCurrencyID, vatOneTimeRegularID, varTransactionDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Supplier_Payable_Account, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                //    {
                //        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne;
                //    }
                //}
            }
            if (varPartyID != 0)
            {
                if (PartyNatureID == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee))
                {
                    bool varValid = false;
                    byte varOutputSituationID = 0;
                    if (BL_ProductionPlanning.ProductionPlanning.ClsPP_MEmployee.Check_HR_MEmployee_Valid(Session, varPartyID, varCompanyID, varOrganizationUnitID, 0, 0, 0, 0, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.One), out varValid, out varOutputSituationID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        if (varValid == false)
                        {
                            switch (varOutputSituationID)
                            {
                                case (byte)BL_Common.Common.Enum_SituationID.One:
                                    {
                                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_Seperated;
                                    }
                            }
                        }
                    }

                    if (BL_ProductionPlanning.ProductionPlanning.ClsPP_MEmployee.Check_HR_MEmployee_Valid(Session, varPartyID, varCompanyID, varOrganizationUnitID, 0, 0, 0, 0, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two), out varValid, out varOutputSituationID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        if (varValid == false)
                        {
                            switch (varOutputSituationID)
                            {
                                case (byte)BL_Common.Common.Enum_SituationID.Two:
                                    {
                                        return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotAssigned;
                                    }
                            }
                        }
                    }

                }
            }
            if (varBankID != 0)
            {
                if (BL_Account.Account.ClsFI_ACC_MBankDetails.Check_FI_ACC_MBankDetail_Deactivate(varBankID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Bank;
                }
            }

            if (varPaymentRoute == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
            {
                if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition), varBankID, varReferenceID, objLogin_Information.LoginFinancialYearID, varCompanyID, 0, varOrganizationUnitID, Convert.ToByte(objLogin_Information.LocalCurrencyID), 0, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Bank), Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Debit), Convert.ToByte(BL_Common.Common.Enum_SituationID.One), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyThree;
                }

                if (varBankCharges != 0)
                {
                    if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition), varBankID, varReferenceID, objLogin_Information.LoginFinancialYearID, varCompanyID, 0, varOrganizationUnitID, Convert.ToByte(objLogin_Information.LocalCurrencyID), 0, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Bank_charge), 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFour;
                    }
                }

            }
            else
            {
                if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition), varCashID, varReferenceID, objLogin_Information.LoginFinancialYearID, varCompanyID, 0, varOrganizationUnitID, Convert.ToByte(objLogin_Information.LocalCurrencyID), 0, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Cash), Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Debit), Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyThree;
                }
            }


            return 0;
        }

        [WebMethod]
        public byte hr_TEmployeeAdvance_Loan_SavingValidations
            (
               byte varPaymentRoute,
               int varBankID,
               int varCashID,
               int varOrganizationUnitID,
               int varPartyID,
               int varCompanyID,
               int varReferenceID,
               byte varCurrencyID,
               byte vatOneTimeRegularID,
               DateTime varTransactionDate,
              int  varPageOrganizationUnitID
            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MCompany();
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCustomer();
            BL_MaterialManagement.MaterialManagement.Initialize_ClsMM_MSupplier();
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MEmployee();
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();
            BL_Account.Account.Initialize_ClsFI_ACC_MBankDetails();
            BL_Account.Account.Initialize_ClsFI_ACC_TBankReconciliation();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (varPaymentRoute == (byte)BL_Common.Common.Enum_Auto_fi_acc_bankcash.Bank)
            {
                if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition), varBankID, objLogin_Information.LoginReferenceID, 0, 0, 0, 0, varCurrencyID, vatOneTimeRegularID, varTransactionDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Bank, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One), varPageOrganizationUnitID) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive;
                }
            }
            else
            {
                if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition), varCashID, objLogin_Information.LoginReferenceID, 0, 0, 0, 0, varCurrencyID, vatOneTimeRegularID, varTransactionDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Cash, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive;
                }
            }
            return 0;
        }
        [WebMethod]
        public string RM_ACC_TInvoiceReceipt_SavingValidations_Reverse
            (
               int varInvoiceReceiptID,
               int varReferenceID
            )
        {

            BL_Account.Account.Initialize_ClsFI_ACC_TBankReconciliation();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            return BL_Account.Account.ClsFI_ACC_TBankReconciliation.Check_FI_ACC_TBankReconciliation(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt), varInvoiceReceiptID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Three));
        }

        [WebMethod]
        public string RM_ACC_TInvoiceReceipt_Bulk_SavingValidations_Reverse
    (
       int varInvoiceReceiptID,
       int varReferenceID
    )
        {

            BL_Account.Account.Initialize_ClsFI_ACC_TBankReconciliation();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            return BL_Account.Account.ClsFI_ACC_TBankReconciliation.Check_FI_ACC_TBankReconciliation(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt_Bulk), varInvoiceReceiptID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Four));

        }



        [WebMethod]
        public string Hr_TEmployeeAdvanceSavingValidations_Reverse
        (
       int varAdvancveID,
       int varReferenceID
        )
        {

            BL_Account.Account.Initialize_ClsFI_ACC_TBankReconciliation();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            return BL_Account.Account.ClsFI_ACC_TBankReconciliation.Check_FI_ACC_TBankReconciliation(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MAdvanceSetup), varAdvancveID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two));

        }



        [WebMethod]
        public byte RM_ACC_TInvoiceReceipt_SavingValidations_Detail
            (
               int varCompanyID,
               int varInvoiceReceiptID,
               int varInvoiceReceiptReferenceID,
               short varRefDocSoftwaresubcomponentID,
               int varRefDocID,
               int varRefDocReferenceID,
               int varRefDocDetailID,
               decimal varRefDocAmount,
               decimal varAmount,

               int varSalesOrganizationID,
               int varDistributionChannelID,
               int varPenaltyAmount,
               bool varIsTrustedCustomer,
               DateTime varTransactionDate,
               byte varCurrencyID,
               decimal varExchangeRate,
               int varSalesPersonID,
               int varEmployeeDeductionAccountDefinationID,
               int varPageOrganizationUnitID

            )
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TInvoiceReceipt();
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCommissionGroup();
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();
            BL_Account.Account.Initialize_ClsPM_ACC_TProcessEmployeePaymentReceipt();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_Account.Account.Initialize_ClsPM_ACC_TProcessEmployeePaymentReceipt();

            byte varOutPutSituationID = BL_Account.Account.clsRM_ACC_TInvoiceReceipt.Check_For_RM_ACC_TInvoiceReceipt(Session, varInvoiceReceiptID, varInvoiceReceiptReferenceID, varSalesPersonID, varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, varRefDocDetailID, varRefDocAmount, varAmount, Convert.ToByte(BL_Common.Common.Enum_SituationID.One));

            if (varOutPutSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive;
            }
            if (varOutPutSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Two))
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySix;
            }
            if (varOutPutSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Three))
            {
                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_SalesPesron_ForInvoice;
            }


            // commission/penalty related

            //if (varRefDocSoftwaresubcomponentID == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice) || varRefDocSoftwaresubcomponentID == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice) || varRefDocSoftwaresubcomponentID == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSale))
            //{
            //    if (varSalesOrganizationID != 0 && varDistributionChannelID != 0)
            //    {
            //        // check for system config parent commission group id..

            //        int varParentCommissionGroupID = 0, varCommissionGroupID = 0;
            //        byte varCommissionDependancyID = 0;
            //        bool varIsCommissionOnCollection, varIsCommissionOfCollectionDaysWithDueDate;
            //        BL_SalesDistribution.SalesDistribution.ClsSD_MCommissionGroup.Get_CommissionGroupDetail(Session, varRefDocReferenceID, varCompanyID, varSalesOrganizationID, varDistributionChannelID, varTransactionDate, out varParentCommissionGroupID, out varCommissionGroupID, out varCommissionDependancyID, out varIsCommissionOnCollection, out varIsCommissionOfCollectionDaysWithDueDate);
            //        if (varParentCommissionGroupID == 0)
            //        {
            //            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CommissionGroup_NotPresent_In_System_Configuration;
            //        }
            //        //check for commission
            //        if (varParentCommissionGroupID != 0 && varPenaltyAmount == 0 && varIsTrustedCustomer == false)
            //        {
            //            if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCommissionAccountDefination), varParentCommissionGroupID, varRefDocReferenceID, objLogin_Information.LoginFinancialYearID, varCompanyID, 0, 0, Convert.ToByte(objLogin_Information.LocalCurrencyID), 0, varTransactionDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.commission_sale, Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Debit), Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
            //            {
            //                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Debit_CommissionGroup_Account;
            //            }
            //            if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCommissionAccountDefination), varParentCommissionGroupID, varRefDocReferenceID, objLogin_Information.LoginFinancialYearID, varCompanyID, 0, 0, Convert.ToByte(objLogin_Information.LocalCurrencyID), 0, varTransactionDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.commission_sale, Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Credit), Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
            //            {
            //                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Credit_CommissionGroup_Account;
            //            }
            //        }
            //    }
            //}
            if (varRefDocSoftwaresubcomponentID == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction))
            {
                if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MEmployeeDeductionAccountDefination, varEmployeeDeductionAccountDefinationID, varRefDocReferenceID, objLogin_Information.LoginFinancialYearID, varCompanyID, 0, 0, varCurrencyID, 0, varTransactionDate, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySeven;
                }
            }
            if (varRefDocSoftwaresubcomponentID == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt))
            {
                varOutPutSituationID = 0;
                varOutPutSituationID = BL_Account.Account.clsPM_ACC_TProcessEmployeePaymentReceipt.Check_PM_acc_TProcessEmployeePaymentReceipt_Account(Session, varRefDocReferenceID, varTransactionDate, varRefDocID, varRefDocSoftwaresubcomponentID, varRefDocReferenceID, varCurrencyID, varExchangeRate, 0);
                {
                    if (varOutPutSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forty;
                    }
                    if (varOutPutSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Two))
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySeven;
                    }
                    if (varOutPutSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Three))
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyOne;
                    }
                    if (varOutPutSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Four))
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyTwo;
                    }
                    if (varOutPutSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Five))
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyThree;
                    }
                    if (varOutPutSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Six))
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyFour;
                    }
                    if (varOutPutSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Seven))
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyFive;
                    }
                }
            }

            return 0;
        }

        [WebMethod]
        public byte RM_ACC_TInvoiceReceipt_SavingValidations_Detail_Bulk
           (
              int varCompanyID,
              int varInvoiceReceiptID,
              int varInvoiceReceiptReferenceID,
              short varRefDocSoftwaresubcomponentID,
              int varRefDocID,
              int varRefDocReferenceID,
              int varRefDocDetailID,
              decimal varRefDocAmount,
              decimal varAmount,
               decimal varBalanceAmount,

              int varSalesOrganizationID,
              int varDistributionChannelID,
              int varPenaltyAmount,
              bool varIsTrustedCustomer,
              DateTime varTransactionDate,
              byte varCurrencyID,
              decimal varExchangeRate,
              int varSalesPersonID,
              int varEmployeeDeductionAccountDefinationID,
              int varPageOrganizationUnitID

           )
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TInvoiceReceipt();
            BL_SalesDistribution.SalesDistribution.Initialize_ClsSD_MCommissionGroup();
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();
            BL_Account.Account.Initialize_ClsPM_ACC_TProcessEmployeePaymentReceipt();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_Account.Account.Initialize_ClsPM_ACC_TProcessEmployeePaymentReceipt();

            byte varOutPutSituationID = BL_Account.Account.clsRM_ACC_TInvoiceReceipt.Check_For_RM_ACC_TInvoiceReceipt_Bulk(Session, varInvoiceReceiptID, varInvoiceReceiptReferenceID, varSalesPersonID, varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocReferenceID, varRefDocDetailID, varRefDocAmount, varAmount, varBalanceAmount, Convert.ToByte(BL_Common.Common.Enum_SituationID.One));

            if (varOutPutSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive;
            }
            if (varOutPutSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Two))
            {
                return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySix;
            }
            if (varOutPutSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Three))
            {
                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_SalesPesron_ForInvoice;
            }


            // commission/penalty related

            //if (varRefDocSoftwaresubcomponentID == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice) || varRefDocSoftwaresubcomponentID == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice) || varRefDocSoftwaresubcomponentID == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSale))
            //{
            //    if (varSalesOrganizationID != 0 && varDistributionChannelID != 0)
            //    {
            //        // check for system config parent commission group id..

            //        int varParentCommissionGroupID = 0, varCommissionGroupID = 0;
            //        byte varCommissionDependancyID = 0;
            //        bool varIsCommissionOnCollection, varIsCommissionOfCollectionDaysWithDueDate;
            //        BL_SalesDistribution.SalesDistribution.ClsSD_MCommissionGroup.Get_CommissionGroupDetail(Session, varRefDocReferenceID, varCompanyID, varSalesOrganizationID, varDistributionChannelID, varTransactionDate, out varParentCommissionGroupID, out varCommissionGroupID, out varCommissionDependancyID, out varIsCommissionOnCollection, out varIsCommissionOfCollectionDaysWithDueDate);
            //        if (varParentCommissionGroupID == 0)
            //        {
            //            return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CommissionGroup_NotPresent_In_System_Configuration;
            //        }
            //        //check for commission
            //        if (varParentCommissionGroupID != 0 && varPenaltyAmount == 0 && varIsTrustedCustomer == false)
            //        {
            //            if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCommissionAccountDefination), varParentCommissionGroupID, varRefDocReferenceID, objLogin_Information.LoginFinancialYearID, varCompanyID, 0, 0, Convert.ToByte(objLogin_Information.LocalCurrencyID), 0, varTransactionDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.commission_sale, Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Debit), Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
            //            {
            //                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Debit_CommissionGroup_Account;
            //            }
            //            if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCommissionAccountDefination), varParentCommissionGroupID, varRefDocReferenceID, objLogin_Information.LoginFinancialYearID, varCompanyID, 0, 0, Convert.ToByte(objLogin_Information.LocalCurrencyID), 0, varTransactionDate, (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.commission_sale, Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Credit), Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
            //            {
            //                return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Credit_CommissionGroup_Account;
            //            }
            //        }
            //    }
            //}
            if (varRefDocSoftwaresubcomponentID == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction))
            {
                if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MEmployeeDeductionAccountDefination, varEmployeeDeductionAccountDefinationID, varRefDocReferenceID, objLogin_Information.LoginFinancialYearID, varCompanyID, 0, 0, varCurrencyID, 0, varTransactionDate, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySeven;
                }
            }
            if (varRefDocSoftwaresubcomponentID == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt))
            {
                varOutPutSituationID = 0;
                varOutPutSituationID = BL_Account.Account.clsPM_ACC_TProcessEmployeePaymentReceipt.Check_PM_acc_TProcessEmployeePaymentReceipt_Account(Session, varRefDocReferenceID, varTransactionDate, varRefDocID, varRefDocSoftwaresubcomponentID, varRefDocReferenceID, varCurrencyID, varExchangeRate, 0);
                {
                    if (varOutPutSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forty;
                    }
                    if (varOutPutSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Two))
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySeven;
                    }
                    if (varOutPutSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Three))
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyOne;
                    }
                    if (varOutPutSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Four))
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyTwo;
                    }
                    if (varOutPutSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Five))
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyThree;
                    }
                    if (varOutPutSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Six))
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyFour;
                    }
                    if (varOutPutSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Seven))
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyFive;
                    }
                }
            }

            return 0;
        }


        #endregion

        #region PM_ACC_TEmployeeEarning

        [WebMethod]
        public int PM_ACC_TEmployeeEarning_Insert
            (
                int varOrganizationUnitID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varEmployeeID,
                int varEmployeeEarningAccountDefinationID,
                string varProcessedReversalTransactionNumber,
                decimal varOpeningAmount,
                decimal varEarningAmount,
                byte varNumberOfInstallment,
                decimal varInstallmentAmount,
                byte varPaymentReceiptRouteID,
                int varBankDetailID,
                int varCashDetailID,
                byte varPaymentReceiptModeID,
                DateTime varPaymentDueDate,
                string varInstrumentNumber,
                DateTime varInstrumentDate,
                decimal varBankCharges,
                string varRemark,
                string varReversalRemark,
                string varProcessedReversalRemark,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                DataSet SQL_MyDataSet_CostCenterDetail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                out string varEmployeeEarningTransactionNumber,
                out int varEmployeeEarningID,
                out int varEmployeeEarningReferenceID)
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TEmployeeEarning();
            return BL_Account.Account.ClsPM_ACC_TEmployeeEarning.Insert(Session, varOrganizationUnitID, varStatusID, varNumberingsystemID, varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varEmployeeID,
            varEmployeeEarningAccountDefinationID, varProcessedReversalTransactionNumber, varOpeningAmount, varEarningAmount, varNumberOfInstallment, varInstallmentAmount, varPaymentReceiptRouteID, varBankDetailID, varCashDetailID, varPaymentReceiptModeID,
            varPaymentDueDate, varInstrumentNumber, varInstrumentDate, varBankCharges, varRemark, varReversalRemark, varProcessedReversalRemark, varAutomaticNumberingSystem, varIsAuthorize, SQL_MyDataSet_CostCenterDetail_Information, SQL_MyDataSet_LanguageSetting_Information, out varEmployeeEarningTransactionNumber, out varEmployeeEarningID,
            out varEmployeeEarningReferenceID);
        }

        [WebMethod]
        public int PM_ACC_TEmployeeEarning_Update
            (
                int varEmployeeEarningID,
                int varReferenceID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varEmployeeID,
                int varEmployeeEarningAccountDefinationID,
                decimal varOpeningAmount,
                decimal varEarningAmount,
                byte varNumberOfInstallment,
                decimal varInstallmentAmount,
                byte varPaymentReceiptRouteID,
                int varBankDetailID,
                int varCashDetailID,
                byte varPaymentReceiptModeID,
                DateTime varPaymentDueDate,
                string varInstrumentNumber,
                DateTime varInstrumentDate,
                decimal varBankCharges,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                bool varIsProcessed,
                DataSet SQL_MyDataSet_CostCenterDetail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information)
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TEmployeeEarning();
            return BL_Account.Account.ClsPM_ACC_TEmployeeEarning.Update(Session, varEmployeeEarningID, varReferenceID, varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varEmployeeID, varEmployeeEarningAccountDefinationID,
            varOpeningAmount, varEarningAmount, varNumberOfInstallment, varInstallmentAmount, varPaymentReceiptRouteID, varBankDetailID, varCashDetailID, varPaymentReceiptModeID, varPaymentDueDate, varInstrumentNumber, varInstrumentDate, varBankCharges, varRemark, varAutomaticNumberingSystem, varIsAuthorize, varIsProcessed, SQL_MyDataSet_CostCenterDetail_Information, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PM_ACC_TEmployeeEarning_Search
        (
                int varOrganizationUnitID,
                int varEmployeeEarningID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varEmployeeID,
                int varEmployeeEarningAccountDefinationID,
                DateTime varReversalTransactionDate,
                string varProcessedReversalTransactionNumber,
                DateTime varProcessedReversalTransactionDate,
                decimal varEarningAmount,
                byte varNumberOfInstallment,
                byte varPaymentReceiptRouteID,
                int varBankDetailID,
                int varCashDetailID,
                byte varPaymentReceiptModeID,
                DateTime varPaymentDueDate,
                string varInstrumentNumber,
                DateTime varInstrumentDate,
                string varRemark,
                string varReversalRemark,
                string varProcessedReversalRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TEmployeeEarning();
            return BL_Account.Account.ClsPM_ACC_TEmployeeEarning.Search(Session, varOrganizationUnitID, varEmployeeEarningID, varStatusID, varNumberingsystemID, varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varEmployeeID,
            varEmployeeEarningAccountDefinationID, varReversalTransactionDate, varProcessedReversalTransactionNumber, varProcessedReversalTransactionDate, varEarningAmount, varNumberOfInstallment,
            varPaymentReceiptRouteID, varBankDetailID, varCashDetailID, varPaymentReceiptModeID, varPaymentDueDate, varInstrumentNumber, varInstrumentDate, varRemark, varReversalRemark, varProcessedReversalRemark, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PM_ACC_TEmployeeEarning_QuickSearch
        (
                int varOrganizationUnitID,
                int varEmployeeEarningID,
                int varReferenceID,
                byte varStatusID,
                string varTransactionnumber,
                int varEmployeeID,
                int varEmployeeEarningAccountDefinationID,
                byte varSituationID,
                out SqlDataAdapter returnDataAdapter,
                out DataSet returnDataSet)
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TEmployeeEarning();
            return BL_Account.Account.ClsPM_ACC_TEmployeeEarning.QuickSearch(Session, varOrganizationUnitID, varEmployeeEarningID, varReferenceID, varStatusID, varTransactionnumber, varEmployeeID, varEmployeeEarningAccountDefinationID, varSituationID, out returnDataAdapter, out returnDataSet);
        }

        [WebMethod]
        public byte PM_ACC_TEmployeeEarning_SavingValidations
            (
               int varCompanyID,
               int varOrganizationUnitID,
               int varEmployeeID,
               int varEmployeeEarningAccountDefinationID,
               int varFinancialYearID,
               byte varStatusID,
               byte varPaymentRoute,
               int varBankID,
               int varCashID,
               int varEmployeeEarningID,
               int varReferenceID,
               byte varCurrencyID,
               DateTime varTransactionDate,
               decimal varNumberOfInstallments,
               decimal varBankCharges,
               int varPageOrganizationUnitID
            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MCompany();
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            // BL_HR.HR.Initialize_ClsHR_MEmployee();
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MEmployee();
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();
            BL_Account.Account.Initialize_ClsFI_ACC_MBankDetails();
            BL_Account.Account.Initialize_ClsPM_ACC_TEmployeeEarning();
            BL_Account.Account.Initialize_ClsFI_ACC_TBankReconciliation();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (varCompanyID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MCompany.Check_Admin_MCompany_Deactivate(varCompanyID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company;
                }
            }
            if (varOrganizationUnitID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_LO_morganizationunit_deactivate(varOrganizationUnitID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit;
                }
            }
            if (varEmployeeID != 0)
            {
                bool varValid = false;
                byte varOutputSituationID = 0;
                if (BL_ProductionPlanning.ProductionPlanning.ClsPP_MEmployee.Check_HR_MEmployee_Valid(Session, varEmployeeID, varCompanyID, varOrganizationUnitID, 0, 0, 0, 0, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.One), out varValid, out varOutputSituationID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    if (varValid == false)
                    {
                        switch (varOutputSituationID)
                        {
                            case (byte)BL_Common.Common.Enum_SituationID.One:
                                {
                                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_Seperated;
                                }
                        }
                    }
                }

                if (BL_ProductionPlanning.ProductionPlanning.ClsPP_MEmployee.Check_HR_MEmployee_Valid(Session, varEmployeeID, varCompanyID, 0, 0, 0, 0, 0, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two), out varValid, out varOutputSituationID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    if (varValid == false)
                    {
                        switch (varOutputSituationID)
                        {
                            case (byte)BL_Common.Common.Enum_SituationID.Two:
                                {
                                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotAssigned;
                                }
                        }
                    }
                }
            }

            if (varBankID != 0)
            {
                if (BL_Account.Account.ClsFI_ACC_MBankDetails.Check_FI_ACC_MBankDetail_Deactivate(varBankID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Bank;
                }
            }

            if (varStatusID == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Process))
            {
                if (BL_Account.Account.ClsPM_ACC_TEmployeeEarning.Check_PM_ACC_TEmployeeEarning(varEmployeeEarningID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) == false)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree;
                }

                if (varNumberOfInstallments > 1)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour;
                }

                if (varEmployeeEarningAccountDefinationID != 0)
                {
                    if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MEmployeeEarningAccountDefination), varEmployeeEarningAccountDefinationID, varReferenceID, varFinancialYearID, varCompanyID, 0, varOrganizationUnitID, varCurrencyID, 0, varTransactionDate, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo;
                    }
                }

                if (varPaymentRoute == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
                {
                    if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition), varBankID, varReferenceID, varFinancialYearID, varCompanyID, 0, varOrganizationUnitID, varCurrencyID, 0, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Bank), 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty;
                    }

                    if (varBankCharges != 0)
                    {
                        if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition), varBankID, varReferenceID, varFinancialYearID, varCompanyID, 0, varOrganizationUnitID, varCurrencyID, 0, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Bank_charge), 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                        {
                            return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine;
                        }
                    }
                }
                else
                {
                    if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition), varCashID, varReferenceID, varFinancialYearID, varCompanyID, 0, varOrganizationUnitID, varCurrencyID, 0, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Cash), 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne;
                    }
                }
            }

            if (varStatusID == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse))
            {
                if (BL_Account.Account.ClsPM_ACC_TEmployeeEarning.Check_PM_ACC_TEmployeeEarning(varEmployeeEarningID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == false)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive;
                }
            }

            if (varStatusID == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse_Process))
            {
                if (BL_Account.Account.ClsPM_ACC_TEmployeeEarning.Check_PM_ACC_TEmployeeEarning(varEmployeeEarningID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Three)) == false)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix;
                }
                //if (BL_Account.Account.ClsFI_ACC_TBankReconciliation.Check_FI_ACC_TBankReconciliation(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TEmployeeEarning), varEmployeeEarningID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) == true)
                //{
                //    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Reference_Found_For_Invoice_Reverse;
                //}

            }

            return 0;
        }


        #endregion

        #region RM_ACC_TEmployeeDeduction

        [WebMethod]
        public int RM_ACC_TEmployeeDeduction_Insert
            (
                int varOrganizationUnitID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varEmployeeID,
                int varEmployeeDeductionAccountDefinationID,
                string varReversalTransactionNumber,
                string varProcessedReversalTransactionNumber,
                decimal varOpeningAmount,
                decimal varDeductionAmount,
                byte varNumberOfInstallment,
                decimal varInstallmentAmount,
                int varEmployeeEarningID,
                int varEmployeeEarningReferenceID,
                byte varPaymentReceiptRouteID,
                int varBankDetailID,
                int varCashDetailID,
                byte varPaymentReceiptModeID,
                DateTime varReceiptDueDate,
                string varInstrumentNumber,
                DateTime varInstrumentDate,
                decimal varBankCharges,
                string varRemark,
                string varReversalRemark,
                string varProcessedReversalRemark,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                DataSet SQL_MyDataSet_CostCenterDetail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                out string varEmployeeDeductionTransactionNumber,
                out int varEmployeeDeductionID,
                out int varEmployeeDeductionReferenceID)
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TEmployeeDeduction();
            return BL_Account.Account.ClsRM_ACC_TEmployeeDeduction.Insert(Session, varOrganizationUnitID, varStatusID, varNumberingsystemID, varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varEmployeeID,
            varEmployeeDeductionAccountDefinationID, varReversalTransactionNumber, varProcessedReversalTransactionNumber, varOpeningAmount, varDeductionAmount, varNumberOfInstallment, varInstallmentAmount, varEmployeeEarningID, varEmployeeEarningReferenceID, varPaymentReceiptRouteID, varBankDetailID, varCashDetailID, varPaymentReceiptModeID, varReceiptDueDate,
            varInstrumentNumber, varInstrumentDate, varBankCharges, varRemark, varReversalRemark, varProcessedReversalRemark, varAutomaticNumberingSystem, varIsAuthorize, SQL_MyDataSet_CostCenterDetail_Information, SQL_MyDataSet_LanguageSetting_Information, out varEmployeeDeductionTransactionNumber, out varEmployeeDeductionID, out varEmployeeDeductionReferenceID);
        }

        [WebMethod]
        public int RM_ACC_TEmployeeDeduction_Update
            (
                int varEmployeeDeductionID,
                int varReferenceID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varEmployeeID,
                int varEmployeeDeductionAccountDefinationID,
                decimal varOpeningAmount,
                decimal varDeductionAmount,
                byte varNumberOfInstallment,
                decimal varInstallmentAmount,
                int varEmployeeEarningID,
                int varEmployeeEarningReferenceID,
                byte varPaymentReceiptRouteID,
                int varBankDetailID,
                int varCashDetailID,
                byte varPaymentReceiptModeID,
                DateTime varReceiptDueDate,
                string varInstrumentNumber,
                DateTime varInstrumentDate,
                decimal varBankCharges,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                bool varIsProcessed,
                DataSet SQL_MyDataSet_CostCenterDetail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information)
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TEmployeeDeduction();
            return BL_Account.Account.ClsRM_ACC_TEmployeeDeduction.Update(Session, varEmployeeDeductionID, varReferenceID, varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varEmployeeID, varEmployeeDeductionAccountDefinationID,
            varOpeningAmount, varDeductionAmount, varNumberOfInstallment, varInstallmentAmount, varEmployeeEarningID, varEmployeeEarningReferenceID, varPaymentReceiptRouteID, varBankDetailID, varCashDetailID, varPaymentReceiptModeID, varReceiptDueDate, varInstrumentNumber, varInstrumentDate, varBankCharges, varRemark, varAutomaticNumberingSystem, varIsAuthorize, varIsProcessed, SQL_MyDataSet_CostCenterDetail_Information, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful RM_ACC_TEmployeeDeduction_Search
        (
                int varOrganizationUnitID,
                int varEmployeeDeductionID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varEmployeeID,
                int varEmployeeDeductionAccountDefinationID,
                string varReversalTransactionNumber,
                DateTime varReversalTransactionDate,
                string varProcessedReversalTransactionNumber,
                DateTime varProcessedReversalTransactionDate,
                decimal varDeductionAmount,
                byte varNumberOfInstallment,
                byte varPaymentReceiptRouteID,
                int varBankDetailID,
                int varCashDetailID,
                byte varPaymentReceiptModeID,
                DateTime varReceiptDueDate,
                string varInstrumentNumber,
                DateTime varInstrumentDate,
                string varRemark,
                string varReversalRemark,
                string varProcessedReversalRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TEmployeeDeduction();
            return BL_Account.Account.ClsRM_ACC_TEmployeeDeduction.Search(Session, varOrganizationUnitID, varEmployeeDeductionID, varStatusID, varNumberingsystemID, varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varEmployeeID,
            varEmployeeDeductionAccountDefinationID, varReversalTransactionNumber, varReversalTransactionDate, varProcessedReversalTransactionNumber, varProcessedReversalTransactionDate, varDeductionAmount, varNumberOfInstallment,
            varPaymentReceiptRouteID, varBankDetailID, varCashDetailID, varPaymentReceiptModeID, varReceiptDueDate, varInstrumentNumber, varInstrumentDate, varRemark, varReversalRemark, varProcessedReversalRemark, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful RM_ACC_TEmployeeDeduction_QuickSearch
        (
                int varOrganizationUnitID,
                int varEmployeeDeductionID,
                int varReferenceID,
                byte varStatusID,
                string varTransactionnumber,
                int varEmployeeID,
                byte varSituationID,
                out SqlDataAdapter returnDataAdapter,
                out DataSet returnDataSet)
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TEmployeeDeduction();
            return BL_Account.Account.ClsRM_ACC_TEmployeeDeduction.QuickSearch(Session, varOrganizationUnitID, varEmployeeDeductionID, varReferenceID, varStatusID, varTransactionnumber, varEmployeeID, varSituationID, out returnDataAdapter, out returnDataSet);
        }

        [WebMethod]
        public byte RM_ACC_TEmployeeDeduction_SavingValidations
            (
               int varCompanyID,
               int varOrganizationUnitID,
               int varEmployeeID,
               int varEmployeeDeductionAccountDefinationID,
               int varFinancialYearID,
               byte varStatusID,
               byte varReceiptRoute,
               int varBankID,
               int varCashID,
               int varEmployeeDeductionID,
               int varReferenceID,
               int varEmployeeEarningID,
               int varEmployeeEarningReferenceID,
               decimal varAmount,
               byte varCurrencyID,
               DateTime varTransactionDate,
               decimal varNumberOfInstallments,
               decimal varBankCharges,
               int varPageOrganizationUnitID
            )
        {
            BL_Admin.Admin.Initialize_ClsAdmin_MCompany();
            BL_Admin.Admin.Initialize_ClsAdmin_MOrganizationUnit();
            BL_ProductionPlanning.ProductionPlanning.Initialize_ClsPP_MEmployee();
            BL_Account.Account.Initialize_ClsACC_MGeneralLedgerAccount();
            BL_Account.Account.Initialize_ClsFI_ACC_MBankDetails();
            BL_Account.Account.Initialize_ClsRM_ACC_TEmployeeDeduction();

            if (varCompanyID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MCompany.Check_Admin_MCompany_Deactivate(varCompanyID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company;
                }
            }
            if (varOrganizationUnitID != 0)
            {
                if (BL_Admin.Admin.ClsAdmin_MOrganizationUnit.Check_LO_morganizationunit_deactivate(varOrganizationUnitID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit;
                }
            }
            if (varEmployeeID != 0)
            {
                bool varValid = false;
                byte varOutputSituationID = 0;
                if (BL_ProductionPlanning.ProductionPlanning.ClsPP_MEmployee.Check_HR_MEmployee_Valid(Session, varEmployeeID, varCompanyID, varOrganizationUnitID, 0, 0, 0, 0, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.One), out varValid, out varOutputSituationID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    if (varValid == false)
                    {
                        switch (varOutputSituationID)
                        {
                            case (byte)BL_Common.Common.Enum_SituationID.One:
                                {
                                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_Seperated;
                                }
                        }
                    }
                }

                if (BL_ProductionPlanning.ProductionPlanning.ClsPP_MEmployee.Check_HR_MEmployee_Valid(Session, varEmployeeID, varCompanyID, 0, 0, 0, 0, 0, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two), out varValid, out varOutputSituationID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    if (varValid == false)
                    {
                        switch (varOutputSituationID)
                        {
                            case (byte)BL_Common.Common.Enum_SituationID.Two:
                                {
                                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotAssigned;
                                }
                        }
                    }
                }
            }

            if (varBankID != 0)
            {
                if (BL_Account.Account.ClsFI_ACC_MBankDetails.Check_FI_ACC_MBankDetail_Deactivate(varBankID) == true)
                {
                    return (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Bank;
                }
            }

            if (varStatusID == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Process))
            {
                if (BL_Account.Account.ClsRM_ACC_TEmployeeDeduction.Check_RM_ACC_TEmployeeDeduction(varEmployeeDeductionID, varReferenceID, varEmployeeEarningID, varEmployeeEarningReferenceID, varAmount, Convert.ToByte(BL_Common.Common.Enum_SituationID.Three)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.Three))
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree;
                }

                if (varNumberOfInstallments > 1)
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour;
                }

                if (varEmployeeDeductionAccountDefinationID != 0)
                {
                    if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MEmployeeDeductionAccountDefination), varEmployeeDeductionAccountDefinationID, varReferenceID, varFinancialYearID, varCompanyID, 0, varOrganizationUnitID, varCurrencyID, 0, varTransactionDate, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo;
                    }
                }

                if (varReceiptRoute == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
                {
                    if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition), varBankID, varReferenceID, varFinancialYearID, varCompanyID, 0, varOrganizationUnitID, varCurrencyID, 0, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Bank), Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Debit), Convert.ToByte(BL_Common.Common.Enum_SituationID.One), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty;
                    }
                    if (varBankCharges != 0)
                    {
                        if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition), varBankID, varReferenceID, varFinancialYearID, varCompanyID, 0, varOrganizationUnitID, varCurrencyID, 0, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Bank_charge), 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                        {
                            return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirty;
                        }
                    }
                }
                else
                {
                    if (BL_Account.Account.ClsACC_MGeneralLedgerAccount.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition), varCashID, varReferenceID, varFinancialYearID, varCompanyID, 0, varOrganizationUnitID, varCurrencyID, 0, varTransactionDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Cash), Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Debit), Convert.ToByte(BL_Common.Common.Enum_SituationID.None), varPageOrganizationUnitID) != Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                    {
                        return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne;
                    }
                }
            }


            if (varStatusID == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse))
            {
                if (BL_Account.Account.ClsRM_ACC_TEmployeeDeduction.Check_RM_ACC_TEmployeeDeduction(varEmployeeDeductionID, varReferenceID, varEmployeeEarningID, varEmployeeEarningReferenceID, varAmount, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.Three))
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive;
                }
            }


            if (varEmployeeEarningID != 0 && varEmployeeEarningReferenceID != 0)
            {
                if (BL_Account.Account.ClsRM_ACC_TEmployeeDeduction.Check_RM_ACC_TEmployeeDeduction(varEmployeeDeductionID, varReferenceID, varEmployeeEarningID, varEmployeeEarningReferenceID, varAmount, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix;
                }

                if (BL_Account.Account.ClsRM_ACC_TEmployeeDeduction.Check_RM_ACC_TEmployeeDeduction(varEmployeeDeductionID, varReferenceID, varEmployeeEarningID, varEmployeeEarningReferenceID, varAmount, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.Two))
                {
                    return (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven;
                }
            }

            return 0;
        }


        [WebMethod]
        public string RM_ACC_TEmployeeDeduction_SavingValidations_Reverse
            (
               int varEmployeeDeductionID,
               int varReferenceID
            )
        {

            BL_Account.Account.Initialize_ClsFI_ACC_TBankReconciliation();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            return BL_Account.Account.ClsFI_ACC_TBankReconciliation.Check_FI_ACC_TBankReconciliation(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction), varEmployeeDeductionID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two));
        }


        #endregion

        #region FI_ACC_MContractTypeAccountDefination

        [WebMethod]
        public int FI_ACC_MContractTypeAccountDefination_Insert
            (
                string varCode,
                string varDescription,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                out string varContractTypeAccountDefinationCode)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MContractTypeAccountDefination();
            return BL_Account.Account.ClsFI_ACC_MContractTypeAccountDefination.Insert(Session, varCode, varDescription, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, out varContractTypeAccountDefinationCode);
        }

        [WebMethod]
        public int FI_ACC_MContractTypeAccountDefination_Update
            (
                int varContractTypeAccountDefinationID,
                string varCode,
                string varDescripiton,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MContractTypeAccountDefination();
            return BL_Account.Account.ClsFI_ACC_MContractTypeAccountDefination.Update(Session, varContractTypeAccountDefinationID, varCode, varDescripiton, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information);
        }

        [WebMethod]
        public int FI_ACC_MContractTypeAccountDefination_Delete
            (int varEmployeeLoanDefinitionCodeID)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MContractTypeAccountDefination();
            return BL_Account.Account.ClsFI_ACC_MContractTypeAccountDefination.Delete(varEmployeeLoanDefinitionCodeID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_MContractTypeAccountDefination_Search
            (
            string varCode,
            string varDescription,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter)
        {

            BL_Account.Account.Initialize_ClsFI_ACC_MContractTypeAccountDefination();
            return BL_Account.Account.ClsFI_ACC_MContractTypeAccountDefination.Search(Session, varCode, varDescription, out returnDataSet, out returnDataAdapter);

        }

        [WebMethod]
        public DataSet FI_ACC_MContractTypeAccountDefination_Search_Detail_Information
            (int varContractTypeAccountDefinationDetailID,
             int varContractTypeAccountDefinationID
            )
        {
            DataSet Sql_MyDataSet;
            BL_Account.Account.Initialize_ClsFI_ACC_MContractTypeAccountDefination();
            Sql_MyDataSet = BL_Account.Account.ClsFI_ACC_MContractTypeAccountDefination.Search_Detail_Information(Session, varContractTypeAccountDefinationDetailID, varContractTypeAccountDefinationID);
            return Sql_MyDataSet;
        }



        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_MContractTypeAccountDefination_QuickSearch
            (
                string varCodeDescription,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MContractTypeAccountDefination();
            return BL_Account.Account.ClsFI_ACC_MContractTypeAccountDefination.QuickSearch(Session, varCodeDescription, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        #endregion

        #region PM_ACC_TSundryPayment_Bulk

        [WebMethod]
        public int PM_ACC_TSundryPayment_Insert_Bulk
            (
                int varLoginOrganizationUnitID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varSalesPersonEmployeeID,
                byte varcurrencyID,
                decimal varPayAmount,
                decimal varExchangeRate,
                byte varPaymentReceiptRouteID,
                int varBankDetail,
                int varCashDetail,
                byte varPaymentReceiptModeID,
                DateTime varPaymentDueDate,
                 string varInstrumentNumber,
                DateTime varInstrumentDate,
                decimal varAdjustmentAmount,
                decimal varTotalDiscountAmount,
                decimal varBankCharges,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                bool varIsProcess,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information_Detail,
                DataSet SQL_MyDataSet_CostCenterDetail_Information,
                out string varSundryPaymentTransactionNumber
                )
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TSundryPayment();
            return BL_Account.Account.ClsPM_ACC_TSundryPayment.Sundry_Payment_Bulk_Insert(Session, varLoginOrganizationUnitID, varStatusID, varNumberingsystemID, varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varSalesPersonEmployeeID, varcurrencyID, varPayAmount, varExchangeRate, varPaymentReceiptRouteID,
                varBankDetail, varCashDetail, varPaymentReceiptModeID, varPaymentDueDate, varInstrumentNumber, varInstrumentDate, varAdjustmentAmount, varTotalDiscountAmount, varBankCharges, varRemark, varAutomaticNumberingSystem, varIsAuthorize, varIsProcess, SQL_MyDataSet_Detail_Information,
                SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_LanguageSetting_Information_Detail, SQL_MyDataSet_CostCenterDetail_Information, out varSundryPaymentTransactionNumber);//SQL_MyDataSet_Detail_Information
        }

        [WebMethod]
        public int PM_ACC_TSundryPayment_Update_Bulk
            (
                int varSundryPaymentID,
                int varReferenceID,
                string varTransactionnumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varSalesPersonEmployeeID,
                byte varCurrencyID,
                decimal varExchangeRate,
                decimal varPayAmount,
                byte varPaymentReceiptRouteID,
                int varBankDetail,
                int varCashDetail,
                byte varPaymentReceiptModeID,
                DateTime varPaymentDueDate,
                string varInstrumentNumber,
                DateTime varInstrumentDate,
                decimal varAdjustmentAmount,
                decimal varTotalDiscountAmount,
                decimal varBankCharges,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                bool varIsProcess,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information_Detail,
                DataSet SQL_MyDataSet_CostCenterDetail_Information
                )//,DataSet SQL_MyDataSet_Detail_Information)
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TSundryPayment();
            return BL_Account.Account.ClsPM_ACC_TSundryPayment.Sundry_Payment_Bulk_Update(Session, varSundryPaymentID, varReferenceID, varTransactionnumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varSalesPersonEmployeeID, varCurrencyID, varExchangeRate, varPayAmount, varPaymentReceiptRouteID, varBankDetail, varCashDetail, varPaymentReceiptModeID, varPaymentDueDate, varInstrumentNumber, varInstrumentDate, varAdjustmentAmount, varTotalDiscountAmount, varBankCharges, varRemark, varAutomaticNumberingSystem, varIsAuthorize, varIsProcess, SQL_MyDataSet_Detail_Information,
            SQL_MyDataSet_LanguageSetting_Information, SQL_MyDataSet_LanguageSetting_Information_Detail, SQL_MyDataSet_CostCenterDetail_Information);
        }

        [WebMethod]
        public int Sundry_Payment_Bulk_Delete
            (int varSundryPaymentID,
                int varReferenceID)
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TSundryPayment();
            return BL_Account.Account.ClsPM_ACC_TSundryPayment.Sundry_Payment_Bulk_Delete(varSundryPaymentID, varReferenceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PM_ACC_TSundryPayment_Search_Bulk
        (
                int varLoginOrganizationUnitID,
                int varSundryPaymentID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                DateTime varReversalTransactionDate,
                string varProcessedReversalTransactionNumber,
                DateTime varProcessedReversalTransactionDate,
                int varSalesPersonEmployeeID,
                byte varCurrencyID,
                byte varPaymentReceiptRouteID,
                int varBankDetailID,
                int varCashDetailID,
                byte varPaymentReceiptModeID,
                DateTime varPaymentDueDate,
                string varInstrumentNumber,
                DateTime varInstrumentDate,
                string varRemark,
                string varReversalRemark,
                string varProcessReversalRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
           )
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TSundryPayment();
            return BL_Account.Account.ClsPM_ACC_TSundryPayment.Sundry_Payment_Bulk_Search(Session, varLoginOrganizationUnitID, varSundryPaymentID, varStatusID, varNumberingsystemID, varTransactionNumber,
             varTransactionDate, varReferenceEntryNumber, varEntryDate, varReversalTransactionDate, varProcessedReversalTransactionNumber, varProcessedReversalTransactionDate, varSalesPersonEmployeeID, varCurrencyID, varPaymentReceiptRouteID,
            varBankDetailID, varCashDetailID, varPaymentReceiptModeID, varPaymentDueDate, varInstrumentNumber, varInstrumentDate, varRemark, varReversalRemark, varProcessReversalRemark, out returnDataSet, out returnDataAdapter);
        }
        [WebMethod]
        public DataSet Search_Detail_Information_Bulk
            (
            int varSundryPaymentDetailID,
            int varReferenceID,
            int varSundryPaymentID)
        {
            DataSet Sql_MyDataSet;
            BL_Account.Account.Initialize_ClsPM_ACC_TSundryPayment();
            Sql_MyDataSet = BL_Account.Account.ClsPM_ACC_TSundryPayment.Search_Detail_Information_Bulk(Session, varSundryPaymentDetailID, varReferenceID, varSundryPaymentID);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PM_ACC_TSundryPayment_bulk_QuickSearch
        (
                int varCompanyID,
                int varOrganizationUnitID,
                int varSundryPaymentID,
                byte varStatusID,
                string varTransactionnumber,
                byte varSituationID,
                out SqlDataAdapter returnDataAdapter,
                out DataSet returnDataSet)
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TSundryPayment();
            return BL_Account.Account.ClsPM_ACC_TSundryPayment.Bulk_QuickSearch(Session, varCompanyID, varOrganizationUnitID, varSundryPaymentID, varStatusID, varTransactionnumber, varSituationID, out returnDataAdapter, out returnDataSet);
        }
        #endregion


        [WebMethod]

        public int Miscellaneous_Account_Defination(short varCreatedbyID, short varModifyByID, DataSet SQL_MyDataSet_Detail_Information)
        {
            BL_Account.Account.Initialize_ClsFI_ACC_MEmployeedeductionAccountDefination();
            return BL_Account.Account.ClsFI_ACC_MEmployeedeductionAccountDefination.Miscellaneous_Account_Defination(Session, varCreatedbyID, varModifyByID, SQL_MyDataSet_Detail_Information);
        }


        [WebMethod]
        public DataSet Miscellaneous_Account_Defination_SearchDetail(int varLoginUserId, int varLoginCompanyId,int varOrganizationUnitId)
        {
            DataSet Sql_MyDataSet;
            BL_Account.Account.Initialize_ClsFI_ACC_MEmployeedeductionAccountDefination();
            Sql_MyDataSet = BL_Account.Account.ClsFI_ACC_MEmployeedeductionAccountDefination.Search_Miscellaneous_Account_Defination(varLoginUserId, varLoginCompanyId, varOrganizationUnitId);
            return Sql_MyDataSet;
        }




        [WebMethod]
        public int PerformanceBonus_Payment_Insert
            (
                int varOrganizationUnitID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                decimal varAmount,
                string varRemark,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,

                bool varAuthorize,
                string varSelectedMonth,
                string varSelectedYear,
                byte varPaymentReceiptRouteID,
                byte varPaymentReceiptModeID,
                int varBankDetailID,
                int varCashDetailID,
                string varInstrumentNumber,
                DateTime varInstrumentDate,
                byte varCurrencyID,
                decimal varExchangeRate,
                DateTime varFromDate,
                DateTime varToDate,
                out string varProcessEmployeePaymentReceiptTransactionNumber,
                out int varProcessEmployeePaymentReceiptID,
                out int varProcessEmployeePaymentReceiptReferenceID
                )
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TProcessEmployeePaymentReceipt();
            return BL_Account.Account.clsPM_ACC_TProcessEmployeePaymentReceipt.PerformanceBonus_Payment_Insert(Session, varOrganizationUnitID, varStatusID, varNumberingsystemID,
                varTransactionNumber, varTransactionDate, varReferenceEntryNumber, varEntryDate, varAmount, varRemark,
                varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information, varAuthorize, varSelectedMonth,
                varSelectedYear, varPaymentReceiptRouteID, varPaymentReceiptModeID, varBankDetailID, varCashDetailID, varInstrumentNumber,
                varInstrumentDate, varCurrencyID, varExchangeRate, varFromDate,
                 varToDate, out varProcessEmployeePaymentReceiptTransactionNumber,
                out varProcessEmployeePaymentReceiptID, out varProcessEmployeePaymentReceiptReferenceID);
        }

        [WebMethod]
        public int PerformanceBonus_Payment_Update
           (
               int varProcessEmployeePaymentReceiptID,
               int varReferenceID,
               string varTransactionNumber,
               DateTime varTransactiondate,
               string varReferenceEntryNumber,
               DateTime varEntryDate,
               decimal varAmount,
               string varRemark,
               bool varAutomaticNumberingSystem,
               bool varAuthorize,
               bool varUpdateReferenceData,
               string varSelectedMonth,
               string varSelectedYear,
               byte varPaymentReceiptRouteID,
               byte varPaymentReceiptModeID,
               int varBankDetailID,
               int varCashDetailID,
               string varInstrumentNumber,
               DateTime varInstrumentDate,
               byte varCurrencyID,
               decimal varExchangeRate,
               DateTime varFromDate,
                DateTime varToDate,
               DataSet SQL_MyDataSet_Detail_Information,
               DataSet SQL_MyDataSet_LanguageSetting_Information
           //DataSet SQL_MyDataSet_EarningRelated_Information,
           //DataSet SQL_MyDataSet_DeductionRelated_Information,
           //DataSet SQL_MyDataSet_ShiftOTRelated_Information,
           //DataSet SQL_MyDataSet_ShiftDeductionRelated_Information,
           //DataSet SQL_MyDataSet_CommissionRelated_Information,
           //DataSet SQL_MyDataSet_PenaltyRelated_Information,
           //DataSet SQL_MyDataSet_CostCenterDetail_Information,
           //int varEmployeeCategoryID
           )
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TProcessEmployeePaymentReceipt();
            return BL_Account.Account.clsPM_ACC_TProcessEmployeePaymentReceipt.PerformanceBonus_Payment_Update(Session, varProcessEmployeePaymentReceiptID,
                varReferenceID, varTransactionNumber, varTransactiondate, varReferenceEntryNumber, varEntryDate,
                  varAmount, varRemark,
                varAutomaticNumberingSystem, varAuthorize, varUpdateReferenceData, varSelectedMonth, varSelectedYear, varPaymentReceiptRouteID,
                varPaymentReceiptModeID, varBankDetailID, varCashDetailID, varInstrumentNumber, varInstrumentDate, varCurrencyID,
                varExchangeRate, varFromDate, varToDate, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information
                );
        }
        [WebMethod]
        public int PerformanceBonus_Payment_Delete
          (int varProcessEmployeePaymentReceiptID,
              int varReferenceID)
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TProcessEmployeePaymentReceipt();
            return BL_Account.Account.clsPM_ACC_TProcessEmployeePaymentReceipt.PerformanceBonus_Payment_Delete(varProcessEmployeePaymentReceiptID, varReferenceID);
        }

        [WebMethod]
        public int EmployeeIncentive_Payment_Delete
          (int varProcessEmployeePaymentReceiptID,
              int varReferenceID)
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TProcessEmployeePaymentReceipt();
            return BL_Account.Account.clsPM_ACC_TProcessEmployeePaymentReceipt.EmployeeIncentive_Payment_Delete(varProcessEmployeePaymentReceiptID, varReferenceID);
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PerformanceBonus_Payment_QuickSearch
           (
           int varOrganizationUnitID,
           int varProcessEmployeePaymentReceiptID,
           int varReferenceID,
           byte varStatusID,
           byte varPaymentReceiptID,
           string varTransactionnumber,
           short varRefDocSoftwaresubcomponentID,
           byte varSituationID,
           out DataSet returnDataSet,
           out SqlDataAdapter returnDataAdapter
           )
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TProcessEmployeePaymentReceipt();
            return BL_Account.Account.clsPM_ACC_TProcessEmployeePaymentReceipt.PerformanceBonus_Payment_QuickSearch(Session, varOrganizationUnitID, varProcessEmployeePaymentReceiptID, varReferenceID, varStatusID, varPaymentReceiptID, varTransactionnumber, varRefDocSoftwaresubcomponentID, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Incentive_Payment_QuickSearch
           (
           int varOrganizationUnitID,
           int varProcessEmployeePaymentReceiptID,
           int varReferenceID,
           byte varStatusID,
           byte varPaymentReceiptID,
           string varTransactionnumber,
           short varRefDocSoftwaresubcomponentID,
           byte varSituationID,
           out DataSet returnDataSet,
           out SqlDataAdapter returnDataAdapter
           )
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TProcessEmployeePaymentReceipt();
            return BL_Account.Account.clsPM_ACC_TProcessEmployeePaymentReceipt.HR_TIncentive_Payment_QuickSearch(Session, varOrganizationUnitID, varProcessEmployeePaymentReceiptID, varReferenceID, varStatusID, varPaymentReceiptID, varTransactionnumber, varRefDocSoftwaresubcomponentID, varSituationID, out returnDataSet, out returnDataAdapter);
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PerformanceBonus_Payment_Search_Detail_Information
              (
                    int varProcessEmployeePaymentReceiptDetailID,
                    int varReferenceID,
                    int varProcessEmployeePaymentReceiptID,
                    int varEmployeeID,
                    int varOrganizationUnitID,
                    int varDepartmentID,
                    byte varSituationID,
                    string varSelectedMonth,
                    string varSelectedYear, int varPaymentMode,
                    out DataSet returnDataSet,
                    out SqlDataAdapter returnDataAdapter,
                    DateTime varFromDate,
                    DateTime varToDate, int varLoginUserID
            , int VarLoginCompanyID
              )
        {
            BL_Account.Account.Initialize_ClsPM_ACC_TProcessEmployeePaymentReceipt();
            return BL_Account.Account.clsPM_ACC_TProcessEmployeePaymentReceipt.PerformanceBonus_Payment_Search_Detail_Information(Session, varProcessEmployeePaymentReceiptDetailID, varReferenceID, varProcessEmployeePaymentReceiptID, varEmployeeID, varOrganizationUnitID, varDepartmentID, varSituationID, varSelectedMonth, varSelectedYear,
                varPaymentMode, out returnDataSet, out returnDataAdapter, varFromDate, varToDate,varLoginUserID,VarLoginCompanyID);
        }


        public DataSet Tooltipdetaildata
              (

                int varProcessEmployeePaymentReceiptDetailID,
                int varReferenceID,
                int varProcessEmployeePaymentReceiptID,
                int varEmployeeID,
                int varOrganizationUnitID,
                int varDepartmentID,
                byte varSituationID,
                string varSelectedMonth,
                string varSelectedYear,
                DateTime varFromDate,
                DateTime varToDate
              )
        {
            DataSet Sql_MyDataSet;
            BL_Account.Account.Initialize_ClsPM_ACC_TProcessEmployeePaymentReceipt();
            Sql_MyDataSet = BL_Account.Account.clsPM_ACC_TProcessEmployeePaymentReceipt.Tooltipdetaildata(varProcessEmployeePaymentReceiptDetailID, varReferenceID,
                varProcessEmployeePaymentReceiptID, varEmployeeID, varOrganizationUnitID, varDepartmentID,
                varSituationID, varSelectedMonth, varSelectedYear, varFromDate, varToDate);
            return Sql_MyDataSet;
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PerformanceBonus_Payment_Search
       (
               int varOrganizationUnitID,
               int varProcessEmployeePaymentReceiptID,
               byte varStatusID,
               int varNumberingsystemID,
               string varTransactionNumber,
               DateTime varTransactiondate,
               string varReferenceEntryNumber,
               DateTime varEntryDate,
               DateTime varReversalTransactionDate,
               int varCalendarID,
               int varCalendarDetailID,
               byte varPaymentReceiptID,
               string varRemark,
               string varReversalRemark,
           byte varPaymentReceiptRouteID,
               byte varPaymentReceiptModeID,
               int varBankDetailID,
               int varCashDetailID,
               string varInstrumentNumber,
               DateTime varInstrumentDate,
              byte varCurrencyID,
               out DataSet returnDataSet,
               out SqlDataAdapter returnDataAdapter)
        {

            BL_Account.Account.Initialize_ClsPM_ACC_TProcessEmployeePaymentReceipt();

            return BL_Account.Account.clsPM_ACC_TProcessEmployeePaymentReceipt.PerformanceBonus_Payment_Search(Session, varOrganizationUnitID, varProcessEmployeePaymentReceiptID, varStatusID, varNumberingsystemID, varTransactionNumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, varReversalTransactionDate, varCalendarID, varCalendarDetailID, varPaymentReceiptID, varRemark, varReversalRemark, varPaymentReceiptRouteID, varPaymentReceiptModeID, varBankDetailID, varCashDetailID, varInstrumentNumber, varInstrumentDate, varCurrencyID, out returnDataSet, out returnDataAdapter);

        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful EmployeeIncentive_Payment_Search
       (
               int varOrganizationUnitID,
               int varProcessEmployeePaymentReceiptID,
               byte varStatusID,
               int varNumberingsystemID,
               string varTransactionNumber,
               DateTime varTransactiondate,
               string varReferenceEntryNumber,
               DateTime varEntryDate,
               DateTime varReversalTransactionDate,
               int varCalendarID,
               int varCalendarDetailID,
               byte varPaymentReceiptID,
               string varRemark,
               string varReversalRemark,
           byte varPaymentReceiptRouteID,
               byte varPaymentReceiptModeID,
               int varBankDetailID,
               int varCashDetailID,
               string varInstrumentNumber,
               DateTime varInstrumentDate,
              byte varCurrencyID,
               out DataSet returnDataSet,
               out SqlDataAdapter returnDataAdapter)
        {

            BL_Account.Account.Initialize_ClsPM_ACC_TProcessEmployeePaymentReceipt();

            return BL_Account.Account.clsPM_ACC_TProcessEmployeePaymentReceipt.EmployeeIncentive_Payment_Search(Session, varOrganizationUnitID, varProcessEmployeePaymentReceiptID, varStatusID, varNumberingsystemID, varTransactionNumber, varTransactiondate, varReferenceEntryNumber, varEntryDate, varReversalTransactionDate, varCalendarID, varCalendarDetailID, varPaymentReceiptID, varRemark, varReversalRemark, varPaymentReceiptRouteID, varPaymentReceiptModeID, varBankDetailID, varCashDetailID, varInstrumentNumber, varInstrumentDate, varCurrencyID, out returnDataSet, out returnDataAdapter);

        }
        #region MCreditNoteCategory
        ///start MCreditNoteCategory
        ///
        [WebMethod]
        public int fi_acc_MCreditNoteCategory_Insert
   (
       BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
       byte varLoginLanguageID,
       string varCode,
       string varDescription,
       int varParentCategoryID,
       bool varIsPrimary,
       int varCreatedByID,
       int varModifyByID,
       bool varAutomaticNumberingSystem,
       DataSet SQL_MyDataSet_LanguageSetting_Information,
       string varSelectedSecondaryCategory,
       out int varCategoryID,
       out string varCategoryCode,
       bool varDeactivate)
        {
            BL_Account.Account.Initialize_ClsfI_ACC_MCreditNoteCategory();
            return BL_Account.Account.ClsfI_ACC_MCreditNoteCategory.Insert(Session, (short)varSoftwareSubComponentID, varLoginLanguageID, varCode, varDescription, varParentCategoryID, varIsPrimary,
                varCreatedByID, varModifyByID, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information, varSelectedSecondaryCategory, out varCategoryID, out varCategoryCode, varDeactivate);
        }
        [WebMethod]
        public int fi_acc_MCreditNoteCategory_Update
        (
            BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            int varProductGroupID,
            string varCode,
            string varDescription,
            int varParentCategoryID,
            bool varIsPrimary,
            int varModifyByID,
            bool varAutomaticNumberingSystem,
            DataSet SQL_MyDataSet_LanguageSetting_Information,
            string varSelectedSecondaryCategory,
            bool varDeactivate
        )
        {
            BL_Account.Account.Initialize_ClsfI_ACC_MCreditNoteCategory();
            return BL_Account.Account.ClsfI_ACC_MCreditNoteCategory.Update(Session, (short)varSoftwareSubComponentID, varProductGroupID, varCode, varDescription, varParentCategoryID, varIsPrimary,varModifyByID, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information, varSelectedSecondaryCategory, varDeactivate);
        }

        [WebMethod]
        public int fi_acc_MCreditNoteCategory_Delete
        (int varCategoryID)
        {
            BL_Account.Account.Initialize_ClsfI_ACC_MCreditNoteCategory();
            return BL_Account.Account.ClsfI_ACC_MCreditNoteCategory.Delete(varCategoryID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful fi_acc_MCreditNoteCategory_Search
      (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
          byte varOrganizationLanguageID,
          byte varLoginLanguageID,
          string varCode,
          string varDescription,
          int varParentCategoryID,
          bool varIsPrimary,
          bool varIsLastNode,
          bool varShowAll,
          bool varForQuickSearch,
          int varExcludeCategoryGroupID,
          bool varDeactivate,
          out DataSet returnDataSet,
          out SqlDataAdapter returnDataAdapter
          )
        {
            BL_Account.Account.Initialize_ClsfI_ACC_MCreditNoteCategory();
            return BL_Account.Account.ClsfI_ACC_MCreditNoteCategory.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageID, varCode, varDescription, varParentCategoryID, varIsPrimary,
                varIsLastNode, varShowAll, varForQuickSearch, varExcludeCategoryGroupID, varDeactivate,out returnDataSet, out returnDataAdapter);
        }

        //end

        [WebMethod]
        public DataSet CustomerCreditNote_Import(
       string varFileType,
       string varFilePath, int varLoginCompanyID, int LoginReferenceID,
        int OrganizationLanguageID,
        int LoginLanguageID,
        int LoginRoleTypeID,
        int LoginUserID,
        int LoginCompanyChartOfAccountID,
        int LoginOrganizationUnitID,
        int NumberingSystemtypeID,
        DateTime varEffectiveFrom,
       DateTime varEffectiveTo,
       DateTime varLoginFinYearStartingDate,
       DateTime varLoginFinYearEndingDate,
        int     varLocalCurrencyID,
        DateTime varServerDate,
        DateTime LoginOUCalenderStartingDate,
        int CustomerTypeID,
         int CustomerNoteID,
        decimal  ExchangeRate,
        out string varMessage
       )
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TCustomerDebitCreditNote();
            return BL_Account.Account.ClsRM_ACC_TCustomerDebitCreditNote.CustomerCreditNote_Import(varFileType, varFilePath, varLoginCompanyID, LoginReferenceID,
                OrganizationLanguageID,
         LoginLanguageID,
         LoginRoleTypeID,
         LoginUserID,
         LoginCompanyChartOfAccountID, LoginOrganizationUnitID, NumberingSystemtypeID, varEffectiveFrom, varEffectiveTo ,
           varLoginFinYearStartingDate,
        varLoginFinYearEndingDate,
             varLocalCurrencyID,
         varServerDate,
         LoginOUCalenderStartingDate,
         CustomerTypeID,
         CustomerNoteID,
          ExchangeRate, out varMessage);

        }
        [WebMethod]
        public bool CheckRM_acc_tcustomercreditnote_HSNCategory_Exists
     (
         int CategoryID,
         int ParentCategoryID,
         int SituationID

     )
        {
            BL_Account.Account.Initialize_ClsRM_ACC_TCustomerDebitCreditNote();
            return BL_Account.Account.ClsRM_ACC_TCustomerDebitCreditNote.CheckRM_acc_tcustomercreditnote_HSNCategory_Exists(CategoryID,
                ParentCategoryID, SituationID);
        }
        #endregion MCreditNoteCategory

    
    }
}
