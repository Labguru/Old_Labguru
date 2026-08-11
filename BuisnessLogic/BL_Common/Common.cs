using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Reflection;


namespace BL_Common
{
    public class Common
    {
        public static int Const_FirstPhaseID = 1;
        public static int Const_ComponentSearch_GridPageSize = 50;
        public const decimal Const_Local_Exchange_Rate = 1;
        public const int Const_On_First_Record = 0;
        public const string Const_Database_User = "[dbo]";
        public const int Const_Max_Attributes_For_InfoType_Item = 20;
        public const int Const_SQLCommand_CommandTimeout = 0;
        public const int Const_SQLCommand_CommandTimeout_45 = 45;
        public const byte Const_Zero_Value = 0;
        public const string Const_Zero_Value_In_String_DataType = "0";
        public const string Const_Search_Component_SQLDataAdapter_Session = "Search_Component_SQLDataAdapter_DataSet";
        public const byte Const_DataSet_Table_ScreenPrivilege = 0;
        public const byte Const_DataSet_Table_ScreenErrorMessage = 1;
        public const byte Const_DataSet_Table_AutomaticNumberingSystem = 2;
        public const byte Const_DataSet_Table_ScreenLabelInformation = 3;
        public const int Const_Numberingsystem_ItemCount = 0;
        public const byte Const_DataSet_Table_CommonErrorMessages = 0;
        public const byte Const_DataSet_Table_Auto_Table_Default_Value = 1;
        public const string Const_One_Value_In_String_DataType = "1";
        public const string Const_CustomerPortal_Branch = "CustomerPortal_Branch";
        public const string Const_CustomerPortal_Branch_Doctor = "CustomerPortal_Branch_Doctor";
        public const string Const_Admin_City_Mapping = "Admin_City_Mapping";
        public const string Const_Admin_Station_Mapping = "Admin_Station_Mapping";
        public const string Const_Login_Information_Session = "Login_Information";
        public const string Const_Application_Initial_Information = "Application_Initial_Information_DataSet";
        public const string Const_Search_Component_Session = "Search_Component_DataSet";
        public const string Const_Search_Report_Session = "Report_DataSet";
        public const string Const_MultiShadeIndication = "#97b8e8";
        public const string Const_BackColor_Of_MappedRow = "#EBEBE0";
        public const string Const_ForeColor = "#00628b";
        public const string Const_BackColor_Of_UnMappedRow = "#FFFFFF";
        public const string Const_CultureInfo_Arabic = "ar-SA";
        public const string Const_CultureInfo_English = "en-US";
        public const string Const_Common_StockTransfer_Data_Session = "General_StockTransfer_DataSet";
        public const string Enum_Hyperlink_Visited = "#8a8686";
        public const int Const_BridgeID = 4;
        public const int Const_Common_SaleOrderSource_Offline = 2;
        public const int Const_Common_SaleOrderSource_Export = 3;
        public const int Const_Common_SaleOrderSource_Online = 1;

        //$$$ OLD PATTERN @"\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*";
        public const string Const_Email_Validation_Pattern = @"^(([\w-]+\.)+[\w-]+|([a-zA-Z]{1}|[\w-]{2,}))@"
     + @"((([0-1]?[0-9]{1,2}|25[0-5]|2[0-4][0-9])\.([0-1]?
				[0-9]{1,2}|25[0-5]|2[0-4][0-9])\."
     + @"([0-1]?[0-9]{1,2}|25[0-5]|2[0-4][0-9])\.([0-1]?
				[0-9]{1,2}|25[0-5]|2[0-4][0-9])){1}|"
     + @"([a-zA-Z]+[\w-]+\.)+[a-zA-Z]{2,4})$";
        public const string Const_ScanRx = "ScanRx";
        public const string Const_BlockSpecialChar_Pattern = @"^[a-zA-Z0-9]+$";
        //MM
        public const string Const_MM_Common_StorageSectionWiseInfo = "MM_Common_StorageSectionWiseInfo";
        public const string Const_ItemAttribute_Session = "ItemAttribute_Dataset";

        //public const string Const_Password_Validation_Pattern = @"(?!^[0-9]*$)(?!^[a-zA-Z]*$)^([a-zA-Z0-9]{8})$";
        public const int Const_Password_length = 8;
        public const string Const_Unicel_UserName = "Illusion";
        public const string Const_Unicel_PassWord = "p!N1a@j3";
        public const string Const_Languagewise_Data_Session = "Languagewise_Data_DataSet";
        public const string Const_Languagewise_Data_Session_Detail = "Languagewise_Data_DataSet_Detail";
        public const string Const_Languagewise_Data_Session_ForAddressContact = "AddressContact_Languagewise_Data_DataSet";
        public const string Const_JobEntry_MultipleShade_Session = "JobEntry_MultipleShade_Session";
        public const string Const_JobEntry_ToothPreference_Session = "JobEntry_ToothPreference_Session";
        public const string Const_Common_TCDDetail_Session = "Common_TCDDetail_Session_Dataset";
        public const string Const_AddressContactInformation_Data_Session = "General_AddressContactInformation_SerialNoWise_DataSet";
        public const string Const_DataTable_RPTLabelInformation_Session = "Const_DataTable_RPTLabelInformation_Session";
        public const string Const_PageLock_Message = "This page is restricted to enter any record for the selected date. Kindly contact Naresh Thanvi.";
        public const string Const_Reverify_Message = "Please Re-Verify this Transaction Entry as Debit and Credit amount in respective ledger account should Match.For further details contact Naresh Thanvi.";

        public const int Const_Unique_Key_Violation = 2601;
        public const int Const_Foreign_Key_Violation = 547;
        public const int Account_Not_Defined_Violation = 60001;
        public const double Const_Decimal_Max_Value = 922337203685476.5807;
        public const short Const_Sys_Admin_User_ID = 1;
        public const int Const_Sys_Admin_Role_ID = 1;
        public const int Const_Primary_Key_Violation = 2627;

        public const int Const_DataSet_Table_Exceed_InvoiceNo = 60001;
        public const int Const_DataSet_Table_No_NumberingSystem_For_Selected_TranDate = 60002;

        public const string Const_Search_Component_Result_Session = "Search_Component_Result_DataSet";
        //sudhir for account
        public const string Const_Common_CostCenterDetail_Session = "Common_CostCenter_Session_Dataset";

        //Old Sriniwas--
       

        public const string Const_GSTEffectiveDate = "2017-12-22";//It will Effective from 31st Oct. Note: Don't change Date format.
        public const string Const_GSTEffectiveDate_DirectSale = "2017-10-30";//It will Effective from 31st Oct. Note: Don't change Date format.
        public const string Const_Adjustmentamount_EffectiveDate = "2018-04-10";//It will Effective from 31st Oct. Note: Don't change Date format.



        //rupesh for InvoiceNumber validation
        public const bool Const_InvoiceNumber_LenthRestriction = false;
        public const string Const_InvoiceNumber_LenthRestriction_Message = "Invoice Number should be exact 16 characters only";
        public const int Const_InvoiceNumber_Length = 16;
        public const int Const_CurrencyID_INR = 59;
        //rupesh for Transactiondate validation
        public const bool Const_Transactiondate_EntryRestriction = false;
        public const string Const_Transactiondate_EntryRestriction_Message = "Transactiondate should not be less than server date";
        public const string PP_TJOBENTRY_SOURCE_JOBENTRY = "Job Entry";
        public const string PP_TJOBENTRY_SOURCE_ALIGNERS = "Job Entry Aligners";
        public const string PP_TJOBENTRY_SOURCE_USA = "Job Entry USA";
        public const bool VALIDATE_EMAILID = true;

        public const int Const_Active_Aligner_ID = 1498;

        public const string Const_ExportRights = "10000601,20002366,10000601, 10000498,10000577,admin,suadmin,1027";
        public const bool const_CheckSession = true;

        public enum Enum_HR_MSalaryHead : byte
        {
            // Earning
            BASIC = 1,
            HRA = 2,
            EDU_ALLOW = 3,
            LTA = 4,
            CON_ALLOW = 5,
            MED_ALLOW = 6,
            NIGHTSHIFT = 7,
            ERALYSHIFT = 8,
            ADJUST = 9,

            //Deduction
            PTAX = 10,
            PF = 11,
            SOCIETY = 12,
            ESIC = 13,
            ADVANCE = 14,
            LOAN = 15,
            LOAN_INTEREST = 16,
            TDS = 17

        }

        public enum Enum_SA_CaseEntry_Stage : byte
        {
            Review = 1,
            VS = 2,
            Fabrication = 3
        }


        public enum Enum_Document_Location : int
        {
            Physical_Location = 1,
            Azure_Location = 2
        }

        public enum Enum_Auto_RM_acc_CustorderInvoiceCategory : byte
        {
            Dropship_Invoice = 1,
            Regular_Invoice = 2,
        }

        public enum Enum_Auto_hr_cashflowposting : byte
        {
            Earning = 1,
            Deduction = 2,
            Earning_Deduction = 3,
        }
        public enum Enum_Auto_pm_acc_supplierorderinvoicecategory : byte
        {
            Dropship_Invoice = 1,
            Regular_Invoice = 2,
        }
        public enum Auto_FI_NatureOfBusiness : byte
        {
            Construction = 1,
            Hotel = 2,
            Investment = 3,
            Manufacturing = 4,
            Trading = 5,
            RealEstate = 6
        }
        public enum Enum_Auto_FI_acc_tcdtaxcategory : byte
        {
            Advance = 1,
            Customs = 2,
            Excise = 3,
            Loyalty = 4,
            Regular = 5,
            Sales_Tax = 6,
            Service_Tax = 7,
            TCS = 8,
            VAT = 9,
        }
        public enum Enum_Auto_RM_ReceiptPaymentMode : byte
        {
            Bank = 1,
            Cash = 2,
            Voucher = 3,
            Card = 4,
        }
        public enum Enum_Auto_acc_paymentreceiptmode : byte
        {
            Cash = 1,
            Cheque = 2,
            Demand_Draft = 3,
            Direct_Debit = 4,
        }
        public enum Enum_Auto_RM_acc_CustOrderInvoiceGenerationType : byte
        {
            OneOrder_OneInvoice = 1,
            OnePackSlip_OneInvoice = 2,
            OneDropshipReceipt_OneInvoice = 3,
        }
        public enum Enum_Auto_fi_acc_bankcash : byte
        {
            Bank = 1,
            Cash = 2,
        }
        //sudhir
        public enum Enum_Auto_fi_aa_retirementtype : byte
        {
            Sale = 1,
            Write_Off = 2,
        }
        public enum Enum_Auto_acc_paymentreceiptroute : byte
        {
            Bank = 1,
            Cash = 2,
        }
        public enum Enum_Auto_HR_OtherPaymentDeduction : byte
        {
            Shift_OT = 1,
            Shift_Deduction = 2,
            Employee_Earning = 3,
            Employee_Deduction = 4,
            Sales_Commission = 5,
            Sales_Penalty = 6,
            Shift_OT_Bio_Metrics = 7,
            Shift_Deduction_Bio_Metrics = 8
        }
        public enum Enum_Auto_pm_acc_paymentto
        {
            Others = 1,
            Customer = 2,
            Employee = 3,
            Supplier = 4,
        }
        public enum Enum_Auto_rm_acc_ReceiptFrom
        {
            Others = 1,
            Supplier = 2,
            Employee = 3,
            Customer = 4
        }

        //rupesh for performance bonus salary slab
        public enum Enum_Auto_HR_MPerformanceBonus_TargetType
        {
            Daywise = 1,
            Weekwise = 2

        }

        //sudhir for account
        public enum Enum_Auto_sd_natureofbusiness : byte
        {
            Manufacturer_Purchase = 1,
            Dental_Lab = 2,
            Trader_Sale = 3,
        }

        public enum Enum_FolderID : int
        {
            Cases_Communication = 1,
            MM_Module = 2,
            CC_EmailAttachements = 3,
            QAFiles = 4,
            CustomerDocuments = 5,
            CustomerDesignDocuments = 6,
            CustomerDesignDocuments_Upload = 7,
            RX = 8,
            Job_Entry_Images = 9,
            Physical_Warranty_CardList = 10,
            SalesAnalysisMail = 11,
            NewJobEntryEmail = 12,
            NewCustomerEmail = 13,
            JobDeliveryMail = 14,
            JobDispatchMail = 15,
            ZeroAmountCasesMail = 16,
            PendingJobsMail = 17,
            Citywise_DispatchedJobsMail = 18,
            InvoiceAnalysisMail = 19,
            Verify_Barcodes_Stock = 20,
            Customer_Service_Invoice = 21,
            SalesComparison = 22,
            Stock_Transfer_Request = 23,
            Purchase_Order = 24,
            Pending_TCD = 25,
            Moving_Not_Moving_Item_Mail = 26,
            JobDeliveryDocuments = 27,
            CustomerInvoice_ClientService_Documents = 28,
            InvalidJobEntry = 29,
            InboundShippingDocument = 30,
            CustomerInvoice = 31,
            Stock_Report_mail = 32,
            Turn_Round_Days_Mail = 33,
            EmployeeAdvanceDocuments = 34,
            LoanSetupNew = 35,
            TDS = 36,
            PaySlip = 37,
            Pending_Job_Process_Mail_CityGroupwise = 38,
            Employee_Documents = 39,
            ASM_Feedback = 40,
            GoodsReceipt = 41,

            SundryPayment = 42,
            SupplierAdvancePayment = 43,
            SupplierDirectInvoice = 44,
            SupplierDebitCreditNote = 45,
            SupplierDebitCreditNoteWithoutInvoice = 46,
            SupplierAdjustmentVoucher = 47,
            InvoicePayment = 48,
            CustomerAdvanceReceipt = 49,
            CustomerDebitCreditNote = 50,
            CustomerDebitCreditNoteWithoutInvoice = 51,
            CustomerAdjustmentVoucher = 52,
            BalanceTransfer = 53,
            SundryReceipt = 54,
            InvoiceReceipt = 55,
            MISSEDELIVERY_City_Group_Wise = 56,
            SundryPayment_Bulk = 57,
            Single_JobEntry_Mail = 58,
            EmployeeAbsentDetails = 59,
            Verify_Stock = 60,
            CustomerFeedback = 61,
            Mismatch_Price_In_JobEntry = 62,
            Reporting_Log = 63,
            SalesOrder = 64,
            DM_Document_Category = 65,
            LABRX = 66,
            Chat = 67,
            EmployeeImage = 68,
            Reorder_Point_Mail = 69,
            DirectSale = 70,
            CustomerDirectInvoice = 71,
            SalesAnalysisMail_Kerela = 72,
            Flash = 73,
            Aligner = 74,
            EmployeeNotVerifiedAttendanceDetails = 75,
            CustomerCreditNoteSaleReturn = 76,
            Customer_weeklyChalan = 77,
            ItemImage = 78,
            NewJob_EntriesDigital_Cases_Mail = 79,
            NewJob_Entry_Sabka_Dentist_Mail = 80,
            Warranty_Card = 81,
            ENE_ServiceFile = 82,
            Patient_Entry_Images = 83,
            IncrementSlip = 84,
            QueryEmail_15days_Doctorwise_Citywise = 85,
            Aligners_JobEntry_Mail = 86,
            IncompleteWorkingHours = 87,
            AP_Submit_Case = 88,
            AP_Submit_Admin_Profile = 89,
            AP_Submit_Case_Video = 90,
            PreRx = 91,
            DigitalCasesReport = 92,
            AlignerCasesReport = 93,
            UserProfile = 94,
            CoronaDentalQueryReport = 95,
            CoronaDentalReport = 96,
            DocumentCollection = 97,
            User_Profile_2020 = 98,
            Impresssion_Barcode = 99,
            JobDelivery = 100,
            DSR_Form = 101,// 
            Aligner_Upload_Case = 102,
            CustomerLedeger = 104,
            PurchaseOrderInvoice = 105,
            Packing_Documents = 106,
            IR_QRCode = 107,
            Job_Out = 108,
            Job_Dispatch = 109,
            ENEExpenseDetail = 110,
            RSD = 111,
            ItemDocuments = 112,
            GSTReturns=113,
            CustomerCertificates=114,
            CustomerImageGallery=115,
            CustomerProfile= 116 ,
            OrganizationUnitLogo=117,
            CompanyLogo=118,
            TempZipFile= 119, 
            Ledger = 120 ,// add by rupesh Folder Id Last
            FTPFiles = 121, // add by rupesh Folder Id Last
            Jobcard = 122 // add by rupesh Folder Id Last

        }
        public enum Enum_Auto_FI_ACC_PaymentMode : byte
        {
            Cash = 1,
            Cheque = 2,
            Bank_Draft = 3,
            Credit_Card = 4,
            Gift_Coupons_Vouchers = 5,
            Discount_Card = 6,
            Customer_Credit = 7,
            Customer_Debit = 8,
        }
        public enum Enum_Auto_Admin_Client_LoginType : byte
        {
            Customer_Login = 1,
            Branch_Login = 2,
            Doctor_Login = 3,
        }
        public enum Enum_TypeOfDecimalColumns : byte
        {
            None = 0,
            Rate = 1,
            ExchangeRate = 2,
            Amount = 3,
            Units = 4,
            Amount_FourPlaces = 9,
            Rent = 6,
            Amount_NegativeAllow = 7,
            Percentage = 8,
            Cost = 10,
        }
        public enum Enum_Auto_fi_acc_tcdaccountrule : byte
        {
            Tax_Inclusive = 1,
            Exclude_In_Item = 2,
            Include_In_Item = 3,
        }
        public enum Enum_Auto_mm_stockadjustmenttype : byte
        {
            Quantity = 1,
            Value = 2,
        }

        public enum Enum_SoftwareSubComponent_Functions : short
        {
            None = 30000,
            //None = 30,
            DetailID = 1,
            HeaderID = 2,
            Code = 3,
            Invoice = 4,
            Detail1ID = 5,
            DetailDetail = 6,
            Address_Info = 7,
            Contact_Info = 8,
            Tax_Info = 9,
            Lot_Number_ID = 10,
            Qualification_Detail = 11,
            Work_Experience_Detail = 12,
            Training_Detail = 13,
            SundryReceipt_ReceiptRoute = 14,
            SundryReceipt_ReversalRemark = 15,
            Acc_MGeneralLedgerAccount_QuickSearch = 16,
            Parent_Node = 17,
            MM_Reference_QuickSearch = 21,
            Family_Detail = 22,
            SpecialDates_Detail = 23,
            //Attribute_Information = 24,
            //Valid_Range_Information = 25,
            I18nParent_Description = 26, // to be removed after....
            Common_Numbering_System_Function = 27,
            Parent_QuickSearch = 30,
            QuickSearch = 31,
            AttributeValidrange = 32,
            FI_Reference_QuickSearch = 33,
            SD_Reference_QuickSearch = 34,
            WithUser = 36,
            Common_UserDefineType_QuickSearch = 37,
            Self = 38,
            Master = 39,
            Transaction = 40,
            WM_Reference_QuickSearch = 41,
            GateEntry_Purchase_Order = 42,
            Credit_Reversal = 43,
            Debit_Reversal = 44,
            Credit = 45,
            Debit = 46,
            Credit_Without = 47,
            Gate_Exit_OU_Packslip = 48,
            Gate_Exit_WH_Packslip = 49,
            SundryReceipt_ReceiptRoute_ReversalRemark = 50,
            SundryReceipt_Supplier_ReceiptRoute_ReversalRemark = 51,
            SundryReceipt_Supplier_ReceiptRoute = 52,
            SundryReceipt_Supplier_RevarsalRemark = 53,
            SundryReceipt_Supplier = 54,
            //<<<< entried are not there in table. need to check.
            Stock_Transfere_Reversal = 55,
            HR_MEligibilityAndRecoveryRule_Employee = 56,
            HR_MEligibilityAndRecoveryRule_SalaryHead = 57,
            SD_TCustomerInquiry_CustomerName = 58,
            SD_TCustomerInquiry_Customer = 59,
            SupplierAdvance_ReversalRemark = 60,
            //>>>>>>>>>>>>>>>
            InvoicePaymentReceipt_PaymentMode = 61

        }

        public enum Enum_Auto_fi_acc_calculationtype : byte
        {
            Addition = 1,
            Subtraction = 2,
            None = 3,
        }

        public enum Enum_Auto_FI_acc_TCDtype_metacube : byte
        {
            REGULAR = 1,
            OTHER = 2,

        }
        public enum Enum_Auto_RM_Acc_PaymentReceipt : byte
        {
            Receipt = 1,
            Payment = 2,
        }
        public enum Enum_Auto_FI_acc_TCDlevel_metacube : byte
        {
            ITEMLEVEL = 1,
            INVOICELEVEL = 2,
        }
        public enum Enum_Auto_fi_acc_CreditType : byte
        {
            Customer = 1,
            OrganizationUnit = 2,
        }

        public enum Enum_Auto_Common_GroupBy : byte
        {
            Date = 1,
            Month = 2,
            Supplier = 3,
            Payterm = 4,
            JobType = 5,
            Customer = 6,
            CustomerOffice = 7,
            Product = 8,
            Design = 9,
            DeliveryBoy = 10,
            TrackingNo = 11,
            Courier = 12,
            Department = 13,
            Process = 14,
            Employee = 15,
            AccountStatement = 16,
            IncommingCourier = 17,
            CollectingMode = 18,
            Material = 19,
            IssuingMode = 20,
            OrganizationUnit = 26,
            Transactionnumber = 27,
            Doctor = 28,
            Office = 29,
            //New add Gokul
            Asset_class = 30,

        }

        public enum Enum_Auto_Common_OrderBy : byte
        {
            Ascending = 1,
            Descending = 2,
        }

        public enum Enum_Auto_PP_Center : byte
        {
            Collection_Center = 1,
            Local = 2,
            Export_Center = 3,
        }
        public enum Enum_Auto_MM_mitem_lotserialcontrol : byte
        {
            LotAndSerialControl = 1,
            LotControl = 2,
            SerialControl = 3,
        }
        public enum Enum_Auto_common_MappedUnmapped : byte
        {
            Mapped = 1,
            Unmapped = 2,
        }
        public enum Enum_Auto_Common_Duration : byte
        {
            Day = 1,
            Months = 2,
            Years = 3,
            Weeks = 4,
            Last_Week = 5,
            Present_Week = 6,
            Last_Months = 7,
            Present_Month = 8,
            Last_Quarter = 9,
            Last_15Days = 10,
            Half_Yearly = 11,
            Yearly = 12,
            As_On_Date = 31,
            Last_30Days = 13
        }

        public enum Enum_Auto_Common_Duration_MM : byte
        {
            Month_Wise = 1,
            Hourly = 2,
            Day_Wise = 3,
            Week_Wise = 4,
            Bi_Weekly = 5,
            Semi_Monthly = 6,
            Hours = 7,
            Annual = 8,
            None = 10,
            Months = 11,
            Minutes = 12,
            Seconds = 13,
            Financial_Period = 14,
            Fortnightly = 15,
            Yearly = 16,
            Quartely = 17,
            Half_Yearly = 18,
            Not_Required = 19,
            Days = 20,
            Years = 21,
            Daily = 22,
            Monthly = 23,
            Weeks = 24,
            Last_Week = 25,
            Present_Week = 26,
            Last_Months = 27,
            Present_Months = 28,
            Last_Quarter = 29,
            Last_15Days = 30,
            As_On_Date = 31,
            Next_Week = 36,
            Next_Month = 37,
            Next_Quarter = 38,
            Next_15Days = 39,
            Last_1Month = 40,
            Last_2Month = 41,
            Last_3Month = 42,
            Last_4Month = 43,
            Last_5Month = 44,
            Last_6Month = 45,
            Last_7Month = 46,
            Last_8Month = 47,
            Last_9Month = 48,
            Last_10Month = 49,
            Last_11Month = 50,
            Last_12Month = 51,
        }

        public enum Enum_CallingServerSideCodeFromClientSide : byte
        {
            FromSarchComponent = 1,
            ForExit = 2,
            ForConfirmationMessage = 3,
            GlobalKeyPress = 4,
            FromLinkPage = 5,
            ForNumberingSystem = 6,
            SessionTimeOut = 7,
            CallingCodeBehindEvent = 8,
        }

        public enum Enum_Get_Required_Date
        {
            Month_Start_Date,
            Month_End_Date,
            Transaction_Date,
        }

        public enum Enum_Auto_PP_ReasonType : byte
        {
            Redo = 1,
            Correction = 2,
            Bad_Imperssion = 3,
            LabRedo = 4,
            DoctorRedo = 5,
        }

        public enum Enum_Auto_MenuItem_Application : byte
        {
            Company = 1,
            Client_Portal = 2,
        }
        public enum Enum_Auto_Invoice_Type : byte
        {
            InvoiceWithAlternativeJobNo = 1,
            InvoiceWithOrderNo = 2,
            InvoiceWithPatientName = 3,
            InvoiceWithSubDoctorandModelNo = 4,
            InvoiceWithoutPatientName = 5,
            Standard = 6,
            ThirdPartyInvoice = 7,
            ExportInvoice = 8,
            CommercialGSTInvoice = 9,
            CommercialInvoice = 10,
        }

        public enum Enum_Auto_PP_UploadScanDocBasedOn : byte
        {
            Impression_No = 1,
            Reference_Entry_No = 2,
        }

        public enum Enum_Auto_Common_NumberingTypeDetail : int
        {
            Manual = -1,
        }

        public enum Enum_Auto_admin_userroletype : byte
        {
            Company_User = 1,
            Organization_Unit_User = 2,
            Organization_User = 3,
            Customer_User = 4,
            Warehouse_User = 5,
            Sales_Organization_User = 6,
            Purchasing_Organization_User = 7,
            Design_Customer_Portal_User = 8,
            Customer_Portal_User = 9,
            Task_messenger_and_Payroll = 10,
        }

        public enum Enum_Auto_PP_ReceivingMode : byte
        {
            Courier = 1,
            DeliveryBoy = 2,
        }

        public enum Enum_Auto_Common_Language : byte
        {
            English = 1,
            Arabic = 2,
            Gujarati = 3,
            French = 4,
        }
        public enum Enum_Auto_IssuingReceivingMode : byte
        {
            Courier = 1,
            DeliveryBoy = 2,
        }

        public enum Enum_ComboListType
        {
            Clt_Boundid = 0,
            Clt_Boundcode = 1,
            Clt_Bothcode = 2,
            Clt_Codeboundid = 3,
        }

        public enum Enum_InterfaceType : byte
        {
            InterfaceType_Page = 1,
            InterfaceType_Report = 2,
        }

        public enum Enum_Auto_common_roundtype : byte
        {
            Actual = 1,
            Ceiling = 2,
            Floor = 3,
            Nearest = 4,
            Higher_Five_Paisa = 5,
        }

        public enum Enum_Auto_admin_infotype : byte
        {
            All = 0,
            Address = 1,
            Item = 2,
            Contact = 3,
            Batch = 4,
            Tax = 5,
            Document = 6,
        }

        public enum Enum_Auto_admin_infosubtype : byte
        {
            Order_Address = 1,
            Biling_Address = 2,
            Shipping_Address = 3,
            Biling_Contact = 4,
            Shipping_Contact = 5
        }

        public enum Enum_Auto_Admin_Class_AttributeFormatType : byte
        {
            DT_Number = 1,
            DT_Character = 2,
            DT_Date = 3,
            DT_Document = 4,
            DT_Boolean = 5,
            DT_File = 6,
        }

        public enum Enum_ProcedureSuccessfulUnsuccessful
        {
            Procedure_Successful = 1,
            Procedure_Unsuccessful = 2,
        }

        public enum Enum_DataSetStatus : byte
        {
            DataSet_Nothing = 0,
            DataSet_NoRecord = 1,
            DataSet_OneRecord = 2,
            DataSet_On_FirstRecord = 3,
            DataSet_On_LastRecord = 4,
            DataSet_Between = 5,
            DataSet_NotUsable = 6,
        }

        public enum Enum_Operation_Button
        {
            Save,
            Search,
            SaveAndAuthorize,
            Authorize,
            Delete,
            SaveAndActivate,
            SaveAndProcess,
        }
        public enum Enum_Column_DataType : byte
        {
            String = 1,
            Integer = 2,
            Date = 3,
            Decimal = 4,
        }
        public enum Enum_ScreenPrivilege : byte
        {
            Prv_Insert = 1,
            Prv_Update = 2,
            Prv_Delete = 3,
            Prv_Search = 4,
            Prv_View_Screen = 5,
            Prv_View_Report = 6,
            Prv_Print = 7,
            Prv_Fax = 8,
            Prv_Export = 9,
            Prv_Granted = 10,
            Prv_Deactivate = 11,
            Prv_Authorize = 12,
            Prv_Reverse = 13,
            Prv_ShortClose = 14,
            Prv_Discount = 15,
            Prv_DiscountPercent = 16,
            Prv_Version = 17,
            Prv_Cancel = 18,
            Prv_Amendment = 19,
            Prv_Activate = 20,


            // to be
            Prv_Hold = 21,
            Prv_Release = 22,
            Prv_Freeze = 23,
            Prv_Process = 24,
            Prv_Reverse_Process = 25,
            Prv_Closed = 26,
            Prv_CompanyPenalty = 28,
            Prv_Reject = 29,
            Prv_OrganizationUnit = 30,
            Prv_CustomizeFinancialYear = 31,
            Prv_ExporttoExcel = 32,
            Prv_ExporttoExcel_SP = 33,
        }

        public enum Enum_SoftwareComponent : byte
        {
            //sudhir
            RealEstate = 8,
            //sudhir
            Finance = 1,
            Administrator = 2,
            Production_Planning = 3,
            Call_Center = 4,
            Material_Management = 5,
            Warehouse_Management = 7,
            Sales_Distribution = 6,
            Ticket_Management = 9,
            Account = 12,
            Report = 55,
            Auto_Tables = 20,
            Controlling = 14,
            HR = 7,
            Customer_Portal = 15,
            Logistic = 10,
            Aligners = 22,
            USA = 23,
            Angular = 24 //add by rupesh for angular
        }

        public enum Enum_Auto_mm_uomgrouptype : byte
        {
            Item_Independent_UOM_Conversion = 1,
            Item_Specific_UOM_Conversion = 2,
        }

        public enum Enum_Common_Status : byte
        {
            Fresh = 1,
            Authorize = 2,
            Reverse = 3,
            ShortClose = 4,
            Revised = 5,
            Amend = 6,
            Canceled = 7,
            Draft = 8,
            Freeze = 9,
            Reject = 10,
            Versioned = 11,
            Activated = 12,
            Deactivated = 13,
            Inactive = 14,
            Sanctioned = 15,
            Hold = 16,
            Release = 17,
            Activate = 18,
            Deactivate = 19,
            Closed = 20,
            Process = 23,
            Reverse_Process = 24,
            All = 25
        }

        public enum Enum_DebitCredit : byte
        {
            Credit = 1,
            Debit = 2,
        }

        public enum Enum_Auto_fi_acc_slabbasis : byte
        {
            TotalQuantity = 1,
            TotalValue = 2
        }

        public enum Enum_Auto_fi_acc_tcdappliedon : byte
        {
            AlternateValue = 1,
            Gross_Amount = 2,
            OtherTCD = 3,
            Net_Amount = 4,
            Gross_Amount_With_TCD = 5
        }

        public enum Enum_Auto_fi_acc_tcdbasis : byte
        {
            Flat = 1,
            Percentage = 2,
            UnitRate = 3,
        }

        public enum Enum_Auto_FI_acc_tcdtype : byte
        {
            Charge = 1,
            Tax = 2,
            Discount = 3,
            TDS = 4
        }

        public enum Enum_Auto_PP_FeedBackType : byte
        {
            Doctor_Preference = 1,
            Quality_Control = 2,
        }

        public enum Enum_Auto_PP_JobDeliveryType : byte
        {
            Local = 1,
            Export = 2,
            Group_Customer = 3,
        }

        public enum Enum_Auto_PP_QuestionType : byte
        {
            Descriptive = 1,
            Choices = 2,
        }

        public enum Enum_Auto_Common_Onetimeregular : byte
        {
            Regular = 1,
            One_Time = 2,
        }

        public enum Enum_Auto_softwaresubcomponent_usage : byte
        {
            User_Define_Data_Type = 1,
            JobEntry_Type = 2,
            Class_Management_Biling_Address = 3,
            Class_Management_Order_Address = 4,
            Class_Management_Shipping_Address = 5,
            Class_Management_Batch = 6,
            Class_Management_Contact = 7,
            Class_Management_Document = 8,
            Class_Management_Item = 9,
            Class_Management_Tax = 10,
            Voucher_Type = 11,
            PurchaseTypeAcountDefination = 12,
            Analysis_Criteria = 13,
            LabTechnicianPerformace_Product_Department = 14,

            Batch_Level = 15, //8
            Costing_Level = 16,//7
            Reorder_Activity = 17,
            // new
            Supplier_Payment = 18,
            Purchase_Report = 44,
            Supplier_Adjusment_Voucher_Credit = 36,
            Supplier_Adjusment_Voucher_Debit = 41,
            customer_Adjusment_Voucher_Debit = 42,
            customer_Adjusment_Voucher_Credit = 43,
            CustomerDebitCreditNote_NoteType = 50,
            //SD

            CustomerDirectInvoice_TransactionType = 54,
            Stock_Report = 55,
            Inward = 56,
            Outward = 57,
            Pending_Issue = 58,
            Pending_Receipt = 59,
            Groupby = 65,
            ScopeLevel_OU_WH_CMPY_Item = 67,
            ScopeLevel_OU_WH_CMPY = 68,
            Groupby_Item_Party_OU_WH = 69,
            Customer_Receipt = 20,
            Note_Type = 70,
            SalesType_SalesCategory = 71,
            // Invoice Payment
            InvoicePayment_Supplier_Advance_PaymentCategory = 72,
            InvoicePayment_Others_PaymentCategory = 74,
            InvoicePayment_Employee_EarningCategory = 75,
            InvoicePayment_Employee_ProcessCategory = 76,
            InvoicePayment_Sundry_Payment_Category = 79,
            InvoicePayment_Customer_Category = 81,
            InvoicePayment_Supplier_Category = 82,
            InvoicePayment_Employee_PaymentCategory = 83,

            InvoiceReceipt_Customer_Category = 73,
            InvoiceReceipt_Employee_DeductionCategory = 77,
            InvoiceReceipt_Employee_ProcessCategory = 78,
            InvoiceReceipt_Employee_PaymentCategory = 84, //
            InvoiceReceipt_SupplierCategory = 85, //
            Receipt_PartyType = 86,//70
            SundryPayment_BulkOther = 87,
            //>>>

            //Added BY Sudhir for JV
            //JV_JournalVoucher = 88,
            JV_CustomerReceipt = 89,
            //JV_SupplierPayment = 90,
            //Added BY Sudhir for JV

            Payment_PartyType = 46,


            PayByBank_PaymentCategory = 37,
            SupplierDebitCreditNote_NoteType = 35,
            PayByCash_PaymentCategory = 34,
            SupplierDirectInvoice_TransactionType = 33,
            BankCreditDetail_DocumentType = 38,
            BankCreditDetail_InvoiceDetail_InvoiceType = 39,
            Sales_Penalty = 21,
            Sales_Report = 48,
            Account_Report = 53,
            Party_Type = 64,
            HR_Reports = 60,
            Asset_Location_Type = 19,//2
            ExploreVoucher_Transactions_List = 82



        }
        public enum Enum_Auto_itemtype : int
        {
            //Service = 1,
            //Spare_Parts = 2,
            //Trading_Goods = 3,
            //Semi_Finished = 4,
            //Finished_Goods = 5,
            //Returnable_Packaging = 6,
            //Non_stock_Material = 7,
            //Production_Resource_Tools = 8,
            //Raw_Material = 9,
            //Operating_Suppliers = 10,
            //Maintainance_Assembly = 11,
            //Consumable_Item = 12,
            //Packing_Material = 13,

            Service = 1001,
            Spare_Parts = 1005,
            Trading_Goods = 1006,
            Semi_Finished = 1007,
            Finished_Goods = 1008,
            Returnable_Packaging = 1009,
            Non_stock_Material = 1010,
            Production_Resource_Tools = 1011,
            Raw_Material = 1012,
            Operating_Suppliers = 1002,
            Maintainance_Assembly = 1003,
            Consumable_Item = 1004,
            Packing_Material = 1014,
        }

        public enum Enum_Auto_PP_PriceListType : byte
        {
            Purchase = 1,
            Dental_Lab = 2,
            Sales = 3,
        }
        public enum Enum_Operators
        {
            Plus,
            Minus,
            Multiply,


        }

        public enum Enum_Auto_Fi_Acc_TCDTaxCategory : byte
        {
            Advance = 1,
            Customs = 2,
            Excise = 3,
            Loyalty = 4,
            Regular = 5,
            Sales_Tax = 6,
            Service_Tax = 7,
            TCS = 8,
            VAT = 9,
        }

        public enum Enum_Auto_fi_acc_ParentAccountGroup : byte
        {
            ASSET = 1,
            CAPITAL = 2,
            EXPENSES = 3,
            LIABILITIES = 4,
            REVENUE = 5,
            CURRENT = 6,
            LOANS = 7,
            CURRENT_LIAB = 8,
            CAPITAL_AC = 9,
            DI_EXPEN = 10,
            DI_INCOME = 11,
            FIX_ASSET = 12,
            IND_EXPENCE = 13,
            IND_INCOME = 14,
            INVESTMENTS = 15,
            MISC_EXP_ASSET = 16,
            PURCHASE_ACCOUNTS = 17,
            SALES_ACCOUNTS = 18,
            SUSPENSE_ACCOUNTS = 19,
            BANK_ACCOUNTS = 20,
            BANK_OD_AC = 21,
            CASH_IN_HAND = 22,
            DEP_ASSET = 23,
            DUT_AND_TAX = 24,
            LOAN_ADV_AS = 25,
            PROVISIONS = 26,
            RES_AND_SUR = 27,
            SECURED_LOANS = 28,
            STOCK_IN_HAND = 29,
            SUNDRY_CR = 30,
            SUNDRY_DR = 31,
            UNSECURED_LOANS = 32,
        }

        public enum Enum_Auto_FI_NatureOfBusiness : byte
        {
            Manufacturing = 1,
            Client_Service = 2,
            Both = 3,
        }

        public enum Enum_Decimal_Number_Rounding_UpTo : byte
        {
            TwoPlaces = 2,
            FourPlaces = 4,
        }
        public enum Enum_Filteration_Based_ON : byte
        {
            None = 1,
            Show_Activate_Deactivate = 2,
            Activated = 3,
            For_Reference_Document = 4
        }

        public enum Enum_Acc_MAccountGroup : byte
        {
            Asset = 1,
            Capital = 2,
            Expense = 3,
            Liabilities = 4,
            Revenue = 5,
        }
        public enum Enum_Auto_Common_NumberingType : int
        {
            Manual = -1,
        }
        public enum Enum_Auto_HR_employeeType : byte
        {
            President = 1,
            VicePresident = 2,
            Software_Developer = 3,
            Software_Tester = 4,
            SalesMan = 5,
        }
        public enum Enum_Auto_fi_acc_controlaccounttype : byte
        {
            Asset_Account = 1,
            Bank_Cash_PTT_Account = 2,
            Capital_WIP_Account = 3,
            Cumulative_Depreciation_Account = 4,
            Customer_Deposit_Account = 5,
            Customer_Prepayment_Account = 6,
            Customer_Receivable_Account = 7,
            Depreciation_Account = 8,
            Gain_on_Revaluation = 9,
            Input_Tax = 10,
            Loss_on_Revaluation_Account = 11,
            Output_Tax = 12,
            Revaluation_Asset = 13,
            Revaluation_Reserve_Account = 14,
            Revalued_Cumulative_Depreciation_Amount = 15,
            Revalued_Depreciation_Account = 16,
            Supplier_Deposit_Account = 17,
            Supplier_Payable_Account = 18,
            Supplier_Prepayment_Account = 19,
            TCD_Payable = 20,
            TCD_Receivable = 21,
            TDS_Payable = 22,
            TDS_Receivable = 23,
            Present_Year_Loss_Income = 24,
            Present_Year_Profit_Liability = 25,
            Owners_Equity_Liability = 26,
            Present_Year_Loss_Liability = 27,
            Present_Year_Income_Expenditure = 28,
            Others = 29,
            Employee = 30,
            Fixed_Asset_Account = 31
        }


        public enum Enum_CaseType : byte
        {
            Normal = 1,
            Digital = 2,
            POM = 3,
            AfterModel = 4
        }

        public enum Enum_SoftwareSubComponent : short
        {
            #region Auto Softwaresubcomponent
            None = 0,
            PP_MReason_Type = 1,
            Auto_Admin_MCompanyfinancialyear = 100,
            Auto_softwarecomponent = 1,
            Auto_Admin_InterfaceType = 2,
            Auto_softwareSubcomponent = 3,
            Auto_Common_Language = 4,
            Auto_Common_Country = 5,
            Auto_Common_Currency = 6,
            Auto_Admin_UserRoleType = 7,
            Auto_Common_MaritalStatus = 8,
            Auto_PP_FileType = 9,
            Auto_common_creditdebit = 10,
            Auto_fi_acc_postingaccounttype = 11,
            Auto_FI_accountdefinationusagetype = 12,
            Auto_FI_accountdefinationusagetype1 = 1000,
            Auto_fi_acc_controlaccounttype = 13,
            Auto_common_Status = 14,
            Auto_fi_acc_tcdslabbasis = 15,
            Auto_fi_acc_tcdtaxcategory = 16,
            Auto_fi_acc_tcdsubcategory = 17,
            Auto_fi_acc_tcdtype = 18,
            Auto_fi_acc_tcdbasis = 19,
            Auto_fi_acc_tcdaccountrule = 20,
            Auto_common_roundtype = 21,
            Auto_fi_acc_tcdappliedon = 22,
            Auto_menuitem = 24,
            Auto_SoftwareSubcomponent_usage = 26,
            Auto_Admin_Infotype = 27,
            Auto_Admin_InfoSubtype = 28,
            Auto_Admin_Class_AttributeFormatType = 29,
            Auto_PP_QuestionType = 30,
            Auto_PP_FeedBackType = 31,
            Auto_PP_UploadScanDocBasedOn = 32,
            Admin_MCompanyFinancialYear = 33,
            Auto_pp_supplier_natureofbusiness = 34,
            Auto_PP_Gender = 35,
            Auto_PP_Religion = 36,
            Auto_Common_Duration = 37,
            Auto_Common_Duration_MM = 0,
            Auto_PP_MovementType = 38,
            Auto_PP_PageSide = 39,
            Auto_PP_PageNumber = 40,
            Auto_PP_ConsiderFieldValue = 41,
            Auto_PP_JobDeliveryType = 42,
            Auto_PP_QualificationClass = 43,
            Auto_PP_QualificationNature = 44,
            Auto_PP_JobOut_Status = 45,
            Auto_PP_TeethID = 46,
            Auto_Admin_OrganizationUnitType = 47,
            Auto_PP_ReceivingMode = 48,
            Auto_PP_PriceListType = 49,
            Auto_Common_Orderby = 50,
            Auto_Common_GroupBy = 51,
            Auto_Common_PartyTransactionType = 52,
            Auto_Common_RefDocType = 53,
            Auto_Common_Onetimeregular = 54,
            Auto_PP_IssuedReceivedType = 55,
            Auto_ArithmaticSign = 56,
            PP_TJobEntry_RXID = 57,
            Auto_PP_CustomerAnalysis = 58,
            Auto_common_invoicetype = 59,
            Auto_PP_Center = 60,
            Auto_PP_ReportType = 61,
            Auto_PP_CorrectionType = 449,
            Auto_Report_Account = 299,
            Auto_fi_acc_calculationtype = 62,
            Auto_FI_NatureOfBusiness = 63,
            Auto_mm_uomgrouptype = 298,
            Auto_common_softwaresubcomponent_refdoctype = 29,
            Auto_mm_batchapplicationtype = 90,
            Auto_mm_dunninglevel = 91,
            Auto_mm_gateentry_type = 92,
            Auto_mm_incoterms = 93,
            Auto_mm_item_allocationmethod = 94,
            Auto_mm_item_costingmethod = 95,
            Auto_mm_item_itemtype = 96,
            Auto_mm_item_lotserialcontrol = 97,
            Auto_mm_item_period = 98,
            Auto_mm_item_planninglevel = 99,
            Auto_mm_item_planningpolicy = 100,
            Auto_mm_item_planningtype = 101,
            Auto_mm_item_reorderrule = 102,
            Auto_mm_item_shelflife = 103,
            Auto_mm_item_source = 104,
            Auto_mm_item_tracking = 105,
            Auto_mm_item_typecode = 106,
            Auto_mm_item_usage = 107,
            Auto_mm_itemissuetype = 108,
            Auto_mm_itemplanning_stockcheck = 109,
            Auto_mm_itemreceipttype = 110,
            Auto_mm_mainevaluationcriteria = 111,
            Auto_mm_mrptype = 112,
            Auto_mm_physicalinventory_planlevel = 113,
            Auto_mm_physicalinventory_typeoftag = 114,
            Auto_mm_ordertype = 115,
            Auto_mm_purchase_contracttype = 116,
            Auto_mm_purchase_purchasetype = 117,
            Auto_mm_purchaseorganizationtype = 118,
            Auto_mm_quotationtype = 119,
            Auto_mm_requestforquotation_type = 120,
            Auto_mm_stockadjustment_type = 121,
            Auto_mm_stockissue_type = 122,
            Auto_wm_transactiontype = 123,
            Auto_mm_stockreturntype = 124,
            Auto_mm_stockstatus = 125,
            Auto_mm_stocktype = 126,
            Auto_mm_stocktypestatusmapping = 127,
            Auto_mm_subcontract_itemflow = 128,
            Auto_mm_subcontract_ordertype = 129,
            Auto_mm_supplier_natureofbusiness = 130,
            Auto_mm_userdepartment = 131,
            Auto_mm_stocktype_stocksubtype_mapping = 329,
            Auto_mm_Itemtype = 274,
            Auto_MM_StockSubType = 338,
            Auto_MM_SelectionType = 339,
            Auto_MM_ReportType = 340,
            Auto_MM_Supplier = 356,
            Auto_MM_ReorderLevel = 341,
            Auto_MM_OrderStatus = 342,
            Auto_Office = 343,
            Auto_List_PP_TCustomerInvoice = 347,
            Auto_common_mapunmap = 2000,
            Auto_LastWeek = 2001,
            Auto_CommonCommunication = 2002,
            Auto_pp_CourierRegisterStatus = 300,
            SD_TItemLossInTransit_Reversal = 5152,
            Auto_Common_movementtype = 353,
            Auto_common_groupby_sortby = 349,
            Auto_Common_State = 350,
            Purchase_Report = 44,
            Auto_mm_ScopeLevel = 362,
            Auto_sd_CompareWith = 361,
            Auto_mm_StockAdjustmentCategory = 363,
            Auto_HR_JobFrequency = 365,
            Auto_common_duration = 366,
            Auto_hr_cashflowpostings = 367,
            Auto_common_maritalstatus = 368,
            Auto_common_country = 400,
            Auto_common_BloodGroup = 371,
            Auto_hr_gender = 372,
            Auto_Common_Bonus_Type = 373,
            Auto_HR_Religion = 375,
            Auto_hr_QualificationClass = 376,
            Auto_hr_QualificationNature = 377,
            Auto_HR_AsymmetricAttendanceType = 378,
            Auto_hr_sourceofincome = 379,
            Auto_hr_reimbursement_claimon = 380,
            Auto_hr_Leaveavailfrom = 381,
            Auto_hr_InterestCalculation = 382,
            Auto_hr_employeeattendance_display = 383,
            Auto_HR_compoff = 384,
            Auto_hr_claimforbalance = 385,
            Auto_hr_calculatortype = 386,
            Auto_hr_calculatorbasis = 387,
            Auto_HR_AvailingPeriodLimit = 388,
            Auto_hr_allotmenttype = 389,
            Auto_hr_SectionLXXXItem = 390,
            Auto_hr_relationaloperation = 391,
            Auto_hr_reimbursementavailment_claimfor = 392,
            Auto_hr_leaveapplicationtype = 393,
            Auto_HR_EmployeeType = 394,
            Auto_common_weeklyoff = 401,
            Auto_hr_leavebasis = 402,
            Auto_Common_JobStatus = 403,
            Auto_Common_Developers = 404,
            Auto_Common_AssignedBy = 405,
            Auto_Common_RequirementType = 406,
            Auto_Common_IssueType = 407,
            Auto_PP_Design = 408,
            Auto_WarrantyCardTemplate = 409,
            Auto_PP_Hours = 410,
            Auto_Admin_MOrganizationUnit = 411,
            Auto_fi_acc_bankreconciliation_option = 412,
            Auto_MM_Form = 413,
            Auto_JobEntryProduct = 414,
            Auto_Common_PP_TTeethstructure = 415,
            Auto_Finance_Report = 416,
            Auto_HR_MEmployeeTransfer = 417,
            auto_fi_Acc_Creditnotecategory = 418,
            Auto_PP_MQualification = 419,
            Auto_PP_JobEntryLocation = 420,
            Auto_MIS_ReportType = 421,
            Auto_HR_MPerformanceBonus_TargetType = 422,
            Auto_HR_Quarter = 423,
            Auto_Process_LastMonth = 424,
            Auto_PP_MCustomerCategory = 425,
            Auto_PP_SalesCategory = 426,
            Auto_PP_Attention = 427,
            Auto_PP_CaseType = 428,
            Auto_PP_Dental_Type = 429,
            Auto_mm_Packing = 430,
            Auto_pp_Digital_Dentist = 431,
            SA_MDesignProduct = 432,
            Auto_SA_Stepes = 433,
            Auto_SA_VirtualStep = 434,
            Auto_PP_Case_Status = 435,
            Auto_mm_Delivery = 436,
            Auto_mm_Port = 437,
            Auto_HR_OTReason = 438,
            Auto_HR_TAbsentAdjustmentType = 439,
            Auto_PP_MCustomerPaymentCategory = 440,
            Auto_SA_CasePossibleOrNote = 441,
            Auto_MM_TypeofBusiness = 442,
            Auto_PP_InternalRedoType = 443,
            Auto_Warranty_Card_Type = 444,
            Auto_PP_EmployeeSubcategory1 = 445,
            Auto_PP_Tjobentry_Casestatus = 446,
            Auto_DM_Status = 447,
            Auto_Common_DocumentCollectionStatus = 454,
            Auto_PP_MQueryPreference = 470,
            Auto_mm_stockadjustmenttype = 331,
            Auto_mm_physicalinventory_status = 344,
            Auto_common_lockstatus = 330,
            Auto_fi_acc_bankaccounttype = 50,
            Auto_common_partytransactiontype = 271,
            FI_ACC_MTCD_QuickSearch = 998,
            Auto_fi_acc_PaymentMode = 999,
            Auto_mm_Last12Month = 1000,
            Auto_mm_Last12Month_CC = 1001,
            Auto_mm_AssetStatus = 1002,
            Auto_mm_AssetIssueType = 1003,
            Auto_mm_Last12Month_Including_Current = 1004,
            Auto_common_Year = 1005,
            Auto_mm_Tenure = 1006,
            Auto_comman_crosscorrespondencemode = 346,
            Auto_SD_Penaltytype = 345,
            Auto_sd_salecategory = 200,
            Auto_common_acceptreject = 297,
            Admin_MCalendarDetail = 30002,
            Auto_sd_criticality = 288,
            Auto_RM_ReceiptPaymentType = 265,
            Auto_sd_replacementmode = 199,
            Auto_SD_CustomerRefDocType = 355,
            Auto_mm_commissiondependancy = 259,
            Auto_MM_CommissionType = 359,
            Auto_sd_natureofbusiness = 197,
            Auto_ParentNode = 304,
            Auto_acc_paymentreceiptmode = 369,
            Auto_PP_MLocation = 374,
            Auto_acc_paymentreceiptroute = 370,
            Auto_sd_advancetype = 192,
            Auto_sd_contracttype = 1930,
            Auto_fi_acc_CreditType = 364,
            RE_TRentRefund = 15011,
            Auto_RM_acc_CustorderInvoiceCategory = 285,
            Auto_RM_acc_CustOrderInvoiceGenerationType = 283,
            Auto_common_month = 286,
            Auto_sd_replacementmodereturn = 351,
            Admin_USystemConfiguration_ReminderConfig = 13026,
            Admin_TExploreVoucherStatus = 13025,
            pg_Admin_MCheckUserAccess = 13027,
            pg_Admin_MLabguruUpdates = 13028,
            pg_Admin_MDocument_Folder = 13029,
            pg_BulkUpload = 13030, // utility last
            Group_User_Mapping_Add = 13032,
            Sale_Zone_Mapping = 13031,
            Group_User_Mapping_Delete = 13033,
            Group_User_Mapping_Bulk_Delete_User = 13034,
            User_Branch_Mapping = 13035,
            Update_IRNNo = 13036,
            RE_TContractDepositReturn = 15012,
            RE_TContract = 15008,
            Auto_rm_acc_ReceiptFrom = 289,
            Auto_rm_acc_proformainvoicetype = 187,
            Auto_rm_acc_financingdocumenttype = 184,
            Auto_pm_acc_paymentcategory = 137,
            Auto_common_automaticmanual = 188,
            Auto_PM_Acc_PaymentReceipt = 354,
            Auto_pm_acc_paytype = 140,
            Auto_pm_acc_paymentto = 189,
            Auto_pm_acc_supplierorderinvoicecategory = 315,
            Auto_pm_acc_creditdocumenttype = 132,
            Auto_fi_acc_bankcash = 324,
            FI_MChartOfAccount = 1008,
            Auto_fi_acc_businessfunctiongroup = 190,
            Auto_fi_acc_penaltyon = 261,
            Auto_fi_acc_penaltytype = 262,
            Auto_fi_acc_applicability = 263,
            Auto_fi_acc_calculatefrom = 264,
            Auto_fi_acc_accountgroup = 191,
            Auto_fi_acc_scheduleVI_schedules = 192,
            Auto_fi_acc_scheduleVI_scheduledetails = 193,
            Auto_fi_acc_scheduleVI_statementheading = 194,
            BankCreditDetail_DocumentType = 195,
            Auto_fi_acc_bankreconciliation_banktype = 196,
            Auto_fi_costelementtype = 69,
            Auto_admin_currency = 198,
            Auto_PP_TRestorationType = 448,
            Auto_MM_ShippingMode = 450,
            Auto_Admin_Mobile_AccessType = 451,
            Auto_Common_CaseType = 452,
            Auto_HR_IncentiveType = 453,
            Auto_PP_Billing_Frequency = 777,
            Auto_SA_ISmart_ProductType=778,
            Auto_PP_ScannerList=779,
            Auto_PP_VCDial_Skill = 780,

            Auto_MIS_ACCRUAL_SETUP = 455,
            Auto_PP_SalesTargetType = 456,
            Auto_PP_PortalStatusParent = 457,
            Auto_Admin_LoginType = 458,
            Auto_List_Pages = 459,
            Auto_Common_Portal = 460,
            Auto_TM_QueryType = 461,//rupesh 30Oct2020
            Auto_PP_JobDesign = 462,
            Auto_PP_CheckType = 463,
            Auto_PP_ProspectCustomer = 464,
            Auto_Common_CurrentYear = 465,
            Auto_PP_Warranty = 466,
            Auto_PP_MJobStage = 467,
            Auto_PP_MBranchDoctor = 468,
            Auto_PP_Units=469,
            Auto_TMMQueryPreferences=470,
            Auto_PP_VerifiedJobCardUser=471,
            Auto_SecondaryCategory = 472,
            Auto_CustomerDateFormat= 473,
            Auto_mm_UniqueQuantityCode = 477,
            Auto_PP_GSTReturns=474,
            Auto_PP_GSTReturns_Sheets=475,
            Auto_PP_GSTName=476,
            DatabaseConfiguration = 478,
            Auto_Admin_Country=479,
            Auto_AI_Qualification=480,
            Auto_AI_Education=481,
            Auto_AI_Speciality=482,
            Auto_CustomerUserRole= 483,
            Auto_PP_DiscountType = 484,
            Auto_PP_Purpose=485,
            Auto_HR_SaturdayOff = 486,
            Auto_PP_MShipmentType = 487,
            Auto_HR_SalesHierarchy = 488,
            //Auto Table Last
            #endregion

            #region Finance FI
            FI_ACC_MChartOfAccount = 1001,
            FI_ACC_MAccountGroup = 1002,
            FI_ACC_MGeneralLedgerAccount = 1003,
            FI_ACC_MPayTerm = 1004,
            FI_ACC_TJournalVouchers = 1005,
            FI_ACC_TRecurringVoucher = 1006,
            FI_ACC_MTCDAccountDefination = 1010,
            FI_ACC_TInitialbalance = 1011,
            FI_ACC_MTCD = 1012,
            FI_ACC_MTCDSlab = 1013,
            FI_ACC_MGroupTCD = 1014,
            FI_ACC_TRecurringVoucherTemplate = 1015,
            FI_ACC_MBankCashAccountDefinition_BankChargeType = 1016,
            FI_ACC_MGeneralLedgerAccount_Company_Configuration = 1017,
            FI_ACC_TVoucher = 1028,
            FI_ACC_MVoucherSetting = 1029,
            FI_Acc_MSupplierGroupAccountDefination = 1030,
            FI_Acc_MPurchaseAccountDefination = 1031,
            FI_Acc_MPurchaseAccountDefination_Miscellaneous = 1032,
            FI_Acc_MPurchaseAccountDefination_Asset = 1033,
            FI_ACC_MGeneralLedgerAccount_QuickSearch = 1034,
            FI_ACC_MAccountGroup_QuickSearch = 1035,
            FI_ACC_TPurchase = 1036,
            FI_ACC_TYearEndProcess = 1037,

            FI_ACC_MExchangeRate = 1041,

            FI_acc_MItemAccountDefination = 1042,
            FI_Acc_MPostingAccountDefination = 1044,
            FI_ACC_MGeneralLedgerAccount_Bank_Cash_QuickSearch = 1048,
            Fi_ACC_TPageLockingSystem = 1049,
            Fi_ACC_TAccrual_Setup = 1050,
            FI_ACC_TJVProvision = 1051,
            FI_ACC_MGeneralLedgerAccount_QuickSearch_New = 1052,
            FI_ACC_TJV_Voucher_DashBoard = 1053,
            FI_ACC_MGeneralLedgerAccount_MISMapping = 1054,//no entry in SSC table
            FI_ACC_TJV_Voucher_Report = 1055,

            #endregion

            #region Admin
            Admin_MUser = 2001,
            Admin_MRole = 2002,
            Admin_MRolePrivilege = 2003,
            Admin_MCompany = 2004,
            Admin_MCalendar = 2005,
            Admin_MClassManagement = 2006,
            Admin_MOrganization = 2007,
            Admin_MOrganizationUnit = 2008,
            Common_NumberingSystem = 2009,
            Login_Details = 2010,
            Admin_muserroletype_mapping = 2011,
            Common_Material_Info = 2012,
            Admin_MClassAttribute = 2013,
            Admin_MScanClassDetailInformation = 2014,
            Admin_TUploadScannedImage = 2015,
            Login_Detail_StartUppage = 2016,
            Common_Userdefinetype = 2017,
            Admin_MClassApplicableTo = 2018,
            Admin_Numbering_Sytem_Menuitem = 2019,
            Admin_Numbering_Sytem_Menuitem_New = 2999,
            Admin_MOrganizationUnit_WithUser = 2020,
            Admin_MOrganizationUnit_Without_UserAccess = 20201,//Stock Transfer Request Manually Created SSCID
            Admin_MCompany_Customer = 2021,
            Admin_MAttributeValidrange = 2022,
            Admin_MDatabaseBackUp = 2023, /// not exists in table
            Admin_UPhase = 2024,
            Admin_ChangePassword = 2025,
            Admin_ProductCorrection = 2026,
            Admin_MImportInformation = 2027,
            Admin_MAuthorizationGroup = 2028,
            Admin_System_Configuration = 2029,
            Auto_Common_TransactionType = 2030, //Added By Sudhir
            Admin_MUser_QuickSearch = 2031,
            Admin_UpdateMobileVersion = 2032,
            Auto_MM_SaleOrderSource = 2033,
            Auto_Common_MaterialType = 2034,
            Auto_Common_TimePart = 2035,
            DM_DocumentCategory = 2035,
            DM_DocumentSubCategory = 2036,
            DM_Document = 2037,
            #region Child
            DM_Document_HR = 2038,
            DM_Document_Training = 2039,
            DM_Document_Maintainance = 2040,
            DM_Document_Production = 2041,
            DM_Document_Quality = 2042,
            DM_Document_Purchase = 2043,
            DM_Document_Work_Instructions = 2044,
            DM_Document_SOStandard_Procedures = 2045,
            DM_Document_Process_PPT = 2046,
            DM_Document_Material_InformationtoUse = 2047,
            DM_Document_MSDS = 2048,
            DM_Document_Formats = 2049,
            DM_Document_Checklists = 2050,
            DM_Document_Records_Andheri = 2051,
            DM_Document_Records_Kandivali = 2052,
            Admin_MPageGroup = 2053,
            ReportConfiguration = 2054,
            Admin_UserPreferences = 2055,
            UPDATE_INR = 2056,
            #endregion
            #endregion

            #region PP 
            //PP Starts------
            PP_MDepartment = 3001,
            PP_MProcess = 3002,
            PP_MAlloy = 3003,
            PP_MMaterial = 3004,
            PP_MShade = 3005,
            PP_MProductCategory = 3006,
            PP_MCustomerGroup = 3007,
            PP_MCustomer = 3008,
            PP_MJobStage = 3009,
            PP_MShadeGuide = 3010,
            PP_MProduct = 3011,
            PP_MProduct_Customer = 1234,
            PP_MDayWiseColorCoding = 3012,
            PP_MTeethNumberingSystem = 3013,
            PP_MGroupTCD = 3014,
            PP_MCustomerTerritory = 3015,
            PP_MPriceList = 3016,
            PP_MEmployee = 3017,
            PP_MProductGroup = 3018,
            PP_MProcessPlan = 3019,
            PP_MReason = 3020,
            PP_MJobDesign = 3021,
            PP_MScanDocumentSetting = 3022,
            PP_TJobIn = 3023,
            PP_TJobOut = 3024,
            PP_MPurchaseType = 3025,
            PP_TMiscellaneousPurchase = 3026,
            PP_MCustomerArea = 3027,
            PP_MQualityCode = 3028,
            PP_MCustomerCredit = 3029,
            PP_MSystemConfiguration_OU = 3033,
            PP_MPurchaseTypeDetail = 3034,
            PP_TJobProcess = 3035,
            PP_TJobEntry = 3036,
            PP_TJobEntry_Stage = 9999,
            PP_TJobEntry_New = 3037,
            PP_TJobEntry_Redo = 3038,
            PP_TJobEntry_New_PreviouslyRejected = 3039,
            PP_TJobEntry_Correction = 3040,
            PP_TJobEntry_IncomingCourier = 3041,
            PP_Reference_QuickSearch = 3043,
            // 3042,3043 softwaresubcomponent is there in database , but not entered here.....
            PP_MAlloyRate = 3044,
            PP_MFeedback = 3045,
            PP_TCustomerInvoice = 3046,
            PP_TMaterialOpeningInformation = 3047,
            PP_MRxUploader = 3048,
            PP_MCommon_AvailiblityRule = 3049,
            PP_MSupplier = 3050,
            PP_MCustomerStatementNote = 3051,
            PP_MEmployee_Identification = 3052,
            PP_MEmployee_Qual_Exp_Training = 3053,
            PP_MEmployee_Identification_Lang = 3054,
            PP_MEmployee_FamilyAndSpecialDates = 3055,
            PP_TCustomerInvoice_ClientService = 3056,
            HRInformation_Institution = 3058,
            HRInformation_Qualification = 3059,
            HRInformation_IndustryType = 3060,
            PP_MCustomer_Portal_Info = 3061,

            PP_MEmployee_Designation = 3062,
            PP_MEmployee_Type = 3063,
            PP_MEmployee_SeparationReason = 3064,
            PP_MEmployee_Special_Date_Detail = 3065,
            PP_MEmployee_Family_Detail = 3066,
            PP_TCustomerReferenceMapping = 3067,
            PP_TJobProcess_Product_QuickSearch = 3068,
            PP_MCourier = 3069,
            PP_TJobDelivery = 3071,
            PP_TBulkDelivery = 3112,
            PP_TBulkInvoice = 3113,
            PP_ParentNode = 3072,
            PP_MSearchScanDocumentDetail = 3073,
            PP_TComments = 3074,
            PP_MProductDesign = 3075,
            PP_TJobInquiry = 3076,
            PP_MSupplier_Branch_Info = 3077,
            PP_MCustomer_Branch_Info = 3078,
            PP_MDepartmentType = 3079,
            pp_TProgressDetail = 3080,
            PP_MCustomer_JobPreference = 3081,
            PP_MFeedBackDetail_QuestionChoices = 3082,
            PP_TStageandTeethConfiguration = 3083,
            PP_TReceivingRowJob = 3084,
            PP_TJobIssueForProcessing = 3085,
            PP_MChangePassword = 3086,
            PP_MDownloadInformation = 3087,
            PP_TJobReceivedForProcessing = 3088,
            PP_MCustomerRequestType = 3089,
            PP_TReceiveFinishedJob = 3090,
            PP_TCustomerFeedback = 3091,
            PP_JobReceivedForProcessingDetail_FileName = 3092,
            PP_MCustomer_ParentBranchMapping = 3093,
            PP_MSupplier_Portal_Info = 3094,
            PP_TOpeningBalanceDocument = 3095,
            PP_TJobProcess_Old = 3096,
            PP_MCustomer_Branch_Doctor = 3107,
            PP_MSupplier_QuickSearch = 3098,
            PP_MCustomer_QuickSearch = 3099,
            PP_MPriceList_QuickSearch = 3100,
            PP_JobIssueForProcessingDetail_FileName = 3101,
            JobEntry_ModuleWise = 3102,
            PP_MCustomer_Account_Information = 3103,
            PP_MProduct_FeedBack = 3104,
            Admin_MCompany_QuickSearch = 3105,
            PP_MSupplier_Account_Information = 3106,
            Admin_MCompany_Supplier = 3107,
            PP_TJobDelivery_Customer = 3108,
            PP_TQualityAssurance = 3109,
            PP_MDownload = 3110,
            PP_TJobEntry_Quicksearch_Patient = 3111,
            PP_TProductRate = 3114,
            PP_MCustomerPortal_Branch = 3115,
            PP_MCustomerPortal_Branch_Doctor = 3116,
            PP_TExploreJobs = 3117,
            PP_TCreateInvoiceBatch = 3118,
            PP_MCreditProfile = 3119,
            PP_MEmployee_Attendance = 3120,
            pp_TEmployee_VerifyAttendance = 7147,
            PP_MCustomer_Credit_Outstanding = 3121,
            PP_MCustomer_Contact_Profile = 3122,
            PP_MCustomer_Branch_Contact_Info = 3123,
            PP_MProspect = 3124,
            PP_MProspect_Branch_Info = 3125,
            PP_MProspect_Branch_Contact_Info = 3126,
            PP_MPromotion = 3127,
            PP_MShift = 3128,
            PP_DueDateDashboard = 3129,
            PP_PendingCasesDashboard = 3110,
            PP_PendingCasesDashboard_New = 3130,
            PP_TodaysDelivery = 3131,
            PP_MissedDelivery = 3132,
            PP_MLocation = 3133,
            PP_TCreditCases = 3134,
            PP_TLateFee = 3135,
            PP_MShipmentRateSheet = 3136,
            PP_RedoCasesDashboard = 3137,
            PP_CasesCommunicationDashboard = 3138, //
            PP_CSIUpdateTrackingNo = 3139,
            PP_JobPreference = 3140,
            PP_VerifyJobCart = 3141,
            PP_CustomerReceipt = 3142,
            PP_CourierRegister = 3143,
            PP_ReceivedCases = 3144,
            PP_LabguruReport = 3145,
            Admin_USystemConfiguration_SDConfig = 3146,
            PP_TDepartment_INOUT = 3147,
            PP_TSupply = 3148,
            PP_TWeightBook = 3149,
            PP_TScanRx = 3150,
            PP_MCustomer_AddAdditionalInformation = 3151,
            PP_CaseEntryDashboard = 3152,
            PP_Shipment_Dashboard = 3153,
            PP_RescheduledCases_Dashboard = 3154,
            PP_CustomerFeedback_Portal = 3155,
            PP_JobDeliveryDashboard = 3156,
            PP_TCheckSMSEmailStatus = 3157,
            PP_TJobDispatch_Bulk = 3158,
            PP_MCustomer_UpdateShipmentRate = 3159,
            PP_LabguruRequirements = 3160,
            PP_MTax = 3161,
            PP_MCustomer_Tax = 3162,
            PP_MasterReport = 3163,
            PP_MCustomer_AllowWeight_AWMapping = 3164,
            PP_TJobDispatch = 3165,
            PP_LabguruRequirements_Remark = 3166,
            PP_ArticulatorIR = 3167,
            PP_TJobEntry_Preference = 3168,
            PP_MCustomer_StateWise = 3169,
            PP_QueryOtherInstructions = 3170,
            PP_MillingCenter = 3171,
            PP_MCity = 3172,
            PP_MStation = 3173,
            PP_MTerritoryCityMapping = 3174,
            PP_TCaseEntry_Completed = 3175,
            pp_MEvents = 3176,
            PP_TCaseMonitoringDashboard = 3177,
            PP_TSource = 3178,
            PP_TWarrantyCard = 3179,
            PP_Cad_Cam_Dashboard = 3180,
            PP_TPickUp = 3181,
            PP_TWarrantyCard_Configuration = 3182,
            PP_MEmployee_Authorizer = 3183,
            PP_Live_Query_DashBoard = 3184,
            PP_MEmployeeGroup = 3185,
            PP_MThirdPartyLab = 3186,
            PP_MCustomer_User_Info = 3187,
            PP_MProductBrand = 3188,
            PP_TCustomerInvoice_QuickSearch = 3189,
            PP_MSaleType = 3190,
            PP_MDepartmentReview = 3191,
            PP_Dashboard = 3192,
            PP_GenerateCouponForCustomer = 3193,
            PP_Dashboard_Coupon = 3194,

            PP_TJobEntry_AppliedCoupons = 3195,
            PP_CasesAnalysis = 3196,
            PP_PriceList_AddAdditionalInformation = 3197,
            PP_DBStatus = 3198,
            PP_TDataArchive = 3199, //Srinivas
            PP_MUser_AddAdditionalInformation = 3227,
            PP_TAlloy = 3228,
            PP_MApprovedBy = 3229,
            PP_MCategory = 3230,
            pp_DataEntry_Analysis = 3231,
            PP_CasesAnalysis_India = 3226,
            PP_Common_ID = 3206,
            NewCustomer_Dashboard = 3220,
            PP_MMaterialUsedproject = 3222,
            Chat_MTag = 3223,
            Chat_MLogin = 3224,
            Chat_MGroup = 3225,
            PP_MCustomerChangeLoginType = 4004,
            PP_MCustomer_Customer = 4005,
            PP_MEmployee_Department_QuickSearch = 3200,
            PP_TJobEntry_Quicksearch_TM = 3201,
            PP_MCommon_CommunicationRule = 3202,
            PP_TInboundShippingDetail = 3203,
            PP_Invalid_Transactions = 3204,
            PP_MDeliveryZone = 3205,
            PP_MCityGroup = 3207,
            PP_MPriceList_BulkMapping = 3208,//Srinivas
            NewCustomerDashboard = 3209,
            NewCustomerDashboard_new = 3220, //amit
            PP_Live_Query_DashBoard_CityGroupWise = 3210,//Srinivas
            PP_Live_Dashboard_MT_BT = 3211,//SUDHIR


            Admin_TScheduleAutoMail_Status = 3212, //SUDHIR
            PP_MPriceListCategory = 3213,
            PP_MProduct_PricelistCategory_Mapping = 3215,
            PP_M3Shape = 3232,

            Inconsistent_Data = 18008,

            For_Number = 3215,
            PP_NotDispatchCase = 3216,
            PP_MEMPLOYEE_PROCESS_TARGET_UNITS = 3217,
            PP_MSaleTypeGroup = 3218,
            PP_MProductType = 3219,
            PP_PendingNot_Dispatch_Cases = 3221,
            PP_MProductCategorySetup = 3233,
            PP_MDueDate_DepartmentWise = 3234,
            PP_MSubCategory = 3235,

            PP_Labguru_Report_JobEntry = 3236,
            PP_Labguru_Report_JobEntry_Redo = 3237,
            PP_Labguru_Report_JobEntry_Correction = 3238,
            PP_Labguru_Report_JobDelivery = 3239,
            PP_Labguru_Report_JobDispatch = 3240,
            PP_MCustomer_QuickSearch_ForJobEntry = 3241,
            PP_MProcess_Quicksearch = 3242,
            PP_MSalesZone = 3243,
            PP_MSales_Executive_Target = 3244,
            Deleted_Transaction_Log = 3245,
            PP_Labguru_Report_PendingJobs = 3246,
            PP_TInternalRedo = 3247,
            PP_TInternalRedo_Type_UDT = 3248,
            PP_LabTechnicianPerformance_Report = 3249,
            PP_LabTechnicianPerformance_Unit = 3250,
            PP_LabTechnicianPerformance_Point = 3251,
            PP_User_Login_Activity = 3252,
            PP_Job_Entry_Applied_Coupon = 3253,
            PP_Invalid_JobEntry_For_Invoice = 3254,//add by rupesh
            pg_PP_TurnAroundDays_Day_HR_MM = 3255,
            PP_TProcessIn_Out = 3256,
            PP_MImplantCompany = 3257,
            pg_pp_MBasePoint_Setup = 3258,
            PP_Process_Wise_HoursDetail = 3259,
            PP_DepartmentWiseLiveCases = 3260,
            PP_SendWhatsappMessage_Bulk = 3261,
            PP_MCoupon_AddAdditionalInformation = 3262,
            PP_TPreRX = 3263,
            PP_CaseEntryDashboard_Local = 3265,
            PP_RPT_Rejected_Case = 3268,
            Rx_Type_Other = 3269,
            Rx_Type_Fix_Restoration = 3270,
            Rx_Type_Removeable = 3271,
            Rx_Type_Aligner = 3272,
            Rx_Type_Implant = 3273,
            PP_Dentee_Receipt_Sale = 3274,
            PP_TUploadDesigns = 3275,
            PP_MDownload_Invoice = 3284,
            PP_CaseHold=3285,
            PP_VerifyJobCartDashboard=3287, 
            PP_TPreRequest = 3288,
            PP_ImpressionDocument = 3289,
            PP_Machine = 3290,
            PP_ManagePatientCase = 3291,
            PP_DoctorInfo= 3292,
            PP_CustomerTransfer = 3295,
            PP_CustomerDiscount = 3298,//pp last
            PP_MerageInvoice = 3323,
            PP_MQualityMeasuring = 3327,
            //PP Ends------

            #endregion

            #region Reports 
            //Reports
            PP_RPT_JobProcessAnalysis = 3030,
            PP_RPT_ExportRegister = 3963,
            PP_RPT_RedoJobsRegister = 3964,
            PP_RPT_ImpressionImage = 3965,
            pp_TJobInOutMovement = 3966,
            Update_Alternate_Number = 3962,
            PP_RPT_DueDate = 3967,
            PP_RPT_PriceList_Register = 3968,
            PP_RPT_TurnAroundDays = 3969,
            PP_RPT_PendingJobIn = 3970,
            PP_RPT_CustomerInvoice_Summary = 3971,
            PP_RPT_Dilevery_Challan = 3972,
            PP_RPT_DeliveryToCustomerRegister = 3973,
            PP_RPT_PendingJob = 3974,
            PP_RPT_PendingInvoice = 3965,
            PP_RPT_CustomerInvoice = 3975,
            PP_RPT_MonthlySalesAnalysis_Customer = 3976,
            PP_RPT_LabTechnicianPerformence = 3977,
            PP_RPT_MonthlySalesAnalysis = 3978,
            PP_RPT_CustomerAnalysis = 3979,
            PP_RPT_MaterialBalanceInfoRegister = 3980,
            PP_RPT_OrganizationUnitPerformanceAnalysis = 3981,
            PP_RPT_CustomerJobDetail = 3982,
            PP_RPT_CustomerOutstandingRegister = 3983,
            PP_RPT_SalesAnalysisRegister = 3984,
            PP_RPT_ReceivedFinishJobRegister = 3985,
            PP_RPT_JobDelivery_Reg = 3986,
            PP_RPT_DispatchJobProcess = 3987,
            PP_RPT_CollectionJob_Reg = 3988,
            PP_RPT_AcceptJobProcessRegister = 3989,
            PP_RPT_JobProgressInfo = 3990,
            PP_RPT_JobInRegister = 3991,
            PP_RPT_JobOutRegister = 3992,
            PP_RPT_PendingJobOutRgister = 3993,
            PP_RPT_CustomerStatement = 3994,
            PP_RPT_CustomerInvoiceRegister = 3995,
            PP_RPT_AccountStatement = 3996,
            PP_RPT_VoucherRegister = 3997,
            PP_RPT_JobProcessRegister = 3998,
            PP_RPT_JobEntryRegister = 3999,
            PP_RPT_JobEntryRegisterRevised = 4037,

            PP_RPT_TCaseEntry_Completed = 4000,
            PP_RPT_SalesAnalysis = 4013,
            PP_RPT_DeactivatedCustomers = 4014,
            PP_RPT_CustomerEntryReport = 4015,
            PP_RPT_TurnAroundDays_New = 4016,
            PP_RPT_ProductAveragePrice = 3031,
            PP_RPT_Pivot_MIS = 4017,
            mm_mItemReport_T1 = 5182, // for Stock Report T-1
            PP_NOTMoving = 5184,
            PP_TrialBalance = 3032,
            PP_RPT_Statistics_Report = 12214,
            // Report Last
            //start below SSCID PP_Finance_Transaction_Report for both Register and HSN 
            Register_Purchase = 12215,
            Register_Sales = 12216,
            Register_DebitNote = 12217,
            Register_CreditNote = 12218,
            Register_Voucher = 12219,
            Register_Other = 12227,
            //end 
            PP_M3Shape_Report = 12230,// Report Last
                                      // FOR REPORT $$$
            Item_Commission_Register = 6960,
            Item_Repricing = 6961,
            Sales_Penalty_Information = 6962,
            Item_Price_List = 6963,
            RPT_HR_Employee_Document_Information = 6964,
            Supplier_Wise_Unbilled_Delivery = 6965,
            Customer_Wise_Unbilled_Delivery = 6966,
            Salesman_Wise_Unbilled_Delivery = 6967,
            Commission_Statement = 6968,
            OUWise_Sale_Performance = 6969,
            SalemanWise_Sales_Performance = 6970,
            Organizationunit_Wise_Sales = 6971,
            Salesman_Wise_Sales = 6972,
            SalesTerritory_Wise_Sales = 6973,
            Customer_Complaint = 6974,
            RPT_SD_Sales = 6975,
            Pending_Quotation = 6976,
            Pending_Sales_Order = 6977,
            Item_Wise_Movement = 6978,

            OrganizationUnit_Wise_Credit_Sale_Return = 6979,
            OrganizationUnit_Wise_Credit_Sale = 6980,
            SalesTerritory_Wise_Credit_Status = 6981,
            Customer_Wise_Credit_Status = 6982,
            Customer_Wise_Item_Sale_Summary = 6983,
            Item_Wise_Sale_Information = 6984,

            RPT_Customer_Opening_Balance = 6985,
            OrganizationUnit_Wise_Direct_Sale_Return = 6986,

            OrganizationUnit_Wise_Direct_Sale = 6987,
            Customer_Statement = 6988,
            Customer_Wise_Receipt_Information = 6989,

            Customer_Wise_Sale_Return = 6990,
            Customer_Wise_Sale = 6991,

            Salesman_Wise_Credit_Status = 6992,
            Salesman_Wise_Credit_Sale = 6993,
            Salesman_Wise_Customer_Statement = 6994,
            Salesman_Wise_Credit_Sale_Return = 6995,
            Salesman_Wise_Direct_Sale_Return = 6996,
            Salesman_Wise_Direct_Sale = 6997,
            Salesman_Wise_Receipt = 6998,
            Item_Wise_Sale_Summary = 6999,



            PP_RPT_JobEntryRegister_Portal = 4998, // not available in db
            PP_RPT_RedoJobRegister_Portal = 4999, // not available in db
            PP_RPT_PurchaseRegister = 4000,

            CC_MRequiredCustomerConfirmation = 4001,
            CC_MAssignRequestToEmployee = 4002,
            CC_MClientResponse = 4003,
            PP_RPT_InvoiceAnalysis = 4006,
            PP_RPT_GenerateBarcodeForImpression = 4007,
            PP_RPT_ReprintBarcodeForImpression = 4008,
            PP_RPT_CustomerOutStanding = 4010,
            PP_RPT_LabTechnicianPerformence_Dashboard = 4011,
            PP_RPT_CUSTOMERANALYSIS = 4012,
            PP_RPT_Dispatch_Challan = 4013,
            PP_RPT_JobOut_Challan = 4014,
            PP_RPT_Design = 4015,
            PP_RPT_CustomerFollowUp = 4019,
            PP_RPT_JobDispatchsms = 4020,
            MM_RPT_VerifyInwardOutward = 4021,
            PP_RPT_ChallanNo = 4022,
            PP_RPT_CustomerOutStandingLocal = 4023,
            // Report Last
            General_Material_Summary = 5000,
            //RPTS.
            Auto_hr_reimbursementavailment_claimtype = 310,
            Auto_HR_RuleFor = 294,

            RPT_MM_Stock = 5990,
            RPT_MM_Purchase = 5992,
            // FOR REPORT $$$
            RPT_Item_Reorder_Information = 5970,
            RPT_Supplier_Opening_Balance = 5971,

            RPT_Release_Slip = 5973,
            RPT_Scheduling_Aggrement = 5974,
            RPT_SoftwareSubComponent_Abbriviation = 5975,
            RPT_Purchase_Order_Register = 5976,
            RPT_Purchase_Request_Register = 5977,
            RPT_Item_Request_Register = 5978,


            //RPT_Inventory_difference_summary=5979,
            RPT_Item_Movement_Register = 5979,
            RPT_Inventory_difference = 5980,
            RPT_CurrentStockWeight = 5981,
            RPT_Stock_Item = 5982,
            RPT_Item_Transaction = 5983,
            RPT_Stock_Quantity = 5984,
            //RPT_Item_Wise_Stock_Value = 5985,
            RPT_Pending_Purchase_Order = 5985,
            RPT_Pending_Issue = 5986,
            RPT_Pending_Receipt = 5987,
            //RPT_Item_Group_Wise_Stock_Value = 5987,
            RPT_Stock_Value = 5988,
            RPT_Current_Stock = 5989,
            RPT_ItemWise_LastThree_Purchase = 5991,
            RPT_OUWise_Purchase = 5993,
            RPT_ItemWise_OUWise_Purchase_Return = 5994,
            RPT_Item_Wise_OUWise_Purchase = 5995,
            RPT_ItemWise_Purchase = 5996,
            RPT_Supplier_Statement = 5997,
            RPT_SupplierWise_Purchase_Return = 5998,
            RPT_SupplierWise_Purchase = 5999,
            //RPT_SD_Sales = 3975,
            //Pending_Sales_Order = 3977,

            // new in stock and purchase report
            //Supplier_Wise_Unbilled_Delivery = 3965,
            //

            //<<<<<  This will not be used in back end
            Consider_Days = 30005,
            Auto_softwaresubcomponent_usage_user_wise = 30003,

            RPT_ACC_Non_Item_Based_Invoice = 12962,
            RPT_ACC_Advance_Payment_Register = 12963,
            Sales_KPI = 12964,
            Interim_Profitability = 12965,
            OrganizationUnit_Statement = 12966,
            Asset_Disposal = 12967,
            Asset_Assignment = 12968,
            Asset_Depriciation = 12969,
            Assets = 12970,
            Asset_Initial_Balance = 12971,
            Cost_Center_Statement = 12972,
            Pending_Advance_Debit_Credit_Note = 12973,
            RPT_ACC_Account = 12974,
            RPT_ACC_Account_new = 12975,   //amit
            Depericiation = 12985,
            Debit_Credit_Note = 12986,
            Balance_Sheet = 12987,
            Income_Expenditure = 12988,
            Trial_Balance = 12989,
            Account_Cash_Flow = 12990,
            Account_Day_Book = 12991,
            //Cost_Center_Statement = 12992,
            Ledger_Statement = 12993,
            Account_Balance = 12994,
            Account_Breakdown = 12995,
            Yearly_Summary_Activity = 12996,
            Account_Activity = 12997,
            Bank_Reconciliation = 12998,
            Cash_Bank_Book = 12999,
            Bank_Cash_PTT_Account= 13000,
            Customer_Receivable_Account= 13001,
            Supplier_Payable_Account= 13002,
            TCD_Payable= 13003,
            TCD_Receivable= 13004,
            PRESENT_YEAR_LOSS_INCOME= 13005,
            PRESENT_YEAR_PROFIT_LIABILITIES_= 13006,
            OWNERS_EQUITY= 13007,
            PRESENT_YEAR_LOSS_LIABILITIES = 13008,
            PRESENT_YEAR_PROFIT_EXPENDITURE = 13009,
            Others=13010,
            Employee= 13011,
            Fixed_Asset_Account=13012,
            Design= 30033,
            Milling = 30034,
            Design_Milling= 30035,
            Finishing = 30036,
            Aligner = 30037,
            Design_Nesting = 30038,
            Removable = 30039,
            //sudhir
            #endregion

            #region MM
            MM_TGateEntry = 5002,
            MM_TGateExit = 5003,
            MM_TRequestForQuoation_Short_Close_Reason = 5004,
            MM_TGoodsReceipt = 5006,
            MM_TPurchaseReturn = 5007,
            MM_TSubContractOrder = 5008,
            MM_MItemSalesInformation = 5009,
            MM_TPurchaseOrder = 5010,
            MM_MPurchasingGroup = 5013,
            MM_Muom = 5014,
            MM_MStorage_Location = 5015,
            MM_MSupplier = 5016,
            MM_MUOMGroup = 5017,
            MM_MItemCategory = 5018,
            MM_MSupplierItemInformation = 5019,
            MM_MItemGroup = 5020,
            MM_MPurchasingValueKey = 5021,
            MM_TRequestForQuotation = 5022,
            MM_TContract = 5023,
            MM_TItemRequest = 5024,
            MM_MPurchasingOrganization = 5025,
            MM_MAssignPurchasingOrganizationToOrganizationUnit = 5026,
            MM_MAssignPurchasingOrganizationToCompany = 5027,
            MM_TReleaseSlip = 5028,
            MM_TReleaseSlip_ShortCloseReason = 6000,
            MM_MProcedure = 5029,
            MM_MPointScoring = 5030,
            MM_MAttributeGroup = 5031,
            MM_TStockReceipt = 5132,
            MM_MItem = 5032,
            MM_MItem_Configuration = 5036,
            MM_MItem_Purchase_Info = 5037,
            MM_MItemSalesInfoVolumeRebateGroup = 5040,
            MM_MItemSalesInfoCommissionGroup = 5041,
            MM_TDirectOUStockTransfer = 5043,
            MM_TStockTransferTwoStepProcedure = 5044,
            MM_TTransferRequest_Main = 5045,
            MM_TTransferRequest_OrganizationUnit = 5142,
            MM_TStockReceipt_OU = 5145,
            LO_TStockTransferReceipt_Reversal = 5146,
            MM_TStockAdjustment = 5047,
            MM_MNote = 5048,
            MM_MItem_SalesGeneralOrganizationUnit = 5049,
            MM_MSupplier_PaymentControl = 5053,
            MM_MSupplier_Purchasing_Info = 5054,
            MM_MSupplier_Correspondence_Account_Info = 5055,
            MM_MSupplier_AccountingInformation = 5056,
            //MM_TStockReturnDetails = 5057,
            MM_MPurchaseCategory = 5057,
            MM_TOpeningStock = 5058,
            MM_mwarehouse_company = 5064,
            MM_MSupplierEvaluationWeighting = 5065,
            MM_TStockissue_Company = 5066,
            MM_MSupplier_Control_Info = 5068,
            MM_MSupplier_BankDetail = 5069,
            MM_TOpeningBalanceDocument = 5071,
            MM_TRequest = 5079,

            MM_MItemAttributeUsage = 5067,
            MM_OrganizationLotNumber = 5072,
            MM_OrganizationSerialNumber = 5073,
            MM_CompanyLotNumber = 5074,
            MM_CompanySerialNumber = 5075,
            MM_OrganizationUnitLotNumber = 5076,
            MM_OrganizationUnitSerialNumber = 5077,
            MM_MItemCompanyConfiguration = 5078,
            MM_MItemOrganizationUnitConfiguration = 5070,
            MM_Mitem_Inherit = 5080,
            MM_TVisitorPass_Main = 5081,
            MM_MDefaultStorage = 5082,
            MM_TGoodsReceipt_Reason = 5083,
            MM_TSubContractRequest = 5084,
            MM_TPurchaseRequest = 5085,
            MM_TPurchase = 5087,
            // MM_TStockStatusConversion_OU = 5088,
            MM_TStockStatusConversion = 5088,
            MM_TStockStatusConversion_Reason = 5089,
            MM_MSubcontractBOM = 5091,
            MM_TMaterialRequestProcess = 5092,
            MM_TStockissue_OU = 5094,
            MM_MItem_Availability_Rule = 5095,
            MM_MSupplier_Branch_Info = 5098,
            MM_MSupplier_AccountingInfo_LatePaymentBlockReason = 5101,
            MM_MSupplier_Portal_Info = 5102,
            MM_TLotAndSerialNumber = 5103,
            MM_MItemLocking = 5106,
            MM_MSupplier_QuickSearch = 5107,
            MM_TItemRequest_ShortCloseReason = 5108,
            MM_MSupplierGroup = 5109,
            MM_TSchedulingAgreement = 5110,
            MM_TPurchaseQuotation = 5111,
            MM_TSubContractQuotation = 5112,
            UDT_ReleaseSlip_Short_Close_Reason_Type = 5100,
            MM_MSupplierCategory = 5115,
            MM_MItemType = 5116,
            MM_TStockTransferNote_OU = 5117,
            MM_TStockTransferReceipt_OU = 5119,
            MM_TStockTransferRequest_ShortCloseReason_OU = 5120,
            //MM_TStockTransferRequest_ShortCloseReason_BetweenCompany = 5121,
            MM_Stock_Status_Conversion_OU = 5121,
            MM_TDirectCompanyStockTransfer = 5122,
            MM_TGateExit_OU = 5123,
            MM_TStockTransferOrder_OrganizationUnit = 5124,
            MM_TStockTransferOrder_Main = 5141,
            MM_TItemLossInTransit_OU = 5125,
            MM_TItemLossInTransit = 5127,
            LO_TPhysicalInventoryCount = 5128,
            LO_TPhysicalInventoryCount_OU = 5129,

            MM_TStockTransferOrder_ShortCloseReason_OU = 5050,
            LO_TStockTransferNote_Reversal = 5130,
            MM_MItemType_NumberingSystem = 5131,
            MM_MSupplier_Branch_Info_QualityType = 5133,
            MM_TRequest_ShortClose_Reason_Type = 5134,
            MM_MItem_InquireStock = 5135,
            MM_TStockTransferNote = 5137,

            UDT_Contract_Short_Close_Reason_Type = 5113,
            MM_tschedulingagreement_shortclosereason = 5114,
            MM_MItemReorderConfiguration = 5138,
            UDT_PurchaseOrder_Short_Close_Reason = 5139,
            MM_TStockAdjustment_OU = 5143,
            MM_TVisitorPass_OU = 5144,
            MM_TDirectStockTransfer_Reversal = 5147,
            MM_TGoodsReceipt_Reversal = 5148,
            MM_TStockIssue_Reversal = 5149,
            MM_TStockReceipt_Reversal = 5150,
            MM_TPurchaseReturn_Reversal = 5151,
            MM_TProcessMapping = 5152,
            MM_MItem_Barcode = 5159,
            Common_ParentNumberingSystem = 13004,
            MM_MPurchaseTypeGroup = 5188,//Added by Sudhir
            MM_MDivision = 5189,//           
            MM_MItemSubCategory = 5198,
            MM_MConsumption_Dashboard = 5202,
            //PM_ACC_TSupplierDebitCreditNote = 12002,
            //PM_Acc_TSupplierAdjustmentVoucher = 12003,
            // new 
            MM_TOpeningStock_OU = 5118,
            MM_TOpeningStock_Warehouse = 4010,
            MM_TConsumption = 5163,
            MM_TItemConsumption = 5164,
            MM_TAssetIssue = 5165,
            MM_TAssetreceipt = 5166,
            MM_MitemReport = 5167,
            MM_TGOODSRECEIPT_TCDDASHBOARD = 5168,
            MM_TGOODSRECEIPT_CURRENCYDASHBOARD = 5169,
            MM_ITEMREORDER_DASHBOARD = 5170,
            MM_ITEMREORDER_DASHBOARD_T1 = 5190,
            MM_MitemcConsumptionReport = 5171,
            MM_TDirectSale = 5172,
            MM_TAssets = 5174,
            MM_TAssets_Reversal = 5191,
            MM_TBarcodeWise_ClosingStock = 5192,
            MM_TMiscellaneous_Outward = 5193,
            MM_MStorageSection_New = 5194,
            MM_MWarehouse_New = 5195,
            MM_TConsumptionReturn = 5201,
            MM_TAssetsReturn = 5203,
            MM_TMiscellaneousReturn = 5206,
            MM_StockReport_Verification = 5205,
            MM_Inquire_Status = 5175,
            MM_TGenerateItemKit = 5176,
            MM_MSupplier_OpeningBalanceDocument = 5177,
            MM_MCustomer_OpeningBalanceDocument = 5178,
            MM_TDirectPurchase = 12048,
            MM_TDirectSale_Reversal = 5179,
            MM_ItemKitReturn = 5180,
            LO_TStockTransferReceipt = 5140,
            MM_TDirectSaleInvoice = 5181,//added by sudhir
            MM_TDirectSaleInvoice_Reversal = 5185,//added by sudhir
            MM_TStockReceiptConfirmation = 5186,
            MM_TOpenKitItem = 5204,
            MM_TProduceItem = 5207,
            MM_DirectSale_TrackPackingBarcode = 5208,
            MM_MOU_wise_closing_stock = 5209,

            MM_MDirect_Sale_Summary = 5210,
            MM_MDirect_Sale_Challan_Consolidated = 5211,
            MM_MDirect_Sale_Challan_Summary = 5212,
            MM_MOrder_Invoice_Consolidated = 5213,
            MM_MOrder_Invoice_Summary = 5214,
            MM_MDirectStock_TransferInTransit = 5215,
            MM_MClosingStock = 5216,
            MM_MClosingStock_ShelvesWise = 5217,
            MM_MStockReceipt = 5218,
            MM_MStockReceiptInTransit = 5219,
            MM_MCustomerDirectInvoiceNIB = 5220,
            MM_MInquireBarcode = 5221,
            //Direct Sale - Consolidate=5222,  ---not entry in menuitem
            MM_Barcode_Report_Vedia = 5223,
            MM_ItemClosingStock_Supplierwise = 5224,
            MM_TItemScrap = 5225,
            MM_MItemConfiguration = 5226,  //-- added by Milind Bane 19/03/2021
            MM_MStockRequirement = 5227,//-- added by Milind Bane 25/03/2021
            MM_Mitem_Shortage = 5228,//-- added by Milind Bane 23/03/2022
            MM_MInquireBarcodeAsset = 5229,
            //MM Ends
            #endregion

            #region WM warehouse
            WM_TItemLossInTransit = 4029,
            OU_ItemLostInTransit_Reversal = 5156,
            WH_ItemLostInTransit_Reversal = 4049,
            //PM_ACC_TInvoicePayment = 12084,
            //PM_ACC_TSupplierAdvance = 12018,
            Auto_sd_adjustmenttype = 287,
            //RM_ACC_TCustomerOrderInvoice = 12021,
            //RM_ACC_TCustomerDirectInvoice = 12013,
            //extra


            WM_MStorageBin = 4001,
            WM_MStorageType = 4002,
            WM_MWarehouse = 4003,
            WM_MStorageSection = 4004,
            WM_TStockissue_WH = 4005,
            WM_TStockReceipt = 4006,
            WM_MWarehousePlanning = 4007,
            WM_TStockReturn = 4008,
            WM_MWarehouseCompanyMapping = 4009,
            MM_TStockTransferNote_Warehouse = 4011,
            WM_TDirectWarehouseStockTransfer = 4012,
            WH_TStockTransferReceipt_WH = 4013,


            WM_TStockreturn_Inventory = 4022,
            WM_TStockreturn_Production = 4023,
            WM_TStockreturn_Service = 4024,
            WM_TStockreturn_Subcontract = 4025,


            MM_TGateExit_Warehouse = 4026,
            MM_GateExit_ShortCloseReason = 4028,
            LO_TPhysicalInventoryCount_WH = 4031,
            MM_TStockStatusConversion_Warehouse = 4033,
            WM_TDirectSale = 4035,
            WM_TDirectSaleReturn = 4038,
            MM_TStockTransferOrder_WareHouse = 4040,
            MM_TTransferRequest_WareHouse = 4041,
            MM_TStockAdjustment_WH = 4042,
            MM_TVisitorPass_WH = 4043,
            WH_DirectSale_Reversal = 4044,
            WH_DirectSaleReturn_Reversal = 4045,
            WH_DirectStockTransfer_Reversal = 4046,
            WH_StockTransferNote_Reversal = 4047,
            WH_StockTransferReceipt_Reversal = 4048,
            // WH_ItemLostInTransit_Reversal = 4049,
            WH_StockIssue_Reversal = 4050,
            WH_StockReceipt_Reversal = 4051,

            LO_MRoute = 10004,
            LO_MVehicle = 10005,
            LO_TPhysicalInventoryPlan = 5160,
            LO_TPhysicalInventoryPlan_OU = 5161,
            LO_TPhysicalInventoryPlan_WH = 4036,
            LO_TPhysicalInventoryPlan_ShortClose_ReasonType = 5162,


            Common_Amendment = 30001,
            //SupplierDirectInvoice_ItemBased = 12102,
            OU_TDirectStockTransfer_Reversal = 5153,
            OU_TStockTransferNote_Reversal = 5154,
            OU_TStockTransferReceipt_Reversal = 5155,
            //OU_ItemLostInTransit_Reversal = 5156,
            OU_StockIssue_Reversal = 5157,
            OU_StockReceipt_Reversal = 5158,
            //RM_ACC_TCustomerDirectInvoice_ItemBased = 12139,
            //RM_ACC_TCustomerDirectInvoice_NonItemBased = 12140,
            #endregion

            #region TM Ticket Management
            TM_MTicketType = 9001,
            TM_MDashboard = 9002,
            TM_MTicketSource = 9003,
            TM_MDueTime = 9004,
            TM_MTicketRegistration = 9005,
            TM_MTicketAnalyzer = 9006,
            TM_REPORT = 9007,

            // Added By Tarun
            Auto_TM_Priority = 9007,
            Auto_TM_Status = 9008,
            Auto_TM_Attempt = 9009,
            Auto_PP_ProspectStatus = 9010,
            Auto_TM_Days = 9011,
            Auto_TM_Hours = 9012,
            TM_MTicketRegistration_New = 9013,//TM Last
            RPT_QueryRegistrationReport = 9014,
            PP_TQueryAnalyzer_CaseONHoldReason_Type_UDT = 9015,//rupesh 27Oct2020
            TM_MQuery_Preferences = 9016,
            TM_MQuery_Template = 9017,//rupesh 23April2020
            #endregion

            #region HR

            HR_MTimeTable = 7002,
            HR_MLoanSetup = 7003,
            HR_MLeaveTypeSetup = 7004,
            HR_MWorkPattern = 7006,
            Hr_Professional_Tax = 7010,
            HR_MLumpsumDefine = 7011,
            HR_MAttendanceSetting = 7012,
            HR_MHolidayList = 7014,
            HR_MEmployee = 7016,
            HR_MLeaveConfiguration = 7019,
            HR_MLumpsumDefineSalaryStructurewise = 7020,
            HR_MGrade = 7021,
            HR_MDepartment = 7022,
            HR_MPayScale = 7023,
            HR_MPosition = 7024,
            HR_MLeaveRegister = 7025,
            HR_MProfessionalGroup = 7026,
            HR_MDefineESIGroup = 7027,
            HR_MDefineProvidendFundGroup = 7028,
            HR_MEmployee_Designation = 7029,
            HR_MEmployee_ReasonForSeparation = 7030,
            HR_MSalaryHead = 7031,
            HR_MEmployee_Assignment = 7032,
            HR_MSalaryStructure = 7033,
            HR_MEmployeeSeparation_RejectionReason = 7034,
            HR_MAssignHeadToSalaryStructure = 7036,
            HR_MHrInformation = 7037,
            HRInformation_Qualification_New = 7038,
            HRInformation_QualificationNature = 7039,
            HRInformation_QualificationClass = 7040,
            HRInformation_Institution_New = 7041,
            HRInformation_IndustryType_New = 7042,
            HR_MSlab = 7043,
            HR_MEligibilityAndRecoveryRule = 7044,
            HR_TLeaveApplication = 7045,
            HRInformation_Relation = 7046,
            HR_MEmployee_Identification = 7047,
            HR_MAssignEmployeeToPurchasingGroup = 7048,
            HR_MEmployee_UDT_SpecailDates = 7049,
            HR_MEmployee_ID_Lang = 7050,
            HR_MEmployee_FamilyAndSpecialDates = 7051,
            HR_MEmployee_Type = 7052,
            HR_MEmployee_Qual_Exp_Training = 7053,
            HR_MJob = 7054,
            HR_MJobResponsibility = 7056,
            HR_MJob_UDT_JobClassification = 7057,
            HR_MJob_UDT_JobLevel = 7058,
            HR_MEmployeeSepration = 7059,
            HR_MEmployee_SeprationReason = 7060,
            HR_MEmployer_SeprationReason = 7061,
            HR_MJobResponsibility_JobResponsibilityType = 7062,
            HR_MPayScale_MScaleValue = 7063,
            HR_MDependantSalaryHead = 7064,
            HR_MEmployeeSepration_CheckList = 7065,
            HR_MEligibilityAndRecoveryRule_UDT_ReasonForChange = 7066,
            HR_MDependantSalaryHead_ProfessionalTaxUnit = 7067,
            HR_MDependantSalaryHead_DeductionFrequency = 7068,
            HR_MDependantSalaryHead_EmploymentDuration = 7069,
            HR_MEmployeeAssignment_ReasonForChange = 7070,
            HR_MShift = 7071,
            HR_MSalaryHeadValue = 7073,
            HR_TEmployeeAttendance = 7074,
            HR_TEmployeeAttendence_Reason = 7075,
            HR_TLeaveApplication_LeaveReason = 7076,
            HR_TLoanApplication = 7077,
            HR_TLoan_Application_RejectionReason = 7078,
            HR_MAdvanceSetup = 7079,
            HR_MAdvanceSetup_ReasonForChange = 7081,
            HR_TSetOpeningBalance = 7082,
            HR_TOtherIncomeLossDetail = 7083,
            HR_MLoanSetup_DocumentDetail = 7084,
            HR_MAdvanceSetup_DocumentDetail = 7085,
            HR_MLoanSetup_Frequency = 7086,
            HR_MLoanSetup_ReasonForChange = 7087,
            HR_TEmployeeDeductionDetail = 7088,
            HR_TPreviousEmploymentIncome = 7089,
            HR_TEmployeeHouseRent = 7090,
            HR_MReimbursementSetup = 7091,
            HR_MAvailmentsetup_DocumentDetail = 7092,
            HR_TAdvanceApplication = 7093,
            HR_TAdvance_Application_RejectionReason = 7094,
            HR_TLoanapplication_DocumentDetail = 7095,
            HR_TAdvanceapplication_DocumentDetail = 7096,
            HR_MEmployee_QuickSearch = 7097,
            UDT_HR_MSalaryHeadClassification = 7099,
            HR_MWorkLocation = 7100,
            HR_MSupportingDocumentDetail = 7101,
            HR_MEmployeeSalesCommission_HierarchyConfirgation = 7102,
            HR_MEmployee_SalaryDetail = 7107,
            HR_MAirTicket = 7121,
            HR_MEmployeeShiftMapping = 7122,
            HR_MAssignSalaryStructureToEmployee = 7123,
            HR_MEmployeeWorkProfile = 7124,
            HR_MAssignWorkProfileToEmployee = 7125,
            HR_TEmployeeAttendance_Biometrics = 7126,
            HR_TEmployeeAttendance_Biometrics_Reverse = 7127,
            HR_TVacation = 7128,

            HR_MEOSCalculationTemplate = 7129,
            HR_MEmployeeReplacement = 7130,
            HR_TVacation_Reversal = 7131,
            HR_MEditAttendance = 7132,
            PP_MEmployee_QuickSearch = 7133,
            Auto_HR_TimeInout = 7134,
            HR_MLoanSetupNew = 7135,
            HR_TProcess_Attendance = 7136,
            HR_TProcessTargetUnits = 12234,
            HR_MSalaryHeadSetup = 7137,
            Auto_HR_CalculationFields = 7138,
            HR_MSalaryHead_CalculationValues = 7139,
            HR_tTDS = 7140,
            HR_TOverrTimeForm = 7141,
            HR_TLeave_Application = 7142,
            HR_MEmployeeIncrement = 7143,
            HR_TSyncAttendance = 7144,
            HR_SalesIncentive_Salary = 7145,
            HR_MEmployeeOUMapping = 7146,
            HR_TAttendanceAdjustment = 7149,
            HR_MEmployeeTransfer = 7150,
            HR_TOT_Form_Bulk = 7151,
            Auto_HR_TAttendanceAdjustment_Month = 151,
            Auto_HR_TAttendanceAdjustment_Year = 153,
            Auto_HR_TCfOTAndLeaveAdjustment_Month = 154,
            HR_Leave_Application_UDT = 7152,

            HR_MEmployeeDesignationMapping = 7148,
            HR_tOther_E_D = 7153,
            Auto_HR_tOther_E_D_SalaryHead = 7153,
            HR_MEmployeeDepartmentMapping = 7154,
            HR_MEmployeeRejoin = 7155,
            HR_TAllowanceAdjustment = 7156,
            pg_HR_MAttandanceRule = 7158,//Last
            HR_MEmployeeCostCenterMapping = 7160,
            HR_MSalarySetup = 7161,
            HR_MDepartmentProcessSequence = 7162,
            Auto_HR_AllowanceAdjustment_Fields = 7157,
            HR_MSalaryHold = 7159,
            hr_MEmployeePerformanceBonus = 7163,
            HR_TDS_ReceiptNumber = 7164,
            HR_MDeclaration_Form = 7165,
            HR_TAbsentAdjustment = 7167,
            pg_HR_TPointsAdjustment_WithProcess = 7168,
            pg_HR_TPointsAdjustment_WithOutProcess = 7169,
            HR_TBonus_and_LeaveSalary = 7170,
            HR_TAllowanceApplicable = 7171,
            HR_MIncentive_Template = 7172,
            HR_MEmployee_IncentiveTemplate_Mapping = 7173,
            PP_TDocumentProcess = 7174,
            HR_TIncentive_Payment = 7175,
            HR_TIncentiveVerify = 7176,
            HR_TIncentiveVerif_Type1 = 7177, //Cheque Collection
            HR_TIncentiveVerif_Type2 = 7178, //Leave Benefit
            HR_TIncentiveVerif_Type3 = 7179, //ENE Primary Scan
            HR_TIncentiveVerif_Type4 = 7180, //ENE secondary Scan
            HR_TIncentiveVerif_Type5 = 7181, //ENE Implant Scan
            HR_TIncentiveVerif_Type6 = 7182, // Shipping charges incentive paid to Delivey boys
            HR_TIncentiveVerif_Type7 = 7183, //Marketing Person Any conference related Incentive
            HR_TIncentiveVerif_Type8 = 7184, //Chairside Incentive
            HR_TAdhocIncentive = 7185,
            HR_TIncentiveVerif_Type9 = 7186, //Marketing girls incentive working for E&E
            HR_TIncentiveVerif_Type10 = 7187, //Delhi Staff Perfomance Bonus transfer
            HR_TIncentiveVerif_Type11 = 7188, //E&E Dentist Reimbusement (Ola / Uber)
            HR_TIncentiveVerif_Type12 = 7189, //Communication department 11 Hr Attendance
            HR_TIncentiveVerif_Type13 = 7190, //Target Points (Technicians)
            HR_TProcessIncentiveTransfer = 7191, //
            HR_TEmployeebenefits = 7192, //

            HR_TCfOTAndLeaveAdjustment = 7193,
            Auto_HR_TCfOTAndLeaveAdjustment_CFOT = 7194,
            Auto_HR_TCfOTAndLeaveAdjustment_Leave = 7195,
            HR_TEmployeeShortFallAdjustment = 7196,
            Hr_TCompOffAdjustment = 7197,
            Hr_LeaveApplication=7198,

            #endregion

            #region SD sales and distribution
            SD_MCustomer = 6001,
            SD_TSaleOrder = 6002,
            SD_TDropshipSaleOrder = 6003,
            SD_TPackSlip_Reverse = 6004,
            SD_TSaleReturn = 6005,
            SD_TStockTransferOrder = 6006,
            SD_TCustomerComplaints = 6007,
            SD_TCustomerInquiry = 6009,
            SD_TItemLossInTransit = 6010,
            SD_TSaleReturn_Reversal = 6011,
            SD_TSalesQuotation = 6012,
            SD_TPackSlip = 6013,
            SD_MDistributionChannel = 6014,
            SD_MDivision = 6015,
            SD_MSaleArea = 6016,
            SD_MCustomerGroup = 6017,
            SD_MAssignCommissionGroupToSalesOrg = 6018,
            SD_MSalesOrganization = 6019,
            SD_MShippingPoint = 6020,
            SD_TDropshipReceipt = 6021,
            SD_MPriceList = 6022,
            SD_MCustomerItemInformation = 6023,
            SD_TContractSaleOrder = 6024,
            SD_MCustomer_Branch_Info = 6027,
            SD_MCustomer_SalesOrganization_Mapping = 6028,
            SD_MCustomer_AccountingInformation = 6029,
            SD_MCustomer_AccountingInfo_LatePaymentBlockReason = 6030,
            SD_MCustomer_Correspondence_Account_Info = 6031,
            SD_MCustomer_Portal_Info = 6032,
            SD_MSalesTerritory = 6033,
            SD_MCustomer_BlockingCustomerInformation = 6034,
            SD_MCustomer_QuickSearch = 6035,
            SD_MSaleType = 6050,
            SD_TSaleOrderDispatch = 6052,
            SD_TSaleOrderDashboard = 6053,
            Customer_Complaints_Type = 6036,
            UDT_Contract_Sale_Order_Short_Close_Reason = 6037,
            UDT_Sales_Order_Short_Close_Reason = 6038,
            UDT_DropShipSaleOrder_Short_Close_Reason = 6039,
            SD_MAssignSO_To_DistributionChannel = 6040,
            SD_MCustomerCategory = 6041,
            UDT_Sales_Quotation_Short_Close_Reason = 6042,
            UDT_Sale_Return_Reason = 6043,
            SD_MCustomer_SalesManMapping = 6044,
            SD_MCustomer_CreditConfiguration = 6045,
            SD_MCommissionGroup = 6046,
            SD_MVolumeRebateGroup = 6047,
            UDT_DropShip_SaleOrder_OrderType = 6048,
            SD_TSalesTarget = 6049,

            #endregion

            #region FI ACC //Finance / Account
            FI_AA_MAssetLocation = 12001,
            PM_ACC_TSupplierDebitCreditNote = 12002,
            PM_Acc_TSupplierAdjustmentVoucher = 12003,
            Acc_MAccountGroup = 12005,
            Acc_MGeneralLedgerAccount = 12006,
            Acc_MSubledgerAccount = 12007,
            PM_ACC_TSupplierOrderInvoice = 12009,
            // PM_ACC_TSupplierAdvance_Advance = 12010,
            RM_Acc_MCreditRepresentativeGroup = 12012,
            RM_ACC_TCustomerDirectInvoice = 12013,
            RM_Acc_MRiskCategory = 12014,
            PM_ACC_TSundryPayment = 12015,
            RM_ACC_TDirectSale = 12016,
            PM_ACC_TSupplierAdvance = 12018,
            OU_TDirectSaleReturn = 12019,
            RM_ACC_TCustomerOrderInvoice = 12021,
            RM_Acc_TCutomerAdjustmentVoucher = 12022,
            RM_ACC_TCustomerAdvanceReceipt = 12023,
            ACC_MGeneralLedgerAccount_AvailabilityRule = 12024,
            RM_ACC_TCustomerDebitCreditNote = 12025,
            RM_ACC_MCreditterm = 12026,
            FI_AA_MDepreciationRuleSetUp = 12028,
            FI_AA_MAssetInformation = 12029,
            FI_AA_TAssetDepreciation = 12030,
            RM_ACC_TSundryReceipt = 12031,
            FI_aa_tassetcapitaljournal = 12032,
            FI_ACC_MEmployeeEarningAccountDefination = 12034,
            SupplierOrderInvoice_Reversal = 12037,
            FI_ACC_MUsageAccountDefination = 12038,
            FI_ACC_MCashDetail = 12097,
            // FI_Acc_MSupplierGroupAccountDefination = 12039,
            FI_Acc_MCustomerGroupAccountDefination = 12040,
            FI_acc_MAssetClassDefination = 12041,
            //  FI_ACC_TJournalVouchers = 12042,
            PM_ACC_TSupplierDirectInvoice = 12044,
            Acc_MPayTerm = 12045,
            Acc_MToleranceGroup = 12046,
            FI_ACC_MBankCashAccountDefinition = 12047,
            // FI_acc_MItemAccountDefination = 12048,
            FI_acc_MEmployeeLoanTypeDefinition = 12049,
            // FI_ACC_TRecurringVoucherTemplate = 12050,
            FI_ACC_MInterestIndicator = 12051,
            PM_Acc_MReleaseGroup = 12052,
            FI_ACC_MCashManagementGroup = 12053,
            //  FI_ACC_MBankCashAccountDefinition_BankChargeType = 12054,
            //  FI_ACC_MTCDAccountDefination = 12055,
            //  FI_ACC_MTCD = 12056,
            //  FI_ACC_MTCDSlab = 12057,
            //   FI_ACC_MGroupTCD = 12058,
            FI_AA_MDepreciationCategory = 12059,
            FI_AA_MDepreciationRuleAssigment = 12060,
            //FI_AA_MAssetRuleAssignment = 12060,
            FI_AA_TAssetDisposal = 12061,
            Acc_MGeneralLedgerAccount_CompanyConfiguration = 12062,
            FI_ACC_MScheduleVIMapping = 12063,
            PM_ACC_TSupplierDeposit = 12064,
            //SundryPayment_Customer = 12065,
            SundryPayment_Others = 12066,
            //  FI_ACC_TInitialbalance = 12067,
            SundryReceipt_Supplier = 12068,
            SundryReceipt_Others = 12069,
            SundryPaymentType = 12070,
            SundryReceiptType = 12071,
            RM_ACC_TCustomer_Debit_Note = 12072,
            Asset_Disposal_Reversal = 12073,
            Customer_Receipt = 12074,
            FI_ACC_MRevenueTypeAccountDefination = 12075,
            // FI_ACC_MExchangeRate = 12076,
            FI_ACC_MSalaryheadAccountDefination = 12078,
            FI_ACC_TContra = 12079,
            FI_Acc_MExpenseType = 12080,
            RM_ACC_TCustomer_Credit_Note = 12081,
            SupplierDebitCreditNote_Purpose = 12082,
            SupplierDebitCreditNote_SupplierNoteType = 12083,
            RM_ACC_TDirectSaleReturn_Reason = 12086,
            CustomerDebitCreditNote_Purpose = 12091,
            CustomerDebitCreditNote_CustomerNoteType = 12092,
            CustomerOrderInvoice_InvoiceType = 12093,
            SundryReceipt_Reversal = 12094,
            SundryPayment_Reversal = 12095,
            JournalVoucher_Reversal = 12096,
            FI_ACC_MBankDetails = 12098,
            Contra_Reversal = 12099,
            FI_ACC_MCommissionAccountDefination = 12100,
            FI_MA_MBudgetDefination = 12101,
            SupplierDirectInvoice_ItemBased = 12102,
            SupplierDirectInvoice_NonItemBased = 12103,
            PM_InvoiceType = 12105,
            PM_ACC_TPayByCash = 12106,
            PM_ACC_TSupplierCreditNote = 12107,
            PM_ACC_TSupplierDebitNote = 12108,
            PayByCash_Reversal = 12109,
            FI_acc_MExpenseTypeAccountDefination = 12110,
            PM_ACC_TInvoicePayment = 12084,
            // need to delete this ...as it is renamed ^
            FI_acc_MPurchaseTypeAccountDefination = 12110,
            //

            PM_ACC_TSupplier_DebitCreditNote_Reversal = 12111,
            PM_ACC_TEmployeeEarning = 12112,
            OU_TDirectSale = 12113,
            FI_ACC_TBankReconciliation = 12114,

            SupplierAdvance_Reversal = 12115,
            PM_ACC_TPayByBank = 12116,
            PayByBank_Reversal = 12117,
            DirectSale_Reversal = 12118,
            FI_AA_MAssetInformation_Reversal = 12119,
            FI_AA_TAssetInitialbalance = 12120,
            FI_Acc_TBankCreditDetail = 12121,
            FI_AA_TAssetAssignment = 12124,
            FI_Acc_TBabkCreditDetail_InvoiceDetail = 12125,
            RM_ACC_TDirectSaleReturn = 12126,
            DirectSaleReturn_Reversal = 12127,
            //    FI_Acc_MPostingAccountDefination = 12128,
            Acc_MGeneralLedgerAccountGroup = 12129,
            FI_Acc_TBankCreditDetail_BankGuarantee = 12122,
            FI_Acc_TBankCreditDetail_LaterOfCredit = 12123,

            RM_ACC_TCustomer_DebitCreditNote_Reversal = 12130,
            PM_ACC_TEmployeeEarning_Reversal = 12131,
            FI_AA_TAssetDepreciation_reversal = 12132,
            PM_ACC_TSupplierDirectInvoice_reversal = 12133,
            PM_ACC_TEmployeeEarning_ProcessReversal = 12134,
            PM_ACC_TInvoicePayment_reversal = 12135,
            RM_ACC_TInvoiceReceipt = 12136,
            RM_ACC_TInvoiceReceipt_reversal = 12137,
            RM_ACC_TCustomerOrderInvoice_reversal = 12138,
            RM_ACC_TCustomerDirectInvoice_ItemBased = 12139,
            RM_ACC_TCustomerDirectInvoice_NonItemBased = 12140,
            RM_ACC_TCustomerDirectInvoice_Reversal = 12141,
            RM_ACC_TEmployeeDeduction = 12142,
            RM_ACC_TCustomerAdvanceReceipt_reversal = 12143,
            SundryPayment_ProcessedReversal = 12144,
            //Removed Process Reverse From SundryReceipt
            //SundryReceipt_ProcessedReversal = 12145,
            SupplierAdvance_ProcessedReversal = 12145,
            FI_ACC_MEmployeeDeductionAccountDefination = 12146,
            RM_ACC_TEmployeeDeduction_Reversal = 12147,
            RM_ACC_TEmployeeDeduction_ProcessReversal = 12148,
            RM_Acc_TCustomerAdjustmentVoucher_Reversal = 12149,
            RM_Acc_TSupplierAdjustmentVoucher_reversal = 12150,
            PM_Acc_TEmployeePaymentReceipt = 12151,
            PM_Acc_TEmployeePaymentDeduction = 12152,
            PM_Acc_TEmployeePaymentEarning = 12153,
            FI_Acc_MContractTypeAccountDefination = 12154,
            PM_Acc_TEmployeePaymentReceipt_Reversal = 12155,
            RM_ACC_TBalanceBillTransfer = 12156,
            OU_DirectSale_Reversal = 12157,
            OU_DirectSaleReturn_Reversal = 12158,
            PM_ACC_TInvoicePayment_Payment = 12159,
            RM_ACC_TInvoiceReceipt_Receipt = 12160,
            RM_ACC_TSupplierAdvace_Receipt = 12161,
            PM_ACC_TCustomerAdvance_Return = 12162,
            PM_ACC_TInvoicePayment_CreditNotePayment = 12163,
            RM_ACC_TInvoiceReceipt_DebitNoteReceipt = 12164,
            RM_ACC_TCustomerDebitCreditNoteWOInv = 12173,
            RM_ACC_TCustomerDebitCreditNoteWOInv_Reversal = 12174,
            PM_ACC_TSupplierDebitCreditNoteWOInv = 12175,
            PM_ACC_TSupplierDebitCreditNoteWOInv_Reversal = 12176,
            FI_ACC_TCrossCompanyAdjustment = 12177,
            FI_ACC_TCrossCompanyAdjustment_Reversal = 12178,
            PM_ACC_TSupplierDebitNote_WOI = 12179,
            PM_ACC_TSupplierCreditNote_WOI = 12180,
            RM_ACC_TCustomerDebitNote_WOI = 12181,
            RM_ACC_TCustomerCreditNote_WOI = 12182,
            FI_ACC_TLedger_MonthlySummary = 12192,
            Closing_Balance_Upto_31st_Mar_2016 = 12193,
            FI_ACC_Update_FormDetail = 12194,
            Trial_Balance_Report = 12195,
            Balance_Sheet_Report = 12196,
            PANDL_Report = 12197,
            PM_ACC_TSundryPayment_Bulk = 12198,
            RM_ACC_TInvoiceReceipt_Bulk = 12199,
            HR_TProcessSalaryTransfer = 12202,
            pg_pp_Check_Invoice_Reference = 12203,



            //********* From 12183 to 12191 softwaresubcomponent  build for account posting
            //and are Exist in table so next time Start from 12192
            // FOR REPORT $$$ 
            //Added by sudhir for JV
            CustomerAdvanceAdjustment = 12204,
            CustomerJVBook_C = 12205,
            CustomerJVAdjustment = 12209,
            SupplierAdvanceAdjustment = 12206,
            SupplierJVBook_C = 12207,
            SupplierJVAdjustment = 12208,
            ChequeBounceEntry = 12210,
            ChequeBounceAdjustment = 12211,
            CustomerJVBook_D = 12212,
            SupplierJVBook_D = 12213,
            CustomerAdvanceReceipt_JV = 12220,
            ChequeBounceEntry_S = 12222,
            ChequeBounceAdjustment_S = 12221,
            //Added by sudhir for JV
            fi_acc_Miscellaneous_Account_Defination = 12223,//Account last
            FI_ACC_TBankReconciliation_Update = 12226,

            CustomerAdvancePayment = 12237,
            HR_TPerformanceBonus_Payment = 12231,
            HR_TPerformanceBonus_Percentage_Slab = 12232,
            HR_MPerformanceBonus_ExtraUnit_Rate = 12233,
            HR_TPerformanceBonus_Report = 12235,
            HR_TEmployeeTargetPoint = 12236,
            HR_Track_Pay_Slip = 12238,
            #endregion

            #region CTRL  Controlling
            CTRL_MProfitCenter = 14001,
            CTRL_MCostCenterGroup = 14002,
            CTRL_MCostCenter = 14003,
            CTRL_CostCenterMonthlySummary = 14004,
            CTRL_TCommonCostCenter = 14005,
            CTRL_TChangeCostCenterHierarchy = 14006,
            CTRL_MControllingArea = 14007,
            #endregion

            #region Smile Aligners
            SA_TPatientEntry = 22001,
            SA_TCaseEntry = 22002, //SA_TCaseEntry
            SA_TCaseStageDetail = 22005,
            SA_TVirtualSetup = 22006,
            SA_TCaseHistory = 22007,
            SA_TAligner_Dashboard = 22008,
            SA_TAligner_Report = 22009,
            SA_TJobOut = 22010,
            PP_TJobOut_DISPATCH_DEPARTMENT_IN = 22011,
            SA_TPatientEntry_PreferenceDetails = 22012,
            SA_Upload_Case = 22013,
            SA_Dashboard_Case_Review = 22014,
            SA_Dashboard_Virtual_Setup = 22015,
            SA_Dashboard_Virtual_Setup_Approval = 22016,
            SA_Dashboard_Approved_Setups = 22017,
            SA_Dashboard_Production_Files = 22018,
            SA_Dashboard_LiveCases = 22019,

            #endregion

            #region USA
            USA_TJobEntry = 23001, //USA_TJobEntry
            PP_TJobInquiry_USA = 23002, //USA_TJobEntry

            #endregion

            #region HR Report
            RE_MBuilding = 15005,
            RE_MMaintainanceOffice = 15002,
            //HR
            HR_MEmployee_Report = 14001,
            HR_PayRole_Report = 14008,
            HR_SalaryStatement_Report = 14009,
            HR_AttendanceValidation_Report = 14010,
            HR_PayRoll_Masters = 14011,
            HR_PayRoll_Employee = 14016,
            HR_PayRoll_Leave = 14012,
            HR_PayRoll_Left_Attrition_Rate = 14017,
            HR_PayRoll_OverTime = 14015,
            HR_PayRoll_PAP = 14014,
            HR_Bonus_and_LeaveSalary = 14018,
            HR_Bonus = 14019,
            HR_LeaveSalary = 14020,
            HR_Gratuity = 14021,
            Auto_Fi_Acc_DocumentType = 358,
            Auto_fi_aa_disposaltype = 333,
            Auto_fi_aa_retirementtype = 201,
            Auto_fi_acc_report_bankcash = 352,
            Auto_fi_acc_BankChequeStatus = 348,
            //for hr rtp
            RPT_HR_Position = 7985,
            RPT_HR_PayScale = 7988,
            RPT_HR_EmployeeStatement = 7983,
            RPT_HR_Reports = 7984,
            RPT_HR_Job = 7986,
            RPT_HR_Grade = 7987,
            RPT_HR_EmployeeSalaryInformation = 7990,
            RPT_HR_EmployeeProfile = 7030,
            RPT_HR_EmployeePaySlip = 7995,
            RPT_HR_EmployeeLeaveStatement = 7993,
            RPT_HR_EmployeeIncrement = 7991,
            RPT_HR_EmployeeEarning = 7998,
            RPT_HR_EmployeeDeduction = 7997,
            RPT_HR_EmployeeAttendance = 7996,
            RPT_HR_Employee = 7989,
            RPT_HR_DocumentExpiry = 7992,
            RPT_HR_TPrint_Slip = 8000,
            RPT_HR_Cost_Center_Statement = 10000,
            Auto_hr_attendancetype = 235,
            Auto_HR_TimeInTimeOut = 368,
            Auto_HR_MHoliday = 395,
            Auto_HR_SalaryBasedOn = 396,
            Auto_fi_aa_searchlevel = 332,
            Auto_common_summarydetail = 337,//323
            Auto_fi_aa_depreciation_method = 336,//44
            Auto_fi_aa_depreciation_basis = 335,//42
            FI_AA_MAssetInformatinDetail = 3004,
            Auto_fi_aa_assetstatus = 334,
            // New rpt Gokul
            RPT_HR_EmployeeAssignment = 10001,
            FI_MCompany = 10002,
            LO_MOrganizationUnit = 10003,

            Auto_common_refdoctype = 9999,//only use in db
            //Neha
            PP_MProduct_Design = 9998, //only use in db
            PP_MDesignProduct = 9997,//only use in db   


            Rm_acc_TCustomerCreditNote_HSN = 12228,

            Rm_acc_TCustomerCreditNote_HSN_For_APPROVAL = 12229,
            pg_rm_acc_TCustomeCreditNote_InvoiceCharges = 12239,
            pg_fi_acc_MCreditNoteCategory = 12240,
            pg_pp_GSTReturns_report = 12241 ,
            Medit_Dashboard = 12242 ,
            Pending_Queries_Report = 12243//LAst Add by rupesh
            #endregion
        }

        public enum Enum_Auto_Common_CalendarType : int
        {
            Attendance = 1,
            Finance = 2,
            Leave = 3,
            Payroll = 4,
            Sales = 5,
        }

        public enum Enum_Auto_sd_customerrefdoctype : byte
        {
            Customer_Purchase_Order = 1,
            Customer_Advance = 2,
            Customer_Release_Note = 3,
        }

        public enum Enum_Auto_RM_ACC_CreditDocumentType : byte
        {
            Sale_Order = 1,
            Order_Based_Invoice = 2,
            Direct_Invoice = 3,
            CashSale = 4,
            PackSlip = 5,
        }

        //sudhir
        public enum Auto_SD_CommissionType : byte
        {
            Real_Estate = 1,
            Trading = 2,
        }

        public enum Auto_MM_CommissionDependancy : byte
        {
            Commission_On_Profit = 1,
            Commission_On_Net_Value = 2,
            Commission_On_Cost = 3,
            Commission_On_Sale = 4,
        }

        public enum Enum_Auto_hr_calculatortype
        {
            Salary_Structure_Lumpsum = 1,
            Every_Month = 2,
            Lumpsum = 3,
            Dependable = 4,
            Salary_Head = 5,
        }

        public enum Enum_Auto_hr_calculatorbasis
        {
            Pay_Days = 1,
            Present_Days = 2,
            Independent = 3,
        }
        public enum Enum_Auto_HR_RuleFor : byte
        {
            LoanAndAdvance = 1,
            LeaveMaintenances = 2,
            Reimbursment = 3,
            Arrears = 4,
            Allowances = 5,
            Increaments = 6,
        }

        public enum Enum_Auto_softwaresubcomponent_scope : byte
        {
            Organization_Level = 1,
            Company_Level = 2,
            Organization_Unit_Level = 3,
            OU_Financial_Year_Level = 4,
            Company_Financial_Year_Level = 5,
            Purchasing_Organization_Financial_Year_Level = 8,
        }
        public enum Enum_Auto_Reporttype : byte
        {
            General = 1,
            Detail = 2,
            Old = 3,
            New = 4
        }
        public enum Enum_Auto_common_onetimeregular
        {
            Regular = 1,
            One_Time = 2,
        }

        public enum Enum_Auto_common_EmployeeCategory : byte
        {
            Employee = 1,
            Director = 2,
            Professional = 3
        }

        public enum Enum_SMS_Event_ID : int
        {
            JobEntry = 1,
            JobEntry_Review = 2,
            JobEntry_VirtualsetupVS = 3,
            JobEntry_Virtualsetup_ZAWC = 4,
            JobEntry_Fabrication = 5,
            JobEntry_Review_Modify = 6,
            JobEntry_Virtualsetup_VS_Modify = 7,
            JobEntry_Virtualsetup_ZAWC_Modify = 8,
            JobEntry_Fabrication_Modify = 9,
            AdminUser = 10,
        }

        public enum Enum_Auto_PP_SalesTargetType : byte
        {
            SalePerson = 1,
            DigitalDentist = 2,
            SaleZone = 3
        }
        public enum Enum_Auto_FI_accountdefinationusagetype : byte // by ajit
        {
            Capitalization_Asset = 1,
            Cumulative_Depriciation = 2,
            Depriciation = 3,
            Indicates_Activity_Price_Variance = 4,
            Indicates_Activity_Usage_Variance = 5,
            Indicates_Bad_debts = 6,
            Indicates_Charges_Collected = 7,
            Indicates_Customer_Discount = 8,
            Indicates_Customer_Penalty = 9,
            Indicates_Dunning = 10,
            Indicates_Exchange_Rate_Variance = 11,
            Indicates_Invoice_Rate_Variance = 12,
            Indicates_Item_Revaluation_Account = 13,
            Indicates_Material_Price_Variance = 14,
            Indicates_Material_Request_Inventory_Issue = 15,
            Indicates_Material_Usage_Variancev = 16,
            Indicates_Other_Variance = 17,
            Indicates_Provision_for_Bad_Debts = 18,
            Indicates_Provision_for_Bad_Debts_Write_Back = 19,
            Indicates_Standard_Cost_Revaluation = 20,
            Indicates_Stock_Adjust = 21,
            Indicates_Stock_Receiptv = 22,
            Indicates_Supplier_Issue = 23,
            Indicates_Supplier_Discount = 24,
            Indicates_Supplier_Penalty = 25,
            Indicates_Total_Variance = 26,
            Indicates_Unplanned_Issue = 27,
            Indicates_Unplanned_Receipt = 28,
            Indicates_Unplanned_Return_MRvbased = 29,
            Indicates_Unplanned_Return_Supplier_based = 30,

            COGS_Account = 31,
            COGS_Account_Cash = 97,
            COGS_Account_Credit = 85,
            Fixed_Asset_Account = 100,

            Material_Lost_In_Transit = 32,
            Purchase_Price_Variance_Account = 33,
            Sales_Account_Credit = 88, //before it was 34
            Sales_Return_Credit = 89,//before it was 35
            Stock_Adjustment_Account = 90,//before it was 36
            Stock_Account = 91,//37,
            Subcontract_Expense_Account = 92,//before it was 38,
            Subcontract_WIP_Account = 93,//before it was 39,
            WIP_Account = 94,//before it was 40,
            Customer_Deposit_Account = 43,
            Customer_Prepayment_Account = 44,
            Customer_Receivable_Account = 45,
            Loan = 46,
            Advance = 47,
            Purchase = 48,
            Sales = 49,
            Supplier_Deposit_Account = 50,
            Supplier_Payable_Account = 51, //before it was 42
            Supplier_Prepayment_Account = 52,
            Bank_charge = 53,
            Bank = 54,
            Cash = 55,
            Sales_Commission_Account_Debit = 56,
            Indicates_GR_IR_Account = 57,
            Profit_On_Asset_Sale_Account = 58,
            Loss_On_Asset_Sale_Account = 59,
            Loss_On_Abandonment_Of_Asset_Account = 60,
            Purchase_Type_Fixed_Asset_Account = 61,
            Revenue_Type_Account = 62,
            Purchase_Type_Account = 63,
            Pending_Stock_Issue = 64,
            Pending_Stock_Receipt = 65,
            Indicates_Negative_Inventory_Variance = 66,
            Rent_Received = 67,
            Advance_Received = 68,
            Agencey_Commission = 69,
            Security_Deposite = 70,
            Rent_Refund = 71,
            Salesman_Commission = 72,
            TCD_Purchase_Debit = 73,
            Sales_Person_Penalty = 74,
            Sales_Person_Penalty_Credit = 75,
            Sales_Person_Penalty_Debit = 76,
            TCD_Purchase_Credit = 77,
            Discount_Received = 78,
            Discount_Allowed = 79,
            commission_sale = 80,
            commission_salereturn = 81,

            Sales_Account_Cash = 83,
            Sales_Return_Cash = 84,

            // Professional_Fees_Contractual = 101,
            Professional_Fees_Receivable = 101,
            //  Professional_Fees_TDS_Payable = 103,
            //  Directors_Remuneration_Payable = 104,
            Directors_Remuneration_Receivable = 102
            //salestype_softwaresubcomponent_ou = 85,
            //COGS_Account_Credit = 31,
            //Material_Lost_InvTransit = 32,
            //Purchase_Price_Variance_Account = 33,
            //Sales_Account_Credit = 34,
            //Sales_Return_Credit = 35,
            //Stock_Adjustment_Account = 36,
            //Stock_Account = 91,//37,
            //Subcontract_Expense_Account = 38,
            //Subcontract_WIP_Account = 39,
            //WIP_Account = 40,
            //Supplier_Payable_Account = 42,
            //Customer_Receivable_Account = 45,
            //Loan = 46,
            //Advance = 47,
            //Purchase = 48,
            //Sales = 49,
            //Supplier_Deposit_Account = 50,
            //Supplier_Payable_Account = 51,
            //Supplier_Prepayment_Account = 52,
            //Bank_charge = 53,
            //Bank = 54,
            //Cash = 55,
            //Sales_Commission_Account_Debit = 56,
            //Indicates_GR_IR_Account = 57,
            //Profit_On_Asset_Sale_Account = 58,
            //Loss_On_Asset_Sale_Account = 59,
            //Loss_On_Abandonment_Of_Asset_Account = 60,
            //Purchase_Type_Fixed_Asset_Account = 61,
            //Revenue_Type_Account = 62,
            //Purchase_Type_Account = 63,
            //Pending_Stock_Issue = 64,
            //Material_Lost_In_Transit = 65,
            //Pending_Stock_Receipt = 66,//DB Entry Required



        }

        public enum Enum_Auto_Common_MaterialType : byte // by ajit
        {
            Lab_Material = 1,
            Customer_Material = 2,
        }

        public enum Enum_Auto_PP_JobMovementType : byte // by ajit
        {
            In = 1,
            Out = 2,
        }
        public enum Enum_DepartmentTypeID : byte
        {
            Production = 1,
            Payroll = 2,
            Both = 3
        }
        public enum Enum_LocationTypeID : byte
        {
            Production = 1,
            Payroll = 2,
            Both = 3
        }
        public enum Enum_SituationID : byte
        {
            None = 0,
            One = 1,
            Two = 2,
            Three = 3,
            Four = 4,
            Five = 5,
            Six = 6,
            Seven = 7,
            Eight = 8,
            Nine = 9,
            Ten = 10,//FOR REVERSAL ONLY 
            Eleven = 11,
            Twelve = 12,
            Thirteen = 13,
            Forteen = 14,
            Fifteen = 15,
            Sixteen = 16,
            Seventeen = 17,//FOR  PROCESSED REVERSAL ONLY 
            Eighteen = 18,
            Nineteen = 19,
            Twenty = 20,
            TwentyOne = 21,
            TwentyTwo = 22,
            TwentyThree = 23,
            TwentyFour = 24, // For Stock Transfer
            TwentyFive = 25, // Allow Asset on Direct Sale
            I18nParent_Description = 26, // as per new changes from function to situationid
            TwentySeven = 27, // for generate kit barcode validation
            TwentyEight = 28,
            TwentyNine = 29,
            Thirty = 30,
            ThirtyOne = 31,
            ThirtyTwo = 32,

        }

        public enum Enum_Auto_mm_item_source : byte
        {
            Manufactured = 1,
            MFDSubcontract = 2,
            MFDSubContractPUR = 3,
            PURMFD = 4,
            PURSUBCont = 5,
            Purched = 6,
            StockTransfer = 7,
            Subcontract = 8,
        }

        public enum Enum_Auto_sm_tasktype
        {
            Regular = 1,
            Adhoc = 2,
        }

        public enum Enum_Auto_mm_Itemtype : byte
        {
            Regular = 1,
            ADHOC = 2,
        }
        public enum Enum_Auto_fi_acc_postingaccounttype : byte
        {
            COGS_Suspense = 1,
            Consignment_Stock_In_Transit = 2,
            Fixed_Asset_Suspense = 3,
            Freight_Control = 4,
            Gain_On_Sale_Of_Asset = 5,
            Inter_Customer_Transfer = 6,
            Inter_Supplier_Transfer = 7,
            Item_Variance = 8,
            Loss_On_Sale_Of_Asset = 9,
            Purchase_Stock_In_Transit = 10,
            Purchase_Suspense = 11,
            Residual_Write_Off = 12,
            Retained_Earnings = 13,
            Rounding_Off = 14,
            Sale_Stock_In_Transit = 15,
            Scrap = 16,
            Stock_Suspense = 17,
            Stock_Transfer_Stock_In_Transit = 18,
            Supplier_Suspense = 19,
            Trading_Stock = 20,
            WIP_Adjustment = 21,
            Company_Payable_Due_To_Transfer_Of_Asset = 22,
            Company_Receivable_Due_To_Transfer_Of_Asset = 23,
            Fraction_Adjustment = 24,
            Unplanned_Issue = 25,
            Unplanned_Receipt = 26,
            Salary_Or_Earning_Payable_Suspense = 27,
            Penalty_Or_Deduction_Receivable_Suspense = 28,
            Customer_Suspense = 29,
            Present_Year_Loss_Income = 30,
            Present_Year_Profit_Liabilites = 31,
            Owners_Equity = 32,
            Present_Year_Loss_Liabilities = 33,
            Present_Year_Profit_Expenditure = 34,
            Exchange_Rate_Difference_Suspense = 35,
            Inventory_Rate_Variance_Suspense = 36,

        }

        public enum Enum_TypeOfLeaveID : byte
        {
            Casual = 2,
            Ganapati = 3,
            Maternity = 5,
            May = 4,
            Medical = 9,
            Native = 7,
            Paternity = 6,
            Personal = 8,
            Sick = 1
        }

        #region Get_Screen_Initial_Information

        public DataSet Get_Screen_Initial_Information
            (
                System.Web.SessionState.HttpSessionState Session,
                short varSoftwareSubCompnentID,
                byte varLoginLanguageID,
                int varLoginUserID,
                byte varRoleTypeID
            )
        {
            DataSet returnDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_screen_initial_information";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubCompnentID);//Admin_Common_Constant_Function.fn_Auto_moduletype_admin_Role);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", varLoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RoleTypeID", varRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RoleID", objLogin_Information.LoginRoleID);

                SQL_MyDataAdapter.Fill(returnDataSet);
            }
            catch (Exception ex)
            {
                returnDataSet = null;
                throw ex;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
                SQL_MyDataAdapter = null;
            }
            return (returnDataSet);
        }


        public DataSet Get_Labguru_Updates_Detail
           (int varLoginUserID,
               int varRoleID,
            string varLoginuser)
        {
            DataSet returnDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            try
            {
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_LabguruRelease";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", varLoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleID", varRoleID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUser", varLoginuser);

                SQL_MyDataAdapter.Fill(returnDataSet);
            }
            catch (Exception ex)
            {
                returnDataSet = null;
                throw ex;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
                SQL_MyDataAdapter = null;
            }
            return (returnDataSet);
        }

        public int update_Labguru_Release_Flag
            (int varLoginUserID,
               int varRoleID,
             string varLoginuser)
        {
            int returnval = 0;
            SqlCommand SQL_MyCommand;
            SQL_MyCommand = new SqlCommand();
            try
            {


                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_update_LabguruRelease";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@LoginUserID", varLoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginRoleID", varRoleID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginUser", varLoginuser);

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyCommand.ExecuteNonQuery();
                SQL_MyCommand.Transaction.Commit();
            }
            catch (SqlException ex)
            {
                returnval = ex.Number;
            }
            catch
            {
                returnval = -1;
            }
            finally
            {
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
            }
            return returnval;
        }
        #endregion

        #region Select_Application_Initial_Information
        public DataSet Select_Application_Initial_Information
            (byte varLoginLanguageID)
        {
            DataSet SQL_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            SQL_MyDataAdapter.SelectCommand = new SqlCommand();
            SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_Application_Initial_Information";
            SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(Login_Information.varConnectionString);
            if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
            {
                SQL_MyDataAdapter.SelectCommand.Connection.Open();
            }
            SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
            SQL_MyDataAdapter.Fill(SQL_MyDataSet);
            SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
            return (SQL_MyDataSet);
        }
        #endregion


        public bool Common_Check_Referenceexist
                 (
                  short varSoftwaresubcomponentID,
                  int varModuleID,
                  int varModuleReferenceID,
                  byte varSituationID
                 )
        {

            bool varRetValue = false;
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }


                SQL_MyCommand.CommandText = "select [dbo].[fn_check_referenceexist] (" + varSoftwaresubcomponentID + "," + varModuleID + "," + varModuleReferenceID + "," + varSituationID + ")";

                varRetValue = Convert.ToBoolean(SQL_MyCommand.ExecuteScalar());
            }
            catch (Exception)
            {
                varRetValue = false;
            }
            finally
            {
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
            }
            return varRetValue;

        }


        public string Common_Check_Referenceexist_Delete
                (
                 short varSoftwaresubcomponentID,
                 int varModuleID,
                 int varModuleReferenceID,
                 byte varSituationID
                )
        {

            string varRetValue = "";
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }


                SQL_MyCommand.CommandText = "select [dbo].[fn_check_referenceexist_New] (" + varSoftwaresubcomponentID + "," + varModuleID + "," + varModuleReferenceID + "," + varSituationID + ")";

                varRetValue = Convert.ToString(SQL_MyCommand.ExecuteScalar());
            }
            catch (Exception)
            {
                varRetValue = "";
            }
            finally
            {
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
            }
            return varRetValue;

        }

        public string Common_Check_Referenceexist_Delete_ThirdPartyLab
                (int ThirdPartyID
                )
        {

            string varRetValue = "";
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }


                SQL_MyCommand.CommandText = "select [dbo].[fn_Check_ThirdPartyLabExists] (" + ThirdPartyID + ")";

                varRetValue = Convert.ToString(SQL_MyCommand.ExecuteScalar());
            }
            catch (Exception)
            {
                varRetValue = "";
            }
            finally
            {
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
            }
            return varRetValue;

        }
        public bool Common_Check_coupon_exist
                 (
                  int varJobEntryID,
                  int vaJobEntryReferenceID,
                  int varProductID,
                  int varSituationID
                 )
        {

            bool varRetValue = false;
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }


                SQL_MyCommand.CommandText = "select [dbo].[fn_check_coupon_exist] (" + varJobEntryID + "," + vaJobEntryReferenceID + "," + varProductID + "," + varSituationID + ")";

                varRetValue = Convert.ToBoolean(SQL_MyCommand.ExecuteScalar());
            }
            catch (Exception)
            {
                varRetValue = false;
            }
            finally
            {
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
            }
            return varRetValue;

        }
        public bool Common_Check_Process_repeat
                (

                 int varDepartmentID,
                 int varSequence
                )
        {

            bool varRetValue = false;
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }


                SQL_MyCommand.CommandText = "select [dbo].[fn_repeat_Process] (" + varDepartmentID + "," + varSequence + ")";

                varRetValue = Convert.ToBoolean(SQL_MyCommand.ExecuteScalar());
            }
            catch (Exception)
            {
                varRetValue = false;
            }
            finally
            {
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
            }
            return varRetValue;

        }




        public bool Check_repeat_Depatrment_SequenceNumber
           (
            int varSequenceNumber
           )
        {

            bool varRetValue = false;
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }


                SQL_MyCommand.CommandText = "select [dbo].[fn_repeat_Depatrment_SequenceNumber] (" + varSequenceNumber + ")";

                varRetValue = Convert.ToBoolean(SQL_MyCommand.ExecuteScalar());
            }
            catch (Exception)
            {
                varRetValue = false;
            }
            finally
            {
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
            }
            return varRetValue;

        }




        public enum Enum_GridType : byte
        {
            EditDelete = 1,
            Select = 2,
        }
        public enum Enum_Auto_sd_pricelist_type : byte
        {
            Sales = 2,
            Purchase = 1,
        }

        public enum Enum_Auto_MM_StockStatus : byte
        {
            Accepted = 1,
            Rejected = 2,
            Allocated = 3,
        }

        public enum Enum_StockTpe : byte
        {
            Valueated_Stock = 1,
            Non_Valueated_Stock = 2,
            Companys_Owned_Special_Stock = 3,
            Externally_Owned_Special_Stock = 4,
        }


        public enum Enum_StockSubType : byte
        {
            Quality_Inspection_Stock = 1,
            Blocked_Stock = 2,
            Unrestricted_Stock = 3,
            GR_Blocked_Stock = 4,
            Consignment_Stock = 5,
            Stock_Of_Material_Provided_to_Supplier = 6,
            Consignment_Stock_At_Customer = 7,
            Returnable_Packaging_stock_At_Customer = 8,
            Supplier_consignment = 9,
            Returnable_Transport_Packaging = 10,
            Sales_order_Stock = 11,
            Project_Stock = 12,
        }

        public enum Enum_Auto_sd_adjustmenttype : byte
        {
            Credit_Note = 1,
            Replacement = 2,

        }

        public enum Enum_Auto_sd_replacementmode : byte
        {
            No_Replacement = 1,
            Packslip = 2,
            Credit_Note = 3,

        }
        public enum Enum_Auto_sd_replacementmodereturn : byte
        {
            No_Replacement = 1,
            DirectSale = 2,
            Credit_Note = 3,

        }
        public enum Enum_Auto_mm_purchaseorganizationtype : byte
        {
            Purchasing_At_Organization_Level = 1,
            Purchasing_At_Company_Level = 2,
            Purchasing_At_Orgnization_Unit_Level = 3,
            Referencing_Purchase_Organization = 4,
        }

        public enum Enum_Auto_MM_ReportType : byte
        {
            Detail = 1,
            Summary = 2,
            Interim = 3,
            Comparative = 4,
            Standard = 5,
            Statement = 6,
            Age = 7,
            Standard_Detail = 8,
            General = 9,
            Analysis = 10,
            Speed = 11,
            Regular = 12,
            OrganizationUnitWise = 13,
            Weight = 14,
            Sale_Invoice = 15,
            Graph = 16,
            Graph_Comparative = 17,
            Graph_Direct_Sale_Comparative = 18,
            Graph_Credit_Sale_Comparative = 19,
            Login_Company_Wise = 20,
            Chart_Of_Account_Wise = 21,
            Supplier_Specific = 22,
            Customer_Specific = 23,
            Sales_Return_Invoice = 24,
            Employee_Information = 25,
            Employee_Assignment = 26,
            Format1 = 27,
            Proforma_Invoice = 28,
            Commercial_Invoice = 29,
            Earning_Deduction = 30,
        }

        public enum Enum_Auto_mm_contracttype : byte
        {

            Units = 1,
            Units_And_Rate = 2,
            Rate = 3,
        }

        public enum Enum_Auto_mm_purchase_category : byte
        {

            General = 1,
            Dropship = 2,
        }
        public enum Enum_Auto_wm_Transactiontype : byte
        {
            Unplanned_Receipt = 1,
            Production_Receipt = 2,
            Sales_Issue = 4,
            Subcontract_Issue = 5,
            Inventory_Issue = 6,
            Production_Issue = 7,
            Service_Issue = 8,
            Unplanned_Issue = 9,
        }
        public enum Auto_Commom_ControlState : byte
        {
            Zero = 0,
            One = 1,
            Two = 2,
        }

        public enum Enum_PIStatus : byte
        {
            For_Adjustment = 1,
            Generated = 2,
            No_Adjustment = 3,
            Recount = 4,

        }

        public enum Auto_Common_movementtype : byte
        {
            Inward = 1,
            Outward = 2,
        }
        public enum Enum_Auto_mm_selectiontype : byte
        {
            Single = 1,
            Multiple = 2,
            All = 3,
        }
        public enum Enum_Auto_ItemMovementtype : byte
        {
            All = 0,
            Inward = 1,
            Outward = 2,
        }

        public void tt(ref int a)
        {

        }

        public enum Enum_Auto_SD_Penaltytype : byte
        {
            Company = 1,
            Sales_Person = 2,
            Organization_Unit = 3,
        }

        public enum Enum_HR_MSalaryHead_Max_Value : int
        {
            ExcessPaidShortfallPaidTravellingAllowance = 500,
            DeductionAdjustment = 200,
            EarningAdjustment = 100,
            MaharashtraLabourWelfareFund = 50,
            SocietyContribution = 60,
            SocietyLoan = 48,
            ContributiontoLDEWS = 43,
            StaffMediclaimPremiumTravellingAllowance = 90,
        }

        // add by rupesh 
        public enum Enum_OU : int
        {
            Godown = 1,
            MiraRoad = 7,
            LMC = 14,
            Trading = 15,
            Glaze = 16,
            Solitaire = 19,
            Chairside = 20,
            Vedia_Solutions = 27,
            Kandivali = 3,
            Glaze_USA = 12,
            Bizdent = 35
        }





        public static DataTable Get_InvoiceTCDDetailsOFPurchaseOrSaleType
        (
           DataTable dt,
           DataRow My_DataRow
        )
        {

            const string pconst_grdInvoiceTCD_Edit = "Edit";
            const string pconst_grdInvoiceTCD_Delete = "Delete";
            const string pconst_grdInvoiceTCD_TCDID = "TCDID";
            const string pconst_grdInvoiceTCD_GroupTCDID = "GroupTCDID";
            const string pconst_grdInvoiceTCD_TCDCode = "TCDCode";
            const string pconst_grdInvoiceTCD_TCD = "TCD";
            const string pconst_grdInvoiceTCD_TCDType = "TCDType";
            const string pconst_grdInvoiceTCD_HasEffectOnNetRate = "HasEffectOnNetRate";
            const string pconst_grdInvoiceTCD_Percentage = "Percentage";
            const string pconst_grdInvoiceTCD_Amount = "Amount";
            const string pconst_grdInvoiceTCD_SupplierID = "SupplierID";
            const string pconst_grdInvoiceTCD_SupplierCode = "SupplierCode";
            const string pconst_grdInvoiceTCD_Supplier = "Supplier";
            const string pconst_grdInvoiceTCD_GeneralLedgerAccountID = "GeneralLedgerAccountID";
            const string pconst_grdInvoiceTCD_GeneralLedgerAccountCode = "GeneralLedgerAccountCode";
            const string pconst_grdInvoiceTCD_GeneralLedgerAccount = "GeneralLedgerAccount";
            const string pconst_grdInvoiceTCD_CommonGroupTCDDetailID = "CommonGroupTCDDetailID";
            const string pconst_grdInvoiceTCD_ModuleSoftwareSubComponentID = "ModuleSoftwareSubComponentID";
            const string pconst_grdInvoiceTCD_ModuleID = "ModuleID";
            const string pconst_grdInvoiceTCD_ModuleReferenceID = "ModuleReferenceID";
            const string pconst_grdInvoiceTCD_Fixed = "Fixed";
            const string pconst_grdInvoiceTCD_TCDTypeID = "TCDTypeID";
            const string pconst_grdInvoiceTCD_TCDBasisID = "TCDBasisID";
            const string pconst_grdInvoiceTCD_TCDLevelID = "TCDLevelID";
            const string pconst_grdInvoiceTCD_SerialNo = "SerialNo";
            const string pconst_grdInvoiceTCD_Remark = "Remark";
            const string pconst_grdInvoiceTCD_TCDAppliedOnID = "TCDAppliedOnID";
            const string pconst_grdInvoiceTCD_TCDAccountRuleID = "TCDAccountRuleID";
            const string pconst_grdInvoiceTCD_RoundTypeID = "RoundTypeID";
            const string pconst_grdInvoiceTCD_SupplierIsMandatory = "SupplierIsMandatory";
            const string pconst_grdInvoiceTCD_Value = "Value";
            const string pconst_grdInvoiceTCD_SlabBased = "SlabBased";
            try
            {
                dt.Rows[0][pconst_grdInvoiceTCD_CommonGroupTCDDetailID] = 0;
                dt.Rows[0][pconst_grdInvoiceTCD_GroupTCDID] = 0;

                dt.Rows[0][pconst_grdInvoiceTCD_Edit] = "False";
                dt.Rows[0][pconst_grdInvoiceTCD_Delete] = "False";
                dt.Rows[0][pconst_grdInvoiceTCD_TCDID] = My_DataRow["ID"].ToString();
                dt.Rows[0][pconst_grdInvoiceTCD_TCDCode] = My_DataRow["Code"].ToString();
                dt.Rows[0][pconst_grdInvoiceTCD_TCD] = My_DataRow["Description"].ToString();
                dt.Rows[0][pconst_grdInvoiceTCD_TCDType] = My_DataRow["TCDType"].ToString();
                if (My_DataRow["Basis"].ToString() == "Percentage")
                {
                    dt.Rows[0][pconst_grdInvoiceTCD_Percentage] = My_DataRow["Value"].ToString();
                    dt.Rows[0][pconst_grdInvoiceTCD_Amount] = "0.00";
                }
                else
                {
                    dt.Rows[0][pconst_grdInvoiceTCD_Percentage] = "0.00";
                    dt.Rows[0][pconst_grdInvoiceTCD_Amount] = My_DataRow["Value"].ToString();
                }

                dt.Rows[0][pconst_grdInvoiceTCD_SupplierID] = "0";
                dt.Rows[0][pconst_grdInvoiceTCD_SupplierCode] = "";
                dt.Rows[0][pconst_grdInvoiceTCD_Supplier] = "";
                dt.Rows[0][pconst_grdInvoiceTCD_GeneralLedgerAccountID] = "0";
                dt.Rows[0][pconst_grdInvoiceTCD_GeneralLedgerAccountCode] = "";
                dt.Rows[0][pconst_grdInvoiceTCD_GeneralLedgerAccount] = "";
                dt.Rows[0][pconst_grdInvoiceTCD_ModuleSoftwareSubComponentID] = "0";
                dt.Rows[0][pconst_grdInvoiceTCD_ModuleID] = "0";
                dt.Rows[0][pconst_grdInvoiceTCD_ModuleReferenceID] = "0";
                dt.Rows[0][pconst_grdInvoiceTCD_Fixed] = My_DataRow["Fixed"].ToString();
                dt.Rows[0][pconst_grdInvoiceTCD_TCDTypeID] = My_DataRow["TCDTypeID"].ToString();
                dt.Rows[0][pconst_grdInvoiceTCD_TCDBasisID] = My_DataRow["TCDBasisID"].ToString();
                dt.Rows[0][pconst_grdInvoiceTCD_TCDLevelID] = "0";
                dt.Rows[0][pconst_grdInvoiceTCD_SerialNo] = "0";
                dt.Rows[0][pconst_grdInvoiceTCD_Remark] = "";
                dt.Rows[0][pconst_grdInvoiceTCD_TCDAppliedOnID] = My_DataRow["TCDAppliedOnID"].ToString();
                dt.Rows[0][pconst_grdInvoiceTCD_TCDAccountRuleID] = My_DataRow["TCDAccountRuleID"].ToString();
                dt.Rows[0][pconst_grdInvoiceTCD_Value] = My_DataRow["Value"].ToString();
                dt.Rows[0][pconst_grdInvoiceTCD_RoundTypeID] = My_DataRow["RoundTypeID"].ToString();
                dt.Rows[0][pconst_grdInvoiceTCD_SupplierIsMandatory] = "False";
                dt.Rows[0][pconst_grdInvoiceTCD_SlabBased] = My_DataRow["SlabBased"].ToString();
                dt.Rows[0][pconst_grdInvoiceTCD_HasEffectOnNetRate] = Convert.ToBoolean(My_DataRow["HasEffectOnNetRate"]);

            }
            catch (Exception ex)
            {
                dt = null;
                throw ex;
            }

            return (dt);
        }

        //thirdparty

        #region calculateDistance
        //add by rupesh

        //:::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::
        //:::                                                                         :::
        //:::  This routine calculates the distance between two points (given the     :::
        //:::  latitude/longitude of those points). It is being used to calculate     :::
        //:::  the distance between two locations using GeoDataSource(TM) products    :::
        //:::                                                                         :::
        //:::  Definitions:                                                           :::
        //:::    South latitudes are negative, east longitudes are positive           :::
        //:::                                                                         :::
        //:::  Passed to function:                                                    :::
        //:::    lat1, lon1 = Latitude and Longitude of point 1 (in decimal degrees)  :::
        //:::    lat2, lon2 = Latitude and Longitude of point 2 (in decimal degrees)  :::
        //:::    unit = the unit you desire for results                               :::
        //:::           where: 'M' is statute miles (default)                         :::
        //:::                  'K' is kilometers                                      :::
        //:::                  'N' is nautical miles                                  :::
        //:::                                                                         :::
        //:::  Worldwide cities and other features databases with latitude longitude  :::
        //:::  are available at https://www.geodatasource.com                         :::
        //:::                                                                         :::
        //:::  For enquiries, please contact sales@geodatasource.com                  :::
        //:::                                                                         :::
        //:::  Official Web site: https://www.geodatasource.com                       :::
        //:::                                                                         :::
        //:::           GeoDataSource.com (C) All Rights Reserved 2018                :::
        //:::                                                                         :::
        //:::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::

        public static double Distance(double lat1, double lon1, double lat2, double lon2, char unit)
        {
            if ((lat1 == lat2) && (lon1 == lon2))
            {
                return 0;
            }
            else
            {
                double theta = lon1 - lon2;
                double dist = Math.Sin(deg2rad(lat1)) * Math.Sin(deg2rad(lat2)) + Math.Cos(deg2rad(lat1)) * Math.Cos(deg2rad(lat2)) * Math.Cos(deg2rad(theta));
                dist = Math.Acos(dist);
                dist = rad2deg(dist);
                dist = dist * 60 * 1.1515;
                if (unit == 'K')
                {
                    dist = dist * 1.609344;
                }
                else if (unit == 'N')
                {
                    dist = dist * 0.8684;
                }
                return (dist);
            }
        }

        //:::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::
        //::  This function converts decimal degrees to radians             :::
        //:::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::
        private static double deg2rad(double deg)
        {
            return (deg * Math.PI / 180.0);
        }

        //:::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::
        //::  This function converts radians to decimal degrees             :::
        //:::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::
        private static double rad2deg(double rad)
        {
            return (rad / Math.PI * 180.0);
        }
        #endregion

    }
    public static class Helper
    {
        /// <summary>
        /// Converts a DataTable to a list with generic objects
        /// </summary>
        /// <typeparam name="T">Generic object</typeparam>
        /// <param name="table">DataTable</param>
        /// <returns>List with generic objects</returns>
        public static List<T> DataTableToList<T>(this DataTable table) where T : class, new()
        {
            try
            {
                List<T> list = new List<T>();

                foreach (var row in table.AsEnumerable())
                {
                    T obj = new T();

                    foreach (var prop in obj.GetType().GetProperties())
                    {
                        try
                        {
                            PropertyInfo propertyInfo = obj.GetType().GetProperty(prop.Name);
                            if (propertyInfo != null)
                            {
                                Type t = Nullable.GetUnderlyingType(propertyInfo.PropertyType) ?? propertyInfo.PropertyType;
                                if (Convert.ToString(row[prop.Name]) == "")
                                {
                                    if (t.Name == "Int32")
                                    {
                                        row[prop.Name] = 0;
                                    }
                                    else if (t.Name == "Boolean")
                                    {
                                        row[prop.Name] = false;
                                    }
                                    //else if (t.Name == "DateTime")
                                    //{
                                    //    row[prop.Name] = DateTime.MinValue;
                                    //}
                                }
                                propertyInfo.SetValue(obj, Convert.ChangeType(row[prop.Name], propertyInfo.PropertyType), null);

                            }
                            //System.Reflection.PropertyInfo propertyInfo = obj.GetType().GetProperty(prop.Name);
                            //propertyInfo.SetValue(obj, Convert.ChangeType(row[prop.Name], propertyInfo.PropertyType), null);
                        }
                        catch
                        {
                            continue;
                        }
                    }

                    list.Add(obj);
                }

                return list;
            }
            catch
            {
                return null;
            }
        }


        /// <summary>
        /// Converts a list to DataTable
        /// </summary>
        /// <typeparam name="TSource"></typeparam>
        /// <param name="data"></param>
        /// <returns></returns>
        public static DataTable ToDataTable<TSource>(this IList<TSource> data)
        {
            DataTable dataTable = new DataTable(typeof(TSource).Name);
            System.Reflection.PropertyInfo[] props = typeof(TSource).GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
            foreach (System.Reflection.PropertyInfo prop in props)
            {
                dataTable.Columns.Add(prop.Name, Nullable.GetUnderlyingType(prop.PropertyType) ??
                    prop.PropertyType);
            }

            foreach (TSource item in data)
            {
                var values = new object[props.Length];
                for (int i = 0; i < props.Length; i++)
                {
                    values[i] = props[i].GetValue(item, null);
                }
                dataTable.Rows.Add(values);
            }
            return dataTable;
        }


        /// <summary>
        /// This function returns the sorted dataset
        /// </summary>
        /// <param name="dsToSort"></param>
        /// <param name="sortExpression"></param>
        /// <param name="sortingType"></param>
        /// <returns></returns>
        public static DataSet TableSortView(DataSet dsToSort, string sortExpression, Telerik.Web.UI.GridSortOrder sortingType)
        {
            try
            {
                string orderByFormat = "";
                switch (sortingType)
                {
                    case Telerik.Web.UI.GridSortOrder.Ascending:
                        orderByFormat = "{0} ASC";
                        break;
                    case Telerik.Web.UI.GridSortOrder.Descending:
                        orderByFormat = "{0} DESC";
                        break;
                }

                orderByFormat = string.Format(orderByFormat, sortExpression);

                DataSet SortedDataSet = new DataSet();
                SortedDataSet = dsToSort;
                SortedDataSet.Tables[0].DefaultView.Sort = orderByFormat;

                DataTable dt = SortedDataSet.Tables[0].DefaultView.ToTable();
                SortedDataSet.Tables[0].Rows.Clear();
                foreach (DataRow row in dt.Rows)
                    SortedDataSet.Tables[0].Rows.Add(row.ItemArray);

                return SortedDataSet;
            }
            catch
            {
                return dsToSort;
            }

        }

        public static int CheckForMaxPreferences(this IList<BL_Common.PP_TJobEntry_OtherInfoDTO> ViewStateOtherInfo)
        {
            System.Reflection.PropertyInfo[] props = typeof(BL_Common.PP_TJobEntry_OtherInfoDTO).GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);

            int counter = 0;
            foreach (BL_Common.PP_TJobEntry_OtherInfoDTO item in ViewStateOtherInfo)
            {
                var values = new object[props.Length];
                for (int i = 0; i < props.Length; i++)
                {
                    if (props[i].GetValue(item, null).ToString() == "True")
                        counter++;
                }
            }
            return counter;
        }

        public static int CheckForPreferences(this IList<BL_Common.PP_TJobEntry_Preference1> ViewStateOtherInfo)
        {
            System.Reflection.PropertyInfo[] props = typeof(BL_Common.PP_TJobEntry_Preference1).GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);

            int counter = 0;
            foreach (BL_Common.PP_TJobEntry_Preference1 item in ViewStateOtherInfo)
            {
                var values = new object[props.Length];
                for (int i = 0; i < props.Length; i++)
                {
                    if (props[i].GetValue(item, null) != null)
                    {
                        if (props[i].GetValue(item, null).ToString() == "True")
                            counter++;
                    }
                }
            }
            return counter;
        }


       

    }



}
