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
using AjaxControlToolkit;


namespace DentaSoft.Account
{
    public partial class pg_fi_aa_MAssetInformation : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_FI_AA_MAssetInformation = 0;
        const byte pconstDataSet_Table_FI_AA_MAssetInformationDetail = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_Account objWS_Account;
        WS_DentaSoft.WS_Common objWS_Common;
        WS_DentaSoft.WS_Reports objWS_Report;
        int pvarDataSet_RowCounter;

        // *** Variables Declaration For Document Detail

        const string pconst_grdAssetDocumentDetail_Edit = "Edit";
        const string pconst_grdAssetDocumentDetail_Delete = "Delete";
        const string pconst_grdAssetDocumentDetail_AssetDocumentDetailID = "AssetDocumentDetailID";
        const string pconst_grdAssetDocumentDetail_AssetInformationID = "AssetInformationID";
        const string pconst_grdAssetDocumentDetail_RefDocSoftwaresubcomponentID = "RefDocSoftwaresubcomponentID";
        const string pconst_grdAssetDocumentDetail_RefDocSoftwaresubcomponent = "RefDocSoftwaresubcomponent";
        const string pconst_grdAssetDocumentDetail_RefDocID = "RefDocID";
        const string pconst_grdAssetDocumentDetail_RefDocReferenceID = "RefDocReferenceID";
        const string pconst_grdAssetDocumentDetail_RefDocDetailID = "RefDocDetailID";
        const string pconst_grdAssetDocumentDetail_RefDocNo = "RefDocNo";
        const string pconst_grdAssetDocumentDetail_RefDocDate = "RefDocDate";
        const string pconst_grdAssetDocumentDetail_SupplierCode = "SupplierCode";
        const string pconst_grdAssetDocumentDetail_Supplier = "Supplier";
        const string pconst_grdAssetDocumentDetail_RefDocAmount = "RefDocAmount";
        const string pconst_grdAssetDocumentDetail_RefDocLineNo = "RefDocLineNo";
        const string pconst_grdAssetDocumentDetail_PendingCapitalizationAmount = "PendingCapitalizationAmount";
        const string pconst_grdAssetDocumentDetail_CapitalizationAmount = "CapitalizationAmount#";
        const string pconst_grdAssetDocumentDetail_TotalCapitalizationAmount = "CapitalizationAmount";
        const string pconst_grdAssetDocumentDetail_Createdby = "Createdby";
        const string pconst_grdAssetDocumentDetail_CreationDate = "CreationDate";
        const string pconst_grdAssetDocumentDetail_ModifyBy = "ModifyBy";
        const string pconst_grdAssetDocumentDetail_ModificationDate = "ModificationDate";




        const int pconst_grdAssetDocumentDetail_ColIndex_Edit = 0;
        const int pconst_grdAssetDocumentDetail_ColIndex_Delete = 1;
        const int pconst_grdAssetDocumentDetail_ColIndex_AssetDocumentDetailID = 3;
        const int pconst_grdAssetDocumentDetail_ColIndex_AssetInformationID = 4;
        const int pconst_grdAssetDocumentDetail_ColIndex_RefDocSoftwaresubcomponentID = 5;
        const int pconst_grdAssetDocumentDetail_ColIndex_RefDocSoftwaresubcomponent = 6;
        const int pconst_grdAssetDocumentDetail_ColIndex_RefDocID = 7;
        const int pconst_grdAssetDocumentDetail_ColIndex_RefDocReferenceID = 8;
        const int pconst_grdAssetDocumentDetail_ColIndex_RefDocDetailID = 9;
        const int pconst_grdAssetDocumentDetail_ColIndex_RefDocNo = 10;
        const int pconst_grdAssetDocumentDetail_ColIndex_RefDocDate = 11;
        const int pconst_grdAssetDocumentDetail_ColIndex_SupplierCode = 12;
        const int pconst_grdAssetDocumentDetail_ColIndex_Supplier = 13;
        const int pconst_grdAssetDocumentDetail_ColIndex_RefDocAmount = 14;
        const int pconst_grdAssetDocumentDetail_ColIndex_RefDocLineNo = 15;
        const int pconst_grdAssetDocumentDetail_ColIndex_PendingCapitalizationAmount = 16;
        const int pconst_grdAssetDocumentDetail_ColIndex_CapitalizationAmount = 17;
        const int pconst_grdAssetDocumentDetail_ColIndex_Createdby = 18;
        const int pconst_grdAssetDocumentDetail_ColIndex_CreationDate = 19;
        const int pconst_grdAssetDocumentDetail_ColIndex_ModifyBy = 20;
        const int pconst_grdAssetDocumentDetail_ColIndex_ModificationDate = 21;



        // Variables Declaration For Tag Information

        const string pconst_grdAssetTagDetail_Edit = "Edit";
        const string pconst_grdAssetTagDetail_Delete = "Delete";
        const string pconst_grdAssetTagDetail_AssetInformationTagDetailID = "AssetInformationTagDetailID";
        const string pconst_grdAssetTagDetail_AssetInformationID = "AssetInformationID";
        const string pconst_grdAssetTagDetail_LegacyCode = "LegacyCode";
        const string pconst_grdAssetTagDetail_TagCode = "TagCode#";
        const string pconst_grdAssetTagDetail_TagDescription = "TagDescription#";
        const string pconst_grdAssetTagDetail_TagDescription1 = "TagDescription1#";
        const string pconst_grdAssetTagDetail_DepreciationCategoryID = "DepreciationCategoryID";
        const string pconst_grdAssetTagDetail_DepreciationCategoryCode = "DepreciationCategoryCode@";
        const string pconst_grdAssetTagDetail_DepreciationCategory = "DepreciationCategory$$";
        const string pconst_grdAssetTagDetail_InServiceDate = "InServiceDate";
        const string pconst_grdAssetTagDetail_CompanyID = "CompanyID";
        const string pconst_grdAssetTagDetail_CompanyCode = "CompanyCode@";
        const string pconst_grdAssetTagDetail_Company = "Company$";
        const string pconst_grdAssetTagDetail_AssetLocationID = "AssetLocationID";
        const string pconst_grdAssetTagDetail_AssetLocationCode = "AssetLocationCode@";
        const string pconst_grdAssetTagDetail_AssetLocation = "AssetLocation$$";
        const string pconst_grdAssetTagDetail_CostCenterID = "CostCenterID";
        const string pconst_grdAssetTagDetail_CostCenterCode = "CostCenterCode@";
        const string pconst_grdAssetTagDetail_CostCenter = "CostCenter$$";
        const string pconst_grdAssetTagDetail_PresentCompanyID = "PresentCompanyID";
        const string pconst_grdAssetTagDetail_PresentCompanyCode = "PresentCompanyCode@";
        const string pconst_grdAssetTagDetail_PresentCompany = "PresentCompany";
        const string pconst_grdAssetTagDetail_PresentAssetLocationID = "PresentAssetLocationID";
        const string pconst_grdAssetTagDetail_PresentAssetLocationCode = "PresentAssetLocationCode@";
        const string pconst_grdAssetTagDetail_PresentAssetLocation = "PresentAssetLocation";
        const string pconst_grdAssetTagDetail_BusinessUsePercentage = "BusinessUsePercentage";
        const string pconst_grdAssetTagDetail_TagCost = "TagCost#";
        const string pconst_grdAssetTagDetail_TotalCost = "TagCost";
        const string pconst_grdAssetTagDetail_CumuativeDepericiationAmount = "CumulativeDepericiationAmount";
        const string pconst_grdAssetTagDetail_AssetBookValue = "AssetBookValue";
        const string pconst_grdAssetTagDetail_InventoryCycleDurationID = "InventoryCycleDurationID#";
        const string pconst_grdAssetTagDetail_InventoryCycleDuration = "InventoryCycleDuration";
        const string pconst_grdAssetTagDetail_DisposalTypeID = "DisposalTypeID";
        const string pconst_grdAssetTagDetail_DisposalType = "DisposalType";
        const string pconst_grdAssetTagDetail_Disposed = "Disposed";
        const string pconst_grdAssetTagDetail_DisposalDate = "DisposalDate";
        const string pconst_grdAssetTagDetail_SaleValue = "SaleValue";
        const string pconst_grdAssetTagDetail_SalvageValue = "SalvageValue";
        const string pconst_grdAssetTagDetail_RefDocNumber = "RefDocNumber";
        const string pconst_grdAssetTagDetail_RefDocNumber1 = "RefDocNumber1";
        const string pconst_grdAssetTagDetail_Manufacture = "Manufacture";
        const string pconst_grdAssetTagDetail_Manufacture1 = "Manufacture1";
        const string pconst_grdAssetTagDetail_BarCodeNumber = "BarCodeNumber";
        const string pconst_grdAssetTagDetail_BarCodeNumber1 = "BarCodeNumber1";
        const string pconst_grdAssetTagDetail_AssetSerialNumber = "AssetSerialNumber";
        const string pconst_grdAssetTagDetail_AssetSerialNumber1 = "AssetSerialNumber1";
        const string pconst_grdAssetTagDetail_WarrentyNumber = "WarrentyNumber";
        const string pconst_grdAssetTagDetail_WarrentyNumber1 = "WarrentyNumber1";
        const string pconst_grdAssetTagDetail_Model = "Model";
        const string pconst_grdAssetTagDetail_Model1 = "Model1";
        const string pconst_grdAssetTagDetail_Remark = "Remark";
        const string pconst_grdAssetTagDetail_Remark1 = "Remark1";
        const string pconst_grdAssetTagDetail_Language = "Language";
        const string pconst_grdAssetTagDetail_SerialNo = "SerialNo";
        const string pconst_grdAssetTagDetail_Createdby = "Createdby";
        const string pconst_grdAssetTagDetail_CreationDate = "CreationDate";
        const string pconst_grdAssetTagDetail_ModifyBy = "ModifyBy";
        const string pconst_grdAssetTagDetail_ModificationDate = "ModificationDate";


        const string pconst_grdAssetTagDetail_InServiceDate_TextBoxID = "txtInServiceDate";
        const string pconst_grdAssetTagDetail_InServiceDate_CalenderID = "calInServiceDate";


        const int pconst_grdAssetTagDetail_ColIndex_Edit = 0;
        const int pconst_grdAssetTagDetail_ColIndex_Delete = 1;
        const int pconst_grdAssetTagDetail_ColIndex_AssetInformationTagDetailID = 2;
        const int pconst_grdAssetTagDetail_ColIndex_AssetInformationID = 3;
        const int pconst_grdAssetTagDetail_ColIndex_LegacyCode = 4;
        const int pconst_grdAssetTagDetail_ColIndex_TagCode = 5;
        const int pconst_grdAssetTagDetail_ColIndex_TagDescription = 6;
        const int pconst_grdAssetTagDetail_ColIndex_TagDescription1 = 7;
        const int pconst_grdAssetTagDetail_ColIndex_DepreciationCategoryID = 8;
        const int pconst_grdAssetTagDetail_ColIndex_DepreciationCategoryCode = 9;
        const int pconst_grdAssetTagDetail_ColIndex_DepreciationCategory = 10;
        const int pconst_grdAssetTagDetail_ColIndex_InServiceDate = 11;
        const int pconst_grdAssetTagDetail_ColIndex_CompanyID = 12;
        const int pconst_grdAssetTagDetail_ColIndex_CompanyCode = 13;
        const int pconst_grdAssetTagDetail_ColIndex_Company = 14;
        const int pconst_grdAssetTagDetail_ColIndex_AssetLocationID = 15;
        const int pconst_grdAssetTagDetail_ColIndex_AssetLocationCode = 16;
        const int pconst_grdAssetTagDetail_ColIndex_AssetLocation = 17;
        const int pconst_grdAssetTagDetail_ColIndex_CostCenterID = 18;
        const int pconst_grdAssetTagDetail_ColIndex_CostCenterCode = 19;
        const int pconst_grdAssetTagDetail_ColIndex_CostCenter = 20;
        const int pconst_grdAssetTagDetail_ColIndex_PresentCompanyID = 21;
        const int pconst_grdAssetTagDetail_ColIndex_PresentCompanyCode = 22;
        const int pconst_grdAssetTagDetail_ColIndex_PresentCompany = 23;
        const int pconst_grdAssetTagDetail_ColIndex_PresentAssetLocationID = 24;
        const int pconst_grdAssetTagDetail_ColIndex_PresentAssetLocationCode = 25;
        const int pconst_grdAssetTagDetail_ColIndex_PresentAssetLocation = 26;
        const int pconst_grdAssetTagDetail_ColIndex_BusinessUsePercentage = 27;
        const int pconst_grdAssetTagDetail_ColIndex_TagCost = 28;
        const int pconst_grdAssetTagDetail_ColIndex_CumuativeDepericiationAmount = 29;
        const int pconst_grdAssetTagDetail_ColIndex_AssetBookValue = 30;
        const int pconst_grdAssetTagDetail_ColIndex_InventoryCycleDurationID = 31;
        const int pconst_grdAssetTagDetail_ColIndex_InventoryCycleDuration = 32;
        const int pconst_grdAssetTagDetail_ColIndex_DisposalTypeID = 33;
        const int pconst_grdAssetTagDetail_ColIndex_DisposalType = 34;
        const int pconst_grdAssetTagDetail_ColIndex_Disposed = 35;
        const int pconst_grdAssetTagDetail_ColIndex_DisposalDate = 36;
        const int pconst_grdAssetTagDetail_ColIndex_SaleValue = 37;
        const int pconst_grdAssetTagDetail_ColIndex_SalvageValue = 38;
        const int pconst_grdAssetTagDetail_ColIndex_RefDocNumber = 39;
        const int pconst_grdAssetTagDetail_ColIndex_RefDocNumber1 = 40;
        const int pconst_grdAssetTagDetail_ColIndex_Manufacture = 41;
        const int pconst_grdAssetTagDetail_ColIndex_Manufacture1 = 42;
        const int pconst_grdAssetTagDetail_ColIndex_BarCodeNumber = 43;
        const int pconst_grdAssetTagDetail_ColIndex_BarCodeNumber1 = 44;
        const int pconst_grdAssetTagDetail_ColIndex_AssetSerialNumber = 45;
        const int pconst_grdAssetTagDetail_ColIndex_AssetSerialNumber1 = 46;
        const int pconst_grdAssetTagDetail_ColIndex_WarrentyNumber = 47;
        const int pconst_grdAssetTagDetail_ColIndex_WarrentyNumber1 = 48;
        const int pconst_grdAssetTagDetail_ColIndex_Model = 49;
        const int pconst_grdAssetTagDetail_ColIndex_Model1 = 50;
        const int pconst_grdAssetTagDetail_ColIndex_Remark = 51;
        const int pconst_grdAssetTagDetail_ColIndex_Remark1 = 52;
        const int pconst_grdAssetTagDetail_ColIndex_Language = 53;
        const int pconst_grdAssetTagDetail_ColIndex_SerialNo = 54;
        const int pconst_grdAssetTagDetail_ColIndex_Createdby = 55;
        const int pconst_grdAssetTagDetail_ColIndex_CreationDate = 56;
        const int pconst_grdAssetTagDetail_ColIndex_ModifyBy = 57;
        const int pconst_grdAssetTagDetail_ColIndex_ModificationDate = 58;

        //Grid New Code

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvAssetClass.ErrorMessage = (Session["FI_AA_MAssetInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvStatus.ErrorMessage = (Session["FI_AA_MAssetInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvAssetCode.ErrorMessage = (Session["FI_AA_MAssetInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvAssetDescription.ErrorMessage = (Session["FI_AA_MAssetInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvCapitalizationDate.ErrorMessage = (Session["FI_AA_MAssetInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                //rqfvCompany.ErrorMessage = (Session["FI_AA_MAssetInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["FI_AA_MAssetInformation_DataSet"] == null ? null : (Session["FI_AA_MAssetInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_FI_AA_MAssetInformation]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton_Top);
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["FI_AA_MAssetInformation_DataSet"] == null ? null : (Session["FI_AA_MAssetInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_FI_AA_MAssetInformation]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();
            objWS_Common = new WS_DentaSoft.WS_Common();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_AA_MAssetInformation_Tag_Detail"];

            try
            {
                if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize ? true : false), false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["FI_AA_MAssetInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdAssetTagDetail, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["FI_AA_MAssetInformation_Tag_Detail"] as DataSet).Tables[0], pconst_grdAssetTagDetail_TagDescription, pconst_grdAssetTagDetail_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAssetTagDetail);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdAssetTagDetail, (Session["FI_AA_MAssetInformation_Tag_Detail"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdAssetTagDetail_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdAssetTagDetail_ColIndex_TagCode, pconst_grdAssetTagDetail_ColIndex_TagDescription) == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAssetTagDetail);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session,false, dtpCapitalizationDate.SelectedDate.ToString())) <= objLogin_Information.LoginFinYearStartingDate || Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session,false, dtpCapitalizationDate.SelectedDate.ToString())) > objLogin_Information.LoginFinYearEndingDate)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_FinacialYearDateViolation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpCapitalizationDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session,false, dtpCapitalizationDate.SelectedDate.ToString())) > objLogin_Information.ServerDate.Date)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpCapitalizationDate);
                    ajxmngr.Alert((Session["FI_aa_TAssetDisposal_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                }

                if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize))) || (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize))
                {
                    int varReturnValue = 0;
                    varReturnValue = objWS_Account.FI_AA_MAssetInformation_SavingValidations(Convert.ToInt32(hdfAssetClassID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAssetClassID.Value), Convert.ToInt32(ViewState["AssetInformationID"]), objLogin_Information.LoginReferenceID, 
                        Convert.ToByte(objLogin_Information.LocalCurrencyID), 
                        Convert.ToDateTime(Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session,false, dtpCapitalizationDate.SelectedDate.ToString()))), 
                        (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Capitalization_Asset,
                        0
);

                    //$$ Organization Unit Deactivate validation ***
                    switch (varReturnValue)
                    {
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen:
                            {
                                ajxmngr.Alert((Session["FI_AA_MAssetInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetClassCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen:
                            {
                                ajxmngr.Alert((Session["FI_AA_MAssetInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen:
                            {
                                ajxmngr.Alert((Session["FI_AA_MAssetInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                    }


                    if (txtAssetCost.Text != txtNetValue.Text)
                    {
                        ajxmngr.Alert((Session["FI_AA_MAssetInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    //$$ GeneralLedgerAccount Deactivate, Tolerence Limit & Tolerence Percentage Validation ***
                    //$$ Account Invalid User & Account Not Allowed Validation ***
                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAssetTagDetail_Delete]) == false)
                        {
                            if (grdAssetDocumentDetail.Items.Count > 0)
                            {
                                int varOutputRowCounter = 0;
                                decimal varMinimumRate = 0;
                                decimal varMaximumRate = 0;
                                varReturnValue = objWS_Common.Saving_Validation(BL_Common.Common.Enum_GridType.EditDelete, BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation,
                                    (Session["FI_AA_MAssetInformation_Document_Detail"] as DataSet).Tables[pconstDataSet_Table_FI_AA_MAssetInformationDetail], true,
                                    Convert.ToDateTime(Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session,false, dtpCapitalizationDate.SelectedDate.ToString()))), Convert.ToByte(objLogin_Information.LocalCurrencyID),
                                    0, 0, Convert.ToInt32(objLogin_Information.LoginCompanyID),
                                    0, 0, 0,
                                    0, 0, 0, 0, 0, 0, 0, false, out varOutputRowCounter, out varMaximumRate, out varMinimumRate);

                                switch (varReturnValue)
                                {

                                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen:
                                        {
                                            ajxmngr.Alert((Session["FI_AA_MAssetInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocumentNoFrom);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }

                                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen:
                                        {
                                            ajxmngr.Alert((Session["FI_AA_MAssetInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocumentNoFrom);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen:
                                        {
                                            ajxmngr.Alert((Session["FI_AA_MAssetInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocumentNoFrom);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne:
                                        {
                                            ajxmngr.Alert((Session["FI_AA_MAssetInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocumentNoFrom);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }

                                }
                            }
                            //$$ GeneralLedgerAccount Deactivate, Tolerence Limit & Tolerence Percentage Validation ***
                            //$$ Account Invalid User & Account Not Allowed Validation ***

                        }

                    }
                }
                //DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation)] as DataSet);
                //if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation), Convert.ToInt32(ViewState["AssetInformationID"]), 0, 0) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}
                //Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation)] = SQL_MyDataSet_MultiLanguage_Information;
                byte varSituationID = (byte)BL_Common.Common.Enum_SituationID.None;
                Page page = HttpContext.Current.CurrentHandler as Page;

                DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation)] as DataSet);

                if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation), Convert.ToInt32(ViewState["AssetInformationID"]), 0, varSituationID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation)] = SQL_MyDataSet_MultiLanguage_Information;

            }


            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["FI_AA_MAssetInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["FI_AA_MAssetInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton_Top, true);
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["FI_AA_MAssetInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["FI_AA_MAssetInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                Set_Navigate_Button();
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton, (Session["FI_AA_MAssetInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton_Top, (Session["FI_AA_MAssetInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Text changed code

        protected void txtRecord_Top_TextChanged(object sender, EventArgs e)
        {
            txtRecord.Text = txtRecord_Top.Text;
        }

        protected void txtRecord_TextChanged(object sender, EventArgs e)
        {
            txtRecord_Top.Text = txtRecord.Text;
        }

        #endregion

        #region Fill_Combo


        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation), objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSearchLevel, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_fi_aa_searchlevel, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_admin_currency, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbRefDocumentType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation, objLogin_Information.LoginLanguageID, true);//Software Subcomponet ID is required

        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet(DataSet Sql_MyDataSet, int varRowCounter)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


            try
            {
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                ViewState["AssetInformationID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_MAssetInformation].Rows[pvarDataSet_RowCounter]["AssetInformationID"].ToString();
                //txtNumberingTypeDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_MAssetInformation].Rows[pvarDataSet_RowCounter]["NumberingSystem"].ToString();
                cmbStatus.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_MAssetInformation].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();
                ViewState["StatusID"] = Convert.ToByte(cmbStatus.SelectedValue);
                txtAssetCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_MAssetInformation].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                txtAssetDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_MAssetInformation].Rows[pvarDataSet_RowCounter]["Description"].ToString();

                dtpCapitalizationDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_MAssetInformation].Rows[pvarDataSet_RowCounter]["CapitalizationDate"]);
                //Set_Calendar_Property(dtpCapitalizationDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_MAssetInformation].Rows[pvarDataSet_RowCounter]["CapitalizationDate"]));
              
                cmbCurrency.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_MAssetInformation].Rows[pvarDataSet_RowCounter]["CurrencyID"].ToString();
                hdfAssetClassID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_MAssetInformation].Rows[pvarDataSet_RowCounter]["AssetClassDefinationID"].ToString();
                txtAssetClassCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_MAssetInformation].Rows[pvarDataSet_RowCounter]["AssetClassDefinationCode"].ToString();
                txtAssetClassDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_MAssetInformation].Rows[pvarDataSet_RowCounter]["AssetClassDefination"].ToString();
                txtNumberingTypeDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_MAssetInformation].Rows[pvarDataSet_RowCounter]["NumberingSystem"].ToString();
                hdfNumberingSystemID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_MAssetInformation].Rows[pvarDataSet_RowCounter]["NumberingSystemID"].ToString();
                //hdfCompanyID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_MAssetInformation].Rows[pvarDataSet_RowCounter]["CompanyID"].ToString();
                //txtCompanyCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_MAssetInformation].Rows[pvarDataSet_RowCounter]["CompanyCode"].ToString();
                //txtCompany.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_MAssetInformation].Rows[pvarDataSet_RowCounter]["Company"].ToString();
                //hdfAssetLocationID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_MAssetInformation].Rows[pvarDataSet_RowCounter]["AssetLocationID"].ToString();
                //txtAssetLocationCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_MAssetInformation].Rows[pvarDataSet_RowCounter]["AssetLocationCode"].ToString();
                //txtAssetLocation.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_MAssetInformation].Rows[pvarDataSet_RowCounter]["AssetLocation"].ToString();
                //txtAssetLocationCode.ReadOnly = true;
                //imgbtnAssetLocation.Enabled = false;
                chkDeactivate.Checked = Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_MAssetInformation].Rows[pvarDataSet_RowCounter]["Deactivate"].ToString());
                chkIsexistingAsset.Checked = Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_MAssetInformation].Rows[pvarDataSet_RowCounter]["IsExistingAsset"].ToString());
                chkIsexistingAsset.Enabled = false;

                //hdfCostCenterID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_MAssetInformation].Rows[pvarDataSet_RowCounter]["CostCenterID"].ToString();
                //txtCostCenterCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_MAssetInformation].Rows[pvarDataSet_RowCounter]["CostCenterCode"].ToString();
                //txtCostCenter.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_MAssetInformation].Rows[pvarDataSet_RowCounter]["CostCenter"].ToString();

                txtRemarks.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_MAssetInformation].Rows[pvarDataSet_RowCounter]["Remark"].ToString();
                Set_Numberingsystem();
                //txtReversalNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_MAssetInformation].Rows[pvarDataSet_RowCounter]["ReversalTransactionNumber"].ToString();
                //if (Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_MAssetInformation].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] == DBNull.Value)
                //{
                //    dtpReversalDate.Text = null;
                //}
                //else
                //{
                //    dtpReversalDate.Text = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_MAssetInformation].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]);
                //}
                //txtReversalRemark.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_MAssetInformation].Rows[pvarDataSet_RowCounter]["ReversalRemark"].ToString();

                Set_Control_Status_Wise();
                ViewState["Set_Edit_Delete_Column_DocumentDetail"] = true;
                ViewState["Set_Edit_Delete_Column_TagDetail"] = true;

                Set_Grid_Value_From_DataSet_Document_Detail(Convert.ToInt32(ViewState["AssetInformationID"]), 0, "", "", objLogin_Information.NullDate, objLogin_Information.NullDate, 0, 0, false, false);
                Set_Grid_Value_From_DataSet_Tag_Detail(Convert.ToInt32(ViewState["AssetInformationID"]), false);

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation)] = null;
                Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation) + BL_Common.Common.Const_Zero_Value_In_String_DataType] = null;
                btnLanguage_Top.Attributes.Remove("onclick");
                btnLanguage.Attributes.Remove("onclick");

                ActivateRelatedButtons();
                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_MAssetInformation].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_MAssetInformation].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session,true, Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_MAssetInformation].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session,true, Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_MAssetInformation].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());
                lblAuthorizedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_MAssetInformation].Rows[pvarDataSet_RowCounter]["AuthorizedBy"].ToString();
                lblAuthorizationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session,true, Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_MAssetInformation].Rows[pvarDataSet_RowCounter]["AuthorizationDate"].ToString());

                txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session,true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session,true, Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_MAssetInformation].Rows.Count.ToString());
                txtRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session,true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session,true, Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_MAssetInformation].Rows.Count.ToString());


            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information_Tag_Detail //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_Tag_Detail(int varAssetInformationID, bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            //BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdAssetTagDetail);
                if (varFromPageLoad == true && varAssetInformationID == 0)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdAssetTagDetail);
                    Session["FI_AA_MAssetInformation_Tag_Detail"] = SQL_MyDataSet_Detail_Information;
                    Session["FI_AA_MAssetInformation_Tag_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varFromPageLoad == false && varAssetInformationID == 0)
                {
                    (Session["FI_AA_MAssetInformation_Tag_Detail"] as DataSet).Tables[0].Rows.Clear();
                    Session["FI_AA_MAssetInformation_Tag_Detail_Original"] = (Session["FI_AA_MAssetInformation_Tag_Detail"] as DataSet).Copy();
                }
                else
                {
                    objWS_Account = new WS_DentaSoft.WS_Account();

                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_Account.FI_AA_MAssetInformation_Search_Detail_Information(0, varAssetInformationID);

                    Session["FI_AA_MAssetInformation_Tag_Detail"] = SQL_MyDataSet_Detail_Information;
                    Session["FI_AA_MAssetInformation_Tag_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
            return returnVal;
        }

        #endregion

        #region Set_Grid_Value_From_DataSet_Tag_Detail//Grid New Code

        private void Set_Grid_Value_From_DataSet_Tag_Detail(int varAssetInformationID, bool varFromClearScreen)
        {
            try
            {
                if (Search_Detail_Information_Tag_Detail(varAssetInformationID, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdAssetTagDetail.DataSource = (DataSet)Session["FI_AA_MAssetInformation_Tag_Detail"];
                    grdAssetTagDetail.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Search_Detail_Information_Document_Detail //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_Document_Detail(int varAssetInformationID, short varRefDocSoftwaresubcomponentID, string varRefDocNoFrom, string varRefDocNoTo, DateTime varRefDocDateFrom, DateTime varRefDocDateTo, decimal varAmountFrom, byte varSearchLevelID, bool varFromPageLoad, bool varFromGetDetail)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            {
                if (varFromPageLoad == true && varAssetInformationID == 0)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdAssetDocumentDetail);
                    Session["FI_AA_MAssetInformation_Document_Detail"] = SQL_MyDataSet_Detail_Information;
                    Session["FI_AA_MAssetInformation_Document_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varAssetInformationID == 0 && varFromPageLoad == false && varFromGetDetail == false)
                {
                    (Session["FI_AA_MAssetInformation_Document_Detail"] as DataSet).Tables[0].Rows.Clear();
                    Session["FI_AA_MAssetInformation_Document_Detail_Original"] = (Session["FI_AA_MAssetInformation_Document_Detail"] as DataSet).Copy();
                }
                else
                {
                    objWS_Account = new WS_DentaSoft.WS_Account();


                    DataRow[] dr;
                    dr = (Session["FI_AA_MAssetInformation_Document_Detail"] as DataSet).Tables[0].Select("RefDocSoftwareSubComponentID =" + cmbRefDocumentType.SelectedValue);

                    returnVal = objWS_Account.FI_AA_MAssetInformation_Search_Detail_Information_Document(0, varAssetInformationID, Convert.ToInt16(cmbRefDocumentType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocumentType.SelectedValue), txtRefDocumentNoFrom.Text, txtRefDocumentNoTo.Text, Convert.ToDateTime(dtpReferenceDocumentDateFrom.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, dtpReferenceDocumentDateFrom.SelectedDate.ToString()))), Convert.ToDateTime(dtpReferenceDocumentDateTo.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, dtpReferenceDocumentDateTo.SelectedDate.ToString()))), Convert.ToDecimal(txtAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAmount.Text), Convert.ToByte(cmbSearchLevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSearchLevel.SelectedValue), varFromGetDetail, (Session["FI_AA_MAssetInformation_Document_Detail"] == null ? null : varFromGetDetail == false ? null : (Session["FI_AA_MAssetInformation_Document_Detail"] as DataSet)), out SQL_MyDataSet_Detail_Information, out SQL_MyDataAdapter);

                    if (returnVal == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        if (varFromGetDetail == true)
                        {
                            (Session["FI_AA_MAssetInformation_Document_Detail"] as DataSet).Tables[0].Merge(SQL_MyDataSet_Detail_Information.Tables[0]);
                        }
                        else
                        {
                            Session["FI_AA_MAssetInformation_Document_Detail"] = SQL_MyDataSet_Detail_Information;
                        }
                    }
                    else
                    {
                        Session["FI_AA_MAssetInformation_Document_Detail"] = SQL_MyDataSet_Detail_Information;
                    }

                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch(Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
            return returnVal;
        }

        #endregion

        #region Set_Grid_Value_From_DataSet_Document_Detail//Grid New Code

        private void Set_Grid_Value_From_DataSet_Document_Detail(int varAssetInformationID, short varRefDocSoftwaresubcomponentID, string varRefDocNoFrom, string varRefDocNoTo, DateTime varRefDocDateFrom, DateTime varRefDocDateTo, decimal varAmountFrom, byte varSearchLevelID, bool varFromPageLoad, bool varFromGetDetail)
        {
            try
            {
                if (Search_Detail_Information_Document_Detail(varAssetInformationID, varRefDocSoftwaresubcomponentID, varRefDocNoFrom, varRefDocNoTo, varRefDocDateFrom, varRefDocDateTo, varAmountFrom, varSearchLevelID, varFromPageLoad, varFromGetDetail) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdAssetDocumentDetail.DataSource = (DataSet)Session["FI_AA_MAssetInformation_Document_Detail"];
                    grdAssetDocumentDetail.DataBind();
                    ViewState["Set_Edit_Delete_Column_DocumentDetail"] = true;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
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
                Sql_MyDataSet = (DataSet)Session["FI_AA_MAssetInformation_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes

                Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_MAssetInformation].Rows[pvarDataSet_RowCounter]["NumberingSystem"] = txtNumberingTypeDescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_MAssetInformation].Rows[pvarDataSet_RowCounter]["Code"] = txtAssetCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_MAssetInformation].Rows[pvarDataSet_RowCounter]["Description"] = txtAssetDescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_MAssetInformation].Rows[pvarDataSet_RowCounter]["CapitalizationDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpCapitalizationDate.SelectedDate.ToString());
                Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_MAssetInformation].Rows[pvarDataSet_RowCounter]["AssetClassDefinationID"] = hdfAssetClassID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_MAssetInformation].Rows[pvarDataSet_RowCounter]["AssetClassDefinationCode"] = txtAssetClassCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_MAssetInformation].Rows[pvarDataSet_RowCounter]["AssetClassDefination"] = txtAssetClassDescription.Text;

                //Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_MAssetInformation].Rows[pvarDataSet_RowCounter]["CostCenterID"] = Convert.ToInt32(hdfCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCostCenterID.Value);
                //Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_MAssetInformation].Rows[pvarDataSet_RowCounter]["CostCenterCode"] = txtCostCenterCode.Text.Trim();
                //Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_MAssetInformation].Rows[pvarDataSet_RowCounter]["CostCenter"] = txtCostCenter.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_MAssetInformation].Rows[pvarDataSet_RowCounter]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
                Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_MAssetInformation].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemarks.Text;
                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["FI_AA_MAssetInformation_DataSet"] = Sql_MyDataSet;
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

        #region Delete_From_DataSet

        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;
            try
            {
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_MAssetInformation].Rows[pvarDataSet_RowCounter].Delete();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                varReturnVal = false;
            }
            return varReturnVal;
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes
                ViewState["AssetInformationID"] = 0;
                //hdfAssetLocationID.Value = "";
                //hdfCompanyID.Value = "";
                hdfNumberingSystemID.Value = "";
                txtNumberingTypeDescription.Text = "";
                txtAssetCode.Text = "";
                txtAssetDescription.Text = "";
                cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                dtpCapitalizationDate.SelectedDate = null;
                hdfAssetClassID.Value = "";
                txtAssetClassCode.Text = "";
                txtAssetClassDescription.Text = "";
                txtNetValue.Text = "";
                txtAssetCost.Text = "";
                //hdfCompanyID.Value = "";
                //txtCompanyCode.Text = "";
                //txtCompany.Text = "";
                //hdfAssetLocationID.Value = "";
                //txtAssetLocationCode.Text = "";
                //txtAssetLocation.Text = "";
                //txtAssetLocationCode.ReadOnly = false;
                //imgbtnAssetLocation.Enabled = true;
                //cmbCurrency.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                chkDeactivate.Checked = false;
                chkIsexistingAsset.Checked = false;
                //chkNonCapitalDocument.Checked = false;
                txtRemarks.Text = "";

                cmbRefDocumentType.Enabled = true;
                cmbSearchLevel.Enabled = false;
                btnGetDetail.Enabled = true;
                txtAmount.ReadOnly = false;
                txtSupplierCode.ReadOnly = false;
                imgbtnSupplier.Enabled = true;
                cmbRefDocumentType.SelectedValue = "";
                hdfSupplierID.Value = "";
                txtSupplierCode.Text = "";
                txtSupplier.Text = "";
                //txtRefDocumentNoFrom.Text = "";
                //txtRefDocumentNoTo.Text = "";
                //dtpReferenceDocumentDateFrom.SelectedDate = "";
                //dtpReferenceDocumentDateTo.SelectedDate = null;

                //cmbSearchLevel.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtAmount.Text = "";
                Set_Numberingsystem();

                //hdfCostCenterID.Value = "";
                //txtCostCenterCode.Text = "";
                //txtCostCenter.Text = "";
                
                //Set_Calendar_Property(dtpCapitalizationDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(dtpReferenceDocumentDateFrom, objLogin_Information.ServerDate);
                //Set_Calendar_Property(dtpReferenceDocumentDateTo, objLogin_Information.ServerDate);
                

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";
                lblAuthorizedBy.Text = "";
                lblAuthorizationDate.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";
                lblRecord_Top.Text = "";
                txtRecord_Top.Text = "";

                ViewState["Set_Edit_Delete_Column_DocumentDetail"] = true;
                ViewState["Set_Edit_Delete_Column_TagDetail"] = true;
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                ViewState["StatusID"] = 0;
                ViewState["Search_From_TextChange"] = false;
                ActivateRelatedButtons();
                Set_Grid_Value_From_DataSet_Tag_Detail(Convert.ToInt32(ViewState["AssetInformationID"]), false);
                Set_Grid_Value_From_DataSet_Document_Detail(Convert.ToInt32(ViewState["AssetInformationID"]), 0, "", "", objLogin_Information.NullDate, objLogin_Information.NullDate, 0, 0, false, false);
                //Grid New Code
                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {

                    Set_Default_Values();
                }
                Grid_Data_Replace_RefDoc_Wise();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();


                Session["FI_AA_MAssetInformation_DataAdapter"] = null;
                Session["FI_AA_MAssetInformation_DataSet"] = null;

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation)] = null;
                Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation) + BL_Common.Common.Const_Zero_Value_In_String_DataType] = null;
                btnLanguage_Top.Attributes.Remove("onclick");
                btnLanguage.Attributes.Remove("onclick");

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr,cmbStatus);

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        protected void Set_Default_Values()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            dtpCapitalizationDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            //Set_Calendar_Property(dtpCapitalizationDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
       
            cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
            cmbCurrency.SelectedValue = Convert.ToString(objLogin_Information.LocalCurrencyID);
            cmbRefDocumentType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_softwaresubcomponent_refdoctype);
            cmbSearchLevel.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation, BL_Common.Common.Enum_SoftwareSubComponent.Auto_fi_aa_searchlevel);
            cmbSearchLevel.Enabled = false;
        }

        public void Set_Numberingsystem()
        {
            if (hdfNumberingSystemID.Value != "" && hdfNumberingSystemID.Value != "0")
            {
                if (Convert.ToInt32(hdfNumberingSystemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfNumberingSystemID.Value) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingType.Manual))
                {
                    ViewState["AutomaticNumberingSystem"] = false;
                    rqfvAssetCode.Enabled = true;

                }
                else
                {
                    ViewState["AutomaticNumberingSystem"] = true;
                    rqfvAssetCode.Enabled = false;

                }
            }
            else
            {
                ViewState["AutomaticNumberingSystem"] = false;
                rqfvAssetCode.Enabled = true;
            }
        }

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False",null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation, txtAssetCode, txtAssetCode.ID, imgbtnAssetCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MAssetClassDefination, txtAssetClassCode, txtAssetClassCode.ID, imgbtnAssetClassCode.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_MCompany, txtCompanyCode, txtCompanyCode.ID, imgbtnCompanyCode.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetLocation, txtAssetLocationCode, txtAssetLocationCode.ID, imgbtnAssetLocation.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtSupplierCode, txtSupplierCode.ID, imgbtnSupplier.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment, txtRefDocumentNoFrom, txtRefDocumentNoFrom.ID, imgbtnRefDocumentNoFrom.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment, txtRefDocumentNoTo, txtRefDocumentNoTo.ID, imgbtnRefDocumentNoTo.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Controlling, BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter, txtCostCenterCode, txtCostCenterCode.ID, imgbtnCostCenter.ID, "", 0, "");
        }

        #endregion

        //protected void Set_MultiLanguage_Attribute()
        //{

        //    if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse)))
        //    {
        //        btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation) + ",'" + ViewState["AssetInformationID"].ToString() + "',0,0,true, '" + Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent_Functions.SundryReceipt_ReversalRemark) + "')");
        //        btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation) + ",'" + ViewState["AssetInformationID"].ToString() + "',0,0,true, '" + Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent_Functions.SundryReceipt_ReversalRemark) + "')");
        //    }
        //    else
        //    {
        //        btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation) + ",'" + ViewState["AssetInformationID"].ToString() + "',0,0,true,0)");
        //        btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation) + ",'" + ViewState["AssetInformationID"].ToString() + "',0,0,true,0)");
        //    }
        //}

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            byte varSituationID = (byte)BL_Common.Common.Enum_SituationID.None;

            //if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse)))
            //{
            //    ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation) + ",'" + ViewState["AssetInformationID"].ToString() + "',0,0,true, '" + Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent_Functions.SundryReceipt_ReversalRemark) + "')", true);
            //}
            //else
            //{
            //    ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation) + ",'" + ViewState["AssetInformationID"].ToString() + "',0,0,true,0)", true);
            //}
            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation) + ",'" + ViewState["AssetInformationID"].ToString() + "',0,0,true," + varSituationID + ")", true);
        }



        protected void Set_Focus_To_Next_Control(object sender)
        {
            if (sender == txtAssetClassCode)
            {
                if (txtAssetClassCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetClassCode);
                }

                else if (txtAssetCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetCode);
                }
                else if (txtAssetDescription.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetDescription);
                }
                else if (dtpCapitalizationDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpCapitalizationDate);
                }
                //else if (txtCompanyCode.Text == "")
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                //}
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemarks);
                }

            }

            else if (sender == txtAssetCode)
            {
                if (txtAssetCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetCode);
                }
                else if (txtAssetDescription.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetDescription);
                }
                else if (dtpCapitalizationDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpCapitalizationDate);
                }
                //else if (txtCompanyCode.Text == "")
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                //}
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemarks);
                }
            }
            else if (sender == dtpCapitalizationDate)
            {
                if (dtpCapitalizationDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpCapitalizationDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == cmbRefDocumentType)
            {
                if (cmbRefDocumentType.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocumentType);
                }
                else if (txtSupplierCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                }
                else if (txtRefDocumentNoFrom.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocumentNoFrom);
                }
                else if (txtRefDocumentNoTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocumentNoTo);
                }
                //else if (cmbSearchLevel.SelectedValue == "")
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSearchLevel);
                //}
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAmount);

                }

            }
            else if (sender == txtSupplierCode)
            {
                if (txtSupplierCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                }
                else if (txtRefDocumentNoFrom.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocumentNoFrom);
                }
                else if (txtRefDocumentNoTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocumentNoTo);
                }
                //else if (cmbSearchLevel.SelectedValue == "")
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSearchLevel);
                //}
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAmount);

                }
            }
            else if (sender == txtRefDocumentNoFrom)
            {
                if (txtRefDocumentNoFrom.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocumentNoFrom);
                }
                else if (txtRefDocumentNoTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocumentNoTo);
                }
                //else if (cmbSearchLevel.SelectedValue == "")
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSearchLevel);
                //}
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAmount);

                }
            }
            else if (sender == txtRefDocumentNoTo)
            {
                if (txtRefDocumentNoTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocumentNoTo);
                }
                //else if (cmbSearchLevel.SelectedValue == "")
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSearchLevel);
                //}
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAmount);

                }
            }
            else if (sender == dtpReferenceDocumentDateFrom)
            {
                if (dtpReferenceDocumentDateFrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReferenceDocumentDateFrom);
                }
                else if (dtpReferenceDocumentDateTo.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReferenceDocumentDateTo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == dtpReferenceDocumentDateTo)
            {
                if (dtpReferenceDocumentDateTo.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReferenceDocumentDateTo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemarks);
            }
        }

        #region Grid_Data_Replace_RefDoc_Wise

        protected void Grid_Data_Replace_RefDoc_Wise()
        {
            short enumSoftwareSubComponent = Convert.ToInt16(cmbRefDocumentType.SelectedValue);

            if ((cmbRefDocumentType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocumentType.SelectedValue) != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                txtRefDocumentNoFrom.ReadOnly = false;
                imgbtnRefDocumentNoFrom.Enabled = true;
                txtRefDocumentNoTo.ReadOnly = false;
                imgbtnRefDocumentNoTo.Enabled = true;
                dtpReferenceDocumentDateFrom.Enabled = true;
                dtpReferenceDocumentDateTo.Enabled = true;
                txtRefDocumentNoFrom.Text = "";
                txtRefDocumentNoTo.Text = "";
                dtpReferenceDocumentDateFrom.SelectedDate = null;
                dtpReferenceDocumentDateTo.SelectedDate = null;
                //Set_Grid_Column_RefDocTypeWise();

            }
            else
            {
                txtRefDocumentNoFrom.ReadOnly = true;
                imgbtnRefDocumentNoFrom.Enabled = false;
                txtRefDocumentNoTo.ReadOnly = true;
                imgbtnRefDocumentNoTo.Enabled = false;
                dtpReferenceDocumentDateFrom.Enabled = false;
                dtpReferenceDocumentDateTo.Enabled = false;
                txtRefDocumentNoFrom.Text = "";
                txtRefDocumentNoTo.Text = "";
                dtpReferenceDocumentDateFrom.SelectedDate = null;
                dtpReferenceDocumentDateTo.SelectedDate = null;
                //Set_Grid_Column_RefDocTypeWise();

            }

            switch (enumSoftwareSubComponent)
            {

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SupplierDirectInvoice_NonItemBased:

                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, txtRefDocumentNoFrom, txtRefDocumentNoFrom.ID, imgbtnRefDocumentNoFrom.ID, "", 0, "");
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, txtRefDocumentNoTo, txtRefDocumentNoTo.ID, imgbtnRefDocumentNoTo.ID, "", 0, "");

                    break;

                //case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice:

                //    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, txtRefDocumentNoFrom, txtRefDocumentNoFrom.ID, imgbtnRefDocumentNoFrom.ID, "", 0, "");
                //    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, txtRefDocumentNoTo, txtRefDocumentNoTo.ID, imgbtnRefDocumentNoTo.ID, "", 0, "");

                //    break;


                //case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice:

                //    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, txtRefDocumentNoFrom, txtRefDocumentNoFrom.ID, imgbtnRefDocumentNoFrom.ID, "", 0, "");
                //    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, txtRefDocumentNoTo, txtRefDocumentNoTo.ID, imgbtnRefDocumentNoTo.ID, "", 0, "");

                //    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance:

                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance, txtRefDocumentNoFrom, txtRefDocumentNoFrom.ID, imgbtnRefDocumentNoFrom.ID, "", 0, "");
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance, txtRefDocumentNoTo, txtRefDocumentNoTo.ID, imgbtnRefDocumentNoTo.ID, "", 0, "");

                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment:

                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment, txtRefDocumentNoFrom, txtRefDocumentNoFrom.ID, imgbtnRefDocumentNoFrom.ID, "", 0, "");
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment, txtRefDocumentNoTo, txtRefDocumentNoTo.ID, imgbtnRefDocumentNoTo.ID, "", 0, "");
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDeposit:

                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDeposit, txtRefDocumentNoFrom, txtRefDocumentNoFrom.ID, imgbtnRefDocumentNoFrom.ID, "", 0, "");
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDeposit, txtRefDocumentNoTo, txtRefDocumentNoTo.ID, imgbtnRefDocumentNoTo.ID, "", 0, "");

                    break;


            }


        }
        #endregion

        private void Set_Grid_Column_RefDocTypeWise()
        {
            if (grdAssetDocumentDetail.Items.Count != 0)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                BL_Common.Error_Message.ShowConfirm((Session["FI_AA_MAssetInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack"] = true;

                ViewState["RefDocNoFrom_Old"] = txtRefDocumentNoFrom.Text;
                ViewState["RefDocNoTo_Old"] = txtRefDocumentNoTo.Text;
                ViewState["SupplierID_Old"] = hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value;
                ViewState["SupplierCode_Old"] = txtSupplierCode.Text;
                ViewState["Supplier_Old"] = txtSupplier.Text;
                ViewState["ReferenceDocumentDateFrom_Old"] = dtpReferenceDocumentDateFrom.SelectedDate == null ? objLogin_Information.NullDate.ToShortDateString() : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, dtpReferenceDocumentDateFrom.SelectedDate.ToString());
                ViewState["ReferenceDocumentDateTo_Old"] = dtpReferenceDocumentDateTo.SelectedDate == null ? objLogin_Information.NullDate.ToShortDateString() : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, dtpReferenceDocumentDateTo.SelectedDate.ToString());

                return;
            }
            else
            {
                ViewState["RefDocType_Old"] = cmbRefDocumentType.SelectedValue;
            }
        }

        #region Set_Control_Status_Wise
        protected void Set_Control_Status_Wise()
        {
            if (Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize))
            {
                cmbRefDocumentType.Enabled = false;
                txtRefDocumentNoFrom.ReadOnly = true;
                imgbtnRefDocumentNoFrom.Enabled = false;
                txtRefDocumentNoTo.ReadOnly = true;
                imgbtnRefDocumentNoTo.Enabled = false;
                dtpReferenceDocumentDateFrom.Enabled = false;
                dtpReferenceDocumentDateTo.Enabled = false;
                txtRefDocumentNoFrom.Text = "";
                txtRefDocumentNoTo.Text = "";
                btnGetDetail.Enabled = false;
                txtAmount.ReadOnly = true;
                txtSupplierCode.ReadOnly = true;
                imgbtnSupplier.Enabled = false;

            }
            else
            {


                cmbRefDocumentType.Enabled = true;
                txtRefDocumentNoFrom.ReadOnly = false;
                imgbtnRefDocumentNoFrom.Enabled = true;
                txtRefDocumentNoTo.ReadOnly = false;
                imgbtnRefDocumentNoTo.Enabled = true;
                dtpReferenceDocumentDateFrom.Enabled = true;
                dtpReferenceDocumentDateTo.Enabled = true;
                txtRefDocumentNoFrom.Text = "";
                txtRefDocumentNoTo.Text = "";
                btnGetDetail.Enabled = true;
                txtAmount.ReadOnly = false;
                txtSupplierCode.ReadOnly = false;
                imgbtnSupplier.Enabled = true;


            }
        }

        #endregion

        protected void txtRefDocumentNoFrom_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            short enumSoftwareSubComponent = Convert.ToInt16(cmbRefDocumentType.SelectedValue);
            DataRow My_DataRow = null;

            switch (enumSoftwareSubComponent)
            {
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SupplierDirectInvoice_ItemBased:

                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, txtRefDocumentNoFrom.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocumentNoFrom.ID, out My_DataRow,
                    objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginWarehouseID, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.SupplierDirectInvoice_ItemBased, BL_Common.Common.Enum_Common_Status.Authorize, txtRefDocumentNoFrom.Text.Trim(), true, BL_Common.Common.Enum_SituationID.None);

                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SupplierDirectInvoice_NonItemBased:

                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, txtRefDocumentNoFrom.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocumentNoFrom.ID, out My_DataRow,
                        (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginWarehouseID, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.SupplierDirectInvoice_NonItemBased, BL_Common.Common.Enum_Common_Status.Authorize, txtRefDocumentNoFrom.Text.Trim(), 0, Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), "", true, BL_Common.Common.Enum_SituationID.Three);

                    break;


                //case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice:

                //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, txtRefDocumentNoFrom.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocumentNoFrom.ID, out My_DataRow,
                //    objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginWarehouseID, 0, 0, BL_Common.Common.Enum_Common_Status.Authorize, txtRefDocumentNoFrom.Text.Trim(), true, BL_Common.Common.Enum_SituationID.None);

                //    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment:

                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment, txtRefDocumentNoFrom.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocumentNoFrom.ID, out My_DataRow,
                    objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, 0, BL_Common.Common.Enum_Common_Status.Authorize, txtRefDocumentNoFrom.Text.Trim(), BL_Common.Common.Enum_SituationID.Three);

                    break;

                //case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance:

                //    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance, txtRefDocumentNoFrom, txtRefDocumentNoFrom.ID, imgbtnRefDocumentNo.ID, "", 0, "");
                //    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance, txtRefDocumentNoTo, txtRefDocumentNoTo.ID, imgbtnRefDocumentNoTo.ID, "", 0, "");

                //    break;

                //case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDeposit:

                //    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDeposit, txtRefDocumentNoFrom, txtRefDocumentNoFrom.ID, imgbtnRefDocumentNo.ID, "", 0, "");
                //    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDeposit, txtRefDocumentNoTo, txtRefDocumentNoTo.ID, imgbtnRefDocumentNoTo.ID, "", 0, "");

                //    break;

            }

            txtRefDocumentNoFrom.Text = My_DataRow["Transactionnumber"].ToString();
            if (Convert.ToString(My_DataRow["Transactiondate"]) != "")
            {
                dtpReferenceDocumentDateFrom.SelectedDate = Convert.ToDateTime(My_DataRow["Transactiondate"]);
            }
            ViewState["ImageButtonClicked"] = false;
            if (txtRefDocumentNoFrom.Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocumentNoFrom);
                txtRefDocumentNoFrom.Text = "";
                dtpReferenceDocumentDateFrom.SelectedDate = null;
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocumentNoTo);
            }


        }

        protected void txtRefDocumentNoTo_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            short enumSoftwareSubComponent = Convert.ToInt16(cmbRefDocumentType.SelectedValue);
            DataRow My_DataRow = null;


            switch (enumSoftwareSubComponent)
            {
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SupplierDirectInvoice_ItemBased:

                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, txtRefDocumentNoTo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocumentNoTo.ID, out My_DataRow,
                     objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginWarehouseID, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.SupplierDirectInvoice_ItemBased, BL_Common.Common.Enum_Common_Status.Authorize, txtRefDocumentNoTo.Text.Trim(), true, BL_Common.Common.Enum_SituationID.None);

                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SupplierDirectInvoice_NonItemBased:

                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, txtRefDocumentNoTo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocumentNoTo.ID, out My_DataRow,
                     (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginWarehouseID, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.SupplierDirectInvoice_NonItemBased, BL_Common.Common.Enum_Common_Status.Authorize, txtRefDocumentNoTo.Text.Trim(), 0, Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), "", true, BL_Common.Common.Enum_SituationID.Three);
                    //objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.SupplierDirectInvoice_NonItemBased, BL_Common.Common.Enum_Common_Status.Authorize, txtRefDocumentNoTo.Text.Trim(), true, BL_Common.Common.Enum_SituationID.None);

                    break;


                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice:

                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, txtRefDocumentNoTo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocumentNoTo.ID, out My_DataRow,
                     objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginWarehouseID, 0, 0, BL_Common.Common.Enum_Common_Status.Authorize, txtRefDocumentNoTo.Text.Trim(), true, BL_Common.Common.Enum_SituationID.None);

                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment:

                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment, txtRefDocumentNoTo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocumentNoTo.ID, out My_DataRow,
                    objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, 0, BL_Common.Common.Enum_Common_Status.Authorize, txtRefDocumentNoTo.Text.Trim(), BL_Common.Common.Enum_SituationID.Three);

                    break;

                //case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance:

                //    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance, txtRefDocumentNoFrom, txtRefDocumentNoFrom.ID, imgbtnRefDocumentNo.ID, "", 0, "");
                //    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance, txtRefDocumentNoTo, txtRefDocumentNoTo.ID, imgbtnRefDocumentNoTo.ID, "", 0, "");

                //    break;

                //case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDeposit:

                //    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDeposit, txtRefDocumentNoFrom, txtRefDocumentNoFrom.ID, imgbtnRefDocumentNo.ID, "", 0, "");
                //    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDeposit, txtRefDocumentNoTo, txtRefDocumentNoTo.ID, imgbtnRefDocumentNoTo.ID, "", 0, "");

                //    break;


            }
            txtRefDocumentNoTo.Text = My_DataRow["Transactionnumber"].ToString();
            if (Convert.ToString(My_DataRow["Transactiondate"]) != "")
            {
                dtpReferenceDocumentDateTo.SelectedDate = Convert.ToDateTime(My_DataRow["Transactiondate"]);
            }
            ViewState["ImageButtonClicked"] = false;
            if (txtRefDocumentNoTo.Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocumentNoTo);
                txtRefDocumentNoTo.Text = "";
                dtpReferenceDocumentDateTo.SelectedDate = null;
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAmount);
            }

        }

        protected void cmbRefDocumentType_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            ViewState["RefDocType_Old"] = e.OldValue;
            Grid_Data_Replace_RefDoc_Wise();
            //
        }

        protected void cmbStatus_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            //if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse)))
            //{
            //    pnlReversalInfo.Enabled = true;
            //}
            //else
            //{
            //    pnlReversalInfo.Enabled = false;
            //}
            btnLanguage_Top.Attributes.Remove("onclick");
            btnLanguage.Attributes.Remove("onclick");

        }

        private void ActivateRelatedButtons()
        {

            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                lnkbtnUploadDocument.Enabled = true;
                lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_ScanDocument('" + Convert.ToInt32(ViewState["AssetInformationID"]) + "','" + Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType) + "'," + (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation + "," + 0 + ")");
            }
            else
            {
                lnkbtnUploadDocument.Enabled = false;
                lnkbtnUploadDocument.Attributes.Remove("OnClick");
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            if (!Page.IsPostBack)
            {
                //objWS_Account = new MetaCube.WebRef_Admin.WS_Account();
                objWS_Account = new WS_DentaSoft.WS_Account();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_Account.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation,objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["FI_AA_MAssetInformation_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, (Session["FI_AA_MAssetInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmMAssetInformation);

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation, hlnkHelp);
                    Set_Validator_Error_Message();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Fill_Combo();
                    Set_Default_Values();

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["AssetInformationID"] = 0;
                    ViewState["StatusID"] = cmbStatus.SelectedValue;
                    ViewState["Set_Edit_Delete_Column_TagDetail"] = true;
                    ViewState["Set_Edit_Delete_Column_DocumentDetail"] = true;

                    ActivateRelatedButtons();
                    Set_Grid_Value_From_DataSet_Document_Detail(Convert.ToInt32(ViewState["AssetInformationID"]), 0, "", "", objLogin_Information.NullDate, objLogin_Information.NullDate, 0, 0, true, false);
                    Set_Grid_Value_From_DataSet_Tag_Detail(Convert.ToInt32(ViewState["AssetInformationID"]), true);
                    //Grid New Code

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        if (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                        {
                            grdAssetTagDetail.Columns[pconst_grdAssetTagDetail_ColIndex_TagDescription1].Visible = true;
                            grdAssetTagDetail.Columns[pconst_grdAssetTagDetail_ColIndex_RefDocNumber1].Visible = true;
                            grdAssetTagDetail.Columns[pconst_grdAssetTagDetail_ColIndex_Manufacture1].Visible = true;
                            grdAssetTagDetail.Columns[pconst_grdAssetTagDetail_ColIndex_BarCodeNumber1].Visible = true;
                            grdAssetTagDetail.Columns[pconst_grdAssetTagDetail_ColIndex_AssetSerialNumber1].Visible = true;
                            grdAssetTagDetail.Columns[pconst_grdAssetTagDetail_ColIndex_WarrentyNumber1].Visible = true;
                            grdAssetTagDetail.Columns[pconst_grdAssetTagDetail_ColIndex_Model1].Visible = true;
                            grdAssetTagDetail.Columns[pconst_grdAssetTagDetail_ColIndex_Remark1].Visible = true;
                            grdAssetTagDetail.Columns[pconst_grdAssetTagDetail_ColIndex_Language].Visible = false;
                        }
                        else
                        {
                            grdAssetTagDetail.Columns[pconst_grdAssetTagDetail_ColIndex_TagDescription1].Visible = false;
                            grdAssetTagDetail.Columns[pconst_grdAssetTagDetail_ColIndex_RefDocNumber1].Visible = false;
                            grdAssetTagDetail.Columns[pconst_grdAssetTagDetail_ColIndex_Manufacture1].Visible = false;
                            grdAssetTagDetail.Columns[pconst_grdAssetTagDetail_ColIndex_BarCodeNumber1].Visible = false;
                            grdAssetTagDetail.Columns[pconst_grdAssetTagDetail_ColIndex_AssetSerialNumber1].Visible = false;
                            grdAssetTagDetail.Columns[pconst_grdAssetTagDetail_ColIndex_WarrentyNumber1].Visible = false;
                            grdAssetTagDetail.Columns[pconst_grdAssetTagDetail_ColIndex_Model1].Visible = false;
                            grdAssetTagDetail.Columns[pconst_grdAssetTagDetail_ColIndex_Remark1].Visible = false;
                            grdAssetTagDetail.Columns[pconst_grdAssetTagDetail_ColIndex_Language].Visible = true;
                            grdAssetTagDetail.Columns[pconst_grdAssetTagDetail_ColIndex_TagDescription1].UniqueName = pconst_grdAssetTagDetail_TagDescription1.Remove(pconst_grdAssetTagDetail_TagDescription1.Length - 1);
                        }

                    }
                    else
                    {
                        grdAssetTagDetail.Columns[pconst_grdAssetTagDetail_ColIndex_TagDescription1].Visible = false;
                        grdAssetTagDetail.Columns[pconst_grdAssetTagDetail_ColIndex_RefDocNumber1].Visible = false;
                        grdAssetTagDetail.Columns[pconst_grdAssetTagDetail_ColIndex_Manufacture1].Visible = false;
                        grdAssetTagDetail.Columns[pconst_grdAssetTagDetail_ColIndex_BarCodeNumber1].Visible = false;
                        grdAssetTagDetail.Columns[pconst_grdAssetTagDetail_ColIndex_AssetSerialNumber1].Visible = false;
                        grdAssetTagDetail.Columns[pconst_grdAssetTagDetail_ColIndex_WarrentyNumber1].Visible = false;
                        grdAssetTagDetail.Columns[pconst_grdAssetTagDetail_ColIndex_Model1].Visible = false;
                        grdAssetTagDetail.Columns[pconst_grdAssetTagDetail_ColIndex_Remark1].Visible = false;
                        grdAssetTagDetail.Columns[pconst_grdAssetTagDetail_ColIndex_Language].Visible = true;
                        grdAssetTagDetail.Columns[pconst_grdAssetTagDetail_ColIndex_TagDescription1].UniqueName = pconst_grdAssetTagDetail_TagDescription1.Remove(pconst_grdAssetTagDetail_TagDescription1.Length - 1);

                    }
                    Set_Operation_Button();

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetClassCode);
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();



                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetClassCode);
                }
                finally
                {
                    objWS_Account = null;
                }
            }
        }

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            ReportDocument myReportDocument = new ReportDocument();
            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_acc_MAsset_Information.rpt"));
            if (objWS_Report.Asset_Information(Session, this, myReportDocument,
                0, "", "",
                0, "", "",
                0, "", "",
                0, "", "",
                0, "",
                Convert.ToByte(BL_Common.Common.Enum_Auto_Common_GroupBy.Asset_class),
                "", 0, "",
                objLogin_Information.NullDate, objLogin_Information.NullDate,
                true) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                return;
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    //    //Merge_Detail_DataSet();
                    int varAssetInformationID = 0;
                    string varAssetInformationCode = "";
                    int varError_Number = 0;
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
                                    }
                                }
                                else
                                {
                                    varError_Number = Insert_Record(false, out varAssetInformationID, out varAssetInformationCode);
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
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                }

                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Reverse:
                            {
                                Reverse_Record(sender);
                            }
                            break;

                        case (byte)BL_Common.Common.Enum_Common_Status.Canceled:
                            {
                                Cancel_Record();
                            }
                            break;
                    }
                }
            }
        }

        protected void btnSaveAndAuthorize_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    int varError_Number = 0;
                    int varAssetInformationID = 0;
                    string varAssetInformationCode = "";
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
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                }
                            }
                            else
                            {

                                varError_Number = Insert_Record(true, out varAssetInformationID, out varAssetInformationCode);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + varAssetInformationCode;
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Fail]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                }
                            }
                            break;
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
                //*** Screen wise changes for parameter
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_Account.FI_AA_MAssetInformation_Search(0, 0, 0, txtAssetCode.Text.Trim(), "", objLogin_Information.NullDate, false, false, "", true, out Sql_MyDataSet, out SQL_MyDataAdapter);
                }
                else
                {
                    SearchResult = objWS_Account.FI_AA_MAssetInformation_Search(0, Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue), 
                        Convert.ToInt32(hdfAssetClassID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAssetClassID.Value),
                        txtAssetCode.Text.Trim(), txtAssetDescription.Text.Trim(), Convert.ToDateTime(dtpCapitalizationDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpCapitalizationDate.SelectedDate.ToString()))),
                        Convert.ToBoolean(chkDeactivate.Checked), true,  txtRemarks.Text.Trim(), true, out Sql_MyDataSet, out SQL_MyDataAdapter);
                }
                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["FI_AA_MAssetInformation_DataSet"] = Sql_MyDataSet;
                    Session["FI_AA_MAssetInformation_DataSet_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet((Session["FI_AA_MAssetInformation_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
                    Set_Operation_Button();
                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session,true, Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_MAssetInformation].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSearch);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSearch);
            }
            finally
            {
                objWS_Account = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        #region Insert_Record

        private int Insert_Record(bool varFromAuthorized, out int varAssetInformationID, out string varAssetInformationCode)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();
            varAssetInformationCode = "";
            varAssetInformationID = 0;
            int varError_Number = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {

                //*** Screen wise changes for parameters
                varError_Number = objWS_Account.FI_AA_MAssetInformation_Insert(Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue), 
                    Convert.ToInt32(hdfAssetClassID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAssetClassID.Value), 
                    txtAssetCode.Text.Trim(), txtAssetDescription.Text.Trim(), Convert.ToInt32(hdfNumberingSystemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfNumberingSystemID.Value),
                     Convert.ToDateTime(dtpCapitalizationDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpCapitalizationDate.SelectedDate.ToString()))), 
                    Convert.ToBoolean(chkDeactivate.Checked), false, Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                    //Convert.ToInt32(hdfCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCostCenterID.Value),
                    txtRemarks.Text.Trim(), Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]), (Session["FI_AA_MAssetInformation_Document_Detail"] as DataSet), (Session["FI_AA_MAssetInformation_Tag_Detail"] as DataSet), ((Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation) + BL_Common.Common.Const_Zero_Value_In_String_DataType] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation) + BL_Common.Common.Const_Zero_Value_In_String_DataType] as DataSet)), ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation)] as DataSet).Copy()), varFromAuthorized, out varAssetInformationCode, out varAssetInformationID);


                //$$$ If insert into database is sucessful
                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                        // Update_Into_DataSet();
                    }
                    ViewState["FromAuthorized"] = varFromAuthorized;
                    ViewState["AssetInformationCode"] = varAssetInformationCode;
                    BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Additional_Info]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                    ViewState["ConfirmationPostBack_Save"] = true;
                }
                //$$$ If insert into database is not sucessful
                else
                {
                    //$$$ If Unique Key Violation 
                    if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    }
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    }
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
            }
            catch (Exception ex)
            {
                varError_Number = -1;
                ajxmngr.Alert(ex.Message);
                
               // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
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
            Sql_MyDataSet = (Session["FI_AA_MAssetInformation_DataSet"] as DataSet);
            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
            try
            {
                // varError_Number = objWS_HR.HR_MPayScale_Update(BL_Common.Common.Enum_SoftwareSubComponent.HR_MPayScale, objLogin_Information.LoginLanguageID, (int)Sql_MyDataSet.Tables[pconstDataSet_Table_PayScale].Rows[pvarDataSet_RowCounter]["PayScaleID"], Convert.ToInt32(hdfParentPayscaleID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentPayscaleID.Value), txtCode.Text.Trim(), txtDescription.Text.Trim(), chkDeactivate.Checked, Convert.ToByte(cmbCurrency.SelectedValue), Convert.ToDateTime(dtpNewEffectiveFrom.Text), objLogin_Information.NullDate).ToShortDateString(), txtParticulars.Text.Trim(), objLogin_Information.LoginUserID, Session["HR_MPayScale_MScaleDetail"] as DataSet, (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MPayScale)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MPayScale)] as DataSet).Copy(), (bool)ViewState["AutomaticNumberingSystem"], varFromAuthorized);
                varError_Number = objWS_Account.FI_AA_MAssetInformation_Update(Convert.ToInt32(ViewState["AssetInformationID"]), Convert.ToInt32(hdfAssetClassID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAssetClassID.Value),
                    txtAssetCode.Text.Trim(), txtAssetDescription.Text.Trim(), Convert.ToDateTime(dtpCapitalizationDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpCapitalizationDate.SelectedDate.ToString()))), 
                    Convert.ToBoolean(chkDeactivate.Checked), Convert.ToBoolean(chkIsexistingAsset.Checked), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), 
                    //Convert.ToInt32(hdfCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCostCenterID.Value),
                    txtRemarks.Text.Trim(), Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]), varFromAuthorized, (Session["FI_AA_MAssetInformation_Document_Detail"] as DataSet), (Session["FI_AA_MAssetInformation_Tag_Detail"] as DataSet), ((Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation) + BL_Common.Common.Const_Zero_Value_In_String_DataType] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation) + BL_Common.Common.Const_Zero_Value_In_String_DataType] as DataSet)), ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation)] as DataSet).Copy()));

                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    //$$$ If insert into dataset is sucessful
                    if (Update_Into_DataSet())
                    {

                        Set_Control_Value_From_DataSet(Sql_MyDataSet, pvarDataSet_RowCounter);
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                    }
                    //$$$ If update into dataset is not sucessful
                    else
                    {
                        Clear_Page_Control();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                    }
                    Set_Operation_Button();
                }
                else
                {
                    //$$$ If Unique Key Violation 
                    if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                    }
                    //$$$ If Other than Unique Key Violation 
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                    }
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
            }
            catch (Exception ex)
            {
                
                varError_Number = -1;
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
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
            DataSet Sql_MyDataSet = new DataSet();
            Sql_MyDataSet = (Session["FI_AA_MAssetInformation_DataSet"] as DataSet);
            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation, Convert.ToInt32(ViewState["AssetInformationID"]), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), 0, false, 0, null, null) == 0)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelSuccessful]["Description"].ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                if (Update_Into_DataSet())
                {

                    Set_Control_Value_From_DataSet(Sql_MyDataSet, pvarDataSet_RowCounter);
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                }
                else
                {
                    Clear_Page_Control();
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                }
                Set_Operation_Button();
            }
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
        }

        #endregion

        #region Reverse_Record
        protected void Reverse_Record(object sender)
        {
            ////BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            ////objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ////string varOutputReversalTransactionNumber = "";
            ////int varError_Number = 0;
            ////varError_Number = BL_Common.Form_Common_Method.Update_Record_Status_Reverse(Session,0, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation_Reversal, 0, Convert.ToInt32(ViewState["AssetInformationID"]), 0, 0, 0, "", Convert.ToDateTime(dtpReversalDate.Text == "" ? objLogin_Information.NullDate).ToShortDateString() : dtpReversalDate.Text), txtReversalRemark.Text.Trim(), true, out varOutputReversalTransactionNumber, null, ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation)] as DataSet)));
            ////if (varError_Number == 0)
            ////{
            ////    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReversedSuccessfully]["Description"].ToString();
            ////    ViewState["StatusID"] = cmbStatus.SelectedValue;
            ////    Set_Operation_Button();
            ////}

            ////else
            ////{
            ////    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReversedFailed]["Description"].ToString());
            ////}
            ////BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
        }
        #endregion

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
            //        Sql_MyDataSet = (DataSet)Session["FI_AA_MAssetInformation_DataSet"];

            //        pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
            //        int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_MAssetInformation].Rows.Count;

            //        int varDeletedAssetInformationID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_MAssetInformation].Rows[pvarDataSet_RowCounter]["AssetInformationID"];
            //        int varReferenceID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_MAssetInformation].Rows[pvarDataSet_RowCounter]["ReferenceID"];

            //        //$$$ If delete from dataset is successful
            //        if (Delete_From_DataSet(Sql_MyDataSet))
            //        {
            //            //*** Screen wise changes for parameter
            //            varError_Number = objWS_Account.FI_AA_MAssetInformation_Delete(varDeletedAssetInformationID);

            //            //$$$ If delete from database is successful
            //            if (varError_Number == 0)
            //            {
            //                Sql_MyDataSet.AcceptChanges();
            //                Session["FI_AA_MAssetInformation_DataSet"] = Sql_MyDataSet;

            //                //$$$ If only one record was present and that was deleted suceessfully.
            //                if ((varTotalCount == 1) && (pvarDataSet_RowCounter == BL_Common.Common.Const_On_First_Record))
            //                {
            //                    Clear_Page_Control();
            //                    Set_Operation_Button();
            //                }
            //                else
            //                {
            //                    //$$$ If last record was deleted and that was deleted suceessfully.
            //                    if (varTotalCount == (pvarDataSet_RowCounter + 1))
            //                    {
            //                        ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
            //                    }
            //                    //Set_Control_Value_From_DataSet();
            //                    Set_Navigate_Button();

            //                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
            //                }
            //            }
            //            //$$$ If delete from database is not successful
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
            //        //$$$ If delete from dataset is not successful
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

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {

            try
            {
                ViewState["DataSet_RowCounter"] = (Convert.ToInt32(ViewState["DataSet_RowCounter"]) - 1);

                Set_Control_Value_From_DataSet((Session["FI_AA_MAssetInformation_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
                Set_Operation_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnPrevious);
            }
        }

        protected void lnkbtnNext_Click(object sender, EventArgs e)
        {

            try
            {
                ViewState["DataSet_RowCounter"] = (Convert.ToInt32(ViewState["DataSet_RowCounter"]) + 1);
                Set_Control_Value_From_DataSet((Session["FI_AA_MAssetInformation_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
                Set_Operation_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnNext);
            }

        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {

            int varMoveToRecordCounter;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (DataSet)Session["FI_AA_MAssetInformation_DataSet"];
                varMoveToRecordCounter = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session,false,txtRecord.Text)) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= (Session["FI_AA_MAssetInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_FI_AA_MAssetInformation].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session,false, txtRecord.Text)) - 1;
                    Set_Control_Value_From_DataSet((Session["FI_AA_MAssetInformation_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
                    Set_Operation_Button();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveDesiredRecord]["Description"].ToString();
                }
                //$$$ If provided record count information is not valid.
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TotalCountExceed]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRecord);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRecord);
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

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            { //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["FI_AA_MAssetInformation_DataSet_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_MAssetInformation].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["FI_AA_MAssetInformation_DataSet"] = Sql_MyDataSet;

                        if (Convert.ToInt32(ViewState["DataSet_RowCounter"]) >= Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_MAssetInformation].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Control_Value_From_DataSet((Session["FI_AA_MAssetInformation_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
                        Set_Operation_Button();

                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();


                        Set_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());

                    }
                }
                //$$$ If Screen in insert mode
                else
                {
                    Clear_Page_Control(true);
                    Set_Operation_Button();
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnRefresh);
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }

        }

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            objWS_Account = new WS_DentaSoft.WS_Account();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            //BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;


            try
            {
                //*** Screen wise changes for parameter
                // SearchResult = objWS_Account.FI_AA_MAssetInformation_Search_Detail_Information_Document(0, 0, Convert.ToInt16(cmbRefDocumentType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocumentType.SelectedValue), txtRefDocumentNoFrom.Text, txtRefDocumentNoTo.Text, Convert.ToDateTime(dtpReferenceDocumentDateFrom.SelectedDate == null ? objLogin_Information.NullDate).ToShortDateString() : dtpReferenceDocumentDateFrom.SelectedDate), Convert.ToDateTime(dtpReferenceDocumentDateTo.SelectedDate == null ? objLogin_Information.NullDate).ToShortDateString() : dtpReferenceDocumentDateTo.SelectedDate),txtAmount.Text,Convert.ToByte(cmbSearchLevel.SelectedValue==""?BL_Common.Common.Const_Zero_Value_In_String_DataType:cmbSearchLevel.SelectedValue),out Sql_MyDataSet, out SQL_MyDataAdapter);
                if ((cmbSearchLevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSearchLevel.SelectedValue) != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    Set_Grid_Value_From_DataSet_Document_Detail(0, Convert.ToInt16(cmbRefDocumentType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocumentType.SelectedValue), txtRefDocumentNoFrom.Text, txtRefDocumentNoTo.Text, Convert.ToDateTime(dtpReferenceDocumentDateFrom.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, dtpReferenceDocumentDateFrom.SelectedDate.ToString()))), Convert.ToDateTime(dtpReferenceDocumentDateTo.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, dtpReferenceDocumentDateTo.SelectedDate.ToString()))), Convert.ToDecimal(txtAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAmount.Text), Convert.ToByte(cmbSearchLevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSearchLevel.SelectedValue), false, true);
                }
                else
                {
                    ajxmngr.Alert((Session["FI_AA_MAssetInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSearchLevel);

                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);

            }

        }

        #region Asset Document Detail
        protected void grdAssetDocumentDetail_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column_DocumentDetail"] == true)
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_AA_MAssetInformation_Document_Detail"];
                for (int i = 0; i < grdAssetDocumentDetail.Items.Count; i++)
                {

                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdAssetDocumentDetail, (Session["FI_AA_MAssetInformation_Document_Detail"] as DataSet).Tables[pconstDataSet_Table_FI_AA_MAssetInformationDetail], pconst_grdAssetDocumentDetail_Edit, pconst_grdAssetDocumentDetail_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column_DocumentDetail"] = false;
            }
           BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces,Session, false, null, grdAssetDocumentDetail,
           pconst_grdAssetDocumentDetail_RefDocDate,
           pconst_grdAssetDocumentDetail_RefDocAmount,
           pconst_grdAssetDocumentDetail_RefDocLineNo,
           pconst_grdAssetDocumentDetail_PendingCapitalizationAmount,
           pconst_grdAssetDocumentDetail_CapitalizationAmount,
           pconst_grdAssetDocumentDetail_CreationDate,
           pconst_grdAssetDocumentDetail_ModificationDate);
        }

        protected void grdAssetDocumentDetail_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdAssetDocumentDetail.DataSource = (DataSet)Session["FI_AA_MAssetInformation_Document_Detail"];
            }
        }

        protected void grdAssetDocumentDetail_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdAssetDocumentDetail, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdAssetDocumentDetail, e, BL_Common.Common.Enum_SoftwareComponent.Finance);
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdAssetDocumentDetail, e, BL_Common.Common.Enum_SoftwareComponent.Finance, (item[pconst_grdAssetDocumentDetail_CapitalizationAmount].Controls[0] as RadNumericTextBox), (item[pconst_grdAssetDocumentDetail_CapitalizationAmount].Controls[0] as RadNumericTextBox));

                (item[pconst_grdAssetDocumentDetail_RefDocAmount].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdAssetDocumentDetail_RefDocAmount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdAssetDocumentDetail_RefDocLineNo].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdAssetDocumentDetail_RefDocLineNo].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdAssetDocumentDetail_PendingCapitalizationAmount].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdAssetDocumentDetail_PendingCapitalizationAmount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdAssetDocumentDetail_CapitalizationAmount].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdAssetDocumentDetail_CapitalizationAmount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdAssetDocumentDetail_RefDocDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdAssetDocumentDetail_RefDocDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdAssetDocumentDetail_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdAssetDocumentDetail_ModificationDate].Controls[0] as TextBox).ReadOnly = true;

                //(item[pconst_grdAssetDocumentDetail_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //(item[pconst_grdAssetDocumentDetail_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //if ((item[pconst_grdAssetDocumentDetail_RefDocDate].Controls[0] as TextBox).Text != "")
                //{
                //    (item[pconst_grdAssetDocumentDetail_RefDocDate].Controls[0] as TextBox).Text = Convert.ToDateTime((item[pconst_grdAssetDocumentDetail_RefDocDate].Controls[0] as TextBox).Text).ToShortDateString();
                //}

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces,Session, false, (e.Item as GridEditableItem), grdAssetDocumentDetail, 
                    pconst_grdAssetDocumentDetail_RefDocDate,
                    pconst_grdAssetDocumentDetail_RefDocAmount, 
                    pconst_grdAssetDocumentDetail_RefDocLineNo, 
                    pconst_grdAssetDocumentDetail_PendingCapitalizationAmount,
                    pconst_grdAssetDocumentDetail_CapitalizationAmount,
                    pconst_grdAssetDocumentDetail_CreationDate,
                    pconst_grdAssetDocumentDetail_ModificationDate);
            }

        }

        //Grid New Code
        //$$$ binds dropdown columns combo with event.
        protected void grdAssetDocumentDetail_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {

            }

        }

        protected void grdAssetDocumentDetail_ItemCommand(object source, GridCommandEventArgs e)
        {
            hdfSearchComponent.Value = "";
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset_Document_Detail(e);

            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                Session["FI_AA_MAssetInformation_Document_Detail"] = null;
                Session["FI_AA_MAssetInformation_Document_Detail"] = (Session["FI_AA_MAssetInformation_Document_Detail_Original"] as DataSet).Copy();
            }

            if (
                    (e.CommandName == RadGrid.EditCommandName)
                    || (e.CommandName == RadGrid.CancelCommandName)
                    || (e.CommandName == RadGrid.UpdateCommandName)
                    || (e.CommandName == RadGrid.InitInsertCommandName)
                    || (e.CommandName == RadGrid.PerformInsertCommandName)
                    || (e.CommandName == RadGrid.DeleteCommandName)
                )
            {
                ViewState["Set_Edit_Delete_Column_DocumentDetail"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_AA_MAssetInformation_Document_Detail"];

                }

                if ((e.CommandName == RadGrid.InitInsertCommandName))
                {
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdAssetDocumentDetail, true) == false)
                    {
                        e.Canceled = true;
                    }
                    ////else if (cmbRefDocumentType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    ////{
                    ////    e.Canceled = true;
                    ////    ajxmngr.Alert((Session["FI_AA_MAssetInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                    ////    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocumentType);


                    ////}
                    else
                    {
                        e.Canceled = false;
                    }

                }
            }

        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            try
            {
                //if (varColumnUniqueName == pconst_grdAssetTagDetail_DepreciationRuleID)
                //{
                //    ajxmngr.Alert((Session["FI_AA_MDepreciationRuleAssigment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                //    if (objLogin_Information.MultiLanguageSupported == true)
                //    {
                //        BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdAssetTagDetail, varItemIndex, pconst_grdAssetTagDetail_DepreciationRuleCode, false);
                //    }
                //    else
                //    {
                //        BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdAssetTagDetail, varItemIndex, pconst_grdAssetTagDetail_DepreciationRule, false);
                //    }

                //}
                //if (varColumnUniqueName == pconst_grdAssetTagDetail_EffectiveDate)
                //{
                //    ajxmngr.Alert((Session["FI_AA_MDepreciationRuleAssigment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());

                //    BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdAssetTagDetail, varItemIndex, pconst_grdAssetTagDetail_EffectiveDate, false);

                //}
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
        }

        //Grid New Code
        private void Update_Single_Row_In_Dataset_Document_Detail(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_AA_MAssetInformation_Document_Detail"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex];
                    }

                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false)
                        {

                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                DataSet_Row[pconst_grdAssetDocumentDetail_Delete] = false;
                                DataSet_Row[pconst_grdAssetDocumentDetail_AssetDocumentDetailID] = 0;
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);
                                Session["FI_AA_MAssetInformation_Document_Detail"] = SQL_MyDataSet_Detail_Information;
                                grdAssetDocumentDetail.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdAssetDocumentDetail_Edit] = true;
                                Session["FI_AA_MAssetInformation_Document_Detail"] = SQL_MyDataSet_Detail_Information;
                            }
                            // ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdAssetDocumentDetail.Items.Count + " );", true);
                        }
                    }
                }
                else
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_AA_MAssetInformation_Document_Detail"];
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_AA_MAssetInformationDetail].Rows[e.Item.ItemIndex][pconst_grdAssetDocumentDetail_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_AA_MAssetInformationDetail].Rows[e.Item.ItemIndex][pconst_grdAssetDocumentDetail_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_AA_MAssetInformationDetail].Rows[e.Item.ItemIndex][pconst_grdAssetDocumentDetail_Delete].ToString()));
                    Session["FI_AA_MAssetInformation_Document_Detail"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAssetTagDetail);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }
        protected void grdAssetDocumentDetail_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
            double varTotalRecievedQuantity = 0;

            if ((Session["FI_AA_MAssetInformation_Document_Detail"] as DataSet).Tables.Count > 0)
            {
                foreach (DataRow row in (Session["FI_AA_MAssetInformation_Document_Detail"] as DataSet).Tables[0].Rows)
                {
                    if (Convert.ToBoolean(row[pconst_grdAssetDocumentDetail_Delete]) == false)
                    {
                        varTotalRecievedQuantity = varTotalRecievedQuantity + Convert.ToDouble(row[pconst_grdAssetDocumentDetail_TotalCapitalizationAmount]);
                    }
                }
                // ViewState["Assetcost"] = varTotalRecievedQuantity;
                txtAssetCost.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session,true, varTotalRecievedQuantity.ToString() == "0" ? "" : varTotalRecievedQuantity.ToString());
            }
            if (e.Column.UniqueName == pconst_grdAssetDocumentDetail_CapitalizationAmount)
            {
                e.Result = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session,true, varTotalRecievedQuantity.ToString());
            }

        }

        #endregion

        #region Asset Tag Deatil

        protected void grdAssetTagDetail_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column_TagDetail"] == true)
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_AA_MAssetInformation_Tag_Detail"];
                for (int i = 0; i < grdAssetTagDetail.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdAssetTagDetail, (Session["FI_AA_MAssetInformation_Tag_Detail"] as DataSet).Tables[pconstDataSet_Table_FI_AA_MAssetInformationDetail], pconst_grdAssetTagDetail_Edit, pconst_grdAssetTagDetail_Delete, i);

                    //for (int j = 0; j < (grdAssetTagDetail.Items[i][pconst_grdAssetTagDetail_InServiceDate].Controls.Count); j++)
                    //{
                    //    if ((grdAssetTagDetail.Items[i][pconst_grdAssetTagDetail_InServiceDate].Controls[j] is TextBox))
                    //    {
                    //        if ((grdAssetTagDetail.Items[i][pconst_grdAssetTagDetail_InServiceDate].Controls[j] as TextBox).Text != "")
                    //        {
                    //            (grdAssetTagDetail.Items[i][pconst_grdAssetTagDetail_InServiceDate].Controls[j] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (grdAssetTagDetail.Items[i][pconst_grdAssetTagDetail_InServiceDate].Controls[j] as TextBox).Text)).ToShortDateString());
                    //        }
                    //    }
                    //}
                }
                ViewState["Set_Edit_Delete_Column_TagDetail"] = false;
            }

          BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces,Session, false, null, grdAssetTagDetail,
          pconst_grdAssetTagDetail_BusinessUsePercentage,
          pconst_grdAssetTagDetail_TagCost,
          pconst_grdAssetTagDetail_CumuativeDepericiationAmount,
          pconst_grdAssetTagDetail_AssetBookValue,
          pconst_grdAssetTagDetail_SaleValue,
          pconst_grdAssetTagDetail_SalvageValue,
          pconst_grdAssetTagDetail_DisposalDate,
          pconst_grdAssetTagDetail_CreationDate,
          pconst_grdAssetTagDetail_ModificationDate);


        }

        protected void grdAssetTagDetail_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdAssetTagDetail.DataSource = (DataSet)Session["FI_AA_MAssetInformation_Tag_Detail"];
            }
        }

        protected void grdAssetTagDetail_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdAssetTagDetail, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdAssetTagDetail, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                int varModuleDetailID;
                GridEditableItem item = (GridEditableItem)e.Item;

                varModuleDetailID = Convert.ToInt32((item[pconst_grdAssetTagDetail_AssetInformationTagDetailID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdAssetTagDetail_AssetInformationTagDetailID].Controls[0] as RadNumericTextBox).Text);
                ImageButton imgbtnLanguage = (ImageButton)item[pconst_grdAssetTagDetail_Language].FindControl("imgbtnLanguage");
                if (Convert.ToInt32(varModuleDetailID) != 0)
                {
                    ViewState["grdAssetTagDetail_ItemsCount"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                }
                else
                {
                    ViewState["grdAssetTagDetail_ItemsCount"] = grdAssetTagDetail.Items.Count;
                }
                imgbtnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + (byte)BL_Common.Common.Enum_SoftwareComponent.Account + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation) + ",'" + varModuleDetailID + "'," + 0 + ", " + grdAssetTagDetail.Items.Count + ", false, " + Convert.ToInt16(BL_Common.Common.Enum_SituationID.None) + ")");
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces,false, Session, item, true, pconst_grdAssetTagDetail_BusinessUsePercentage, BL_Common.Common.Enum_TypeOfDecimalColumns.Rate);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces,false, Session, item, true, pconst_grdAssetTagDetail_TagCost, BL_Common.Common.Enum_TypeOfDecimalColumns.Cost);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces,false, Session, item, true, pconst_grdAssetTagDetail_AssetBookValue, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);

                (item[pconst_grdAssetTagDetail_CumuativeDepericiationAmount].Controls[0] as TextBox).Enabled = false;
                (item[pconst_grdAssetTagDetail_CumuativeDepericiationAmount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdAssetTagDetail_AssetBookValue].Controls[0] as TextBox).Enabled = false;
                (item[pconst_grdAssetTagDetail_AssetBookValue].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdAssetTagDetail_SaleValue].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdAssetTagDetail_SaleValue].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdAssetTagDetail_SalvageValue].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdAssetTagDetail_SalvageValue].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdAssetTagDetail_DisposalTypeID].Controls[0] as RadComboBox).Enabled = false;
                (item[pconst_grdAssetTagDetail_DisposalTypeID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                
                (item[pconst_grdAssetTagDetail_AssetBookValue].Controls[0] as TextBox).Text = (Convert.ToDecimal((item[pconst_grdAssetTagDetail_TagCost].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdAssetTagDetail_TagCost].Controls[0] as TextBox).Text.Trim()) - Convert.ToDecimal((item[pconst_grdAssetTagDetail_CumuativeDepericiationAmount].Controls[0] as TextBox).Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdAssetTagDetail_CumuativeDepericiationAmount].Controls[0] as TextBox).Text.Trim())).ToString();
                      
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    (item[pconst_grdAssetTagDetail_CompanyCode].Controls[0] as TextBox).ReadOnly = true;
                }
                else
                {
                    (item[pconst_grdAssetTagDetail_Company].Controls[0] as TextBox).ReadOnly = true;

                }
                if (grdAssetTagDetail.MasterTableView.IsItemInserted == true)
                {
                    if (((e.Item as GridEditableItem)[pconst_grdAssetTagDetail_CompanyID].Controls[0] as RadNumericTextBox).Text == BL_Common.Common.Const_Zero_Value_In_String_DataType || ((e.Item as GridEditableItem)[pconst_grdAssetTagDetail_CompanyID].Controls[0] as RadNumericTextBox).Text == "")
                    {
                        (item[pconst_grdAssetTagDetail_CompanyID].Controls[0] as RadNumericTextBox).Text = objLogin_Information.LoginCompanyID.ToString();
                        (item[pconst_grdAssetTagDetail_CompanyCode].Controls[0] as TextBox).Text = objLogin_Information.LoginCompanyCode.ToString();
                        (item[pconst_grdAssetTagDetail_Company].Controls[0] as TextBox).Text = objLogin_Information.LoginCompany.ToString();
                    }
                }

                //(item[pconst_grdAssetTagDetail_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdAssetTagDetail_ModificationDate].Controls[0] as TextBox).ReadOnly = true;

                //(item[pconst_grdAssetTagDetail_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //(item[pconst_grdAssetTagDetail_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
               
                //(item[pconst_grdAssetTagDetail_DisposalDate].Controls[0] as TextBox).ReadOnly = true;
               // (item[pconst_grdAssetTagDetail_DisposalDate].Controls[0] as TextBox).ReadOnly = true;

                //BL_Common.Grid_Common_Function.Set_Grid_Calender_Property(Session, item, grdAssetTagDetail, pconst_grdAssetTagDetail_InServiceDate, pconst_grdAssetTagDetail_InServiceDate_TextBoxID, pconst_grdAssetTagDetail_InServiceDate_CalenderID);


                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces,Session, false, (e.Item as GridEditableItem), grdAssetTagDetail,
                  pconst_grdAssetTagDetail_BusinessUsePercentage,
                  pconst_grdAssetTagDetail_TagCost,
                  pconst_grdAssetTagDetail_CumuativeDepericiationAmount,
                  pconst_grdAssetTagDetail_AssetBookValue,
                  pconst_grdAssetTagDetail_SaleValue,
                  pconst_grdAssetTagDetail_SalvageValue,
                  pconst_grdAssetTagDetail_DisposalDate,
                  pconst_grdAssetTagDetail_CreationDate,
                  pconst_grdAssetTagDetail_ModificationDate);
                //if (objLogin_Information.MultiLanguageSupported == true)
                //{
                //    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdAssetTagDetail, e, BL_Common.Common.Enum_SoftwareComponent.Finance, (item[pconst_grdAssetTagDetail_LegacyCode].Controls[0] as TextBox), (item[pconst_grdAssetTagDetail_Remark].Controls[0] as TextBox));
                //}
                //else
                //{
                //    if(objlo)
                //    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdAssetTagDetail, e, BL_Common.Common.Enum_SoftwareComponent.Finance, (item[pconst_grdAssetTagDetail_LegacyCode].Controls[0] as TextBox), (item[pconst_grdAssetTagDetail_Remark1].Controls[0] as TextBox));

                //}
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    if (objLogin_Information.OrganizationLanguageID == objLogin_Information.LoginLanguageID)
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdAssetTagDetail, e, BL_Common.Common.Enum_SoftwareComponent.Finance, (item[pconst_grdAssetTagDetail_LegacyCode].Controls[0] as TextBox), (item[pconst_grdAssetTagDetail_Remark].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdAssetTagDetail, e, BL_Common.Common.Enum_SoftwareComponent.Finance, (item[pconst_grdAssetTagDetail_LegacyCode].Controls[0] as TextBox), (item[pconst_grdAssetTagDetail_Remark1].Controls[0] as TextBox));
                    }
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdAssetTagDetail, e, BL_Common.Common.Enum_SoftwareComponent.Finance, (item[pconst_grdAssetTagDetail_LegacyCode].Controls[0] as TextBox), (item[pconst_grdAssetTagDetail_Remark].Controls[0] as TextBox));
                }
            }
            //if (e.Item is GridCommandItem)
            //{
            //    hdfFixedColumnText1.Value = grdAssetTagDetail.Columns[pconst_grdAssetTagDetail_ColIndex_TagCode].UniqueName + "," + grdAssetTagDetail.Columns[pconst_grdAssetTagDetail_ColIndex_TagDescription].UniqueName + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            //    BL_Common.MultiLanguage.Get_OtherLanguage_DetailText(Session, (Session["FI_AA_MAssetInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], (e.Item as GridCommandItem), (byte)BL_Common.Common.Auto_Commom_ControlState.Zero);
            //}


        }

        protected void grdAssetTagDetail_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                //multilanguage
                GridEditableItem item = (GridEditableItem)e.Item;
                Session["grdAssetTagDetail_Row"] = e;
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdAssetTagDetail_DepreciationCategoryCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAssetTagDetail_DepreciationCategoryCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtDepreciationCategory_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationCategory, ((e.Item as GridEditableItem)[pconst_grdAssetTagDetail_DepreciationCategoryCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAssetTagDetail_DepreciationCategoryCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAssetTagDetail.ID);

                    ((e.Item as GridEditableItem)[pconst_grdAssetTagDetail_CompanyCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAssetTagDetail_CompanyCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtCompanyCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, ((e.Item as GridEditableItem)[pconst_grdAssetTagDetail_CompanyCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAssetTagDetail_CompanyCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAssetTagDetail.ID);

                    ((e.Item as GridEditableItem)[pconst_grdAssetTagDetail_AssetLocationCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAssetTagDetail_AssetLocationCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtAssetLocation_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetLocation, ((e.Item as GridEditableItem)[pconst_grdAssetTagDetail_AssetLocationCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAssetTagDetail_AssetLocationCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAssetTagDetail.ID);

                    ((e.Item as GridEditableItem)[pconst_grdAssetTagDetail_CostCenterCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAssetTagDetail_CostCenterCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtCostCenterCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SoftwareComponent.Controlling, BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter, ((e.Item as GridEditableItem)[pconst_grdAssetTagDetail_CostCenterCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAssetTagDetail_CostCenterCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAssetTagDetail.ID);
                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdAssetTagDetail_DepreciationCategory].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAssetTagDetail_DepreciationCategory].Controls[0] as TextBox).TextChanged += new EventHandler(txtDepreciationCategory_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationCategory, ((e.Item as GridEditableItem)[pconst_grdAssetTagDetail_DepreciationCategory].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAssetTagDetail_DepreciationCategoryCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAssetTagDetail.ID);

                    ((e.Item as GridEditableItem)[pconst_grdAssetTagDetail_Company].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAssetTagDetail_Company].Controls[0] as TextBox).TextChanged += new EventHandler(txtCompanyCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, ((e.Item as GridEditableItem)[pconst_grdAssetTagDetail_Company].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAssetTagDetail_CompanyCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAssetTagDetail.ID);

                    ((e.Item as GridEditableItem)[pconst_grdAssetTagDetail_AssetLocation].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAssetTagDetail_AssetLocation].Controls[0] as TextBox).TextChanged += new EventHandler(txtAssetLocation_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetLocation, ((e.Item as GridEditableItem)[pconst_grdAssetTagDetail_AssetLocation].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAssetTagDetail_AssetLocationCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAssetTagDetail.ID);

                    ((e.Item as GridEditableItem)[pconst_grdAssetTagDetail_CostCenter].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAssetTagDetail_CostCenter].Controls[0] as TextBox).TextChanged += new EventHandler(txtCostCenterCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SoftwareComponent.Controlling, BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter, ((e.Item as GridEditableItem)[pconst_grdAssetTagDetail_CostCenter].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAssetTagDetail_CostCenterCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAssetTagDetail.ID);
                }

              //  ((e.Item as GridEditableItem)[pconst_grdAssetTagDetail_TagCost].Controls[0] as TextBox).AutoPostBack = true;
              //  ((e.Item as GridEditableItem)[pconst_grdAssetTagDetail_TagCost].Controls[0] as TextBox).TextChanged += new EventHandler(CalculateAmount);
              //  ((e.Item as GridEditableItem)[pconst_grdAssetTagDetail_CumuativeDepericiationAmount].Controls[0] as TextBox).AutoPostBack = true;
             //   ((e.Item as GridEditableItem)[pconst_grdAssetTagDetail_CumuativeDepericiationAmount].Controls[0] as TextBox).TextChanged += new EventHandler(CalculateAmount);
                BL_Common.Grid_Common_Function.Set_Grid_AttributeForCalculationOFAssetBookValue(Session, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, ((e.Item as GridEditableItem)[pconst_grdAssetTagDetail_TagCost].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdAssetTagDetail_CumuativeDepericiationAmount].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdAssetTagDetail_AssetBookValue].Controls[0] as TextBox));
                BL_Common.Grid_Common_Function.Set_Numeric_Fields_Attribute_For_Arabic_Conversion(Session, false, (e.Item as GridEditableItem), grdAssetTagDetail, pconst_grdAssetTagDetail_BusinessUsePercentage);
            }

        }

        protected void grdAssetTagDetail_ItemCommand(object source, GridCommandEventArgs e)
        {
            hdfSearchComponent.Value = "";
            //$$$ If New row or exiting row information confirmed by user
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset_TagDetail(e);
                if (e.CommandName == RadGrid.DeleteCommandName || e.CommandName == RadGrid.PerformInsertCommandName)
                {
                    BL_Common.Grid_Common_Function.Set_Serial_Number((Session["FI_AA_MAssetInformation_Tag_Detail"] as DataSet).Tables[0], pconst_grdAssetTagDetail_Edit, pconst_grdAssetTagDetail_Delete, pconst_grdAssetTagDetail_SerialNo);
                }
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                Session["FI_AA_MAssetInformation_Tag_Detail"] = null;
                Session["FI_AA_MAssetInformation_Tag_Detail"] = (Session["FI_AA_MAssetInformation_Tag_Detail_Original"] as DataSet).Copy();
            }

            if (
                    (e.CommandName == RadGrid.EditCommandName)
                    || (e.CommandName == RadGrid.CancelCommandName)
                    || (e.CommandName == RadGrid.UpdateCommandName)
                    || (e.CommandName == RadGrid.InitInsertCommandName)
                    || (e.CommandName == RadGrid.PerformInsertCommandName)
                    || (e.CommandName == RadGrid.DeleteCommandName)
                )
            {
                ViewState["Set_Edit_Delete_Column_TagDetail"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_AA_MAssetInformation_Tag_Detail"];

                }

                if ((e.CommandName == RadGrid.InitInsertCommandName))
                {
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdAssetTagDetail, true) == false)
                    {
                        e.Canceled = true;
                    }

                }
            }
        }

        private void Display_Message_For_Compulsary_Column_TagDetail(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdAssetTagDetail_TagCode)
                {
                    ajxmngr.Alert((Session["FI_AA_MAssetInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());

                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAssetTagDetail, varItemIndex, pconst_grdAssetTagDetail_TagCode, false);

                }
                if (varColumnUniqueName == pconst_grdAssetTagDetail_TagDescription)
                {
                    ajxmngr.Alert((Session["FI_AA_MAssetInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAssetTagDetail, varItemIndex, pconst_grdAssetTagDetail_TagDescription, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAssetTagDetail, varItemIndex, pconst_grdAssetTagDetail_TagDescription, false);
                    }

                }
                if (varColumnUniqueName == pconst_grdAssetTagDetail_TagDescription1)
                {
                    ajxmngr.Alert((Session["FI_AA_MAssetInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAssetTagDetail, varItemIndex, pconst_grdAssetTagDetail_TagDescription1, false);

                }
                //if (varColumnUniqueName == pconst_grdAssetTagDetail_DepreciationCategoryID)
                //{
                //    ajxmngr.Alert((Session["FI_AA_MAssetInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                //    if (objLogin_Information.MultiLanguageSupported == true)
                //    {
                //        BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdAssetTagDetail, varItemIndex, pconst_grdAssetTagDetail_DepreciationCategoryCode, false);
                //    }
                //    else
                //    {
                //        BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdAssetTagDetail, varItemIndex, pconst_grdAssetTagDetail_DepreciationCategory, false);
                //    }

                //}
                //if (varColumnUniqueName == pconst_grdAssetTagDetail_CompanyID)
                //{
                //    ajxmngr.Alert((Session["FI_AA_MAssetInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                //    if (objLogin_Information.MultiLanguageSupported == true)
                //    {
                //        BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdAssetTagDetail, varItemIndex, pconst_grdAssetTagDetail_CompanyCode, false);
                //    }
                //    else
                //    {
                //        BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdAssetTagDetail, varItemIndex, pconst_grdAssetTagDetail_Company, false);
                //    }

                //}
                if (varColumnUniqueName == pconst_grdAssetTagDetail_InventoryCycleDurationID)
                {
                    ajxmngr.Alert((Session["FI_AA_MAssetInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString());

                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAssetTagDetail, varItemIndex, pconst_grdAssetTagDetail_InventoryCycleDurationID, false);

                }
                if (varColumnUniqueName == pconst_grdAssetTagDetail_TagCost)
                {
                    ajxmngr.Alert((Session["FI_AA_MAssetInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());

                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAssetTagDetail, varItemIndex, pconst_grdAssetTagDetail_TagCost, false);

                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //  ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
        }

        //Grid New Code
        private void Update_Single_Row_In_Dataset_TagDetail(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_AA_MAssetInformation_Tag_Detail"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex];
                    }

                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column_TagDetail(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false)
                        {

                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                DataSet_Row[pconst_grdAssetTagDetail_Delete] = false;
                                DataSet_Row[pconst_grdAssetTagDetail_AssetInformationTagDetailID] = 0;
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);
                                Session["FI_AA_MAssetInformation_Tag_Detail"] = SQL_MyDataSet_Detail_Information;
                                grdAssetTagDetail.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdAssetTagDetail_Edit] = true;
                                Session["FI_AA_MAssetInformation_Tag_Detail"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdAssetTagDetail.Items.Count + " );", true);
                        }
                    }
                }
                else
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_AA_MAssetInformation_Tag_Detail"];
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_AA_MAssetInformationDetail].Rows[e.Item.ItemIndex][pconst_grdAssetTagDetail_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_AA_MAssetInformationDetail].Rows[e.Item.ItemIndex][pconst_grdAssetTagDetail_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_AA_MAssetInformationDetail].Rows[e.Item.ItemIndex][pconst_grdAssetTagDetail_Delete].ToString()));
                    Session["FI_AA_MAssetInformation_Tag_Detail"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAssetTagDetail);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }
        protected void grdAssetTagDetail_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
            double varTotalRecievedQuantity = 0;

            if ((Session["FI_AA_MAssetInformation_Tag_Detail"] as DataSet).Tables.Count > 0)
            {
                foreach (DataRow row in (Session["FI_AA_MAssetInformation_Tag_Detail"] as DataSet).Tables[0].Rows)
                {
                    if (Convert.ToBoolean(row[pconst_grdAssetTagDetail_Delete]) == false)
                    {
                        varTotalRecievedQuantity = varTotalRecievedQuantity + Convert.ToDouble(row[pconst_grdAssetTagDetail_TotalCost]);
                    }
                }
                txtNetValue.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session,true, varTotalRecievedQuantity.ToString() == "0" ? "" : varTotalRecievedQuantity.ToString());
            }
            if (e.Column.UniqueName == pconst_grdAssetTagDetail_TagCost)
            {
                e.Result = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session,true, varTotalRecievedQuantity.ToString());
            }

        }

        //protected void CalculateAmount(object sender, EventArgs e)
        //{
        //    GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

        //    TextBox txtTagcost = varGridEditableItem[pconst_grdAssetTagDetail_TagCost].Controls[0] as TextBox;
        //    TextBox txtcummDepAmt = varGridEditableItem[pconst_grdAssetTagDetail_CumuativeDepericiationAmount].Controls[0] as TextBox;
        //    TextBox txtAssetBookValue = varGridEditableItem[pconst_grdAssetTagDetail_AssetBookValue].Controls[0] as TextBox;

        //    txtAssetBookValue.Text = (Convert.ToDecimal(txtTagcost.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTagcost.Text.Trim()) - Convert.ToDecimal(txtcummDepAmt.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtcummDepAmt.Text.Trim())).ToString();
        //    if (txtAssetBookValue.Text != "")
        //    {
        //        (varGridEditableItem[pconst_grdAssetTagDetail_AssetBookValue].Controls[0] as TextBox).Text = (Convert.ToDecimal(txtAssetBookValue.Text)).ToString();

        //    }
        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAssetTagDetail_InventoryCycleDurationID].Controls[0] as RadComboBox));


        //}
        
        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                ViewState["SearchComponentButtonClicked"] = true;
                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAssetTagDetail_Row"];


                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationCategory))
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtDepreciationCategory_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAssetTagDetail_DepreciationCategoryCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtDepreciationCategory_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAssetTagDetail_DepreciationCategory].Controls[0] as TextBox), e);
                    }
                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany))
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtCompanyCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAssetTagDetail_CompanyCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtCompanyCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAssetTagDetail_Company].Controls[0] as TextBox), e);
                    }
                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetLocation))
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtAssetLocation_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAssetTagDetail_AssetLocationCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtAssetLocation_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAssetTagDetail_AssetLocation].Controls[0] as TextBox), e);
                    }
                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter))
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtCostCenterCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAssetTagDetail_CostCenterCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtCostCenterCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAssetTagDetail_CostCenter].Controls[0] as TextBox), e);
                    }
                }
            }
        }


        #endregion

        protected void imgbtnAssetClassCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtAssetClassCode_TextChanged(sender, e);
        }

        protected void imgbtnCompanyCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCompanyCode_TextChanged(sender, e);
        }

        protected void imgbtnAssetLocation_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtAssetLocation_TextChanged(sender, e);
        }

        protected void imgbtnAssetCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCode_TextChanged(sender, e);
        }

        protected void imgbtnSupplierCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSupplier_TextChanged(sender, e);
        }

        protected void imgbtnRefDocumentNoFrom_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtRefDocumentNoFrom_TextChanged(sender, e);
        }

        protected void imgbtnRefDocumentNoTo_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtRefDocumentNoTo_TextChanged(sender, e);
        }

        protected void txtCode_TextChanged(object sender, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["ImageButtonClicked"]) == true)
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation, txtAssetCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtAssetCode.ID, out My_DataRow);
                ViewState["ImageButtonClicked"] = false;

                if (My_DataRow["Code"].ToString() != "")
                {
                    txtAssetCode.Text = My_DataRow["Code"].ToString();
                    txtAssetDescription.Text = My_DataRow["Description"].ToString();
                    ViewState["Search_From_TextChange"] = true;
                    btnSearch_Click(sender, e);
                }
                else
                {
                    Set_Focus_To_Next_Control(sender as Control);
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetDescription);
            }
        }

        protected void imgbtnCostCenter_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCostCenterCode_TextChanged(sender, e);
        }

        //protected void txtCostCenterCode_TextChanged(object sender, EventArgs e)
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    DataRow My_DataRow;
        //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Controlling, (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter, txtCostCenterCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCostCenterCode.ID, out My_DataRow,
        //            txtCostCenterCode.Text.Trim(), 0, 0, BL_Common.Common.Enum_SituationID.None);

        //    ViewState["ImageButtonClicked"] = false;

        //    hdfCostCenterID.Value = My_DataRow["ID"].ToString();
        //    txtCostCenterCode.Text = My_DataRow["Code"].ToString();
        //    txtCostCenter.Text = My_DataRow["Description"].ToString();

        //    if (hdfCostCenterID.Value == "")
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCostCenterCode);
        //    }
        //    else
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemarks);
        //    }
        //}

        protected void txtCostCenterCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages],
                ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None,
                false, (short)BL_Common.Common.Enum_SoftwareComponent.Controlling,
                (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter,
                (sender as TextBox).Text.Trim(), false,
                Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]),
                HttpUtility.UrlEncode(pconst_grdAssetTagDetail_CostCenterCode.ToString()),
                out My_DataRow,
                (sender as TextBox).Text.Trim(), 0, 0, BL_Common.Common.Enum_SituationID.None);

            hdfSearchComponent.Value = "";
            ViewState["SearchComponentButtonClicked"] = false;

            //hdfCostCenterID.Value = My_DataRow["ID"].ToString();
            //txtCostCenterCode.Text = My_DataRow["Code"].ToString();
            //txtCostCenter.Text = My_DataRow["Description"].ToString();

            (varGridEditableItem[pconst_grdAssetTagDetail_CostCenterID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdAssetTagDetail_CostCenterCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdAssetTagDetail_CostCenter].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            if ((varGridEditableItem[pconst_grdAssetTagDetail_CostCenterID].Controls[0] as RadNumericTextBox).Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAssetTagDetail_BusinessUsePercentage].Controls[0] as RadNumericTextBox));
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAssetTagDetail_CostCenterCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAssetTagDetail_CostCenter].Controls[0] as TextBox));
                }
            }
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
            ViewState["ImageButtonClicked"] = false;
            if (hdfAssetClassID.Value != "")
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MAssetClassDefination, txtAssetClassCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtAssetClassCode.ID, out My_DataRow, Convert.ToInt32(hdfAssetClassID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAssetClassID.Value), txtAssetClassCode.Text, true, true, BL_Common.Common.Enum_SituationID.Two);

                hdfNumberingSystemID.Value = My_DataRow["NumberingsystemID"].ToString();
                txtNumberingTypeDescription.Text = My_DataRow["NumberingSystem"].ToString();
                Set_Numberingsystem();
                if ((bool)ViewState["AutomaticNumberingSystem"] == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetDescription);

                }
            }
            else
            {
                hdfNumberingSystemID.Value = "";
                txtNumberingTypeDescription.Text = "";
                Set_Focus_To_Next_Control(sender as Control);
            }

        }

        protected void txtCompanyCode_TextChanged(object sender, EventArgs e)
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAssetTagDetail_CompanyCode.ToString()), out My_DataRow, 0, objLogin_Information.LoginWarehouseID, (sender as TextBox).Text.Trim(), true, true, 0, 0, BL_Common.Common.Enum_SituationID.None);
            (varGridEditableItem[pconst_grdAssetTagDetail_CompanyID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdAssetTagDetail_CompanyCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdAssetTagDetail_Company].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["SearchComponentButtonClicked"] = false;
            if (((varGridEditableItem)[pconst_grdAssetTagDetail_CompanyID].Controls[0] as RadNumericTextBox).Text != "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((varGridEditableItem)[pconst_grdAssetTagDetail_AssetLocationCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((varGridEditableItem)[pconst_grdAssetTagDetail_AssetLocation].Controls[0] as TextBox));
                }
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((varGridEditableItem)[pconst_grdAssetTagDetail_CompanyCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((varGridEditableItem)[pconst_grdAssetTagDetail_Company].Controls[0] as TextBox));
                }
            }

        }

        protected void txtDepreciationCategory_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationCategory, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAssetTagDetail_DepreciationCategoryCode.ToString()), out My_DataRow, 0, (sender as TextBox).Text, Convert.ToInt32(hdfAssetClassID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAssetClassID.Value), BL_Common.Common.Enum_SituationID.None);

            (varGridEditableItem[pconst_grdAssetTagDetail_DepreciationCategoryID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdAssetTagDetail_DepreciationCategoryCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdAssetTagDetail_DepreciationCategory].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["SearchComponentButtonClicked"] = false;
            if (((varGridEditableItem)[pconst_grdAssetTagDetail_DepreciationCategoryID].Controls[0] as RadNumericTextBox).Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((varGridEditableItem)[pconst_grdAssetTagDetail_InServiceDate].FindControl("txtInServiceDate")));
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((varGridEditableItem)[pconst_grdAssetTagDetail_DepreciationCategoryCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((varGridEditableItem)[pconst_grdAssetTagDetail_DepreciationCategory].Controls[0] as TextBox));
                }
            }

        }

        protected void txtAssetLocation_TextChanged(object sender, EventArgs e)
        {
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetLocation, txtAssetLocationCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtAssetLocationCode.ID, out My_DataRow);
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetLocation, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAssetTagDetail_AssetLocationCode.ToString()), out My_DataRow);
            (varGridEditableItem[pconst_grdAssetTagDetail_AssetLocationID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdAssetTagDetail_AssetLocationCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdAssetTagDetail_AssetLocation].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["SearchComponentButtonClicked"] = false;
            if (((varGridEditableItem)[pconst_grdAssetTagDetail_AssetLocationID].Controls[0] as RadNumericTextBox).Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAssetTagDetail_BusinessUsePercentage].Controls[0] as RadNumericTextBox));
                //if (objLogin_Information.MultiLanguageSupported == true)
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((varGridEditableItem)[pconst_grdAssetTagDetail_CostCenterCode].Controls[0] as TextBox));
                //}
                //else
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((varGridEditableItem)[pconst_grdAssetTagDetail_CostCenter].Controls[0] as TextBox));
                //}
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((varGridEditableItem)[pconst_grdAssetTagDetail_AssetLocationCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((varGridEditableItem)[pconst_grdAssetTagDetail_AssetLocation].Controls[0] as TextBox));
                }
            }
        }

        protected void txtSupplier_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtSupplierCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSupplierCode.ID, out My_DataRow);

            hdfSupplierID.Value = My_DataRow["ID"].ToString();
            txtSupplierCode.Text = My_DataRow["Code"].ToString();
            txtSupplier.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (hdfSupplierID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocumentNoFrom);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);

            }

        }

        protected void dsInventoryCycleDerationID_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsInventoryCycleDerationID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration_MM, BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation, objLogin_Information.LoginLanguageID, true);
        }

        protected void dsDisposalType_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsDisposalType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_fi_aa_retirementtype);
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
            //Exit

            switch (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                    {
                        BL_Common.Form_Common_Method.Open_Global_Page(Session,ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForConfirmationMessage:
                    {

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Save"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSave.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                txtAssetCode.Text = ViewState["AssetInformationCode"].ToString();
                                ViewState["Search_From_TextChange"] = true;
                                btnSearch_Click(sender, e);
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["AssetInformationCode"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + ViewState["AssetInformationCode"];
                                }
                            }
                            else
                            {
                                Clear_Page_Control(true);
                                Set_Operation_Button();
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["AssetInformationCode"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + ViewState["AssetInformationCode"];
                                }
                            }
                            ViewState["AssetInformationCode"] = "";
                            ViewState["ConfirmationPostBack_Save"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        //if (Convert.ToBoolean(ViewState["ConfirmationPostBack"]) == true)
                        //{
                        //    if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                        //    {
                        //        Session["FI_AA_MAssetInformation_Document_Detail_Old"] = (Session["FI_AA_MAssetInformation_Document_Detail"] as DataSet);
                        //        (Session["FI_AA_MAssetInformation_Document_Detail"] as DataSet).Tables[0].Rows.Clear();
                        //        grdAssetDocumentDetail.Rebind();
                        //        //T this code is used when user make confirm true..... after that it set detail's value refdoc wise
                        //        if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true)
                        //        {
                        //            ViewState["IsFreshRecord_AfterConfirm"] = true;
                        //        }
                        //        // end T 
                        //        if (cmbRefDocumentType.SelectedValue != "" || cmbRefDocumentType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                        //        {
                        //            txtRefDocumentNoFrom.ReadOnly = false;
                        //            imgbtnRefDocumentNoFrom.Enabled = true;
                        //            txtRefDocumentNoTo.ReadOnly = false;
                        //            imgbtnRefDocumentNoTo.Enabled = true;
                        //            dtpReferenceDocumentDateFrom.ReadOnly = false;
                        //            dtpReferenceDocumentDateTo.ReadOnly = false;

                        //            //Set_Grid_Column_RefDocTypeWise(false);
                        //            Set_Grid_Column_RefDocTypeWise();
                        //            Set_Focus_To_Next_Control(sender as Control);

                        //        }

                        //    }
                        //    else
                        //    {
                        //        cmbRefDocumentType.SelectedValue = Convert.ToString(ViewState["RefDocType_Old"]);
                        //        if (cmbRefDocumentType.SelectedValue != "" || cmbRefDocumentType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                        //        {
                        //            txtRefDocumentNoFrom.Text = ViewState["RefDocNoFrom_Old"].ToString();
                        //            txtRefDocumentNoTo.Text = ViewState["RefDocNoTo_Old"].ToString();
                        //            hdfSupplierID.Value = ViewState["SupplierID_Old"].ToString();
                        //            txtSupplierCode.Text = ViewState["SupplierCode_Old"].ToString();
                        //            txtSupplier.Text = ViewState["Supplier_Old"].ToString();
                        //            if ((ViewState["ReferenceDocumentDateFrom_Old"]) == null)
                        //            {
                        //                dtpReferenceDocumentDateFrom.SelectedDate = "";
                        //            }
                        //            else
                        //            {
                        //                dtpReferenceDocumentDateFrom.SelectedDate = Convert.ToDateTime(ViewState["ReferenceDocumentDateFrom_Old"]);
                        //            }
                        //            if ((ViewState["ReferenceDocumentDateTo_Old"]) == null)
                        //            {
                        //                dtpReferenceDocumentDateTo.SelectedDate = null;
                        //            }
                        //            else
                        //            {
                        //                dtpReferenceDocumentDateTo.SelectedDate = Convert.ToDateTime(ViewState["ReferenceDocumentDateTo_Old"]);

                        //            }
                        //        }
                        //        else
                        //        {
                        //            txtRefDocumentNoFrom.Text = "";
                        //            txtRefDocumentNoTo.Text = "";
                        //            hdfSupplierID.Value = "";
                        //            txtSupplierCode.Text = "";
                        //            txtSupplier.Text = "";
                        //            dtpReferenceDocumentDateFrom.SelectedDate = "";
                        //            dtpReferenceDocumentDateTo.SelectedDate = null;



                        //        }

                        //    }
                        //    BL_Common.Grid_Common_Function.Clear_Grid(grdAssetDocumentDetail);
                        //    grdAssetDocumentDetail.Rebind();
                        //    ViewState["ConfirmationPostBack"] = false;
                        //    hdfSoftwareSubComponentID.Value = "";

                        //}
                        //else
                        //{
                        //    txtRefDocumentNoFrom.Text = ViewState["RefDocNoFrom_Old"].ToString();
                        //    txtRefDocumentNoTo.Text = ViewState["RefDocNoTo_Old"].ToString();
                        //    hdfSupplierID.Value = ViewState["SupplierID_Old"].ToString();
                        //    txtSupplierCode.Text = ViewState["SupplierCode_Old"].ToString();
                        //    txtSupplier.Text = ViewState["Supplier_Old"].ToString();
                        //    dtpReferenceDocumentDateFrom.SelectedDate = Convert.ToDateTime(ViewState["ReferenceDocumentDateFrom_Old"]);
                        //    dtpReferenceDocumentDateTo.SelectedDate = Convert.ToDateTime(ViewState["ReferenceDocumentDateTo_Old"]);


                        //}
                    }
                    break;




                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationRuleAssigment);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        if (varSearchComponent_Grid.Length == 1)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent_Grid[2].ToString(), false);
                        }
                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter:
                                    {
                                        //if (varSearchComponent[2].ToString() == txtCostCenterCode.ID.ToString())
                                        //{
                                        //    varControlArrayList.Add(hdfCostCenterID);
                                        //    varControlArrayList.Add(txtCostCenterCode);
                                        //    varControlArrayList.Add(txtCostCenter);

                                        //    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                        //    if (hdfCostCenterID.Value == "")
                                        //    {
                                        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCostCenterCode);
                                        //    }
                                        //    else
                                        //    {
                                        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemarks);
                                        //    }
                                        //}
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2].ToString() == grdAssetTagDetail.ID.ToString())
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAssetTagDetail_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdAssetTagDetail_CostCenterCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAssetTagDetail_CostCenterID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAssetTagDetail_CostCenterCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAssetTagDetail_CostCenter].Controls[0] as TextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    hdfSearchComponent.Value = "";
                                                    if (((e1.Item as GridEditableItem)[pconst_grdAssetTagDetail_CostCenterID].Controls[0] as RadNumericTextBox).Text != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAssetTagDetail_BusinessUsePercentage].Controls[0] as RadNumericTextBox));
                                                    }
                                                    else
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAssetTagDetail_CostCenterCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAssetTagDetail_CostCenter].Controls[0] as TextBox));
                                                        }
                                                    }
                                                }
                                                Session["grdAssetDocumentDetail_Row"] = null;
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment:
                                    {
                                        if (varSearchComponent[2].ToString() == txtRefDocumentNoFrom.ID.ToString())
                                        {
                                            varControlArrayList.Add(txtRefDocumentNoFrom);
                                            varControlArrayList.Add(dtpReferenceDocumentDateFrom);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if ((txtRefDocumentNoFrom.Text != ""))
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocumentNoTo);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocumentNoFrom);
                                            }
                                        }
                                        else if (varSearchComponent[2].ToString() == txtRefDocumentNoTo.ID.ToString())
                                        {
                                            varControlArrayList.Add(txtRefDocumentNoTo);
                                            varControlArrayList.Add(dtpReferenceDocumentDateTo);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if ((txtRefDocumentNoTo.Text != ""))
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAmount);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocumentNoTo);
                                            }


                                        }
                                    }
                                    break;
                                //case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice:
                                //    {
                                //        if (varSearchComponent[2].ToString() == txtRefDocumentNoFrom.ID.ToString())
                                //        {
                                //            varControlArrayList.Add(null);
                                //            varControlArrayList.Add(txtRefDocumentNoFrom);
                                //            varControlArrayList.Add(dtpReferenceDocumentDateFrom);
                                //            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_8, varSearchComponent.Length);
                                //            if ((txtRefDocumentNoFrom.Text != ""))
                                //            {
                                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocumentNoTo);
                                //            }
                                //            else
                                //            {
                                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocumentNoFrom);
                                //            }
                                //        }
                                //        else if (varSearchComponent[2].ToString() == txtRefDocumentNoTo.ID.ToString())
                                //        {
                                //            varControlArrayList.Add(null);
                                //            varControlArrayList.Add(txtRefDocumentNoTo);
                                //            varControlArrayList.Add(dtpReferenceDocumentDateTo);
                                //            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_8, varSearchComponent.Length);

                                //            if ((txtRefDocumentNoTo.Text != ""))
                                //            {
                                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReferenceDocumentDateFrom);
                                //            }
                                //            else
                                //            {
                                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocumentNoTo);
                                //            }

                                //        }
                                //    }
                                //    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice:
                                    {
                                        if (varSearchComponent[2].ToString() == txtRefDocumentNoFrom.ID.ToString())
                                        {
                                            varControlArrayList.Add(txtRefDocumentNoFrom);
                                            varControlArrayList.Add(dtpReferenceDocumentDateFrom);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            if ((txtRefDocumentNoFrom.Text != ""))
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocumentNoTo);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocumentNoFrom);
                                            }
                                        }
                                        else if (varSearchComponent[2].ToString() == txtRefDocumentNoTo.ID.ToString())
                                        {
                                            varControlArrayList.Add(txtRefDocumentNoTo);
                                            varControlArrayList.Add(dtpReferenceDocumentDateTo);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            if ((txtRefDocumentNoTo.Text != ""))
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAmount);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocumentNoTo);
                                            }

                                        }
                                    }
                                    break;


                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation:
                                    {
                                        if (varSearchComponent[2].ToString() == txtAssetCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(txtAssetCode);
                                            varControlArrayList.Add(txtAssetDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                            if ((txtAssetCode.Text != ""))
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                Set_Focus_To_Next_Control(txtAssetCode);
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

                                            //if (hdfAssetClassID.Value != "")
                                            //{
                                            //    DataRow My_DataRow;
                                            //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MAssetClassDefination, txtAssetClassCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtAssetClassCode.ID, out My_DataRow, Convert.ToInt32(hdfAssetClassID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAssetClassID.Value), "", true, true, BL_Common.Common.Enum_SituationID.Two);

                                            //    hdfNumberingSystemID.Value = My_DataRow["NumberingsystemID"].ToString();
                                            //    txtNumberingTypeDescription.Text = My_DataRow["NumberingSystem"].ToString();
                                            //    Set_Numberingsystem();
                                            //}
                                            //else
                                            //{
                                            //    Set_Focus_To_Next_Control(txtAssetClassCode);

                                            //}
                                            if (hdfAssetClassID.Value != "")
                                            {
                                                DataRow My_DataRow;
                                                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MAssetClassDefination, txtAssetClassCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtAssetClassCode.ID, out My_DataRow, Convert.ToInt32(hdfAssetClassID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAssetClassID.Value), txtAssetClassCode.Text, true, true, BL_Common.Common.Enum_SituationID.Two);

                                                hdfNumberingSystemID.Value = My_DataRow["NumberingsystemID"].ToString();
                                                txtNumberingTypeDescription.Text = My_DataRow["NumberingSystem"].ToString();
                                                Set_Numberingsystem();
                                                if ((bool)ViewState["AutomaticNumberingSystem"] == false)
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetDescription);

                                                }
                                            }
                                            else
                                            {
                                                Set_Focus_To_Next_Control(txtAssetClassCode);
                                            }
                                        }
                                    }
                                    break;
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
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocumentNoFrom);
                                            }
                                            else
                                            {
                                                Set_Focus_To_Next_Control(txtSupplierCode);
                                            }
                                        }
                                    }
                                    break;
                                //case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_MCompany:
                                //    {
                                //        if (varSearchComponent[2].ToString() == txtCompanyCode.ID.ToString())
                                //        {
                                //            varControlArrayList.Add(hdfCompanyID);
                                //            varControlArrayList.Add(txtCompanyCode);
                                //            varControlArrayList.Add(txtCompany);

                                //            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                //            Set_Focus_To_Next_Control(txtCompanyCode);
                                //        }
                                //    }
                                //    break;
                                //case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetLocation:
                                //    {
                                //        if (varSearchComponent[2].ToString() == txtAssetLocationCode.ID.ToString())
                                //        {
                                //            varControlArrayList.Add(hdfAssetLocationID);
                                //            varControlArrayList.Add(txtAssetLocationCode);
                                //            varControlArrayList.Add(txtAssetLocation);

                                //            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                //            Set_Focus_To_Next_Control(txtAssetLocationCode);
                                //        }
                                //    }
                                //    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany:
                                    {
                                        //string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

                                        if (varSearchComponent_Grid[2] == grdAssetTagDetail.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAssetTagDetail_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdAssetTagDetail_CompanyCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAssetTagDetail_CompanyID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAssetTagDetail_CompanyCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAssetTagDetail_Company].Controls[0] as TextBox);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                hdfSearchComponent.Value = "";
                                                if (((e1.Item as GridEditableItem)[pconst_grdAssetTagDetail_CompanyID].Controls[0] as RadNumericTextBox).Text != "")
                                                {
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAssetTagDetail_AssetLocationCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAssetTagDetail_AssetLocation].Controls[0] as TextBox));
                                                    }
                                                }
                                                else
                                                {
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAssetTagDetail_CompanyCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAssetTagDetail_Company].Controls[0] as TextBox));
                                                    }
                                                }
                                            }
                                            Session["grdAssetTagDetail_Row"] = null;
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetLocation:
                                    {
                                        //string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
                                        if (varSearchComponent_Grid[2] == grdAssetTagDetail.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAssetTagDetail_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdAssetTagDetail_AssetLocationCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAssetTagDetail_AssetLocationID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAssetTagDetail_AssetLocationCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAssetTagDetail_AssetLocation].Controls[0] as TextBox);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                hdfSearchComponent.Value = "";
                                                if (((e1.Item as GridEditableItem)[pconst_grdAssetTagDetail_AssetLocationID].Controls[0] as RadNumericTextBox).Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAssetTagDetail_BusinessUsePercentage].Controls[0] as RadNumericTextBox));
                                                    //if (objLogin_Information.MultiLanguageSupported == true)
                                                    //{
                                                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAssetTagDetail_CostCenterCode].Controls[0] as TextBox));
                                                    //}
                                                    //else
                                                    //{
                                                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAssetTagDetail_CostCenter].Controls[0] as TextBox));
                                                    //}
                                                }
                                                else
                                                {
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAssetTagDetail_AssetLocationCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAssetTagDetail_AssetLocation].Controls[0] as TextBox));
                                                    }
                                                }
                                            }
                                            Session["grdAssetTagDetail_Row"] = null;
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationCategory:
                                    {
                                        //string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
                                        if (varSearchComponent_Grid[2] == grdAssetTagDetail.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAssetTagDetail_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdAssetTagDetail_DepreciationCategoryCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAssetTagDetail_DepreciationCategoryID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAssetTagDetail_DepreciationCategoryCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAssetTagDetail_DepreciationCategory].Controls[0] as TextBox);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                hdfSearchComponent.Value = "";
                                                if (((e1.Item as GridEditableItem)[pconst_grdAssetTagDetail_DepreciationCategoryID].Controls[0] as RadNumericTextBox).Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAssetTagDetail_InServiceDate].FindControl("txtInServiceDate")));
                                                }
                                                else
                                                {
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAssetTagDetail_DepreciationCategoryCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAssetTagDetail_DepreciationCategory].Controls[0] as TextBox));
                                                    }
                                                }
                                            }
                                            Session["grdAssetTagDetail_Row"] = null;
                                        }
                                    }
                                    break;

                            }
                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                            hdfSoftwareSubComponentID.Value = "";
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

        //protected void calCapitalizationDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceCapitalizationDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calCapitalizationDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(dtpCapitalizationDate);
        //}

        //protected void calReferenceDocumentDateFrom_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceReferenceDocumentDateFrom.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calReferenceDocumentDateFrom.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(dtpReferenceDocumentDateFrom);
        //}

        //protected void calReferenceDocumentDateTo_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceReferenceDocumentDateTo.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calReferenceDocumentDateTo.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(dtpReferenceDocumentDateTo);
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
        //            Set_Calendar_Property(sender, varSelectedDate);
        //            Set_Focus_To_Next_Control(sender as TextBox);
        //        }
        //    }
        //    catch
        //    {
        //        (sender as TextBox).Text = "";
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
        //        throw;
        //    }
        //}


        //protected void calInServiceDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    GridEditableItem itm = (sender as Calendar).NamingContainer as GridEditableItem;
        //    PopupControlExtender pceInServiceDate = (PopupControlExtender)(sender as Calendar).Parent.FindControl("pceInServiceDate");
        //    pceInServiceDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (sender as Calendar).SelectedDate.ToShortDateString()));
        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (itm[pconst_grdAssetTagDetail_CompanyCode].Controls[0] as TextBox));
        //}
        //protected void calInServiceDate_VisibleMonthChanged(object sender, MonthChangedEventArgs e)
        //{
        //    Page page = HttpContext.Current.CurrentHandler as Page;

        //    GridEditableItem itm = (sender as Calendar).NamingContainer as GridEditableItem;
        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (itm[grdAssetTagDetail.Columns[pconst_grdAssetTagDetail_ColIndex_InServiceDate].UniqueName].FindControl("txtInServiceDate") as TextBox));

        //}
        //protected void txtInServiceDate_TextChanged(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        GridEditableItem itm = (sender as TextBox).NamingContainer as GridEditableItem;

        //        System.DateTime varSelectedDate;
        //        if (System.DateTime.TryParse(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (sender as TextBox).Text), out varSelectedDate) == false)
        //        {
        //            (sender as TextBox).Text = "";
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
        //        }
        //        else
        //        {
        //            (sender as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(varSelectedDate).ToShortDateString());
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (itm[pconst_grdAssetTagDetail_CompanyCode].Controls[0] as TextBox));
        //        }
        //        (itm[pconst_grdAssetTagDetail_InServiceDate].FindControl("calInServiceDate") as Calendar).SelectedDate = varSelectedDate;
        //        (itm[pconst_grdAssetTagDetail_InServiceDate].FindControl("calInServiceDate") as Calendar).VisibleDate = varSelectedDate;
        
        //    }
        //    catch
        //    {
        //        (sender as TextBox).Text = "";
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
        //        throw;
        //    }
        //}


        //private void Set_Calendar_Property(object sender, DateTime varDate)
        //{
        //    if ((sender as TextBox).ID == dtpCapitalizationDate.ID)
        //    {
        //        calCapitalizationDate.VisibleDate = varDate;
        //        calCapitalizationDate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == dtpReferenceDocumentDateFrom.ID)
        //    {
        //        calReferenceDocumentDateFrom.VisibleDate = varDate;
        //        calReferenceDocumentDateFrom.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == dtpReferenceDocumentDateTo.ID)
        //    {
        //        calReferenceDocumentDateTo.VisibleDate = varDate;
        //        calReferenceDocumentDateTo.SelectedDate = varDate;
        //    }

        //}
    }
}
