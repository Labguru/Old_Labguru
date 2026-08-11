using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BL_Finance
{
    public static class Finance
    {
        #region Property_Variable_Declaration
        //private static Admin_MCompany varClsFI_MCompany;
        private static FI_ACC_MAccountGroup varFI_ACC_MAccountGroup;
        private static FI_ACC_MBankCashAccountDefinition varFI_ACC_MBankCashAccountDefinition;
        private static FI_ACC_MChartOfAccount varFI_ACC_MChartOfAccount;
        private static FI_ACC_MCustomerGroupAccountDefination varFI_ACC_MCustomerGroupAccountDefination;
        private static FI_ACC_MGeneralLedgerAccount varFI_ACC_MGeneralLedgerAccount;
        private static FI_ACC_MGeneralLedgerAccount_CompanyConfiguration varFI_ACC_MGeneralLedgerAccount_CompanyConfiguration;
        private static FI_ACC_MGroupTCDDetail varFI_ACC_MGroupTCDDetail;
        private static FI_ACC_MPayTerm varFI_ACC_MPayTerm;
        private static FI_ACC_MExchangeRate varFI_ACC_MExchangeRate;
        private static FI_ACC_MSupplierGroupAccountDefination varFI_ACC_MSupplierGroupAccountDefination;
        private static FI_ACC_MTCD varFI_ACC_MTCD;
        private static FI_ACC_MTCDAccountDefination varFI_ACC_MTCDAccountDefination;
        private static FI_ACC_MTCDSlabDetail varFI_ACC_MTCDSlabDetail;
        private static FI_ACC_TContra varFI_ACC_TContra;
        private static FI_ACC_TCreateInitialBalances varFI_ACC_TCreateInitialBalances;
        private static FI_ACC_TJournalVouchers varFI_ACC_TJournalVouchers;
        private static FI_ACC_TRecurringVoucherTemplate varFI_ACC_TRecurringVoucherTemplate;
        private static FI_ACC_MVoucherSetting varFI_ACC_MVoucherSetting;
        private static FI_ACC_TVoucher varFI_ACC_TVoucher;
        private static FI_ACC_MPurchaseAccountDefination varFI_ACC_MPurchaseAccountDefination;
        private static FI_ACC_TYearEndProcess varFI_ACC_TYearEndProcess;
        private static FI_ACC_MItemAccountDefinition varclsFI_ACC_MItemAccountDefination;
        private static FI_Acc_MPostingAccountDefination varClsFI_Acc_MPostingAccountDefination;
        private static FI_ACC_MChartOfAccount varClsFI_ACC_ChartOfAccount;
        private static FI_TYearEndProcess varClsFI_TYearEndProcess;
        private static Fi_acc_TPageLockingSystem varFi_acc_tPageLockingSystem;

        #endregion
        //public static void Initialize_ClsFI_MCompany()
        //{
        //    varClsFI_MCompany = new FI_MCompany();
        //}

        #region Property_Declaration

        public static FI_Acc_MPostingAccountDefination ClsFI_Acc_MPostingAccountDefination
        {
            get
            {
                return varClsFI_Acc_MPostingAccountDefination;
            }

        }
        public static FI_ACC_MItemAccountDefinition clsFI_ACC_MItemAccountDefination
        {
            get
            {
                return varclsFI_ACC_MItemAccountDefination;
            }
        }
        public static FI_ACC_MAccountGroup ClsFI_ACC_MAccountGroup
        {
            get
            {
                return varFI_ACC_MAccountGroup;
            }
        }

        public static FI_ACC_MBankCashAccountDefinition ClsFI_ACC_MBankCashAccountDefinition
        {
            get
            {
                return varFI_ACC_MBankCashAccountDefinition;
            }
        }

        public static FI_ACC_MChartOfAccount ClsFI_ACC_MChartOfAccount
        {
            get
            {
                return varFI_ACC_MChartOfAccount;
            }
        }
        

        public static FI_ACC_MCustomerGroupAccountDefination ClsFI_ACC_MCustomerGroupAccountDefination
        {
            get
            {
                return varFI_ACC_MCustomerGroupAccountDefination;
            }
        }

        public static FI_ACC_MGeneralLedgerAccount ClsFI_ACC_MGeneralLedgerAccount
        {
            get
            {
                return varFI_ACC_MGeneralLedgerAccount;
            }
        }

        public static FI_ACC_MGeneralLedgerAccount_CompanyConfiguration ClsFI_ACC_MGeneralLedgerAccount_CompanyConfiguration
        {
            get
            {
                return varFI_ACC_MGeneralLedgerAccount_CompanyConfiguration;
            }
        }

        public static FI_ACC_MGroupTCDDetail ClsFI_ACC_MGroupTCDDetail
        {
            get
            {
                return varFI_ACC_MGroupTCDDetail;
            }
        }

        public static FI_ACC_MPayTerm ClsFI_ACC_MPayTerm
        {
            get
            {
                return varFI_ACC_MPayTerm;
            }
        }

        public static FI_ACC_MExchangeRate ClsFI_ACC_MExchangeRate
        {
            get
            {
                return varFI_ACC_MExchangeRate;
            }
        }

        public static FI_TYearEndProcess ClsFI_TYearEndProcess
        {
            get
            {
                return varClsFI_TYearEndProcess;
            }
        }
        public static FI_ACC_MSupplierGroupAccountDefination ClsFI_ACC_MSupplierGroupAccountDefination
        {
            get
            {
                return varFI_ACC_MSupplierGroupAccountDefination;
            }
        }

        public static FI_ACC_MTCD ClsFI_ACC_MTCD
        {
            get
            {
                return varFI_ACC_MTCD;
            }
        }

        public static FI_ACC_MTCDAccountDefination ClsFI_ACC_MTCDAccountDefination
        {
            get
            {
                return varFI_ACC_MTCDAccountDefination;
            }
        }

        public static FI_ACC_MTCDSlabDetail ClsFI_ACC_MTCDSlabDetail
        {
            get
            {
                return varFI_ACC_MTCDSlabDetail;
            }
        }

        public static FI_ACC_TContra ClsFI_ACC_TContra
        {
            get
            {
                return varFI_ACC_TContra;
            }
        }

        public static FI_ACC_TCreateInitialBalances ClsFI_ACC_TCreateInitialBalances
        {
            get
            {
                return varFI_ACC_TCreateInitialBalances;
            }
        }

        public static FI_ACC_TJournalVouchers ClsFI_ACC_TJournalVouchers
        {
            get
            {
                return varFI_ACC_TJournalVouchers;
            }
        }
        public static Fi_acc_TPageLockingSystem ClsFi_acc_tPageLockingSystem
        {
            get
            {
                return varFi_acc_tPageLockingSystem;
            }
        }

        
        public static FI_ACC_TRecurringVoucherTemplate ClsFI_ACC_TRecurringVoucherTemplate
        {
            get
            {
                return varFI_ACC_TRecurringVoucherTemplate;
            }
        }
        public static FI_ACC_TVoucher ClsFI_ACC_TVoucher
        {
            get
            {
                return varFI_ACC_TVoucher;
            }
        }
        public static FI_ACC_MVoucherSetting ClsFI_ACC_MVoucherSetting
        {
            get
            {
                return varFI_ACC_MVoucherSetting;
            }
        }

        public static FI_ACC_MPurchaseAccountDefination ClsFI_ACC_MPurchaseAccountDefination
        {
            get
            {
                return varFI_ACC_MPurchaseAccountDefination;
            }
        }

        public static FI_ACC_TYearEndProcess ClsFI_ACC_TYearEndProcess
        {
            get
            {
                return varFI_ACC_TYearEndProcess;
            }
        }
        public static FI_ACC_MChartOfAccount ClsFI_ChartOfAccount
        {
            get
            {
                return varClsFI_ACC_ChartOfAccount;
            }
        }

        #endregion

        #region Class_Initialization

        public static void Initialize_ClsFI_Acc_MPostingAccountDefination()
        {
            varClsFI_Acc_MPostingAccountDefination = new FI_Acc_MPostingAccountDefination();
        }
        public static void Initialize_ClsFI_ACC_MItemAccountDefination()
        {
            varclsFI_ACC_MItemAccountDefination = new FI_ACC_MItemAccountDefinition();
        }

        public static void Initialize_ClsFI_ACC_MAccountGroup()
        {
            varFI_ACC_MAccountGroup = new FI_ACC_MAccountGroup();
        }

        public static void Initialize_ClsFI_ACC_MBankCashAccountDefinition()
        {
            varFI_ACC_MBankCashAccountDefinition = new FI_ACC_MBankCashAccountDefinition();
        }

        public static void Initialize_ClsFI_ACC_MChartOfAccount()
        {
            varFI_ACC_MChartOfAccount = new FI_ACC_MChartOfAccount();
        }

        public static void Initialize_ClsFI_ACC_MCustomerGroupAccountDefination()
        {
            varFI_ACC_MCustomerGroupAccountDefination = new FI_ACC_MCustomerGroupAccountDefination();
        }

        public static void Initialize_ClsFI_ACC_MGeneralLedgerAccount()
        {
            varFI_ACC_MGeneralLedgerAccount = new FI_ACC_MGeneralLedgerAccount();
        }

        public static void Initialize_ClsFI_ACC_MGeneralLedgerAccount_CompanyConfiguration()
        {
            varFI_ACC_MGeneralLedgerAccount_CompanyConfiguration = new FI_ACC_MGeneralLedgerAccount_CompanyConfiguration();
        }

        public static void Initialize_ClsFI_ACC_MGroupTCDDetail()
        {
            varFI_ACC_MGroupTCDDetail = new FI_ACC_MGroupTCDDetail();
        }

        public static void Initialize_ClsFI_ACC_MPayTerm()
        {
            varFI_ACC_MPayTerm = new FI_ACC_MPayTerm();
        }

        public static void Initialize_ClsFI_ACC_MExchangeRate()
        {
            varFI_ACC_MExchangeRate = new FI_ACC_MExchangeRate();
        }

        public static void Initialize_ClsFI_ACC_MSupplierGroupAccountDefination()
        {
            varFI_ACC_MSupplierGroupAccountDefination = new FI_ACC_MSupplierGroupAccountDefination();
        }

        public static void Initialize_ClsFI_ACC_MTCD()
        {
            varFI_ACC_MTCD = new FI_ACC_MTCD();
        }

        public static void Initialize_ClsFI_ACC_MTCDAccountDefination()
        {
            varFI_ACC_MTCDAccountDefination = new FI_ACC_MTCDAccountDefination();
        }

        public static void Initialize_ClsFI_ACC_MTCDSlabDetail()
        {
            varFI_ACC_MTCDSlabDetail = new FI_ACC_MTCDSlabDetail();
        }

        public static void Initialize_ClsFI_ACC_TContra()
        {
            varFI_ACC_TContra = new FI_ACC_TContra();
        }

        public static void Initialize_ClsFI_ACC_TCreateInitialBalances()
        {
            varFI_ACC_TCreateInitialBalances = new FI_ACC_TCreateInitialBalances();
        }

        public static void Initialize_ClsFI_ACC_TJournalVouchers()
        {
            varFI_ACC_TJournalVouchers = new FI_ACC_TJournalVouchers();
        }
        public static void Initialize_ClsFI_ACC_TVoucher()
        {
            varFI_ACC_TVoucher = new FI_ACC_TVoucher();
        }

        public static void Initialize_varClsFI_TYearEndProcess()
        {
            varClsFI_TYearEndProcess = new FI_TYearEndProcess();
        }

        public static void Initialize_ClsFI_ACC_TRecurringVoucherTemplate()
        {
            varFI_ACC_TRecurringVoucherTemplate = new FI_ACC_TRecurringVoucherTemplate();
        }

        public static void Initialize_ClsFI_ACC_MVoucherSetting()
        {
            varFI_ACC_MVoucherSetting = new FI_ACC_MVoucherSetting();
        }

        public static void Initialize_ClsFI_ACC_MPurchaseAccountDefination()
        {
            varFI_ACC_MPurchaseAccountDefination = new FI_ACC_MPurchaseAccountDefination();
        }
        public static void Initialize_ClsFi_acc_tPageLockingSystem()
        {
            varFi_acc_tPageLockingSystem = new Fi_acc_TPageLockingSystem();
        }
        
        public static void Initialize_ClsFI_ACC_TYearEndProcess()
        {
            varFI_ACC_TYearEndProcess = new FI_ACC_TYearEndProcess();
        }
        public static void Initialize_ClsFI_ChartOfAccount()
        {
            varClsFI_ACC_ChartOfAccount = new FI_ACC_MChartOfAccount();
        }


        #endregion
    }
}
