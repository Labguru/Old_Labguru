using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using Telerik.Web.UI;
using System.Collections;
using CrystalDecisions.CrystalReports.Engine;
using AjaxControlToolkit;

namespace DentaSoft.Account
{
    public partial class pg_acc_TAssetDisposal : System.Web.UI.Page
    {
        #region Variables_Declaration

        const byte pconstDataSet_Table_AssetDisposal = 0;
        const byte pconstDataSet_Table_AssetDisposal_Detail_DataSet = 0;
        //*** Changes required if module is different
        WS_DentaSoft.WS_Account objWS_Account;
        //WS_DentaSoft.WS_Logistic objWS_Logistic;
        WS_DentaSoft.WS_Common objWS_Common;
        WS_DentaSoft.WS_Reports objWS_Report;
        int pvarDataSet_RowCounter;

        const string pconst_grdAssetInformation_Edit = "Edit";
        const string pconst_grdAssetInformation_Delete = "Delete";
        const string pconst_grdAssetInformation_AssetDisposalDetailID = "AssetDisposalDetailID";
        const string pconst_grdAssetInformation_ReferenceID = "ReferenceID";
        const string pconst_grdAssetInformation_AssetDisposalID = "AssetDisposalID";
        const string pconst_grdAssetInformation_AssetInformationID = "AssetInformationID#";
        const string pconst_grdAssetInformation_AssetInformationCode = "AssetInformationCode";
        const string pconst_grdAssetInformation_AssetInformation = "AssetInformation";
        const string pconst_grdAssetInformation_AssetInformationTagDetailID = "AssetInformationTagDetailID#";
        const string pconst_grdAssetInformation_TagCode = "TagCode@";
        const string pconst_grdAssetInformation_TagDescription = "TagDescription$";
        const string pconst_grdAssetInformation_AssetLocationID = "AssetLocationID";
        const string pconst_grdAssetInformation_AssetLocationCode = "AssetLocationCode@";
        const string pconst_grdAssetInformation_AssetLocation = "AssetLocation";
        const string pconst_grdAssetInformation_AssetClassID = "AssetClassDefinationID";
        const string pconst_grdAssetInformation_AssetClassCode = "AssetClassDefinationCode@";
        const string pconst_grdAssetInformation_AssetClass = "AssetClassDefination";
        const string pconst_grdAssetInformation_AssetCost = "TagCost";
        const string pconst_grdAssetInformation_CumulativeDepreciation = "CumulativeDepericiationAmount";
        const string pconst_grdAssetInformation_AssetBookValue = "AssetBookValue";
        const string pconst_grdAssetInformation_RetirementTypeID = "RetirementTypeID#";
        const string pconst_grdAssetInformation_RetirementType = "RetirementType";
        const string pconst_grdAssetInformation_RetirementDate = "RetirementDate#";
        const string pconst_grdAssetInformation_OneTimeRegularID = "OneTimeRegularID";
        const string pconst_grdAssetInformation_OneTimeRegularIDComp = "OneTimeRegularID#";
        const string pconst_grdAssetInformation_OneTimeRegular = "OneTimeRegular";
        const string pconst_grdAssetInformation_CustomerID = "CustomerID";
        const string pconst_grdAssetInformation_CustomerIDcomp = "CustomerID#";
        const string pconst_grdAssetInformation_CustomerCode = "CustomerCode@";
        const string pconst_grdAssetInformation_Customer = "Customer$";
        const string pconst_grdAssetInformation_CustomerName = "CustomerName";
        const string pconst_grdAssetInformation_CustomerNamecomp = "CustomerName#";
        const string pconst_grdAssetInformation_CustomerName1 = "CustomerName1";
        const string pconst_grdAssetInformation_CustomerName1Comp = "CustomerName1#";
        const string pconst_grdAssetInformation_SaleValue = "SaleValue";
        const string pconst_grdAssetInformation_SaleValueComp = "SaleValue#";
        const string pconst_grdAssetInformation_GainLossAmount = "GainLossAmount";
        const string pconst_grdAssetInformation_Remark = "Remark";
        const string pconst_grdAssetInformation_Remark1 = "Remark1";
        const string pconst_grdAssetInformation_SerialNo = "SerialNo";
        const string pconst_grdAssetInformation_Createdby = "Createdby";
        const string pconst_grdAssetInformation_CreationDate = "CreationDate";
        const string pconst_grdAssetInformation_ModifyBy = "ModifyBy";
        const string pconst_grdAssetInformation_ModificationDate = "ModificationDate";

        const string pconst_grdAssetInformation_RetirementDate_TextBoxID = "txtRetirementDate";
        const string pconst_grdAssetInformation_RetirementDate_CalenderID = "calRetirementDate";


        const int pconst_grdAssetInformation_ColIndex_Edit = 0;
        const int pconst_grdAssetInformation_ColIndex_Delete = 1;
        const int pconst_grdAssetInformation_ColIndex_AssetDisposalDetailID = 2;
        const int pconst_grdAssetInformation_ColIndex_ReferenceID = 3;
        const int pconst_grdAssetInformation_ColIndex_AssetDisposalID = 4;
        const int pconst_grdAssetInformation_ColIndex_AssetInformationID = 5;
        const int pconst_grdAssetInformation_ColIndex_AssetInformationCode = 6;
        const int pconst_grdAssetInformation_ColIndex_AssetInformation = 7;
        const int pconst_grdAssetInformation_ColIndex_AssetInformationTagDetailID = 8;
        const int pconst_grdAssetInformation_ColIndex_TagCode = 9;
        const int pconst_grdAssetInformation_ColIndex_TagDescription = 10;
        const int pconst_grdAssetInformation_ColIndex_AssetLocationID = 11;
        const int pconst_grdAssetInformation_ColIndex_AssetLocationCode = 12;
        const int pconst_grdAssetInformation_ColIndex_AssetLocation = 13;
        const int pconst_grdAssetInformation_ColIndex_AssetClassID = 14;
        const int pconst_grdAssetInformation_ColIndex_AssetClassCode = 15;
        const int pconst_grdAssetInformation_ColIndex_AssetClass = 16;
        const int pconst_grdAssetInformation_ColIndex_AssetCost = 17;
        const int pconst_grdAssetInformation_ColIndex_CumulativeDepreciation = 18;
        const int pconst_grdAssetInformation_ColIndex_AssetBookValue = 19;
        const int pconst_grdAssetInformation_ColIndex_RetirementTypeID = 20;
        const int pconst_grdAssetInformation_ColIndex_RetirementType = 21;
        const int pconst_grdAssetInformation_ColIndex_RetirementDate = 22;
        const int pconst_grdAssetInformation_ColIndex_OneTimeRegularID = 23;
        const int pconst_grdAssetInformation_ColIndex_OneTimeRegular = 24;
        const int pconst_grdAssetInformation_ColIndex_CustomerID = 25;
        const int pconst_grdAssetInformation_ColIndex_CustomerCode = 26;
        const int pconst_grdAssetInformation_ColIndex_Customer = 27;
        const int pconst_grdAssetInformation_ColIndex_CustomerName = 28;
        const int pconst_grdAssetInformation_ColIndex_CustomerName1 = 29;
        const int pconst_grdAssetInformation_ColIndex_SaleValue = 30;
        const int pconst_grdAssetInformation_ColIndex_GainLossAmount = 31;
        const int pconst_grdAssetInformation_ColIndex_Remark = 32;
        const int pconst_grdAssetInformation_ColIndex_Remark1 = 33;
        const int pconst_grdAssetInformation_ColIndex_SerialNo = 34;
        const int pconst_grdAssetInformation_ColIndex_Createdby = 35;
        const int pconst_grdAssetInformation_ColIndex_CreationDate = 36;
        const int pconst_grdAssetInformation_ColIndex_ModifyBy = 37;
        const int pconst_grdAssetInformation_ColIndex_ModificationDate = 38;

        #endregion

        #region Set_Validator_Message
        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvOrganizationUnit.ErrorMessage = (Session["FI_aa_tAssetDisposal_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvNumberingType.ErrorMessage = (Session["FI_aa_tAssetDisposal_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvDisposalNo.ErrorMessage = (Session["FI_aa_tAssetDisposal_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvDisposalDate.ErrorMessage = (Session["FI_aa_tAssetDisposal_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvStatus.ErrorMessage = (Session["FI_aa_tAssetDisposal_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                rqfvEntryDate.ErrorMessage = (Session["FI_aa_tAssetDisposal_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                rqfvReversalDate.ErrorMessage = (Session["FI_aa_tAssetDisposal_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }

        }
        #endregion

        #region Set_Navigate_Button
        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["FI_aa_TAssetDisposal_DataSet"] == null ? null : (Session["FI_aa_TAssetDisposal_DataSet"] as DataSet).Tables[pconstDataSet_Table_AssetDisposal]), Convert.ToInt32(ViewState["DataSet_RowCounter"]), pnlNavigationButton);
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["FI_aa_TAssetDisposal_DataSet"] == null ? null : (Session["FI_aa_TAssetDisposal_DataSet"] as DataSet).Tables[pconstDataSet_Table_AssetDisposal]), Convert.ToInt32(ViewState["DataSet_RowCounter"]), pnlNavigationButton_Top);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }
        #endregion

        #region Set_Operation_Button
        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["FI_aa_TAssetDisposal_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["FI_aa_TAssetDisposal_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["FI_aa_TAssetDisposal_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["FI_aa_TAssetDisposal_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton_Top, true);
                Set_Navigate_Button();
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton, (Session["FI_aa_TAssetDisposal_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton_Top, (Session["FI_aa_TAssetDisposal_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));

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
            //objWS_Logistic = new WS_DentaSoft.WS_Logistic();
            objWS_Common = new WS_DentaSoft.WS_Common();
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_aa_TAssetDisposalDetail"];
            try
            {
                DateTime varEffectiveFrom;
                DateTime varEffectiveTo;

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize ? true : false), false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["FI_aa_tAssetdisposal_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (cmbStatus.SelectedValue != Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled)))
                {
                    varEffectiveFrom = Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
                    varEffectiveTo = Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));// == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)

                    if (BL_Common.Form_Common_Method.TransactionDate_Validation(Session, ajxmngr, lblDisposalDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpDisposalDate.SelectedDate.ToString())), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToInt32(cmbNumberingType.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDisposalDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblEntryDate, lblDisposalDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString())), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpDisposalDate.SelectedDate.ToString()))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdAssetInformation, false) == false)
                    {
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["FI_aa_TAssetDisposalDetail"] as DataSet).Tables[0], pconst_grdAssetInformation_AssetInformationCode, pconst_grdAssetInformation_Delete, false) == false)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAssetInformation);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdAssetInformation, (Session["FI_aa_TAssetDisposalDetail"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdAssetInformation_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdAssetInformation_ColIndex_TagCode, pconst_grdAssetInformation_ColIndex_RetirementTypeID) == false)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAssetInformation);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                byte varSituationID = (byte)BL_Common.Common.Enum_SituationID.None;
                Page page = HttpContext.Current.CurrentHandler as Page;

                DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_TAssetDisposal)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_TAssetDisposal)] as DataSet);

                if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_TAssetDisposal), Convert.ToInt32(ViewState["AssetDisposalID"]), Convert.ToInt32(ViewState["ReferenceID"]), varSituationID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_TAssetDisposal)] = SQL_MyDataSet_MultiLanguage_Information;

                if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse))))
                {
                    if (dtpReversalDate.SelectedDate == null)
                    {
                        ajxmngr.Alert((Session["FI_aa_TAssetDisposal_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReversalDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    DataSet Sql_MyDataSet = new DataSet();
                    Sql_MyDataSet = (DataSet)Session["FI_aa_TAssetDisposal_DataSet"];

                    if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblReversalDate, lblDisposalDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString())), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpDisposalDate.SelectedDate.ToString()))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReversalDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    //if (Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : dtpReversalDate.SelectedDate).Date < Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_AssetDisposal].Rows[pvarDataSet_RowCounter]["AuthorizationDate"] == DBNull.Value ? objLogin_Information.ServerDate.Date : Sql_MyDataSet.Tables[pconstDataSet_Table_AssetDisposal].Rows[pvarDataSet_RowCounter]["AuthorizationDate"]).Date)
                    //{
                    //    ajxmngr.Alert((Session["FI_aa_TAssetDisposal_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirty]["Description"].ToString());
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReversalDate);
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //}




                    byte varReturnValue = 0;
                    varReturnValue = objWS_Account.FI_aa_tAssetdisposal_SavingValidationsDetail(Convert.ToInt32(hdfDisposalID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDisposalID.Value), Convert.ToInt32(ViewState["ReferenceID"]), objLogin_Information.LoginCompanyID, 0, 0, 0, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString())), Convert.ToByte(BL_Common.Common.Enum_SituationID.Two));
                    switch (varReturnValue)
                    {
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine:
                            {
                                ajxmngr.Alert((Session["FI_aa_TAssetDisposal_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDisposalNo);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                    }
                }


                if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)) || (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize)))
                {
                    int varReturnValue = 0;
                    varReturnValue = objWS_Account.FI_aa_tAssetdisposal_SavingValidations(Convert.ToInt32(hdfOrganizationUnitID.Value));

                    //$$ Organization Unit Deactivate validation ***
                    switch (varReturnValue)
                    {
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen:
                            {
                                ajxmngr.Alert((Session["FI_aa_TAssetDisposal_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }

                    }
                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAssetInformation_Delete]) == false)
                        {

                            int varOutputRowCounter = 0;
                            decimal varMinimumRate = 0;
                            decimal varMaximumRate = 0;
                            varReturnValue = objWS_Common.Saving_Validation(BL_Common.Common.Enum_GridType.EditDelete, BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_TAssetDisposal,
                                (Session["FI_aa_TAssetDisposalDetail"] as DataSet).Tables[pconstDataSet_Table_AssetDisposal_Detail_DataSet], true,
                                Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpDisposalDate.SelectedDate.ToString())), Convert.ToByte(objLogin_Information.LocalCurrencyID),
                                Convert.ToInt32(ViewState["ReferenceID"]), 0, Convert.ToInt32(objLogin_Information.LoginCompanyID),
                                Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0,
                                0, 0, 0, 0, 0, 0, 0, false, out varOutputRowCounter, out varMaximumRate, out varMinimumRate);

                            switch (varReturnValue)
                            {
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen:
                                    {
                                        ajxmngr.Alert((Session["FI_aa_TAssetDisposal_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAssetInformation, varOutputRowCounter, pconst_grdAssetInformation_AssetInformationCode, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen:
                                    {
                                        ajxmngr.Alert((Session["FI_aa_TAssetDisposal_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAssetInformation, varOutputRowCounter, pconst_grdAssetInformation_AssetInformationCode, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen:
                                    {
                                        ajxmngr.Alert((Session["FI_aa_TAssetDisposal_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAssetInformation, varOutputRowCounter, pconst_grdAssetInformation_AssetInformationCode, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty:
                                    {
                                        ajxmngr.Alert((Session["FI_aa_TAssetDisposal_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAssetInformation, varOutputRowCounter, pconst_grdAssetInformation_AssetInformationCode, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne:
                                    {
                                        ajxmngr.Alert((Session["FI_aa_TAssetDisposal_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAssetInformation, varOutputRowCounter, pconst_grdAssetInformation_AssetInformationCode, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo:
                                    {
                                        ajxmngr.Alert((Session["FI_aa_TAssetDisposal_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAssetInformation, varOutputRowCounter, pconst_grdAssetInformation_AssetInformationCode, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree:
                                    {
                                        ajxmngr.Alert((Session["FI_aa_TAssetDisposal_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAssetInformation, varOutputRowCounter, pconst_grdAssetInformation_AssetInformationCode, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour:
                                    {
                                        ajxmngr.Alert((Session["FI_aa_TAssetDisposal_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAssetInformation, varOutputRowCounter, pconst_grdAssetInformation_AssetInformationCode, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive:
                                    {
                                        ajxmngr.Alert((Session["FI_aa_TAssetDisposal_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAssetInformation, varOutputRowCounter, pconst_grdAssetInformation_TagCode, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix:
                                    {
                                        ajxmngr.Alert((Session["FI_aa_TAssetDisposal_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDisposalDate);
                                        //BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdAssetInformation, varOutputRowCounter, pconst_grdAssetInformation_TagCode, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven:
                                    {
                                        ajxmngr.Alert((Session["FI_aa_TAssetDisposal_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDisposalDate);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight:
                                    {
                                        ajxmngr.Alert((Session["FI_aa_TAssetDisposal_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDisposalDate);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }

                            }

                        }

                    }
                    //$$ GeneralLedgerAccount Deactivate, Tolerence Limit & Tolerence Percentage Validation ***
                    //$$ Account Invalid User & Account Not Allowed Validation ***
                }
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAssetInformation_Delete]) == false)
                    {
                        if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAssetInformation_RetirementTypeID.Remove(pconst_grdAssetInformation_RetirementTypeID.Length - 1)]) == 0)
                        {
                            ajxmngr.Alert((Session["FI_aa_TAssetDisposal_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAssetInformation, i, pconst_grdAssetInformation_RetirementTypeID, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                        if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAssetInformation_RetirementTypeID.Remove(pconst_grdAssetInformation_RetirementTypeID.Length - 1)]) == ((byte)BL_Common.Common.Enum_Auto_fi_aa_retirementtype.Sale))
                        {
                            if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAssetInformation_OneTimeRegularIDComp.Remove(pconst_grdAssetInformation_OneTimeRegularIDComp.Length - 1)]) == 0)
                            {
                                ajxmngr.Alert((Session["FI_aa_TAssetDisposal_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAssetInformation, i, pconst_grdAssetInformation_OneTimeRegularIDComp, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }

                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }

            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }
        #endregion

        #region Set_Control_Value_From_DataSet
        private void Set_Control_Value_From_DataSet()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {

                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                ViewState["AssetDisposalID"] = (Session["FI_aa_TAssetDisposal_DataSet"] as DataSet).Tables[pconstDataSet_Table_AssetDisposal].Rows[pvarDataSet_RowCounter]["AssetDisposalID"].ToString();
                ViewState["ReferenceID"] = (Session["FI_aa_TAssetDisposal_DataSet"] as DataSet).Tables[pconstDataSet_Table_AssetDisposal].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();
                hdfDisposalID.Value = (Session["FI_aa_TAssetDisposal_DataSet"] as DataSet).Tables[pconstDataSet_Table_AssetDisposal].Rows[pvarDataSet_RowCounter]["AssetDisposalID"].ToString();
                hdfOrganizationUnitID.Value = (Session["FI_aa_TAssetDisposal_DataSet"] as DataSet).Tables[pconstDataSet_Table_AssetDisposal].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOrganizationUnitCode.Text = (Session["FI_aa_TAssetDisposal_DataSet"] as DataSet).Tables[pconstDataSet_Table_AssetDisposal].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationUnit.Text = (Session["FI_aa_TAssetDisposal_DataSet"] as DataSet).Tables[pconstDataSet_Table_AssetDisposal].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_TAssetDisposal, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, 0, 0, 0, 0, true, true);
                cmbNumberingType.SelectedValue = (Session["FI_aa_TAssetDisposal_DataSet"] as DataSet).Tables[pconstDataSet_Table_AssetDisposal].Rows[pvarDataSet_RowCounter]["NumberingsystemID"].ToString();
                txtNumberingDescription.Text = (Session["FI_aa_TAssetDisposal_DataSet"] as DataSet).Tables[pconstDataSet_Table_AssetDisposal].Rows[pvarDataSet_RowCounter]["Numberingsystem"].ToString();
                cmbNumberingType.Enabled = false;
                Set_Numbering_System_ViewState();
                txtDisposalNo.Text = (Session["FI_aa_TAssetDisposal_DataSet"] as DataSet).Tables[pconstDataSet_Table_AssetDisposal].Rows[pvarDataSet_RowCounter]["Transactionnumber"].ToString();

                dtpDisposalDate.SelectedDate = Convert.ToDateTime((Session["FI_aa_TAssetDisposal_DataSet"] as DataSet).Tables[pconstDataSet_Table_AssetDisposal].Rows[pvarDataSet_RowCounter]["Transactiondate"]);
                //Set_Calendar_Property(dtpDisposalDate, Convert.ToDateTime((Session["FI_aa_TAssetDisposal_DataSet"] as DataSet).Tables[pconstDataSet_Table_AssetDisposal].Rows[pvarDataSet_RowCounter]["Transactiondate"]));


                cmbStatus.SelectedValue = (Session["FI_aa_TAssetDisposal_DataSet"] as DataSet).Tables[pconstDataSet_Table_AssetDisposal].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();
                ViewState["StatusID"] = Convert.ToByte(cmbStatus.SelectedValue);
                txtReferenceEntryNumber.Text = (Session["FI_aa_TAssetDisposal_DataSet"] as DataSet).Tables[pconstDataSet_Table_AssetDisposal].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"].ToString();

                dtpEntryDate.SelectedDate = Convert.ToDateTime((Session["FI_aa_TAssetDisposal_DataSet"] as DataSet).Tables[pconstDataSet_Table_AssetDisposal].Rows[pvarDataSet_RowCounter]["EntryDate"]);
                //Set_Calendar_Property(dtpEntryDate, Convert.ToDateTime((Session["FI_aa_TAssetDisposal_DataSet"] as DataSet).Tables[pconstDataSet_Table_AssetDisposal].Rows[pvarDataSet_RowCounter]["EntryDate"]));

                txtRemark.Text = (Session["FI_aa_TAssetDisposal_DataSet"] as DataSet).Tables[pconstDataSet_Table_AssetDisposal].Rows[pvarDataSet_RowCounter]["Remark"].ToString();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDisposalNo);
                txtReversalNumber.Text = (Session["FI_aa_TAssetDisposal_DataSet"] as DataSet).Tables[pconstDataSet_Table_AssetDisposal].Rows[pvarDataSet_RowCounter]["ReversalTransactionNumber"].ToString();
                if (((Session["FI_aa_TAssetDisposal_DataSet"] as DataSet).Tables[pconstDataSet_Table_AssetDisposal].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]) == DBNull.Value)
                {
                    dtpReversalDate.SelectedDate = null;
                }
                else
                {
                    dtpReversalDate.SelectedDate = Convert.ToDateTime((Session["FI_aa_TAssetDisposal_DataSet"] as DataSet).Tables[pconstDataSet_Table_AssetDisposal].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]);
                    //Set_Calendar_Property(dtpReversalDate, Convert.ToDateTime((Session["FI_aa_TAssetDisposal_DataSet"] as DataSet).Tables[pconstDataSet_Table_AssetDisposal].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]));

                }
                txtReversalRemark.Text = (Session["FI_aa_TAssetDisposal_DataSet"] as DataSet).Tables[pconstDataSet_Table_AssetDisposal].Rows[pvarDataSet_RowCounter]["ReversalRemark"].ToString();
                Set_Control_Status_Wise();
                statusChanged();
                //Grid New Code
                ViewState["Set_Edit_Delete_Column"] = true;
                ActivateRelatedButtons();
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["AssetDisposalID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, "", "", 0, false);

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_TAssetDisposal)] = null;

                lblCreatedBy.Text = (Session["FI_aa_TAssetDisposal_DataSet"] as DataSet).Tables[pconstDataSet_Table_AssetDisposal].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Session["FI_aa_TAssetDisposal_DataSet"] as DataSet).Tables[pconstDataSet_Table_AssetDisposal].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModifyBy.Text = (Session["FI_aa_TAssetDisposal_DataSet"] as DataSet).Tables[pconstDataSet_Table_AssetDisposal].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Session["FI_aa_TAssetDisposal_DataSet"] as DataSet).Tables[pconstDataSet_Table_AssetDisposal].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());
                lblAuthorizedBy.Text = (Session["FI_aa_TAssetDisposal_DataSet"] as DataSet).Tables[pconstDataSet_Table_AssetDisposal].Rows[pvarDataSet_RowCounter]["AuthorizedBy"].ToString();
                lblAuthorizationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Session["FI_aa_TAssetDisposal_DataSet"] as DataSet).Tables[pconstDataSet_Table_AssetDisposal].Rows[pvarDataSet_RowCounter]["AuthorizationDate"].ToString());
                lblReversedBy.Text = (Session["FI_aa_TAssetDisposal_DataSet"] as DataSet).Tables[pconstDataSet_Table_AssetDisposal].Rows[pvarDataSet_RowCounter]["ReversedBy"].ToString();
                lblReversedDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Session["FI_aa_TAssetDisposal_DataSet"] as DataSet).Tables[pconstDataSet_Table_AssetDisposal].Rows[pvarDataSet_RowCounter]["ReversedDate"].ToString());



                //lblCreationDate.Text = Convert.ToDateTime((Session["FI_aa_TAssetDisposal_DataSet"] as DataSet).Tables[pconstDataSet_Table_AssetDisposal].Rows[pvarDataSet_RowCounter]["CreationDate"]).ToString("dd-MM-yyyy hh:mm:ss tt");
                //lblModificationDate.Text = Convert.ToDateTime((Session["FI_aa_TAssetDisposal_DataSet"] as DataSet).Tables[pconstDataSet_Table_AssetDisposal].Rows[pvarDataSet_RowCounter]["ModificationDate"]).ToString("dd-MM-yyyy hh:mm:ss tt");
                //lblAuthorizationDate.Text = Convert.ToDateTime((Session["FI_aa_TAssetDisposal_DataSet"] as DataSet).Tables[pconstDataSet_Table_AssetDisposal].Rows[pvarDataSet_RowCounter]["AuthorizationDate"]).ToString("dd-MM-yyyy hh:mm:ss tt");
                //lblReversedDate.Text = Convert.ToDateTime((Session["FI_aa_TAssetDisposal_DataSet"] as DataSet).Tables[pconstDataSet_Table_AssetDisposal].Rows[pvarDataSet_RowCounter]["ReversedDate"]).ToString("dd-MM-yyyy hh:mm:ss tt");

                txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Session["FI_aa_TAssetDisposal_DataSet"] as DataSet).Tables[pconstDataSet_Table_AssetDisposal].Rows.Count.ToString());
                txtRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Session["FI_aa_TAssetDisposal_DataSet"] as DataSet).Tables[pconstDataSet_Table_AssetDisposal].Rows.Count.ToString());
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
        }
        #endregion

        #region Update_Into_DataSet
        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                Sql_MyDataSet = (Session["FI_aa_TAssetDisposal_DataSet"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                // *** Screen wise changes
                if ((bool)ViewState["AutomaticNumberingSystem"] == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_AssetDisposal].Rows[pvarDataSet_RowCounter]["Transactionnumber"] = txtDisposalNo.Text.Trim();
                }

                Sql_MyDataSet.Tables[pconstDataSet_Table_AssetDisposal].Rows[pvarDataSet_RowCounter]["Transactiondate"] = Convert.ToDateTime(dtpDisposalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpDisposalDate.SelectedDate.ToString())));
                Sql_MyDataSet.Tables[pconstDataSet_Table_AssetDisposal].Rows[pvarDataSet_RowCounter]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
                Sql_MyDataSet.Tables[pconstDataSet_Table_AssetDisposal].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"] = txtReferenceEntryNumber.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_AssetDisposal].Rows[pvarDataSet_RowCounter]["EntryDate"] = Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString())));
                Sql_MyDataSet.Tables[pconstDataSet_Table_AssetDisposal].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemark.Text.Trim();

                Sql_MyDataSet.AcceptChanges();
                Session["FI_aa_TAssetDisposal_DataSet"] = Sql_MyDataSet;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                varReturnVal = false;
            }
            finally
            {
                Sql_MyDataSet = null;
            }

            return varReturnVal;
        }
        #endregion

        #region Search_Detail_Information //Grid New Code
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varAssetDisposalID, int varReferenceID, bool varFromPageLoad, string varFromAssetInformationNo, string varToAssetInformationNo, int varAssetLocationID, bool varFromGetDetail)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdAssetInformation);
                if (varFromPageLoad == true && varAssetDisposalID == 0)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdAssetInformation);
                    Session["FI_aa_TAssetDisposalDetail"] = SQL_MyDataSet_Detail_Information;
                    Session["FI_aa_TAssetDisposalDetail_Original"] = (Session["FI_aa_TAssetDisposalDetail"] as DataSet).Copy();
                }
                else if (varAssetDisposalID == 0 && varFromPageLoad == false && varFromGetDetail == false)
                {
                    (Session["FI_aa_TAssetDisposalDetail"] as DataSet).Tables[0].Rows.Clear();
                    Session["FI_aa_TAssetDisposalDetail_Original"] = (Session["FI_aa_TAssetDisposalDetail"] as DataSet).Copy();
                }
                else
                {
                    objWS_Account = new WS_DentaSoft.WS_Account();

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    //if (varFromGetDetail == false)
                    //{
                    //    (Session["FI_aa_TAssetDisposalDetail"] as DataSet).Tables[0].Rows.Clear();
                    //    Session["FI_aa_TAssetDisposalDetail"] = null;
                    //}
                    returnVal = objWS_Account.FI_aa_TAssetDisposal_Search_Detail_Information(varReferenceID, 0,
                      varAssetDisposalID, varFromGetDetail, varFromAssetInformationNo, varToAssetInformationNo, varAssetLocationID,
                      (Session["FI_aa_TAssetDisposalDetail"] == null ? null : varFromGetDetail == false ? null : (Session["FI_aa_TAssetDisposalDetail"] as DataSet)),
                            out SQL_MyDataSet_Detail_Information,
                            out SQL_MyDataAdapter);


                    if (returnVal == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        if (varFromGetDetail == true)
                        {
                            (Session["FI_aa_TAssetDisposalDetail"] as DataSet).Tables[0].Merge(SQL_MyDataSet_Detail_Information.Tables[0]);
                        }
                        else
                        {
                            Session["FI_aa_TAssetDisposalDetail"] = SQL_MyDataSet_Detail_Information;
                        }
                        Session["FI_aa_TAssetDisposalDetail_Original"] = (Session["FI_aa_TAssetDisposalDetail"] as DataSet).Copy();
                    }
                    //else
                    //{
                    //    Session["FI_aa_TAssetDisposalDetail"] = SQL_MyDataSet_Detail_Information;
                    //}
                    //Session["FI_aa_TAssetDisposalDetail"] = SQL_MyDataSet_Detail_Information;
                    //Session["FI_aa_TAssetDisposalDetail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        #region Set_Grid_Value_From_DataSet
        private void Set_Grid_Value_From_DataSet(int varAssetDisposalID, int varReferenceID, bool varFromPageLoad, string varFromAssetInformationNo, string varToAssetInformationNo, int varAssetLocationID, bool varFromGetDetail)
        {
            try
            {
                if (Search_Detail_Information(varAssetDisposalID, varReferenceID, varFromPageLoad, varFromAssetInformationNo, varToAssetInformationNo, varAssetLocationID, varFromGetDetail) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdAssetInformation.DataSource = (DataSet)Session["FI_aa_TAssetDisposalDetail"];
                    grdAssetInformation.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }
        #endregion

        #region Delete_From_DataSet
        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;
            try
            {
                Sql_MyDataSet.Tables[pconstDataSet_Table_AssetDisposal].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])].Delete();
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
            try
            {
                //*** Screen wise changes
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                ViewState["AssetDisposalID"] = 0;
                ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;

                txtDisposalNo.Text = "";
                dtpDisposalDate.SelectedDate = null;
                cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                ViewState["StatusID"] = 0;
                txtReferenceEntryNumber.Text = "";
                dtpEntryDate.SelectedDate = null;
                txtRemark.Text = "";
                hdfRevarsalDisposalID.Value = "";
                dtpReversalDate.SelectedDate = null;
                txtReversalRemark.Text = "";
                txtReversalNumber.Text = "";
                lblReversalDate.Font.Bold = false;
                rqfvReversalDate.Enabled = false;
                cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtNumberingDescription.Text = "";
                cmbNumberingType.Enabled = true;
                if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    SetLoginOrganizationUnitDetail();
                }
                else
                {
                    hdfOrganizationUnitID.Value = "";
                    txtOrganizationUnitCode.Text = "";
                    txtOrganizationUnit.Text = "";
                    hdfOUCalendarStartingDate.Value = "";
                    txtOrganizationUnitCode.ReadOnly = false;
                    imgbtnOrganizationUnit.Enabled = true;

                    cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    cmbNumberingType.Items.Clear();
                    txtNumberingDescription.Text = "";
                    cmbNumberingType.Enabled = true;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }

                //Set_Calendar_Property(dtpDisposalDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(dtpEntryDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(dtpReversalDate, objLogin_Information.ServerDate);

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Value_In_Controls();
                }
                else
                {
                    cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    txtNumberingDescription.Text = "";
                }
                hdfAssetFromID.Value = "";
                txtAssetCodeFrom.Text = "";
                txtAssetFrom.Text = "";
                hdfAssetToID.Value = "";
                txtAssetCodeTo.Text = "";
                txtAssetTo.Text = "";
                hdfAssetClassID.Value = "";
                txtAssetClassCode.Text = "";
                txtAssetClass.Text = "";
                hdfAssetLocationID.Value = "";
                txtAssetLocationCode.Text = "";
                txtAssetLocation.Text = "";
                Set_Control_Status_Wise();

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";
                lblAuthorizedBy.Text = "";
                lblAuthorizationDate.Text = "";
                lblReversedBy.Text = "";
                lblReversedDate.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";
                lblRecord_Top.Text = "";
                txtRecord_Top.Text = "";

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                Session["FI_aa_TAssetDisposal_DataAdapter"] = null;
                Session["FI_aa_TAssetDisposal_DataSet"] = null;
                statusChanged();
                ActivateRelatedButtons();
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["AssetDisposalID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, "", "", 0, false);

                hdfSearchComponent.Value = "";
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_TAssetDisposal)] = null;

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }
        #endregion
        protected void Set_Control_Status_Wise()
        {
            if (Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize))
            {
                txtAssetClassCode.ReadOnly = true;
                txtAssetLocationCode.ReadOnly = true;
                txtAssetCodeFrom.ReadOnly = true;
                txtAssetCodeTo.ReadOnly = true;
                imgbtnAssetClassCode.Enabled = false;
                imgbtnAssetLocationCode.Enabled = false;
                imgbtnAssetCodeFrom.Enabled = false;
                imgbtnAssetCodeTo.Enabled = false;
                btnGetDetail.Enabled = false;

            }
            else
            {
                txtAssetClassCode.ReadOnly = false;
                txtAssetLocationCode.ReadOnly = false;
                txtAssetCodeFrom.ReadOnly = false;
                txtAssetCodeTo.ReadOnly = false;
                imgbtnAssetClassCode.Enabled = true;
                imgbtnAssetLocationCode.Enabled = true;
                imgbtnAssetCodeFrom.Enabled = true;
                imgbtnAssetCodeTo.Enabled = true;
                btnGetDetail.Enabled = true;
            }
        }

        protected void txtRecord_Top_TextChanged(object sender, EventArgs e)
        {
            if (txtRecord_Top.Text != "")
            {
                txtRecord.Text = txtRecord_Top.Text;
            }
            else
            {
                txtRecord_Top.Text = "";
            }
        }

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);


            Set_Grid_Value_From_DataSet(0, objLogin_Information.LoginReferenceID, false
            , txtAssetCodeFrom.Text,
            txtAssetCodeTo.Text,
            Convert.ToInt32(hdfAssetLocationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAssetLocationID.Value), true);
            ViewState["Set_Edit_Delete_Column"] = true;
        }

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_TAssetDisposal, txtDisposalNo, txtDisposalNo.ID, imgbtnDisposalNo.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "True", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtReversalNumber, txtReversalNumber.ID, imgbtnReversalNumber.ID, "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.Asset_Disposal_Reversal);
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnit.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MAssetClassDefination, txtAssetClassCode, txtAssetClassCode.ID, imgbtnAssetClassCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation, txtAssetCodeFrom, txtAssetCodeFrom.ID, imgbtnAssetCodeFrom.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation, txtAssetCodeTo, txtAssetCodeTo.ID, imgbtnAssetCodeTo.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetLocation, txtAssetLocationCode, txtAssetLocationCode.ID, imgbtnAssetLocationCode.ID, "", 0, "");

            // By Vikram
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtNumberingDescription, txtNumberingDescription.ID, "NOBUTTON", "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_TAssetDisposal);
        }

        #endregion

        private void SetLoginOrganizationUnitDetail()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOrganizationUnitID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                hdfOUCalendarStartingDate.Value = objLogin_Information.LoginOUCalenderStartingDate.ToString();
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_TAssetDisposal, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Set_Numbering_System_ViewState();
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
            }
            else
            {
                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnit.Text = "";
                hdfOrganizationUnitID.Value = "";
                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationUnit.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        protected void Set_Default_Value_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            dtpDisposalDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            dtpEntryDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);

            //Set_Calendar_Property(dtpDisposalDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
            //Set_Calendar_Property(dtpEntryDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));

            cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
            SetLoginOrganizationUnitDetail();

        }

        //protected void Set_MultiLanguage_Attribute()
        //{
        //    if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse)))
        //    {
        //        btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_TAssetDisposal) + ",'" + ViewState["AssetDisposalID"].ToString() + "','" + ViewState["ReferenceID"] + "',0,true,'" + Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent_Functions.SundryReceipt_ReversalRemark) + "')");
        //        btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_TAssetDisposal) + ",'" + ViewState["AssetDisposalID"].ToString() + "','" + ViewState["ReferenceID"] + "',0,true,'" + Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent_Functions.SundryReceipt_ReversalRemark) + "')");
        //    }
        //    else
        //    {
        //        btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_TAssetDisposal) + ",'" + ViewState["AssetDisposalID"].ToString() + "','" + ViewState["ReferenceID"] + "',0,true,0)");
        //        btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_TAssetDisposal) + ",'" + ViewState["AssetDisposalID"].ToString() + "','" + ViewState["ReferenceID"] + "',0,true,0)");

        //    }
        //}

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            byte varSituationID = (byte)BL_Common.Common.Enum_SituationID.None;

            //if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse)))
            //{
            //    ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_TAssetDisposal) + ",'" + ViewState["AssetDisposalID"].ToString() + "','" + ViewState["ReferenceID"] + "',0,true,'" + Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent_Functions.SundryReceipt_ReversalRemark) + "')", true);
            //}
            //else
            //{
            //    ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_TAssetDisposal) + ",'" + ViewState["AssetDisposalID"].ToString() + "','" + ViewState["ReferenceID"] + "',0,true,0)", true);
            //}
            if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse)))
            {
                varSituationID = (byte)BL_Common.Common.Enum_SituationID.Two;
            }
            else
            {
                varSituationID = (byte)BL_Common.Common.Enum_SituationID.None;

            }
            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_TAssetDisposal) + ",'" + ViewState["AssetDisposalID"].ToString() + "','" + ViewState["ReferenceID"].ToString() + "',0,true," + varSituationID + ")", true);
        }

        private void ActivateRelatedButtons()
        {

            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                lnkbtnUploadDocument.Enabled = true;
                lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_ScanDocument('" + Convert.ToInt32(ViewState["AssetDisposalID"]) + "','" + Convert.ToInt32(ViewState["ReferenceID"]) + "'," + Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType) + "'," + (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_TAssetDisposal + "," + 0 + ")");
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
                objWS_Account = new WS_DentaSoft.WS_Account();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_Account.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_TAssetDisposal, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["FI_aa_TAssetDisposal_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_TAssetDisposal, hlnkHelp);
                    Fill_Combo();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Validator_Error_Message();
                    ViewState["AssetDisposalID"] = 0;
                    ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    Set_Default_Value_In_Controls();
                    ViewState["StatusID"] = cmbStatus.SelectedValue;
                    //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, (Session["FI_aa_TAssetDisposal_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmTAssetDisposal);

                    ActivateRelatedButtons();
                    //Grid New Code
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["AssetDisposalID"]), Convert.ToInt32(ViewState["ReferenceID"]), true, "", "", 0, false);
                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                    {
                        grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_Remark1].Visible = true;
                        grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_CustomerName1].Visible = true;


                    }
                    else
                    {
                        grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_Remark1].Visible = false;
                        grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_CustomerName1].Visible = false;

                    }

                    Set_Operation_Button();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    if (Request["TransactionNumber"] != null)
                    {
                        ViewState["Search_From_TextChange"] = true;
                        txtDisposalNo.Text = Request["TransactionNumber"].ToString();
                        btnSearch_Click(sender, e);
                    }

                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_Account = null;
                }
            }

        }

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_TAssetDisposal, objLogin_Information.LoginLanguageID, true);

        }

        #region Update_Into_Detail_DataSet //Grid New Code
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_aa_TAssetDisposalDetail"];

                for (int i = 0; i < grdAssetInformation.Items.Count; i++)
                {
                    // SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAssetInformation_Select] = (grdAssetInformation.Items[i][pconst_grdAssetInformation_Select].Controls[0] as CheckBox).Checked;
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAssetInformation_RetirementTypeID.Replace("#", "")] = Convert.ToByte((grdAssetInformation.Items[i][pconst_grdAssetInformation_RetirementTypeID].Controls[0] as RadComboBox).SelectedValue);
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAssetInformation_CustomerID.Replace("#", "")] = Convert.ToInt32((grdAssetInformation.Items[i][pconst_grdAssetInformation_CustomerID].Controls[0] as RadNumericTextBox).Text);
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAssetInformation_SaleValue.Replace("#", "")] = Convert.ToInt32((grdAssetInformation.Items[i][pconst_grdAssetInformation_SaleValue].Controls[0] as TextBox).Text);

                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAssetInformation_Remark] = (grdAssetInformation.Items[i][pconst_grdAssetInformation_Remark].Controls[0] as TextBox).Text;
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAssetInformation_Remark1] = (grdAssetInformation.Items[i][pconst_grdAssetInformation_Remark1].Controls[0] as TextBox).Text;
                }
                Session["FI_aa_TAssetDisposalDetail"] = SQL_MyDataSet_Detail_Information;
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

        #region Insert_Record

        private int Insert_Record(bool varFromAuthorized, out int varAssetDisposalID, out int varAssetDisposalReferenceID, out string varTransactionnumberout)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();
            varAssetDisposalID = 0;
            varAssetDisposalReferenceID = 0;
            varTransactionnumberout = "";
            int varError_Number = 0;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {

                varError_Number = objWS_Account.FI_aa_TAssetDisposal_Insert(Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                       Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue), Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                       txtDisposalNo.Text,
                       Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpDisposalDate.SelectedDate.ToString())),
                       txtReferenceEntryNumber.Text,
                       Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString())),
                       txtRemark.Text,
                       (bool)ViewState["AutomaticNumberingSystem"],
                       (Session["FI_aa_TAssetDisposalDetail"] as DataSet), ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_TAssetDisposal)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_TAssetDisposal)] as DataSet).Copy()), varFromAuthorized,
                       out varTransactionnumberout, out varAssetDisposalID, out varAssetDisposalReferenceID);


                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                        // Update_Into_DataSet();
                    }

                    ViewState["FromAuthorized"] = varFromAuthorized;
                    ViewState["AssetDisposalNo"] = varTransactionnumberout;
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
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDisposalNo);
                    }
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    }

                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);

                varError_Number = -1;
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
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
            objWS_Account = new WS_DentaSoft.WS_Account();
            int varError_Number = 0;
            DataSet Sql_MyDataSet = new DataSet();
            Sql_MyDataSet = (Session["FI_aa_TAssetDisposal_DataSet"] as DataSet);
            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {


                // varError_Number = objWS_MaterialManagement.MM_TOpeningStock_Update(Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TOpeningStock].Rows[pvarDataSet_RowCounter]["OpeningStockID"]), Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TOpeningStock].Rows[pvarDataSet_RowCounter]["ReferenceID"]), txtOpeningStockNo.Text.Trim(), Convert.ToDateTime(dtpOpeningStockDate.SelectedDate == null ? objLogin_Information.NullDate : dtpOpeningStockDate.SelectedDate), txtReferenceEntryNumber.Text.Trim(), Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate), txtRemark.Text.Trim(), (bool)ViewState["AutomaticNumberingSystem"], varFromAuthorized, (Session["MM_TOpeningStock_Detail"] as DataSet), ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock)] as DataSet).Copy()));
                varError_Number = objWS_Account.FI_aa_TAssetDisposal_Update(Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_AssetDisposal].Rows[pvarDataSet_RowCounter]["AssetDisposalID"]),
                           Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_AssetDisposal].Rows[pvarDataSet_RowCounter]["ReferenceID"]),
                           txtDisposalNo.Text,
                           Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpDisposalDate.SelectedDate.ToString())),
                           txtReferenceEntryNumber.Text,
                           Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString())),
                           txtRemark.Text,
                           (bool)ViewState["AutomaticNumberingSystem"], varFromAuthorized,
                           (Session["FI_aa_TAssetDisposalDetail"] as DataSet), ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_TAssetDisposal)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_TAssetDisposal)] as DataSet).Copy()));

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

                        Set_Control_Value_From_DataSet();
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
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDisposalNo);
                    }
                    //$$$ If Other than Unique Key Violation 
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    }

                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                varError_Number = -1;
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
            objWS_Account = new WS_DentaSoft.WS_Account();
            DataSet Sql_MyDataSet = new DataSet();
            Sql_MyDataSet = (Session["FI_aa_TAssetDisposal_DataSet"] as DataSet);

            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_TAssetDisposal), Convert.ToInt32(ViewState["AssetDisposalID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), 0, false, 0, null, null) == 0)
            {
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                if (Update_Into_DataSet() == true)
                {
                    Set_Control_Value_From_DataSet();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelSuccessful]["Description"].ToString();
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
            string varOutputReversalTransactionNumber = "";
            int varError_Number = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            varError_Number = BL_Common.Form_Common_Method.Update_Record_Status_Reverse(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.Asset_Disposal, (short)BL_Common.Common.Enum_SoftwareSubComponent.Asset_Disposal_Reversal, 0, Convert.ToInt32(ViewState["AssetDisposalID"]), Convert.ToInt32(ViewState["ReferenceID"]), 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), "", Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()))), txtReversalRemark.Text.Trim(), true, out varOutputReversalTransactionNumber, ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_TAssetDisposal)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_TAssetDisposal)] as DataSet)));

            if (varError_Number == 0)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReversedSuccessfully_WithTransaction]["Description"].ToString() + varOutputReversalTransactionNumber;
                txtReversalNumber.Text = varOutputReversalTransactionNumber;
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                if (Update_Into_DataSet())
                {
                    Set_Operation_Button();
                }
            }
            else if (varError_Number == BL_Common.Common.Const_DataSet_Table_Exceed_InvoiceNo)
            {
                ajxmngr.Alert(lblDisposalNo.Text + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Exceed_InvoiceNo]["Description"].ToString());
            }
            else if (varError_Number == BL_Common.Common.Const_DataSet_Table_No_NumberingSystem_For_Selected_TranDate)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumbSysNotAvailable_Reversal]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReversalNumber);
            }

            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReversedFailed]["Description"].ToString());
            }
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
        }

        #endregion

        protected void cmbStatus_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            statusChanged();
            btnLanguage.Attributes.Remove("onclick");
            btnLanguage_Top.Attributes.Remove("onclick");

        }

        private void statusChanged()
        {
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse)))
                {
                    pnlReversalInfo.Enabled = true;
                    lblReversalDate.Font.Bold = true;
                    rqfvReversalDate.Enabled = true;
                }
                else
                {
                    pnlReversalInfo.Enabled = false;
                    lblReversalDate.Font.Bold = false;
                    rqfvReversalDate.Enabled = false;
                }
            }
            else
            {
                pnlReversalInfo.Enabled = true;
                lblReversalDate.Font.Bold = false;
                rqfvReversalDate.Enabled = false;
            }
        }

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            ReportDocument myReportDocument = new ReportDocument();
            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_acc_MAsset_Disposal.rpt"));
            if (objWS_Report.Asset_Disposal(Session, this, myReportDocument,
                0, "", "",
                0, "", "",
                0, "", "",
                0, "", "",
                0, "",
                0, "",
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
                    int varError_Number = 0;
                    int varAssetDisposalID = 0;
                    int varAssetDisposalReferenceID = 0;
                    string varTransactionNumber = "";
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
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                    }
                                }
                                else
                                {
                                    varError_Number = Insert_Record(false, out varAssetDisposalID, out varAssetDisposalReferenceID, out varTransactionNumber);
                                }
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Authorize:
                            {
                                if ((bool)ViewState["ScreenInEditMode"] == true)
                                {
                                    Update_Record(true);
                                    if (varError_Number == 0)
                                    {
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedSuccessfully]["Description"].ToString();
                                    }
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedFailed]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                    }
                                }
                            }
                            break;


                        case (byte)BL_Common.Common.Enum_Common_Status.Canceled:
                            {
                                Cancel_Record();
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Reverse:
                            {
                                Reverse_Record(sender);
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
                    int varAssetDisposalID = 0;
                    int varAssetDisposalReferenceID = 0;
                    string varAssetDisposalNumber = "";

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
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                }
                            }
                            else
                            {
                                varError_Number = Insert_Record(true, out varAssetDisposalID, out varAssetDisposalReferenceID, out varAssetDisposalNumber);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + varAssetDisposalNumber;
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Fail]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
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
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {
                //*** Screen wise changes for parameter

                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {        //*** Screen wise changes for parameter
                    SearchResult = objWS_Account.FI_aa_TAssetDisposal_Search(0, 0, 0, 0,
                            txtDisposalNo.Text,
                            objLogin_Information.NullDate,
                            "",
                            objLogin_Information.NullDate,
                            "", txtReversalNumber.Text, out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchResult = objWS_Account.FI_aa_TAssetDisposal_Search(Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue), Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue),
                            txtDisposalNo.Text,
                            Convert.ToDateTime(dtpDisposalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpDisposalDate.SelectedDate.ToString()))),
                            txtReferenceEntryNumber.Text,
                            Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString()))),
                            txtRemark.Text, txtReversalNumber.Text, out Sql_MyDataSet, out SQL_MyDataAdapter);
                }
                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["FI_aa_TAssetDisposal_DataSet"] = Sql_MyDataSet;
                    Session["FI_aa_TAssetDisposal_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_AssetDisposal].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
            }
            finally
            {
                objWS_Account = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = (Convert.ToInt32(ViewState["DataSet_RowCounter"]) - 1);

                Set_Control_Value_From_DataSet();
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
                Set_Control_Value_From_DataSet();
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
            try
            {
                varMoveToRecordCounter = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRecord.Text)) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= (Session["FI_aa_TAssetDisposal_DataSet"] as DataSet).Tables[pconstDataSet_Table_AssetDisposal].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRecord.Text)) - 1;
                    Set_Control_Value_From_DataSet();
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnGo);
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
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
            }
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            { //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["FI_aa_TAssetDisposal_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_AssetDisposal].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["FI_aa_TAssetDisposal_DataSet"] = Sql_MyDataSet;

                        if (Convert.ToInt32(ViewState["DataSet_RowCounter"]) >= Sql_MyDataSet.Tables[pconstDataSet_Table_AssetDisposal].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();

                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();

                        //dtpDisposalDate.SelectedDate = objLogin_Information.NullDate;
                        //dtpEntryDate.SelectedDate = objLogin_Information.NullDate;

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

        protected void imgbtnReversalNumber_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtReversalNumber_TextChanged(sender, e);
        }

        protected void txtReversalNumber_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Ten, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_TAssetDisposal, txtReversalNumber.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtReversalNumber.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, objLogin_Information.LoginReferenceID, BL_Common.Common.Enum_Common_Status.Reverse, txtReversalNumber.Text.Trim(), BL_Common.Common.Enum_SituationID.Ten);

            if (My_DataRow["ID"].ToString() != "")
            {
                hdfRevarsalDisposalID.Value = My_DataRow["ID"].ToString();
                txtReversalNumber.Text = My_DataRow["TransactionNumber"].ToString();
                ViewState["Search_From_TextChange"] = true;
                txtDisposalNo.Text = "";
                btnSearch_Click(sender, e);
            }
            else
            {
                Set_Focus_To_Next_Control(sender as Control);
            }
            ViewState["ImageButtonClicked"] = false;

        }

        protected void imgbtnOrganizationUnit_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }

        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtOrganizationUnitCode.Text.Trim());

            hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();
            hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();

            ViewState["ImageButtonClicked"] = false;

            //if ((Session["FI_aa_TAssetDisposalDetail"] as DataSet).Tables[pconstDataSet_Table_AssetDisposal_Detail_DataSet].Rows.Count != 0)
            //{
            //    BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
            //    ViewState["ConfirmationPostBack_OU"] = true;
            //    return;
            //}
            //else
            //{
            //    ViewState["OrganizationUnitID"] = hdfOrganizationUnitID.Value;
            //    ViewState["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;
            //    ViewState["OrganizationUnit"] = txtOrganizationUnit.Text;
            //    ViewState["OUCalendarStartingDate"] = hdfOUCalendarStartingDate.Value;

            if (hdfOrganizationUnitID.Value != "")
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_TAssetDisposal, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Set_Numbering_System_ViewState();
                }
                Set_Focus_To_Next_Control(txtOrganizationUnitCode);
            }
            else
            {
                cmbNumberingType.Items.Clear();
                txtNumberingDescription.Text = "";
                Set_Focus_To_Next_Control(txtOrganizationUnitCode);
            }
            //}
        }

        #region Numbering_Type_Defined

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Numbering_Type_Defined()
        {
            if (cmbNumberingType.Items.Count == 0)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumberingSystemNotExists]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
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

        #region Set_Numbering_System_ViewState

        private void Set_Numbering_System_ViewState()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            txtNumberingDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
            if (cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ViewState["AutomaticNumberingSystem"] = false;
                lblDisposalNo.Font.Bold = true;
                lblDisposalNo.Font.Italic = true;
                rqfvDisposalNo.Enabled = true;
            }
            else if (Convert.ToInt32(cmbNumberingType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))
            {
                ViewState["AutomaticNumberingSystem"] = false;
                lblDisposalNo.Font.Bold = true;
                lblDisposalNo.Font.Italic = true;
                rqfvDisposalNo.Enabled = true;
                Set_Focus_To_Next_Control(cmbNumberingType);
            }
            else
            {
                hdfEffectiveFrom.Value = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text;
                hdfEffectiveTo.Value = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text;
                ViewState["AutomaticNumberingSystem"] = true;
                lblDisposalNo.Font.Bold = false;
                rqfvDisposalNo.Enabled = false;
                lblDisposalNo.Font.Italic = false;
                Set_Focus_To_Next_Control(cmbNumberingType);
            }
        }

        #endregion

        protected void cmbNumberingType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbNumberingType.SelectedValue != "")
            {
                Set_Numbering_System_ViewState();
            }
        }

        protected void imgbtnDisposalNo_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDisposalNo_textChanged(sender, e);
        }

        protected void txtDisposalNo_textChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (Convert.ToBoolean(ViewState["ImageButtonClicked"]) == true)
            {
                DataRow My_DataRow;

                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_TAssetDisposal, txtDisposalNo.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDisposalNo.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, objLogin_Information.LoginReferenceID, Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue), txtDisposalNo.Text.Trim(), BL_Common.Common.Enum_SituationID.One);

                if (My_DataRow["ID"].ToString() != "")
                {
                    hdfDisposalID.Value = My_DataRow["ID"].ToString();
                    txtDisposalNo.Text = My_DataRow["TransactionNumber"].ToString();
                    ViewState["Search_From_TextChange"] = true;
                    btnSearch_Click(sender, e);
                }
                else
                {
                    Set_Focus_To_Next_Control(sender as Control);
                }
                ViewState["ImageButtonClicked"] = false;
            }
            else
            {
                Set_Focus_To_Next_Control(sender as Control);
            }
        }

        protected void imgbtnAssetClassCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtAssetClassCode_TextChanged(sender, e);
        }

        protected void imgbtnAssetCodeFrom_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtAssetCodeForm_TextChanged(sender, e);
        }

        protected void imgbtnAssetCodeTo_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtAssetCodeTo_TextChanged(sender, e);
        }

        protected void imgbtnAssetLocation_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtAssetLocation_TextChanged(sender, e);
        }

        protected void txtAssetClassCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MAssetClassDefination, txtAssetClassCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtAssetClassCode.ID, out My_DataRow);
            hdfAssetClassID.Value = My_DataRow["ID"].ToString();
            txtAssetClassCode.Text = My_DataRow["Code"].ToString();
            txtAssetClass.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (hdfAssetClassID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetCodeFrom);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetClassCode);

            }


        }

        protected void txtAssetCodeForm_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation, txtAssetCodeFrom.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtAssetCodeFrom.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfAssetFromID.Value = My_DataRow["ID"].ToString();
            txtAssetCodeFrom.Text = My_DataRow["Code"].ToString();
            txtAssetFrom.Text = My_DataRow["Description"].ToString();
            if (hdfAssetFromID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetCodeTo);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetCodeFrom);

            }

        }

        protected void txtAssetCodeTo_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation, txtAssetCodeTo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtAssetCodeTo.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfAssetToID.Value = My_DataRow["ID"].ToString();
            txtAssetCodeTo.Text = My_DataRow["Code"].ToString();
            txtAssetTo.Text = My_DataRow["Description"].ToString();

            if (hdfAssetToID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetLocationCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetCodeTo);

            }
        }

        protected void txtAssetLocation_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetLocation, txtAssetLocationCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtAssetLocationCode.ID, out My_DataRow);
            hdfAssetLocationID.Value = My_DataRow["ID"].ToString();
            txtAssetLocationCode.Text = My_DataRow["Code"].ToString();
            txtAssetLocation.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (hdfAssetLocationID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetLocationCode);

            }


        }

        protected void Set_Focus_To_Next_Control(object sender)
        {
            if (sender == txtOrganizationUnitCode)
            {
                if (txtOrganizationUnitCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else if (cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingType.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                }
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtDisposalNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDisposalNo);
                }
                else if (dtpDisposalDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDisposalDate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == cmbNumberingType)
            {
                if (cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingType.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                }
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtDisposalNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDisposalNo);
                }
                else if (dtpDisposalDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDisposalDate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == txtDisposalNo)
            {
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtDisposalNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDisposalNo);
                }
                else if (dtpDisposalDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDisposalDate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == dtpDisposalDate)
            {
                if (dtpDisposalDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDisposalDate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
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
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
            }
        }

        protected void grdAssetInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
            hdfSearchComponent.Value = "";
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e);
                if (e.CommandName == RadGrid.DeleteCommandName || e.CommandName == RadGrid.PerformInsertCommandName || e.CommandName == RadGrid.UpdateCommandName)
                {
                    BL_Common.Grid_Common_Function.Set_Serial_Number((Session["FI_aa_TAssetDisposalDetail"] as DataSet).Tables[0], pconst_grdAssetInformation_Edit, pconst_grdAssetInformation_Delete, pconst_grdAssetInformation_SerialNo);
                }
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                Session["FI_aa_TAssetDisposalDetail"] = null;
                Session["FI_aa_TAssetDisposalDetail"] = (Session["FI_aa_TAssetDisposalDetail_Original"] as DataSet).Copy();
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
                ViewState["Set_Edit_Delete_Column"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdAssetInformation, true) == false)
                    {
                        e.Canceled = true;
                    }

                    else if (hdfOrganizationUnitID.Value == "")
                    {
                        ajxmngr.Alert((Session["FI_aa_TAssetDisposal_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                        e.Canceled = true;
                    }

                    else if (grdAssetInformation.EditItems.Count != 0)
                    {
                        e.Canceled = true;
                    }
                }
            }
        }

        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_aa_TAssetDisposalDetail"];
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
                                DataSet_Row[pconst_grdAssetInformation_Delete] = false;
                                DataSet_Row[pconst_grdAssetInformation_AssetDisposalDetailID] = 0;
                                //DataSet_Row[pconst_grdAssetInformation_SerialNo] = grdAssetInformation.Items.Count + 1;

                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                                Session["FI_aa_TAssetDisposalDetail"] = SQL_MyDataSet_Detail_Information;
                                grdAssetInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdAssetInformation_Edit] = true;
                                Session["FI_aa_TAssetDisposalDetail"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdAssetInformation.Items.Count + " );", true);
                        }
                    }
                }
                else
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_aa_TAssetDisposalDetail"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdAssetInformation_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdAssetInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdAssetInformation_Delete].ToString()));
                    Session["FI_aa_TAssetDisposalDetail"] = SQL_MyDataSet_Detail_Information;
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        protected void grdAssetInformation_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdAssetInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdAssetInformation, (Session["FI_aa_TAssetDisposalDetail"] as DataSet).Tables[pconstDataSet_Table_AssetDisposal_Detail_DataSet], pconst_grdAssetInformation_Edit, pconst_grdAssetInformation_Delete, i);
                    //for (int j = 0; j < (grdAssetInformation.Items[i][grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_RetirementDate].UniqueName].Controls.Count); j++)
                    //{
                    //    if ((grdAssetInformation.Items[i][grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_RetirementDate].UniqueName].Controls[j] is TextBox))
                    //    {
                    //        if ((grdAssetInformation.Items[i][grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_RetirementDate].UniqueName].Controls[j] as TextBox).Text != "")
                    //        {
                    //            (grdAssetInformation.Items[i][grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_RetirementDate].UniqueName].Controls[j] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (grdAssetInformation.Items[i][grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_RetirementDate].UniqueName].Controls[j] as TextBox).Text)).ToShortDateString());
                    //        }
                    //    }

                    //}
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, null, grdAssetInformation,
                    grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_SaleValue].UniqueName,
                    pconst_grdAssetInformation_AssetCost,
                    pconst_grdAssetInformation_CumulativeDepreciation,
                    pconst_grdAssetInformation_AssetBookValue,
                    pconst_grdAssetInformation_GainLossAmount,
                    pconst_grdAssetInformation_CreationDate,
                    pconst_grdAssetInformation_ModificationDate);

        }

        protected void grdAssetInformation_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdAssetInformation.DataSource = (DataSet)Session["FI_aa_TAssetDisposalDetail"];
            }
        }

        protected void grdAssetInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdAssetInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdAssetInformation, e, BL_Common.Common.Enum_SoftwareComponent.Account);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                //BL_Common.Grid_Common_Function.SetNumberFormat(item, true, pconst_grdAccountingInformation_Amount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);
                //BL_Common.Grid_Common_Function.SetNumberFormat(item, true, pconst_grdAssetInformation_GainLossAmount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);

                //if (grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_SaleValue].UniqueName == pconst_grdAssetInformation_SaleValueComp)
                //{
                //    BL_Common.Grid_Common_Function.SetNumberFormat(item, true, pconst_grdAssetInformation_SaleValueComp, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);
                //}
                //BL_Common.Grid_Common_Function.SetNumberFormat(item, true, pconst_grdAssetInformation_AssetCost, BL_Common.Common.Enum_TypeOfDecimalColumns.Cost);
                if (grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_SaleValue].UniqueName == pconst_grdAssetInformation_SaleValueComp)
                {
                    BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, true, pconst_grdAssetInformation_SaleValueComp, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);
                }
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, true, pconst_grdAssetInformation_AssetCost, BL_Common.Common.Enum_TypeOfDecimalColumns.Cost);


                (item[pconst_grdAssetInformation_AssetInformation].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdAssetInformation_AssetInformation].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_AssetInformation].HeaderStyle.Font.Italic = true;

                (item[pconst_grdAssetInformation_AssetCost].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdAssetInformation_AssetCost].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;


                (item[pconst_grdAssetInformation_CumulativeDepreciation].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdAssetInformation_CumulativeDepreciation].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;

                (item[pconst_grdAssetInformation_AssetBookValue].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdAssetInformation_AssetBookValue].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;

                (item[pconst_grdAssetInformation_GainLossAmount].Controls[0] as TextBox).Enabled = false;
                (item[pconst_grdAssetInformation_GainLossAmount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdAssetInformation_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdAssetInformation_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdAssetInformation_ModificationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdAssetInformation_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdAssetInformation_AssetLocationCode].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdAssetInformation_AssetLocationCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;


                (item[pconst_grdAssetInformation_AssetLocation].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdAssetInformation_AssetLocation].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdAssetInformation_AssetClassCode].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdAssetInformation_AssetClassCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;


                (item[pconst_grdAssetInformation_AssetClass].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdAssetInformation_AssetClass].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                SetCustomerControls();

                //BL_Common.Grid_Common_Function.Set_Grid_Calender_Property(Session, item, grdAssetInformation, pconst_grdAssetInformation_RetirementDate, pconst_grdAssetInformation_RetirementDate_TextBoxID, pconst_grdAssetInformation_RetirementDate_CalenderID);

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (e.Item as GridEditableItem), grdAssetInformation,
                    grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_SaleValue].UniqueName,
                    pconst_grdAssetInformation_AssetCost,
                    pconst_grdAssetInformation_CumulativeDepreciation,
                    pconst_grdAssetInformation_AssetBookValue,
                    pconst_grdAssetInformation_GainLossAmount,
                    pconst_grdAssetInformation_CreationDate,
                    pconst_grdAssetInformation_ModificationDate);

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    if (objLogin_Information.OrganizationLanguageID == objLogin_Information.LoginLanguageID)
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdAssetInformation, e, BL_Common.Common.Enum_SoftwareComponent.Account, (item[pconst_grdAssetInformation_AssetInformationCode].Controls[0] as TextBox), (item[pconst_grdAssetInformation_Remark].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdAssetInformation, e, BL_Common.Common.Enum_SoftwareComponent.Account, (item[pconst_grdAssetInformation_AssetInformationCode].Controls[0] as TextBox), (item[pconst_grdAssetInformation_Remark1].Controls[0] as TextBox));
                    }
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdAssetInformation, e, BL_Common.Common.Enum_SoftwareComponent.Account, (item[pconst_grdAssetInformation_AssetInformationCode].Controls[0] as TextBox), (item[pconst_grdAssetInformation_Remark].Controls[0] as TextBox));
                }
            }
            if (e.Item is GridCommandItem)
            {
                //if (objLogin_Information.MultiLanguageSupported == true)
                //{
                //    hdfFixedColumnText1.Value = pconst_grdAssetInformation_AssetInformationCode + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                //}
                //else
                //{
                //    hdfFixedColumnText1.Value = pconst_grdAssetInformation_AssetInformation + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;

                //}

                hdfFixedColumnText1.Value = pconst_grdAssetInformation_AssetInformationCode + "," + pconst_grdAssetInformation_AssetInformation + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                //BL_Common.MultiLanguage.Get_OtherLanguage_DetailText(Session, (Session["FI_aa_TAssetDisposal_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], (e.Item as GridCommandItem), (byte)BL_Common.Common.Auto_Commom_ControlState.Zero);
            }


        }

        protected void grdAssetInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdAssetInformation_Row"] = e;
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdAssetInformation_CustomerCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAssetInformation_CustomerCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtCustomerCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, ((e.Item as GridEditableItem)[pconst_grdAssetInformation_CustomerCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAssetInformation_CustomerCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAssetInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdAssetInformation_AssetInformationCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAssetInformation_AssetInformationCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtAssetInformation_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_AssetInformation].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation, ((e.Item as GridEditableItem)[pconst_grdAssetInformation_AssetInformationCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAssetInformation_AssetInformationCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAssetInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdAssetInformation_TagCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAssetInformation_TagCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtTagCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformatinDetail, ((e.Item as GridEditableItem)[pconst_grdAssetInformation_TagCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAssetInformation_TagCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAssetInformation.ID);


                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdAssetInformation_Customer].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAssetInformation_Customer].Controls[0] as TextBox).TextChanged += new EventHandler(txtCustomerCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, ((e.Item as GridEditableItem)[pconst_grdAssetInformation_Customer].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAssetInformation_Customer.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAssetInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdAssetInformation_AssetInformationCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAssetInformation_AssetInformationCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtAssetInformation_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_AssetClass].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation, ((e.Item as GridEditableItem)[pconst_grdAssetInformation_AssetInformationCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAssetInformation_AssetInformationCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAssetInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdAssetInformation_TagDescription].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAssetInformation_TagDescription].Controls[0] as TextBox).TextChanged += new EventHandler(txtTagCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformatinDetail, ((e.Item as GridEditableItem)[pconst_grdAssetInformation_TagDescription].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAssetInformation_TagDescription.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAssetInformation.ID);


                }
                ((e.Item as GridEditableItem)[pconst_grdAssetInformation_RetirementTypeID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdAssetInformation_RetirementTypeID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbRetirementType_SelectedIndexChanged);

                if (grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_OneTimeRegularID].UniqueName.Contains("#"))
                {
                    ((e.Item as GridEditableItem)[pconst_grdAssetInformation_OneTimeRegularIDComp].Controls[0] as RadComboBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAssetInformation_OneTimeRegularIDComp].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbOnetimeRegularID_SelectedIndexChanged);
                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdAssetInformation_OneTimeRegularID].Controls[0] as RadComboBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAssetInformation_OneTimeRegularID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbOnetimeRegularID_SelectedIndexChanged);
                }

                //if (grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_SaleValue].UniqueName == pconst_grdAssetInformation_SaleValueComp)
                //{
                //    ((e.Item as GridEditableItem)[pconst_grdAssetInformation_SaleValueComp].Controls[0] as TextBox).AutoPostBack = true;
                //    ((e.Item as GridEditableItem)[pconst_grdAssetInformation_SaleValueComp].Controls[0] as TextBox).TextChanged += new EventHandler(CalculateAmount);
                //}
                //else
                //{
                //    ((e.Item as GridEditableItem)[pconst_grdAssetInformation_SaleValue].Controls[0] as TextBox).AutoPostBack = true;
                //    ((e.Item as GridEditableItem)[pconst_grdAssetInformation_SaleValue].Controls[0] as TextBox).TextChanged += new EventHandler(CalculateAmount);

                //}
                BL_Common.Grid_Common_Function.Set_Grid_AttributeForCalculationOFAssetBookValue(Session, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, ((e.Item as GridEditableItem)[grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_SaleValue].UniqueName].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdAssetInformation_AssetBookValue].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdAssetInformation_GainLossAmount].Controls[0] as TextBox));

            }
        }

        private void SetCustomerControls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAssetInformation_Row"];
            GridEditableItem item = (GridEditableItem)e1.Item;

            if (grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_OneTimeRegularID].UniqueName.Contains("#") == false)
            {
                grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_OneTimeRegularID].UniqueName = pconst_grdAssetInformation_OneTimeRegularIDComp;
            }

            if (Convert.ToByte((item[pconst_grdAssetInformation_OneTimeRegularIDComp].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular))
            {
                grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_CustomerID].UniqueName = pconst_grdAssetInformation_CustomerIDcomp;
                grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_CustomerName].UniqueName = pconst_grdAssetInformation_CustomerName;
                grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_CustomerName1].UniqueName = pconst_grdAssetInformation_CustomerName1;

                (item[pconst_grdAssetInformation_CustomerCode].Controls[0] as TextBox).ReadOnly = false;
                //(item[pconst_grdAssetInformation_UOMCode].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdAssetInformation_CustomerName].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdAssetInformation_CustomerName1].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdAssetInformation_CustomerCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                (item[pconst_grdAssetInformation_CustomerName].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdAssetInformation_CustomerName1].Controls[0] as TextBox).BorderStyle = BorderStyle.None;


            }
            else if (Convert.ToByte((item[pconst_grdAssetInformation_OneTimeRegularIDComp].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
            {
                grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_CustomerID].UniqueName = pconst_grdAssetInformation_CustomerID;
                if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                {//Arabic
                    grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_CustomerName].UniqueName = pconst_grdAssetInformation_CustomerName;
                    grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_CustomerName1].UniqueName = pconst_grdAssetInformation_CustomerName1Comp;

                    (item[pconst_grdAssetInformation_CustomerName].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdAssetInformation_CustomerName1Comp].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdAssetInformation_CustomerName].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                    (item[pconst_grdAssetInformation_CustomerName1Comp].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                }
                else
                {
                    grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_CustomerName].UniqueName = pconst_grdAssetInformation_CustomerNamecomp;
                    grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_CustomerName1].UniqueName = pconst_grdAssetInformation_CustomerName1;

                    (item[pconst_grdAssetInformation_CustomerNamecomp].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdAssetInformation_CustomerName1].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdAssetInformation_CustomerNamecomp].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                    (item[pconst_grdAssetInformation_CustomerName1].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;

                }

                (item[pconst_grdAssetInformation_CustomerCode].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdAssetInformation_CustomerCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

            }
            else
            {
                grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_CustomerID].UniqueName = pconst_grdAssetInformation_CustomerID;
                grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_CustomerName].UniqueName = pconst_grdAssetInformation_CustomerName;
                grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_CustomerName1].UniqueName = pconst_grdAssetInformation_CustomerName1;

                (item[pconst_grdAssetInformation_CustomerCode].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdAssetInformation_CustomerName].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdAssetInformation_CustomerName1].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdAssetInformation_CustomerCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdAssetInformation_CustomerName].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdAssetInformation_CustomerName1].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //(item[pconst_grdAssetInformation_SaleValue].Controls[0] as RadNumericTextBox).ReadOnly = true;

            }

        }

        protected void cmbOnetimeRegularID_SelectedIndexChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;

            if ((sender as RadComboBox).SelectedValue != "" && (sender as RadComboBox).SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                if (Convert.ToByte((sender as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular))
                {
                    grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_CustomerID].UniqueName = pconst_grdAssetInformation_CustomerIDcomp;
                    grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_CustomerName].UniqueName = pconst_grdAssetInformation_CustomerName;
                    grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_CustomerName1].UniqueName = pconst_grdAssetInformation_CustomerName1;

                    (varGridEditableItem[pconst_grdAssetInformation_CustomerCode].Controls[0] as TextBox).ReadOnly = false;
                    (varGridEditableItem[pconst_grdAssetInformation_CustomerName].Controls[0] as TextBox).ReadOnly = true;
                    (varGridEditableItem[pconst_grdAssetInformation_CustomerName].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdAssetInformation_CustomerName1].Controls[0] as TextBox).ReadOnly = true;
                    (varGridEditableItem[pconst_grdAssetInformation_CustomerName1].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdAssetInformation_CustomerCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                    (varGridEditableItem[pconst_grdAssetInformation_CustomerName].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    (varGridEditableItem[pconst_grdAssetInformation_CustomerName1].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAssetInformation_CustomerCode].Controls[0] as TextBox));

                }
                else
                {
                    grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_CustomerID].UniqueName = pconst_grdAssetInformation_CustomerID;

                    (varGridEditableItem[pconst_grdAssetInformation_CustomerID].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdAssetInformation_CustomerCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdAssetInformation_Customer].Controls[0] as TextBox).Text = "";

                    (varGridEditableItem[pconst_grdAssetInformation_CustomerCode].Controls[0] as TextBox).ReadOnly = true;
                    (varGridEditableItem[pconst_grdAssetInformation_CustomerCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                    {//Arabic
                        grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_CustomerName].UniqueName = pconst_grdAssetInformation_CustomerName;
                        grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_CustomerName1].UniqueName = pconst_grdAssetInformation_CustomerName1Comp;


                        (varGridEditableItem[pconst_grdAssetInformation_CustomerName].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdAssetInformation_CustomerName1Comp].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdAssetInformation_CustomerName].Controls[0] as TextBox).ReadOnly = false;
                        (varGridEditableItem[pconst_grdAssetInformation_CustomerName1Comp].Controls[0] as TextBox).ReadOnly = false;
                        (varGridEditableItem[pconst_grdAssetInformation_CustomerName].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                        (varGridEditableItem[pconst_grdAssetInformation_CustomerName1Comp].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAssetInformation_CustomerName].Controls[0] as TextBox));
                    }
                    else
                    {
                        grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_CustomerName].UniqueName = pconst_grdAssetInformation_CustomerNamecomp;
                        grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_CustomerName1].UniqueName = pconst_grdAssetInformation_CustomerName1;

                        (varGridEditableItem[pconst_grdAssetInformation_CustomerNamecomp].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdAssetInformation_CustomerName1].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdAssetInformation_CustomerNamecomp].Controls[0] as TextBox).ReadOnly = false;
                        (varGridEditableItem[pconst_grdAssetInformation_CustomerName1].Controls[0] as TextBox).ReadOnly = false;
                        (varGridEditableItem[pconst_grdAssetInformation_CustomerNamecomp].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                        (varGridEditableItem[pconst_grdAssetInformation_CustomerName1].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAssetInformation_CustomerNamecomp].Controls[0] as TextBox));
                    }

                }
            }
            else
            {
                grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_CustomerID].UniqueName = pconst_grdAssetInformation_CustomerID;
                grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_CustomerName].UniqueName = pconst_grdAssetInformation_CustomerName;
                grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_CustomerName1].UniqueName = pconst_grdAssetInformation_CustomerName1;

                (varGridEditableItem[pconst_grdAssetInformation_CustomerCode].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdAssetInformation_CustomerName].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdAssetInformation_CustomerName1].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdAssetInformation_CustomerCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (varGridEditableItem[pconst_grdAssetInformation_CustomerName].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (varGridEditableItem[pconst_grdAssetInformation_CustomerName1].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (varGridEditableItem[pconst_grdAssetInformation_CustomerID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdAssetInformation_CustomerCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdAssetInformation_CustomerName].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdAssetInformation_CustomerName1].Controls[0] as TextBox).Text = "";

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAssetInformation_OneTimeRegularIDComp].Controls[0] as RadComboBox));
            }
        }

        protected void cmbRetirementType_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (Convert.ToByte((sender as RadComboBox).SelectedValue) == (byte)BL_Common.Common.Enum_Auto_fi_aa_retirementtype.Write_Off)
            //{
            //    GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;
            //    (varGridEditableItem[pconst_grdAssetInformation_SaleValue].Controls[0] as RadNumericTextBox).ReadOnly = true;
            //}

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;

            if ((sender as RadComboBox).SelectedValue != "" && (sender as RadComboBox).SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                if (grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_OneTimeRegularID].UniqueName.Contains("#") == false)
                {
                    grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_OneTimeRegularID].UniqueName = pconst_grdAssetInformation_OneTimeRegularIDComp;
                }
                if (Convert.ToByte((sender as RadComboBox).SelectedValue) == (byte)BL_Common.Common.Enum_Auto_fi_aa_retirementtype.Sale)
                {
                    (varGridEditableItem[pconst_grdAssetInformation_OneTimeRegularIDComp].Controls[0] as RadComboBox).Enabled = true;

                    if ((varGridEditableItem[pconst_grdAssetInformation_OneTimeRegularIDComp].Controls[0] as RadComboBox).SelectedValue != "" && (varGridEditableItem[pconst_grdAssetInformation_OneTimeRegularIDComp].Controls[0] as RadComboBox).SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        if ((varGridEditableItem[pconst_grdAssetInformation_OneTimeRegularIDComp].Controls[0] as RadComboBox).SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular)))
                        {
                            grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_CustomerID].UniqueName = pconst_grdAssetInformation_CustomerIDcomp;
                            grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_CustomerName].UniqueName = pconst_grdAssetInformation_CustomerName;
                            grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_CustomerName1].UniqueName = pconst_grdAssetInformation_CustomerName1;
                            grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_SaleValue].UniqueName = pconst_grdAssetInformation_SaleValueComp;
                            grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_OneTimeRegularID].UniqueName = pconst_grdAssetInformation_OneTimeRegularIDComp;

                            (varGridEditableItem[pconst_grdAssetInformation_CustomerCode].Controls[0] as TextBox).ReadOnly = false;
                            (varGridEditableItem[pconst_grdAssetInformation_CustomerName].Controls[0] as TextBox).ReadOnly = true;
                            (varGridEditableItem[pconst_grdAssetInformation_CustomerName].Controls[0] as TextBox).Text = "";
                            (varGridEditableItem[pconst_grdAssetInformation_CustomerName1].Controls[0] as TextBox).ReadOnly = true;
                            (varGridEditableItem[pconst_grdAssetInformation_CustomerName1].Controls[0] as TextBox).Text = "";
                            (varGridEditableItem[pconst_grdAssetInformation_CustomerCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                            (varGridEditableItem[pconst_grdAssetInformation_CustomerName].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                            (varGridEditableItem[pconst_grdAssetInformation_CustomerName1].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                            (varGridEditableItem[pconst_grdAssetInformation_SaleValueComp].Controls[0] as TextBox).ReadOnly = false;
                        }
                        else
                        {
                            grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_CustomerID].UniqueName = pconst_grdAssetInformation_CustomerID;

                            (varGridEditableItem[pconst_grdAssetInformation_CustomerID].Controls[0] as RadNumericTextBox).Text = "";
                            (varGridEditableItem[pconst_grdAssetInformation_CustomerCode].Controls[0] as TextBox).Text = "";
                            (varGridEditableItem[pconst_grdAssetInformation_Customer].Controls[0] as TextBox).Text = "";

                            (varGridEditableItem[pconst_grdAssetInformation_OneTimeRegularID].Controls[0] as RadComboBox).Enabled = true;
                            (varGridEditableItem[pconst_grdAssetInformation_CustomerCode].Controls[0] as TextBox).ReadOnly = true;
                            (varGridEditableItem[pconst_grdAssetInformation_CustomerCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                            if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                            {//Arabic
                                grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_CustomerName].UniqueName = pconst_grdAssetInformation_CustomerName;
                                grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_CustomerName1].UniqueName = pconst_grdAssetInformation_CustomerName1Comp;


                                (varGridEditableItem[pconst_grdAssetInformation_CustomerName].Controls[0] as TextBox).Text = "";
                                (varGridEditableItem[pconst_grdAssetInformation_CustomerName1Comp].Controls[0] as TextBox).Text = "";
                                (varGridEditableItem[pconst_grdAssetInformation_CustomerName].Controls[0] as TextBox).ReadOnly = false;
                                (varGridEditableItem[pconst_grdAssetInformation_CustomerName1Comp].Controls[0] as TextBox).ReadOnly = false;
                                (varGridEditableItem[pconst_grdAssetInformation_CustomerName].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                                (varGridEditableItem[pconst_grdAssetInformation_CustomerName1Comp].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAssetInformation_CustomerName].Controls[0] as TextBox));
                            }
                            else
                            {
                                grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_CustomerName].UniqueName = pconst_grdAssetInformation_CustomerNamecomp;
                                grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_CustomerName1].UniqueName = pconst_grdAssetInformation_CustomerName1;

                                (varGridEditableItem[pconst_grdAssetInformation_CustomerNamecomp].Controls[0] as TextBox).Text = "";
                                (varGridEditableItem[pconst_grdAssetInformation_CustomerName1].Controls[0] as TextBox).Text = "";
                                (varGridEditableItem[pconst_grdAssetInformation_CustomerNamecomp].Controls[0] as TextBox).ReadOnly = false;
                                (varGridEditableItem[pconst_grdAssetInformation_CustomerName1].Controls[0] as TextBox).ReadOnly = false;
                                (varGridEditableItem[pconst_grdAssetInformation_CustomerNamecomp].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                                (varGridEditableItem[pconst_grdAssetInformation_CustomerName1].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAssetInformation_CustomerNamecomp].Controls[0] as TextBox));
                            }
                            grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_SaleValue].UniqueName = pconst_grdAssetInformation_SaleValueComp;
                            (varGridEditableItem[pconst_grdAssetInformation_SaleValueComp].Controls[0] as TextBox).ReadOnly = false;

                        }
                    }
                    //otr blank
                    else
                    {

                        grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_CustomerID].UniqueName = pconst_grdAssetInformation_CustomerID;
                        grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_CustomerName].UniqueName = pconst_grdAssetInformation_CustomerName;
                        grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_CustomerName1].UniqueName = pconst_grdAssetInformation_CustomerName1;
                        grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_SaleValue].UniqueName = pconst_grdAssetInformation_SaleValueComp;
                        grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_OneTimeRegularID].UniqueName = pconst_grdAssetInformation_OneTimeRegularIDComp;

                        (varGridEditableItem[pconst_grdAssetInformation_CustomerCode].Controls[0] as TextBox).ReadOnly = true;
                        (varGridEditableItem[pconst_grdAssetInformation_CustomerName].Controls[0] as TextBox).ReadOnly = true;
                        (varGridEditableItem[pconst_grdAssetInformation_CustomerName1].Controls[0] as TextBox).ReadOnly = true;
                        (varGridEditableItem[pconst_grdAssetInformation_CustomerCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                        (varGridEditableItem[pconst_grdAssetInformation_CustomerName].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                        (varGridEditableItem[pconst_grdAssetInformation_CustomerName1].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                        (varGridEditableItem[pconst_grdAssetInformation_CustomerID].Controls[0] as RadNumericTextBox).Text = "";
                        (varGridEditableItem[pconst_grdAssetInformation_CustomerCode].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdAssetInformation_CustomerName].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdAssetInformation_CustomerName1].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdAssetInformation_SaleValueComp].Controls[0] as TextBox).ReadOnly = false;

                        //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAssetInformation_OneTimeRegularIDComp].Controls[0] as RadComboBox));
                    }
                }
                //w 
                else
                {

                    grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_CustomerID].UniqueName = pconst_grdAssetInformation_CustomerID;
                    grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_CustomerName].UniqueName = pconst_grdAssetInformation_CustomerName;
                    grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_CustomerName1].UniqueName = pconst_grdAssetInformation_CustomerName1;
                    grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_SaleValue].UniqueName = pconst_grdAssetInformation_SaleValue;
                    grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_OneTimeRegularID].UniqueName = pconst_grdAssetInformation_OneTimeRegularID;

                    (varGridEditableItem[pconst_grdAssetInformation_OneTimeRegularID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    (varGridEditableItem[pconst_grdAssetInformation_OneTimeRegularID].Controls[0] as RadComboBox).Enabled = false;
                    (varGridEditableItem[pconst_grdAssetInformation_CustomerCode].Controls[0] as TextBox).ReadOnly = true;
                    (varGridEditableItem[pconst_grdAssetInformation_Customer].Controls[0] as TextBox).ReadOnly = true;
                    (varGridEditableItem[pconst_grdAssetInformation_CustomerName].Controls[0] as TextBox).ReadOnly = true;
                    (varGridEditableItem[pconst_grdAssetInformation_CustomerName1].Controls[0] as TextBox).ReadOnly = true;
                    (varGridEditableItem[pconst_grdAssetInformation_CustomerCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    (varGridEditableItem[pconst_grdAssetInformation_CustomerName].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    (varGridEditableItem[pconst_grdAssetInformation_CustomerName1].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    (varGridEditableItem[pconst_grdAssetInformation_CustomerID].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdAssetInformation_CustomerCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdAssetInformation_Customer].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdAssetInformation_CustomerName].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdAssetInformation_CustomerName1].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdAssetInformation_SaleValue].Controls[0] as TextBox).ReadOnly = true;
                    (varGridEditableItem[pconst_grdAssetInformation_SaleValue].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdAssetInformation_GainLossAmount].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, BL_Common.Common.Const_Zero_Value_In_String_DataType);


                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAssetInformation_Remark].Controls[0] as TextBox));

                }
            }
            else
            {
                grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_CustomerID].UniqueName = pconst_grdAssetInformation_CustomerID;
                grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_CustomerName].UniqueName = pconst_grdAssetInformation_CustomerName;
                grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_CustomerName1].UniqueName = pconst_grdAssetInformation_CustomerName1;
                grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_SaleValue].UniqueName = pconst_grdAssetInformation_SaleValue;
                grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_OneTimeRegularID].UniqueName = pconst_grdAssetInformation_OneTimeRegularID;

                (varGridEditableItem[pconst_grdAssetInformation_OneTimeRegularID].Controls[0] as RadComboBox).Enabled = true;
                (varGridEditableItem[pconst_grdAssetInformation_CustomerCode].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdAssetInformation_CustomerName].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdAssetInformation_CustomerName1].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdAssetInformation_CustomerCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (varGridEditableItem[pconst_grdAssetInformation_CustomerName].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (varGridEditableItem[pconst_grdAssetInformation_CustomerName1].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (varGridEditableItem[pconst_grdAssetInformation_CustomerID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdAssetInformation_CustomerCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdAssetInformation_Customer].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdAssetInformation_CustomerName].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdAssetInformation_CustomerName1].Controls[0] as TextBox).Text = "";

                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAssetInformation_RetirementTypeID].Controls[0] as RadComboBox));
            }

            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAssetInformation_RetirementDate].FindControl("txtRetirementDate")));
        }


        protected void CalculateAmount(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadNumericTextBox).NamingContainer as GridEditableItem;

            RadNumericTextBox txtAssetBookValue = varGridEditableItem[pconst_grdAssetInformation_AssetBookValue].Controls[0] as RadNumericTextBox;
            RadNumericTextBox txtSaleValueComp;
            if (grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_SaleValue].UniqueName == pconst_grdAssetInformation_SaleValueComp)
            {
                txtSaleValueComp = varGridEditableItem[pconst_grdAssetInformation_SaleValueComp].Controls[0] as RadNumericTextBox;
            }
            else
            {
                txtSaleValueComp = varGridEditableItem[pconst_grdAssetInformation_SaleValue].Controls[0] as RadNumericTextBox;
            }
            TextBox txtGainLossAmount = varGridEditableItem[pconst_grdAssetInformation_GainLossAmount].Controls[0] as TextBox;
            if ((Convert.ToDecimal(txtSaleValueComp.Text)).ToString() != "" || (Convert.ToDecimal(txtSaleValueComp.Text)).ToString() != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                txtGainLossAmount.Text = (Convert.ToDecimal(txtSaleValueComp.Text) - Convert.ToDecimal(txtAssetBookValue.Text)).ToString();
            }
            else
            {
                txtGainLossAmount.Text = BL_Common.Common.Const_Zero_Value_In_String_DataType;

            }
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAssetInformation_Remark].Controls[0] as TextBox));


        }
        protected void txtAssetInformation_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAssetInformation_AssetInformationCode.ToString()), out My_DataRow,
                0, objLogin_Information.LoginCompanyID, 0, (sender as TextBox).Text.ToString(), Convert.ToDateTime(dtpDisposalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpDisposalDate.SelectedDate.ToString()))), BL_Common.Common.Enum_Common_Status.Authorize, false, true, BL_Common.Common.Enum_SituationID.None);

            (varGridEditableItem[pconst_grdAssetInformation_AssetInformationID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdAssetInformation_AssetInformationCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdAssetInformation_AssetInformation].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            (varGridEditableItem[pconst_grdAssetInformation_AssetClassID].Controls[0] as RadNumericTextBox).Text = My_DataRow["AssetClassDefinationID"].ToString();
            (varGridEditableItem[pconst_grdAssetInformation_AssetClassCode].Controls[0] as TextBox).Text = My_DataRow["AssetClassDefinationCode"].ToString();
            (varGridEditableItem[pconst_grdAssetInformation_AssetClass].Controls[0] as TextBox).Text = My_DataRow["AssetClassDefination"].ToString();

            //hdfSearchComponent.Value = "";
            ViewState["SearchComponentButtonClicked"] = false;
            if (((varGridEditableItem[pconst_grdAssetInformation_AssetInformationID].Controls[0] as RadNumericTextBox).Text) != "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAssetInformation_TagCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAssetInformation_TagDescription].Controls[0] as TextBox));
                }

                BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session, grdAssetInformation, (varGridEditableItem[pconst_grdAssetInformation_AssetInformationCode].Controls[0] as TextBox).Text, (varGridEditableItem[pconst_grdAssetInformation_AssetInformation].Controls[0] as TextBox).Text);


            }
            else
            {
                (varGridEditableItem[pconst_grdAssetInformation_AssetInformationTagDetailID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdAssetInformation_TagCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdAssetInformation_TagDescription].Controls[0] as TextBox).Text = "";

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAssetInformation_AssetInformationCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAssetInformation_AssetInformation].Controls[0] as TextBox));
                }
            }

        }

        protected void txtTagCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow; DataSet My_DataSet = new DataSet();

            int varAssetInformationID;

            varAssetInformationID = Convert.ToInt32((varGridEditableItem[pconst_grdAssetInformation_AssetInformationID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdAssetInformation_AssetInformationID].Controls[0] as RadNumericTextBox).Text);

            if (varAssetInformationID != 0)
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformatinDetail, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAssetInformation_TagCode.ToString()), out My_DataRow,
                    varAssetInformationID, (sender as TextBox).Text.ToString(), objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfAssetLocationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAssetLocationID.Value), objLogin_Information.NullDate, false, false, BL_Common.Common.Enum_SituationID.None);

                (varGridEditableItem[pconst_grdAssetInformation_AssetInformationTagDetailID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (varGridEditableItem[pconst_grdAssetInformation_TagCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                (varGridEditableItem[pconst_grdAssetInformation_TagDescription].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

                (varGridEditableItem[pconst_grdAssetInformation_AssetCost].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, My_DataRow["TagCost"].ToString());
                (varGridEditableItem[pconst_grdAssetInformation_CumulativeDepreciation].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, My_DataRow["CumulativeDepericiationAmount"].ToString());
                (varGridEditableItem[pconst_grdAssetInformation_AssetBookValue].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, My_DataRow["AssetBookValue"].ToString());
                (varGridEditableItem[pconst_grdAssetInformation_AssetLocationID].Controls[0] as RadNumericTextBox).Text = My_DataRow["AssetLocationID"].ToString();
                (varGridEditableItem[pconst_grdAssetInformation_AssetLocationCode].Controls[0] as TextBox).Text = My_DataRow["AssetLocationCode"].ToString();
                (varGridEditableItem[pconst_grdAssetInformation_AssetLocation].Controls[0] as TextBox).Text = My_DataRow["AssetLocation"].ToString();

                //hdfSearchComponent.Value = "";
                ViewState["SearchComponentButtonClicked"] = false;
                if (((varGridEditableItem[pconst_grdAssetInformation_AssetInformationTagDetailID].Controls[0] as RadNumericTextBox).Text) != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAssetInformation_RetirementTypeID].Controls[0] as RadComboBox));

                }
                else
                {

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAssetInformation_TagCode].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAssetInformation_TagDescription].Controls[0] as TextBox));
                    }
                }
            }
            else
            {
                ajxmngr.Alert((Session["FI_aa_TAssetDisposal_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAssetInformation_AssetInformation].Controls[0] as TextBox));
            }
        }

        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null; DataSet My_DataSet = new DataSet();


            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAssetInformation_CustomerCode.ToString()), out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, (sender as TextBox).Text.Trim(), false, false, true, 0, 0, (byte)BL_Common.Common.Enum_Auto_sd_natureofbusiness.Trader_Sale);
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAssetInformation_CustomerCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, (sender as TextBox).Text.ToString(), 0, 0, 0, 0, false, true, BL_Common.Common.Enum_SituationID.None);

            (varGridEditableItem[pconst_grdAssetInformation_CustomerIDcomp].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdAssetInformation_CustomerCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdAssetInformation_Customer].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            //hdfSearchComponent.Value = "";
            ViewState["SearchComponentButtonClicked"] = false;
            if (((varGridEditableItem[pconst_grdAssetInformation_CustomerIDcomp].Controls[0] as RadNumericTextBox).Text) != "")
            {
                if (grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_SaleValue].UniqueName == pconst_grdAssetInformation_SaleValueComp)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAssetInformation_SaleValueComp].Controls[0] as TextBox));

                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAssetInformation_SaleValue].Controls[0] as TextBox));


                }
            }
            else
            {

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAssetInformation_CustomerCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAssetInformation_Customer].Controls[0] as TextBox));
                }
            }

        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {

                if (varColumnUniqueName == pconst_grdAssetInformation_AssetInformationID)
                {
                    ajxmngr.Alert((Session["FI_aa_TAssetDisposal_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAssetInformation, varItemIndex, pconst_grdAssetInformation_AssetInformationCode, false);
                }
                if (varColumnUniqueName == pconst_grdAssetInformation_AssetInformationTagDetailID)
                {
                    ajxmngr.Alert((Session["FI_aa_TAssetDisposal_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAssetInformation, varItemIndex, pconst_grdAssetInformation_TagCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAssetInformation, varItemIndex, pconst_grdAssetInformation_TagDescription, false);

                    }
                }
                if (varColumnUniqueName == pconst_grdAssetInformation_RetirementTypeID)
                {
                    ajxmngr.Alert((Session["FI_aa_TAssetDisposal_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAssetInformation, varItemIndex, pconst_grdAssetInformation_RetirementTypeID, false);
                }

                if (varColumnUniqueName == pconst_grdAssetInformation_RetirementDate)
                {
                    ajxmngr.Alert((Session["FI_aa_TAssetDisposal_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
                    //BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdAssetInformation, varItemIndex, pconst_grdAssetInformation_RetirementDate, false);
                    //BL_Common.Grid_Common_Function.Set_Focus_GridDateColumn(false, ajxmngr, grdAssetInformation, varItemIndex, pconst_grdAssetInformation_RetirementDate, "txtRetirementDate", false);
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdAssetInformation, varItemIndex, pconst_grdAssetInformation_RetirementDate);
                }
                if (varColumnUniqueName == pconst_grdAssetInformation_OneTimeRegularIDComp)
                {
                    ajxmngr.Alert((Session["FI_aa_TAssetDisposal_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAssetInformation, varItemIndex, pconst_grdAssetInformation_OneTimeRegularIDComp, false);
                }

                if (varColumnUniqueName == pconst_grdAssetInformation_CustomerIDcomp)
                {
                    ajxmngr.Alert((Session["FI_aa_TAssetDisposal_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAssetInformation, varItemIndex, pconst_grdAssetInformation_CustomerCode, false);
                }

                if (varColumnUniqueName == pconst_grdAssetInformation_CustomerNamecomp)
                {
                    ajxmngr.Alert((Session["FI_aa_TAssetDisposal_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAssetInformation, varItemIndex, pconst_grdAssetInformation_CustomerNamecomp, false);

                }
                if (varColumnUniqueName == pconst_grdAssetInformation_CustomerName1Comp)
                {
                    ajxmngr.Alert((Session["FI_aa_TAssetDisposal_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAssetInformation, varItemIndex, pconst_grdAssetInformation_CustomerName1Comp, false);

                }
                if (varColumnUniqueName == pconst_grdAssetInformation_SaleValueComp)
                {
                    ajxmngr.Alert((Session["FI_aa_TAssetDisposal_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAssetInformation, varItemIndex, pconst_grdAssetInformation_SaleValueComp, false);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
        }

        protected void dsRetirementTypeID_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsRetirementTypeID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_fi_aa_retirementtype);

        }
        protected void dsOneTimeRegularID_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsOneTimeRegularID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Onetimeregular);

        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAssetInformation_Row"];

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtCustomerCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAssetInformation_CustomerCode].Controls[0] as TextBox), e);
                    }
                    else
                    {

                        txtCustomerCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAssetInformation_Customer].Controls[0] as TextBox), e);

                    }

                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAssetInformation_Row"];

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtAssetInformation_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAssetInformation_AssetInformationCode].Controls[0] as TextBox), e);
                    }
                    else
                    {

                        txtAssetInformation_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAssetInformation_AssetInformation].Controls[0] as TextBox), e);

                    }

                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformatinDetail))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAssetInformation_Row"];


                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtTagCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAssetInformation_TagCode].Controls[0] as TextBox), e);
                    }
                    else
                    {

                        txtTagCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAssetInformation_TagDescription].Controls[0] as TextBox), e);

                    }


                }

            }

        }

        #region Search_For_NumberingSystem
        protected void Search_For_NumberingSystem()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_TAssetDisposal, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
            if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                txtNumberingDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                Set_Numbering_System_ViewState();
            }
            else
            {
                cmbNumberingType.Items.Clear();
                txtNumberingDescription.Text = "";
                ViewState["AutomaticNumberingSystem"] = false;
                Set_Focus_To_Next_Control(txtOrganizationUnitCode);
            }
        }
        #endregion

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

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

                        if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_TAssetDisposal), (Session["FI_aa_TAssetDisposal_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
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
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForConfirmationMessage:
                    {
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Save"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSave.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                txtDisposalNo.Text = ViewState["AssetDisposalNo"].ToString();
                                ViewState["Search_From_TextChange"] = true;
                                btnSearch_Click(sender, e);
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["AssetDisposalNo"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["AssetDisposalNo"];
                                }
                            }
                            else
                            {
                                Clear_Page_Control(true);
                                Set_Operation_Button();
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["AssetDisposalNo"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["AssetDisposalNo"];
                                }
                            }
                            ViewState["AssetDisposalNo"] = "";
                            ViewState["ConfirmationPostBack_Save"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                    }
                    break;

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_TAssetDisposal);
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

                            if (varSearchComponent.Length > 1)
                            {
                                switch (Convert.ToInt16(varSearchComponent[1]))
                                {
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_TAssetDisposal:
                                        {
                                            if (varSearchComponent[2].ToString() == txtDisposalNo.ID.ToString())
                                            {
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtDisposalNo);
                                                varControlArrayList.Add(dtpDisposalDate);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (txtDisposalNo.Text != "")
                                                {
                                                    ViewState["Search_From_TextChange"] = true;
                                                    btnSearch_Click(sender, e);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDisposalNo);
                                                }
                                            }

                                            if (varSearchComponent[2].ToString() == txtReversalNumber.ID.ToString())
                                            {
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtReversalNumber);
                                                varControlArrayList.Add(dtpReversalDate);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                // Set_Focus_To_Next_Control(txtReversalNumber);
                                                if (txtReversalNumber.Text != "")
                                                {
                                                    ViewState["Search_From_TextChange"] = true;
                                                    btnSearch_Click(sender, e);
                                                }
                                            }

                                        }

                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser:
                                        {
                                            if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfOrganizationUnitID);
                                                varControlArrayList.Add(txtOrganizationUnitCode);
                                                varControlArrayList.Add(txtOrganizationUnit);
                                                varControlArrayList.Add(hdfOUCalendarStartingDate);

                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.None);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                //if ((Session["FI_aa_TAssetDisposalDetail"] as DataSet).Tables[pconstDataSet_Table_AssetDisposal_Detail_DataSet].Rows.Count != 0)
                                                //{
                                                //    BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                                                //    ViewState["ConfirmationPostBack_OU"] = true;
                                                //    return;
                                                //}
                                                //else
                                                //{
                                                //    ViewState["OrganizationUnitID"] = hdfOrganizationUnitID.Value;
                                                //    ViewState["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;
                                                //    ViewState["OrganizationUnit"] = txtOrganizationUnit.Text;
                                                //    ViewState["OUCalendarStartingDate"] = hdfOUCalendarStartingDate.Value;

                                                if (hdfOrganizationUnitID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_TAssetDisposal, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                                                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                    {
                                                        Set_Numbering_System_ViewState();
                                                    }
                                                    Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                                                }
                                                else
                                                {
                                                    cmbNumberingType.Items.Clear();
                                                    txtNumberingDescription.Text = "";
                                                    Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                                                }
                                            }
                                            //}
                                        }
                                        break;


                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MAssetClassDefination:
                                        {
                                            if (varSearchComponent[2].ToString() == txtAssetClassCode.ID.ToString())
                                            {

                                                varControlArrayList.Add(hdfAssetClassID);
                                                varControlArrayList.Add(txtAssetClassCode);
                                                varControlArrayList.Add(txtAssetClass);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (hdfAssetClassID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetCodeFrom);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetClassCode);

                                                }
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation:
                                        {
                                            if (varSearchComponent[2].ToString() == txtAssetCodeFrom.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfAssetFromID);
                                                varControlArrayList.Add(txtAssetCodeFrom);
                                                varControlArrayList.Add(txtAssetFrom);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                if (hdfAssetFromID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetCodeTo);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetCodeFrom);

                                                }
                                            }
                                            else if (varSearchComponent[2].ToString() == txtAssetCodeTo.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfAssetToID);
                                                varControlArrayList.Add(txtAssetCodeTo);
                                                varControlArrayList.Add(txtAssetTo);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (hdfAssetToID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetLocationCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetCodeTo);

                                                }
                                            }
                                            if (hdfSearchComponent.Value != "")
                                            {

                                                if (varSearchComponent_Grid[2] == grdAssetInformation.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAssetInformation_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdAssetInformation_AssetInformationCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAssetInformation_AssetInformationID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAssetInformation_AssetInformationCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAssetInformation_AssetInformation].Controls[0] as TextBox);
                                                        varControlArrayList.Add(null);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAssetInformation_AssetClassID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAssetInformation_AssetClassCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAssetInformation_AssetClass].Controls[0] as TextBox);


                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_11, varSearchComponent.Length);

                                                        if ((((e1.Item as GridEditableItem)[pconst_grdAssetInformation_AssetInformationID].Controls[0] as RadNumericTextBox).Text) != "")
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAssetInformation_TagCode].Controls[0] as TextBox));

                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAssetInformation_TagDescription].Controls[0] as TextBox));
                                                            }

                                                            BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session, grdAssetInformation, ((e1.Item as GridEditableItem)[pconst_grdAssetInformation_AssetInformationCode].Controls[0] as TextBox).Text, ((e1.Item as GridEditableItem)[pconst_grdAssetInformation_AssetInformation].Controls[0] as TextBox).Text);
                                                        }
                                                        else
                                                        {
                                                            ((e1.Item as GridEditableItem)[pconst_grdAssetInformation_AssetInformationTagDetailID].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdAssetInformation_TagCode].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdAssetInformation_TagDescription].Controls[0] as TextBox).Text = "";

                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAssetInformation_AssetInformationCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAssetInformation_AssetInformation].Controls[0] as TextBox));
                                                            }
                                                        }

                                                    }
                                                    hdfSearchComponent.Value = "";
                                                    Session["grdAssetInformation_Row"] = null;
                                                }
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformatinDetail:
                                        {
                                            if (hdfSearchComponent.Value != "")
                                            {

                                                if (varSearchComponent_Grid[2] == grdAssetInformation.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAssetInformation_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdAssetInformation_TagCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAssetInformation_AssetInformationTagDetailID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAssetInformation_TagCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAssetInformation_TagDescription].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAssetInformation_AssetCost].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAssetInformation_CumulativeDepreciation].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAssetInformation_AssetBookValue].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAssetInformation_AssetLocationID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAssetInformation_AssetLocationCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAssetInformation_AssetLocation].Controls[0] as TextBox);


                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_13, varSearchComponent.Length);

                                                        if ((((e1.Item as GridEditableItem)[pconst_grdAssetInformation_AssetInformationTagDetailID].Controls[0] as RadNumericTextBox).Text) != "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAssetInformation_RetirementTypeID].Controls[0] as RadComboBox));
                                                        }
                                                        else
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAssetInformation_TagCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAssetInformation_TagDescription].Controls[0] as TextBox));
                                                            }
                                                        }
                                                    }
                                                    hdfSearchComponent.Value = "";
                                                    Session["grdAssetInformation_Row"] = null;
                                                }
                                            }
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
                                                if (hdfAssetLocationID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetLocationCode);

                                                }
                                            }
                                        }
                                        break;


                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch:
                                        {
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdAssetInformation.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAssetInformation_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdAssetInformation_CustomerCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAssetInformation_CustomerIDcomp].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAssetInformation_CustomerCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAssetInformation_Customer].Controls[0] as TextBox);

                                                        //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);

                                                        if ((((e1.Item as GridEditableItem)[pconst_grdAssetInformation_CustomerIDcomp].Controls[0] as RadNumericTextBox).Text) != "")
                                                        {
                                                            if (grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_SaleValue].UniqueName == pconst_grdAssetInformation_SaleValueComp)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAssetInformation_SaleValueComp].Controls[0] as TextBox));

                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAssetInformation_SaleValue].Controls[0] as TextBox));


                                                            }


                                                        }
                                                        else
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAssetInformation_CustomerCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAssetInformation_Customer].Controls[0] as TextBox));
                                                            }
                                                        }
                                                    }
                                                    hdfSearchComponent.Value = "";
                                                    Session["grdAssetInformation_Row"] = null;
                                                }
                                            }
                                        }
                                        break;


                                }

                            }
                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                            hdfSoftwareSubComponentID.Value = "";
                            hdfSearchComponent.Value = "";

                        }
                    }
                    break;
            }
        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //protected void calDisposalDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceDisposalDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calDisposalDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(dtpDisposalDate);
        //}

        //protected void calEntryDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceEntryDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calEntryDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(dtpEntryDate);
        //}

        //protected void calReversalDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceReversalDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calReversalDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(dtpReversalDate);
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

        //protected void calRetirementDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    GridEditableItem itm = (sender as Calendar).NamingContainer as GridEditableItem;
        //    PopupControlExtender pceRetirementDate = (PopupControlExtender)(sender as Calendar).Parent.FindControl("pceRetirementDate");
        //    pceRetirementDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (sender as Calendar).SelectedDate.ToShortDateString()));

        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (itm[grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_OneTimeRegularID].UniqueName].Controls[0] as RadComboBox));

        //}
        //protected void txtRetirementDate_TextChanged(object sender, EventArgs e)
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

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
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (itm[grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_OneTimeRegularID].UniqueName].Controls[0] as RadComboBox));
        //        }
        //        (itm[pconst_grdAssetInformation_RetirementDate].FindControl("calRetirementDate") as Calendar).SelectedDate = varSelectedDate;
        //        (itm[pconst_grdAssetInformation_RetirementDate].FindControl("calRetirementDate") as Calendar).VisibleDate = varSelectedDate;

        //    }
        //    catch
        //    {
        //        (sender as TextBox).Text = "";
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
        //        throw;
        //    }
        //}

        //protected void calRetirementDate_VisibleMonthChanged(object sender, MonthChangedEventArgs e)
        //{
        //    Page page = HttpContext.Current.CurrentHandler as Page;

        //    GridEditableItem itm = (sender as Calendar).NamingContainer as GridEditableItem;
        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (itm[grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_RetirementDate].UniqueName].FindControl("txtRetirementDate") as TextBox));

        //}

        //private void Set_Calendar_Property(object sender, DateTime varDate)
        //{
        //    if ((sender as TextBox).ID == dtpDisposalDate.ID)
        //    {
        //        calDisposalDate.VisibleDate = varDate;
        //        calDisposalDate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == dtpEntryDate.ID)
        //    {
        //        calEntryDate.VisibleDate = varDate;
        //        calEntryDate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == dtpReversalDate.ID)
        //    {
        //        calReversalDate.VisibleDate = varDate;
        //        calReversalDate.SelectedDate = varDate;
        //    }

        //}

    }
}
