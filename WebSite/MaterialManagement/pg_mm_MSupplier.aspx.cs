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
using Telerik.Web.UI.Grid;
using System.Collections;
using CrystalDecisions.CrystalReports.Engine;


namespace DentaSoft.MaterialManagement
{
    public partial class pg_mm_MSupplier : System.Web.UI.Page
    {
        //*** Replace MM_MSupplier With the your table name
        //*** Replace WS_MaterialManagement With Your Module Name 
        //*** Add Form related Message In Table.
        #region Varibles_Declaration

        const byte pconstDataSet_Table_MM_MSupplier = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;
        WS_DentaSoft.WS_Reports objWS_Report;
        int pvarDataSet_RowCounter;

        //*** Address Contact Grid
        const string pconst_grd_Code = "Code";
        const string pconst_grd_Attribute = "Attribute";
        const string pconst_grd_Description = "Description";
        const string pconst_grd_Description1 = "Description1";
        const string pconst_grd_AttributeID = "AttributeID";
        const string pconst_grd_ValidRange = "ValidRange";
        const string pconst_grd_AttributeFormatTypeID = "AttributeFormatTypeID";
        const string pconst_grd_InfoTypeID = "InfoTypeID";
        const string pconst_grd_Compulsory = "Compulsory";
        const string pconst_grd_AttributeValidRangeID = "AttributeValidRangeID";
        const string pconst_grd_ClassManagementID = "ClassManagementID";

        const int pconst_grd_ColIndex_Description = 2;
        const int pconst_grd_ColIndex_Description1 = 3;
        //*** Address Contact Grid

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvCode.ErrorMessage = (ViewState["MM_MSupplier_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvDescription.ErrorMessage = (ViewState["MM_MSupplier_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvSupplierAccountGroup.ErrorMessage = (ViewState["MM_MSupplier_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvNatureofBusiness.ErrorMessage = (ViewState["MM_MSupplier_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvCurrency.ErrorMessage = (ViewState["MM_MSupplier_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                rqfvLanguage.ErrorMessage = (ViewState["MM_MSupplier_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                rqfvSuppliergroup.ErrorMessage = (ViewState["MM_MSupplier_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString();
                rqfvCompany.ErrorMessage = (ViewState["MM_MSupplier_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString();
                rqfvReason.ErrorMessage = (ViewState["MM_MSupplier_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString();
                rqfvCertificationNo.ErrorMessage = "Please Provide Certification No.";
                rqfvState.ErrorMessage = "Please Select State";
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button((ViewState["MM_MSupplier_DataSet"] == null ? null : (ViewState["MM_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MSupplier]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region set Link Button

        protected void set_Link_Button_Information()
        {
            if ((bool)ViewState["ScreenInEditMode"])
            {
                lnkbtnAccountingInformation.Enabled = true;
                lnkbtnBankInformation.Enabled = true;
                lnkbtnBranchInformation.Enabled = true;
                lnkbtnCompanyLevel.Enabled = true;
                lnkbtnOpeningBalanceDocument.Enabled = true;
                lnkbtnSupplierRegistrationForm.Enabled = true;
                lnkbtnPurchasingInformation.Enabled = true;
                lnkbtnPortalInformation.Enabled = true;
                lnkbtnSupplierEval.Enabled = true;
            }
            else
            {

                lnkbtnAccountingInformation.Enabled = false;
                lnkbtnAccountingInformation.Attributes.Remove("OnClick");

                lnkbtnBankInformation.Enabled = false;
                lnkbtnBankInformation.Attributes.Remove("OnClick");

                lnkbtnBranchInformation.Enabled = false;
                lnkbtnBranchInformation.Attributes.Remove("OnClick");

                lnkbtnCompanyLevel.Enabled = false;
                lnkbtnCompanyLevel.Attributes.Remove("OnClick");

                lnkbtnOpeningBalanceDocument.Enabled = false;
                lnkbtnOpeningBalanceDocument.Attributes.Remove("OnClick");


                lnkbtnSupplierRegistrationForm.Enabled = false;
                lnkbtnSupplierRegistrationForm.Attributes.Remove("OnClick");

                lnkbtnPurchasingInformation.Enabled = false;
                lnkbtnPurchasingInformation.Attributes.Remove("OnClick");

                lnkbtnPortalInformation.Enabled = false;
                lnkbtnPortalInformation.Attributes.Remove("OnClick");

                lnkbtnSupplierEval.Enabled = false;
                lnkbtnSupplierEval.Attributes.Remove("OnClick");
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                //BL_Common.Form_Common_Method.Set_Operation_Button(ajxmngr, (ViewState["MM_MSupplier_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["MM_MSupplier_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["MM_MSupplier_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["MM_MSupplier_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                btnPrint.Enabled = Convert.ToBoolean((ViewState["MM_MSupplier_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_View_Report]["Hasprivilege"]);
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                ViewState["SupplierID"] = (ViewState["MM_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["SupplierID"].ToString();
                hdfCodeID.Value = (ViewState["MM_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["SupplierID"].ToString();

                txtLegacyCode.Text = (ViewState["MM_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["LegacyCode"].ToString();
                txtCode.Text = (ViewState["MM_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                txtDescription.Text = (ViewState["MM_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["Description"].ToString();

                hdfSupplierGroupAccountID.Value = (ViewState["MM_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["SupplierAccountDefinationID"].ToString();
                txtSupplierAccountGroupCode.Text = (ViewState["MM_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["SupplierAccountDefinationCode"].ToString();
                txtSupplierAccountGroupDescription.Text = (ViewState["MM_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["SupplierAccountDefination"].ToString();
                hdfNumberingSystemID.Value = (ViewState["MM_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["SupplierAccountDefinationNumberingSystemID"].ToString();

                hdfTradingPartnerCustomerID.Value = (ViewState["MM_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["CustomerID"].ToString();
                txtTradingPartnerCustomer.Text = (ViewState["MM_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["CustomerCode"].ToString();
                txtTradingPartnerCustomerDescription.Text = (ViewState["MM_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["Customer"].ToString();

                hdfSuppliergroupID.Value = (ViewState["MM_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["SupplierGroupID"].ToString();
                txtSuppliergroupcode.Text = (ViewState["MM_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["SupplierGroupCode"].ToString();
                txtSuppliergroup.Text = (ViewState["MM_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["SupplierGroup"].ToString();

                hdfSupplierCategoryID.Value = (ViewState["MM_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["SupplierCategoryID"].ToString();
                txtSupplierCategoryCode.Text = (ViewState["MM_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["SupplierCategoryCode"].ToString();
                txtSupplierCategory.Text = (ViewState["MM_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["SupplierCategory"].ToString();

                hdfParentsupplierID.Value = (ViewState["MM_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["ParentsupplierID"].ToString();
                txtParentsupplierCode.Text = (ViewState["MM_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["ParentsupplierCode"].ToString();
                txtParentsupplierDescription.Text = (ViewState["MM_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["Parentsupplier"].ToString();

                cmbNatureofBusiness.SelectedValue = (ViewState["MM_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["NatureofBusinessID"].ToString();


                cmbState.SelectedValue = (ViewState["MM_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["SupplierTerritoryID"].ToString();
                cmbCurrency.SelectedValue = (ViewState["MM_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["CurrencyID"].ToString();
                cmbLanguage.SelectedValue = (ViewState["MM_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["SupplierLanguageID"].ToString();

                chkIsgroupsupplier.Checked = Convert.ToBoolean((ViewState["MM_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["IsGroupSupplier"]);
                hdfCompanyID.Value = (ViewState["MM_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["CompanyID"].ToString();
                txtCompanycode.Text = (ViewState["MM_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["CompanyCode"].ToString();
                txtCompany.Text = (ViewState["MM_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["Company"].ToString();

                hdfAssetLocationID.Value = (ViewState["MM_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["AssetLocationID"].ToString();
                txtAssetLocationCode.Text = (ViewState["MM_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["AssetLocationCode"].ToString();
                txtAssetLocation.Text = (ViewState["MM_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["AssetLocation"].ToString();

                hdfCostCenterID.Value = (ViewState["MM_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["CostCenterID"].ToString();
                txtCostCenterCode.Text = (ViewState["MM_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["CostCenterCode"].ToString();
                txtCostCenter.Text = (ViewState["MM_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["CostCenter"].ToString();

                txtRemark.Text = (ViewState["MM_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["Remark"].ToString();

                chkdeactivate.Checked = Convert.ToBoolean((ViewState["MM_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["Deactivate"]);

                txtReason.Text = (ViewState["MM_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["Reason"].ToString();

                if (hdfNumberingSystemID.Value != "")
                {
                    if (Convert.ToInt32(hdfNumberingSystemID.Value) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))
                    {
                        rqfvCode.Enabled = true;
                        ViewState["AutomaticNumberingSystem"] = false;
                    }
                    else
                    {
                        rqfvCode.Enabled = false;
                        ViewState["AutomaticNumberingSystem"] = true;
                    }
                }

                cmbTypeofBusiness.SelectedValue = (ViewState["MM_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["TypeofBusinessID"].ToString();
                chkIsISOCertified.Checked = Convert.ToBoolean((ViewState["MM_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["IsISOCertified"]);
                txtCertificationNo.Text = (ViewState["MM_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["CertificationNo"].ToString();


                if ((ViewState["MM_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["EstablishedYear"] == DBNull.Value ||
                Convert.ToDateTime((ViewState["MM_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["EstablishedYear"]) == objLogin_Information.NullDate)
                {
                    dtpEstablishedYear.SelectedDate = null;
                }
                else
                {
                    dtpEstablishedYear.SelectedDate = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime((ViewState["MM_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["EstablishedYear"]).ToShortDateString()));
                }

                ActivateRelatedButtons();
                ActivateRelatedButtonsDocument();
                Set_Company();
                Set_Reason();
                ISOCertified();
                enablecontrol();
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier)] = null;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierAccountGroupCode);

                lblCreatedBy.Text = (ViewState["MM_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = (ViewState["MM_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (ViewState["MM_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (ViewState["MM_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());

                txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (ViewState["MM_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MSupplier].Rows.Count.ToString());

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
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
                Sql_MyDataSet = (DataSet)ViewState["MM_MSupplier_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["SupplierAccountDefinationID"] = hdfSupplierGroupAccountID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["SupplierAccountDefinationCode"] = txtSupplierAccountGroupCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["SupplierAccountDefination"] = txtSupplierAccountGroupDescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["SupplierAccountDefinationNumberingSystemID"] = hdfNumberingSystemID.Value;

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["SupplierID"] = hdfCodeID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["LegacyCode"] = txtLegacyCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["Description"] = txtDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["NatureofBusinessID"] = cmbNatureofBusiness.SelectedValue;

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["CustomerID"] = hdfTradingPartnerCustomerID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["CustomerCode"] = txtTradingPartnerCustomer.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["Customer"] = txtTradingPartnerCustomerDescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["ParentsupplierID"] = hdfParentsupplierID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["ParentsupplierCode"] = txtParentsupplierCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["Parentsupplier"] = txtParentsupplierDescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["SupplierGroupID"] = hdfSuppliergroupID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["SupplierGroupCode"] = txtSuppliergroupcode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["SupplierGroup"] = txtSuppliergroup.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["SupplierCategoryID"] = hdfSupplierCategoryID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["SupplierCategoryCode"] = txtSupplierCategoryCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["SupplierCategory"] = txtSupplierCategory.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["CurrencyID"] = cmbCurrency.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["SupplierLanguageID"] = cmbLanguage.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["IsGroupSupplier"] = chkIsgroupsupplier.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["CompanyID"] = (hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["CompanyCode"] = txtCompanycode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["Company"] = txtCompany.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["AssetLocationID"] = (hdfAssetLocationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAssetLocationID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["AssetLocationCode"] = txtAssetLocationCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["AssetLocation"] = txtAssetLocation.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["CostCenterID"] = (hdfCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCostCenterID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["CostCenterCode"] = txtCostCenterCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["CostCenter"] = txtCostCenter.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemark.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["Deactivate"] = chkdeactivate.Checked;

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["Reason"] = txtReason.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["SupplierTerritoryID"] = cmbState.SelectedValue;

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["IsISOCertified"] = chkIsISOCertified.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["TypeofBusinessID"] = cmbTypeofBusiness.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["CertificationNo"] = txtCertificationNo.Text.Trim();
                if (dtpEstablishedYear.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["EstablishedYear"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["EstablishedYear"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEstablishedYear.SelectedDate.ToString());
                }

                if ((bool)ViewState["AutomaticNumberingSystem"] == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["Code"] = txtCode.Text;
                }

                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                ViewState["MM_MSupplier_DataSet"] = Sql_MyDataSet;
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter].Delete();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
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
                txtCode.Text = "";
                txtDescription.Text = "";
                hdfCodeID.Value = "";

                hdfSupplierGroupAccountID.Value = "";
                txtSupplierAccountGroupCode.Text = "";
                txtSupplierAccountGroupDescription.Text = "";

                cmbCurrency.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbLanguage.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbNatureofBusiness.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbTypeofBusiness.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbState.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                hdfSuppliergroupID.Value = "";
                txtSuppliergroupcode.Text = "";
                txtSuppliergroup.Text = "";

                hdfSupplierCategoryID.Value = "";
                txtSuppliergroupcode.Text = "";
                txtSuppliergroup.Text = "";

                hdfNumberingSystemID.Value = "";

                txtTradingPartnerCustomer.Text = "";
                txtTradingPartnerCustomerDescription.Text = "";
                hdfTradingPartnerCustomerID.Value = "";

                txtParentsupplierCode.Text = "";
                txtParentsupplierDescription.Text = "";
                hdfParentsupplierID.Value = "";

                hdfSupplierCategoryID.Value = "";
                txtSupplierCategoryCode.Text = "";
                txtSupplierCategory.Text = "";

                txtLegacyCode.Text = "";

                chkIsgroupsupplier.Checked = false;

                hdfCompanyID.Value = "";
                txtCompanycode.Text = "";
                txtCompany.Text = "";

                chkdeactivate.Checked = false;
                chkIsISOCertified.Checked = false;
                txtReason.Text = "";
                txtCertificationNo.Text = "";
                dtpEstablishedYear.SelectedDate = null;
                hdfAssetLocationID.Value = "";
                txtAssetLocationCode.Text = "";
                txtAssetLocation.Text = "";

                hdfCostCenterID.Value = "";
                txtCostCenterCode.Text = "";
                txtCostCenter.Text = "";

                txtRemark.Text = "";
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier)] = null;

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                Session["MM_MSupplier_DataAdapter"] = null;
                ViewState["MM_MSupplier_DataSet"] = null;
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                rqfvCode.Enabled = true;
                //Grid New Code
                //<< AddressContact 
                ViewState["SupplierID"] = 0;
                enablecontrol();
                Reasoncontrol();

                ActivateRelatedButtonsDocument();
                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Value_In_Controls();
                }
                Set_Company();

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierAccountGroupCode);
                Set_Reason();
                ISOCertified();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierAccountGroupCode);
                throw ex;
            }
        }

        #endregion

        #region Fill_Combo

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information;
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbLanguage, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Language, BL_Common.Common.Enum_ComboListType.Clt_Boundid, true, false, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNatureofBusiness, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_supplier_natureofbusiness, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbTypeofBusiness, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_TypeofBusiness, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbState, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 0, 0);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReportType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, (byte)objLogin_Information.LoginLanguageID, false);
            cmbReportType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType);
        }

        #endregion

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Check_Form_SupplierGroupExists()
        {
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            if (objWS_MaterialManagement.Check_GroupSupplier_Exists_ForCompany(Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(Convert.ToString(ViewState["SupplierID"]) == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["SupplierID"])) == true)
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
        }

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button btn)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            if (btn == BL_Common.Common.Enum_Operation_Button.Delete)
            {
                bool varRetValue = false;
                varRetValue = objWS_MaterialManagement.Check_Supplier_IsMapped(Convert.ToInt32(ViewState["SupplierID"]));

                if (varRetValue == true)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

            }
            else
            {
                //if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(ajxmngr, Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier)] as DataSet), (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier), Convert.ToInt32(ViewState["SupplierID"]), 0, 0) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier)] as DataSet);
                if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Material_Management), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier), Convert.ToInt32(ViewState["SupplierID"]), 0, 0) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier)] = SQL_MyDataSet_MultiLanguage_Information;
                //if (chkdeactivate.Checked == true && txtReason.Text=="")
                //{
                //    ajxmngr.Alert("Please Provied Reason");
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReason);
                //}

                if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true)
                {
                    if (chkIsgroupsupplier.Checked == true)
                    {
                        byte varRetVal = 0;

                        varRetVal = objWS_MaterialManagement.MM_MSupplier_SavingValidations((short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(Convert.ToString(ViewState["SupplierID"]) == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Convert.ToString(ViewState["SupplierID"])), (bool)ViewState["ScreenInEditMode"]);

                        switch (varRetVal)
                        {
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve:
                                {
                                    ajxmngr.Alert((ViewState["MM_MSupplier_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            //break;
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven:
                                {
                                    ajxmngr.Alert((ViewState["MM_MSupplier_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                                // break;
                        }
                    }

                }
                if ((dtpEstablishedYear.SelectedDate > objLogin_Information.ServerDate.Date))
                {
                    ajxmngr.Alert("Established Year can't be future date");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEstablishedYear);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }

            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;

        }

        #endregion

        protected void Set_Default_Value_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            cmbCurrency.SelectedValue = Convert.ToByte(objLogin_Information.LocalCurrencyID).ToString();

            switch (objLogin_Information.LoginRoleTypeID)
            {
                case (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Company_User:

                    cmbLanguage.SelectedValue = objLogin_Information.LoginLanguageID.ToString();
                    cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
                    break;

                case (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User:

                    cmbLanguage.SelectedValue = objLogin_Information.LoginLanguageID.ToString();
                    cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();

                    break;

                default:
                    break;
            }
        }

        #region Set_Component_Search_Attribute

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtCode, txtCode.ID, imgbtnCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MSupplierGroupAccountDefination, txtSupplierAccountGroupCode, txtSupplierAccountGroupCode.ID, imgbtnSupplierAccountGroup.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtParentsupplierCode, txtParentsupplierCode.ID, imgbtnParentsupplierCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtTradingPartnerCustomer, txtTradingPartnerCustomer.ID, imgbtnTradingPartnerCustomerCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplierGroup, txtSuppliergroupcode, txtSuppliergroupcode.ID, imgbtnSuppliergroup.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplierCategory, txtSupplierCategoryCode, txtSupplierCategoryCode.ID, imgbtnSupplierCategory.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanycode, txtCompanycode.ID, imgbtnCompany.ID, "", 0, "");
            // BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetLocation, txtAssetLocationCode, txtAssetLocationCode.ID, imgbtnAssetLocation.ID, "", 0, "");
            // BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Controlling, BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter, txtCostCenterCode, txtCostCenterCode.ID, imgbtnCostCenter.ID, "", 0, "");
        }
        #endregion

        //protected void Set_MultiLanguage_Attribute()
        //{
        //    btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier) + ",'" + ViewState["SupplierID"].ToString() + "',0,0,true,'')");
        //}

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Material_Management) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier) + ",'" + ViewState["SupplierID"].ToString() + "',0,0,true,0)", true);
        }

        private void ActivateRelatedButtons()
        {
            lnkbtnBranchInformation.Attributes.Add("OnClick", "Open_Supplier_BranchInformation_NEW(" + ViewState["SupplierID"].ToString() + " ,'" + Server.UrlEncode(txtCode.Text.Trim()).Replace("'", "\\'") + "','" + Server.UrlEncode(txtDescription.Text.Trim()).Replace("'", "\\'") + "'," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier) + ")");
            lnkbtnCompanyLevel.Attributes.Add("OnClick", "Open_Common_AvailiblityRule(" + ViewState["SupplierID"].ToString() + " ,'" + Server.UrlEncode(txtCode.Text).Replace("'", "\\'") + "','" + Server.UrlEncode(txtDescription.Text).Replace("'", "\\'") + "'," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier) + ")");
            //lnkbtnOpeningBalanceDocument.Attributes.Add("OnClick", "Open_Supplier_OpeningBalanceDocumentWindow(" + ViewState["SupplierID"].ToString() + " ,'" + Server.UrlEncode(txtCode.Text).Replace("'", "\\'") + "','" + Server.UrlEncode(txtDescription.Text).Replace("'", "\\'") + "'," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier) + ")");
            lnkbtnOpeningBalanceDocument.Attributes.Add("OnClick", "Open_Supplier_OpeningBalanceDocumentWindow(" + ViewState["SupplierID"].ToString() + " ,'" + Server.UrlEncode(txtCode.Text).Replace("'", "\\'") + "','" + Server.UrlEncode(txtDescription.Text).Replace("'", "\\'") + "'," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_OpeningBalanceDocument) + ")");
            lnkbtnPurchasingInformation.Attributes.Add("OnClick", "Open_Supplier_PurchasingInformation_New(" + ViewState["SupplierID"].ToString() + " ,'" + Server.UrlEncode(txtCode.Text).Replace("'", "\\'") + "','" + Server.UrlEncode(txtDescription.Text).Replace("'", "\\'") + "'," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier) + ")");
            lnkbtnBankInformation.Attributes.Add("OnClick", "Open_Supplier_BankInformation(" + ViewState["SupplierID"].ToString() + " ,'" + Server.UrlEncode(txtCode.Text).Replace("'", "\\'") + "','" + Server.UrlEncode(txtDescription.Text).Replace("'", "\\'") + "'," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier) + ")");
            lnkbtnAccountingInformation.Attributes.Add("OnClick", "Open_Supplier_AccountingInformation(" + ViewState["SupplierID"].ToString() + " ,'" + Server.UrlEncode(txtCode.Text).Replace("'", "\\'") + "','" + Server.UrlEncode(txtDescription.Text).Replace("'", "\\'") + "'," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier) + ")");
            lnkbtnPortalInformation.Attributes.Add("OnClick", "Open_Supplier_PortalInformation(" + ViewState["SupplierID"].ToString() + " ,'" + Server.UrlEncode(txtCode.Text).Replace("'", "\\'") + "','" + Server.UrlEncode(txtDescription.Text).Replace("'", "\\'") + "'," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier) + ")");

            lnkbtnSupplierEval.Attributes.Add("OnClick", "Open_SupplierEval(" + ViewState["SupplierID"].ToString() + " ,'" + Server.UrlEncode(txtCode.Text).Replace("'", "\\'") + "','" + Server.UrlEncode(txtDescription.Text).Replace("'", "\\'") + "'," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier) + ")");
        }

        protected void Set_Company()
        {
            if (chkIsgroupsupplier.Checked == true)
            {
                lblCompany.Font.Bold = true;
                rqfvCompany.Enabled = true;
                txtCompanycode.ReadOnly = false;
                imgbtnCompany.Enabled = true;
            }
            else
            {
                lblCompany.Font.Bold = false;
                rqfvCompany.Enabled = false;
                txtCompanycode.ReadOnly = true;
                txtCompanycode.Text = "";
                txtCompany.Text = "";
                hdfCompanyID.Value = "";
                imgbtnCompany.Enabled = false;
            }
        }
        protected void chkIsgroupsupplier_CheckedChanged(object sender, EventArgs e)
        {
            Set_Company();
            if (chkIsgroupsupplier.Checked == true)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbLanguage);
            }
        }

        protected void chkdeactivate_CheckedChanged(object sender, EventArgs e)
        {
            Set_Reason();
            if (chkdeactivate.Checked == true)
            {

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReason);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
            }
        }

        protected void Set_Reason()
        {
            if (chkdeactivate.Checked == true)
            {
                lblReason.Font.Bold = true;
                txtReason.Enabled = true;
                rqfvReason.Enabled = true;
            }
            else
            {
                rqfvReason.Enabled = false;
                lblReason.Enabled = false;
                txtReason.Enabled = false;
                lblReason.Font.Bold = false;
                txtReason.Text = "";
            }
        }

        #region Activate_Related_ButtonsDocument

        private void ActivateRelatedButtonsDocument()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                lnkbtnUploadDocument.Enabled = true;
                lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_ScanDocument('" + Convert.ToInt32(ViewState["SupplierID"]) + "','" + Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType) + "'," + (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier + "," + 0 + ")");
                if (hdfAssetLocationID.Value != "" && hdfAssetLocationID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    // lnkAssetInformation.Enabled = BL_Common.Form_Common_Method.Check_For_Security(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Assets), objLogin_Information.LoginRoleID, BL_Common.Common.Enum_ScreenPrivilege.Prv_View_Report);
                }
                else
                {
                    lnkAssetInformation.Enabled = false;
                }
            }
            else
            {
                lnkAssetInformation.Enabled = false;
                lnkbtnUploadDocument.Enabled = false;
                lnkbtnUploadDocument.Attributes.Remove("OnClick");
            }
        }

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            if (!Page.IsPostBack)
            {
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_MaterialManagement.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier);
                    ViewState["MM_MSupplier_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, HyperLinkScreen_Help);
                    if (SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows.Count != 0)
                    {
                        if (((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtype"] == false) && ((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtypeIsDefault"] == false))
                        {
                            rqfvCode.Enabled = false;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                        }
                    }

                    // BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmMSupplier);

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierAccountGroupCode);
                    Set_Validator_Error_Message();
                    ViewState["SupplierID"] = 0;

                    Set_Default_Value_In_Controls();

                    Set_Atribute_For_Search_Component_And_Link_Window();


                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["Search_From_TextChange"] = false;
                    enablecontrol();
                    Reasoncontrol();
                    Set_Operation_Button();
                    set_Link_Button_Information();
                    ActivateRelatedButtonsDocument();
                    Fill_Combo();
                    Set_Company();
                    Set_Reason();
                    ISOCertified();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_MaterialManagement = null;
                }
            }
        }

        private void enablecontrol()
        {
            if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true)
            {
                chkIsgroupsupplier.Enabled = false;
                txtCompanycode.ReadOnly = true;
                imgbtnCompany.Enabled = false;

            }
            else
            {
                chkIsgroupsupplier.Enabled = true;

            }
        }


        private void Reasoncontrol()
        {
            if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true)
            {
                chkdeactivate.Enabled = false;
                txtReason.ReadOnly = true;
            }
            else
            {
                chkdeactivate.Enabled = true;
            }
        }



        #region Operation Button

        protected void lnkAssetInformation_Clicked(object sender, EventArgs e)
        {
            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();

            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_acc_MAsset_Information.rpt"));
            //if (objWS_Report.Asset_Information(Session, this, myReportDocument,
            //        0, "", "",
            //        0, "", "",
            //        Convert.ToInt32(hdfAssetLocationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAssetLocationID.Value), "", "",
            //        0, "", "",
            //        0, "",
            //        Convert.ToByte(BL_Common.Common.Enum_Auto_Common_GroupBy.Asset_class), "", 0, "",
            //        objLogin_Information.NullDate, objLogin_Information.NullDate, true
            //       ) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            //{
            //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkAssetInformation);
            //    return;
            //}

        }

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();
            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_mm_MSupplier.rpt"));
            if (objWS_Report.MM_MSupplier_Details(Session, this, myReportDocument, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, Convert.ToInt16(cmbReportType.SelectedValue), Convert.ToByte(cmbReportType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_MM_ReportType.Login_Company_Wise) ? true : false,
                (ViewState["MM_MSupplier_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                return;
            }

        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                string varSupplierCode;
                int varSupplierID;
                int varError_Number = 0;
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        //$$$ If Screen is in edit mode then update record
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            DataSet Sql_MyDataSet = new DataSet();
                            Sql_MyDataSet = (DataSet)ViewState["MM_MSupplier_DataSet"];

                            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                            //*** Screen wise changes for parameters
                            varError_Number = objWS_MaterialManagement.MM_MSupplier_Update((int)Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["SupplierID"],
                                Convert.ToInt32(hdfSupplierGroupAccountID.Value), txtLegacyCode.Text.Trim(),
                                txtCode.Text.Trim(), txtDescription.Text.Trim(), Convert.ToByte(cmbNatureofBusiness.SelectedValue),
                                Convert.ToInt32(hdfTradingPartnerCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfTradingPartnerCustomerID.Value),
                                Convert.ToInt32(hdfParentsupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentsupplierID.Value),
                                Convert.ToInt32(hdfSuppliergroupID.Value),
                                Convert.ToInt32(hdfSupplierCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierCategoryID.Value),
                                Convert.ToByte(cmbCurrency.SelectedValue),
                                Convert.ToByte(cmbLanguage.SelectedValue),
                                chkIsgroupsupplier.Checked,
                                Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
                                Convert.ToInt32(hdfAssetLocationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAssetLocationID.Value),
                                Convert.ToInt32(hdfCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCostCenterID.Value),
                                txtRemark.Text.Trim(), (bool)ViewState["AutomaticNumberingSystem"],
                                chkdeactivate.Checked, txtReason.Text.Trim(), Convert.ToByte(cmbState.SelectedValue),
                                ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier)] as DataSet).Copy())
                                , Convert.ToInt32(cmbTypeofBusiness.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbTypeofBusiness.SelectedValue)
                                , chkIsISOCertified.Checked, txtCertificationNo.Text.Trim(),
                                Convert.ToDateTime(dtpEstablishedYear.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEstablishedYear.SelectedDate.ToString())))
                                );

                            Sql_MyDataSet = null;

                            //$$$ If update into database is sucessful && varRequiredFieldError == 0
                            if (varError_Number == 0)
                            {
                                //$$$ If insert into dataset is sucessful
                                if (Update_Into_DataSet())
                                {
                                    Set_Control_Value_From_DataSet();
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierAccountGroupCode);
                                }
                                //$$$ If update into dataset is not sucessful
                                else
                                {
                                    Clear_Page_Control();
                                    Set_Operation_Button();

                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierAccountGroupCode);
                                }
                            }
                            //$$$ If update into database is not sucessful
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
                        //$$$ If Screen is in insert mode then inseert record
                        else
                        {
                            //*** Screen wise changes for parameters
                            varError_Number = objWS_MaterialManagement.MM_MSupplier_Insert(
                            Convert.ToInt32(hdfSupplierGroupAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierGroupAccountID.Value),
                            Convert.ToInt32(hdfNumberingSystemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfNumberingSystemID.Value),
                            txtLegacyCode.Text.Trim(), txtCode.Text.Trim(), txtDescription.Text.Trim(), Convert.ToByte(cmbNatureofBusiness.SelectedValue),
                            Convert.ToInt32(hdfTradingPartnerCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfTradingPartnerCustomerID.Value),
                            Convert.ToInt32(hdfParentsupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentsupplierID.Value),
                            Convert.ToInt32(hdfSuppliergroupID.Value),
                            Convert.ToInt32(hdfSupplierCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierCategoryID.Value),
                            Convert.ToByte(cmbCurrency.SelectedValue),
                            Convert.ToByte(cmbLanguage.SelectedValue),
                            chkIsgroupsupplier.Checked,
                            Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
                            Convert.ToInt32(hdfAssetLocationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAssetLocationID.Value),
                            Convert.ToInt32(hdfCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCostCenterID.Value),
                            txtRemark.Text.Trim(), (bool)ViewState["AutomaticNumberingSystem"],
                             chkdeactivate.Checked, txtReason.Text.Trim(), Convert.ToByte(cmbState.SelectedValue),
                            ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier)] as DataSet).Copy()),
                            Convert.ToInt32(cmbTypeofBusiness.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbTypeofBusiness.SelectedValue)
                            , chkIsISOCertified.Checked, txtCertificationNo.Text.Trim(),
                           Convert.ToDateTime(dtpEstablishedYear.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEstablishedYear.SelectedDate.ToString()))),
                            out varSupplierCode, out varSupplierID);

                            //$$$ If insert into database is sucessful
                            if (varError_Number == 0)
                            {
                                //Clear_Page_Control(true);
                                ViewState["Code"] = varSupplierCode;
                                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Additional_Info]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                                ViewState["ConfirmationPostBack_Save"] = true;
                                return;
                                //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + varSupplierCode.ToString();
                            }
                            //$$$ If insert into database is not sucessful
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
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                                }
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                            }
                        }
                    }
                }
                catch
                {
                    //$$$ If Screen is in edit mode
                    if ((bool)ViewState["ScreenInEditMode"] == true)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                    }
                    //$$$ If Screen is in insert mode
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                    }
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
                finally
                {
                    objWS_MaterialManagement = null;

                }

            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            try
            {
                //*** Screen wise changes for parameter
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_MaterialManagement.MM_MSupplier_Search(0, 0, "", txtCode.Text.Trim(), "", 0, 0, 0, 0, 0, 0, 0, false, true, 0, 0, 0, "", false, "", out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchResult = objWS_MaterialManagement.MM_MSupplier_Search(Convert.ToInt32(hdfCodeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCodeID.Value), Convert.ToInt32(hdfSupplierGroupAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierGroupAccountID.Value), txtLegacyCode.Text.Trim(), txtCode.Text.Trim(), txtDescription.Text.Trim(), Convert.ToByte(cmbNatureofBusiness.SelectedValue), Convert.ToInt32(hdfTradingPartnerCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfTradingPartnerCustomerID.Value),
                    Convert.ToInt32(hdfParentsupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentsupplierID.Value), Convert.ToInt32(hdfSuppliergroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSuppliergroupID.Value), Convert.ToInt32(hdfSupplierCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierCategoryID.Value), Convert.ToByte(cmbCurrency.SelectedValue), Convert.ToByte(cmbLanguage.SelectedValue), chkIsgroupsupplier.Checked, false,
                    Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
                                Convert.ToInt32(hdfAssetLocationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAssetLocationID.Value),
                                Convert.ToInt32(hdfCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCostCenterID.Value),
                                txtRemark.Text.Trim(),
                                chkdeactivate.Checked, txtReason.Text.Trim(), out Sql_MyDataSet, out SQL_MyDataAdapter);
                }

                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["MM_MSupplier_DataSet"] = Sql_MyDataSet;
                    Session["MM_MSupplier_DataAdapter"] = SQL_MyDataAdapter;
                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                    ViewState["ScreenInEditMode"] = true;
                    set_Link_Button_Information();
                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MSupplier].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSearch);
            }
            finally
            {
                objWS_MaterialManagement = null;
                Sql_MyDataSet = null;

                SQL_MyDataAdapter = null;
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Delete_Confirmation"]) == false)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteConfirmation]["Description"].ToString(), btnDelete.ID, hdfSoftwareSubComponentID.ID);
                ViewState["Delete_Confirmation"] = true;
                return;
            }
            if (Convert.ToBoolean(ViewState["Delete_Confirmation"]) == true)
            {
                ViewState["Delete_Confirmation"] = false;
                if ((hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1] == "" ? false : Convert.ToBoolean(hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1])) == false)
                {
                    hdfSoftwareSubComponentID.Value = "";
                    return;
                }
                hdfSoftwareSubComponentID.Value = "";
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                int varError_Number = 0;
                DataSet Sql_MyDataSet = new DataSet();

                try
                {
                    if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        Sql_MyDataSet = (DataSet)ViewState["MM_MSupplier_DataSet"];
                        pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                        int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MSupplier].Rows.Count;

                        int varDeletedSupplierID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MSupplier].Rows[pvarDataSet_RowCounter]["SupplierID"]; ;

                        //$$$ If delete from dataset is successful
                        if (Delete_From_DataSet(Sql_MyDataSet))
                        {
                            //*** Screen wise changes for parameter
                            varError_Number = objWS_MaterialManagement.MM_MSupplier_Delete(varDeletedSupplierID);

                            //$$$ If delete from database is successful
                            if (varError_Number == 0)
                            {
                                Sql_MyDataSet.AcceptChanges();
                                ViewState["MM_MSupplier_DataSet"] = Sql_MyDataSet;

                                //$$$ If only one record was present and that was deleted suceessfully.
                                if ((varTotalCount == 1) && (pvarDataSet_RowCounter == BL_Common.Common.Const_On_First_Record))
                                {
                                    Clear_Page_Control();
                                    Set_Operation_Button();
                                }
                                else
                                {
                                    //$$$ If last record was deleted and that was deleted suceessfully.
                                    if (varTotalCount == (pvarDataSet_RowCounter + 1))
                                    {
                                        ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                                    }
                                    Set_Control_Value_From_DataSet();
                                    Set_Navigate_Button();

                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                                }
                            }
                            //$$$ If delete from database is not successful
                            else
                            {
                                if (varError_Number == BL_Common.Common.Const_Foreign_Key_Violation)
                                {
                                    Sql_MyDataSet.RejectChanges();
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString());
                                }
                                else
                                {
                                    Sql_MyDataSet.RejectChanges();
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                                }
                            }
                        }
                        //$$$ If delete from dataset is not successful
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                        }
                    }
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                    Sql_MyDataSet.RejectChanges();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                }
                finally
                {
                    objWS_MaterialManagement = null;
                    Sql_MyDataSet = null;

                }
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
                Set_Operation_Button();
                set_Link_Button_Information();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
            }
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            {
                //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["MM_MSupplier_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MSupplier].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        ViewState["MM_MSupplier_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MSupplier].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        }
                        Set_Control_Value_From_DataSet();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();

                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    }
                }
                //$$$ If Screen in insert mode
                else
                {
                    Clear_Page_Control(true);
                    Set_Operation_Button();
                    set_Link_Button_Information();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnRefresh);
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        #endregion Operation Button

        #region Nevigation Button
        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);

                Set_Control_Value_From_DataSet();
                Set_Navigate_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnPrevious);
            }
        }

        protected void lnkbtnNext_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] + 1);
                Set_Control_Value_From_DataSet();
                Set_Navigate_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnNext);
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (DataSet)ViewState["MM_MSupplier_DataSet"];
                varMoveToRecordCounter = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtRecord.Text)) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MSupplier].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtRecord.Text)) - 1;
                    Set_Control_Value_From_DataSet();
                    Set_Navigate_Button();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveDesiredRecord]["Description"].ToString();
                }
                //$$$ If provided record count information is not valid.
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TotalCountExceed]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRecord);
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnGo);
            }
            finally
            {
                Sql_MyDataSet = null;

            }
        }

        #endregion Nevigation Button

        #region imgbtn events....

        protected void imgbtnCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCode_TextChanged(sender, e);
        }

        protected void imgbtnSupplierAccountGroup_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSupplierAccountGroupCode_TextChanged(sender, e);
        }

        protected void imgbtnParentsupplierCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtParentsupplierCode_TextChanged(sender, e);
        }

        protected void imgbtnSuppliergroup_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSuppliergroupcode_TextChanged(sender, e);
        }

        protected void imgbtnSupplierCategory_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSupplierCategoryCode_TextChanged(sender, e);
        }

        protected void imgbtnTradingPartnerCustomerCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtTradingPartnerCustomer_TextChanged(sender, e);
        }

        protected void imgbtnCompany_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCompanycode_TextChanged(sender, e);
        }

        #endregion

        #region Textchanged....

        protected void imgbtnAssetLocation_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtAssetLocationCode_TextChanged(sender, e);
        }

        protected void txtAssetLocationCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow = null;
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetLocation, txtAssetLocationCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtAssetLocationCode.ID, out My_DataRow,
            //        txtAssetLocationCode.Text.Trim(), 0, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, BL_Common.Common.Enum_SituationID.None);

            ViewState["ImageButtonClicked"] = false;

            hdfAssetLocationID.Value = My_DataRow["ID"].ToString();
            txtAssetLocationCode.Text = My_DataRow["Code"].ToString();
            txtAssetLocation.Text = My_DataRow["Description"].ToString();

            if (hdfAssetLocationID.Value == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetLocationCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbLanguage);
            }
        }

        protected void imgbtnCostCenter_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCostCenterCode_TextChanged(sender, e);
        }

        protected void txtCostCenterCode_TextChanged(object sender, EventArgs e)
        {
            //BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            //objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //DataRow My_DataRow;
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Controlling, (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter, txtCostCenterCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCostCenterCode.ID, out My_DataRow,
            //        txtCostCenterCode.Text.Trim(), 0, 0, BL_Common.Common.Enum_SituationID.None);

            //ViewState["ImageButtonClicked"] = false;

            //hdfCostCenterID.Value = My_DataRow["ID"].ToString();
            //txtCostCenterCode.Text = My_DataRow["Code"].ToString();
            //txtCostCenter.Text = My_DataRow["Description"].ToString();

            //if (hdfCostCenterID.Value == "")
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCostCenterCode);
            //}
            //else
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbLanguage);
            //}
        }

        protected void txtParentsupplierCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtParentsupplierCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtParentsupplierCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, txtParentsupplierCode.Text.Trim(), false, true, 0, Convert.ToInt32(hdfCodeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCodeID.Value), 0, 0, BL_Common.Common.Enum_SituationID.None);
            ViewState["ImageButtonClicked"] = false;
            hdfParentsupplierID.Value = My_DataRow["ID"].ToString();
            txtParentsupplierCode.Text = My_DataRow["Code"].ToString();
            txtParentsupplierDescription.Text = My_DataRow["Description"].ToString();
            if (hdfParentsupplierID.Value == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParentsupplierCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSuppliergroupcode);
            }
        }

        protected void txtTradingPartnerCustomer_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtTradingPartnerCustomer.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtTradingPartnerCustomer.ID, out My_DataRow, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, 0, txtTradingPartnerCustomer.Text.Trim(), 0, 0, 0, 0, false, false, BL_Common.Common.Enum_SituationID.None);
            ViewState["ImageButtonClicked"] = false;
            hdfTradingPartnerCustomerID.Value = My_DataRow["ID"].ToString();
            txtTradingPartnerCustomer.Text = My_DataRow["Code"].ToString();
            txtTradingPartnerCustomerDescription.Text = My_DataRow["Description"].ToString();
            if (hdfTradingPartnerCustomerID.Value == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTradingPartnerCustomer);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkIsgroupsupplier);
            }
        }

        protected void txtSuppliergroupcode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplierGroup, txtSuppliergroupcode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSuppliergroupcode.ID, out My_DataRow, txtSuppliergroupcode.Text.Trim(), Convert.ToInt32(hdfSuppliergroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSuppliergroupID.Value), BL_Common.Common.Enum_SituationID.None);
            ViewState["ImageButtonClicked"] = false;
            hdfSuppliergroupID.Value = My_DataRow["ID"].ToString();
            txtSuppliergroupcode.Text = My_DataRow["Code"].ToString();
            txtSuppliergroup.Text = My_DataRow["Description"].ToString();
            if (hdfSuppliergroupID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCategoryCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSuppliergroupcode);
            }
        }

        protected void txtSupplierAccountGroupCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MSupplierGroupAccountDefination, txtSupplierAccountGroupCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSupplierAccountGroupCode.ID, out My_DataRow, 0, txtSupplierAccountGroupCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);

            ViewState["ImageButtonClicked"] = false;
            hdfSupplierGroupAccountID.Value = My_DataRow["ID"].ToString();
            txtSupplierAccountGroupCode.Text = My_DataRow["Code"].ToString();
            txtSupplierAccountGroupDescription.Text = My_DataRow["Description"].ToString();
            hdfNumberingSystemID.Value = My_DataRow["NumberingsystemID"].ToString();
            if (hdfSupplierGroupAccountID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtLegacyCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierAccountGroupCode);
            }
            if (hdfNumberingSystemID.Value != "")
            {
                if (Convert.ToInt32(hdfNumberingSystemID.Value) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))
                {
                    rqfvCode.Enabled = true;
                    ViewState["AutomaticNumberingSystem"] = false;
                }
                else
                {
                    rqfvCode.Enabled = false;
                    ViewState["AutomaticNumberingSystem"] = true;
                }
            }
        }

        protected void txtSupplierCategoryCode_TextChanged(object sender, EventArgs e)
        {
            try
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplierCategory, txtSupplierCategoryCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSupplierCategoryCode.ID, out My_DataRow, txtSupplierCategoryCode.Text.Trim(), 0, BL_Common.Common.Enum_SituationID.None);

                hdfSupplierCategoryID.Value = My_DataRow["ID"].ToString();
                txtSupplierCategoryCode.Text = My_DataRow["Code"].ToString();
                txtSupplierCategory.Text = My_DataRow["Description"].ToString();
                if (My_DataRow["ID"].ToString() == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCategoryCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTradingPartnerCustomer);
                }
                ViewState["ImageButtonClicked"] = false;
            }
            catch
            {
                hdfSupplierCategoryID.Value = "";
                txtSupplierCategoryCode.Text = "";
                txtSupplierCategory.Text = "";
            }
        }

        protected void txtCode_TextChanged(object sender, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["ImageButtonClicked"]) == true)
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCode.ID, out My_DataRow);
                ViewState["ImageButtonClicked"] = false;
                if (My_DataRow["Code"].ToString() != "")
                {
                    txtCode.Text = My_DataRow["Code"].ToString();
                    txtDescription.Text = My_DataRow["Description"].ToString();
                    ViewState["Search_From_TextChange"] = true;
                    btnSearch_Click(sender, e);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
        }

        protected void txtCompanycode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanycode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCompanycode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfCompanyID.Value = My_DataRow["ID"].ToString();
            txtCompanycode.Text = My_DataRow["Code"].ToString();
            txtCompany.Text = My_DataRow["Description"].ToString();
            if (My_DataRow["Description"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbLanguage);
            }
        }

        #endregion Search Component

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
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForConfirmationMessage:
                    {
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Save"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSave.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                txtCode.Text = ViewState["Code"].ToString();
                                ViewState["Search_From_TextChange"] = true;
                                btnSearch_Click(sender, e);
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + ViewState["Code"];
                            }
                            else
                            {
                                Clear_Page_Control();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + ViewState["Code"];
                            }
                            ViewState["Code"] = "";
                            ViewState["ConfirmationPostBack_Save"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);

                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            if (varSearchComponent.Length > 1)
                            {
                                switch (Convert.ToInt16(varSearchComponent[1]))
                                {
                                    //case (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter:
                                    //    {
                                    //        if (varSearchComponent[2].ToString() == txtCostCenterCode.ID.ToString())
                                    //        {
                                    //            varControlArrayList.Add(hdfCostCenterID);
                                    //            varControlArrayList.Add(txtCostCenterCode);
                                    //            varControlArrayList.Add(txtCostCenter);

                                    //            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                    //            if (hdfCostCenterID.Value == "")
                                    //            {
                                    //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCostCenterCode);
                                    //            }
                                    //            else
                                    //            {
                                    //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbLanguage);
                                    //            }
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

                                    //            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                    //            if (hdfAssetLocationID.Value == "")
                                    //            {
                                    //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetLocationCode);
                                    //            }
                                    //            else
                                    //            {
                                    //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbLanguage);
                                    //            }
                                    //        }
                                    //    }
                                    //    break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier:
                                        {
                                            if (varSearchComponent[2].ToString() == txtCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfCodeID);
                                                varControlArrayList.Add(txtCode);
                                                varControlArrayList.Add(txtDescription);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if ((txtCode.Text != ""))
                                                {
                                                    ViewState["Search_From_TextChange"] = true;
                                                    btnSearch_Click(sender, e);
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                                                }
                                            }
                                            if (varSearchComponent[2].ToString() == txtParentsupplierCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfParentsupplierID);
                                                varControlArrayList.Add(txtParentsupplierCode);
                                                varControlArrayList.Add(txtParentsupplierDescription);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.One);
                                                if (hdfParentsupplierID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSuppliergroupcode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParentsupplierCode);
                                                }
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MSupplierGroupAccountDefination:
                                        {
                                            if (varSearchComponent[2].ToString() == txtSupplierAccountGroupCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfSupplierGroupAccountID);
                                                varControlArrayList.Add(txtSupplierAccountGroupCode);
                                                varControlArrayList.Add(txtSupplierAccountGroupDescription);
                                                varControlArrayList.Add(hdfNumberingSystemID);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);


                                                if (hdfSupplierGroupAccountID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtLegacyCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierAccountGroupCode);
                                                }

                                                if (hdfNumberingSystemID.Value != "")
                                                {
                                                    if (Convert.ToInt32(hdfNumberingSystemID.Value) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))
                                                    {
                                                        rqfvCode.Enabled = true;
                                                        ViewState["AutomaticNumberingSystem"] = false;
                                                    }
                                                    else
                                                    {
                                                        rqfvCode.Enabled = false;
                                                        ViewState["AutomaticNumberingSystem"] = true;
                                                    }
                                                }
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplierGroup:
                                        {
                                            if (varSearchComponent[2].ToString() == txtSuppliergroupcode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfSuppliergroupID);
                                                varControlArrayList.Add(txtSuppliergroupcode);
                                                varControlArrayList.Add(txtSuppliergroup);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (hdfSuppliergroupID.Value != "")
                                                {
                                                    ViewState["Search_From_TextChange"] = true;
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCategoryCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSuppliergroupcode);
                                                }
                                            }

                                        }
                                        break;


                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany:
                                        {
                                            if (varSearchComponent[2].ToString() == txtCompanycode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfCompanyID);
                                                varControlArrayList.Add(txtCompanycode);
                                                varControlArrayList.Add(txtCompany);

                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                // BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                if (hdfCompanyID.Value != "")
                                                {
                                                    ViewState["Search_From_TextChange"] = true;
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbLanguage);
                                                }
                                            }

                                        }
                                        break;


                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer:
                                        {
                                            if (varSearchComponent[2].ToString() == txtTradingPartnerCustomer.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfTradingPartnerCustomerID);
                                                varControlArrayList.Add(txtTradingPartnerCustomer);
                                                varControlArrayList.Add(txtTradingPartnerCustomerDescription);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (hdfTradingPartnerCustomerID.Value != "")
                                                {
                                                    ViewState["Search_From_TextChange"] = true;
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkIsgroupsupplier);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTradingPartnerCustomer);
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
                                                if (hdfSupplierCategoryID.Value == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCategoryCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTradingPartnerCustomer);
                                                }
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
        }
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void ISOCertified()
        {
            if (chkIsISOCertified.Checked == true)
            {
                lblCertificationNo.Font.Bold = true;
                txtCertificationNo.Enabled = true;
                rqfvCertificationNo.Enabled = true;
            }
            else
            {
                rqfvCertificationNo.Enabled = false;
                lblCertificationNo.Enabled = false;
                txtCertificationNo.Enabled = false;
                lblCertificationNo.Font.Bold = false;
                txtCertificationNo.Text = "";
            }

        }
        protected void chkIsISOCertified_CheckedChanged(object sender, EventArgs e)
        {
            ISOCertified();
            if (chkIsISOCertified.Checked == true)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCertificationNo);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkIsISOCertified);
            }
        }

        protected void lnkbtnSupplierRegistrationForm_Click(object sender, EventArgs e)
        {
            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();
            myReportDocument.Load(Server.MapPath(@"~/Reports1/rpt_MM_SupplierRegistration_Form.rpt"));
            if (objWS_Report.MM_MSupplierRegistration_Form(Session, this, myReportDocument, Convert.ToInt32(ViewState["SupplierID"]), 0) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                return;
            }
        }

        protected void lnkbtnApprovedSupplierList_Click(object sender, EventArgs e)
        {
            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();
            myReportDocument.Load(Server.MapPath(@"~/Reports1/rpt_MM_SupplierApproved_List.rpt"));
            if (objWS_Report.MM_Approved_Supplier_List(Session, this, myReportDocument, 0, 1) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                return;
            }
        }
    }
}