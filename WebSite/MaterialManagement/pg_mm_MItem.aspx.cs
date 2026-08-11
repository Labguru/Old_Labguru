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
using System.Web.Management;
using System.Diagnostics;
using System.Collections;
using CrystalDecisions.CrystalReports.Engine;
using System.IO;
using Microsoft.WindowsAzure.Storage.Blob;
using Microsoft.WindowsAzure.Storage;
using System.Text.RegularExpressions;

namespace DentaSoft.MaterialManagement
{
    public partial class pg_mm_MItem : System.Web.UI.Page
    {
        //*** Replace MM_MItem With the your table name
        //*** Replace WS_MaterialManagement With Your Module Name 
        //*** Add Form related Message In Table.

        #region Varibles_Declaration

        const byte pconstDataSet_Table_MM_MItem = 0;
        //*** Changes required if module is different
        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;
        WS_DentaSoft.WS_Reports objWS_Report;
        int pvarDataSet_RowCounter;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvItemType.ErrorMessage = (ViewState["MM_MItem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvItemCode.ErrorMessage = (ViewState["MM_MItem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvDescription.ErrorMessage = (ViewState["MM_MItem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvCostingLevel.ErrorMessage = (ViewState["MM_MItem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString();
                rqfvItemGroup.ErrorMessage = (ViewState["MM_MItem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                rqfvBatchlevel.ErrorMessage = (ViewState["MM_MItem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvBaseUOM.ErrorMessage = (ViewState["MM_MItem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                //rqfvItemAccountGroupDescription.ErrorMessage = (ViewState["MM_MItem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
                rqfvItemClassCode.ErrorMessage = (ViewState["MM_MItem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString();
                rqfvWeight.ErrorMessage = (ViewState["MM_MItem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString();
                rqfvVolume.ErrorMessage = (ViewState["MM_MItem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString();

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert(ex.Message);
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
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["MM_MItem_DataSet"] == null ? null : (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);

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
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["MM_MItem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["MM_MItem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                btnPrint.Enabled = Convert.ToBoolean((ViewState["MM_MItem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_View_Report]["Hasprivilege"]);
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            try
            {

                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                //*** Screen wise changes
                ViewState["ItemID"] = (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["ItemID"].ToString();

                hdfItemTypeID.Value = (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["ItemTypeID"].ToString();
                txtItemTypeCode.Text = (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["ItemTypeCode"].ToString();
                txtItemType.Text = (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["ItemType"].ToString();

                hdfNumberingSystemID.Value = (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["NumberingSystemID"].ToString();
                txtNumberingType.Text = (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["NumberingSystem"].ToString();

                hdfWeightVolumeRelevant.Value = (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["WeightVolumeRelevant"].ToString();
                ActivateWeightVolumeControls(hdfWeightVolumeRelevant.Value == "" ? false : Convert.ToBoolean(hdfWeightVolumeRelevant.Value));

                hdfItemCategoryID.Value = (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["ItemCategoryID"].ToString();
                txtItemCategoryCode.Text = (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["ItemCategoryCode"].ToString();
                txtItemCategory.Text = (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["ItemCategory"].ToString();

                txtItemCode.Text = (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                txtDescription.Text = (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["Description"].ToString();
                txtLegacyCode.Text = (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["LegacyCode"].ToString();
                txtInvoiceDescription.Text = (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["InvoiceDescription"].ToString();

                hdfItemGroupID.Value = (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["ItemGroupID"].ToString();
                txtItemGroupCode.Text = (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["ItemGroupCode"].ToString();
                txtItemGroup.Text = (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["ItemGroup"].ToString();


                hdfItemSubGroupID.Value = (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["ItemSubGroupID"].ToString();
                txtItemSubGroupCode.Text = (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["ItemSubGroupCode"].ToString();
                txtItemSubGroup.Text = (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["ItemSubGroup"].ToString();


                txtItemAccountGroupCode.Text = (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["ItemAccountDefinationCode"].ToString();
                txtItemAccountGroup.Text = (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["ItemAccountDefination"].ToString();
                hdfItemAccountGroupID.Value = (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["ItemAccountDefinationID"].ToString();

                hdfUnitofMeasureGroupID.Value = (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["ParentUOMGroupID"].ToString();
                txtUnitofMeasureGroupCode.Text = (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["UOMGroupCode"].ToString();
                txtUnitofMeasureGroup.Text = (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["UOMGroup"].ToString();

                hdfBaseUnitofMeasureID.Value = (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["BaseUOMID"].ToString();
                txtBaseUnitofMeasureCode.Text = (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["BaseUOMCode"].ToString();
                txtBaseUnitofMeasure.Text = (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["BaseUOM"].ToString();

                txtTotalStock.Text = BL_Common.Common.Const_Zero_Value_In_String_DataType; //Pending

                hdfWeightUnitofMeasureID.Value = (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["WeightUOMID"].ToString();
                txtWeightUnitofMeasureCode.Text = (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["WeightUOMCode"].ToString();
                txtWeightUOM.Text = (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["WeightUOM"].ToString();
                hdfWeightUOMDecimalAllowed.Value = (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["WeightDecimalAllowed"].ToString();
                txtWeight.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["Weight"].ToString());

                hdfVolumeUOMID.Value = (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["VolumeUOMID"].ToString();
                txtVolumeUOMCode.Text = (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["VolumeUOMCode"].ToString();
                txtVolumeUOM.Text = (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["VolumeUOM"].ToString();
                hdfVolumeUOMDecimalAllowed.Value = (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["VolumeDecimalAllowed"].ToString();
                txtVolume.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["Volume"].ToString());
                txtVolume.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["Volume"].ToString());

                cmbItemMapping.SelectedValue = (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["BasedOn"].ToString();
                cmbAttribute.SelectedValue = (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["Attribute"].ToString();

                cmbItemStatus.SelectedValue = (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["Status"].ToString();

                chkIsAsset.Checked = Convert.ToBoolean((Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["isAsset"]);
                chkMultipleBarcode.Checked = Convert.ToBoolean((Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["AllowMultipleBarcode"]);

                chkFIFOSystemAppliable.Checked = Convert.ToBoolean((Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["FIFOSystemApplicable"]);
                chkReorderLevelApplicable.Checked = Convert.ToBoolean((Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["ReorderLevelApplicable"]);
                txtMRPPrice.Text = (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["MRPPrice"].ToString();

                cmbSupplierName.SelectedValue = (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["SupplierID"].ToString();
                //txtPurchaseType.Text= (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["PurchaseType"].ToString();                
                cmbPurchaseType.SelectedValue = cmbPurchaseType.Items.FindItemByText(Convert.ToString((Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["PurchaseType"])).Value;
                // txtItemSubcategory.Text= (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["ItemSubCategory"].ToString();
                cmbItemSubcategory.SelectedValue = cmbItemSubcategory.Items.FindItemByText(Convert.ToString((Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["ItemSubCategory"])).Value;
                txtSafetyStockandinDays.Text = (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["SafetyStockInDays"].ToString();
                txtOwnName.Text = (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["OwnName"].ToString();
                chkShowConsumptionTrend.Checked = Convert.ToBoolean((Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["Show_Consumption_Trend"]);
                if ((Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["ItemImage"] as byte[] == null)
                {
                    rbimgItemPhoto.DataValue = null;
                    rbimgItemPhoto.DataBind();
                    rbimgItemPhoto.Visible = false;
                    ViewState["ScanImage"] = null;
                }
                else
                {
                    rbimgItemPhoto.Visible = true;
                    ViewState["ScanImage"] = (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["ItemImage"] as byte[];
                    rbimgItemPhoto.DataValue = (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["ItemImage"] as byte[];
                    rbimgItemPhoto.DataBind();

                }

                WeightDecimalAllowed();
                VolumeDecimalAllowed();
                //if (chkIsAsset.Checked == true)
                //{
                //    chkIsAsset.Enabled = false;
                //}
                //else
                //{
                //    chkIsAsset.Enabled = true;
                //}
                //txtItemTypeCode.ReadOnly = true;
                //imgbtntemType.Enabled = false;


                //txtBaseUnitofMeasureCode.ReadOnly = true;
                //imgbtnBaseUOM.Enabled = false;

                ViewState["PhysicalFilePath"] = Convert.ToString((Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["PhysicalFilePath"]);
                ViewState["VirtualPath"] = Convert.ToString((Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["virtualpath"]);

                if (ViewState["VirtualPath"].ToString() != "")
                {
                    fuBtnRemoveImg.Visible = true;
                    Myimg.Visible = true;
                    Myimg.Attributes["href"] = ViewState["VirtualPath"].ToString();
                }
                else
                {
                    Myimg.Visible = false;
                    fuBtnRemoveImg.Visible = false;
                }
                if ((Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["PhysicalFilePath"].ToString() == "")
                {
                    rbiScanDocument.DataValue = null;
                    rbiScanDocument.DataBind();
                    rbiScanDocument.Visible = false;
                }
                else
                {
                    byte[] imgSearch;
                    imgSearch = new BL_Common.AzureStorage().GetBytesFromFilePath((Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["PhysicalFilePath"].ToString());
                    rbiScanDocument.Visible = true;
                    rbiScanDocument.DataValue = imgSearch;
                    rbiScanDocument.DataBind();
                }


                //*** Screen wise changes
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCode);
                lblCreatedBy.Text = (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModificationDate.Text = (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();

                txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows.Count.ToString());
                ActivateRelatedButtons();
                //if (Convert.ToInt32(hdfItemTypeID.Value) != Convert.ToInt32(BL_Common.Common.Enum_Auto_itemtype.Service))
                //{
                SetRelatedButtonsAttributes();
                SetLinkButton(Convert.ToByte(BL_Common.Common.Enum_SituationID.Three)); //For Sale Information
                SetLinkButton(Convert.ToByte(BL_Common.Common.Enum_SituationID.Two));   //For Item Reorder Configuration
                //}
                //else
                //{
                //    ActivateDeactivateRelatedButtons(false);
                //}

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem)] = null;
                //Set_MultiLanguage_Attribute();

                hdfItemClassID.Value = (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["ClassManagementID"].ToString();
                txtItemClassCode.Text = (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["ItemClassCode"].ToString();
                txtItemClassDescription.Text = (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["ItemClass"].ToString();
                cmbCostingLevel.SelectedValue = (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["CostingLevelSSCID"].ToString();
                cmbBatchlevel.SelectedValue = (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["BatchLevelSSCID"].ToString();
                cmbLotSeriesControl.SelectedValue = (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["LotSerialControlID"].ToString();
                SetControls();
                cmbLotNumberingType.SelectedValue = (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["LotNumberingSystemID"].ToString();
                cmbSerialNumberingType.SelectedValue = (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["SerialNumberingSystemID"].ToString();
                txtPartNo.Text = (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["PartNo"].ToString();
                txtPacking.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["Packing"].ToString());
                txtBrand.Text = (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["Brand"].ToString();
                txtHSNcode.Text = (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["HSN"].ToString();
                //chkPreExist.Checked = Convert.ToBoolean((Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["Deactivate"].ToString());
                chkHasAttributeDetail.Checked = Convert.ToBoolean((Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["HasAttributeDetail"].ToString());
                txtOwnName.Text = (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["OwnName"].ToString();
                chkDeactive.Checked = Convert.ToBoolean((Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["Deactive"]);
                txtRemark.Text = (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["Remark"].ToString();
                cmbMaterialType.SelectedValue = (Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["MaterialTypeID"].ToString();
                chkDeactive.Enabled = true;

                //Fill_Combo();
                //if (chkReorderLevelApplicable.Checked == true)
                //{
                //    lnkbtnItemReorderConfiguration.Enabled = true;
                //}
                //else
                //{
                //    lnkbtnItemReorderConfiguration.Enabled = false;
                //    lnkbtnItemReorderConfiguration.Attributes.Remove("OnClick");
                //}
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion
        //private byte[] GetBytesFromImage(string Path)
        //{
        //    byte[] photo = { 1, 2, 3 }; ;
        //    //string path = HttpContext.Current.Server.MapPath("~/image/noimage.jpg");
        //    FileInfo myfile = new FileInfo(Path);
        //    if (myfile.Exists)
        //    {
        //        photo = File.ReadAllBytes(Path);
        //        return photo;
        //    }
        //    return photo;
        //}
        #region Update_Into_DataSet

        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (DataSet)Session["MM_MItem_DataSet"];
                if (Sql_MyDataSet != null)
                {
                    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                    //*** Screen wise changes
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["ItemID"] = ViewState["ItemID"];

                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["ItemCategoryID"] = Convert.ToInt32(hdfItemCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryID.Value);
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["ItemCategoryCode"] = txtItemCategoryCode.Text.Trim();
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["ItemCategory"] = txtItemCategory.Text.Trim();

                    if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                    {
                        Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["Code"] = txtItemCode.Text.Trim();
                    }

                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["LegacyCode"] = txtLegacyCode.Text.Trim();
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["Description"] = txtDescription.Text.Trim();
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["InvoiceDescription"] = txtInvoiceDescription.Text.Trim();

                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["ItemGroupID"] = Convert.ToInt32(hdfItemGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemGroupID.Value);
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["ItemGroupCode"] = txtItemGroupCode.Text.Trim();
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["ItemGroup"] = txtItemGroup.Text.Trim();


                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["ItemSubGroupID"] = Convert.ToInt32(hdfItemSubGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemSubGroupID.Value);
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["ItemSubGroupCode"] = txtItemSubGroupCode.Text.Trim();
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["ItemSubGroup"] = txtItemSubGroup.Text.Trim();


                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["ItemAccountDefinationCode"] = txtItemAccountGroupCode.Text.Trim();
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["ItemAccountDefination"] = txtItemAccountGroup.Text.Trim();
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["ItemAccountDefinationID"] = Convert.ToInt32(hdfItemAccountGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemAccountGroupID.Value);

                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["ParentUOMGroupID"] = Convert.ToInt32(hdfUnitofMeasureGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfUnitofMeasureGroupID.Value);
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["UOMGroupCode"] = txtUnitofMeasureGroupCode.Text.Trim();
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["UOMGroup"] = txtUnitofMeasureGroup.Text.Trim();

                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["BaseUOMID"] = hdfBaseUnitofMeasureID.Value.Trim();
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["BaseUOMCode"] = txtBaseUnitofMeasureCode.Text.Trim();
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["BaseUOM"] = txtBaseUnitofMeasure.Text.Trim();
                    if (txtWeight.Text.Trim() != "")
                    {
                        Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["Weight"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtWeight.Text.Trim());
                    }
                    else
                    {
                        Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["Weight"] = 0;
                    }
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["WeightUOMID"] = Convert.ToInt32(hdfWeightUnitofMeasureID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWeightUnitofMeasureID.Value);
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["WeightUOMCode"] = txtWeightUnitofMeasureCode.Text.Trim();
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["WeightUOM"] = txtWeightUOM.Text.Trim();

                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["PhysicalFilePath"] = ViewState["PhysicalFilePath"];
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["virtualpath"] = ViewState["VirtualPath"];

                    if (txtVolume.Text.Trim() != "")
                    {
                        Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["Volume"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtVolume.Text.Trim());
                    }
                    else
                    {
                        Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["Volume"] = 0;
                    }
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["VolumeUOMID"] = Convert.ToInt32(hdfVolumeUOMID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfVolumeUOMID.Value);
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["VolumeUOMCode"] = txtVolumeUOMCode.Text.Trim();
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["VolumeUOM"] = txtVolumeUOM.Text.Trim();
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["ClassManagementID"] = Convert.ToInt32(hdfItemClassID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemClassID.Value);
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["ItemClassCode"] = txtItemClassCode.Text.Trim(); ;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["ItemClass"] = txtItemClassDescription.Text.Trim();
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemark.Text.Trim();


                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["CostingLevelSSCID"] = cmbCostingLevel.SelectedValue;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["BatchLevelSSCID"] = cmbBatchlevel.SelectedValue;

                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["LotSerialControlID"] = Convert.ToByte(cmbLotSeriesControl.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbLotSeriesControl.SelectedValue);
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["LotNumberingSystemID"] = Convert.ToInt32(cmbLotNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbLotNumberingType.SelectedValue);
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["SerialNumberingSystemID"] = Convert.ToInt32(cmbSerialNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSerialNumberingType.SelectedValue);

                    //Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["Deactivate"] = chkPreExist.Checked;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["HasAttributeDetail"] = chkHasAttributeDetail.Checked;

                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["WeightDecimalAllowed"] = hdfWeightUOMDecimalAllowed.Value;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["VolumeDecimalAllowed"] = hdfVolumeUOMDecimalAllowed.Value;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["PartNo"] = txtPartNo.Text.Trim();
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["Packing"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtPacking.Text.Trim());
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["Brand"] = txtBrand.Text.Trim();
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["isAsset"] = chkIsAsset.Checked;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["HSN"] = txtHSNcode.Text.Trim();
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["BasedOn"] = cmbItemMapping.SelectedValue;

                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["Status"] = cmbItemStatus.SelectedItem.Text;

                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["Attribute"] = cmbAttribute.SelectedValue;

                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["AllowMultipleBarcode"] = chkMultipleBarcode.Checked;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["FIFOSystemApplicable"] = chkFIFOSystemAppliable.Checked;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["ReorderLevelApplicable"] = chkReorderLevelApplicable.Checked;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["MRPPrice"] = txtMRPPrice.Text;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["SafetyStockInDays"] = txtSafetyStockandinDays.Text;
                    // Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["PurchaseType"] = txtPurchaseType.Text;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["PurchaseType"] = Convert.ToString(cmbPurchaseType.SelectedItem.Text);
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["SupplierID"] = Convert.ToInt32(cmbSupplierName.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSupplierName.SelectedValue);
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["ItemSubCategory"] = Convert.ToString(cmbItemSubcategory.SelectedItem == null ? "" : cmbItemSubcategory.SelectedItem.Text.Trim());
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["OwnName"] = txtOwnName.Text;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["Show_Consumption_Trend"] = chkShowConsumptionTrend.Checked;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["Deactive"] = chkDeactive.Checked;

                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["ItemTypeID"] = Convert.ToInt32(hdfItemTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemTypeID.Value);
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["ItemTypeCode"] = txtItemTypeCode.Text.Trim();
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["ItemType"] = txtItemType.Text.Trim();
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["MaterialTypeID"] = Convert.ToInt32(cmbMaterialType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbMaterialType.SelectedValue);

                    if (ViewState["ScanImage"] != null)
                    {
                        Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["ItemImage"] = ViewState["ScanImage"];

                    }

                    //*** Screen wise changes

                    Sql_MyDataSet.AcceptChanges();
                    Session["MM_MItem_DataSet"] = Sql_MyDataSet;
                }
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

        #region Delete_From_DataSet

        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;
            try
            {
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter].Delete();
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

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button btn)
        {
            try
            {
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                if (txtLegacyCode.Text.Trim() == "" || txtLegacyCode.Text.Trim() == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtLegacyCode);
                    ajxmngr.Alert("Please Select Legacy Code");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (txtItemSubGroupCode.Text.Trim() == "" || hdfItemSubGroupID.Value == "0")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemSubGroupCode);
                    ajxmngr.Alert("Please Provide Item Sub Group");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (cmbMaterialType.SelectedValue == "0")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbMaterialType);
                    ajxmngr.Alert("Please Select Material Type");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (cmbPurchaseType.SelectedValue == "0")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPurchaseType);
                    ajxmngr.Alert("Please Select Purchase Type");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (cmbSupplierName.SelectedValue == "0")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSupplierName);
                    ajxmngr.Alert("Please Select Supplier Name");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
               

                if (btn != BL_Common.Common.Enum_Operation_Button.Delete && (bool)ViewState["ScreenInEditMode"] == false)
                {

                    bool varRetVal = false;
                    varRetVal = objWS_MaterialManagement.Check_Item_Description_Uniquekey((txtDescription.Text.Trim()));
                    if (varRetVal == true)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                if (btn == BL_Common.Common.Enum_Operation_Button.Delete)
                {
                    bool varRetValue = false;
                    varRetValue = objWS_MaterialManagement.Check_Item_IsMapped(Convert.ToInt32(ViewState["ItemID"]));

                    if (varRetValue == true)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }


                }
                else
                {
                    int varReturnValue = 0;
                    varReturnValue = objWS_MaterialManagement.MM_MItem_SavingValidations(Convert.ToInt32(hdfItemTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemTypeID.Value), BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtWeight.Text), hdfWeightUnitofMeasureID.Value, BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtVolume.Text), hdfVolumeUOMID.Value, Convert.ToBoolean(ViewState["ScreenInEditMode"]), Convert.ToInt32(hdfUnitofMeasureGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfUnitofMeasureGroupID.Value), Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true ? Convert.ToInt32((Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["ParentUOMGroupID"]) : Convert.ToInt32(hdfUnitofMeasureGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfUnitofMeasureGroupID.Value), Convert.ToInt32(hdfBaseUnitofMeasureID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBaseUnitofMeasureID.Value), Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true ? Convert.ToInt32((Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["BaseUOMID"]) : Convert.ToInt32(hdfBaseUnitofMeasureID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBaseUnitofMeasureID.Value), Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true ? Convert.ToInt32((Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["WeightUOMID"]) : Convert.ToInt32(hdfWeightUnitofMeasureID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWeightUnitofMeasureID.Value), Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true ? Convert.ToInt32((Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["VolumeUOMID"]) : Convert.ToInt32(hdfVolumeUOMID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfVolumeUOMID.Value), Convert.ToInt32(hdfNumberingSystemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfNumberingSystemID.Value), Convert.ToInt32(hdfItemCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryID.Value), Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true ? Convert.ToInt32((Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["ItemCategoryID"]) : Convert.ToInt32(hdfItemCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryID.Value), Convert.ToInt32(hdfItemGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemGroupID.Value), Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true ? Convert.ToInt32((Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["ItemGroupID"]) : Convert.ToInt32(hdfItemGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemGroupID.Value));

                    switch (varReturnValue)
                    {
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve:
                            {
                                ajxmngr.Alert((ViewState["MM_MItem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWeightUnitofMeasureCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen:
                            {
                                ajxmngr.Alert((ViewState["MM_MItem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtVolumeUOMCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen:
                            {
                                ajxmngr.Alert((ViewState["MM_MItem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen:
                            {
                                ajxmngr.Alert((ViewState["MM_MItem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWeight);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen:
                            {
                                ajxmngr.Alert((ViewState["MM_MItem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBaseUnitofMeasureCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen:
                            {
                                ajxmngr.Alert((ViewState["MM_MItem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWeightUnitofMeasureCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty:
                            {
                                ajxmngr.Alert((ViewState["MM_MItem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtVolumeUOMCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne:
                            {
                                ajxmngr.Alert((ViewState["MM_MItem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtUnitofMeasureGroupCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo:
                            {
                                ajxmngr.Alert((ViewState["MM_MItem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree:
                            {
                                ajxmngr.Alert((ViewState["MM_MItem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemGroupCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }

                    }
                    DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem)] as DataSet);
                    if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Material_Management), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem), Convert.ToInt32(ViewState["ItemID"]), 0, 0) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem)] = SQL_MyDataSet_MultiLanguage_Information;

                }

                //if (chkReorderLevelApplicable.Checked && (Convert.ToDecimal(txtSafetyStockandinDays.Text == "" ? "0" : txtSafetyStockandinDays.Text) == 0))
                //{
                //    ajxmngr.Alert("Please Provide Safety Stock (in Days)");
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSafetyStockandinDays);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            try
            {
                //*** Screen wise changes
                ViewState["ItemID"] = 0;
                chkDeactive.Enabled = false;
                hdfItemTypeID.Value = "";
                txtItemTypeCode.Text = "";
                txtItemType.Text = "";
                //txtItemTypeCode.ReadOnly = false;
                //imgbtntemType.Enabled = true;
                chkIsAsset.Checked = false;
                chkFIFOSystemAppliable.Checked = false;
                hdfNumberingSystemID.Value = "";
                txtNumberingType.Text = "";
                //chkIsAsset.Enabled = true;
                chkFIFOSystemAppliable.Checked = true;
                chkFIFOSystemAppliable.Enabled = true;
                chkShowConsumptionTrend.Checked = false;
                hdfWeightVolumeRelevant.Value = "";
                chkDeactive.Checked = false;

                hdfItemCategoryID.Value = "";
                txtItemCategoryCode.Text = "";
                txtItemCategory.Text = "";

                txtDescription.Text = "";
                txtItemCode.Text = "";
                txtLegacyCode.Text = "";
                txtInvoiceDescription.Text = "";

                txtItemGroupCode.Text = "";
                hdfItemGroupID.Value = "";
                txtItemGroup.Text = "";

                txtItemSubGroupCode.Text = "";
                hdfItemSubGroupID.Value = "";
                txtItemSubGroup.Text = "";

                txtSafetyStockandinDays.Text = "";

                txtItemAccountGroupCode.Text = "";
                txtItemAccountGroup.Text = "";
                hdfItemAccountGroupID.Value = "";

                txtUnitofMeasureGroupCode.Text = "";
                hdfUnitofMeasureGroupID.Value = "";
                txtUnitofMeasureGroup.Text = "";

                txtBaseUnitofMeasure.Text = "";
                txtBaseUnitofMeasureCode.Text = "";
                hdfBaseUnitofMeasureID.Value = "";
                txtTotalStock.Text = "";

                txtWeightUnitofMeasureCode.Text = "";
                txtWeightUOM.Text = "";
                hdfWeightUnitofMeasureID.Value = "";
                txtVolumeUOMCode.Text = "";
                txtVolumeUOM.Text = "";
                hdfVolumeUOMID.Value = "";
                txtVolume.Text = "";
                txtWeight.Text = "";


                txtPurchaseType.Text = "";
                cmbPurchaseType.SelectedValue = "0";
                txtOwnName.Text = "";
                cmbAttribute.SelectedValue = "0";
                cmbItemMapping.SelectedValue = "2";
                cmbItemStatus.SelectedValue = "0";
                cmbMaterialType.SelectedValue = "0";
                txtRemark.Text = "";
                //cmbLotSeriesControl.Text = "";
                hdfVolumeUOMDecimalAllowed.Value = "";
                hdfWeightUOMDecimalAllowed.Value = "";
                WeightDecimalAllowed();
                VolumeDecimalAllowed();

                ActivateWeightVolumeControls(false);
                hdfItemClassID.Value = "";
                //cmbCostingLevel.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtItemClassCode.Text = "";
                txtItemClassDescription.Text = "";
                //cmbBatchlevel.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                //cmbLotSeriesControl.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                //cmbLotNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                //cmbSerialNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                chkPreExist.Checked = false;
                lblClass.Font.Bold = false;

                txtItemClassCode.ReadOnly = true;
                imgItemClass.Enabled = false;

                //txtItemTypeCode.ReadOnly = false;
                //imgbtntemType.Enabled = true;

                ViewState["PhysicalFilePath"] = null;
                ViewState["VirtualPath"] = null;
                Myimg.Visible = false;
                fuBtnRemoveImg.Visible = false;
                rbiScanDocument.ImageUrl = DBNull.Value.ToString();
                rbiScanDocument.DataValue = ViewState["PhysicalFilePath"] as byte[];
                rbiScanDocument.DataBind();
                rbiScanDocument.Visible = false;

                txtBaseUnitofMeasureCode.ReadOnly = false;
                imgbtnBaseUOM.Enabled = true;
                chkReorderLevelApplicable.Checked = false;
                txtMRPPrice.Text = "";
                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";

                txtPartNo.Text = "";
                txtPacking.Text = "";
                txtBrand.Text = "";
                txtHSNcode.Text = "";
                chkMultipleBarcode.Checked = false;
                chkFIFOSystemAppliable.Checked = false;
                lnkbtnViewErrorDetails.Visible = false;
                chkShowConsumptionTrend.Checked = false;
                rbimgItemPhoto.ImageUrl = DBNull.Value.ToString();
                rbimgItemPhoto.DataValue = ViewState["ScanImage"] as byte[];
                rbimgItemPhoto.DataBind();
                rbimgItemPhoto.Visible = false;
                ActivateDeactivateRelatedButtons(false);

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["MM_MItem_DataAdapter"] = null;
                Session["MM_MItem_DataSet"] = null;
                ViewState["AutomaticNumberingSystem"] = false;
                ActivateRelatedButtons();
                Fill_Combo();
                cmbItemSubcategory.SelectedValue = "0";
                cmbSupplierName.SelectedValue = "0";
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem)] = null;
                //  Set_MultiLanguage_Attribute();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCode);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Fill_Combo

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbBatchlevel, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SoftwareSubcomponent_usage, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (byte)objLogin_Information.LoginLanguageID, (short)BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.Batch_Level, false, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbLotSeriesControl, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_item_lotserialcontrol, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCostingLevel, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SoftwareSubcomponent_usage, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (byte)objLogin_Information.LoginLanguageID, (short)BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.Costing_Level, false, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReportType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, (byte)objLogin_Information.LoginLanguageID, false);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSupplierName, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_Supplier, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbItemSubcategory, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemSubCategory, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbMaterialType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_MaterialType, BL_Common.Common.Enum_ComboListType.Clt_Boundid);

            cmbReportType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType);
            cmbCostingLevel.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany);
            cmbBatchlevel.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganization);
        }

        #endregion

        protected void imgbtntemType_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtItemTypeCode_TextChanged(sender, e);
        }

        protected void imgbtnItemCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtItemCode_TextChanged(sender, e);
        }

        protected void imgbtnItemGroup_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtItemGroupCode_TextChanged(sender, e);
        }

        protected void ImgbtnItemSubGroup_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtItemSubGroupCode_TextChanged(sender, e);
        }

        protected void imgbtnBaseUOM_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtBaseUnitofMeasureCode_TextChanged(sender, e);
        }

        protected void imgbtnWeightUOM_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtWeightUnitofMeasureCode_TextChanged(sender, e);
        }

        protected void imgBtnVolumeUOM_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtVolumeUOMCode_TextChanged(sender, e);
        }

        protected void imgBtnUOMGroup_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtUnitofMeasureGroupCode_TextChanged(sender, e);
        }

        protected void imgItemClass_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtItemClassCode_TextChanged(sender, e);
        }

        protected void imgItemAccountGroupCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtItemAccountGroupCode_TextChanged(sender, e);
        }

        protected void imgbtntemCategory_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtItemCategoryCode_TextChanged(sender, e);
        }
        //Search_Component

        //Search_Component
        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.One, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, txtItemCode, txtItemCode.ID, imgbtnItemCode.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType, txtItemTypeCode, txtItemTypeCode.ClientID, imgbtntemType.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemGroup, txtItemGroupCode, txtItemGroupCode.ID, imgbtnItemGroup.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination, txtItemAccountGroupCode, txtItemAccountGroupCode.ID, imgItemAccountGroupCode.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, txtItemClassCode, txtItemClassCode.ID, imgItemClass.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MUOMGroup, txtUnitofMeasureGroupCode, txtUnitofMeasureGroupCode.ID, imgBtnUOMGroup.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, txtBaseUnitofMeasureCode, txtBaseUnitofMeasureCode.ID, imgbtnBaseUOM.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, txtWeightUnitofMeasureCode, txtWeightUnitofMeasureCode.ID, imgbtnWeightUOM.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, txtVolumeUOMCode, txtVolumeUOMCode.ID, imgBtnVolumeUOM.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemCategory, txtItemCategoryCode, txtItemCategoryCode.ID, imgbtntemCategory.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemGroup, txtItemSubGroupCode, txtItemSubGroupCode.ID, imgbtnItemSubGroup.ID, "", 0, "");

        }

        //Search_Component

        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            if (!Page.IsPostBack)
            {
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                lnkbtnNext.Attributes.Add("onclick", "");
                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_MaterialManagement.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem);
                    ViewState["MM_MItem_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    // BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, hlnkHelp);
                    Set_Validator_Error_Message();
                    //BL_Common.Form_Common_Method.InsertPageContolLableInMultiLanguage(frmMItem, 5032, Convert.ToByte(BL_Common.Common.Enum_Auto_Common_Language.Arabic), "", "Metacube", "Common_i18N");
                    // BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmMItem);

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["ConfirmationPostBack"] = false;
                    ViewState["ItemID"] = 0;
                  
                    ActivateRelatedButtons();
                    Set_Operation_Button();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Fill_Combo();
                    ActivateWeightVolumeControls(false);
                    chkIsAsset.Checked = false;
                    chkFIFOSystemAppliable.Checked = false;
                    chkDeactive.Checked = false;
                    chkMultipleBarcode.Checked = true;
                    //fuBtnRemoveImg.Visible = false;
                    // Set_MultiLanguage_Attribute();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCode);
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    btnUpload.Attributes.Add("onclick", "Open_ImageDetailWindow(" + 0 + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem) + ")");
                    lnkbtnViewErrorDetails.Visible = false;
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_MaterialManagement = null;
                    objLogin_Information = null;
                }
            }
        }

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "MultiLanguageWindow", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.Material_Management) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem) + ",'" + ViewState["ItemID"].ToString() + "',0,0,true,0);", true);
        }

        private void ActivateRelatedButtons()
        {

            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                lnkbtnUploadDocument.Enabled = true;
                lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_ScanDocument('" + Convert.ToInt32(ViewState["ItemID"]) + "','" + Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType) + "'," + (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem + "," + 0 + ")");
            }
            else
            {
                lnkbtnUploadDocument.Enabled = false;
                lnkbtnUploadDocument.Attributes.Remove("OnClick");
            }
        }


        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                    string varItemCode;
                    int varError_Number = 0, varItemID;

                    try
                    {
                        //$$$ If Screen is in edit mode then update record
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            DataSet Sql_MyDataSet = new DataSet();
                            Sql_MyDataSet = (DataSet)Session["MM_MItem_DataSet"];
                            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];


                            //*** Screen wise changes for parameters
                            varError_Number = objWS_MaterialManagement.MM_MItem_Update(Convert.ToInt32(ViewState["ItemID"]),
                                Convert.ToInt32(hdfItemCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryID.Value),
                                txtItemCode.Text.Trim(), txtLegacyCode.Text.Trim(), txtDescription.Text.Trim(), txtInvoiceDescription.Text.Trim(),
                                Convert.ToInt32(hdfItemGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemGroupID.Value),
                                Convert.ToInt32(hdfBaseUnitofMeasureID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBaseUnitofMeasureID.Value),
                                Convert.ToDecimal(txtWeight.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtWeight.Text.Trim())),
                                Convert.ToInt32(hdfWeightUnitofMeasureID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWeightUnitofMeasureID.Value),
                                Convert.ToDecimal(txtVolume.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtVolume.Text.Trim())),
                                Convert.ToInt32(hdfVolumeUOMID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfVolumeUOMID.Value),
                                Convert.ToInt32(hdfUnitofMeasureGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfUnitofMeasureGroupID.Value),
                                Convert.ToInt32(hdfItemClassID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemClassID.Value),
                                txtPartNo.Text.Trim(), BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtPacking.Text.Trim()), txtBrand.Text.Trim(),
                                txtRemark.Text.Trim(),
                                chkHasAttributeDetail.Checked,
                                Convert.ToInt32(hdfItemAccountGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemAccountGroupID.Value),
                                Convert.ToInt16(cmbCostingLevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCostingLevel.SelectedValue),
                                0, Convert.ToInt16(cmbBatchlevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbBatchlevel.SelectedValue),
                                Convert.ToByte(cmbLotSeriesControl.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbLotSeriesControl.SelectedValue),
                                Convert.ToInt32(cmbLotNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbLotNumberingType.SelectedValue),
                                Convert.ToInt32(cmbSerialNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSerialNumberingType.SelectedValue),
                                Convert.ToInt32(cmbItemMapping.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbItemMapping.SelectedValue),
                                Convert.ToInt32(cmbAttribute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAttribute.SelectedValue),
                                Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]), chkIsAsset.Checked, chkMultipleBarcode.Checked, txtHSNcode.Text.Trim(),
                                chkReorderLevelApplicable.Checked,
                                Convert.ToDecimal(txtMRPPrice.Text == "" ? "0" : txtMRPPrice.Text), ViewState["ScanImage"] as byte[],
                                Convert.ToDecimal(txtSafetyStockandinDays.Text == "" ? "0" : txtSafetyStockandinDays.Text),
                                Convert.ToInt32(hdfItemSubGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemSubGroupID.Value),
                                chkFIFOSystemAppliable.Checked, Convert.ToString(cmbPurchaseType.SelectedItem.Text.Trim()), Convert.ToInt32(cmbSupplierName.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSupplierName.SelectedValue), Convert.ToString(cmbItemSubcategory.SelectedItem == null ? "" : cmbItemSubcategory.SelectedItem.Text.Trim()), txtOwnName.Text.Trim(),
                                 chkShowConsumptionTrend.Checked,
                                  Convert.ToString(ViewState["PhysicalFilePath"]),
                                    Convert.ToString(ViewState["VirtualPath"]), chkDeactive.Checked,
                                    Convert.ToInt32(hdfItemTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemTypeID.Value),
                                ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem)] as DataSet).Copy())
                                , cmbItemStatus.SelectedItem.Text,
                                Convert.ToInt32(cmbMaterialType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbMaterialType.SelectedValue));//Convert.ToInt32(hdfDivisionID.Value.Trim())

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
                                    Clear_Page_Control();
                                    Set_Operation_Button();

                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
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
                            varError_Number = objWS_MaterialManagement.MM_MItem_Insert(
                                Convert.ToInt32(hdfItemTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemTypeID.Value),
                                Convert.ToInt32(hdfNumberingSystemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfNumberingSystemID.Value),
                                txtItemCode.Text.Trim(),
                                txtLegacyCode.Text.Trim(),
                                txtDescription.Text.Trim(),
                                txtInvoiceDescription.Text.Trim(),
                                Convert.ToInt32(hdfItemGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemGroupID.Value),
                                Convert.ToInt32(hdfItemCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryID.Value),
                                Convert.ToInt32(hdfBaseUnitofMeasureID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBaseUnitofMeasureID.Value),
                                Convert.ToDecimal(txtWeight.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtWeight.Text.Trim())),
                                Convert.ToInt32(hdfWeightUnitofMeasureID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWeightUnitofMeasureID.Value),
                                Convert.ToDecimal(txtVolume.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtVolume.Text.Trim())),
                                Convert.ToInt32(hdfVolumeUOMID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfVolumeUOMID.Value),
                                Convert.ToInt32(hdfUnitofMeasureGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfUnitofMeasureGroupID.Value),
                                Convert.ToInt32(hdfItemClassID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemClassID.Value),
                                txtPartNo.Text.Trim(), BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtPacking.Text.Trim()), txtBrand.Text.Trim(),
                                txtRemark.Text.Trim(),
                                chkHasAttributeDetail.Checked,
                                Convert.ToInt32(hdfItemAccountGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemAccountGroupID.Value),
                                Convert.ToInt16(cmbCostingLevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCostingLevel.SelectedValue),
                                0, Convert.ToInt16(cmbBatchlevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbBatchlevel.SelectedValue),
                                Convert.ToByte(cmbLotSeriesControl.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbLotSeriesControl.SelectedValue),
                                Convert.ToInt32(cmbLotNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbLotNumberingType.SelectedValue),
                                Convert.ToInt32(cmbSerialNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSerialNumberingType.SelectedValue),
                                Convert.ToInt32(cmbItemMapping.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbItemMapping.SelectedValue),
                                Convert.ToInt32(cmbAttribute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAttribute.SelectedValue),
                                Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]), chkIsAsset.Checked, chkMultipleBarcode.Checked, txtHSNcode.Text.Trim(),
                                chkReorderLevelApplicable.Checked, Convert.ToDecimal(txtMRPPrice.Text == "" ? "0" : txtMRPPrice.Text), ViewState["ScanImage"] as byte[],
                                Convert.ToInt32(hdfItemSubGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemSubGroupID.Value),
                                ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem)] as DataSet).Copy()),
                                out varItemCode, out varItemID,
                                Convert.ToDecimal(txtSafetyStockandinDays.Text == "" ? "0" : txtSafetyStockandinDays.Text),
                                chkFIFOSystemAppliable.Checked, Convert.ToString(cmbPurchaseType.SelectedItem.Text.Trim()), Convert.ToInt32(cmbSupplierName.SelectedValue == "" ? "0" : cmbSupplierName.SelectedValue),
                                Convert.ToString(cmbItemSubcategory.SelectedItem == null ? "" : cmbItemSubcategory.SelectedItem.Text.Trim()), txtOwnName.Text.Trim(),
                               chkShowConsumptionTrend.Checked, cmbItemStatus.SelectedItem.Text,
                               Convert.ToInt32(cmbMaterialType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbMaterialType.SelectedValue));//,Convert.ToInt32(hdfDivisionID.Value.Trim())

                            //$$$ If insert into database is sucessful
                            if (varError_Number == 0)
                            {
                                ViewState["Code"] = varItemCode;
                                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Additional_Info]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                                ViewState["ConfirmationPostBack_Save"] = true;
                                return;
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
                    catch (Exception ex)
                    {
                        //$$$ If Screen is in edit mode
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            ajxmngr.Alert(ex.Message);
                            //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                        }
                        //$$$ If Screen is in insert mode
                        else
                        {
                            ajxmngr.Alert(ex.Message);
                            //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                        }
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                        ViewState["ConfirmationPostBack_Save"] = false;
                    }
                    finally
                    {
                        objWS_MaterialManagement = null;
                    }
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
                    SearchResult = objWS_MaterialManagement.MM_MItem_Search(0, txtItemCode.Text.Trim(), "", "", 0, "", 0, 0, 0, 0, 0, 0, "", "", "", "", 0, 0, 0, 0, 0, 0, out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                //Search_Component
                else
                {
                    SearchResult = objWS_MaterialManagement.MM_MItem_Search(Convert.ToInt32(hdfItemTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemTypeID.Value), txtItemCode.Text.Trim(), txtLegacyCode.Text.Trim(), txtDescription.Text.Trim(),
                                        Convert.ToInt32(hdfItemCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryID.Value), txtInvoiceDescription.Text.Trim(), Convert.ToInt32(hdfItemGroupID.Value.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemGroupID.Value.Trim()),
                                        Convert.ToInt32(hdfBaseUnitofMeasureID.Value.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBaseUnitofMeasureID.Value.Trim()),
                                        Convert.ToInt32(hdfWeightUnitofMeasureID.Value.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWeightUnitofMeasureID.Value.Trim()), Convert.ToInt32(hdfVolumeUOMID.Value.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfVolumeUOMID.Value.Trim()),
                                        Convert.ToInt32(hdfUnitofMeasureGroupID.Value.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfUnitofMeasureGroupID.Value.Trim()), Convert.ToInt32(hdfItemClassID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemClassID.Value), txtPartNo.Text.Trim(), BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtPacking.Text.Trim()), txtBrand.Text.Trim(), txtRemark.Text.Trim(),
                                        Convert.ToInt32(hdfItemAccountGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemAccountGroupID.Value), Convert.ToInt16(cmbCostingLevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCostingLevel.SelectedValue),
                                        Convert.ToInt16(cmbBatchlevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbBatchlevel.SelectedValue), Convert.ToByte(cmbLotSeriesControl.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbLotSeriesControl.SelectedValue),
                                        Convert.ToInt32(cmbLotNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbLotNumberingType.SelectedValue), Convert.ToInt32(cmbSerialNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSerialNumberingType.SelectedValue), out Sql_MyDataSet, out SQL_MyDataAdapter);
                }

                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["MM_MItem_DataSet"] = Sql_MyDataSet;
                    Session["MM_MItem_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();
                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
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
                objWS_MaterialManagement = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();
            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_mm_MItem_Information.rpt"));
            if (objWS_Report.MM_MItem_Information(Session, this, myReportDocument, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, Convert.ToByte(cmbReportType.SelectedValue), Convert.ToByte(cmbReportType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_MM_ReportType.Login_Company_Wise) ? true : false, (ViewState["MM_MItem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                return;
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
                //if (chkPreExist.Checked == true)
                //{
                //    ajxmngr.Alert((ViewState["MM_MItem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                //    return;
                //}
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                int varError_Number = 0;
                DataSet Sql_MyDataSet = new DataSet();

                try
                {
                    if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        Sql_MyDataSet = (DataSet)Session["MM_MItem_DataSet"];
                        pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                        int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows.Count;
                        int varDeleteditemID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["itemID"]; ;

                        //$$$ If delete from dataset is successful
                        if (Delete_From_DataSet(Sql_MyDataSet))
                        {
                            //*** Screen wise changes for parameter
                            varError_Number = objWS_MaterialManagement.MM_MItem_Delete(varDeleteditemID);

                            //$$$ If delete from database is successful
                            if (varError_Number == 0)
                            {
                                Sql_MyDataSet.AcceptChanges();
                                Session["MM_MItem_DataSet"] = Sql_MyDataSet;

                                //$$$ If only one record was present and that was deleted suceessfully.
                                if ((varTotalCount == 1) && (pvarDataSet_RowCounter == BL_Common.Common.Const_On_First_Record))
                                {
                                    Clear_Page_Control();
                                    Set_Operation_Button();
                                }
                                //$$$ If last record was deleted and that was deleted suceessfully.
                                else
                                {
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
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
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
                catch (Exception ex)
                {
                    Sql_MyDataSet.RejectChanges();
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                }
                finally
                {
                    objWS_MaterialManagement = null;
                    Sql_MyDataSet = null;

                }
            }
        }

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);
                Set_Control_Value_From_DataSet();
                Set_Navigate_Button();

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
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] + 1);
                Set_Control_Value_From_DataSet();
                Set_Navigate_Button();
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
                Sql_MyDataSet = (DataSet)Session["MM_MItem_DataSet"];
                varMoveToRecordCounter = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtRecord.Text)) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows.Count) && ((varMoveToRecordCounter) >= 0))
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
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnGo);
            }
            finally
            {
                Sql_MyDataSet = null;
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
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["MM_MItem_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["MM_MItem_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem].Rows.Count)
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
                    }

                }
                //$$$ If Screen in insert mode
                else
                {
                    Clear_Page_Control();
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

        #region Text changed code

        protected void txtItemTypeCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType, txtItemTypeCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemTypeCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfItemTypeID.Value = My_DataRow["ID"].ToString();
            txtItemTypeCode.Text = My_DataRow["Code"].ToString();
            txtItemType.Text = My_DataRow["Description"].ToString();
            txtNumberingType.Text = My_DataRow["NumberingSystem"].ToString();
            hdfNumberingSystemID.Value = My_DataRow["NumberingSystemID"].ToString();
            hdfWeightVolumeRelevant.Value = My_DataRow["WeightVolumeRelevant"].ToString();

            hdfItemCategoryID.Value = My_DataRow["ItemCategoryID"].ToString();
            txtItemCategoryCode.Text = My_DataRow["ItemCategoryCode"].ToString();
            txtItemCategory.Text = My_DataRow["ItemCategory"].ToString();

            hdfItemClassID.Value = My_DataRow["ClassManagementID"].ToString();
            txtItemClassCode.Text = My_DataRow["ItemClassCode"].ToString();
            txtItemClassDescription.Text = My_DataRow["ItemClass"].ToString();

            if (Convert.ToInt32(hdfItemTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemTypeID.Value) != 0)
            {
                ActivateWeightVolumeControls(Convert.ToBoolean(hdfWeightVolumeRelevant.Value == "" ? false.ToString() : hdfWeightVolumeRelevant.Value));
                if (Convert.ToInt32(hdfItemCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryID.Value) != 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCode);
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCode);
            }
        }


        private void ActivateWeightVolumeControls(bool varWeightVolumeRelevant)
        {
            if (varWeightVolumeRelevant == false)
            {
                txtWeight.Enabled = true;
                txtVolume.Enabled = false;
                txtWeightUnitofMeasureCode.Enabled = false;
                imgbtnWeightUOM.Enabled = false;
                txtVolumeUOMCode.Enabled = false;
                imgBtnVolumeUOM.Enabled = false;
                txtVolume.Text = "";
                txtWeight.Text = "";
                txtWeightUnitofMeasureCode.Text = "";
                txtVolumeUOMCode.Text = "";
                txtVolumeUOMCode.Text = "";
                txtVolumeUOM.Text = "";
            }
            else
            {
                txtWeight.Enabled = true;
                txtVolume.Enabled = true;
                txtWeightUnitofMeasureCode.Enabled = true;
                imgbtnWeightUOM.Enabled = true;
                txtVolumeUOMCode.Enabled = true;
                imgBtnVolumeUOM.Enabled = true;
            }

            if (Convert.ToInt32(hdfNumberingSystemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfNumberingSystemID.Value) != 0)
            {
                if (Convert.ToInt32(hdfNumberingSystemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfNumberingSystemID.Value) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))
                {
                    ViewState["AutomaticNumberingSystem"] = false;
                    rqfvItemCode.Enabled = true;

                }
                else
                {
                    ViewState["AutomaticNumberingSystem"] = true;
                    rqfvItemCode.Enabled = false;

                }
            }
            else
            {
                ViewState["AutomaticNumberingSystem"] = false;
                rqfvItemCode.Enabled = true;
            }
        }

        protected void txtDescription_TextChanged(object sender, EventArgs e)
        {
            if (txtInvoiceDescription.Text == "")
            {
                txtInvoiceDescription.Text = txtDescription.Text;
            }

            if (txtDescription.Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemGroupCode);
            }
        }

        protected void txtItemGroupCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemGroup, txtItemGroupCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemGroupCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfItemGroupID.Value = My_DataRow["ID"].ToString();
            txtItemGroupCode.Text = My_DataRow["Code"].ToString();
            txtItemGroup.Text = My_DataRow["Description"].ToString();
            if (My_DataRow["Code"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemSubGroupCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemGroupCode);
            }
        }


        protected void txtBaseUnitofMeasureCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, txtBaseUnitofMeasureCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtBaseUnitofMeasureCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfBaseUnitofMeasureID.Value = My_DataRow["ID"].ToString();
            txtBaseUnitofMeasureCode.Text = My_DataRow["Code"].ToString();
            txtBaseUnitofMeasure.Text = My_DataRow["Description"].ToString();
            if (My_DataRow["Code"].ToString() != "")
            {
                if (txtWeightUnitofMeasureCode.Enabled == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWeightUnitofMeasureCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPartNo);
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBaseUnitofMeasureCode);
            }
        }

        protected void txtWeightUnitofMeasureCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, txtWeightUnitofMeasureCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtWeightUnitofMeasureCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfWeightUnitofMeasureID.Value = My_DataRow["ID"].ToString();
            txtWeightUnitofMeasureCode.Text = My_DataRow["Code"].ToString();
            txtWeightUOM.Text = My_DataRow["Description"].ToString();
            hdfWeightUOMDecimalAllowed.Value = My_DataRow["DecimalAllowed"].ToString();

            if (My_DataRow["Code"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWeight);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWeightUnitofMeasureCode);
            }
            WeightDecimalAllowed();

        }
        private void WeightDecimalAllowed()
        {
            if (Convert.ToInt32(hdfWeightUnitofMeasureID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWeightUnitofMeasureID.Value) != 0)
            {
                rqfvWeight.Enabled = true;
                lblWeight.Font.Bold = true;

                if ((hdfWeightUOMDecimalAllowed.Value == "" ? false : Convert.ToBoolean(hdfWeightUOMDecimalAllowed.Value)) == false)
                {
                    Page page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "AllowDecimal", "AllowDecimal(false ,'" + txtWeight.ID + "',event);", true);
                    txtWeight.Attributes.Remove("onkeypress");
                    txtWeight.Attributes.Add("onkeypress", "AllowDecimal1(false,this,event,0)");

                }
                else
                {
                    Page page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "AllowDecimal", "AllowDecimal(true ,'" + txtWeight.ID + "',event);", true);
                    txtWeight.Attributes.Remove("onkeypress");
                    txtWeight.Attributes.Add("onkeypress", "AllowDecimal1(true,this,event,2)");
                }
            }
            else
            {
                lblWeight.Font.Bold = false;
                rqfvWeight.Enabled = false;
            }
        }

        private void VolumeDecimalAllowed()
        {
            if (Convert.ToInt32(hdfVolumeUOMID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfVolumeUOMID.Value) != 0)
            {
                rqfvVolume.Enabled = true;
                lblVolume.Font.Bold = true;

                if ((hdfVolumeUOMDecimalAllowed.Value == "" ? false : Convert.ToBoolean(hdfVolumeUOMDecimalAllowed.Value)) == false)
                {
                    Page page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "AllowDecimal", "AllowDecimal(false ,'" + txtVolume.ID + "',event);", true);
                    txtVolume.Attributes.Remove("onkeypress");
                    txtVolume.Attributes.Add("onkeypress", "AllowDecimal1(false,this,event,0)");

                    //txtVolume.NumberFormat.KeepNotRoundedValue = false;
                    //txtVolume.NumberFormat.KeepTrailingZerosOnFocus = false;
                    //txtVolume.NumberFormat.AllowRounding = true;
                    //txtVolume.NumberFormat.GroupSeparator = "";
                    //txtVolume.NumberFormat.DecimalDigits = 0;
                }
                else
                {
                    Page page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "AllowDecimal", "AllowDecimal(true ,'" + txtVolume.ID + "',event);", true);
                    txtVolume.Attributes.Remove("onkeypress");
                    txtVolume.Attributes.Add("onkeypress", "AllowDecimal1(true,this,event,2)");

                    //txtVolume.NumberFormat.DecimalDigits = 2;
                    //txtVolume.NumberFormat.KeepNotRoundedValue = true;
                    //txtVolume.NumberFormat.KeepTrailingZerosOnFocus = true;
                    //txtVolume.NumberFormat.AllowRounding = true;
                    //txtVolume.NumberFormat.GroupSeparator = ".";
                }
            }
            else
            {
                lblVolume.Font.Bold = false;
                rqfvVolume.Enabled = false;
            }
        }

        protected void txtVolumeUOMCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, txtVolumeUOMCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtVolumeUOMCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfVolumeUOMID.Value = My_DataRow["ID"].ToString();
            txtVolumeUOMCode.Text = My_DataRow["Code"].ToString();
            txtVolumeUOM.Text = My_DataRow["Description"].ToString();
            hdfVolumeUOMDecimalAllowed.Value = My_DataRow["DecimalAllowed"].ToString();

            if (My_DataRow["Code"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtVolume);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtVolumeUOMCode);
            }
            VolumeDecimalAllowed();
        }

        protected void txtUnitofMeasureGroupCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MUOMGroup, txtUnitofMeasureGroupCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtUnitofMeasureGroupCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfUnitofMeasureGroupID.Value = My_DataRow["ID"].ToString();
            txtUnitofMeasureGroupCode.Text = My_DataRow["Code"].ToString();
            txtUnitofMeasureGroup.Text = My_DataRow["Description"].ToString();
            if (My_DataRow["Code"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBaseUnitofMeasureCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtUnitofMeasureGroupCode);
            }
        }


        //Search_Component
        protected void txtItemCode_TextChanged(object sender, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["ImageButtonClicked"]) == true)
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, txtItemCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemCode.ID, out My_DataRow);
                ViewState["ImageButtonClicked"] = false;
                if (My_DataRow["Code"].ToString() != "")
                {
                    ViewState["Search_From_TextChange"] = true;
                    btnSearch_Click(sender, e);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
            }
        }


        protected void txtItemAccountGroupCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination, txtItemAccountGroupCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemAccountGroupCode.ID, out My_DataRow, txtItemAccountGroupCode.Text.Trim(), false, false, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
            ViewState["ImageButtonClicked"] = false;
            hdfItemAccountGroupID.Value = My_DataRow["ID"].ToString();
            txtItemAccountGroupCode.Text = My_DataRow["Code"].ToString();
            txtItemAccountGroup.Text = My_DataRow["Description"].ToString();
            if (My_DataRow["Code"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtUnitofMeasureGroupCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemAccountGroupCode);
            }
        }
        protected void txtItemCategoryCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemCategory, txtItemCategoryCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemCategoryCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfItemCategoryID.Value = My_DataRow["ID"].ToString();
            txtItemCategoryCode.Text = My_DataRow["Code"].ToString();
            txtItemCategory.Text = My_DataRow["Description"].ToString();
            if (My_DataRow["Code"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCode);
            }
        }

        #endregion

        private void SetBachLevel()
        {
            if (cmbBatchlevel.SelectedValue == Convert.ToString((short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit) || cmbBatchlevel.SelectedValue == Convert.ToString((short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany))
            {
                cmbLotSeriesControl.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbLotNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbSerialNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbLotNumberingType.Enabled = false;
                cmbLotSeriesControl.Enabled = false;
                cmbSerialNumberingType.Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemClassCode);
            }
            else
            {
                cmbLotSeriesControl.Enabled = true;
                cmbLotNumberingType.Enabled = true;
                cmbSerialNumberingType.Enabled = true;
            }
        }
        protected void cmbBatchlevel_SelectedIndexChanged(object sender, EventArgs e)
        {
            SetBachLevel();
        }

        protected void cmbLotSeriesControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            SetControls();
        }

        private void SetLinkButton(byte varSituationID)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            bool varReturnValue = false;
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            //2 for Purchase, 3 for sales 
            if (varSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Two))
            {
                varReturnValue = objWS_MaterialManagement.Check_MM_MItem(Convert.ToInt32(ViewState["ItemID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ItemID"].ToString()), objLogin_Information.LoginReferenceID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginWarehouseID, Convert.ToDateTime(objLogin_Information.NullDate), Convert.ToByte(BL_Common.Common.Enum_SituationID.Two), Convert.ToByte(BL_Common.Common.Enum_SituationID.Three));
                if (varReturnValue)
                {
                    lnkbtnItemReorderConfiguration.Enabled = varReturnValue;
                }
                else
                {
                    lnkbtnItemReorderConfiguration.Enabled = varReturnValue;
                    lnkbtnItemReorderConfiguration.Attributes.Remove("OnClick");
                }
                if (chkReorderLevelApplicable.Checked == true)
                {
                    lnkbtnItemReorderConfiguration.Enabled = true;
                }
                else
                {
                    lnkbtnItemReorderConfiguration.Enabled = false;
                    lnkbtnItemReorderConfiguration.Attributes.Remove("OnClick");
                }
            }
            else if (varSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Three))
            {
                varReturnValue = objWS_MaterialManagement.Check_MM_MItem(Convert.ToInt32(ViewState["ItemID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ItemID"].ToString()), objLogin_Information.LoginReferenceID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginWarehouseID, Convert.ToDateTime(objLogin_Information.NullDate), Convert.ToByte(BL_Common.Common.Enum_SituationID.Three), Convert.ToByte(BL_Common.Common.Enum_SituationID.Three));
                if (varReturnValue)
                {
                    lnkbtnSalesInformation.Enabled = varReturnValue;
                }
                else
                {
                    lnkbtnSalesInformation.Enabled = varReturnValue;
                    lnkbtnSalesInformation.Attributes.Remove("OnClick");
                }
            }

        }

        private void SetControls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToByte(cmbLotSeriesControl.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_MM_mitem_lotserialcontrol.LotAndSerialControl))
            {
                cmbLotNumberingType.Enabled = true;
                cmbSerialNumberingType.Enabled = true;


            }
            else if (Convert.ToByte(cmbLotSeriesControl.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_MM_mitem_lotserialcontrol.LotControl))
            {
                cmbLotNumberingType.Enabled = true;
                cmbSerialNumberingType.Enabled = false;

            }
            else if (Convert.ToByte(cmbLotSeriesControl.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_MM_mitem_lotserialcontrol.SerialControl))
            {
                cmbLotNumberingType.Enabled = false;
                cmbSerialNumberingType.Enabled = true;

            }
            else
            {
                cmbLotNumberingType.Enabled = false;
                cmbSerialNumberingType.Enabled = false;
            }

            if (cmbBatchlevel.SelectedValue == Convert.ToString((short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganization) && Convert.ToByte(cmbLotSeriesControl.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_MM_mitem_lotserialcontrol.LotAndSerialControl))
            {
                cmbLotNumberingType.Items.Clear();
                cmbSerialNumberingType.Items.Clear();
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbLotNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_OrganizationLotNumber, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, 0, 0, 0, true, true);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSerialNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_OrganizationSerialNumber, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, 0, 0, 0, true, true);
            }

            else if (cmbBatchlevel.SelectedValue == Convert.ToString((short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganization) && Convert.ToByte(cmbLotSeriesControl.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_MM_mitem_lotserialcontrol.LotControl))
            {
                cmbLotNumberingType.Items.Clear();
                cmbSerialNumberingType.Items.Clear();
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbLotNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_OrganizationLotNumber, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, 0, 0, 0, true, true);
            }

            else if (cmbBatchlevel.SelectedValue == Convert.ToString((short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganization) && Convert.ToByte(cmbLotSeriesControl.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_MM_mitem_lotserialcontrol.SerialControl))
            {
                cmbLotNumberingType.Items.Clear();
                cmbSerialNumberingType.Items.Clear();
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSerialNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_OrganizationSerialNumber, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, 0, 0, 0, true, true);
            }

            if (cmbBatchlevel.SelectedValue == Convert.ToString((short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany) && Convert.ToByte(cmbLotSeriesControl.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_MM_mitem_lotserialcontrol.LotAndSerialControl))
            {
                cmbLotNumberingType.Items.Clear();
                cmbSerialNumberingType.Items.Clear();
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbLotNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_CompanyLotNumber, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, 0, 0, 0, true, true);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSerialNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_CompanySerialNumber, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, 0, 0, 0, true, true);
            }

            else if (cmbBatchlevel.SelectedValue == Convert.ToString((short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany) && Convert.ToByte(cmbLotSeriesControl.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_MM_mitem_lotserialcontrol.LotControl))
            {
                cmbLotNumberingType.Items.Clear();
                cmbSerialNumberingType.Items.Clear();
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbLotNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_CompanyLotNumber, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, 0, 0, 0, true, true);
            }

            else if (cmbBatchlevel.SelectedValue == Convert.ToString((short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany) && Convert.ToByte(cmbLotSeriesControl.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_MM_mitem_lotserialcontrol.SerialControl))
            {
                cmbLotNumberingType.Items.Clear();
                cmbSerialNumberingType.Items.Clear();
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSerialNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_CompanySerialNumber, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, 0, 0, 0, true, true);
            }
        }

        private void SetRelatedButtonsAttributes()
        {
            lnkbtnCompanyConfiguration.Attributes.Add("OnClick", "Open_Item_CompanyConfigurationWindow(" + ViewState["ItemID"] + " ,'" + Server.UrlEncode(txtItemCode.Text).Replace("'", "\\'") + "','" + Server.UrlEncode(txtDescription.Text).Replace("'", "\\'") + "')");
            lnkbtnItemConfiguration.Attributes.Add("OnClick", "Open_Item_Configuration(" + ViewState["ItemID"] + " ,'" + Server.UrlEncode(txtItemCode.Text).Replace("'", "\\'") + "','" + Server.UrlEncode(txtDescription.Text).Replace("'", "\\'") + "')");
            lnkbtnItemReorderConfiguration.Attributes.Add("OnClick", "Open_Item_ReorderConfiguration(" + ViewState["ItemID"] + " ,'" + Server.UrlEncode(txtItemCode.Text).Replace("'", "\\'") + "','" + Server.UrlEncode(txtDescription.Text).Replace("'", "\\'") + "')");
            lnkbtnOUConfiguration.Attributes.Add("OnClick", "Open_Item_OrganizationUnitConfigurationWindow(" + ViewState["ItemID"] + " ,'" + Server.UrlEncode(txtItemCode.Text).Replace("'", "\\'") + "','" + Server.UrlEncode(txtDescription.Text).Replace("'", "\\'") + "','" + hdfItemTypeID.Value + "','" + Server.UrlEncode(txtItemTypeCode.Text).Replace("'", "\\'") + "','" + Server.UrlEncode(txtItemType.Text).Replace("'", "\\'") + "')");
            if (chkHasAttributeDetail.Checked == true)
            {
                lnkbtnItemAttribute.Attributes.Add("OnClick", "Open_Item_AttributeDetailWindow(" + ViewState["ItemID"] + " ,'" + Server.UrlEncode(txtItemCode.Text).Replace("'", "\\'") + "','" + Server.UrlEncode(txtDescription.Text).Replace("'", "\\'") + "')");
            }

            lnkbtnSalesInformation.Attributes.Add("OnClick", "Open_Item_SalesInformationWindow(" + ViewState["ItemID"] + " ,'" + Server.UrlEncode(txtItemCode.Text).Replace("'", "\\'") + "','" + Server.UrlEncode(txtDescription.Text).Replace("'", "\\'") + "','" + hdfBaseUnitofMeasureID.Value + "','" + Server.UrlEncode(txtBaseUnitofMeasureCode.Text).Replace("'", "\\'") + "','" + Server.UrlEncode(txtBaseUnitofMeasure.Text).Replace("'", "\\'") + "')");
            lnkbtnPurchasingdata.Attributes.Add("OnClick", "Open_Item_PurchasingInformationWindow(" + ViewState["ItemID"] + " ,'" + Server.UrlEncode(txtItemCode.Text).Replace("'", "\\'") + "','" + Server.UrlEncode(txtDescription.Text).Replace("'", "\\'") + "','" + Server.UrlEncode(txtBaseUnitofMeasure.Text).Replace("'", "\\'") + "')");
            lnkbtnWarehouseManagementInformation.Attributes.Add("OnClick", "Open_Item_WarehouseManagementInformationWindow()");
            lnkbtnConsumption.Attributes.Add("OnClick", "Open_Item_ConsumptionWindow(" + ViewState["ItemID"] + " ,'" + Server.UrlEncode(txtItemCode.Text).Replace("'", "\\'") + "','" + Server.UrlEncode(txtDescription.Text).Replace("'", "\\'") + "')");
            lnkbtnInquireStock.Attributes.Add("OnClick", "Open_Item_InquireStockWindow(" + ViewState["ItemID"] + " ,'" + Server.UrlEncode(txtItemCode.Text).Replace("'", "\\'") + "','" + Server.UrlEncode(txtDescription.Text).Replace("'", "\\'") + "')");
            lnkbtnItemInherit.Attributes.Add("OnClick", "Open_Item_InheritWindow(" + ViewState["ItemID"] + " ,'" + Server.UrlEncode(txtItemCode.Text).Replace("'", "\\'") + "','" + Server.UrlEncode(txtDescription.Text).Replace("'", "\\'") + "')");
            lnkbtnItemLocking.Attributes.Add("OnClick", "Open_Item_Locking(" + ViewState["ItemID"] + " ,'" + Server.UrlEncode(txtItemCode.Text).Replace("'", "\\'") + "','" + Server.UrlEncode(txtDescription.Text).Replace("'", "\\'") + "')");
            lnkbtnItemAvailibilityRule.Attributes.Add("OnClick", "Open_Common_AvailiblityRule(" + ViewState["ItemID"] + " ,'" + Server.UrlEncode(txtItemCode.Text).Replace("'", "\\'") + "','" + Server.UrlEncode(txtDescription.Text).Replace("'", "\\'") + "'," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem) + ")");
            string pattern = "[\\~#%&*{}/:<>?|\"-]";
            string replacement = "-";
            Regex regEx = new Regex(pattern);
            string varItemCode = Regex.Replace(regEx.Replace(txtItemCode.Text.Trim(), replacement), @"\s+", " ");
            lnkbtnUploadDocuments.Attributes.Add("OnClick", "Open_PP_TDocuments(" + Convert.ToInt32(ViewState["ItemID"]) + " ,'" + Server.UrlEncode(varItemCode).Replace("'", "\\'") + "','" + Server.UrlEncode(txtDescription.Text).Replace("'", "\\'") + "','" + (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem + "','" + Convert.ToString(Path.GetFileNameWithoutExtension(Page.AppRelativeVirtualPath)) + "','" + Convert.ToString(Guid.NewGuid()) + "')");

            ActivateDeactivateRelatedButtons(true);
        }

        private void ActivateDeactivateRelatedButtons(bool varActivate)
        {
            if (varActivate == true)
            {
                lnkbtnCompanyConfiguration.Enabled = true;
                lnkbtnItemConfiguration.Enabled = true;
                lnkbtnItemReorderConfiguration.Enabled = true;
                lnkbtnOUConfiguration.Enabled = true;
                lnkbtnItemAttribute.Enabled = true;
                lnkbtnSalesInformation.Enabled = true;
                lnkbtnPurchasingdata.Enabled = true;
                lnkbtnWarehouseManagementInformation.Enabled = true;
                lnkbtnConsumption.Enabled = true;
                string varUrl = "";
                short varSoftwareSubComponentID = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem_InquireStock);
                BL_Common.Form_Common_Method.Search_Auto_menuitem_url_Information(Session, ref varSoftwareSubComponentID, ref varUrl);

                if (varUrl != "")
                {
                    lnkbtnInquireStock.Enabled = true;
                }
                else
                {
                    lnkbtnInquireStock.Enabled = false;
                    lnkbtnInquireStock.Attributes.Remove("OnClick");

                }

                lnkbtnItemInherit.Enabled = true;
                lnkbtnItemLocking.Enabled = true;
                lnkbtnProcessMapping.Enabled = true;
                lnkbtnItemAvailibilityRule.Enabled = true;
                lnkbtnItemTaxMapping.Enabled = true;
                lnkbtnItemConfigurationNew.Enabled = true;
                lnkbtnUploadDocuments.Enabled = true;
               
            }
            else
            {
                lnkbtnCompanyConfiguration.Attributes.Remove("OnClick");
                lnkbtnItemConfiguration.Attributes.Remove("OnClick");
                lnkbtnItemReorderConfiguration.Attributes.Remove("OnClick");
                lnkbtnOUConfiguration.Attributes.Remove("OnClick");
                lnkbtnItemAttribute.Attributes.Remove("OnClick");
                lnkbtnSalesInformation.Attributes.Remove("OnClick");
                lnkbtnPurchasingdata.Attributes.Remove("OnClick");
                lnkbtnWarehouseManagementInformation.Attributes.Remove("OnClick");
                lnkbtnConsumption.Attributes.Remove("OnClick");
                lnkbtnInquireStock.Attributes.Remove("OnClick");
                lnkbtnItemInherit.Attributes.Remove("OnClick");
                lnkbtnItemLocking.Attributes.Remove("OnClick");
                lnkbtnItemAvailibilityRule.Attributes.Remove("OnClick");
                lnkbtnUploadDocuments.Attributes.Remove("OnClick");
                lnkbtnCompanyConfiguration.Enabled = false;
                lnkbtnItemConfiguration.Enabled = false;
                lnkbtnItemReorderConfiguration.Enabled = false;
                lnkbtnOUConfiguration.Enabled = false;
                lnkbtnItemAttribute.Enabled = false;
                lnkbtnSalesInformation.Enabled = false;
                lnkbtnPurchasingdata.Enabled = false;
                lnkbtnWarehouseManagementInformation.Enabled = false;
                lnkbtnConsumption.Enabled = false;
                lnkbtnInquireStock.Enabled = false;
                lnkbtnItemInherit.Enabled = false;
                lnkbtnItemLocking.Enabled = false;
                lnkbtnProcessMapping.Enabled = false;
                lnkbtnItemAvailibilityRule.Enabled = false;
                lnkbtnItemTaxMapping.Enabled = false;
                lnkbtnItemConfigurationNew.Enabled = false;
                lnkbtnUploadDocuments.Enabled = false;
            }
        }

        protected void txtItemClassCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow = null;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, txtItemClassCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemClassCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_Auto_admin_infotype.Item, 0, "", txtItemClassCode.Text, 0, true);
            ViewState["ImageButtonClicked"] = false;
            hdfItemClassID.Value = My_DataRow["ID"].ToString();
            txtItemClassCode.Text = My_DataRow["Code"].ToString();
            txtItemClassDescription.Text = My_DataRow["Description"].ToString();
            if (hdfItemClassID.Value != "")
            {
                //ActivateWeightVolumeControls(Convert.ToBoolean(hdfWeightVolumeRelevant.Value));
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbLotSeriesControl);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemClassCode);
            }
        }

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
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromLinkPage:
                    {
                        if (Convert.ToInt16(varSearchComponent[1]) == 0)
                        {
                            if (ViewState["ScanImage"] != null)
                            {
                                rbimgItemPhoto.Visible = true;
                                rbimgItemPhoto.ImageUrl = DBNull.Value.ToString();
                                rbimgItemPhoto.DataValue = ViewState["ScanImage"] as byte[];
                                rbimgItemPhoto.DataBind();
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, rbimgItemPhoto.ID, false);
                                hdfSoftwareSubComponentID.Value = "";

                            }
                            else
                            {
                                rbimgItemPhoto.Visible = false;
                            }
                        }
                        else if (Convert.ToInt16(varSearchComponent[1]) == 1)
                        {
                            ViewState["ScanImage"] = null;
                            rbimgItemPhoto.ImageUrl = DBNull.Value.ToString();
                            rbimgItemPhoto.DataValue = null;
                            rbimgItemPhoto.DataBind();
                            rbimgItemPhoto.Visible = false;
                        }
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForConfirmationMessage:
                    {
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Save"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSave.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                txtItemCode.Text = ViewState["Code"].ToString();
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
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);

                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem:
                                    {
                                        if (varSearchComponent[2].ToString() == txtItemCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(txtItemCode);
                                            varControlArrayList.Add(txtDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (txtItemCode.Text != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType:
                                    {
                                        if (varSearchComponent[2].ToString() == txtItemTypeCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfItemTypeID);
                                            varControlArrayList.Add(txtItemTypeCode);
                                            varControlArrayList.Add(txtItemType);
                                            varControlArrayList.Add(hdfNumberingSystemID);
                                            varControlArrayList.Add(txtNumberingType);
                                            varControlArrayList.Add(hdfWeightVolumeRelevant);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(hdfItemCategoryID);
                                            varControlArrayList.Add(txtItemCategoryCode);
                                            varControlArrayList.Add(txtItemCategory);
                                            varControlArrayList.Add(hdfItemClassID);
                                            varControlArrayList.Add(txtItemClassCode);
                                            varControlArrayList.Add(txtItemClassDescription);
                                            varControlArrayList.Add(null);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);
                                            if (hdfItemTypeID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCode);
                                            }
                                            else
                                            {
                                                ActivateWeightVolumeControls(Convert.ToBoolean(hdfWeightVolumeRelevant.Value == "" ? false.ToString() : hdfWeightVolumeRelevant.Value));
                                                if (Convert.ToInt32(hdfItemCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryID.Value) != 0)
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCode);
                                                }
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemGroup:
                                    {
                                        if (varSearchComponent[2].ToString() == txtItemGroupCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfItemGroupID);
                                            varControlArrayList.Add(txtItemGroupCode);
                                            varControlArrayList.Add(txtItemGroup);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfItemGroupID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemGroupCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemSubGroupCode);
                                            }
                                        }

                                        if (varSearchComponent[2].ToString() == txtItemSubGroupCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfItemSubGroupID);
                                            varControlArrayList.Add(txtItemSubGroupCode);
                                            varControlArrayList.Add(txtItemSubGroup);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfItemSubGroupID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemSubGroupCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemAccountGroupCode);
                                            }
                                        }

                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom:
                                    {
                                        if (varSearchComponent[2].ToString() == txtBaseUnitofMeasureCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfBaseUnitofMeasureID);
                                            varControlArrayList.Add(txtBaseUnitofMeasureCode);
                                            varControlArrayList.Add(txtBaseUnitofMeasure);
                                            varControlArrayList.Add(null);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            if (hdfBaseUnitofMeasureID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBaseUnitofMeasureCode);
                                            }
                                            else
                                            {
                                                if (txtWeightUnitofMeasureCode.Enabled == true)
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWeightUnitofMeasureCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPartNo);
                                                }
                                            }
                                        }
                                        if (varSearchComponent[2].ToString() == txtWeightUnitofMeasureCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfWeightUnitofMeasureID);
                                            varControlArrayList.Add(txtWeightUnitofMeasureCode);
                                            varControlArrayList.Add(txtWeightUOM);
                                            varControlArrayList.Add(hdfWeightUOMDecimalAllowed);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                            if (hdfWeightUnitofMeasureID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWeightUnitofMeasureCode);
                                            }
                                            else
                                            {
                                                WeightDecimalAllowed();
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWeight);
                                            }
                                        }
                                        if (varSearchComponent[2].ToString() == txtVolumeUOMCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfVolumeUOMID);
                                            varControlArrayList.Add(txtVolumeUOMCode);
                                            varControlArrayList.Add(txtVolumeUOM);
                                            varControlArrayList.Add(hdfVolumeUOMDecimalAllowed);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                            if (hdfVolumeUOMID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtVolumeUOMCode);
                                            }
                                            else
                                            {
                                                VolumeDecimalAllowed();
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtVolume);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination:
                                    {
                                        if (varSearchComponent[2].ToString() == txtItemAccountGroupCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfItemAccountGroupID);
                                            varControlArrayList.Add(txtItemAccountGroupCode);
                                            varControlArrayList.Add(txtItemAccountGroup);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfItemAccountGroupID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemAccountGroupCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtUnitofMeasureGroupCode);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MUOMGroup:
                                    {
                                        if (varSearchComponent[2].ToString() == txtUnitofMeasureGroupCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfUnitofMeasureGroupID);
                                            varControlArrayList.Add(txtUnitofMeasureGroupCode);
                                            varControlArrayList.Add(txtUnitofMeasureGroup);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfUnitofMeasureGroupID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtUnitofMeasureGroupCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBaseUnitofMeasureCode);
                                            }
                                        }
                                    }
                                    break;



                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement:
                                    {
                                        if (varSearchComponent[2].ToString() == txtItemClassCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfItemClassID);
                                            varControlArrayList.Add(txtItemClassCode);
                                            varControlArrayList.Add(txtItemClassDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfItemClassID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemClassCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbLotSeriesControl);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemCategory:
                                    {
                                        if (varSearchComponent[2].ToString() == txtItemCategoryCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfItemCategoryID);
                                            varControlArrayList.Add(txtItemCategoryCode);
                                            varControlArrayList.Add(txtItemCategory);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfItemCategoryID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
                                            }
                                        }
                                    }
                                    break;

                            }
                        }
                        break;

                    }
            }
            Session[BL_Common.Common.Const_Search_Component_Session] = null;
            hdfSoftwareSubComponentID.Value = "";
        }

        protected void chkHasAttributeDetail_CheckedChanged(object sender, EventArgs e)
        {
            HasAttribute();
        }
        private void HasAttribute()
        {
            if (chkHasAttributeDetail.Checked == true)
            {
                lblClass.Font.Bold = true;
                txtItemClassCode.ReadOnly = false;
                imgItemClass.Enabled = true;
                rqfvItemClassCode.Enabled = true;
                // BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAuthorizationGroupCode);
            }
            else
            {
                lblClass.Font.Bold = false;
                txtItemClassCode.ReadOnly = true;
                imgItemClass.Enabled = false;
                rqfvItemClassCode.Enabled = false;
                hdfItemClassID.Value = "";
                txtItemClassCode.Text = "";
                txtItemClassDescription.Text = "";
                //  BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAuthorizationGroupCode);
            }
        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void lnkbtnProcessMapping_Click(object sender, EventArgs e)
        {
            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

            LinkButton imgbtnview = sender as LinkButton;
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_ProcessMapping('" + Convert.ToInt32(ViewState["ItemID"]) + "','" + txtItemCode.Text + "','" + txtDescription.Text + "','" + Convert.ToInt16((Session["MM_MItem_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItem].Rows[pvarDataSet_RowCounter]["BasedOn"].ToString()) + "');", true);

        }

        protected void lnkbtnItemTaxMapping_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_ItemTaxMapping('" + Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem) + "','" + Convert.ToInt32(ViewState["ItemID"]) + "','" + txtItemCode.Text + "','" + txtDescription.Text + "');", true);
        }
        protected void lnkbtnItemConfigurationNew_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_ItemConfiguration('" + Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemConfiguration) + "','" + Convert.ToInt32(ViewState["ItemID"]) + "','" + txtItemCode.Text + "','" + txtDescription.Text + "');", true);
        }

        protected void txtItemSubGroupCode_TextChanged(object sender, EventArgs e)
        {

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemGroup, txtItemSubGroupCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemSubGroupCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfItemSubGroupID.Value = My_DataRow["ID"].ToString();
            txtItemSubGroupCode.Text = My_DataRow["Code"].ToString();
            txtItemSubGroup.Text = My_DataRow["Description"].ToString();
            if (My_DataRow["Code"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemAccountGroupCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemSubGroupCode);
            }


        }

        protected void lnkbtnViewErrorDetails_Click(object sender, EventArgs e)
        {
            grdUploadErrorDetails.DataSource = (ViewState["MM_MItem_UploadErrorDetails"] as DataSet).Tables[0];
            grdUploadErrorDetails.DataBind();
            tltpImportErrorDetails.Show();
        }

        protected void btnAttached_Click(object sender, EventArgs e)
        {

            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataSet ds_result = new DataSet();
            ViewState["Grid_Result"] = null;

            if (fuBtnUpload.HasFile == true)
            {
                string varFileExt = System.IO.Path.GetExtension(fuBtnUpload.FileName);
                if (varFileExt.ToLower() == ".xlsx")
                {
                    string strFileName = fuBtnUpload.FileName;
                    string strFileType = varFileExt;
                    string strNewPath = string.Empty;

                    if (strFileName.Remove(strFileName.LastIndexOf("."), 5) != "ItemMaster")
                    {
                        ajxmngr.Alert("File name is not same as dowloaded file name.");
                        return;
                    }

                    strFileType = ".xlsx";//".xlsx";
                    strFileName = strFileName.Remove(strFileName.LastIndexOf("."), 5) + ".xlsx";// ".xlsx";
                    fuBtnUpload.SaveAs(Server.MapPath("~/Import/" + strFileName));
                    strNewPath = Server.MapPath("~/Import/" + strFileName);



                    ViewState["strFileType"] = strFileType;
                    ViewState["strNewPath"] = strNewPath;

                    string varErrorMessage;
                    ds_result = objWS_MaterialManagement.MM_MItemMaster_Import_Information(
                                (ViewState["strFileType"].ToString()), ViewState["strNewPath"].ToString(),
                                 Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem),
                                 out varErrorMessage
                               );

                    if (varErrorMessage == "")
                    {
                        ViewState["MM_MItem_UploadErrorDetails"] = ds_result;


                        if (ds_result != null && ds_result.Tables[1].Rows.Count > 0)
                        {
                            string varMessage = Convert.ToString(ds_result.Tables[1].Rows[0]["Message"]);
                           


                            if (ds_result != null && Convert.ToBoolean(ds_result.Tables[1].Rows[0]["IsSuccess"]) == true)
                            {
                                lnkbtnViewErrorDetails.Visible = false;
                                ajxmngr.Alert(varMessage);
                            }
                            else
                            {
                                lnkbtnViewErrorDetails.Visible = true;
                                ajxmngr.Alert(varMessage);
                            }
                        }


                    }
                    else
                    {
                        ajxmngr.Alert(varErrorMessage);
                        return;
                    }


                }
                else
                {
                    ajxmngr.Alert("File type shoulb be .xslx");
                }
            }
            else
            {
                ajxmngr.Alert("File not found");
            }
        }

        protected void fuBtnUpload1_Click(object sender, EventArgs e)
        {
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                if (txtItemCode.Text.Trim() != "")
                {
                    if (fuBtnpath1.HasFile)
                    {
                        string FolderPath1, varVirtualPath1, newpath;
                        DataSet dsServerPath = new BL_Common.Form_Common_Method().GetServerFolderPath((int)BL_Common.Common.Enum_FolderID.ItemImage);
                        if (dsServerPath != null)
                        {
                            FolderPath1 = Convert.ToString(dsServerPath.Tables[0].Rows[0]["PhysicalFilePath"]);
                            varVirtualPath1 = Convert.ToString(dsServerPath.Tables[0].Rows[0]["VirtualPath"]);
                            newpath = Convert.ToString(dsServerPath.Tables[0].Rows[0]["VirtualPath"]);
                            FolderPath1 = FolderPath1 + ViewState["ItemID"];
                            int DocumentslocationID = Convert.ToInt32(dsServerPath.Tables[0].Rows[0]["Documents_location"].ToString() == "" ? "0" : dsServerPath.Tables[0].Rows[0]["Documents_location"]);
                            string ContainerName = Convert.ToString(dsServerPath.Tables[0].Rows[0]["ContainerName"]);
                            string AzureFolderPath = Convert.ToString(dsServerPath.Tables[0].Rows[0]["FolderPath"]);
                            AzureFolderPath = System.IO.Path.Combine(AzureFolderPath);
                            string StorageConnectionString = Convert.ToString(dsServerPath.Tables[0].Rows[0]["StorageConnectionString"]);

                            if (DocumentslocationID == (int)BL_Common.Common.Enum_Document_Location.Physical_Location)
                            {
                                if (!System.IO.Directory.Exists(FolderPath1))
                                {
                                    System.IO.Directory.CreateDirectory(FolderPath1);
                                }
                            }
                            //string DeletePath = FolderPath1;//Azure Start

                            string Filename = ViewState["ItemID"] + ".jpeg";
                            Filename = Filename.ToUpper();

                            string filePath = FolderPath1 + "/" + Filename;
                            //string varFolderName = FolderPath1 + "/" + ViewState["ItemID"] + ".jpeg";
                            ////varFolderName = filePath.Substring(34);
                            string Folder = "/Item" + "/" + ViewState["ItemID"] + "/" + Filename;
                            varVirtualPath1 = varVirtualPath1 + "/" + ViewState["ItemID"] + "/" + Filename;

                            newpath = newpath + Folder;

                            AzureFolderPath = AzureFolderPath + "/" + ViewState["ItemID"];

                            fuBtnpath1.SaveAs(filePath);
                            ViewState["PhysicalFilePath"] = filePath;
                            ViewState["VirtualPath"] = newpath;

                            int varError_Number = 0;
                            var ItemCode = txtItemCode.Text.Trim();
                            varError_Number = objWS_MaterialManagement.MM_MItem_Update_ImagePath(ItemCode, newpath, filePath);
                            if (varError_Number == 0)
                            {

                                Myimg.Visible = true;
                                Myimg.Attributes["href"] = newpath;
                                fuBtnRemoveImg.Visible = true;
                            }

                            if (DocumentslocationID == (int)BL_Common.Common.Enum_Document_Location.Azure_Location)
                            {
                                try
                                {
                                    #region Cloud storage code...
                                    CloudStorageAccount storageAccount = CloudStorageAccount.Parse(StorageConnectionString);
                                    CloudBlobClient bc = storageAccount.CreateCloudBlobClient();
                                    CloudBlobContainer container = bc.GetContainerReference(System.IO.Path.Combine(ContainerName, AzureFolderPath));
                                    //container.CreateIfNotExists();

                                    string fullpath = filePath;
                                    string key = Path.GetFileName(fullpath);
                                    new BL_Common.AzureStorage().UploadBlob(container, key, fullpath);
                                    #endregion
                                    System.IO.File.Delete(fullpath);
                                }
                                catch (Exception ex)
                                {
                                    ajxmngr.Alert(ex.Message);
                                    lblMessage.Text = ex.Message;
                                }
                            }
                        }
                    }
                    else
                    {
                        ajxmngr.Alert("Please Provide File To Attach");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, fuBtnpath1);
                    }
                }
                else
                {
                    ajxmngr.Alert("Please Provide Item Code");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
                }
            }
            else
            {
                ajxmngr.Alert("Please Save the Record First.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
        }


        protected void chkDeactive_CheckedChanged(object sender, EventArgs e)
        {
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            int varStock = 0;
            string varCode = "";
            try
            {
                if (chkDeactive.Checked == true && Convert.ToInt32(ViewState["ItemID"]) > 0)
                {
                    varStock = objWS_MaterialManagement.MM_MItem_Get_ClosingStock_ThirdParty(varCode, Convert.ToInt32(ViewState["ItemID"]), 1, out varStock);
                    if (varStock > 0)
                    {
                        chkDeactive.Checked = false;
                        ajxmngr.Alert("Closing Stock is available For this Item.System will not allow you to Deactivate it.");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkDeactive);
                    }
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkDeactive);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkDeactive);
            }
            finally
            {
                objWS_MaterialManagement = null;
            }
        }

        protected void fuBtnRemoveImg_Click(object sender, EventArgs e)
        {
            try
            {
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                int varError_Number = 0;
                string PhysicalFilePath = ViewState["PhysicalFilePath"].ToString();
                string ItemCode = txtItemCode.Text.Trim();
                varError_Number = objWS_MaterialManagement.MM_MItem_Remove_ImagePath(ItemCode);
                if (varError_Number == 0)
                {
                    File.Delete(PhysicalFilePath);
                }
                Myimg.Visible = false;
                fuBtnRemoveImg.Visible = false;
                ViewState["VirtualPath"] = null;
                ViewState["PhysicalFilePath"] = null;
                ajxmngr.Alert("Image Remove Successfully.");
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        //protected void lnkbtnUploadDocuments_Click(object sender, EventArgs e)
        //{
        //    LinkButton imgbtnview = sender as LinkButton;
        //    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_ItemConfiguration('" + Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemConfiguration) + "','" + Convert.ToInt32(ViewState["ItemID"]) + "','" + txtItemCode.Text + "','" + txtDescription.Text + "');", true);
        //}
    }
}