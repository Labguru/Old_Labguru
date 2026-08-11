using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BL_HR
{
    public class HR
    {
        #region Property_Variable_Declaration

        private static HR_MAssignHeadToSalaryStructure varClsHR_MAssignHeadToSalaryStructure;
        private static HR_MAssignEmployeeToPurchasingGroup varClsHR_MAssignEmployeeToPurchasingGroup;
        private static HR_MDepartment varClsHR_MDepartment;
        private static HR_MEligibilityAndRecoveryRule varClsHR_MEligibilityAndRecoveryRule;
        private static HR_MEmployee varClsHR_MEmployee;
        private static HR_MPayScale varClsHR_MPayScale;
        private static HR_MGrade varClsHR_MGrade;
        private static HR_MPosition varClsHR_MPosition;
        private static HR_MHolidayList varClsHR_MHolidayList;
        private static HR_MHolidayList_New varClsHR_MHolidayList_New;
        private static HR_MHrInformation varClsHR_MHrInformation;
        private static HR_MLeaveConfiguration varClsHR_MLeaveConfiguration;
        private static HR_MLumpsumDefine varClsHR_MLumpsumDefine;
        private static HR_MLumpsumDefineSalaryStructurewise varClsHR_MLumpsumDefineSalaryStructurewise;
        private static HR_MLeaveRegister varClsHR_MLeaveRegister;
        private static HR_MProfessionalTaxGroup varClsHR_MProfessionalTaxGroup;
        private static HR_MSalaryHead varClsHR_MSalaryHead;
        private static HR_msalarystructure varClsHR_MSalaryStructure;
        private static HR_MSlab varClsHR_MSlab;
        private static HR_MAttendanceSetting varClsHR_MAttendanceSetting;
        private static HR_MDefineESIGroup varClsHR_MDefineESIGroup;
        private static HR_MDefineProvidendFundGroup varClsHR_MDefineProvidendFundGroup;
        private static HR_TLeaveApplication varClsHR_TLeaveApplication;
        private static HR_MEmployee_FAMI_SPDate varClsHR_MEmployee_FAMI_SPDate;
        private static HR_MEmployee_ID_Lang varClsHR_MEmployee_ID_Lang;
        private static HR_MEmployeeReplacement varClsHR_MEmployeeReplacement;
        private static hr_TEmployeeAdvance varClsHr_TEmployeeAdvance;

        private static HR_MIncentive_Template varClsHR_MIncentive_Template;
        private static HR_MEmployee_Qual_Exp_Training varClsHR_MEmployee_Qual_Exp_Training;
        private static HR_MJobResponsibility varClsHR_MJobResponsibility;
        private static HR_MEmployeeSeparation varClsHR_MEmployeeSeparation;
        private static HR_MJob varClsHR_MJob;
        private static HR_MDependentSalaryHead varClsHR_MDependentSalaryHead;
        private static HR_MPayScale_MScaleValue varClsHR_MPayScale_MScaleValue;
        private static HR_MEmployee_Assignment varClsHR_MEmployee_Assignment;
        private static HR_MShift varClsHR_MShift;
        private static HR_MSalaryHeadValue varClsHR_MSalaryHeadValue;//HR_MSalaryHeadValue
        private static HR_TEmployeeAttendance varClsHR_TEmployeeAttendance;
        private static HR_TEmployeeAttendance_Biometrics varClsHR_TEmployeeAttendance_Biometrics;
        private static HR_MLoanSetup varClsHR_MLoanSetup;
        private static HR_TEmployeeLoanApplication varClsHR_TEmployeeLoanApplication;
        private static HR_TEmployeeLoanAdvanceApplication_RequiredDocuments varClsHR_TEmployeeLoanAdvanceApplication_RequiredDocuments;
        private static HR_TEmployeeAdvanceApplication varClsHR_TEmployeeAdvanceApplication;
        private static HR_TOtherIncomeLoss varClsHR_TOtherIncomeLoss;
        private static hr_TEmployeeDeductionDetail varClshr_TEmployeeDeductionDetail;
        private static HR_TSetOpeningBalance varClsHR_TSetOpeningBalance;
        private static HR_MAdvanceSetup varClsHR_MAdvanceSetup;
        private static HR_TEmployeeHouseRent varClsHR_TEmployeeHouseRent;
        private static HR_TPreviousEmploymentIncome varClsHR_TPreviousEmploymentIncome;
        private static HR_MReimbursementSetup varClsHR_MReimbursementSetup;
        private static HR_MLeaveTypeSetup varClsHR_MLeaveTypeSetup;
        private static HR_MSupportingDocumentDetail varClsHR_MSupportingDocumentDetail;
        private static HR_MWorkLocation varClsHR_MWorkLocation;
        private static HR_MEmployeeSalesCommission_HierarchyConfirgation varClsHR_MEmployeeSalesCommission_HierarchyConfirgation;
        private static HR_MAssignHeadToSalaryStructure_New varClsHR_MAssignHeadToSalaryStructure_New;
        private static HR_MAirTicket varClsHR_MAirTicket;
        private static HR_MTimeTable varClsHR_MTimeTable;
        private static HR_MWorkPattern varClsHR_MWorkPattern;
        private static HR_MEmployeeShiftMapping varClsHR_MEmployeeShiftMapping;
        private static HR_MEmployeeIncrement varClsHR_MEmployeeIncrement;
        private static HR_MAssignSalaryStructureToEmployee varClsHR_MAssignSalaryStructureToEmployee;
        private static HR_MEmployeeWorkProfile varClsHR_MEmployeeWorkProfile;
        private static HR_MAssignWorkProfileToEmployee varClsHR_MAssignWorkProfileToEmployee;
        private static HR_TVacationSetup varClsHR_TVacation;
        private static HR_MEOSCalculationTemplate varClsHR_MEOSCalculationTemplate;
        private static HR_Edit_Attendance varClsHR_Edit_Attendance;
        private static hr_MLoanSetupNew varClsHR_MLoanSetupNew;//Srinivas
        private static HR_MSalaryHeadSetup varClsHR_MSalaryHeadSetup;//Srinivas
        private static HR_SalarySetup varClsHR_SalarySetup;
        private static HR_tTDS varClsHR_tTDS;//Srinivas
        private static HR_tIncentive varClsHR_tIncentive;
        private static HR_TOTForm varClsHR_TOTForm;
        private static HR_MEmployeeOUMapping varClsHR_MEmployeeOUMapping;
        private static HR_ProcessSalaryTransfer varClsHR_ProcessSalaryTransfer;
        private static HR_MAttendanceRule varClsHR_MAttendanceRule;
        private static HR_MEmployeeCostCenterMapping varClsHR_MEmployeeCSMapping;
        private static HR_TDS_ReceiptNumber varClsHR_TDS_ReceiptNumber;
        private static HR_TAbsentAdjustment varClsHR_TAbsentAdjustment;
        private static HR_TPointsAdjustment_WithOutProcess varClsHR_TPointsAdjustment_WithOutProcess;
        private static HR_TAllowanceApplicable varClsHR_HR_TAllowanceApplicable;


        #endregion

        #region Property_Declaration

        public static HR_TVacationSetup ClsHR_TVacation
        {
            get
            {
                return varClsHR_TVacation;
            }
        }
        public static HR_MAttendanceRule ClsHR_MAttendanceRule
        {
            get
            {
                return varClsHR_MAttendanceRule;
            }
        }
        public static HR_Edit_Attendance ClsHR_Edit_Attendance
        {
            get
            {
                return varClsHR_Edit_Attendance;
            }
        }

        public static HR_MEOSCalculationTemplate ClsHR_MEOSCalculationTemplate
        {
            get
            {
                return varClsHR_MEOSCalculationTemplate;
            }
        }

        public static HR_MAssignWorkProfileToEmployee ClsHR_MAssignWorkProfileToEmployee
        {
            get
            {
                return varClsHR_MAssignWorkProfileToEmployee;
            }
        }

        public static HR_MEmployeeWorkProfile ClsHR_MEmployeeWorkProfile
        {
            get
            {
                return varClsHR_MEmployeeWorkProfile;
            }
        }

        public static HR_MAssignHeadToSalaryStructure ClsHR_MAssignHeadToSalaryStructure
        {
            get
            {
                return varClsHR_MAssignHeadToSalaryStructure;
            }
        }

        public static HR_MAssignSalaryStructureToEmployee ClsHR_MAssignSalaryStructureToEmployee
        {
            get
            {
                return varClsHR_MAssignSalaryStructureToEmployee;
            }
        }

        public static HR_MSupportingDocumentDetail ClsHR_MSupportingDocumentDetail
        {
            get
            {
                return varClsHR_MSupportingDocumentDetail;
            }
        }

        public static HR_MLeaveTypeSetup ClsHR_MLeaveTypeSetup
        {
            get
            {
                return varClsHR_MLeaveTypeSetup;
            }
        }

        public static HR_MEmployee_FAMI_SPDate ClsHR_MEmployee_FAMI_SPDate
        {
            get
            {
                return varClsHR_MEmployee_FAMI_SPDate;
            }
        }
        public static HR_MAssignEmployeeToPurchasingGroup ClsHR_MAssignEmployeeToPurchasingGroup
        {
            get
            {
                return varClsHR_MAssignEmployeeToPurchasingGroup;
            }
        }

        public static HR_MDepartment ClsHR_MDepartment
        {
            get
            {
                return varClsHR_MDepartment;
            }
        }

        public static HR_MEligibilityAndRecoveryRule ClsHR_MEligibilityAndRecoveryRule
        {
            get
            {
                return varClsHR_MEligibilityAndRecoveryRule;
            }
        }

        public static HR_MEmployee ClsHR_MEmployee
        {
            get
            {
                return varClsHR_MEmployee;
            }
        }

        public static HR_MEmployee_ID_Lang ClsHR_MEmployee_ID_Lang
        {
            get
            {
                return varClsHR_MEmployee_ID_Lang;
            }
        }
        public static HR_MEmployeeReplacement ClsHR_MEmployeeReplacement
        {
            get
            {
                return varClsHR_MEmployeeReplacement;
            }
        }
        public static hr_TEmployeeAdvance ClsHr_TEmployeeAdvance
        {
            get
            {
                return varClsHr_TEmployeeAdvance;
            }
        }


        public static HR_MIncentive_Template ClsHR_MIncentive_Template
        {
            get
            {
                return varClsHR_MIncentive_Template;
            }
        }

        public static HR_MEmployee_Qual_Exp_Training ClsHR_MEmployee_Qual_Exp_Training
        {
            get
            {
                return varClsHR_MEmployee_Qual_Exp_Training;
            }
        }

        public static HR_MGrade ClsHR_MGrade
        {
            get
            {
                return varClsHR_MGrade;
            }
        }

        public static HR_MPayScale ClsHR_MPayScale
        {
            get
            {
                return varClsHR_MPayScale;
            }
        }

        public static HR_MPosition ClsHR_MPosition
        {
            get
            {
                return varClsHR_MPosition;
            }
        }

        public static HR_MHolidayList ClsHR_MHolidayList
        {
            get
            {
                return varClsHR_MHolidayList;
            }
        }

        public static HR_MHolidayList_New ClsHR_MHolidayList_New
        {
            get
            {
                return varClsHR_MHolidayList_New;
            }
        }

        public static HR_MHrInformation ClsHR_MHrInformation
        {
            get
            {
                return varClsHR_MHrInformation;
            }
        }

        public static HR_MLeaveConfiguration ClsHR_MLeaveConfiguration
        {
            get
            {
                return varClsHR_MLeaveConfiguration;
            }
        }

        public static HR_MLumpsumDefine ClsHR_MLumpsumDefine
        {
            get
            {
                return varClsHR_MLumpsumDefine;
            }
        }

        public static HR_MLumpsumDefineSalaryStructurewise ClsHR_MLumpsumDefineSalaryStructurewise
        {
            get
            {
                return varClsHR_MLumpsumDefineSalaryStructurewise;
            }
        }

        public static HR_MLeaveRegister ClsHR_MLeaveRegister
        {
            get
            {
                return varClsHR_MLeaveRegister;
            }
        }

        public static HR_MProfessionalTaxGroup ClsHR_MProfessionalTaxGroup
        {
            get
            {
                return varClsHR_MProfessionalTaxGroup;
            }
        }

        public static HR_TOTForm ClsHR_TOTForm
        {
            get
            {
                return varClsHR_TOTForm;
            }
        }

        public static HR_MSalaryHead ClsHR_MSalaryHead
        {
            get
            {
                return varClsHR_MSalaryHead;
            }
        }

        public static HR_msalarystructure ClsHR_MSalaryStructure
        {
            get
            {
                return varClsHR_MSalaryStructure;
            }
        }

        public static HR_MSlab ClsHR_MSlab
        {
            get
            {
                return varClsHR_MSlab;
            }
        }

        public static HR_MAttendanceSetting ClsHR_MAttendanceSetting
        {
            get
            {
                return varClsHR_MAttendanceSetting;
            }
        }

        public static HR_MDefineESIGroup ClsHR_MDefineESIGroup
        {
            get
            {
                return varClsHR_MDefineESIGroup;
            }
        }

        public static HR_MDefineProvidendFundGroup ClsHR_MDefineProvidendFundGroup
        {
            get
            {
                return varClsHR_MDefineProvidendFundGroup;
            }
        }

        public static HR_TLeaveApplication ClsHR_TLeaveApplication
        {
            get
            {
                return varClsHR_TLeaveApplication;
            }
        }
        public static HR_MJobResponsibility ClsHR_MJobResponsibility
        {
            get
            {
                return varClsHR_MJobResponsibility;
            }
        }
        public static HR_MEmployeeSeparation ClsHR_MEmployeeSeparation
        {
            get
            {
                return varClsHR_MEmployeeSeparation;
            }
        }

        public static HR_MJob ClsHR_MJob
        {
            get
            {
                return varClsHR_MJob;
            }
        }

        public static HR_MDependentSalaryHead ClsHR_MDependentSalaryHead
        {
            get
            {
                return varClsHR_MDependentSalaryHead;
            }
        }

        public static HR_MPayScale_MScaleValue ClsHR_MPayScale_MScaleValue
        {
            get
            {
                return varClsHR_MPayScale_MScaleValue;
            }
        }

        public static HR_MEmployee_Assignment ClsHR_MEmployee_Assignment
        {
            get
            {
                return varClsHR_MEmployee_Assignment;
            }
        }

        public static HR_MShift ClsHR_MShift
        {
            get
            {
                return varClsHR_MShift;
            }
        }
        public static HR_TDS_ReceiptNumber ClsHR_TDS_ReceiptNumber
        {
            get
            {
                return varClsHR_TDS_ReceiptNumber;
            }
        }


        public static HR_MSalaryHeadValue ClsHR_MSalaryHeadValue
        {
            get
            {
                return varClsHR_MSalaryHeadValue;
            }
        }

        public static HR_TEmployeeAttendance ClsHR_TEmployeeAttendance
        {
            get
            {
                return varClsHR_TEmployeeAttendance;
            }
        }

        public static HR_TEmployeeAttendance_Biometrics ClsHR_TEmployeeAttendance_Biometrics
        {
            get
            {
                return varClsHR_TEmployeeAttendance_Biometrics;
            }
        }

        public static HR_MLoanSetup ClsHR_MLoanSetup
        {
            get
            {
                return varClsHR_MLoanSetup;
            }
        }

        public static HR_TEmployeeLoanApplication ClsHR_TEmployeeLoanApplication
        {
            get
            {
                return varClsHR_TEmployeeLoanApplication;
            }
        }

        public static HR_TEmployeeLoanAdvanceApplication_RequiredDocuments ClsHR_TEmployeeLoanAdvanceApplication_RequiredDocuments
        {
            get
            {
                return varClsHR_TEmployeeLoanAdvanceApplication_RequiredDocuments;
            }
        }

        public static HR_TEmployeeAdvanceApplication ClsHR_TEmployeeAdvanceApplication
        {
            get
            {
                return varClsHR_TEmployeeAdvanceApplication;
            }
        }

        public static HR_TOtherIncomeLoss ClsHR_TOtherIncomeLoss
        {
            get
            {
                return varClsHR_TOtherIncomeLoss;
            }
        }
        public static hr_TEmployeeDeductionDetail Clshr_TEmployeeDeductionDetail
        {
            get
            {
                return varClshr_TEmployeeDeductionDetail;
            }
        }

        public static HR_TSetOpeningBalance ClsHR_TSetOpeningBalance
        {
            get
            {
                return varClsHR_TSetOpeningBalance;
            }
        }

        public static HR_MAdvanceSetup ClsHR_MAdvanceSetup
        {
            get
            {
                return varClsHR_MAdvanceSetup;
            }
        }

        public static HR_TEmployeeHouseRent ClsHR_TEmployeeHouseRent
        {
            get
            {
                return varClsHR_TEmployeeHouseRent;
            }
        }

        public static HR_TPreviousEmploymentIncome ClsHR_TPreviousEmploymentIncome
        {
            get
            {
                return varClsHR_TPreviousEmploymentIncome;
            }
        }

        public static HR_MReimbursementSetup ClsHR_MReimbursementSetup
        {
            get
            {
                return varClsHR_MReimbursementSetup;
            }
        }

        public static HR_MWorkLocation ClsHR_MWorkLocation
        {
            get
            {
                return varClsHR_MWorkLocation;
            }
        }

        public static HR_MEmployeeSalesCommission_HierarchyConfirgation ClsHR_MEmployeeSalesCommission_HierarchyConfirgation
        {
            get
            {
                return varClsHR_MEmployeeSalesCommission_HierarchyConfirgation;
            }
        }

        public static HR_MAssignHeadToSalaryStructure_New ClsHR_MAssignHeadToSalaryStructure_New
        {
            get
            {
                return varClsHR_MAssignHeadToSalaryStructure_New;
            }
        }


        public static HR_MAirTicket ClsHR_MAirTicket
        {
            get
            {
                return varClsHR_MAirTicket;
            }
        }

        public static HR_MTimeTable ClsHR_MTimeTable
        {
            get
            {
                return varClsHR_MTimeTable;
            }
        }

        public static HR_MWorkPattern ClsHR_MWorkPattern
        {
            get
            {
                return varClsHR_MWorkPattern;
            }
        }

        public static HR_MEmployeeShiftMapping ClsHR_MEmployeeShiftMapping
        {
            get
            {
                return varClsHR_MEmployeeShiftMapping;
            }
        }

        public static HR_MEmployeeIncrement ClsHR_MEmployeeIncrement
        {
            get
            {
                return varClsHR_MEmployeeIncrement;
            }
        }
        //Start...Srinivas
        public static hr_MLoanSetupNew ClsHR_MLoanSetupNew
        {
            get
            {
                return varClsHR_MLoanSetupNew;
            }
        }
        public static HR_MSalaryHeadSetup ClsHR_MSalaryHeadSetup
        {
            get
            {
                return varClsHR_MSalaryHeadSetup;
            }
        }
        public static HR_SalarySetup ClsHR_SalarySetup
        {
            get
            {
                return varClsHR_SalarySetup;

            }
        }


        public static HR_tTDS ClsHR_tTDS
        {
            get
            {
                return varClsHR_tTDS;
            }
        }
        //End...Srinivas

        public static HR_tIncentive ClsHR_tIncentive
        {
            get
            {
                return varClsHR_tIncentive;
            }
        }

        public static HR_MEmployeeOUMapping ClsHR_MEmployeeOUMapping
        {
            get
            {
                return varClsHR_MEmployeeOUMapping;
            }
        }


        public static HR_MEmployeeCostCenterMapping ClsHR_MEmployeeCSMapping
        {
            get
            {
                return varClsHR_MEmployeeCSMapping;
            }
        }

        public static HR_ProcessSalaryTransfer ClsHR_ProcessSalaryTransfer
        {
            get
            {
                return varClsHR_ProcessSalaryTransfer;
            }
        }
        public static HR_TAbsentAdjustment ClsHR_TAbsentAdjustment
        {
            get
            {
                return varClsHR_TAbsentAdjustment;
            }
        }

        public static HR_TPointsAdjustment_WithOutProcess ClsHR_TPointsAdjustment_WithOutProcess
        {
            get
            {
                return varClsHR_TPointsAdjustment_WithOutProcess;
            }
        }

        public static HR_TAllowanceApplicable ClsHR_HR_TAllowanceApplicable
        {
            get
            {
                return varClsHR_HR_TAllowanceApplicable;
            }
        }

        #endregion

        #region Class_Initialization

        public static void Initialize_ClsHR_MAttendanceRule()
        {
            varClsHR_MAttendanceRule = new HR_MAttendanceRule();
        }


        public static void Initialize_ClsHR_TVacation()
        {
            varClsHR_TVacation = new HR_TVacationSetup();
        }

        public static void Initialize_ClsHR_MEOSCalculationTemplate()
        {
            varClsHR_MEOSCalculationTemplate = new HR_MEOSCalculationTemplate();
        }

        public static void Initialize_ClsHR_MAssignWorkProfileToEmployee()
        {
            varClsHR_MAssignWorkProfileToEmployee = new HR_MAssignWorkProfileToEmployee();
        }

        public static void Initialize_ClsHR_MEmployeeWorkProfile()
        {
            varClsHR_MEmployeeWorkProfile = new HR_MEmployeeWorkProfile();
        }

        public static void Initialize_ClsHR_MSupportingDocumentDetail()
        {
            varClsHR_MSupportingDocumentDetail = new HR_MSupportingDocumentDetail();
        }

        public static void Initialize_ClsHR_MAssignSalaryStructureToEmployee()
        {
            varClsHR_MAssignSalaryStructureToEmployee = new HR_MAssignSalaryStructureToEmployee();
        }

        public static void Initialize_ClsHR_MAssignHeadToSalaryStructure()
        {
            varClsHR_MAssignHeadToSalaryStructure = new HR_MAssignHeadToSalaryStructure();
        }

        public static void Initialize_ClsHR_MLeaveTypeSetup()
        {
            varClsHR_MLeaveTypeSetup = new HR_MLeaveTypeSetup();
        }

        public static void Initialize_ClsHR_MJob()
        {
            varClsHR_MJob = new HR_MJob();
        }

        public static void Initialize_ClsHR_MDependentSalaryHead()
        {
            varClsHR_MDependentSalaryHead = new HR_MDependentSalaryHead();
        }

        public static void Initialize_ClsHR_MEmployee_FAMI_SPDate()
        {
            varClsHR_MEmployee_FAMI_SPDate = new HR_MEmployee_FAMI_SPDate();
        }

        public static void Initialize_ClsHR_MEmployee_ID_Lang()
        {
            varClsHR_MEmployee_ID_Lang = new HR_MEmployee_ID_Lang();
        }
        public static void Initialize_ClsHR_MEmployeeReplacement()
        {
            varClsHR_MEmployeeReplacement = new HR_MEmployeeReplacement();
        }
        //sudhir
        public static void Initialize_ClsHr_TEmployeeAdvance()
        {
            varClsHr_TEmployeeAdvance = new hr_TEmployeeAdvance();
        }


        public static void Initialize_ClsHR_MIncentive_Template()
        {
            varClsHR_MIncentive_Template = new HR_MIncentive_Template();
        }

        public static void Initialize_ClsHR_MEmployee_Qual_Exp_Training()
        {
            varClsHR_MEmployee_Qual_Exp_Training = new HR_MEmployee_Qual_Exp_Training();
        }

        public static void Initialize_ClsHR_MAssignEmployeeToPurchasingGroup()
        {
            varClsHR_MAssignEmployeeToPurchasingGroup = new HR_MAssignEmployeeToPurchasingGroup();
        }

        public static void Initialize_ClsHR_MPayScale()
        {
            varClsHR_MPayScale = new HR_MPayScale();
        }

        public static void Initialize_ClsHR_MDepartment()
        {
            varClsHR_MDepartment = new HR_MDepartment();
        }

        public static void Initialize_ClsHR_MEligibilityAndRecoveryRule()
        {
            varClsHR_MEligibilityAndRecoveryRule = new HR_MEligibilityAndRecoveryRule();
        }

        public static void Initialize_ClsHR_MEmployee()
        {
            varClsHR_MEmployee = new HR_MEmployee();
        }

        public static void Initialize_ClsHR_MGrade()
        {
            varClsHR_MGrade = new HR_MGrade();
        }

        public static void Initialize_ClsHR_MPosition()
        {
            varClsHR_MPosition = new HR_MPosition();
        }

        public static void Initialize_ClsHR_MHolidayList()
        {
            varClsHR_MHolidayList = new HR_MHolidayList();
        }

        public static void Initialize_ClsHR_MHolidayList_New()
        {
            varClsHR_MHolidayList_New = new HR_MHolidayList_New();
        }

        public static void Initialize_ClsHR_MHrInformation()
        {
            varClsHR_MHrInformation = new HR_MHrInformation();
        }

        public static void Initialize_ClsHR_MLeaveConfiguration()
        {
            varClsHR_MLeaveConfiguration = new HR_MLeaveConfiguration();
        }

        public static void Initialize_ClsHR_MLumpsumDefine()
        {
            varClsHR_MLumpsumDefine = new HR_MLumpsumDefine();
        }

        public static void Initialize_ClsHR_MLumpsumDefineSalaryStructurewise()
        {
            varClsHR_MLumpsumDefineSalaryStructurewise = new HR_MLumpsumDefineSalaryStructurewise();
        }

        public static void Initialize_ClsHR_MLeaveRegister()
        {
            varClsHR_MLeaveRegister = new HR_MLeaveRegister();
        }

        public static void Initialize_ClsHR_MProfessionalTaxGroup()
        {
            varClsHR_MProfessionalTaxGroup = new HR_MProfessionalTaxGroup();
        }

        public static void Initialize_ClsHR_MSalaryHead()
        {
            varClsHR_MSalaryHead = new HR_MSalaryHead();
        }
        public static void Initialize_ClsHR_TOTForm()
        {
            varClsHR_TOTForm = new HR_TOTForm();
        }
        public static void Initialize_ClsHR_MSalaryStructure()
        {
            varClsHR_MSalaryStructure = new HR_msalarystructure();
        }

        public static void Initialize_ClsHR_MSlab()
        {
            varClsHR_MSlab = new HR_MSlab();
        }

        public static void Initialize_ClsHR_MAttendanceSetting()
        {
            varClsHR_MAttendanceSetting = new HR_MAttendanceSetting();
        }

        public static void Initialize_ClsHR_MDefineESIGroup()
        {
            varClsHR_MDefineESIGroup = new HR_MDefineESIGroup();
        }

        public static void Initialize_ClsHR_MDefineProvidendFundGroup()
        {
            varClsHR_MDefineProvidendFundGroup = new HR_MDefineProvidendFundGroup();
        }

        public static void Initialize_ClsHR_TLeaveApplication()
        {
            varClsHR_TLeaveApplication = new HR_TLeaveApplication();
        }

        public static void Initialize_ClsHR_MJobResponsibility()
        {
            varClsHR_MJobResponsibility = new HR_MJobResponsibility();
        }

        public static void Initialize_ClsHR_MEmployeeSeparation()
        {
            varClsHR_MEmployeeSeparation = new HR_MEmployeeSeparation();
        }

        public static void Initialize_ClsHR_MPayScale_MScaleValue()
        {
            varClsHR_MPayScale_MScaleValue = new HR_MPayScale_MScaleValue();
        }

        public static void Initialize_ClsHR_MEmployee_Assignment()
        {
            varClsHR_MEmployee_Assignment = new HR_MEmployee_Assignment();
        }

        public static void Initialize_ClsHR_MShift()
        {
            varClsHR_MShift = new HR_MShift();
        }
        public static void Initialize_ClsHR_TDS_ReceiptNumber()
        {
            varClsHR_TDS_ReceiptNumber = new HR_TDS_ReceiptNumber();
        }

        public static void Initialize_ClsHR_MSalaryHeadValue()
        {
            varClsHR_MSalaryHeadValue = new HR_MSalaryHeadValue();
        }

        public static void Initialize_ClsHR_TEmployeeAttendance()
        {
            varClsHR_TEmployeeAttendance = new HR_TEmployeeAttendance();
        }
        ////////Start
        public static void InitializeHR_ClsHR_Edit_Attendance()
        {
            varClsHR_Edit_Attendance = new HR_Edit_Attendance();
        }
        ////////End
        public static void Initialize_ClsHR_TEmployeeAttendance_Biometrics()
        {
            varClsHR_TEmployeeAttendance_Biometrics = new HR_TEmployeeAttendance_Biometrics();
        }

        public static void Initialize_ClsHR_MLoanSetup()
        {
            varClsHR_MLoanSetup = new HR_MLoanSetup();
        }

        public static void Initialize_ClsHR_TEmployeeLoanApplication()
        {
            varClsHR_TEmployeeLoanApplication = new HR_TEmployeeLoanApplication();
        }

        public static void Initialize_ClsHR_TEmployeeLoanAdvanceApplication_RequiredDocuments()
        {
            varClsHR_TEmployeeLoanAdvanceApplication_RequiredDocuments = new HR_TEmployeeLoanAdvanceApplication_RequiredDocuments();
        }

        public static void Initialize_ClsHR_TEmployeeAdvanceApplication()
        {
            varClsHR_TEmployeeAdvanceApplication = new HR_TEmployeeAdvanceApplication();
        }

        public static void Initialize_ClsHR_TOtherIncomeLoss()
        {
            varClsHR_TOtherIncomeLoss = new HR_TOtherIncomeLoss();
        }

        public static void Initialize_Clshr_TEmployeeDeductionDetail()
        {
            varClshr_TEmployeeDeductionDetail = new hr_TEmployeeDeductionDetail();
        }

        public static void Initialize_ClsHR_TSetOpeningBalance()
        {
            varClsHR_TSetOpeningBalance = new HR_TSetOpeningBalance();
        }

        public static void Initialize_ClsHR_MAdvanceSetup()
        {
            varClsHR_MAdvanceSetup = new HR_MAdvanceSetup();
        }

        public static void Initialize_ClsHR_TEmployeeHouseRent()
        {
            varClsHR_TEmployeeHouseRent = new HR_TEmployeeHouseRent();
        }

        public static void Initialize_ClsHR_TPreviousEmploymentIncome()
        {
            varClsHR_TPreviousEmploymentIncome = new HR_TPreviousEmploymentIncome();
        }

        public static void Initialize_ClsHR_MReimbursementSetup()
        {
            varClsHR_MReimbursementSetup = new HR_MReimbursementSetup();
        }

        public static void Initialize_ClsHR_MWorkLocation()
        {
            varClsHR_MWorkLocation = new HR_MWorkLocation();
        }
        public static void Initialize_ClsHR_MEmployeeSalesCommission_HierarchyConfirgation()
        {
            varClsHR_MEmployeeSalesCommission_HierarchyConfirgation = new HR_MEmployeeSalesCommission_HierarchyConfirgation();
        }
        public static void Initialize_ClsHR_MAssignHeadToSalaryStructure_New()
        {
            varClsHR_MAssignHeadToSalaryStructure_New = new HR_MAssignHeadToSalaryStructure_New();
        }

        public static void Initialize_ClsHR_MAirTicket()
        {
            varClsHR_MAirTicket = new HR_MAirTicket();
        }

        public static void Initialize_ClsHR_MTimeTable()
        {
            varClsHR_MTimeTable = new HR_MTimeTable();
        }

        public static void Initialize_ClsHR_MWorkPattern()
        {
            varClsHR_MWorkPattern = new HR_MWorkPattern();
        }

        public static void Initialize_ClsHR_MEmployeeShiftMapping()
        {
            varClsHR_MEmployeeShiftMapping = new HR_MEmployeeShiftMapping();
        }


        public static void Initialize_ClsHR_MEmployeeOUMapping()
        {
            varClsHR_MEmployeeOUMapping = new HR_MEmployeeOUMapping();
        }

        public static void Initialize_ClsHR_MEmployeeCSMapping()
        {
            varClsHR_MEmployeeCSMapping = new HR_MEmployeeCostCenterMapping();
        }

        public static void Initialize_ClsHR_MEmployeeIncrement()
        {
            varClsHR_MEmployeeIncrement = new HR_MEmployeeIncrement();
        }

        public static void Initialize_ClsHR_MLoanSetupNew()
        {
            varClsHR_MLoanSetupNew = new hr_MLoanSetupNew();
        }
        public static void Initialize_ClsHR_MSalaryHeadSetup()
        {
            varClsHR_MSalaryHeadSetup = new HR_MSalaryHeadSetup();
        }
        public static void Initialize_ClsHR_SalarySetup()
        {
            varClsHR_SalarySetup = new HR_SalarySetup();
        }

        public static void Initialize_ClsHR_tTDS()
        {
            varClsHR_tTDS = new HR_tTDS();
        }
        public static void Initialize_ClsHR_tIncentive()
        {
            varClsHR_tIncentive = new HR_tIncentive();
        }
        public static void InitializeHR_ClsHR_ProcessSalaryTransfer()
        {
            varClsHR_ProcessSalaryTransfer = new HR_ProcessSalaryTransfer();
        }
        public static void Initialize_ClsHR_TAbsentAdjustment()
        {
            varClsHR_TAbsentAdjustment = new HR_TAbsentAdjustment();
        }

        public static void Initialize_ClsHR_TPointsAdjustment_WithOutProcess()
        {
            varClsHR_TPointsAdjustment_WithOutProcess = new HR_TPointsAdjustment_WithOutProcess();
        }
        public static void Initialize_ClsHR_HR_TAllowanceApplicable()
        {
            varClsHR_HR_TAllowanceApplicable = new HR_TAllowanceApplicable();
        }


        #endregion
    }
}
