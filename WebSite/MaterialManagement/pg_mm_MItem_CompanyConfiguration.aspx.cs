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

namespace DentaSoft.MaterialManagement
{
    public partial class pg_mm_MItem_CompanyConfiguration : System.Web.UI.Page
    {

        #region Varibles_Declaration

        const byte pconstDataSet_Table_Item_CompanyConfiguration = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;

        int pvarDataSet_RowCounter;
        bool pvarScreenInEditMode;
        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["MM_MItem_CompanyConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["MM_MItem_CompanyConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (DataSet)Session["MM_MItem_CompanyConfiguration_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                //ViewState["ItemID"] 
                hdfItemID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_Item_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["ItemID"].ToString();
                txtItemCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Item_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["ItemCode"].ToString();
                txtItemDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Item_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["Item"].ToString();
                hdfReferenceItemTypeID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_Item_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["ReferenceItemTypeID"].ToString();
                txtCost.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,Sql_MyDataSet.Tables[pconstDataSet_Table_Item_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["CompanyItemCost"].ToString());

                if (Convert.ToInt32(hdfReferenceItemTypeID.Value) == Convert.ToInt32(BL_Common.Common.Enum_Auto_itemtype.Service) ||
                             Convert.ToInt32(hdfReferenceItemTypeID.Value) == Convert.ToInt32(BL_Common.Common.Enum_Auto_itemtype.Production_Resource_Tools))
                {
                    chkAllowNegativeStock.Enabled = false;
                }
                else
                {
                    chkAllowNegativeStock.Enabled = true;
                }

                hdfCompanyID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_Item_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["CompanyID"].ToString();
                txtCompanyCode_.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Item_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["CompanyCode"].ToString();
                txtCompany.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Item_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["Company"].ToString();
                txtCompanyStdCost.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Item_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["StandardCost"].ToString();
                cmbLotSeriesControl.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_Item_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["LotSerialControlID"].ToString();
                SetControls();
                cmbLotNumberingSystem.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_Item_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["LotNumberingSystemID"].ToString();
                cmbSerialNumberingSystem.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_Item_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["SerialNumberingSystemID"].ToString();

                chkDeactivate.Checked = Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_Item_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["Deactivate"]);
                hdfPurchasingValueKeyID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_Item_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["PurchasingValueKeyID"].ToString();
                txtPurchasingValueKeyCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Item_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["PurchasingValueKeyCode"].ToString();
                txtPurchasingValueKeyDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Item_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["PurchasingValueKey"].ToString();
                txtReminder1.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,Sql_MyDataSet.Tables[pconstDataSet_Table_Item_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["Reminder1"].ToString());
                txtReminder2.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,Sql_MyDataSet.Tables[pconstDataSet_Table_Item_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["Reminder2"].ToString());
                txtReminder3.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,Sql_MyDataSet.Tables[pconstDataSet_Table_Item_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["Reminder3"].ToString());
                txtUnderDeliveryTolerance.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,Sql_MyDataSet.Tables[pconstDataSet_Table_Item_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["UnderDeliveryTolerance"].ToString());
                txtOverDeliveryTolerance.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,Sql_MyDataSet.Tables[pconstDataSet_Table_Item_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["OverDeliveryTolerance"].ToString());
                txtMinimumDeliveryQuantityPercentage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,Sql_MyDataSet.Tables[pconstDataSet_Table_Item_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["MinDeliveryQuantityPercentage"].ToString());
                txtStandardizingValueForDeliveryTimeVariance.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,Sql_MyDataSet.Tables[pconstDataSet_Table_Item_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["StandardDeliveryTimeVariance"].ToString());
                //txtItemCode.ReadOnly = true;
                //imgbtnItemCode.Enabled = false;
                hdfAuthorizationGroupID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_Item_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["AuthorizationGroupID"].ToString();
                txtAuthorizationGroupCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Item_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["AuthorizationGroupCode"].ToString();
                txtAuthorizationGroupdescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Item_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["AuthorizationGroup"].ToString();

                hdfPurchaseUOMID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_Item_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["PurchaseUOMID"].ToString();
                txtPurchaseUOMCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Item_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["PurchaseUOMCode"].ToString();
                txtPurchaseUOM.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Item_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["PurchaseUOM"].ToString();

                chkAllowNegativeStock.Checked = Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_Item_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["AllowNegativeStock"]);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAuthorizationGroupCode);
                //*** Screen wise changes
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
            }
            finally
            {
                Sql_MyDataSet = null;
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
                Sql_MyDataSet = (DataSet)Session["MM_MItem_CompanyConfiguration_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes

                Sql_MyDataSet.Tables[pconstDataSet_Table_Item_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["ItemID"] = hdfItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Item_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["ItemCode"] = txtItemCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_Item_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["Item"] = txtItemDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_Item_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["CompanyID"] = hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Item_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["CompanyCode"] = txtCompanyCode_.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_Item_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["Company"] = txtCompany.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_Item_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["LotNumberingSystemID"] = cmbLotNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbLotNumberingSystem.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Item_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["SerialNumberingSystemID"] = cmbSerialNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSerialNumberingSystem.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Item_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["StandardCost"] = txtCompanyStdCost.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtCompanyStdCost.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_Item_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["Deactivate"] = chkDeactivate.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Item_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["PurchasingValueKeyID"] = hdfPurchasingValueKeyID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Item_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["PurchasingValueKeyCode"] = txtPurchasingValueKeyCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_Item_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["PurchasingValueKey"] = txtPurchasingValueKeyDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_Item_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["Reminder1"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,txtReminder1.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_Item_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["Reminder2"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,txtReminder2.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_Item_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["Reminder3"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,txtReminder3.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_Item_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["UnderDeliveryTolerance"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtUnderDeliveryTolerance.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_Item_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["OverDeliveryTolerance"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtOverDeliveryTolerance.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_Item_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["MinDeliveryQuantityPercentage"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,txtMinimumDeliveryQuantityPercentage.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_Item_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["StandardDeliveryTimeVariance"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,txtStandardizingValueForDeliveryTimeVariance.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_Item_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["AuthorizationGroupID"] = hdfAuthorizationGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAuthorizationGroupID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Item_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["AuthorizationGroupCode"] = txtAuthorizationGroupCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_Item_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["AuthorizationGroup"] = txtAuthorizationGroupdescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_Item_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["PurchaseUOMID"] = hdfPurchaseUOMID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchaseUOMID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Item_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["PurchaseUOMCode"] = txtPurchaseUOMCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_Item_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["PurchaseUOM"] = txtPurchaseUOM.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_Item_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["AllowNegativeStock"] = chkAllowNegativeStock.Checked;
                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["MM_MItem_CompanyConfiguration_DataSet"] = Sql_MyDataSet;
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_Item_CompanyConfiguration].Rows[pvarDataSet_RowCounter].Delete();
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

                txtCompanyStdCost.Text = "";
                cmbLotSeriesControl.SelectedValue = "";
                cmbSerialNumberingSystem.Items.Clear();

                cmbLotNumberingSystem.Items.Clear();
                cmbLotSeriesControl.ClearSelection();

                cmbLotNumberingSystem.Enabled = false;
                cmbSerialNumberingSystem.Enabled = false;
                txtLotNoSystem.Text = "";
                txtSerialNoSystem.Text = "";
                txtCost.Text = "";
                hdfAuthorizationGroupID.Value = "";
                txtAuthorizationGroupCode.Text = "";
                txtAuthorizationGroupdescription.Text = "";
                chkDeactivate.Checked = false;
                hdfPurchasingValueKeyID.Value = "";
                txtPurchasingValueKeyCode.Text = "";
                txtPurchasingValueKeyDescription.Text = "";
                txtReminder1.Text = "";
                txtReminder2.Text = "";
                txtReminder3.Text = "";
                txtUnderDeliveryTolerance.Text = "";
                txtOverDeliveryTolerance.Text = "";
                txtMinimumDeliveryQuantityPercentage.Text = "";
                txtStandardizingValueForDeliveryTimeVariance.Text = "";
                chkAllowNegativeStock.Checked = false;
                hdfPurchaseUOMID.Value = "";
                txtPurchaseUOMCode.Text = "";
                txtPurchaseUOM.Text = "";

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                pvarScreenInEditMode = false;
                ViewState["ScreenInEditMode"] = pvarScreenInEditMode;
                //txtItemCode.ReadOnly = false;
                //imgbtnItemCode.Enabled = true;

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    hdfItemID.Value = "";
                    txtItemCode.Text = "";
                    txtItemDescription.Text = "";
                }

                pvarDataSet_RowCounter = -1;
                ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
                Session["MM_MItem_CompanyConfiguration_DataAdapter"] = null;
                Session["MM_MItem_CompanyConfiguration_DataSet"] = null;
                //*** Screen wise changes set focus on first control of page.

            }
            catch
            {

                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
            }
            finally
            {

            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button, object sender)
        {
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Delete && ((bool)(Session["MM_MItem_CompanyConfiguration_DataSet"] as DataSet).Tables[pconstDataSet_Table_Item_CompanyConfiguration].Rows[(int)ViewState["DataSet_RowCounter"]]["Deactivate"] == false && chkDeactivate.Checked == true || (bool)(Session["MM_MItem_CompanyConfiguration_DataSet"] as DataSet).Tables[pconstDataSet_Table_Item_CompanyConfiguration].Rows[(int)ViewState["DataSet_RowCounter"]]["Deactivate"] == true && chkDeactivate.Checked == false || (bool)(Session["MM_MItem_CompanyConfiguration_DataSet"] as DataSet).Tables[pconstDataSet_Table_Item_CompanyConfiguration].Rows[(int)ViewState["DataSet_RowCounter"]]["Deactivate"] == true && chkDeactivate.Checked == true))
                {
                    ajxmngr.Alert((Session["MM_MItem_CompanyConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkDeactivate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            else
            {
                if (Convert.ToInt32(hdfPurchaseUOMID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchaseUOMID.Value) != 0)
                {
                    if (objWS_MaterialManagement.Check_For_MM_MUOM(Convert.ToInt32(hdfPurchaseUOMID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchaseUOMID.Value), 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
                    {
                        ajxmngr.Alert((Session["MM_MItem_CompanyConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());

                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseUOMCode);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
            }
            //if (Convert.ToDecimal(txtCompanyStdCost.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtCompanyStdCost.Text) < 0)
            //{
            //    ajxmngr.Alert((Session["MM_MItem_CompanyConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyStdCost);
            //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //}
            /////not given any values for form error----------
            //if (txtCompanyStdCost.Text == "" && Convert.ToInt16(cmbLotSeriesControl.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbLotSeriesControl.SelectedValue) == -1)
            //{
            //    ajxmngr.Alert((Session["MM_MItem_CompanyConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyStdCost);
            //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //}

            ///// give lot num type error
            //if (cmbLotNumberingSystem.Enabled == true && Convert.ToInt16(cmbLotNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbLotNumberingSystem.SelectedValue) == 0)
            //{
            //    ajxmngr.Alert((Session["MM_MItem_CompanyConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbLotNumberingSystem);
            //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //}

            /////give serial no. type error
            //if (cmbSerialNumberingSystem.Enabled == true && Convert.ToInt16(cmbSerialNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSerialNumberingSystem.SelectedValue) == 0)
            //{
            //    ajxmngr.Alert((Session["MM_MItem_CompanyConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSerialNumberingSystem);
            //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //}


            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.Eight, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, txtItemCode, txtItemCode.ID, imgbtnItemCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchasingValueKey, txtPurchasingValueKeyCode, txtPurchasingValueKeyCode.ID, imgbtnPurchasingValueKey.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MAuthorizationGroup, txtAuthorizationGroupCode, txtAuthorizationGroupCode.ID, imgbtnAuthorizationGroup.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, txtPurchaseUOMCode, txtPurchaseUOMCode.ID, imgbtnPurchaseUOM.ID, "", 0, "");

        }

        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            if (!Page.IsPostBack)
            {
                //objWS_MaterialManagement = new MetaCube.WebRef_Admin.WS_MaterialManagement();
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                    DataRow My_DataRow;
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_MaterialManagement.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemCompanyConfiguration);
                    Session["MM_MItem_CompanyConfiguration_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    
                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemCompanyConfiguration, hlnkHelp);

                //  BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmMItemCompanyConfiguration);

                    Set_Validator_Error_Message();
                    txtItemCode.Text = Server.UrlDecode(Request.QueryString["Code"].ToString());
                    txtItemDescription.Text = Server.UrlDecode(Request.QueryString["Description"].ToString());
                    hdfItemID.Value = Request.QueryString["ItemID"].ToString();
                    txtCompanyCode_.Text = objLogin_Information.LoginCompanyCode;
                    txtCompany.Text = objLogin_Information.LoginCompany;
                    hdfCompanyID.Value = objLogin_Information.LoginCompanyID.ToString();

                    //// searach for item as item type or reference item type is required for setting 

                    Search_Record();

                    if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == false)
                    {
                        if (Convert.ToInt32(hdfItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemID.Value) != 0)
                        {
                            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Eight, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, txtItemCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemCode.ID, out My_DataRow, 0, 0, 0, 0, 0, 0, Convert.ToInt32(hdfItemID.Value), txtItemCode.Text, false, true, 0, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Eight));
                            chkAllowNegativeStock.Checked = My_DataRow["AllowNegativeStock"].ToString() == "" ? false : Convert.ToBoolean(My_DataRow["AllowNegativeStock"]);
                            hdfAuthorizationGroupID.Value = My_DataRow["AuthorizationGroupID"].ToString();
                            txtAuthorizationGroupCode.Text = My_DataRow["AuthorizationGroupCode"].ToString();
                            txtAuthorizationGroupdescription.Text = My_DataRow["AuthorizationGroup"].ToString();
                            hdfReferenceItemTypeID.Value = My_DataRow["ReferenceItemTypeID"].ToString();

                            if (hdfReferenceItemTypeID.Value != "")
                            {
                                if (
                                Convert.ToInt32(hdfReferenceItemTypeID.Value) == Convert.ToInt32(BL_Common.Common.Enum_Auto_itemtype.Service) ||
                                Convert.ToInt32(hdfReferenceItemTypeID.Value) == Convert.ToInt32(BL_Common.Common.Enum_Auto_itemtype.Production_Resource_Tools))
                                {
                                    chkAllowNegativeStock.Enabled = false;
                                }
                                else
                                {
                                    chkAllowNegativeStock.Enabled = true;
                                }
                            }

                        }
                    }
                    FillCombo();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    
                    Set_Operation_Button();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
                    
                    
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                }
                finally
                {
                    objWS_MaterialManagement = null;
                    objLogin_Information = null;
                }
            }
        }
        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvItem.ErrorMessage = (Session["MM_MItem_CompanyConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvPurchasingValueKeyCode.ErrorMessage = (Session["MM_MItem_CompanyConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString();

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion


        protected void btnSave_Click(object sender, EventArgs e)
        {
            Page.Validate();
            if (Page.IsValid)
            {
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save, sender) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                    int varError_Number = 0;
                    try
                    {
                        //$$$ If Screen is in insert mode then inseert record
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            DataSet Sql_MyDataSet = new DataSet();
                            Sql_MyDataSet = (DataSet)Session["MM_MItem_CompanyConfiguration_DataSet"];
                            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                            //*** Screen wise changes for parameters
                            varError_Number = objWS_MaterialManagement.MM_MItem_CompanyConfiguration_Update(Convert.ToInt32(hdfItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemID.Value), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), chkDeactivate.Checked, Convert.ToInt32(hdfAuthorizationGroupID.Value.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAuthorizationGroupID.Value.Trim()), Convert.ToInt32(hdfPurchasingValueKeyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingValueKeyID.Value), Convert.ToDecimal(txtCompanyStdCost.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtCompanyStdCost.Text.Trim()), 0, Convert.ToInt32(hdfPurchaseUOMID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchaseUOMID.Value), false, Convert.ToByte(cmbLotSeriesControl.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbLotSeriesControl.SelectedValue), Convert.ToInt32(cmbLotNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbLotNumberingSystem.SelectedValue), Convert.ToInt32(cmbSerialNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSerialNumberingSystem.SelectedValue));

                            if (varError_Number == 0)
                            {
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
                                    Set_Operation_Button();

                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                }
                            }
                            else
                            {
                                //$$$ If Unique Key Violation 
                                if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                                }
                                //else if (varError_Number == BL_Common.Common.Const_Primary_Key_Violation)
                                //{
                                //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PrimaryKeyContraintFail]["Description"].ToString());
                                //}
                                //$$$ If Other than Unique Key Violation 
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                }
                            }
                        }
                        //$$$ If Screen is in edit mode then update record
                        else
                        {
                            //*** Screen wise changes for parameters
                            varError_Number = objWS_MaterialManagement.MM_MItem_CompanyConfiguration_Insert(Convert.ToInt32(hdfItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemID.Value), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), chkDeactivate.Checked, Convert.ToInt32(hdfAuthorizationGroupID.Value.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAuthorizationGroupID.Value.Trim()), Convert.ToInt32(hdfPurchasingValueKeyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingValueKeyID.Value), Convert.ToDecimal(txtCompanyStdCost.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtCompanyStdCost.Text.Trim()), 0, Convert.ToInt32(hdfPurchaseUOMID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchaseUOMID.Value), false, Convert.ToByte(cmbLotSeriesControl.SelectedValue), Convert.ToInt32(cmbLotNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbLotNumberingSystem.SelectedValue), Convert.ToInt32(cmbSerialNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSerialNumberingSystem.SelectedValue));

                            //$$$ If update into database is sucessful
                            if (varError_Number == 0)
                            {
                                Search_Record();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                            }
                            else
                            {
                                //$$$ If Unique Key Violation 
                                if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                                }
                                //else if (varError_Number == BL_Common.Common.Const_Primary_Key_Violation)
                                //{
                                //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PrimaryKeyContraintFail]["Description"].ToString());
                                //}
                                //$$$ If Other than Unique Key Violation 
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                                }
                            }
                        }
                    }
                    catch
                    {
                        //$$$ If Screen is in insert mode
                        if ((bool)ViewState["ScreenInEditMode"] == false)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                        }
                        //$$$ If Screen is in edit mode
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                        }
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                    }
                    finally
                    {
                        objWS_MaterialManagement = null;

                    }
                }
            }
        }

        private void Search_Record()
        {
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            try
            {

                //*** Screen wise changes for parameter
                Sql_MyDataSet = objWS_MaterialManagement.MM_MItem_CompanyConfiguration_Search(Convert.ToInt32(hdfItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemID.Value), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), out SQL_MyDataAdapter);

                //$$$ If in search system found records
                if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_Item_CompanyConfiguration].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                {
                    Session["MM_MItem_CompanyConfiguration_DataSet"] = Sql_MyDataSet;
                    Session["MM_MItem_CompanyConfiguration_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    pvarScreenInEditMode = true;
                    ViewState["ScreenInEditMode"] = pvarScreenInEditMode;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                }
                //$$$ If in search system not found record
                else
                {
                    Session["MM_MItem_CompanyConfiguration_DataSet"] = Sql_MyDataSet;
                    Session["MM_MItem_CompanyConfiguration_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = -1;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    pvarScreenInEditMode = false;
                    ViewState["ScreenInEditMode"] = pvarScreenInEditMode;
                    Clear_Page_Control();
                    Set_Operation_Button();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasingValueKeyCode);

                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
            }
            finally
            {
                objWS_MaterialManagement = null;
                Sql_MyDataSet = null;

                SQL_MyDataAdapter = null;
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

        #region combo related events
        protected void FillCombo()
        {
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbLotSeriesControl, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_item_lotserialcontrol, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
        }

        #region selected index changed
        protected void cmbLotSeriesControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            SetControls();
        }

        protected void cmbLotNumberingSystem_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbLotNumberingSystem.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                txtLotNoSystem.Text = (cmbLotNumberingSystem.Items[cmbLotNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
            }
            else
            {
                txtLotNoSystem.Text = "";
            }
        }
        protected void cmbSerialNumberingSystem_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbSerialNumberingSystem.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                txtSerialNoSystem.Text = (cmbSerialNumberingSystem.Items[cmbSerialNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
            }
            else
            {
                txtSerialNoSystem.Text = "";
            }
        }
        #endregion

        private void SetControls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToByte(cmbLotSeriesControl.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_MM_mitem_lotserialcontrol.LotAndSerialControl))
            {
                cmbLotNumberingSystem.Enabled = true;
                cmbSerialNumberingSystem.Enabled = true;
                cmbLotNumberingSystem.Items.Clear();
                cmbSerialNumberingSystem.Items.Clear();
                txtSerialNoSystem.Text = "";
                txtLotNoSystem.Text = "";
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbLotNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_CompanyLotNumber, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, 0, 0, 0, 0, true, true);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSerialNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_CompanySerialNumber, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, 0, 0, 0, 0, true, true);
                if (cmbLotNumberingSystem.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    txtLotNoSystem.Text = (cmbLotNumberingSystem.Items[cmbLotNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                }
                else
                {
                    txtLotNoSystem.Text = "";
                }
                if (cmbSerialNumberingSystem.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    txtSerialNoSystem.Text = (cmbSerialNumberingSystem.Items[cmbSerialNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                }
                else
                {
                    txtSerialNoSystem.Text = "";
                }

            }
            else if (Convert.ToByte(cmbLotSeriesControl.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_MM_mitem_lotserialcontrol.LotControl))
            {
                cmbLotNumberingSystem.Enabled = true;
                cmbSerialNumberingSystem.Enabled = false;
                txtSerialNoSystem.Text = "";
                txtLotNoSystem.Text = "";
                cmbLotNumberingSystem.Items.Clear();
                cmbSerialNumberingSystem.Items.Clear();
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbLotNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_CompanyLotNumber, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, 0, 0, 0, 0, true, true);
                if (cmbLotNumberingSystem.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    txtLotNoSystem.Text = (cmbLotNumberingSystem.Items[cmbLotNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                }
                else
                {
                    txtLotNoSystem.Text = "";
                }

            }
            else if (Convert.ToByte(cmbLotSeriesControl.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_MM_mitem_lotserialcontrol.SerialControl))
            {
                cmbLotNumberingSystem.Enabled = false;
                cmbSerialNumberingSystem.Enabled = true;
                txtSerialNoSystem.Text = "";
                txtLotNoSystem.Text = "";
                cmbLotNumberingSystem.Items.Clear();
                cmbSerialNumberingSystem.Items.Clear();
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSerialNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_CompanySerialNumber, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, 0, 0, 0, 0, true, true);
                if (cmbSerialNumberingSystem.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    txtSerialNoSystem.Text = (cmbSerialNumberingSystem.Items[cmbSerialNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                }
                else
                {
                    txtSerialNoSystem.Text = "";
                }

            }
            else
            {
                cmbLotNumberingSystem.Enabled = false;
                cmbSerialNumberingSystem.Enabled = false;
                txtSerialNoSystem.Text = "";
                txtLotNoSystem.Text = "";
                cmbSerialNumberingSystem.Items.Clear();
                cmbLotNumberingSystem.Items.Clear();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbLotSeriesControl);
            }
        }
        #endregion

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            //$$$ If Screen in edit mode
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                DataSet Sql_MyDataSet = new DataSet();
                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                try
                {

                    SQL_MyDataAdapter = (SqlDataAdapter)Session["MM_MItem_CompanyConfiguration_DataAdapter"];

                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_Item_CompanyConfiguration].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["MM_MItem_CompanyConfiguration_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_Item_CompanyConfiguration].Rows.Count)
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
                        Clear_Page_Control();
                        Set_Operation_Button();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString();
                    }
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                }
                finally
                {
                    Sql_MyDataSet = null;

                    SQL_MyDataAdapter = null;
                }
            }
            //$$$ If Screen in insert mode
            else
            {
                Clear_Page_Control();


                Set_Operation_Button();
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
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Delete, sender) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                    int varError_Number = 0;

                    DataSet Sql_MyDataSet = new DataSet();


                    try
                    {
                        Sql_MyDataSet = (DataSet)Session["MM_MItem_CompanyConfiguration_DataSet"];


                        pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                        int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_Item_CompanyConfiguration].Rows.Count;

                        int varDeletedCompanyID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_Item_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["CompanyID"];
                        int varDeletedItemID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_Item_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["ItemID"]; ;

                        //$$$ If delete from dataset is successful
                        if (Delete_From_DataSet(Sql_MyDataSet) == true)
                        {
                            //*** Screen wise changes for parameter
                            varError_Number = objWS_MaterialManagement.MM_MItem_CompanyConfiguration_Delete(varDeletedItemID, varDeletedCompanyID);

                            //$$$ If delete from database is successful
                            if (varError_Number == 0)
                            {
                                Sql_MyDataSet.AcceptChanges();
                                Session["MM_MItem_CompanyConfiguration_DataSet"] = Sql_MyDataSet;
                                Clear_Page_Control();
                                Set_Operation_Button();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();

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
                        }
                    }
                    catch
                    {
                        Sql_MyDataSet.RejectChanges();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                    }
                    finally
                    {
                        objWS_MaterialManagement = null;
                        Sql_MyDataSet = null;

                    }
                }
            }
        }

        protected void imgbtnPurchaseUOM_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPurchaseUOMCode_TextChanged(sender, e);
        }

        protected void imgbtnItemCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtItemCode_TextChanged(sender, e);
        }

        protected void imgbtnPurchasingValueKey_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPurchasingValueKeyCode_TextChanged(sender, e);
        }
        protected void imgbtnAuthorizationGroup_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtAuthorizationGroupCode_TextChanged(sender, e);
        }

        #region textchanged

        protected void txtItemCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, txtItemCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfItemID.Value = My_DataRow["ID"].ToString();
            txtItemCode.Text = My_DataRow["Code"].ToString();
            txtItemDescription.Text = My_DataRow["Description"].ToString();
            if (hdfCompanyID.Value != "" && hdfItemID.Value != "")
            {
                Search_Record();
                if ((bool)ViewState["ScreenInEditMode"] == false)
                {
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Eight, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, txtItemCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemCode.ID, out My_DataRow, 0, 0, 0, 0, 0, 0, 0, Convert.ToInt32(hdfItemID.Value), txtItemCode.Text, false, true, 0, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Eight));
                    chkAllowNegativeStock.Checked = My_DataRow["AllowNegativeStock"].ToString() == "" ? false : Convert.ToBoolean(My_DataRow["AllowNegativeStock"]);
                    hdfAuthorizationGroupID.Value = My_DataRow["AuthorizationGroupID"].ToString();
                    txtAuthorizationGroupCode.Text = My_DataRow["AuthorizationGroupCode"].ToString();
                    txtAuthorizationGroupdescription.Text = My_DataRow["AuthorizationGroup"].ToString();
                    hdfReferenceItemTypeID.Value = My_DataRow["ReferenceItemTypeID"].ToString();

                    if (hdfReferenceItemTypeID.Value != "")
                    {
                        if (Convert.ToByte(hdfReferenceItemTypeID.Value) == Convert.ToByte(BL_Common.Common.Enum_Auto_itemtype.Service) ||
                        Convert.ToByte(hdfReferenceItemTypeID.Value) == Convert.ToByte(BL_Common.Common.Enum_Auto_itemtype.Production_Resource_Tools))
                        {
                            chkAllowNegativeStock.Enabled = false;
                        }
                        else
                        {
                            chkAllowNegativeStock.Enabled = true;
                        }
                    }

                }
            }
            else
            {
                Clear_Page_Control();
            }
            if (My_DataRow["Code"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAuthorizationGroupCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
            }

        }

        protected void txtPurchasingValueKeyCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchasingValueKey, txtPurchasingValueKeyCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPurchasingValueKeyCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfPurchasingValueKeyID.Value = My_DataRow["ID"].ToString();
            txtPurchasingValueKeyCode.Text = My_DataRow["Code"].ToString();
            txtPurchasingValueKeyDescription.Text = My_DataRow["Description"].ToString();
            txtReminder1.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,My_DataRow["Reminder1"].ToString());
            txtReminder2.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,My_DataRow["Reminder2"].ToString());
            txtReminder3.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,My_DataRow["Reminder3"].ToString());
            txtUnderDeliveryTolerance.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, My_DataRow["UnderDeliveryTolerance"].ToString());
            txtOverDeliveryTolerance.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, My_DataRow["OverDeliveryTolerance"].ToString());
            txtMinimumDeliveryQuantityPercentage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,My_DataRow["MinimumDeliveryQuantityPercentage"].ToString());
            txtStandardizingValueForDeliveryTimeVariance.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,My_DataRow["StandardizingValueForDeliveryTimeVariance"].ToString());

            if (My_DataRow["Code"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasingValueKeyCode);
            }


        }

        protected void txtAuthorizationGroupCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MAuthorizationGroup, txtAuthorizationGroupCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtAuthorizationGroupCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfAuthorizationGroupID.Value = My_DataRow["ID"].ToString();
            txtAuthorizationGroupCode.Text = My_DataRow["Code"].ToString();
            txtAuthorizationGroupdescription.Text = My_DataRow["Description"].ToString();
            if (My_DataRow["Code"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkDeactivate);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAuthorizationGroupCode);
            }
        }

        protected void txtPurchaseUOMCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, txtPurchaseUOMCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPurchaseUOMCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfPurchaseUOMID.Value = My_DataRow["ID"].ToString();
            txtPurchaseUOMCode.Text = My_DataRow["Code"].ToString();
            txtPurchaseUOM.Text = My_DataRow["Description"].ToString();
            if (My_DataRow["Code"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasingValueKeyCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseUOMCode);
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemCompanyConfiguration);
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCompanyCode_.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCompanyID);
                                            varControlArrayList.Add(txtCompanyCode_);
                                            varControlArrayList.Add(txtCompany);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfCompanyID.Value != "" && hdfItemID.Value != "")
                                            {
                                                Search_Record();
                                            }
                                            else
                                            {
                                                Clear_Page_Control();
                                            }
                                            if (hdfCompanyID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode_);
                                            }

                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MAuthorizationGroup:
                                    {
                                        if (varSearchComponent[2].ToString() == txtAuthorizationGroupCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfAuthorizationGroupID);
                                            varControlArrayList.Add(txtAuthorizationGroupCode);
                                            varControlArrayList.Add(txtAuthorizationGroupdescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfAuthorizationGroupID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAuthorizationGroupCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkDeactivate);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom:
                                    {
                                        if (varSearchComponent[2].ToString() == txtPurchaseUOMCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfPurchaseUOMID);
                                            varControlArrayList.Add(txtPurchaseUOMCode);
                                            varControlArrayList.Add(txtPurchaseUOM);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfPurchaseUOMID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseUOMCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasingValueKeyCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem:
                                    {
                                        if (varSearchComponent[2].ToString() == txtItemCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfItemID);
                                            varControlArrayList.Add(txtItemCode);
                                            varControlArrayList.Add(txtItemDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            if (hdfCompanyID.Value != "" && hdfItemID.Value != "")
                                            {
                                                Search_Record();
                                                if ((bool)ViewState["ScreenInEditMode"] == false)
                                                {
                                                    DataRow My_DataRow;
                                                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Eight, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, txtItemCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemCode.ID, out My_DataRow, 0, 0, 0, 0, 0, 0, Convert.ToInt32(hdfItemID.Value), txtItemCode.Text, false, true, 0, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Eight));
                                                    chkAllowNegativeStock.Checked = My_DataRow["AllowNegativeStock"].ToString() == "" ? false : Convert.ToBoolean(My_DataRow["AllowNegativeStock"]);
                                                    hdfAuthorizationGroupID.Value = My_DataRow["AuthorizationGroupID"].ToString();
                                                    txtAuthorizationGroupCode.Text = My_DataRow["AuthorizationGroupCode"].ToString();
                                                    txtAuthorizationGroupdescription.Text = My_DataRow["AuthorizationGroup"].ToString();
                                                    hdfReferenceItemTypeID.Value = My_DataRow["ReferenceItemTypeID"].ToString();

                                                    if (hdfReferenceItemTypeID.Value != "")
                                                    {
                                                        if (Convert.ToByte(hdfReferenceItemTypeID.Value) == Convert.ToByte(BL_Common.Common.Enum_Auto_itemtype.Service) ||
                                                        Convert.ToByte(hdfReferenceItemTypeID.Value) == Convert.ToByte(BL_Common.Common.Enum_Auto_itemtype.Production_Resource_Tools))
                                                        {
                                                            chkAllowNegativeStock.Enabled = false;
                                                        }
                                                        else
                                                        {
                                                            chkAllowNegativeStock.Enabled = true;
                                                        }
                                                    }

                                                }
                                            }
                                            else
                                            {
                                                Clear_Page_Control(true);
                                            }
                                            if (hdfItemID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAuthorizationGroupCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
                                            }

                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchasingValueKey:
                                    {
                                        if (varSearchComponent[2].ToString() == txtPurchasingValueKeyCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfPurchasingValueKeyID);
                                            varControlArrayList.Add(txtPurchasingValueKeyCode);
                                            varControlArrayList.Add(txtPurchasingValueKeyDescription);
                                            varControlArrayList.Add(txtReminder1);
                                            varControlArrayList.Add(txtReminder2);
                                            varControlArrayList.Add(txtReminder3);
                                            varControlArrayList.Add(txtUnderDeliveryTolerance);
                                            varControlArrayList.Add(txtOverDeliveryTolerance);
                                            varControlArrayList.Add(txtMinimumDeliveryQuantityPercentage);
                                            varControlArrayList.Add(txtStandardizingValueForDeliveryTimeVariance);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);

                                            if (hdfPurchasingValueKeyID.Value != "")
                                            {
                                                txtReminder1.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,txtReminder1.Text);
                                                txtReminder2.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,txtReminder2.Text);
                                                txtReminder3.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,txtReminder3.Text);
                                                txtUnderDeliveryTolerance.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,txtUnderDeliveryTolerance.Text);
                                                txtOverDeliveryTolerance.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,txtOverDeliveryTolerance.Text);
                                                txtMinimumDeliveryQuantityPercentage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,txtMinimumDeliveryQuantityPercentage.Text);
                                                txtStandardizingValueForDeliveryTimeVariance.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,txtStandardizingValueForDeliveryTimeVariance.Text);

                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasingValueKeyCode);
                                            }

                                        }
                                    }
                                    break;
                            }
                            //Session[BL_Common.Common.Const_Search_Component_Result_Session] = null;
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

    }
}