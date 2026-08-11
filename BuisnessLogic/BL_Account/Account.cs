namespace BL_Account
{
    public static class Account
    {
        #region Property_Variable_Declaration

            private static FI_AA_TAssetCapitalJournal varClsFI_aa_tassetcapitaljournal;
            private static FI_AA_TAssetDepreciationAdjustment varClsFI_AA_TAssetDepreciationAdjustment;     
            private static FI_aa_TAssetDisposal varClsFI_aa_TAssetDisposal; 
            private static ACC_MPayTerm varClsACC_MPayTerm;
            private static RM_ACC_MRiskCategory varClsRM_ACC_MRiskCategory;
            private static RM_ACC_TCustomerDebitCreditNote varClsRM_ACC_TCustomerDebitCreditNote;
            private static RM_ACC_MCreditRepresentativeGroup varClsRM_ACC_MCreditRepresentativeGroup;
            private static ACC_MGeneralLedgerAccount varClsACC_MGeneralLedgerAccount;
            private static ACC_MGeneralLedgerAccount_Grouping varClsACC_MGeneralLedgerAccount_Grouping;
            private static ACC_MGeneralLedgerAccount_CompanyConfiguration varClsACC_MGeneralLedgerAccount_CompanyConfiguration;
            private static ACC_MSubLedgerAccount varClsACC_MSubledgerAccount;
            private static Acc_MToleranceGroup varClsAcc_MToleranceGroup; 
            private static ACC_MAccountGroup varClsACC_MAccountGroup;
            private static FI_ACC_MBankCashAccountDefinition varClsFI_ACC_MBankCashAccountDefinition;
            private static FI_Acc_MCustomerGroupAccountDefination varClsFI_ACC_MCustomerGroupAccountDefination;
            private static FI_Acc_MSupplierGroupAccountDefination varClsFI_ACC_MSupplierGroupAccountDefination;
            private static FI_ACC_TJournalVouchers varClsFI_ACC_TJournalVouchers;
            private static FI_ACC_TCrossCompanyAdjustment varClsFI_ACC_TCrossCompanyAdjustment;
            private static FI_ACC_TBankReconciliation varClsFI_ACC_TBankReconciliation;
            private static FI_ACC_TRecurringVoucherTemplate varClsFI_ACC_TRecurringVoucherTemplate;
            private static FI_ACC_MEmployeeLoanTypeDefinition varClsFI_ACC_MEmployeeLoanTypeDefinition;
            private static FI_ACC_MAssetAccountDefinition varClsFI_ACC_MAssetAccountDefinition;
            private static FI_ACC_MItemAccountDefinition varclsFI_ACC_MItemAccountDefination;
            private static FI_AA_MDepreciationRulesSetUp varClsFI_AA_MDepreciationSetUp;
            private static FI_ACC_MInterestIndicator varClsFI_ACC_MInterestIndicator;
            private static PM_ACC_MReleaseGroup varClsPM_ACC_MReleaseGroup;
            private static FI_ACC_MCashManagementGroup varClsFI_ACC_MCashManagementGroup;
            private static FI_AA_MAssetInformation varClsFI_AA_MAssetInformation;
            private static FI_AA_TAssetAssignment varClsFI_AA_TAssetAssignment;
            private static FI_AA_TAssetInitialBalance varClsFI_AA_TAssetInitialBalance;
            //private static FI_ACC_MItemAccountDefinition varclsFI_acc_MItemAccountDefination;
            private static FI_ACC_MUsageAccountDefination varClsFI_ACC_MUsageAccountDefination;
            private static FI_ACC_MTCDAccountDefination varClsFI_ACC_MTCDAccountDefination;
            private static FI_ACC_MTCD varClsFI_ACC_MTCD;
            private static FI_ACC_MTCDSlabDetail varClsFI_ACC_MTCDSlabDetail;
            private static FI_ACC_MGroupTCDDetail varClsFI_ACC_MGroupTCDDetail;
            private static PM_ACC_TSupplierDebitCreditNote varClsPM_ACC_TSupplierDebitCreditNote;
            private static PM_ACC_TSupplierDirectInvoice varClsPM_ACC_TSupplierDirectInvoice;
            private static RM_ACC_TCustomerDirectInvoice varClsRM_ACC_TCustomerDirectInvoice;
            private static RM_ACC_TCustomerOrderInvoice varClsRM_ACC_TCustomerOrderInvoice;
            private static PM_ACC_TSupplierOrderInvoice varClsPM_ACC_TSupplierOrderInvoice;
            private static FI_AA_MAssetLocation varClsFI_AA_MAssetLocation;
            private static FI_ACC_MCashDetail varClsFI_ACC_MCashDetail;
            private static FI_AA_MDepreciationRuleAssigment varClsFI_AA_MDepreciationRuleAssigment;
            private static FI_ACC_TLedger_MonthlySummary varClsFI_ACC_TLedger_MonthlySummary;
            private static FI_AA_MDepreciationCategory varClsFI_AA_MDepreciationCategory; 
            private static FI_ACC_MScheduleVIMapping varClsFI_ACC_MScheduleVIMapping;
            private static FI_ACC_TCreateInitialBalances varClsFI_ACC_TCreateInitialBalances;
            private static FI_ACC_MExchangeRate varClsFI_ACC_MExchangeRate;    
            private static PM_ACC_TSupplierAdvance varClsPM_ACC_TSupplierAdvance; 
            private static PM_ACC_TSundryPayment varClsPM_ACC_TSundryPayment;
            private static RM_ACC_TSundryReceipt varClsRM_ACC_TSundryReceipt;
            private static RM_ACC_TCustomerAdvanceReceipt varClsRM_ACC_TCustomerAdvanceReceipt;
            private static PM_ACC_TSupplierAdjustmentVoucher varClsPM_ACC_TSupplierAdjustmentVoucher;
            private static RM_ACC_TCustomerAdjustmentVoucher varClsRM_ACC_TCustomerAdjustmentVoucher;
            private static FI_ACC_MSalaryheadAccountDefination varClsFI_ACC_MSalaryheadAccountDefination;
            private static FI_ACC_TContra varClsFI_ACC_TContra;
            private static FI_Acc_MExpenseType varClsFI_Acc_MExpenseType;
            private static RM_ACC_TDirectSale varClsRM_ACC_TDirectSale;
            private static RM_ACC_TDirectSaleReturn varClsRM_ACC_TDirectSaleReturn;
            private static RM_ACC_MCreditTerm varClsRM_ACC_MCreditTerm;
            private static FI_ACC_MBankDetails varClsFI_ACC_MBankDetails;
            private static FI_ACC_MCommissionAccountDefination varClsFI_ACC_MCommissionAccountDefination;
            private static FI_MA_MBudgetDefination varClsFI_MA_MBudgetDefination;
            private static PM_ACC_TPayByCash varClsPM_ACC_TPayByCash;
            private static FI_ACC_MExpenseTypeAccountDefination varClsFI_ACC_MExpenseTypeAccountDefination;
            private static PM_ACC_TPayByBank varClsPM_ACC_TPayByBank;
            private static PM_ACC_TProcessEmployeePaymentReceipt varClsPM_ACC_TProcessEmployeePaymentReceipt;
            private static FI_ACC_TBankCreditDetail varClsFI_ACC_TBankCreditDetail;
            private static FI_ACC_TBankCreditDetail_InvoiceDetail varClsFI_ACC_TBankCreditDetail_InvoiceDetail;
            private static ACC_MGeneralLedgerAccount_AvailabilityRule varClsACC_MGeneralLedgerAccount_AvailabilityRule;
            private static FI_Acc_MPostingAccountDefination varClsFI_Acc_MPostingAccountDefination;
            private static PM_ACC_TInvoicePayment varClsPM_ACC_TInvoicePayment;
            private static RM_ACC_TInvoiceReceipt varClsRM_ACC_TInvoiceReceipt;
            private static FI_aa_TAssetDepreciation varClsFI_aa_TAssetDepreciation;
            private static FI_ACC_MRevenueTypeAccountDefination varClsFI_ACC_MRevenueTypeAccountDefination;
            private static FI_ACC_MEmployeeEarningAccountDefination varClsFI_ACC_MEmployeeEarningAccountDefination;
            private static FI_ACC_MEmployeedeductionAccountDefination varClsFI_ACC_MEmployeedeductionAccountDefination;
            private static PM_ACC_TEmployeeEarning varClsPM_ACC_TEmployeeEarning;
            private static RM_ACC_TEmployeeDeduction varClsRM_ACC_TEmployeeDeduction;
            private static FI_ACC_MContractTypeAccountDefination varClsFI_ACC_MContractTypeAccountDefination;
            private static RM_ACC_TBalanceBillTransfer varClsRM_ACC_TBalanceBillTransfer;
            private static RM_ACC_TCustomerDebitCreditNoteWOInvoice varClsRM_ACC_TCustomerDebitCreditNoteWOInvoice;
            private static FI_ACC_Update_fromDetail varClsFI_ACC_Update_FormDetail;

            private static PM_ACC_TSupplierDebitCreditNoteWOInvoice varClsPM_ACC_TSupplierDebitCreditNoteWOInvoice;
            private static FI_ACC_MCreditNoteCategory varFI_ACC_MCreditNoteCategory;

        #endregion

        #region Property_Declaration

            public static PM_ACC_TSupplierDebitCreditNoteWOInvoice ClsPM_ACC_TSupplierDebitCreditNoteWOInvoice
            {
                get
                {
                    return varClsPM_ACC_TSupplierDebitCreditNoteWOInvoice;
                }
            }
            public static RM_ACC_TCustomerDebitCreditNoteWOInvoice ClsRM_ACC_TCustomerDebitCreditNoteWOInvoice
            {
                get
                {
                    return varClsRM_ACC_TCustomerDebitCreditNoteWOInvoice;
                }
            }

            public static RM_ACC_TBalanceBillTransfer ClsRM_ACC_TBalanceBillTransfer
            {
                get
                {
                    return varClsRM_ACC_TBalanceBillTransfer;
                }
            }

            public static RM_ACC_TInvoiceReceipt clsRM_ACC_TInvoiceReceipt
            {
                get
                {
                    return varClsRM_ACC_TInvoiceReceipt;
                }
            }

            public static PM_ACC_TInvoicePayment clsPM_ACC_TInvoicePayment
            {
                get
                {
                    return varClsPM_ACC_TInvoicePayment;
                }
            }
            public static PM_ACC_TPayByBank clsPM_ACC_TPayByBank
            {
                get
                {
                    return varClsPM_ACC_TPayByBank;
                }
            }
            public static PM_ACC_TProcessEmployeePaymentReceipt clsPM_ACC_TProcessEmployeePaymentReceipt
            {
                get
                {
                    return varClsPM_ACC_TProcessEmployeePaymentReceipt;
                }
            }

            public static FI_ACC_TBankCreditDetail ClsFI_ACC_TBankCreditDetail
            {
                get
                {
                    return varClsFI_ACC_TBankCreditDetail;
                }
            }

            public static FI_ACC_TBankCreditDetail_InvoiceDetail ClsFI_ACC_TBankCreditDetail_InvoiceDetail
            {
                get
                {
                    return varClsFI_ACC_TBankCreditDetail_InvoiceDetail;
                }
            }

            public static PM_ACC_TPayByCash clsPM_ACC_TPayByCash
            {
                get
                {
                    return varClsPM_ACC_TPayByCash;
                }
            }

            public static FI_AA_TAssetCapitalJournal ClsFI_aa_tassetcapitaljournal
            {
                get
                {
                    return varClsFI_aa_tassetcapitaljournal;
                }
            }

            public static FI_AA_TAssetDepreciationAdjustment ClsFI_AA_TAssetDepreciationAdjustment
            {
                get
                {
                    return varClsFI_AA_TAssetDepreciationAdjustment;
                }
            }

            public static FI_aa_TAssetDisposal ClsFI_aa_TAssetDisposal
            {
                get
                {
                    return varClsFI_aa_TAssetDisposal;
                }
            }
            
            public static FI_AA_MDepreciationCategory ClsFI_AA_MDepreciationCategory
            {
                get
                {
                    return varClsFI_AA_MDepreciationCategory;
                }
            }
            
            public static FI_AA_MAssetLocation clsFI_AA_MAssetLocation
            {
                get
                {
                    return varClsFI_AA_MAssetLocation;
                }
            }
            public static FI_ACC_MCashDetail clsFI_ACC_MCashDetail
            {
                get
                {
                    return varClsFI_ACC_MCashDetail;
                }
            }

            public static FI_AA_MDepreciationRuleAssigment ClsFI_AA_MDepreciationRuleAssigment
            {
                get
                {
                    return varClsFI_AA_MDepreciationRuleAssigment;
                }
            }

            public static FI_ACC_TLedger_MonthlySummary ClsFI_ACC_TLedger_MonthlySummary
            {
                get
                {
                    return varClsFI_ACC_TLedger_MonthlySummary;
                }
            }

            public static PM_ACC_TSupplierOrderInvoice ClsPM_ACC_TSupplierOrderInvoice
            {
                get
                {
                    return varClsPM_ACC_TSupplierOrderInvoice;
                }
            }
            
            public static PM_ACC_TSupplierDirectInvoice ClsPM_ACC_TSupplierDirectInvoice
            {
                get
                {
                    return varClsPM_ACC_TSupplierDirectInvoice;
                }
            }

            public static PM_ACC_TSupplierAdjustmentVoucher ClsPM_ACC_TSupplierAdjustmentVoucher
            {
                get
                {
                    return varClsPM_ACC_TSupplierAdjustmentVoucher;
                }
            }
            public static RM_ACC_TCustomerAdjustmentVoucher ClsRM_ACC_TCustomerAdjustmentVoucher
            {
                get
                {
                    return varClsRM_ACC_TCustomerAdjustmentVoucher;
                }
            }
        
            public static FI_ACC_MGroupTCDDetail ClsFI_ACC_MGroupTCDDetail
            {
                get
                {
                    return varClsFI_ACC_MGroupTCDDetail;
                }
            }
            
            public static FI_ACC_MTCDSlabDetail ClsFI_ACC_MTCDSlabDetail
            {
                get
                {
                    return varClsFI_ACC_MTCDSlabDetail;
                }
            }
            
            public static FI_ACC_MTCD ClsFI_ACC_MTCD
            {
                get
                {
                    return varClsFI_ACC_MTCD;
                }
            }
            public static ACC_MPayTerm ClsACC_MPayTerm
            {
                get
                {
                    return varClsACC_MPayTerm;
                }
            }

            public static RM_ACC_MRiskCategory ClsRM_ACC_MRiskCategory
            {
                get
                {
                    return varClsRM_ACC_MRiskCategory;
                }
            }

            public static RM_ACC_TCustomerDebitCreditNote ClsRM_ACC_TCustomerDebitCreditNote
            {
                get
                {
                    return varClsRM_ACC_TCustomerDebitCreditNote;
                }
            }
            
            public static RM_ACC_MCreditRepresentativeGroup ClsRM_ACC_MCreditRepresentativeGroup
            {
                get
                {
                    return varClsRM_ACC_MCreditRepresentativeGroup;
                }
            }

            public static ACC_MGeneralLedgerAccount ClsACC_MGeneralLedgerAccount
            {
                get
                {
                    return varClsACC_MGeneralLedgerAccount;
                }
            }

            public static ACC_MGeneralLedgerAccount_Grouping ClsACC_MGeneralLedgerAccount_Grouping
            {
                get
                {
                    return varClsACC_MGeneralLedgerAccount_Grouping;
                }
            }

            public static ACC_MGeneralLedgerAccount_CompanyConfiguration ClsACC_MGeneralLedgerAccount_CompanyConfiguration
            {
                get
                {
                    return varClsACC_MGeneralLedgerAccount_CompanyConfiguration;
                }
            }

            public static ACC_MSubLedgerAccount ClsACC_MSubledgerAccount
            {
                get
                {
                    return varClsACC_MSubledgerAccount;
                }
            }

            public static Acc_MToleranceGroup ClsAcc_MToleranceGroup
            {
                get
                {
                    return varClsAcc_MToleranceGroup;
                }
            }

            public static ACC_MAccountGroup ClsMAccountGroup
            {
                get
                {
                    return varClsACC_MAccountGroup;
                }
            }

            public static FI_ACC_MBankCashAccountDefinition ClsFI_ACC_MBankCashAccountDefinition
            {
                get
                {
                    return varClsFI_ACC_MBankCashAccountDefinition;
                }
            }

            public static FI_Acc_MCustomerGroupAccountDefination ClsFI_ACC_MCustomerGroupAccountDefination
            {
                get
                {
                    return varClsFI_ACC_MCustomerGroupAccountDefination;
                }
            }

            public static FI_Acc_MSupplierGroupAccountDefination ClsFI_ACC_MSupplierGroupAccountDefination
            {
                get
                {
                    return varClsFI_ACC_MSupplierGroupAccountDefination;
                }
            }

            public static FI_ACC_TJournalVouchers ClsFI_ACC_TJournalVouchers
            {
                get
                {
                    return varClsFI_ACC_TJournalVouchers;
                }
            }
            public static FI_ACC_TCrossCompanyAdjustment ClsFI_ACC_TCrossCompanyAdjustment
            {
                get
                {
                    return varClsFI_ACC_TCrossCompanyAdjustment;
                }
            }
            
            public static FI_ACC_TBankReconciliation ClsFI_ACC_TBankReconciliation
            {
                get
                {
                    return varClsFI_ACC_TBankReconciliation;
                }
            }
            public static FI_ACC_TRecurringVoucherTemplate ClsFI_ACC_TRecurringVoucherTemplate
            {
                get
                {
                    return varClsFI_ACC_TRecurringVoucherTemplate;
                }
            }
            
            public static FI_ACC_MEmployeeLoanTypeDefinition ClsFI_ACC_MEmployeeLoanTypeDefinition
            {
                get
                {
                    return varClsFI_ACC_MEmployeeLoanTypeDefinition;
                }
            }

            public static FI_ACC_MAssetAccountDefinition ClsFI_ACC_MAssetAccountDefinition
            {
                get
                {
                    return varClsFI_ACC_MAssetAccountDefinition;
                }
            }

            public static FI_ACC_MItemAccountDefinition clsFI_ACC_MItemAccountDefination
            {
                get
                {
                    return varclsFI_ACC_MItemAccountDefination;
                }
            }

            public static FI_AA_MDepreciationRulesSetUp ClsFI_AA_MDepreciationSetUp
            {
                get
                {
                    return varClsFI_AA_MDepreciationSetUp;
                }
            }

            public static FI_ACC_MInterestIndicator ClsFI_ACC_MInterestIndicator
            {
                get
                {
                    return varClsFI_ACC_MInterestIndicator;
                }
            }
            
            public static PM_ACC_MReleaseGroup ClsPM_ACC_MReleaseGroup
            {
                get
                {
                    return varClsPM_ACC_MReleaseGroup;
                }
            }

            public static FI_ACC_MCashManagementGroup ClsFI_ACC_MCashManagementGroup
            {
                get
                {
                    return varClsFI_ACC_MCashManagementGroup;
                }
            }

            public static FI_AA_MAssetInformation ClsFI_AA_MAssetInformation
            {
                get
                {
                    return varClsFI_AA_MAssetInformation;
                }
            }

            public static FI_AA_TAssetAssignment ClsFI_AA_TAssetAssignment
            {
                get
                {
                    return varClsFI_AA_TAssetAssignment;
                }
            }

            public static FI_AA_TAssetInitialBalance ClsFI_AA_TAssetInitialBalance
            {
                get
                {
                    return varClsFI_AA_TAssetInitialBalance;
                }
            }

            //public static FI_ACC_MItemAccountDefinition clsFI_acc_MItemAccountDefination
            //{
            //    get
            //    {
            //        return varclsFI_acc_MItemAccountDefination;
            //    }
            //}

            public static FI_ACC_MUsageAccountDefination ClsFI_ACC_MUsageAccountDefination
            {
                get
                {
                    return varClsFI_ACC_MUsageAccountDefination;
                }
            }

            public static FI_ACC_MTCDAccountDefination ClsFI_ACC_MTCDAccountDefination
            {
                get
                {
                    return varClsFI_ACC_MTCDAccountDefination;
                }
            }

            public static PM_ACC_TSupplierDebitCreditNote ClsPM_ACC_TSupplierDebitCreditNote
            {
                get
                {
                    return varClsPM_ACC_TSupplierDebitCreditNote;
                }
            }

            public static RM_ACC_TCustomerDirectInvoice ClsRM_ACC_TCustomerDirectInvoice
            {
                get
                {
                    return varClsRM_ACC_TCustomerDirectInvoice;
                }
            }

            public static RM_ACC_TCustomerOrderInvoice ClsRM_ACC_TCustomerOrderInvoice
            {
                get
                {
                    return varClsRM_ACC_TCustomerOrderInvoice;
                }
            }

            public static FI_ACC_MScheduleVIMapping ClsFI_ACC_MScheduleVIMapping
            {
                get
                {
                    return varClsFI_ACC_MScheduleVIMapping;
                }
            }

            public static PM_ACC_TSupplierAdvance ClsPM_ACC_TSupplierAdvance
            {
                get
                {
                    return varClsPM_ACC_TSupplierAdvance;
                }
            }
            public static PM_ACC_TSundryPayment ClsPM_ACC_TSundryPayment
            {
                get
                {
                    return varClsPM_ACC_TSundryPayment;
                }
            }


            public static RM_ACC_TSundryReceipt ClsRM_ACC_TSundryReceipt
            {
                get
                {
                    return varClsRM_ACC_TSundryReceipt;
                }
            }

            public static RM_ACC_TCustomerAdvanceReceipt ClsRM_ACC_TCustomerAdvanceReceipt
            {
                get
                {
                    return varClsRM_ACC_TCustomerAdvanceReceipt;
                }
            }

            public static FI_ACC_TCreateInitialBalances ClsFI_ACC_TCreateInitialBalances
            {
                get
                {
                    return varClsFI_ACC_TCreateInitialBalances;
                }
            }
            
            public static FI_ACC_MExchangeRate ClsFI_ACC_MExchangeRate
            {
                get
                {
                    return varClsFI_ACC_MExchangeRate;
                }
            }

            public static FI_ACC_MSalaryheadAccountDefination ClsFI_ACC_MSalaryheadAccountDefination
            {
                get
                {
                    return varClsFI_ACC_MSalaryheadAccountDefination;
                }
            }

            public static FI_ACC_TContra ClsFI_ACC_TContra
            {
                get
                {
                    return varClsFI_ACC_TContra;
                }
            }

            public static FI_Acc_MExpenseType ClsFI_Acc_MExpenseType
            {
                get
                {
                    return varClsFI_Acc_MExpenseType;
                }
            }

            public static RM_ACC_TDirectSale ClsRM_ACC_TDirectSale
            {
                get
                {
                    return varClsRM_ACC_TDirectSale;
                }
            }

            public static RM_ACC_TDirectSaleReturn ClsRM_ACC_TDirectSaleReturn
            {
                get
                {
                    return varClsRM_ACC_TDirectSaleReturn;
                }
            }

            public static RM_ACC_MCreditTerm ClsRM_ACC_MCreditTerm
            {
                get
                {
                    return varClsRM_ACC_MCreditTerm;
                }
            }

            public static FI_ACC_MBankDetails ClsFI_ACC_MBankDetails
            {
                get
                {
                    return varClsFI_ACC_MBankDetails;
                }
            }

            public static FI_ACC_MCommissionAccountDefination ClsFI_ACC_MCommissionAccountDefination
            {
                get
                {
                    return varClsFI_ACC_MCommissionAccountDefination;
                }
            }

            public static FI_MA_MBudgetDefination ClsFI_MA_MBudgetDefination
            {
                get
                {
                    return varClsFI_MA_MBudgetDefination;
                }
            }

            public static FI_ACC_MExpenseTypeAccountDefination ClsFI_ACC_MExpenseTypeAccountDefination
            {
                get
                {
                    return varClsFI_ACC_MExpenseTypeAccountDefination;
                }
            }

            public static ACC_MGeneralLedgerAccount_AvailabilityRule ClsACC_MGeneralLedgerAccount_AvailabilityRule
            {
                get
                {
                    return varClsACC_MGeneralLedgerAccount_AvailabilityRule;
                }
            
            }

            public static FI_Acc_MPostingAccountDefination ClsFI_Acc_MPostingAccountDefination
            {
                get
                {
                    return varClsFI_Acc_MPostingAccountDefination;
                }
            
            }

            public static FI_aa_TAssetDepreciation ClsFI_aa_TAssetDepreciation
            {
                get
                {
                    return varClsFI_aa_TAssetDepreciation;
                }

            }

            public static FI_ACC_MRevenueTypeAccountDefination ClsFI_ACC_MRevenueTypeAccountDefination
            {
                get
                {
                    return varClsFI_ACC_MRevenueTypeAccountDefination;
                }

            }

            public static FI_ACC_MEmployeeEarningAccountDefination ClsFI_ACC_MEmployeeEarningAccountDefination
            {
                get
                {
                    return varClsFI_ACC_MEmployeeEarningAccountDefination;
                }

            }


            public static FI_ACC_MEmployeedeductionAccountDefination ClsFI_ACC_MEmployeedeductionAccountDefination
            {
                get
                {
                    return varClsFI_ACC_MEmployeedeductionAccountDefination;
                }

            }

            public static PM_ACC_TEmployeeEarning ClsPM_ACC_TEmployeeEarning
            {
                get
                {
                    return varClsPM_ACC_TEmployeeEarning;
                }
            }

            public static RM_ACC_TEmployeeDeduction ClsRM_ACC_TEmployeeDeduction
            {
                get
                {
                    return varClsRM_ACC_TEmployeeDeduction;
                }
            }

            public static FI_ACC_MContractTypeAccountDefination ClsFI_ACC_MContractTypeAccountDefination
            {
                get
                {
                    return varClsFI_ACC_MContractTypeAccountDefination;
                }
            }
            public static FI_ACC_Update_fromDetail ClsFI_ACC_Update_FormDetail
            {
                get
                {
                    return varClsFI_ACC_Update_FormDetail;
                }
            }
        public static FI_ACC_MCreditNoteCategory ClsfI_ACC_MCreditNoteCategory
        {
            get
            {
                return varFI_ACC_MCreditNoteCategory;
            }
        }

       
        #endregion

        #region Class_Initialization

        public static void Initialize_ClsPM_ACC_TSupplierDebitCreditNoteWOInvoice()
            {
                varClsPM_ACC_TSupplierDebitCreditNoteWOInvoice = new PM_ACC_TSupplierDebitCreditNoteWOInvoice();
            }
            public static void Initialize_ClsRM_ACC_TCustomerDebitCreditNoteWOInvoice()
            {
                varClsRM_ACC_TCustomerDebitCreditNoteWOInvoice = new RM_ACC_TCustomerDebitCreditNoteWOInvoice();
            }
            public static void Initialize_ClsRM_ACC_TBalanceBillTransfer()
            {
                varClsRM_ACC_TBalanceBillTransfer = new RM_ACC_TBalanceBillTransfer();
            }
            public static void Initialize_ClsRM_ACC_TInvoiceReceipt()
            {
                varClsRM_ACC_TInvoiceReceipt = new RM_ACC_TInvoiceReceipt();
            }
            public static void Initialize_ClsPM_ACC_TInvoicePayment()
            {
                varClsPM_ACC_TInvoicePayment = new PM_ACC_TInvoicePayment();
            }
            public static void Initialize_ClsPM_ACC_TPayByBank()
            {
                varClsPM_ACC_TPayByBank = new PM_ACC_TPayByBank();
            }

            public static void Initialize_ClsFI_ACC_TBankCreditDetail()
            {
                varClsFI_ACC_TBankCreditDetail = new FI_ACC_TBankCreditDetail();
            }

            public static void Initialize_ClsFI_ACC_TBankCreditDetail_InvoiceDetail()
            {
                varClsFI_ACC_TBankCreditDetail_InvoiceDetail = new FI_ACC_TBankCreditDetail_InvoiceDetail();
            }
            
            public static void Initialize_ClsPM_ACC_TPayByCash()
            {
                varClsPM_ACC_TPayByCash = new PM_ACC_TPayByCash();
            }

            public static void Initialize_ClsPM_ACC_TProcessEmployeePaymentReceipt()
            {
                varClsPM_ACC_TProcessEmployeePaymentReceipt = new PM_ACC_TProcessEmployeePaymentReceipt();
            }
            public static void Initialize_ClsFI_aa_tassetcapitaljournal()
            {
                varClsFI_aa_tassetcapitaljournal = new FI_AA_TAssetCapitalJournal();
            }

            public static void Initialize_ClsFI_AA_TAssetDepreciationAdjustment()
            {
                varClsFI_AA_TAssetDepreciationAdjustment = new FI_AA_TAssetDepreciationAdjustment();
            }

            public static void Initialize_ClsFI_aa_TAssetDisposal()
            {
                varClsFI_aa_TAssetDisposal = new FI_aa_TAssetDisposal();
            }
            
            public static void Initialize_ClsFI_AA_MDepreciationCategory()
            {
                varClsFI_AA_MDepreciationCategory = new FI_AA_MDepreciationCategory();
            } 
            
            public static void Initialize_ClsFI_AA_MAssetLocation()
            {
                varClsFI_AA_MAssetLocation = new FI_AA_MAssetLocation();
            }

            public static void Initialize_ClsFI_ACC_MCashDetail()
            {
                varClsFI_ACC_MCashDetail = new FI_ACC_MCashDetail();
            }

            public static void Initialize_ClsFI_AA_MDepreciationRuleAssigment()
            {
                varClsFI_AA_MDepreciationRuleAssigment = new FI_AA_MDepreciationRuleAssigment();
            }
            public static void Initialize_ClsFI_ACC_TLedger_MonthlySummary()
            {
                varClsFI_ACC_TLedger_MonthlySummary = new FI_ACC_TLedger_MonthlySummary();
            }
            

            public static void Initialize_ClsPM_ACC_TSupplierOrderInvoice()
            {
                varClsPM_ACC_TSupplierOrderInvoice = new PM_ACC_TSupplierOrderInvoice();
            }
            
            public static void Initialize_ClsRM_ACC_TCustomerDirectInvoice()
            {
                varClsRM_ACC_TCustomerDirectInvoice = new RM_ACC_TCustomerDirectInvoice();
            }
            
            public static void Initialize_ClsPM_ACC_TSupplierDirectInvoice()
            {
                varClsPM_ACC_TSupplierDirectInvoice = new PM_ACC_TSupplierDirectInvoice();
            }

            public static void Initialize_ClsFI_ACC_MGroupTCDDetail()
            {
                varClsFI_ACC_MGroupTCDDetail = new FI_ACC_MGroupTCDDetail();
            }

            public static void Initialize_ClsFI_ACC_MTCDSlabDetail()
            {
                varClsFI_ACC_MTCDSlabDetail = new FI_ACC_MTCDSlabDetail();
            }
            
            public static void Initialize_ClsFI_ACC_MTCD()
            {
                varClsFI_ACC_MTCD = new FI_ACC_MTCD();
            }
            public static void Initialize_ClsACC_MPayTerm()
            {
                varClsACC_MPayTerm = new ACC_MPayTerm();
            }

            public static void Initialize_ClsRM_ACC_MRiskCategory()
            {
                varClsRM_ACC_MRiskCategory = new RM_ACC_MRiskCategory();
            }

            public static void Initialize_ClsRM_ACC_TCustomerDebitCreditNote()
            {
                varClsRM_ACC_TCustomerDebitCreditNote = new RM_ACC_TCustomerDebitCreditNote();
            } 

            public static void Initialize_ClsRM_ACC_MCreditRepresentativeGroup()
            {
                varClsRM_ACC_MCreditRepresentativeGroup = new RM_ACC_MCreditRepresentativeGroup();
            }

            public static void Initialize_ClsACC_MSubledgerAccount()
            {
                varClsACC_MSubledgerAccount = new ACC_MSubLedgerAccount();
            }

            public static void Initialize_ClsAcc_MToleranceGroup()
            {
                varClsAcc_MToleranceGroup = new Acc_MToleranceGroup();
            }

            public static void Initialize_ClsACC_MGeneralLedgerAccount()
            {
                varClsACC_MGeneralLedgerAccount = new ACC_MGeneralLedgerAccount();
            }

            public static void Initialize_ClsACC_MGeneralLedgerAccount_Grouping()
            {
                varClsACC_MGeneralLedgerAccount_Grouping = new ACC_MGeneralLedgerAccount_Grouping();
            }

            public static void Initialize_ClsACC_MGeneralLedgerAccount_CompanyConfiguration()
            {
                varClsACC_MGeneralLedgerAccount_CompanyConfiguration = new ACC_MGeneralLedgerAccount_CompanyConfiguration();
            }

            public static void Initialize_ClsMAccountGroup()
            {
                varClsACC_MAccountGroup = new ACC_MAccountGroup();
            }

            public static void Initialize_ClsFI_ACC_MBankCashAccountDefinition()
            {
                varClsFI_ACC_MBankCashAccountDefinition = new FI_ACC_MBankCashAccountDefinition();
            }

            public static void Initialize_ClsFI_ACC_MCustomerGroupAccountDefination()
            {
                varClsFI_ACC_MCustomerGroupAccountDefination = new FI_Acc_MCustomerGroupAccountDefination();
            }

            public static void Initialize_ClsFI_ACC_MSupplierGroupAccountDefination()
            {
                varClsFI_ACC_MSupplierGroupAccountDefination = new FI_Acc_MSupplierGroupAccountDefination();
            }

            public static void Initialize_ClsFI_ACC_TJournalVouchers()
            {
                varClsFI_ACC_TJournalVouchers = new FI_ACC_TJournalVouchers();
            }

            public static void Initialize_ClsFI_ACC_TCrossCompanyAdjustment()
            {
                varClsFI_ACC_TCrossCompanyAdjustment = new FI_ACC_TCrossCompanyAdjustment();
            }


            public static void Initialize_ClsFI_ACC_TBankReconciliation()
            {
                varClsFI_ACC_TBankReconciliation = new FI_ACC_TBankReconciliation();
            }

            public static void Initialize_ClsFI_ACC_TRecurringVoucherTemplate()
            {
                varClsFI_ACC_TRecurringVoucherTemplate = new FI_ACC_TRecurringVoucherTemplate();
            }
            
            public static void Initialize_ClsFI_ACC_MEmployeeLoanTypeDefinition()
            {
                varClsFI_ACC_MEmployeeLoanTypeDefinition = new FI_ACC_MEmployeeLoanTypeDefinition();
            }

            public static void Initialize_ClsFI_ACC_MAssetAccountDefinition()
            {
                varClsFI_ACC_MAssetAccountDefinition = new FI_ACC_MAssetAccountDefinition();
            }

            public static void Initialize_ClsFI_ACC_MItemAccountDefination()
            {
                varclsFI_ACC_MItemAccountDefination = new FI_ACC_MItemAccountDefinition();
            }

            public static void Initialize_ClsFI_AA_MDepreciationSetUp()
            {
                varClsFI_AA_MDepreciationSetUp = new FI_AA_MDepreciationRulesSetUp();
            }

            public static void Initialize_ClsFI_ACC_MInterestIndicator()
            {
                varClsFI_ACC_MInterestIndicator = new FI_ACC_MInterestIndicator();
            }

            public static void Initialize_ClsPM_ACC_MReleaseGroup()
            {
                varClsPM_ACC_MReleaseGroup = new PM_ACC_MReleaseGroup();
            }

            public static void Initialize_ClsPM_ACC_TSupplierAdjustmentVoucher()
            {
                varClsPM_ACC_TSupplierAdjustmentVoucher = new PM_ACC_TSupplierAdjustmentVoucher();
            }
            public static void Initialize_ClsRM_ACC_TCustomerAdjustmentVoucher()
            {
                varClsRM_ACC_TCustomerAdjustmentVoucher = new RM_ACC_TCustomerAdjustmentVoucher();
            }

        
           public static void Initialize_ClsFI_ACC_MCashManagementGroup()
            {
                varClsFI_ACC_MCashManagementGroup = new FI_ACC_MCashManagementGroup();
            }

            public static void Initialize_ClsFI_AA_MAssetInformation()
            {
                varClsFI_AA_MAssetInformation = new FI_AA_MAssetInformation();
            }
            public static void Initialize_ClsFI_AA_TAssetAssignment()
            {
                varClsFI_AA_TAssetAssignment = new FI_AA_TAssetAssignment();
            }
            public static void Initialize_ClsFI_AA_TAssetInitialBalance()
            {
                varClsFI_AA_TAssetInitialBalance = new FI_AA_TAssetInitialBalance();
            }



            //public static void Initialize_ClsFI_acc_MItemAccountDefination()
            //{
            //    varclsFI_acc_MItemAccountDefination = new FI_ACC_MItemAccountDefinition();
            //}

            public static void Initialize_ClsFI_ACC_MUsageAccountDefination()
            {
                varClsFI_ACC_MUsageAccountDefination = new FI_ACC_MUsageAccountDefination();
            }

            public static void Initialize_ClsFI_ACC_MTCDAccountDefination()
            {
                varClsFI_ACC_MTCDAccountDefination = new FI_ACC_MTCDAccountDefination();
            }

            public static void Initialize_ClsPM_ACC_TSupplierDebitCreditNote()
            {
                varClsPM_ACC_TSupplierDebitCreditNote = new PM_ACC_TSupplierDebitCreditNote();
            }

            public static void Initialize_ClsRM_ACC_TCustomerOrderInvoice()
            {
                varClsRM_ACC_TCustomerOrderInvoice = new RM_ACC_TCustomerOrderInvoice();
            }

            public static void Initialize_ClsFI_ACC_MScheduleVIMapping()
            {
                varClsFI_ACC_MScheduleVIMapping = new FI_ACC_MScheduleVIMapping();
            }

            public static void Initialize_ClsFI_ACC_TCreateInitialBalances()
            {
                varClsFI_ACC_TCreateInitialBalances = new FI_ACC_TCreateInitialBalances();
            }
            
             public static void Initialize_ClsFI_ACC_MExchangeRate()
            {
                varClsFI_ACC_MExchangeRate = new FI_ACC_MExchangeRate();
            }

            public static void Initialize_ClsPM_ACC_TSupplierAdvance()
            {
                varClsPM_ACC_TSupplierAdvance = new PM_ACC_TSupplierAdvance();
            }

            public static void Initialize_ClsPM_ACC_TSundryPayment()
            {
                varClsPM_ACC_TSundryPayment = new PM_ACC_TSundryPayment();
            }

            public static void Initialize_ClsRM_ACC_TSundryReceipt()
            {
                varClsRM_ACC_TSundryReceipt = new RM_ACC_TSundryReceipt();
            }

            public static void Initialize_ClsRM_ACC_TCustomerAdvanceReceipt()
            {
                varClsRM_ACC_TCustomerAdvanceReceipt = new RM_ACC_TCustomerAdvanceReceipt();
            }

            public static void Initialize_ClsFI_ACC_MSalaryheadAccountDefination()
            {
                varClsFI_ACC_MSalaryheadAccountDefination = new FI_ACC_MSalaryheadAccountDefination();
            }

            public static void Initialize_ClsFI_ACC_TContra()
            {
                varClsFI_ACC_TContra = new FI_ACC_TContra();
            }

            public static void Initialize_ClsFI_Acc_MExpenseType()
            {
                varClsFI_Acc_MExpenseType = new FI_Acc_MExpenseType();
            }
            public static void Initialize_ClsRM_ACC_TDirectSale()
            {
                varClsRM_ACC_TDirectSale = new RM_ACC_TDirectSale();
            }
            public static void Initialize_ClsRM_ACC_TDirectSaleReturn()
            {
                varClsRM_ACC_TDirectSaleReturn = new RM_ACC_TDirectSaleReturn();
            }
            public static void Initialize_ClsRM_ACC_MCreditTerm()
            {
                varClsRM_ACC_MCreditTerm = new RM_ACC_MCreditTerm();
            }
            public static void Initialize_ClsFI_ACC_MBankDetails()
            {
                varClsFI_ACC_MBankDetails = new FI_ACC_MBankDetails();
            }
            public static void Initialize_ClsFI_ACC_MCommissionAccountDefination()
            {
                varClsFI_ACC_MCommissionAccountDefination = new FI_ACC_MCommissionAccountDefination();
            }
            public static void Initialize_ClsFI_MA_MBudgetDefination()
            {
                varClsFI_MA_MBudgetDefination = new FI_MA_MBudgetDefination();
            }
            public static void Initialize_ClsFI_ACC_MExpenseTypeAccountDefination()
            {
                varClsFI_ACC_MExpenseTypeAccountDefination = new FI_ACC_MExpenseTypeAccountDefination();
            }
            public static void Initialize_ClsACC_MGeneralLedgerAccount_AvailabilityRule()
            {
                varClsACC_MGeneralLedgerAccount_AvailabilityRule = new ACC_MGeneralLedgerAccount_AvailabilityRule();
            }
            public static void Initialize_ClsFI_Acc_MPostingAccountDefination()
            {
                varClsFI_Acc_MPostingAccountDefination = new FI_Acc_MPostingAccountDefination();
            }
            public static void Initialize_ClsFI_aa_TAssetDepreciation()
            {
                varClsFI_aa_TAssetDepreciation = new FI_aa_TAssetDepreciation();
            }

            public static void Initialize_ClsFI_ACC_MRevenueTypeAccountDefination()
            {
                varClsFI_ACC_MRevenueTypeAccountDefination = new FI_ACC_MRevenueTypeAccountDefination();
            }

            public static void Initialize_ClsFI_ACC_MEmployeeEarningAccountDefination()
            {
                varClsFI_ACC_MEmployeeEarningAccountDefination = new FI_ACC_MEmployeeEarningAccountDefination();
            }

            public static void Initialize_ClsFI_ACC_MEmployeedeductionAccountDefination()
            {
                varClsFI_ACC_MEmployeedeductionAccountDefination = new FI_ACC_MEmployeedeductionAccountDefination();
            }

            public static void Initialize_ClsPM_ACC_TEmployeeEarning()
            {
                varClsPM_ACC_TEmployeeEarning = new PM_ACC_TEmployeeEarning();
            }

            public static void Initialize_ClsRM_ACC_TEmployeeDeduction()
            {
                varClsRM_ACC_TEmployeeDeduction = new RM_ACC_TEmployeeDeduction();
            }

            public static void Initialize_ClsFI_ACC_MContractTypeAccountDefination()
            {
                varClsFI_ACC_MContractTypeAccountDefination = new FI_ACC_MContractTypeAccountDefination();
            }

            public static void Initialize_ClsFI_ACC_Update_FormDetail()
            {
                varClsFI_ACC_Update_FormDetail = new FI_ACC_Update_fromDetail();
            }
            public static void Initialize_ClsfI_ACC_MCreditNoteCategory()
            {
            varFI_ACC_MCreditNoteCategory = new FI_ACC_MCreditNoteCategory();
            }

        #endregion

    }
}
