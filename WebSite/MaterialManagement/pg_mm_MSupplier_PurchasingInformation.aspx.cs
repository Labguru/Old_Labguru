using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Collections;
using Telerik.Web.UI;

namespace DentaSoft.MaterialManagement
{
    public partial class pg_mm_MSupplier_PurchasingInformation : System.Web.UI.Page
    {
        //*** Replace MM_MSupplier_Purchasing_Info  With the your table name
        //*** Replace WS_MaterialManagement With Your Module Name 
        //*** Add Form related Message In Table.
        #region Varibles_Declaration

        const byte pconstDataSet_Table_MSupplier_Purchasing_Info = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;

        int pvarDataSet_RowCounter;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                rqfvCode.ErrorMessage = (Session["MM_MSupplier_Purchasing_InfoScreen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvPurchasingOrganization.ErrorMessage = (Session["MM_MSupplier_Purchasing_InfoScreen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        //#region Set_Navigate_Button

        //protected void Set_Navigate_Button()
        //{
        //    try
        //    {
        //        BL_Common.Form_Common_Method.Set_Navigate_Button(((Session["MM_MSupplier_Purchasing_Info_DataSet"] as DataSet) == null ? null : (Session["MM_MSupplier_Purchasing_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_MSupplier_Purchasing_Info]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
        //    }
        //    catch (Exception ex)
        //    {

        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
        //        throw ex;
        //    }
        //}

        //#endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["MM_MSupplier_Purchasing_InfoScreen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["MM_MSupplier_Purchasing_InfoScreen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);
                //Set_Navigate_Button();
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
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (DataSet)Session["MM_MSupplier_Purchasing_Info_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                txtCode.Text = (Sql_MyDataSet.Tables[pconstDataSet_Table_MSupplier_Purchasing_Info].Rows[pvarDataSet_RowCounter]["SupplierCode"]).ToString();
                txtDescription.Text = (Sql_MyDataSet.Tables[pconstDataSet_Table_MSupplier_Purchasing_Info].Rows[pvarDataSet_RowCounter]["Supplier"]).ToString();
                hdfSupplierID.Value = (Sql_MyDataSet.Tables[pconstDataSet_Table_MSupplier_Purchasing_Info].Rows[pvarDataSet_RowCounter]["SupplierID"]).ToString();
                txtPurchasingOrganizationCode.Text = (Sql_MyDataSet.Tables[pconstDataSet_Table_MSupplier_Purchasing_Info].Rows[pvarDataSet_RowCounter]["PurchasingOrganizationCode"]).ToString();
                txtPurchasingOrganizationDescription.Text = (Sql_MyDataSet.Tables[pconstDataSet_Table_MSupplier_Purchasing_Info].Rows[pvarDataSet_RowCounter]["PurchasingOrganization"]).ToString();
                hdfPurchasingOrganizationID.Value = (Sql_MyDataSet.Tables[pconstDataSet_Table_MSupplier_Purchasing_Info].Rows[pvarDataSet_RowCounter]["PurchasingOrganizationID"]).ToString();
                txtReminder1.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Sql_MyDataSet.Tables[pconstDataSet_Table_MSupplier_Purchasing_Info].Rows[pvarDataSet_RowCounter]["Reminder1"]).ToString());
                txtReminder2.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Sql_MyDataSet.Tables[pconstDataSet_Table_MSupplier_Purchasing_Info].Rows[pvarDataSet_RowCounter]["Reminder2"]).ToString());
                txtReminder3.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Sql_MyDataSet.Tables[pconstDataSet_Table_MSupplier_Purchasing_Info].Rows[pvarDataSet_RowCounter]["Reminder3"]).ToString());
                cmbOrderCurrency.SelectedValue = (Sql_MyDataSet.Tables[pconstDataSet_Table_MSupplier_Purchasing_Info].Rows[pvarDataSet_RowCounter]["CurrencyID"]).ToString();
                txtPayTermCode.Text = (Sql_MyDataSet.Tables[pconstDataSet_Table_MSupplier_Purchasing_Info].Rows[pvarDataSet_RowCounter]["ParentPayTermCode"]).ToString();
                txtPayTermDescription.Text = (Sql_MyDataSet.Tables[pconstDataSet_Table_MSupplier_Purchasing_Info].Rows[pvarDataSet_RowCounter]["ParentPayTerm"]).ToString();
                hdfPayTermID.Value = (Sql_MyDataSet.Tables[pconstDataSet_Table_MSupplier_Purchasing_Info].Rows[pvarDataSet_RowCounter]["ParentPayTermID"]).ToString();
                cmbIncoterms.SelectedValue = (Sql_MyDataSet.Tables[pconstDataSet_Table_MSupplier_Purchasing_Info].Rows[pvarDataSet_RowCounter]["IncotermsID"]).ToString();
                txtMinimumOrderValue.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Sql_MyDataSet.Tables[pconstDataSet_Table_MSupplier_Purchasing_Info].Rows[pvarDataSet_RowCounter]["MinimumOrderValue"]).ToString());
                chkGRBasedInvoiceVerification.Checked = (bool)Sql_MyDataSet.Tables[pconstDataSet_Table_MSupplier_Purchasing_Info].Rows[pvarDataSet_RowCounter]["GRBasedInvoiceVerification"];
                chkAcknowledgementRequired.Checked = (bool)Sql_MyDataSet.Tables[pconstDataSet_Table_MSupplier_Purchasing_Info].Rows[pvarDataSet_RowCounter]["AcknowledgementRequired"];
                txtShippingConditionDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MSupplier_Purchasing_Info].Rows[pvarDataSet_RowCounter]["ShippingConditions"].ToString();
                txtPlannedDeliveryTime.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Sql_MyDataSet.Tables[pconstDataSet_Table_MSupplier_Purchasing_Info].Rows[pvarDataSet_RowCounter]["PlannedDeliveryTimeDays"]).ToString());
                txtGroupTCDCode.Text = (Sql_MyDataSet.Tables[pconstDataSet_Table_MSupplier_Purchasing_Info].Rows[pvarDataSet_RowCounter]["GroupTCDCode"]).ToString();
                txtGroupTCDDescription.Text = (Sql_MyDataSet.Tables[pconstDataSet_Table_MSupplier_Purchasing_Info].Rows[pvarDataSet_RowCounter]["GroupTCD"]).ToString();
                hdfGroupTCDID.Value = (Sql_MyDataSet.Tables[pconstDataSet_Table_MSupplier_Purchasing_Info].Rows[pvarDataSet_RowCounter]["GroupTCDID"]).ToString();
                txtPriceListCode.Text = (Sql_MyDataSet.Tables[pconstDataSet_Table_MSupplier_Purchasing_Info].Rows[pvarDataSet_RowCounter]["ParentPriceListCode"]).ToString();
                txtPriceListDescription.Text = (Sql_MyDataSet.Tables[pconstDataSet_Table_MSupplier_Purchasing_Info].Rows[pvarDataSet_RowCounter]["ParentPriceList"]).ToString();
                hdfPriceListID.Value = (Sql_MyDataSet.Tables[pconstDataSet_Table_MSupplier_Purchasing_Info].Rows[pvarDataSet_RowCounter]["ParentPriceListID"]).ToString();
                //*** Screen wise changes

                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MSupplier_Purchasing_Info].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MSupplier_Purchasing_Info].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MSupplier_Purchasing_Info].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MSupplier_Purchasing_Info].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());

                //txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                //lblRecord.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MSupplier_Purchasing_Info].Rows.Count.ToString();

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);


            }
            catch (Exception Ex)
            {


                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw Ex;

            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
           // WS_DentaSoft.WS_Account objWS_Account;
           // WS_DentaSoft.WS_SalesDistribution objWS_SalesDistribution;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


            if ((Convert.ToDecimal(txtReminder1.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReminder1.Text)) == 0)
                 && (Convert.ToDecimal(txtReminder2.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReminder2.Text)) == 0)
                 && (Convert.ToDecimal(txtReminder3.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReminder3.Text)) == 0)
                 && cmbOrderCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType
                 && cmbIncoterms.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType
                 && txtPayTermCode.Text == ""
                 && chkAcknowledgementRequired.Checked == false
                 && chkGRBasedInvoiceVerification.Checked == false
                 && (Convert.ToDecimal(txtMinimumOrderValue.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtMinimumOrderValue.Text)) == 0)
                 && (Convert.ToInt32(txtPlannedDeliveryTime.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtPlannedDeliveryTime.Text)) == 0)
                 && txtGroupTCDCode.Text == ""
                 && txtPriceListCode.Text == ""
                )
            {
                ajxmngr.Alert((Session["MM_MSupplier_Purchasing_InfoScreen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReminder1);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }

            if (((Convert.ToDecimal(txtReminder1.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReminder1.Text)) == 0)
                && ((Convert.ToDecimal(txtReminder2.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReminder2.Text)) != 0)
                || (Convert.ToDecimal(txtReminder3.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReminder3.Text)) != 0)))
                || ((Convert.ToDecimal(txtReminder2.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReminder2.Text)) == 0)
                && (Convert.ToDecimal(txtReminder3.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReminder3.Text)) != 0)))
            {
                ajxmngr.Alert((Session["MM_MSupplier_Purchasing_InfoScreen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReminder1);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }

            if (Convert.ToDecimal(txtReminder2.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReminder2.Text)) != 0)
            {
                if ((Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReminder1.Text)) <= Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReminder2.Text)))
                    || ((Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReminder2.Text)) <= Convert.ToDecimal(txtReminder3.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReminder3.Text))) && (Convert.ToDecimal(txtReminder2.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReminder2.Text)) != 0 || Convert.ToDecimal(txtReminder3.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReminder3.Text)) != 0))
                    || (Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReminder1.Text)) <= Convert.ToDecimal(txtReminder3.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReminder3.Text))))
                {
                    ajxmngr.Alert((Session["MM_MSupplier_Purchasing_InfoScreen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReminder1);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }

            //if (objWS_MaterialManagement.Check_MM_MSupplier_Deactivated(Convert.ToInt32(BL_Common.Login_Information.LoginCompanyID), Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value)) == true)
            //{
            //    ajxmngr.Alert((Session["MM_MSupplier_Purchasing_InfoScreen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //}

            //if (objWS_MaterialManagement.Check_MM_MPurchasingorganization_deactivate(Convert.ToInt32(hdfPurchasingOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingOrganizationID.Value)) == true)
            //{
            //    ajxmngr.Alert((Session["MM_MSupplier_Purchasing_InfoScreen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasingOrganizationCode);
            //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //}
            //objWS_Account = new WS_DentaSoft.WS_Account();
            //if (hdfPayTermID.Value != "")
            //{
            //    if (objWS_Account.Check_Acc_mpayterm_Deactivatee(Convert.ToInt32(hdfPayTermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPayTermID.Value), 0) == true)
            //    {
            //        ajxmngr.Alert((Session["MM_MSupplier_Purchasing_InfoScreen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTermCode);
            //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //    }
            //}
            //if (objWS_Account.Check_FI_acc_mgrouptcd_Deactivate(Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value)) == true)
            //{
            //    ajxmngr.Alert((Session["MM_MSupplier_Purchasing_InfoScreen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCDCode);
            //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //}
            //objWS_SalesDistribution = new WS_DentaSoft.WS_SalesDistribution();
            //if (objWS_SalesDistribution.Check_SD_mpricelist_parent_Deactivatee(Convert.ToInt32(hdfPriceListID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPriceListID.Value), 0) == true)
            //{
            //    ajxmngr.Alert((Session["MM_MSupplier_Purchasing_InfoScreen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPriceListCode);
            //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //}


             int varReturnValue = 0;
                    varReturnValue = objWS_MaterialManagement.MM_MSupplier_Purchasing_Info_SavingValidations(Convert.ToInt32(hdfPurchasingOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingOrganizationID.Value),Convert.ToInt32(hdfPayTermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPayTermID.Value), 0,Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value), Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value),Convert.ToInt32(objLogin_Information.LoginCompanyID),Convert.ToInt32(hdfPriceListID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPriceListID.Value),0);

                    switch (varReturnValue)
                    {
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight:
                            {
                                ajxmngr.Alert((Session["MM_MSupplier_Purchasing_InfoScreen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine:
                            {
                                ajxmngr.Alert((Session["MM_MSupplier_Purchasing_InfoScreen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasingOrganizationCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten:
                            {
                                ajxmngr.Alert((Session["MM_MSupplier_Purchasing_InfoScreen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTermCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven:
                            {
                                ajxmngr.Alert((Session["MM_MSupplier_Purchasing_InfoScreen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr,txtGroupTCDCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve:
                            {
                                ajxmngr.Alert((Session["MM_MSupplier_Purchasing_InfoScreen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPriceListCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }

                    }

            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }


        #endregion

        #region Update_Into_DataSet

        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (DataSet)Session["MM_MSupplier_Purchasing_Info_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                Sql_MyDataSet.Tables[pconstDataSet_Table_MSupplier_Purchasing_Info].Rows[pvarDataSet_RowCounter]["SupplierCode"] = txtCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MSupplier_Purchasing_Info].Rows[pvarDataSet_RowCounter]["Supplier"] = txtDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MSupplier_Purchasing_Info].Rows[pvarDataSet_RowCounter]["SupplierID"] = hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MSupplier_Purchasing_Info].Rows[pvarDataSet_RowCounter]["PurchasingOrganizationCode"] = txtPurchasingOrganizationCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MSupplier_Purchasing_Info].Rows[pvarDataSet_RowCounter]["PurchasingOrganization"] = txtPurchasingOrganizationDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MSupplier_Purchasing_Info].Rows[pvarDataSet_RowCounter]["PurchasingOrganizationID"] = hdfPurchasingOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingOrganizationID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MSupplier_Purchasing_Info].Rows[pvarDataSet_RowCounter]["CurrencyID"] = cmbOrderCurrency.SelectedValue.Equals("") ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbOrderCurrency.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MSupplier_Purchasing_Info].Rows[pvarDataSet_RowCounter]["Reminder1"] = (txtReminder1.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReminder1.Text.Trim()));
                Sql_MyDataSet.Tables[pconstDataSet_Table_MSupplier_Purchasing_Info].Rows[pvarDataSet_RowCounter]["Reminder2"] = (txtReminder2.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReminder2.Text.Trim()));
                Sql_MyDataSet.Tables[pconstDataSet_Table_MSupplier_Purchasing_Info].Rows[pvarDataSet_RowCounter]["Reminder3"] = (txtReminder3.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReminder3.Text.Trim()));
                Sql_MyDataSet.Tables[pconstDataSet_Table_MSupplier_Purchasing_Info].Rows[pvarDataSet_RowCounter]["ParentPayTermCode"] = txtPayTermCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MSupplier_Purchasing_Info].Rows[pvarDataSet_RowCounter]["ParentPayTerm"] = txtPayTermDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MSupplier_Purchasing_Info].Rows[pvarDataSet_RowCounter]["ParentPayTermID"] = hdfPayTermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPayTermID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MSupplier_Purchasing_Info].Rows[pvarDataSet_RowCounter]["IncotermsID"] = cmbIncoterms.SelectedValue.Equals("") ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbIncoterms.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MSupplier_Purchasing_Info].Rows[pvarDataSet_RowCounter]["MinimumOrderValue"] = (txtMinimumOrderValue.Text.Trim()).Equals("") ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtMinimumOrderValue.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_MSupplier_Purchasing_Info].Rows[pvarDataSet_RowCounter]["GRBasedInvoiceVerification"] = chkGRBasedInvoiceVerification.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MSupplier_Purchasing_Info].Rows[pvarDataSet_RowCounter]["AcknowledgementRequired"] = chkAcknowledgementRequired.Checked;
                //Sql_MyDataSet.Tables[pconstDataSet_Table_MSupplier_Purchasing_Info].Rows[pvarDataSet_RowCounter]["NoteCode"] = txtShippingConditionCode.Text.Trim().Equals("") ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtShippingConditionCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MSupplier_Purchasing_Info].Rows[pvarDataSet_RowCounter]["ShippingConditions"] = txtShippingConditionDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MSupplier_Purchasing_Info].Rows[pvarDataSet_RowCounter]["PlannedDeliveryTimeDays"] = txtPlannedDeliveryTime.Text.Trim().Equals("") ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtPlannedDeliveryTime.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_MSupplier_Purchasing_Info].Rows[pvarDataSet_RowCounter]["GroupTCDCode"] = txtGroupTCDCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MSupplier_Purchasing_Info].Rows[pvarDataSet_RowCounter]["GroupTCD"] = txtGroupTCDDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MSupplier_Purchasing_Info].Rows[pvarDataSet_RowCounter]["GroupTCDID"] = hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MSupplier_Purchasing_Info].Rows[pvarDataSet_RowCounter]["ParentPriceListCode"] = txtPriceListCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MSupplier_Purchasing_Info].Rows[pvarDataSet_RowCounter]["ParentPriceList"] = txtPriceListDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MSupplier_Purchasing_Info].Rows[pvarDataSet_RowCounter]["ParentPriceListID"] = hdfPriceListID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPriceListID.Value;
                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["MM_MSupplier_Purchasing_Info_DataSet"] = Sql_MyDataSet;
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_MSupplier_Purchasing_Info].Rows[pvarDataSet_RowCounter].Delete();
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

        private void Clear_Page_Control(bool isCancel)
        {

            try
            {
                //*** Screen wise changes
                if (isCancel)
                {
                    txtCode.Text = "";
                    txtDescription.Text = "";
                    hdfSupplierID.Value = "";
                    txtPurchasingOrganizationCode.Text = "";
                    txtPurchasingOrganizationDescription.Text = "";
                    hdfPurchasingOrganizationID.Value = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasingOrganizationCode);
                }
                cmbOrderCurrency.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtPayTermCode.Text = "";
                txtPayTermDescription.Text = "";
                hdfPayTermID.Value = "";
                cmbIncoterms.SelectedValue = "";
                txtMinimumOrderValue.Text = "";
                txtReminder1.Text = "";
                txtReminder2.Text = "";
                txtReminder3.Text = "";
                chkGRBasedInvoiceVerification.Checked = false;
                chkAcknowledgementRequired.Checked = false;
                txtShippingConditionDescription.Text = "";
                txtPlannedDeliveryTime.Text = "";
                txtGroupTCDCode.Text = "";
                txtGroupTCDDescription.Text = "";
                hdfGroupTCDID.Value = "";
                txtPriceListCode.Text = "";
                txtPriceListDescription.Text = "";
                hdfPriceListID.Value = "";
                //*** Screen wise changes

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";

                //lblRecord.Text = "";
                //txtRecord.Text = "";


                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                ViewState["SupplierID"] = 0;
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["MM_MSupplier_Purchasing_InfoDataAdapter"] = null;
                Session["MM_MSupplier_Purchasing_Info_DataSet"] = null;


                //*** Screen wise changes set focus on first control of page.

            }
            catch (Exception ex)
            {

                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Default_Values

        protected void Set_Default_Values()
        {
            ViewState["SupplierID"] = Convert.ToInt32(Request.QueryString["ModuleID"]);

            txtCode.Text = Request.QueryString["Code"].ToString();
            txtDescription.Text = Request.QueryString["Description"].ToString();
            hdfSupplierID.Value = ViewState["SupplierID"].ToString();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            cmbOrderCurrency.SelectedValue = Convert.ToByte(objLogin_Information.LocalCurrencyID).ToString();
        }

        #endregion

        #region Fill_Combo

        protected void Fill_Combo()
        {
            BL_Common.Form_Common_Method.Combo_Fill(Session,  cmbIncoterms, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_incoterms, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session,  cmbOrderCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, BL_Common.Common.Enum_ComboListType.Clt_Boundid);

            //BL_Common.Form_Common_Method.Combo_Fill(Session,  cmbOrganizationUnit, BL_Common.Common.Enum_SoftwareComponent.Logistic, BL_Common.Common.Enum_SoftwareSubComponent.LO_MOrganizationUnit, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
        }

        #endregion

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtCode, txtCode.ID, imgbtnCode.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchasingOrganization, txtPurchasingOrganizationCode, txtPurchasingOrganizationCode.ID, imgbtnPurchasingOrganization.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MPayTerm, txtPayTermCode, txtPayTermCode.ID + "," + (short)BL_Common.Common.Enum_SoftwareSubComponent_Functions.Master, imgbtnPayTermCode.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtGroupTCDCode, txtGroupTCDCode.ID, imgbtnGroupTCDCode.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList, txtPriceListCode, txtPriceListCode.ID + "," + (short)BL_Common.Common.Enum_SoftwareSubComponent_Functions.Master, imgbtnPriceListCode.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList, txtPriceListCode, txtPriceListCode.ID, imgbtnPriceListCode.ID, "", 0, "");
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            if (!Page.IsPostBack)
            {
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_MaterialManagement.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Purchasing_Info);
                    Session["MM_MSupplier_Purchasing_InfoScreen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Purchasing_Info, HyperLinkScreen_Help);
                    Fill_Combo();
                    //BL_Common.Form_Common_Method.InsertPageContolLableInMultiLanguage(frmMSupplierPurchasingInformation, 5054, 2, "A", "Metacube", "Common_i18N", 0);
                    Set_Validator_Error_Message();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Default_Values();
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    Set_Operation_Button();

                    //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmMSupplierPurchasingInformation);
                    
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasingOrganizationCode);
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_MaterialManagement = null;
                    objLogin_Information = null;
                }
            }
        }

        #region Operation Button Events

        protected void btnSave_Click(object sender, EventArgs e)
        {

            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            //string varSupplier_PaymentControlCode;

            if (Page.IsValid)
            {
                int varError_Number = 0;
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    try
                    {
                        //$$$ If Screen is in edit mode then update record
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {

                            DataSet Sql_MyDataSet = new DataSet();
                            Sql_MyDataSet = (DataSet)Session["MM_MSupplier_Purchasing_Info_DataSet"];

                            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                            //*** Screen wise changes for parameters
                            varError_Number = objWS_MaterialManagement.MM_MSupplier_Purchasing_Info_Update(Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), hdfPurchasingOrganizationID.Value == "" ? 0 : Convert.ToInt32(hdfPurchasingOrganizationID.Value), Convert.ToByte(cmbOrderCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbOrderCurrency.SelectedValue), hdfPayTermID.Value == "" ? 0 : Convert.ToInt32(hdfPayTermID.Value), Convert.ToByte(cmbIncoterms.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbIncoterms.SelectedValue), txtMinimumOrderValue.Text == "" ? 0 : Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtMinimumOrderValue.Text)), txtShippingConditionDescription.Text.Trim(), chkGRBasedInvoiceVerification.Checked,
                                              Convert.ToDecimal(txtReminder1.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReminder1.Text.Trim())),
                                               Convert.ToDecimal(txtReminder2.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReminder2.Text.Trim())),
                                               Convert.ToDecimal(txtReminder3.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReminder3.Text.Trim())),
                                               chkAcknowledgementRequired.Checked, Convert.ToInt16(txtPlannedDeliveryTime.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtPlannedDeliveryTime.Text)), hdfGroupTCDID.Value == "" ? 0 : Convert.ToInt32(hdfGroupTCDID.Value), Convert.ToInt32(hdfPriceListID.Value));

                            Sql_MyDataSet = null;

                            //$$$ If update into database is sucessful
                            if (varError_Number == 0)
                            {
                                //$$$ If insert into dataset is sucessful
                                if (Update_Into_DataSet() == true)
                                {
                                    Set_Control_Value_From_DataSet();
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                }
                                //$$$ If update into dataset is not sucessful
                                else
                                {
                                    Set_Operation_Button();
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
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
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                            }
                        }
                        //$$$ If Screen is in insert mode then insert record
                        else
                        {
                            //*** Screen wise changes for parameters
                            varError_Number = objWS_MaterialManagement.MM_MSupplier_Purchasing_Info_Insert(
                            Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), 
                            hdfPurchasingOrganizationID.Value == "" ? 0 : Convert.ToInt32(hdfPurchasingOrganizationID.Value), 
                            Convert.ToByte(cmbOrderCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbOrderCurrency.SelectedValue), 
                            hdfPayTermID.Value == "" ? 0 : Convert.ToInt32(hdfPayTermID.Value), 
                            Convert.ToByte(cmbIncoterms.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbIncoterms.SelectedValue), 
                            txtMinimumOrderValue.Text == "" ? 0 : Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtMinimumOrderValue.Text)), 
                            txtShippingConditionDescription.Text.Trim(), 
                            chkGRBasedInvoiceVerification.Checked,
                            Convert.ToDecimal(txtReminder1.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReminder1.Text.Trim())),
                            Convert.ToDecimal(txtReminder2.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReminder2.Text.Trim())),
                            Convert.ToDecimal(txtReminder3.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReminder3.Text.Trim())),
                            chkAcknowledgementRequired.Checked, 
                            Convert.ToInt16(txtPlannedDeliveryTime.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtPlannedDeliveryTime.Text)),
                            hdfGroupTCDID.Value == "" ? 0 : Convert.ToInt32(hdfGroupTCDID.Value), 
                            hdfPriceListID.Value == "" ? 0 : Convert.ToInt32(hdfPriceListID.Value));

                            //$$$ If insert into database is sucessful
                            if (varError_Number == 0)
                            {                                
                                Clear_Page_Control(true);
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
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
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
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
        }

        protected void Search_OnChange(int varSupplierID, int varPurchasingOrganizationID)
        {

            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            try
            {

                //*** Screen wise changes for parameter
                SearchResult = objWS_MaterialManagement.MM_MSupplier_Purchasing_Info_Search(varSupplierID, varPurchasingOrganizationID, out Sql_MyDataSet, out SQL_MyDataAdapter);

                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["MM_MSupplier_Purchasing_Info_DataSet"] = Sql_MyDataSet;
                    Session["MM_MSupplier_Purchasing_InfoDataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MSupplier_Purchasing_Info].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    Clear_Page_Control(false);
                    Set_Operation_Button();
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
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
                //objWS_MaterialManagement = new DentaSoft.WebRef_Admin.WS_MaterialManagement();
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                int varError_Number = 0;

                DataSet Sql_MyDataSet = new DataSet();

                try
                {
                    Sql_MyDataSet = (DataSet)Session["MM_MSupplier_Purchasing_Info_DataSet"];


                    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_MSupplier_Purchasing_Info].Rows.Count;

                    int varDeletedSupplierID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_MSupplier_Purchasing_Info].Rows[pvarDataSet_RowCounter]["SupplierID"];
                    int varPurchasingOrganizationID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_MSupplier_Purchasing_Info].Rows[pvarDataSet_RowCounter]["PurchasingOrganizationID"];
                    //int varDeletedReferenceID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_MSupplier_Purchasing_Info].Rows[pvarDataSet_RowCounter]["ReferenceID"]; 

                    //$$$ If delete from dataset is successful
                    if (Delete_From_DataSet(Sql_MyDataSet))
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_MaterialManagement.MM_MSupplier_Purchasing_Info_Delete(varDeletedSupplierID, varPurchasingOrganizationID);

                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            Session["MM_MSupplier_Purchasing_Info_DataSet"] = Sql_MyDataSet;

                            //$$$ If only one record was present and that was deleted suceessfully.
                            if ((varTotalCount == 1) && (pvarDataSet_RowCounter == BL_Common.Common.Const_On_First_Record))
                            {
                                Clear_Page_Control(false);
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
                                //Set_Navigate_Button();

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

                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                        }
                    }
                    //$$$ If delete from dataset is not successful
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                    }
                }
                catch
                {
                    Sql_MyDataSet.RejectChanges();
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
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
                Clear_Page_Control(true);
                Set_Operation_Button();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
            }
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            //$$$ If Screen in edit mode
            DataSet Sql_MyDataSet = new DataSet();

            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            {
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["MM_MSupplier_Purchasing_InfoDataAdapter"];

                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_MSupplier_Purchasing_Info].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["MM_MSupplier_Purchasing_Info_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_MSupplier_Purchasing_Info].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        }

                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();

                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control(false);
                        Set_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    }
                }       //$$$ If Screen in insert mode
                else
                {
                    Clear_Page_Control(false);
                    Set_Default_Values();
                    Set_Operation_Button();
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

        #endregion

        //#region Navigation Button Events

        //protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        //{

        //    try
        //    {
        //        ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);

        //        Set_Control_Value_From_DataSet();
        //        Set_Navigate_Button();

        //        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
        //    }
        //    catch
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnPrevious);
        //    }
        //}

        //protected void lnkbtnNext_Click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] + 1);
        //        Set_Control_Value_From_DataSet();
        //        Set_Navigate_Button();

        //        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
        //    }
        //    catch
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnNext);
        //    }
        //}

        //protected void lnkbtnGo_Click(object sender, EventArgs e)
        //{
        //    int varMoveToRecordCounter;
        //    DataSet Sql_MyDataSet = new DataSet();


        //    try
        //    {
        //        Sql_MyDataSet = (DataSet)Session["MM_MSupplier_Purchasing_Info_DataSet"];


        //        varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text) - 1;

        //        //$$$ If provided record count information valid.
        //        if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_MSupplier_Purchasing_Info].Rows.Count) && ((varMoveToRecordCounter) >= 0))
        //        {
        //            ViewState["DataSet_RowCounter"] = Convert.ToInt32(txtRecord.Text) - 1;
        //            Set_Control_Value_From_DataSet();
        //            Set_Navigate_Button();

        //            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveDesiredRecord]["Description"].ToString();
        //        }
        //        //$$$ If provided record count information is not valid.
        //        else
        //        {

        //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TotalCountExceed]["Description"].ToString());
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
        //        }
        //    }
        //    catch
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnGo);
        //    }
        //    finally
        //    {
        //        Sql_MyDataSet = null;

        //    }
        //}

        //#endregion

        //protected void imgbtnSearchCode_Click(object sender, ImageClickEventArgs e)
        //{
        //    string sSearchText = string.Empty;
        //    string windowsize = string.Empty;
        //    //if (this.ddlHospitals.SelectedValue != GeneralConstants.SELECT)
        //    //{
        //    //    sSearchText = this.ddlHospitals.SelectedSupplier.Text;
        //    ////}

        //    //windowsize = "width=632,height=386";
        //    //BL_Common.Common.PopUpWindow(this, txtCode.Text, "1", sSearchText, windowsize, "YES", "NO");
        //}

        #region Text_Changes

        protected void imgbtnCode_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCode_TextChanged(sender, e);
        }

        protected void txtCode_TextChanged(object sender, EventArgs e)
        {

            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, txtCode.Text.Trim(), false, true, 0, 0, 0, 0, BL_Common.Common.Enum_SituationID.None);

            ViewState["ImageButtonClicked"] = false;

            hdfSupplierID.Value = My_DataRow["ID"].ToString();
            txtCode.Text = My_DataRow["Code"].ToString();
            txtDescription.Text = My_DataRow["Description"].ToString();
            if (hdfPurchasingOrganizationID.Value != "" && hdfSupplierID.Value != "")
            {
                Search_OnChange(Convert.ToInt32(hdfSupplierID.Value), Convert.ToInt32(hdfPurchasingOrganizationID.Value));
            }
            else
            {

                if (hdfSupplierID.Value != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasingOrganizationCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }

            }

        }

        protected void imgbtnPayTermCode_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPayTermCode_TextChanged(sender, e);
        }

        protected void txtPayTermCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MPayTerm, txtPayTermCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPayTermCode.ID, out My_DataRow, 0, 0, txtPayTermCode.Text.Trim(),0,0,true, false, false, true, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two));
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MPayTerm, txtPayTermCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPayTermCode.ID, out My_DataRow);
               
            ViewState["ImageButtonClicked"] = false;
            hdfPayTermID.Value = My_DataRow["ID"].ToString();
            txtPayTermCode.Text = My_DataRow["Code"].ToString();
            txtPayTermDescription.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOrderCurrency);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTermCode);
            }
        }

        protected void imgbtnPurchasingOrganization_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPurchasingOrganizationCode_TextChanged(sender, e);
        }

        protected void txtPurchasingOrganizationCode_TextChanged(object sender, EventArgs e)
        {

            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchasingOrganization, txtPurchasingOrganizationCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPurchasingOrganizationCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, 0, 0, txtPurchasingOrganizationCode.Text.Trim(), false, true, 0, BL_Common.Common.Enum_SituationID.None);
            ViewState["ImageButtonClicked"] = false;
            hdfPurchasingOrganizationID.Value = My_DataRow["ID"].ToString();
            txtPurchasingOrganizationCode.Text = My_DataRow["Code"].ToString();
            txtPurchasingOrganizationDescription.Text = My_DataRow["Description"].ToString();
            if (hdfPurchasingOrganizationID.Value != "" && hdfSupplierID.Value != "")
            {
                Search_OnChange(Convert.ToInt32(hdfSupplierID.Value), Convert.ToInt32(hdfPurchasingOrganizationID.Value));
            }
            else
            {

                if (hdfPurchasingOrganizationID.Value != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReminder1);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasingOrganizationCode);
                }
            }
        }

        protected void imgbtnGroupTCDCode_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtGroupTCDCode_TextChanged(sender, e);
        }

        protected void txtGroupTCDCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
           // Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtGroupTCDCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGroupTCDCode.ID, out My_DataRow, 0, txtGroupTCDCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtGroupTCDCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGroupTCDCode.ID, out My_DataRow);
            
            ViewState["ImageButtonClicked"] = false;
            hdfGroupTCDID.Value = My_DataRow["ID"].ToString();
            txtGroupTCDCode.Text = My_DataRow["Code"].ToString();
            txtGroupTCDDescription.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPriceListCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCDCode);
            }
        }

        protected void imgbtnPriceListCode_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPriceListCode_TextChanged(sender, e);
        }

        protected void txtPriceListCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (cmbOrderCurrency.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                DataRow My_DataRow = null;

                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList, txtPriceListCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPriceListCode.ID, out My_DataRow, 0, 0, txtPriceListCode.Text.Trim(), objLogin_Information.NullDate, 0, 0, Convert.ToByte(cmbOrderCurrency.SelectedValue), Convert.ToByte(BL_Common.Common.Enum_Auto_sd_pricelist_type.Purchase), 0, false, true, BL_Common.Common.Enum_SituationID.Two);
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning,
                (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList_QuickSearch, txtPriceListCode.Text.ToString(), false,
                Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPriceListCode.ID, out My_DataRow,
                BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, txtPriceListCode.Text.ToString(), Convert.ToInt32(cmbOrderCurrency.SelectedValue), objLogin_Information.NullDate, 0, 0, BL_Common.Common.Enum_Auto_PP_PriceListType.Purchase);
                ViewState["ImageButtonClicked"] = false;

                hdfPriceListID.Value = My_DataRow["ParentPriceListID"].ToString();
                txtPriceListCode.Text = My_DataRow["Code"].ToString();
                txtPriceListDescription.Text = My_DataRow["Description"].ToString();

                if (My_DataRow["ID"].ToString() != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPlannedDeliveryTime);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPriceListCode);
                }
            }
            else
            {
                ajxmngr.Alert((Session["MM_MSupplier_Purchasing_InfoScreen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOrderCurrency);

            }

        }

        #endregion

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            
            switch (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                    {
                        BL_Common.Form_Common_Method.Open_Global_Page(Session,ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Purchasing_Info);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                       
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);

                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfSupplierID);
                                            varControlArrayList.Add(txtCode);
                                            varControlArrayList.Add(txtDescription);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfPurchasingOrganizationID.Value != "" && hdfSupplierID.Value != "")
                                            {
                                                Search_OnChange(Convert.ToInt32(hdfSupplierID.Value), Convert.ToInt32(hdfPurchasingOrganizationID.Value));
                                            }
                                            else
                                            {
                                                if (hdfSupplierID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasingOrganizationCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                                                }
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchasingOrganization:
                                    {
                                        if (varSearchComponent[2].ToString() == txtPurchasingOrganizationCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfPurchasingOrganizationID);
                                            varControlArrayList.Add(txtPurchasingOrganizationCode);
                                            varControlArrayList.Add(txtPurchasingOrganizationDescription);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                            if (hdfPurchasingOrganizationID.Value != "" && hdfSupplierID.Value != "")
                                            {
                                                Search_OnChange(Convert.ToInt32(hdfSupplierID.Value), Convert.ToInt32(hdfPurchasingOrganizationID.Value));
                                            }
                                            else
                                            {
                                                if (hdfPurchasingOrganizationID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTermCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasingOrganizationCode);
                                                }
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MPayTerm:
                                    {
                                        if (varSearchComponent[2].ToString() == txtPayTermCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfPayTermID);
                                            varControlArrayList.Add(txtPayTermCode);
                                            varControlArrayList.Add(txtPayTermDescription);
                                            //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                               
                                            if (hdfPayTermID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOrderCurrency);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTermCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD:
                                    {
                                        if (varSearchComponent[2].ToString() == txtGroupTCDCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfGroupTCDID);
                                            varControlArrayList.Add(txtGroupTCDCode);
                                            varControlArrayList.Add(txtGroupTCDDescription);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                               

                                            if (hdfGroupTCDID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPriceListCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCDCode);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList_QuickSearch:
                                    {
                                        if (varSearchComponent[2].ToString() == txtPriceListCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfPriceListID);
                                            varControlArrayList.Add(txtPriceListCode);
                                            varControlArrayList.Add(txtPriceListDescription);
                                            //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfPriceListID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPlannedDeliveryTime);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPriceListCode);
                                            }
                                        }
                                    }
                                    break;
                            }
                        }
                        Session[BL_Common.Common.Const_Search_Component_Session] = null;
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
            }

        }
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        protected void cmbOrderCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {
            hdfPriceListID.Value = "";
            txtPriceListCode.Text = "";
            txtPriceListDescription.Text = "";
        }
    }
}
