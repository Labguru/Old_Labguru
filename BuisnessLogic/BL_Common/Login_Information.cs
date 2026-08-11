using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Configuration;

namespace BL_Common
{
    public class Login_Information
    {
        public Login_Information()
        {
            LoginApplicationID = 0;
            LocalCurrencyID = 0;
            LoginReferenceID = 0;
            LoginUserID = 0;
            LoginUser = "";
            LoginCustomerID = 0;
            LoginCustomer = "";
            LoginCustomerCode = "";
            LoginPreferenceFeedBackID = 0;
            LoginRoleTypeID = 0;
            LoginLanguageID = 0;
            OrganizationLanguageID = 0;
            LoginCompanyID = 0;
            LoginCompany = "";
            FinancialYearClose = false;
            FinancialYearClose_New = false;
            MultiLanguageSupported = false;
            ReportInvoiceMessage = "";
            ReportChallanMessage = "";
            LoginOrganizationUnit = "";
            LoginFinancialYear = "";
            LoginUserRole = "";
            LoginFinancialYearID = 0;
            LoginShowPendingJobInDuration = 0;
            AmendmentIsCompulsory = false;
            LoginCompanyChartOfAccountID = 0;
            LoginCompanyChartOfAccountCode = "";
            LoginCompanyChartOfAccount = "";
            LoginOrganizationUnitID = 0;
            LoginOrganization = "";
            LoginCompanyCode = "";
            LoginOrganizationUnitCode = "";
            LoginOrganizationID = 0;
            LaxmiDentalEmailID = "";
            Password = "";
            varSessiontimeout = 15;
            varFeedbackEmailContent = "";
            LoginPurchaseOrganizationID = 0;
            //sudhir
            LoginCompanyControllingAreaID = 0;
            //Gokul
            LoginCompanyCountryID = 0;
            RoleTypeID = 0;
            StampValidDuration = 0;
            //Neha
            LoginOULegacyCode = "";
            LoginUserDescription = "";
            LastSalaryProcessedMonth = 0;
            LastSalaryProcessedYear = 0;
            Do_Not_Allow_PastDateEntry = false;
            Do_Not_Allow_FutureDateEntry = false;
            Is_SuperAdmin = true;
            AllowChargeRedoCase = false;
            AllowChangePurchaseRate = false;

        }

        #region Property_Variable_Declaration

        public static string varConnectionString = ConfigurationManager.ConnectionStrings["DentaSoftConnectionString"].ToString();
        public static string varConnectionStringTransfer = "";//ConfigurationManager.ConnectionStrings["DentaSoftConnectionStringTransfer"].ToString();//Sudhir
        //public static string varConnectionStringTransfer = ConfigurationManager.ConnectionStrings["DentaSoftConnectionStringTransfer"].ToString();//Sudhir

        public static string varConnectionString_T1 = ConfigurationManager.ConnectionStrings["DentaSoftConnectionString_T1"].ToString();
        public static string varConnectionString_Netxs = ConfigurationManager.ConnectionStrings["DentaSoftConnectionString_netxs"].ToString();//Srinivas
        public static string varConnectionString_NitgenAccessManager = ConfigurationManager.ConnectionStrings["DentaSoftConnectionString_NitgenAccessManager"].ToString();//Srinivas

        private byte varLoginLanguageID;
        private byte varOrganizationLanguageID;
        private int varLoginUserID;
        private int varLoginCustomerID;
        private string varLoginCustomer;
        private string varLoginCustomerCode;
        private int varLoginPreferenceFeedBackID;
        private int varLoginCompanyID;
        private bool varFinancialYearClose;
        private bool varFinancialYearClose_New;
        private bool varMultiLanguageSupported;
        private DateTime varCompanyFinYearStartingDate;
        private DateTime varCompanyFinYearEndingDate;
        private DateTime varLoginFinYearStartingDate;
        private DateTime varLoginFinYearEndingDate;
        private DateTime varOUCalenderStartingDate;
        private string varLoginUser;
        private string varLoginOrganizationUnit;
        private string varLoginFinancialYear;
        private string varLoginUserRole;
        private string varLoginCompany;
        private byte[] varLoginCompanyLogo;
        private int varLoginFinancialYearID;
        private DateTime varNullDate;
        private DateTime varServerDate;
        private bool varAmendmentIsCompulsory;
        private byte varLoginRoleTypeID;
        private int varLoginRoleID;
        private int varLoginCompanyChartOfAccountID;
        private string varLoginCompanyChartOfAccountCode;
        private string varLoginCompanyChartOfAccount;
        private int varLoginReferenceID;
        private int varLocalCurrencyID;
        private int varLoginOrganizationUnitID;
        private string varLoginOrganization;
        private string varLoginCompanyCode;
        private string varLoginOrganizationUnitCode;
        private byte varLoginApplicationID;
        private int varLoginOrganizationID;
        private short varLoginShowPendingJobInDuration;
        private string varReportInvoiceMessage;
        private string varReportChallanMessage;

        private int varCompanyFirstPhaseFrom;
        private int varCompanyFirstPhaseTo;

        private byte varLoginTypeID;

        private int varLoginBranchID;
        private string varLoginBranchCode;
        private string varLoginBranch;

        private int varLoginDoctorID;
        private string varLoginDoctorCode;
        private string varLoginDoctor;

        private string varLaxmiDentalEmailID;
        private string varEmailIDForQualityFeedBack;
        private string varPassword;

        private string varCompanyEmailAddress;
        private string varCompanyEmailPassword;
        private bool varStopSMS;

        private int varSessiontimeout;
        private string varFeedbackEmailContent;
        private byte varNatureOfBusinessID;
        private bool varChangePrice;
        private int varLoginPurchaseOrganizationID;
        private int varLoginWarehouseID;
        private bool varPrintReportHeaderOnEachPage;
        private bool varPrintCompanyInformationOnEachPage;
        //private bool varIncludeDeactiveInformationInReport;
        private bool varParentCustomer;


        private int varLoginSalesOrganizationID;
        private string varLoginSalesOrganizationCode;
        private string varLoginSalesOrganization;
        private byte varLoginCompanyNatureID;
        private int varLoginCompanyFinYearReferenceID;
        private int varLoginPayrollCalendarID;
        private string varLoginPayrollCalendarCode;
        private string varLoginPayrollCalendar;
        private string varLoginFinancialYearCode;
        //sudhir controlling
        private int varLoginCompanyControllingAreaID;
        //Gokul
        private int VarLoginCompanyCountryID;
        private int VarRoleTypeID;
        private int VarStampValidDuration;


        private string varLoginCompanyControllingAreaCode;
        private string varLoginCompanyControllingArea;
        private int varDefaultZoomPercentage;
        private string varLoginOULegacyCode;
        private string varLoginUserDescription;
        private int varLastSalaryProcessedMonth;
        private int varLastSalaryProcessedYear;


        private string varLoginLastDateTime;
        private string varMailBoxLayerApiKey;
        private bool varDo_Not_Allow_PastDateEntry;
        private bool varDo_Not_Allow_FutureDateEntry;
        private bool varIs_SuperAdmin;
        private bool varAllowChargeRedoCase;
        private bool varAllowChangePurchaseRate;
        #endregion

        #region Property_Declaration
        public string CompanyEmailAddress
        {
            get
            {
                return varCompanyEmailAddress;
            }
            set
            {
                varCompanyEmailAddress = value;
            }
        }
        public string CompanyEmailPassword
        {
            get
            {
                return varCompanyEmailPassword;
            }
            set
            {
                varCompanyEmailPassword = value;
            }
        }

        public bool StopSMS
        {
            get
            {
                return varStopSMS;
            }
            set
            {
                varStopSMS = value;
            }
        }
        public int LoginWarehouseID
        {
            get
            {
                return varLoginWarehouseID;
            }
            set
            {
                varLoginWarehouseID = value;
            }
        }
        public int LoginPurchaseOrganizationID
        {
            get
            {
                return varLoginPurchaseOrganizationID;
            }
            set
            {
                varLoginPurchaseOrganizationID = value;
            }
        }

        public string FeedbackEmailContent
        {
            get
            {
                return varFeedbackEmailContent;
            }
            set
            {
                varFeedbackEmailContent = value;
            }
        }
        public int Sessiontimeout
        {
            get
            {
                return varSessiontimeout;
            }
            set
            {
                varSessiontimeout = value;
            }
        }

        public string LaxmiDentalEmailID
        {
            get
            {
                return varLaxmiDentalEmailID;
            }
            set
            {
                varLaxmiDentalEmailID = value;
            }
        }
        public string EmailIDForQualityFeedBack
        {
            get
            {
                return varEmailIDForQualityFeedBack;
            }
            set
            {
                varEmailIDForQualityFeedBack = value;
            }
        }
        public string Password
        {
            get
            {
                return varPassword;
            }
            set
            {
                varPassword = value;
            }
        }

        public int CompanyFirstPhaseFrom
        {
            get
            {
                return varCompanyFirstPhaseFrom;
            }
            set
            {
                varCompanyFirstPhaseFrom = value;
            }
        }
        public int CompanyFirstPhaseTo
        {
            get
            {
                return varCompanyFirstPhaseTo;
            }
            set
            {
                varCompanyFirstPhaseTo = value;
            }
        }

        public int LoginOrganizationID
        {
            get
            {
                return varLoginOrganizationID;
            }
            set
            {
                varLoginOrganizationID = value;
            }
        }

        public int LoginSalesOrganizationID
        {
            get
            {
                return varLoginSalesOrganizationID;
            }
            set
            {
                varLoginSalesOrganizationID = value;
            }
        }

        public int LoginDistributedOrganizationID
        {
            get
            {
                return varLoginOrganizationID;
            }
            set
            {
                varLoginOrganizationID = value;
            }
        }

        public byte LoginApplicationID
        {
            get
            {
                return varLoginApplicationID;
            }
            set
            {
                varLoginApplicationID = value;
            }
        }

        public int LocalCurrencyID
        {
            get
            {
                return varLocalCurrencyID;
            }
            set
            {
                varLocalCurrencyID = value;
            }
        }
        public int LoginReferenceID
        {
            get
            {
                return varLoginReferenceID;
            }
            set
            {
                varLoginReferenceID = value;
            }
        }

        public int LoginUserID
        {
            get
            {
                return varLoginUserID;
            }
            set
            {
                varLoginUserID = value;
            }
        }

        public int LoginCustomerID
        {
            get
            {
                return varLoginCustomerID;
            }
            set
            {
                varLoginCustomerID = value;
            }
        }
        public string LoginCustomer
        {
            get
            {
                return varLoginCustomer;
            }
            set
            {
                varLoginCustomer = value;
            }
        }
        public string LoginCustomerCode
        {
            get
            {
                return varLoginCustomerCode;
            }
            set
            {
                varLoginCustomerCode = value;
            }
        }

        public byte LoginTypeID
        {
            get
            {
                return varLoginTypeID;
            }
            set
            {
                varLoginTypeID = value;
            }
        }


        public int LoginBranchID
        {
            get
            {
                return varLoginBranchID;
            }
            set
            {
                varLoginBranchID = value;
            }
        }

        public string LoginBranchCode
        {
            get
            {
                return varLoginBranchCode;
            }
            set
            {
                varLoginBranchCode = value;
            }
        }

        public string LoginBranch
        {
            get
            {
                return varLoginBranch;
            }
            set
            {
                varLoginBranch = value;
            }
        }

        public int LoginDoctorID
        {
            get
            {
                return varLoginDoctorID;
            }
            set
            {
                varLoginDoctorID = value;
            }
        }

        public string LoginDoctorCode
        {
            get
            {
                return varLoginDoctorCode;
            }
            set
            {
                varLoginDoctorCode = value;
            }
        }

        public string LoginDoctor
        {
            get
            {
                return varLoginDoctor;
            }
            set
            {
                varLoginDoctor = value;
            }
        }



        public int LoginPreferenceFeedBackID
        {
            get
            {
                return varLoginPreferenceFeedBackID;
            }
            set
            {
                varLoginPreferenceFeedBackID = value;
            }
        }

        public byte LoginRoleTypeID
        {
            get
            {
                return varLoginRoleTypeID;
            }
            set
            {
                varLoginRoleTypeID = value;
            }
        }

        public int LoginRoleID
        {
            get
            {
                return varLoginRoleID;
            }
            set
            {
                varLoginRoleID = value;
            }
        }

        public byte LoginLanguageID
        {
            get
            {
                return varLoginLanguageID;
            }
            set
            {
                varLoginLanguageID = value;
            }
        }

        public byte OrganizationLanguageID
        {
            get
            {
                return varOrganizationLanguageID;
            }
            set
            {
                varOrganizationLanguageID = value;
            }
        }

        public int LoginCompanyID
        {
            get
            {
                return varLoginCompanyID;
            }
            set
            {
                varLoginCompanyID = value;
            }
        }

        public bool FinancialYearClose
        {
            get
            {
                return varFinancialYearClose;
            }
            set
            {
                varFinancialYearClose = value;
            }
        }

        public bool FinancialYearClose_New
        {
            get
            {
                return varFinancialYearClose_New;
            }
            set
            {
                varFinancialYearClose_New = value;
            }
        }

        public bool MultiLanguageSupported
        {
            get
            {
                return varMultiLanguageSupported;
            }
            set
            {
                varMultiLanguageSupported = value;
            }
        }
        public DateTime CompanyFinYearStartingDate
        {
            get
            {
                return varCompanyFinYearStartingDate;
            }
            set
            {
                varCompanyFinYearStartingDate = value;
            }
        }
        public DateTime CompanyFinYearEndingDate
        {
            get
            {
                return varCompanyFinYearEndingDate;
            }
            set
            {
                varCompanyFinYearEndingDate = value;
            }
        }
        public DateTime LoginFinYearStartingDate
        {
            get
            {
                return varLoginFinYearStartingDate;
            }
            set
            {
                varLoginFinYearStartingDate = value;
            }
        }


        public string LoginLastDateTime
        {
            get
            {
                return varLoginLastDateTime;
            }
            set
            {
                varLoginLastDateTime = value;
            }
        }
        public string MailBoxLayerApiKey
        {
            get
            {
                return varMailBoxLayerApiKey;
            }
            set
            {
                varMailBoxLayerApiKey = value;
            }
        }

        

        public DateTime LoginFinYearEndingDate
        {
            get
            {
                return varLoginFinYearEndingDate;
            }
            set
            {
                varLoginFinYearEndingDate = value;
            }
        }

        public DateTime LoginOUCalenderStartingDate
        {
            get
            {
                return varOUCalenderStartingDate;
            }
            set
            {
                varOUCalenderStartingDate = value;
            }
        }

        public string LoginUser
        {
            get
            {
                return varLoginUser;
            }
            set
            {
                varLoginUser = value;
            }
        }

        public string LoginOrganizationUnit
        {
            get
            {
                return varLoginOrganizationUnit;
            }
            set
            {
                varLoginOrganizationUnit = value;
            }
        }

        public string LoginFinancialYear
        {
            get
            {
                return varLoginFinancialYear;
            }
            set
            {
                varLoginFinancialYear = value;
            }
        }
        public string LoginUserRole
        {
            get
            {
                return varLoginUserRole;
            }
            set
            {
                varLoginUserRole = value;
            }
        }

        public string LoginCompany
        {
            get
            {
                return varLoginCompany;
            }
            set
            {
                varLoginCompany = value;
            }
        }


        public byte[] LoginCompanyLogo
        {
            get
            {
                return varLoginCompanyLogo;
            }
            set
            {
                varLoginCompanyLogo = value;
            }
        }


        public byte NatureOfBusinessID
        {
            get
            {
                return varNatureOfBusinessID;
            }
            set
            {
                varNatureOfBusinessID = value;
            }
        }

        public bool ChangePrice
        {
            get
            {
                return varChangePrice;
            }
            set
            {
                varChangePrice = value;
            }
        }

        public int LoginFinancialYearID
        {
            get
            {
                return varLoginFinancialYearID;
            }
            set
            {
                varLoginFinancialYearID = value;
            }
        }

        public DateTime NullDate
        {
            get
            {
                return varNullDate;
            }
            set
            {
                varNullDate = value;
            }
        }

        public DateTime ServerDate
        {
            get
            {
                return varServerDate;
            }
            set
            {
                varServerDate = value;
            }
        }

        public string ComputerName
        {
            get
            {
                return Environment.MachineName;
            }
        }

        public bool AmendmentIsCompulsory
        {
            get
            {
                return varAmendmentIsCompulsory;
            }
            set
            {
                varAmendmentIsCompulsory = value;
            }
        }

        public int LoginCompanyChartOfAccountID
        {
            get
            {
                return varLoginCompanyChartOfAccountID;
            }
            set
            {
                varLoginCompanyChartOfAccountID = value;
            }
        }

        public string LoginCompanyChartOfAccountCode
        {
            get
            {
                return varLoginCompanyChartOfAccountCode;
            }
            set
            {
                varLoginCompanyChartOfAccountCode = value;
            }
        }

        public string LoginCompanyChartOfAccount
        {
            get
            {
                return varLoginCompanyChartOfAccount;
            }
            set
            {
                varLoginCompanyChartOfAccount = value;
            }
        }
        public int LoginOrganizationUnitID
        {
            get
            {
                return varLoginOrganizationUnitID;
            }
            set
            {
                varLoginOrganizationUnitID = value;
            }
        }

        public string LoginOrganization
        {
            get
            {
                return varLoginOrganization;
            }
            set
            {
                varLoginOrganization = value;
            }
        }



        public string LoginCompanyCode
        {
            get
            {
                return varLoginCompanyCode;
            }
            set
            {
                varLoginCompanyCode = value;
            }
        }

        public string LoginOrganizationUnitCode
        {
            get
            {
                return varLoginOrganizationUnitCode;
            }
            set
            {
                varLoginOrganizationUnitCode = value;
            }
        }

        public short LoginShowPendingJobInDuration
        {
            get
            {
                return varLoginShowPendingJobInDuration;
            }
            set
            {
                varLoginShowPendingJobInDuration = value;
            }
        }

        public string ReportInvoiceMessage
        {
            get
            {
                return varReportInvoiceMessage;
            }
            set
            {
                varReportInvoiceMessage = value;
            }
        }
        public string ReportChallanMessage
        {
            get
            {
                return varReportChallanMessage;
            }
            set
            {
                varReportChallanMessage = value;
            }
        }

        public bool PrintReportHeaderOnEachPage
        {
            get
            {
                return varPrintReportHeaderOnEachPage;
            }
            set
            {
                varPrintReportHeaderOnEachPage = value;
            }
        }

        public bool PrintCompanyInformationOnEachPage
        {
            get
            {
                return varPrintCompanyInformationOnEachPage;
            }
            set
            {
                varPrintCompanyInformationOnEachPage = value;
            }
        }

        public bool IsParentCustomer
        {
            get
            {
                return varParentCustomer;
            }
            set
            {
                varParentCustomer = value;
            }
        }

        public string LoginSalesOrganizationCode
        {
            get
            {
                return varLoginSalesOrganizationCode;
            }
            set
            {
                varLoginSalesOrganizationCode = value;
            }
        }
        public string LoginSalesOrganization
        {
            get
            {
                return varLoginSalesOrganization;
            }
            set
            {
                varLoginSalesOrganization = value;
            }
        }
        public byte LoginCompanyNatureID
        {
            get
            {
                return varLoginCompanyNatureID;
            }
            set
            {
                varLoginCompanyNatureID = value;
            }
        }
        public int LoginCompanyFinYearReferenceID
        {
            get
            {
                return varLoginCompanyFinYearReferenceID;
            }

            set
            {
                varLoginCompanyFinYearReferenceID = value;
            }

        }
        public int LoginPayrollCalendarID
        {
            get
            {
                return varLoginPayrollCalendarID;
            }
            set
            {
                varLoginPayrollCalendarID = value;
            }
        }

        public string LoginPayrollCalendarCode
        {
            get
            {
                return varLoginPayrollCalendarCode;
            }
            set
            {
                varLoginPayrollCalendarCode = value;
            }
        }
        public string LoginPayrollCalendar
        {
            get
            {
                return varLoginPayrollCalendar;
            }
            set
            {
                varLoginPayrollCalendar = value;
            }
        }
        public string LoginFinancialYearCode
        {
            get
            {
                return varLoginFinancialYearCode;
            }
            set
            {
                varLoginFinancialYearCode = value;
            }
        }
        //sudhir Controlling //LoginCompanyCountryID
        public int LoginCompanyControllingAreaID
        {
            get
            {
                return varLoginCompanyControllingAreaID;
            }
            set
            {
                varLoginCompanyControllingAreaID = value;
            }
        }
        //Gokul RoleTypeID StampValidDuration
        public int LoginCompanyCountryID
        {
            get
            {
                return VarLoginCompanyCountryID;
            }
            set
            {
                VarLoginCompanyCountryID = value;
            }
        }
        public int StampValidDuration
        {
            get
            {
                return VarStampValidDuration;
            }
            set
            {
                VarStampValidDuration = value;
            }
        }
        public int RoleTypeID
        {
            get
            {
                return VarRoleTypeID;
            }
            set
            {
                VarRoleTypeID = value;
            }
        }
        public string LoginCompanyControllingAreaCode
        {
            get
            {
                return varLoginCompanyControllingAreaCode;
            }
            set
            {
                varLoginCompanyControllingAreaCode = value;
            }
        }
        public string LoginCompanyControllingArea
        {
            get
            {
                return varLoginCompanyControllingArea;
            }
            set
            {
                varLoginCompanyControllingArea = value;
            }
        }
        //added by sudhir
        public int DefaultZoomPercentage
        {
            get
            {
                return varDefaultZoomPercentage;
            }
            set
            {
                varDefaultZoomPercentage = value;
            }
        }

        //Neha
        public string LoginOULegacyCode
        {
            get
            {
                return varLoginOULegacyCode;
            }
            set
            {
                varLoginOULegacyCode = value;
            }
        }

        public string LoginUserDescription
        {
            get
            {
                return varLoginUserDescription;
            }
            set
            {
                varLoginUserDescription = value;
            }
        }

        public int LastSalaryProcessedMonth
        {
            get
            {
                return varLastSalaryProcessedMonth;
            }
            set
            {
                varLastSalaryProcessedMonth = value;
            }
        }
        public int LastSalaryProcessedYear
        {
            get
            {
                return varLastSalaryProcessedYear;
            }
            set
            {
                varLastSalaryProcessedYear = value;
            }
        }

        public bool Do_Not_Allow_PastDateEntry
        {
            get
            {
                return varDo_Not_Allow_PastDateEntry;
            }
            set
            {
                varDo_Not_Allow_PastDateEntry = value;
            }
        }
        public bool Do_Not_Allow_FutureDateEntry
        {
            get
            {
                return varDo_Not_Allow_FutureDateEntry;
            }
            set
            {
                varDo_Not_Allow_FutureDateEntry = value;
            }
        }
        public bool AllowChargeRedoCase
        {
            get
            {
                return varAllowChargeRedoCase;
            }
            set
            {
                varAllowChargeRedoCase = value;
            }
        }
        public bool AllowChangePurchaseRate
        {
            get
            {
                return varAllowChangePurchaseRate;
            }
            set
            {
                varAllowChangePurchaseRate = value;
            }
        }
        public bool Is_SuperAdmin
        {
            get
            {
                return varIs_SuperAdmin;
            }
            set
            {
                varIs_SuperAdmin = value;
            }
        }
        
        //
        #endregion

        public void Initialize_Properties()
        {
            //LoginLanguageID = 0;
            //OrganizationLanguageID = 0;
            //LoginUserID = 0;
            //LoginCompanyID = 0;
            //LoginOrganizationUnitID = 0;
            //SelectedOrganizationID = 0;
            //LoginCompanyChartOfAccountID = 0;
            //LoginCompanyFinYearReferenceID = 0; 

            LoginApplicationID = 0;
            LocalCurrencyID = 0;
            LoginReferenceID = 0;
            LoginUserID = 0;
            LoginUser = "";
            LoginCustomerID = 0;
            LoginCustomer = "";
            LoginCustomerCode = "";
            LoginPreferenceFeedBackID = 0;
            LoginRoleTypeID = 0;
            LoginLanguageID = 0;
            OrganizationLanguageID = 0;
            LoginCompanyID = 0;
            LoginCompany = "";
            FinancialYearClose = false;
            FinancialYearClose_New = false;
            MultiLanguageSupported = false;
            //CompanyFinYearStartingDate = Convert.ToDateTime(System.DBNull.Value);
            //CompanyFinYearEndingDate = Convert.ToDateTime(System.DBNull.Value);
            //LoginFinYearStartingDate = Convert.ToDateTime(System.DBNull.Value);
            //LoginFinYearEndingDate = Convert.ToDateTime(System.DBNull.Value);
            //LoginOUCalenderStartingDate = Convert.ToDateTime(System.DBNull.Value);
            LoginOrganizationUnit = "";
            LoginFinancialYear = "";
            LoginUserRole = "";
            LoginFinancialYearID = 0;
            LoginShowPendingJobInDuration = 0;
            //NullDate = Convert.ToDateTime(System.DBNull.Value);
            //ServerDate = Convert.ToDateTime(System.DBNull.Value);
            AmendmentIsCompulsory = false;
            LoginCompanyChartOfAccountID = 0;
            LoginCompanyChartOfAccountCode = "";
            LoginCompanyChartOfAccount = "";
            LoginOrganizationUnitID = 0;
            LoginOrganization = "";
            LoginCompanyCode = "";
            LoginOrganizationUnitCode = "";
            LoginOrganizationID = 0;
            LoginPurchaseOrganizationID = 0;
            Do_Not_Allow_PastDateEntry = false;
            Do_Not_Allow_FutureDateEntry = false;
            Is_SuperAdmin = true;
            AllowChargeRedoCase = false;
            AllowChangePurchaseRate = false;
        }

        #region Objecttype_Property_Variable_Declaration

        private static System.Data.SqlClient.SqlConnection varSQL_MyConnection = new System.Data.SqlClient.SqlConnection(varConnectionString);

        #endregion
    }
}
