using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web;
using System.Web.UI.WebControls;


namespace BL_Common
{
    public class Error_Message
    {
        public enum Enum_ErrorMessage : byte
        {
            Err_Msg_One = 1,
            Err_Msg_Two = 2,
            Err_Msg_Three = 3,
            Err_Msg_Four = 4,
            Err_Msg_Five = 5,
            Err_Msg_Six = 6,
            Err_Msg_Seven = 7,
            Err_Msg_Eight = 8,
            Err_Msg_Nine = 9,
            Err_Msg_Ten = 10,
            Err_Msg_Eleven = 11,
            Err_Msg_Twelve = 12,
            Err_Msg_Thirteen = 13,
            Err_Msg_Forteen = 14,
            Err_Msg_Fifteen = 15,
            Err_Msg_Sixteen = 16,
            Err_Msg_Seventeen = 17,
            Err_Msg_Eighteen = 18,
            Err_Msg_Nineteen = 19,
            Err_Msg_Twenty = 20,
            Err_Msg_TwentyOne = 21,
            Err_Msg_TwentyTwo = 22,
            Err_Msg_TwentyThree = 23,
            Err_Msg_TwentyFour = 24,
            Err_Msg_TwentyFive = 25,
            Err_Msg_TwentySix = 26,
            Err_Msg_TwentySeven = 27,
            Err_Msg_TwentyEight = 28,
            Err_Msg_TwentyNine = 29,
            Err_Msg_Thirty = 30,
            Err_Msg_ThirtyOne = 31,
            Err_Msg_ThirtyTwo = 32,
            Err_Msg_ThirtyThree = 33,
            Err_Msg_ThirtyFour = 34,
            Err_Msg_ThirtyFive = 35,
            Err_Msg_ThirtySix = 36,
            Err_Msg_ThirtySeven = 37,
            Err_Msg_ThirtyEight = 38,
            Err_Msg_ThirtyNine = 39,
            Err_Msg_Forty = 40,
            Err_Msg_FortyOne = 41,
            Err_Msg_FortyTwo = 42,
            Err_Msg_FortyThree = 43,
            Err_Msg_FortyFour = 44,
            Err_Msg_FortyFive = 45,
            Err_Msg_FortySix = 46,
            Err_Msg_FortySeven = 47,
            Err_Msg_FortyEight = 48,
            Err_Msg_FortyNine = 49,
            Err_Msg_Fifty = 50,
            Err_Msg_FiftyOne = 51,
            Err_Msg_FiftyTwo = 52,
            Err_Msg_FiftyThree = 53,
            Err_Msg_FiftyFour = 54,
            Err_Msg_FiftyFive = 55,
            Err_Msg_FiftySix = 56,
            Err_Msg_FiftySeven = 57,
            Err_Msg_FiftyEight = 58,
            Err_Msg_FiftyNine = 59,
            Err_Msg_Sixty = 60,
            Err_Msg_SixtyOne = 61,
            Err_Msg_SixtyTwo = 62,
            Err_Msg_SixtyThree = 63,
            Err_Msg_SixtyFour = 64,
            Err_Msg_SixtyFive = 65,
            Err_Msg_SixtySix = 66,
            Err_Msg_SixtySeven = 67,
            Err_Msg_SixtyEight = 68,
            Err_Msg_SixtyNine = 69,
            Err_Msg_Seventy = 70,
            Err_Msg_SeventyOne = 71,
            Err_Msg_SeventyTwo = 72,
            Err_Msg_SeventyThree = 73,
            Err_Msg_SeventyFour = 74,
            Err_Msg_SeventyFive = 75,
            Err_Msg_SeventySix = 76,
            Err_Msg_SeventySeven = 77,
            Err_Msg_SeventyEight = 78,
            Err_Msg_SeventyNine = 79,
            Err_Msg_Eighty = 80,
            Err_Msg_EightyOne = 81,
            Err_Msg_EightyTwo = 82,
            Err_Msg_EightyThree = 83,
            Err_Msg_EightyFour = 84,
            Err_Msg_EightyFive = 85,
            Err_Msg_EightySix = 86,
            Err_Msg_EightySeven = 87,
            Err_Msg_EightyEight = 88,
            Err_Msg_EightyNine = 89,
            Err_Msg_Ninety = 90,
            Err_Msg_NinetyOne = 91,
            Err_Msg_NinetyTwo = 92,
            Err_Msg_NinetyThree = 93,
            Err_Msg_NinetyFour = 94,
            Err_Msg_NinetyFive = 95,
            Err_Msg_NinetySix = 96,
            Err_Msg_NinetySeven = 97,
            Err_Msg_NinetyEight = 98,
            Err_Msg_NinetyNine = 99,
            Err_Msg_Hundred = 100,
            Err_Msg_HundredOne = 101,
            Err_Msg_HundredTwo = 102,
            Err_Msg_HundredThree = 103,
            Err_Msg_HundredFour = 104,
            Err_Msg_HundredFive = 105,
            Err_Msg_HundredSix = 106,
            Err_Msg_HundredSeven = 107,
            Err_Msg_HundredEight = 108,
            Err_Msg_HundredNine = 109,
            Err_Msg_HundredTen = 110,
            Err_Msg_HundredEleven = 111,
            Err_Msg_HundredTwelve = 112,
            Err_Msg_HundredThirteen = 113,
            Err_Msg_HundredForteen = 114,
            Err_Msg_HundredFifteen = 115,
            Err_Msg_HundredSixteen = 116,
            Err_Msg_HundredSeventeen = 117,
            Err_Msg_HundredEighteen = 118,
            Err_Msg_HundredNineteen = 119,
            Err_Msg_HundredTwenty = 120,
            Err_Msg_HundredTwentyOne = 121,
            Err_Msg_HundredTwentyTwo = 122,
            Err_Msg_HundredTwentyThree = 123,
            Err_Msg_HundredTwentyFour = 124,
            Err_Msg_HundredTwentyFive = 125,
            Err_Msg_HundredTwentySix = 126,
            Err_Msg_HundredTwentySeven = 127,
            Err_Msg_HundredTwentyEight = 128,
            Err_Msg_HundredTwentyNine = 129,
            Err_Msg_HundredThirtyOne = 131,
            Err_Msg_HundredThirtyTwo = 132,
            Err_Msg_HundredThirtyThree = 133,
            Err_Msg_HundredThirtyFour = 134,
            Err_Msg_HundredThirtyFive = 135,
            Err_Msg_HundredThirtySix = 136,
            Err_Msg_HundredThirtySeven = 137,
            Err_Msg_HundredThirtyEight = 138,
            Err_Msg_HundredThirtyNine = 139,
            Err_Msg_HundredForty = 140,
            Err_Msg_HundredFortyOne = 141,
            Err_Msg_HundredFortyTwo = 142,
            Err_Msg_HundredFortyThree = 143,
            Err_Msg_HundredFortyFour = 144,
            Err_Msg_HundredFortyFive = 145,
            Err_Msg_HundredFortySix = 146,
            Err_Msg_HundredFortySeven = 147,
            Err_Msg_HundredFortyEight = 148,
            Err_Msg_HundredFortyNine = 149,
            Err_Msg_HundredFifty = 150,
            Err_Msg_HundredFiftyOne = 151,
            Err_Msg_HundredFiftyTwo = 152,
            Err_Msg_HundredFiftyThree = 153,
            Err_Msg_HundredFiftyFour = 154,
            Err_Msg_HundredFiftyFive = 155,
            Err_Msg_HundredFiftySix = 156,
            Err_Msg_HundredFiftySeven = 157,
            Err_Msg_HundredFiftyEight = 158,
            Err_Msg_HundredFiftyNine = 159,
            Err_Msg_HundredSixty = 160,
            Err_Msg_HundredSixtyOne = 161,
            Err_Msg_HundredSixtyTwo = 162,
            Err_Msg_HundredSixtyThree = 163,
            Err_Msg_HundredSixtyFour = 164,
            Err_Msg_HundredSixtyFive = 165,
            Err_Msg_HundredSixtySix = 166,
            Err_Msg_HundredSixtySeven = 167,
            Err_Msg_HundredSixtyEight = 168,
            Err_Msg_HundredSixtyNine = 169,
            Err_Msg_HundredSeventyOne = 171,
            Err_Msg_HundredSeventyTwo = 172,
            Err_Msg_HundredSeventyThree = 173,
            Err_Msg_HundredSeventyFour = 174,
            Err_Msg_HundredSeventyFive = 175,
            Err_Msg_HundredSeventySix = 176,
            Err_Msg_HundredSeventySeven = 177,
            Err_Msg_HundredSeventyEight = 178,
            Err_Msg_HundredSeventyNine = 179,
            Err_Msg_HundredEighty = 180,
            Err_Msg_HundredEightyOne = 181,
            Err_Msg_HundredEightyTwo = 182,
            Err_Msg_HundredEightyThree = 183,
            Err_Msg_HundredEightyFour = 184,
            Err_Msg_HundredEightyFive = 185,
            Err_Msg_HundredEightySix = 186,
            Err_Msg_HundredEightySeven = 187,
            Err_Msg_HundredEightyEight = 188,
            Err_Msg_HundredEightyNine = 189,
            Err_Msg_HundredNinety = 190,
            Err_Msg_HundredNinetyOne = 191,
            Err_Msg_HundredNinetyTwo = 192,
            Err_Msg_HundredNinetyThree = 193,
            Err_Msg_HundredNinetyFour = 194,
            Err_Msg_HundredNinetyFive = 195,
            Err_Msg_HundredNinetySix = 196,
            Err_Msg_HundredNinetySeven = 197,
            Err_Msg_HundredNinetyEight = 198,
            Err_Msg_HundredNinetyNine = 199,
            Err_Msg_HundredTwoHundred = 200,
            Err_Msg_TwoHundredOne = 201,
            Err_Msg_TwoHundredTwo = 202,
            Err_Msg_TwoHundredThree = 203,
            Err_Msg_TwoHundredFour = 204,
            Err_Msg_TwoHundredFive = 205,
            Err_Msg_TwoHundredSix = 206,
            Err_Msg_TwoHundredSeven = 207,
            Err_Msg_TwoHundredEight = 208,
            Err_Msg_TwoHundredNine = 209,
            Err_Msg_TwoHundredTen = 210,
            Err_Msg_TwoHundredEleven = 211,
            Err_Msg_TwoHundredTwelve = 212,
            Err_Msg_TwoHundredThirteen = 213,
            Err_Msg_TwoHundredForteen = 214,
            Err_Msg_TwoHundredFifteen = 215,
            Err_Msg_TwoHundredSixteen = 216,
            Err_Msg_TwoHundredSeventeen = 217,
            Err_Msg_TwoHundredEighteen = 218,
            Err_Msg_TwoHundrednineteen = 219,
            Err_Msg_TwoHundredTwenty = 220,
            Err_Msg_TwoHundredTwentyOne = 221,
            Err_Msg_TwoHundredTwentyTwo = 222,
            Err_Msg_TwoHundredTwentyThree = 223,
            Err_Msg_TwoHundredTwentyFour = 224,
            Err_Msg_TwoHundredTwentyFive = 225
        }

        public enum Enum_Common_ErrorMessage : int
        {
            Common_Err_Msg_InsertSuceessful = 1,
            Common_Err_Msg_InsertFail = 2,
            Common_Err_Msg_UpdateSuceessful = 3,
            Common_Err_Msg_UpdateFail = 4,
            Common_Err_Msg_DeleteConfirmation = 5,
            Common_Err_Msg_DeleteFail = 6,
            Common_Err_Msg_DeleteSuccessful = 7,
            Common_Err_Msg_SearchFound = 8,
            Common_Err_Msg_NoRecordFound = 9,
            Common_Err_Msg_SearchFail = 10,
            Common_Err_Msg_UniqueKey = 11,
            Common_Err_Msg_DeleteKey = 12,
            Common_Err_Msg_ClearScreenProblem = 13,
            Common_Err_Msg_SetControlValueProblem = 14,
            Common_Err_Msg_PageLoadProblem = 15,

            Common_Err_Msg_ErrorMsgSettingProblem = 16,
            Common_Err_Msg_NavigationButtonSettingProblem = 17,
            Common_Err_Msg_OperationButtonSettingProblem = 18,
            Common_Err_Msg_DatasetUpdateFail = 19,
            Common_Err_Msg_DatasetDeleteFail = 20,
            Common_Err_Msg_MoveNext = 21,
            Common_Err_Msg_RecordMoveFail = 22,
            Common_Err_Msg_TotalCountExceed = 23,
            Common_Err_Msg_ScreenReadyForInsertNew = 24,
            Common_Err_Msg_RefreshFail = 25,
            Common_Err_Msg_MovePrevious = 26,
            Common_Err_Msg_MoveDesiredRecord = 27,
            Common_Err_Msg_InsufficientGridInformation = 28,
            Common_Err_Msg_TransactionInsertSuceessful = 29,
            Common_Err_Msg_DetailInformationDisplayProblem = 30,
            Common_Err_Msg_DetailInformationSaveProblem = 31,
            Common_Err_Msg_GridRowInEditMode = 32,
            Common_Err_Msg_RepeatedRowExists = 33,
            Common_Err_Msg_RecordInsertedSuccessfully = 34,
            Common_Err_Msg_AuthorizedSuccessfully = 35,
            Common_Err_Msg_AuthorizedFailed = 36,
            Common_Err_Msg_Record_Saved_Successfully = 37,
            Common_Err_Msg_Record_Saved_Fail = 38,
            Common_Err_Msg_CompulsaryField = 39,
            Common_Err_Msg_SetAddressContactDetail = 40,
            Common_Err_Msg_AmendedSuccessfully = 41,
            Common_Err_Msg_AmendmentFail = 42,
            Common_Err_Msg_UnChangedRecord = 43,
            Common_Err_Msg_FinacialYearDateViolation = 44,
            Common_Err_Msg_RefreshSuccessful = 45,
            Common_Err_Msg_NumberingSystemNotExists = 46,
            Common_Err_Msg_DefaultFlagInGrid = 47,
            Common_Err_Msg_ValidationFailed = 48,
            Common_Err_Msg_From_Date_To_Date_ValidRange = 49,
            Common_Err_Msg_AuthorizedCannotSaveandAuthorize = 50,
            Common_Err_Msg_CancelCannotSaveandAuthorize = 51,
            Common_Err_Msg_To_Date_Slab_Fail = 52,
            Common_Err_Msg_From_Date_FinancialYearRange = 53,
            Common_Err_Msg_From_Date_Slab_Fail = 54,
            Common_Err_Msg_ReverseCannotSaveandAuthorize = 55,
            Common_Err_Msg_ShortCloseCannotSaveAndAuthorize = 56,
            Common_Err_Msg_ReviseCannotSaveAndAuthorize = 57,
            Common_Err_Msg_DescriptionInOrganizationLanguageCompulsary = 58,
            Common_Err_Msg_AmendCannotSaveAsReverse = 59,
            Common_Err_Msg_AmendCannotSaveAsFresh = 60,
            Common_Err_Msg_AuthorizedCannotSaveAsCanceled = 61,
            Common_Err_Msg_AmendCannotSaveAsRevised = 62,
            Common_Err_Msg_AmendCannotSaveAsShortClose = 63,
            Common_Err_Msg_AuthorizedCannotSaveAsFresh = 64,
            Common_Err_Msg_AuthorizedCannotSaveAsRevised = 65,
            Common_Err_Msg_FreshCannotSaveAsAmend = 66,
            Common_Err_Msg_FreshCannotSaveAsCanceled = 67,
            Common_Err_Msg_FreshCannotSaveAsReverse = 68,
            Common_Err_Msg_FreshCannotSaveAsRevised = 69,
            Common_Err_Msg_FreshCannotSaveAsShortClose = 70,
            Common_Err_Msg_OnlyFreshStatusAllowed = 71,
            Common_Err_Msg_AuthorizedCannotSaveAsAuthorized = 72,
            Common_Err_Msg_Privilege_Fail_Amend = 73,
            Common_Err_Msg_Privilege_Fail_Authorized = 74,
            Common_Err_Msg_Privilege_Fail_Cancel = 75,
            Common_Err_Msg_Privilege_Fail_Update = 76,
            Common_Err_Msg_Privilege_Fail_ShortClose = 77,
            Common_Err_Msg_Privilege_Fail_Reverse = 78,
            Common_Err_Msg_Privilege_Fail_Insert = 79,
            Common_Err_Msg_Update_Authorized_Sucessful = 80,
            Common_Err_Msg_Update_Authorized_Fail = 81,
            Common_Err_Msg_Amend_Authorized_Sucessful = 82,
            Common_Err_Msg_Amend_Authorized_Fail = 83,
            Common_Err_Msg_CancelSuccessful = 84,
            Common_Err_Msg_CancelFail = 85,
            Common_Err_Msg_Insert_Authorized_Sucessful = 86,
            Common_Err_Msg_Insert_Authorized_Fail = 87,
            Common_Err_Msg_Confirmation_For_Exit = 88,
            Common_Err_Msg_ServerDateViolation = 89,
            Common_Err_Msg_OUStartingDateViolation = 90,
            Common_Err_Msg_NumberingSystem_EffectiveFrom_EffectiveToViolation = 91,
            Common_Err_Msg_Print_Fail = 92,
            Common_Err_Msg_MinimumQuantity_Less_MaximumQuantity = 93,
            Common_Err_Msg_MaximumQuantity_SlabFailed = 94,
            Common_Err_Msg_MinimumQuantity_SlabFailed = 95,
            Common_Err_Msg_Start_Date_End_Date_ValidRange = 96,
            Common_Err_Msg_Start_Date_End_Date_Compulsory = 97,
            Common_Err_Msg_Activate_Sucessful = 98,
            Common_Err_Msg_Activate_Fail = 99,
            Common_Err_Msg_InsertAndActivate_Sucessful = 100,
            Common_Err_Msg_UpdateAndActivate_Sucessful = 101,
            Common_Err_Msg_InsertAndActivate_Fail = 102,
            Common_Err_Msg_UpdateAndActivate_Fail = 103,
            Common_Err_Msg_AccountInformation_NotProvided_Customer = 104,
            Common_Err_Msg_Privilege_Fail_Activated = 105,
            Common_Err_Msg_ActivateCannotSaveandActivate = 106,
            Common_Err_Msg_ReviseCannotSaveandActivate = 107,
            Common_Err_Msg_VersionSuccessfull = 108,
            Common_Err_Msg_Versionfail = 109,
            Common_Err_Msg_ReferenceExisNotAllowed = 110,
            //Gokul
            Common_Err_Msg_Version_Activated_Created_Successfully=111,
            // new messages for MM

            Common_Err_Msg_Confirmation_Message_For_Clearing_Grid = 111,
            Common_Err_Msg_Confirmation_Message_For_Additional_Info = 112,
            Common_Err_Msg_Deactivated_Organization_Unit = 113,
            Common_Err_Msg_Deactivated_Company = 114,
            Common_Err_Msg_Deactivated_Supplier = 115,
            Common_Err_Msg_Deactivated_PayTerm = 116,
            Common_Err_Msg_Deactivated_Item = 117,
            Common_Err_Msg_Deactivated_Unit_Of_Measure = 118,
            Common_Err_Msg_Deactivated_Purchasing_Organization = 119,
            Common_Err_Msg_Deactivated_Price_List = 120,
            Common_Err_Msg_Deactivated_Short_Close_Reason = 121,
            Common_Err_Msg_Deactivated_Group_TCD = 122,

            Common_Err_Msg_Invalid_Account_For_Item = 123,
            Common_Err_Msg_Invalid_UserRights_For_Item = 124,
            Common_Err_Msg_ItemLocked = 125,
            Common_Err_Msg_ItemUnavailable_OrgUnit = 126,
            Common_Err_Msg_UOM_NotConvertible = 127,
            Common_Err_Msg_Deactivated_Shipping_OrganizationUnit = 128,

            Common_Err_Msg_Deactivated_Receiving_OrganizationUnit = 129,


            Common_Err_Msg_PriceList_Currency_Mismatch = 130,
            Common_Err_Msg_PriceList_TransactionDate_Mismatch = 131,
            Common_Err_Msg_PriceList_Item_UOM_Mismatch = 132,
            Common_Err_Msg_PriceList_Units_Mismatch = 133,
            Common_Err_Msg_PriceList_FixRate = 134,
            Common_Err_Msg_PriceList_Rate_Slab_Mismatch = 135,
            Common_Err_Msg_PriceList_Fixed = 136,
            Common_Err_Msg_ExchangeRate_OutSideTolerancePercent = 137,
            Common_Err_Msg_For_UnAvailable_OtherTCDAccount = 138,
            Common_Err_Msg_For_Purchase_Suspense_Account = 139,

            Common_Err_Msg_ReviseCannotSaveandAuthorize = 140, //79
            Common_Err_Msg_ShortCloseCannotSaveandAuthorize = 141,//80

            Common_Err_Msg_Can_Not_Close = 142,//123,
            Common_Err_Msg_ActivatedCannotSaveAsActivated = 143,// 153,

            Common_Err_Msg_HoldCannotSaveAsHold = 144,// 95,
            Common_Err_Msg_Privilege_Fail_Hold = 145,// 100,
            Common_Err_Msg_Privilege_Fail_Release = 146,// 101,
            Common_Err_Msg_Amend_Activate_Fail = 147,//120,
            Common_Err_Msg_Amend_Activate_Successful = 148,//119,
            Common_Err_Msg_Activated_Succesfull = 149,//109,
            Common_Err_Msg_Activated_Fail = 150,//110,
            Common_Err_Msg_Update_Activate_Successful = 151,// 117,
            Common_Err_Msg_Update_Activate_Fail = 152,// 118,
            Common_Err_Msg_Insert_Activate_Fail = 153,//116,        


            Common_Err_Msg_ExchangeRate_OutSideToleranceLimit = 154,
            Common_Err_Msg_PagePropertiesSettingProblem = 155,
            Common_Err_Msg_NotAllow_NegativeStock = 156,

            // NEED INSERT
            Common_Err_Msg_Exceed_InvoiceNo = 157,//108
            Common_Err_Msg_InformationLocking_Date_Clash = 158,//233
            Common_Err_Msg_Supplier_InvalidUser_Rights = 159,//215
            Common_Err_Msg_Supplier_Unavailable_OrgUnit = 160,//216
            Common_Err_Msg_ReversedSuccessfully_WithTransaction = 161,//104
            Common_Err_Msg_GetDetail_NotUsed_Invalid_Reference = 162,//205
            Common_Err_Msg_Deactivated_Warehouse = 163,//131
            Common_Err_Msg_NumbSysNotAvailable_Reversal = 164,//263
            Common_Err_Msg_ReversedFailed = 165,//35
            Common_Err_Msg_NotAllowChangeGridForOtherStatus = 166,//270
            Common_Err_Msg_EntryDate_TransactionDate_Compare = 167,//152
            Common_Err_Msg_Employee_Seperated = 168,//217
            Common_Err_Msg_Employee_NotAssigned = 169,//218
            Common_Err_Msg_ShortCloseSuccessfully = 170,//47
            Common_Err_Msg_ShortCloseFailed = 171,//48
            Common_Err_Msg_TCDCalculation_Amount_Zero = 172,//184
            Common_Err_Msg_Supplier_Payment_Block = 173,//214
            Common_Err_Msg_Warehouse_Company_Unmapped_Or_Locked = 174,//231
            Common_Err_Msg_ItemUnavailable_ReceivingWarehouse = 175,//164
            Common_Err_Msg_ItemUnavailable_ShippingWarehouse = 176,//163
            Common_Err_Msg_Item_Cost_Zero = 177,//227
            Common_Err_Msg_ItemUnavailable_ReceivingOrgUnit = 178,//162
            Common_Err_Msg_Deactivated_General_Ledger_Account = 179,//154
            Common_Err_Msg_ItemUnavailable_ShippingOrgUnit = 180,//161
            Common_Err_Msg_ItemUnavailable_Warehouse = 181,//159
            Common_Err_Msg_Confirmation_Message_For_Changing_Reference_Document = 182,//207
            Common_Err_Msg_AutoPostingAccountType_StockInTransit = 183,//182
            Common_Err_Msg_Record_Freeze_Successfully = 184,//199
            Common_Err_Msg_Insert_Freeze_Sucessful = 185,//201
            Common_Err_Msg_Insert_Freeze_Fail = 186,//202
            Common_Err_Msg_Custom_Range_From_Date_FinacialYearDateViolation = 187,//239,
            Common_Err_Msg_Custom_Range_To_Date_FinacialYearDateViolation = 188,// 240,
            Common_Err_Msg_As_On_Date_FinacialYearDateViolation = 189,//241,

            //SD
            Common_Err_Msg_Deactivated_Commission_Group = 190,// 135,
            Common_Err_Msg_Deactivated_Sales_Organization = 191,//141,
            Common_Err_Msg_Deactivated_Customer = 192,//128,
            Common_Err_Msg_Customer_Order_Block = 193,//192,
            Common_Err_Msg_Customer_InvalidUser_Rights = 194,//195,
            Common_Err_Msg_Customer_Unavailable_OrgUnit = 195,//196,
            Common_Err_Msg_Employee_NotSalesman = 196,//219,
            Common_Err_Msg_Salesman_NotMapped_ToCustomer = 197,//220,
            Common_Err_Msg_Invalid_Account_For_Item_COGSAccount = 198,//167,
            Common_Err_Msg_ReferenceQuantityAndNetQuantityMisMatch = 199,//45,
            Common_Err_Msg_Customer_Delivery_Block = 200,//193,
            Common_Err_Msg_CustomerCreditLimitExceeded_Company = 201,//250,
            Common_Err_Msg_CustomerCreditLimitExceeded_CG = 202,//251,
            Common_Err_Msg_CustomerCreditLimitExceeded_CC = 203,//252,
            Common_Err_Msg_CustomerCreditLimitExceeded_CG_CC = 204,//253,
            Common_Err_Msg_CustomerCreditLimitExceeded_Company_Customer = 205,//254,
            Common_Err_Msg_CustomerCreditLimitExceeded_DC = 206,//255,
            Common_Err_Msg_Reference_Found_For_Invoice_Reverse = 207,//247,
            Common_Err_Msg_Customer_Billing_Block=208,//194,
            Common_Err_Msg_CustomerCreditLimitExceeded_SO = 209,//256,
            Common_Err_Msg_CustomerCreditLimitExceeded_SO_DC = 210,//257,
            Common_Err_Msg_CustomerCreditLimitExceeded_CustomerBranch = 211,//258,
            Common_Err_Msg_CustomerCreditLimitExceeded_CustomerBranch_DC = 212,//259,
            Common_Err_Msg_CustomerCreditLimitExceeded_CustomerBranch_SO = 213,//260,
            Common_Err_Msg_CustomerCreditLimitExceeded_CustomerBranch_SO_DC = 214,//261,
            Common_Err_Msg_CustomerCreditLimitExceeded_Customer = 215,//262,
            Common_Err_Msg_ZeroValueSale_NotAllowedToLoginUser = 216,//266,
            Common_Err_Msg_Invalid_Debit_CommissionGroup_Account = 217,//243,
            Common_Err_Msg_Invalid_Credit_CommissionGroup_Account = 218,//244,
            Common_Err_Msg_Invalid_Debit_Penalty_Account = 219,//245,
            Common_Err_Msg_Invalid_Credit_Penalty_Account = 220,//246,
            Common_Err_Msg_Account_InvalidUserRights = 221,//203,
            Common_Err_Msg_CommissionGroup_NotPresent_In_System_Configuration = 222,//242,
            Common_Err_Msg_Deactivated_Bank = 223,//226,
            Common_Err_Msg_Deactivated_Storage_Location =224,//139,
            Common_Err_Msg_DiscountAmount_exceed = 225,//210,
            Common_Err_Msg_DiscountAmount_Item = 226,//265,
            Common_Err_Msg_DiscountPercentage_Exceed = 227,//211,
            Common_Err_Msg_Invalid_SalesPesron_ForInvoice = 228,//248,
            Common_Err_Msg_InvoicePaymentAmount_exceed = 229,//249,
            Common_Err_Msg_NotAurhorizedToGiveDiscount = 230,//232,
            Common_Err_Msg_Account_NotAllowed_ForSelectedCurrency=231,//204,
            Common_Err_Msg_HoldSuccessfully = 232,//97,
            //Common_Err_Msg_HoldSuccessfully = 264,
            Common_Err_Msg_ItemCost_Zero = 233,//208,
            Common_Err_Msg_ReleasedSuccessfully = 234,//96,
            Common_Err_Msg_CostCenter_MisMatchedDebitCreditAmount = 235,//237,
            Common_Err_Msg_ReversedSuccessfully =236,//33,
            Common_Err_Msg_HoldFailed=237,//98,
            Common_Err_Msg_Confirmation_Message_For_ReceiptAmountGreaterThanTotalPayAmount = 238,//234,
            Common_Err_Msg_ReleaseFailed = 239,//99,
            Common_Err_Msg_Processed_Successfully = 240,//221,
            Common_Err_Msg_Processed_Failed = 241,//222,
            Common_Err_Msg_Process_Reverse_Successfully = 242,//223,
            Common_Err_Msg_Process_Reverse_Failed = 243,//224,
            Common_Err_Msg_ZeroValuePurchase_NotAllowedToLoginUser=244,//267,
            Common_Err_Msg_Insert_Activate_Successful =245,//115,
            Common_Err_Msg_SlabEndCannotBeZero=246,//51,
            Common_Err_Msg_SlabMustBeProgressive=247,//52,
            Common_Err_Msg_SlabStartMustBeGreater=248,//53,
            Common_Err_Msg_SlabStartCannotBeZero=249,//50,
            Common_Err_Msg_Version_Activate_Fail = 250,//122,
            Common_Err_Msg_Version_Activate_Successful = 251,//121,
            Common_Err_Msg_Version_Activated_Created_Fail = 252,//114,
            Common_Err_Msg_Version_Created_Fail = 253,//113,
            Common_Err_Msg_Version_Created_Successfully = 254,//111,
            Common_Err_Msg_Deactivated_Controlling_Area = 255,//272,
            //Account
            Common_Err_Msg_Report_NoRightForViewReport = 256,//264,
            Common_Err_Msg_Deactivated_Grade=257,//144,
            Common_Err_Msg_Deactivated_Job = 258,//145,
            Common_Err_Msg_Deactivated_Position = 259,//146
            Common_Err_Msg_VersionCreatedFail_ForActivatedRecord=260,//94
            

        }


        public DataSet Select_Common_Error_Message
            (byte varLoginLanguageID)
        {
            DataSet SQL_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            SQL_MyDataAdapter.SelectCommand = new SqlCommand();
            SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_Common_errormessages";
            SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(Login_Information.varConnectionString);
            if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
            {
                SQL_MyDataAdapter.SelectCommand.Connection.Open();
            }
            SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
            SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
            SQL_MyDataAdapter.Fill(SQL_MyDataSet);
            SQL_MyDataAdapter.SelectCommand.Connection.Close();
            return (SQL_MyDataSet);
        }

        public static void ShowAlert(string varMessage)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "err_msg", "alert('" + varMessage + "');", true);
            if (page.FindControl("lblMessage") is Label)
            {
                (page.FindControl("lblMessage") as Label).Text = "";
            }
        }

        public static void ShowConfirm(string varMessage, string btnName, string hdfFieldName)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            string script = "if(confirm('" + varMessage + "') == true) {document.getElementById('" + hdfFieldName + "').value = '3,true';document.getElementById('" + btnName + "').click();} else {document.getElementById('" + hdfFieldName + "').value = '3,false';document.getElementById('" + btnName + "').click();}";
            ScriptManager.RegisterStartupScript(page, page.GetType(), "err_msg", script, true);
            //return "";
        }
    }
}
