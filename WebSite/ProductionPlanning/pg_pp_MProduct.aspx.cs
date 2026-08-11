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

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_MProduct : System.Web.UI.Page
    {
        //*** Replace PP_MProduct With the your table name
        //*** Replace WS_ProductionPlanning With Your Module Name
        //*** Add Form related Message In Table.

        #region Varibles_Declaration

        const byte pconstDataSet_Table_Product = 0;
        const byte pconstDataSet_Table_ProductDetail = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning
            objWS_ProductionPlanning;
        int pvarDataSet_RowCounter;
        const string pconst_grdProcessPlanDetail_Edit = "Edit";
        const string pconst_grdProcessPlanDetail_Delete = "Delete";
        const string pconst_grdProcessPlanDetail_ProductID = "ProductID";
        const string pconst_grdProcessPlanDetail_CaseTypeID = "CaseTypeID#";
        const string pconst_grdProcessPlanDetail_ProcessPlanID = "ProcessPlanID#";
        const string pconst_grdProcessPlanDetail_ProcessPlanCode = "ProcessPlanCode@";
        const string pconst_grdProcessPlanDetail_ProcessPlan = "ProcessPlan$";

        const string pconst_grdProcessPlanDetail_OrganizationUnitID = "OrganizationUnitID";
        const string pconst_grdProcessPlanDetail_OrganizationUnitCode = "OrganizationUnitCode@";
        const string pconst_grdProcessPlanDetail_OrganizationUnit = "OrganizationUnit";

        const string pconst_grdProcessPlanDetail_IsDefault = "IsDefault";
        const string pconst_grdProcessPlanDetail_CreatedBy = "CreatedBy";
        const string pconst_grdProcessPlanDetail_CreationDate = "CreationDate";
        const string pconst_grdProcessPlanDetail_ModifyBy = "ModifyBy";
        const string pconst_grdProcessPlanDetail_ModificationDate = "ModificationDate";

        //*** Changes required grid column index constants
        const int pconst_grdProcessPlanDetail_ColIndex_Edit = 0;
        const int pconst_grdProcessPlanDetail_ColIndex_Delete = 1;
        const int pconst_grdProcessPlanDetail_ColIndex_ProductID = 2;
        const int pconst_grdProcessPlanDetail_ColIndex_CaseType = 3;
        const int pconst_grdProcessPlanDetail_ColIndex_CaseTypeID = 4;
        const int pconst_grdProcessPlanDetail_ColIndex_ProcessPlanID = 5;
        const int pconst_grdProcessPlanDetail_ColIndex_ProcessPlanCode = 6;
        const int pconst_grdProcessPlanDetail_ColIndex_ProcessPlan = 7;
        const int pconst_grdProcessPlanDetail_ColIndex_OrganizationUnitID = 8;
        const int pconst_grdProcessPlanDetail_ColIndex_OrganizationUnitCode = 9;
        const int pconst_grdProcessPlanDetail_ColIndex_OrganizationUnit = 10;
        const int pconst_grdProcessPlanDetail_ColIndex_IsDefault = 11;
        const int pconst_grdProcessPlanDetail_ColIndex_CreatedBy = 12;
        const int pconst_grdProcessPlanDetail_ColIndex_CreationDate = 13;
        const int pconst_grdProcessPlanDetail_ColIndex_ModifyBy = 14;
        const int pconst_grdProcessPlanDetail_ColIndex_ModificationDate = 15;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvCode.ErrorMessage = (ViewState["PP_MProduct_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvDescription.ErrorMessage = (ViewState["PP_MProduct_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvProductGroupCode.ErrorMessage = (ViewState["PP_MProduct_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvCategoryCode.ErrorMessage = (ViewState["PP_MProduct_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvMaxDiscountPercentage.ErrorMessage = "Please Provide Max Discount Percentage.";

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                throw ex;
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button(((ViewState["PP_MProduct_DataSet"] as DataSet) == null ? null : (ViewState["PP_MProduct_DataSet"] as DataSet).Tables[pconstDataSet_Table_Product]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                throw ex;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PP_MProduct_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PP_MProduct_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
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
                Sql_MyDataSet = (DataSet)ViewState["PP_MProduct_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                //*** Screen wise changes
                ViewState["ProductID"] = (ViewState["PP_MProduct_DataSet"] as DataSet).Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["ProductID"].ToString();

                txtCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                txtCode.Enabled = false;
                txtDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["Description"].ToString();
                txtLegacyCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["LegacyCode"].ToString();
                txtDescriptionOtherLang.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["Description_OtherLang"].ToString();

                txtProductGroupCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["ProductGroupCode"].ToString();
                txtProductGroup.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["ProductGroup"].ToString();
                hdfProductGroupID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["ProductGroupID"].ToString();

                txtProductCategoryCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["ProductCategoryCode"].ToString();
                txtProductCategory.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["ProductCategory"].ToString();
                hdfProductCategoryID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["ProductCategoryID"].ToString();

                txtProductBrandCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["ProductBrandCode"].ToString();
                txtProductBrand.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["ProductBrand"].ToString();
                hdfProductBrandID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["ProductBrandID"].ToString();

                chkAlloy.Checked = (bool)Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["RequiredAlloy"];

                hdfAlloyID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["AlloyID"].ToString();
                txtAlloyCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["AlloyCode"].ToString();
                txtAlloy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["Alloy"].ToString();
                chkIsPremium.Checked = (bool)Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["IsPremium"];

                chkSkipSMS.Checked = (bool)Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["SkipSMS"];
                chkSkipEmail.Checked = (bool)Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["SkipEmail"];

                chkIsDesigningProduct.Checked = (bool)Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["IsDesigningProduct"];
                chkSkipProcess.Checked = (bool)Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["SkipProcess"];
                txtMaxPoint.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["MaxPoint"].ToString();

                cmbProduteDesign.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["DesigningProductID"].ToString();
                cmbHours.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["Hours"].ToString();

                chkSMS_Download.Checked = (bool)Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["SMS_Download"];
                chkSMS_Upload.Checked = (bool)Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["SMS_Uplaod"];
                txtMinutes.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["SMS_Download_Min"].ToString();
                txtMinutes_Upload.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["SMS_Upload_Min"].ToString();

                chkbxDeactivate.Checked = (bool)Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["Deactivate"];
                chkPrintWarrantyCard.Checked = (bool)Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["PrintWarrantyCard"];
                cmbWarrantyCardTemplate.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["WarrantyCardTemplateID"].ToString();
                txtwarrantyText.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["WarrantyText"].ToString();

                chkQualityMeasuring.Checked = (bool)Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["IsCheckQualityMeasuring"];
                cmbQualityMeasuring.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["QualityMeasuringID"].ToString();


                cmbProductType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["ProductTypeID"].ToString();

                chkbxRequiredShared.Checked = (bool)Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["RequiredShared"];
                chkbxSupplierWarrantyCard.Checked = (bool)Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["IsSupplierWarrantyCard"];
                cmbSalesCategory.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["SalesCategoryID"].ToString();
                
                chkDoNotPrintonJobCart.Checked = (bool)Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["DoNotPrintonJobCart"];
                cmbStep.SelectedValue= Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["Aligner_StageID"].ToString();
                cmbRestorationType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["RestorationTypeID"].ToString();
                chkDonotCountUnitinInvoice.Checked = (bool)Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["Do_not_CountUnitin_InvoiceCharge_asper_arch"];
                chkExcludeInInvoice.Checked = (bool)Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["ExcludeInInvoice"];
                cmbJobDesign.Items.Clear();
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbJobDesign, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_JobDesign, BL_Common.Common.Enum_ComboListType.Clt_Boundid,1,true);
                cmbJobDesign.Items.Remove(0);

                txtTreatmentDuration.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["TreatmentDuration"].ToString();

                ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
                PAgeFill((ViewState["PP_MProduct_DataSet"] as DataSet).Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["JobDesignID"].ToString());

                cmdJobStageIDs.Items.Clear();
                //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbJobDesign, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_JobDesign, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 1, true);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmdJobStageIDs, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_MJobStage, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                cmdJobStageIDs.Items.Remove(0);
                ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
                PAgeFillJobStage((ViewState["PP_MProduct_DataSet"] as DataSet).Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["JobStageIDs"].ToString());
                IsDesigningProduct();
                set_Link_Button_Information();
                if (chkPrintWarrantyCard.Checked == true)
                {
                    lblWarrantyCardTemplate.Font.Bold = true;
                    cmbWarrantyCardTemplate.Enabled = true;
                    txtwarrantyText.Enabled = true;
                }
                else
                {
                    cmbWarrantyCardTemplate.SelectedValue = "0";
                    lblWarrantyCardTemplate.Font.Bold = false;
                    cmbWarrantyCardTemplate.Enabled = false;
                    txtwarrantyText.Enabled = false;

                }
                if (chkQualityMeasuring.Checked == true)
                {
                    lblQualityMeasuring.Font.Bold = true;
                    cmbQualityMeasuring.Enabled = true;

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbQualityMeasuring);
                }
                else
                {
                    cmbQualityMeasuring.SelectedValue = "0";
                    lblQualityMeasuring.Font.Bold = false;
                    cmbQualityMeasuring.Enabled = false;

                }

                cmbDentalType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["DentalTypeID"].ToString();
                if (cmbDentalType.SelectedValue == "2") // --Smile Aligner
                {
                    cmbStep.Enabled = true;
                    lblStep.Font.Bold = true;
                }
                else
                {
                    cmbStep.SelectedValue = "0";
                    cmbStep.Enabled = false;
                    lblStep.Font.Bold = false;
                }
                if (Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["RequiredAlloy"]) == true)
                {
                    txtAlloyCode.ReadOnly = false;
                    imgbtnAlloy.Enabled = true;
                    chkUsercanchange.Enabled = true;

                }
                else
                {
                    txtAlloyCode.ReadOnly = true;
                    imgbtnAlloy.Enabled = false;
                    chkUsercanchange.Enabled = false;
                }

                chkUsercanchange.Checked = (bool)Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["UserCanChangeAlloy"];
                txtHSNcode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["HSN"].ToString();
                chkUnlimitedUnits.Checked = (bool)Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["UnlimitedUnits"];

                //*** Screen wise changes
                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModificationDate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();
                lblBooksID.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["BooksID"].ToString() == "0" ? "" 
                    : Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["BooksID"].ToString();

                txtMaxDiscountPercentage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["MaxDiscountPercentage"].ToString();
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["ProductID"]), false);

                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows.Count.ToString();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);

                //for check box 

                for (int i = 1; i <= 32; i++)
                {
                    (FindControl("chkTeeth" + i) as CheckBox).Checked = (bool)Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["TeethNumber" + i];
                }
                lnkbtnProductMapped.Visible = true;
                lnkbtnPricelistCategroyMapping.Visible = true;
                lnkbtnProductMaterialMapping.Visible = true;
                lnkbtnAddAdditionalInformation.Visible = true;
                lnkbtnAddWarrantyInformation.Visible = true;
                lnkbtnProductDigitalModel.Visible = true;
                lnkbtnProductTaxMapping.Visible = true;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                throw ex;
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
                Sql_MyDataSet = (DataSet)ViewState["PP_MProduct_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["Code"] = txtCode.Text.Trim();
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["Description"] = txtDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["LegacyCode"] = txtLegacyCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["ProductCategoryCode"] = txtProductCategoryCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["ProductCategory"] = txtProductCategory.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["ProductCategoryID"] = Convert.ToInt32(hdfProductCategoryID.Value == "" ? "0" : hdfProductCategoryID.Value);

                Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["ProductGroupCode"] = txtProductGroupCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["ProductGroup"] = txtProductGroup.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["ProductGroupID"] = Convert.ToInt32(hdfProductGroupID.Value == "" ? "0" : hdfProductGroupID.Value);

                Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["ProductBrandCode"] = txtProductBrandCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["ProductBrand"] = txtProductBrand.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["ProductBrandID"] = Convert.ToInt32(hdfProductBrandID.Value == "" ? "0" : hdfProductBrandID.Value);

                Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["RequiredAlloy"] = chkAlloy.Checked;

                Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["AlloyID"] = Convert.ToInt32(hdfAlloyID.Value == "" ? "0" : hdfAlloyID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["AlloyCode"] = txtAlloyCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["Alloy"] = txtAlloy.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["IsPremium"] = chkIsPremium.Checked;

                Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["SkipSMS"] = chkSkipSMS.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["SkipEmail"] = chkSkipEmail.Checked;

                Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["UserCanChangeAlloy"] = chkUsercanchange.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["IsDesigningProduct"] = chkIsDesigningProduct.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["SkipProcess"] = chkSkipProcess.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["MaxPoint"] = txtMaxPoint.Text == "" ? "0" : txtMaxPoint.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["MaxDiscountPercentage"] = txtMaxDiscountPercentage.Text == "" ? "0" : txtMaxDiscountPercentage.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["DesigningProductID"] = cmbProduteDesign.SelectedValue == "" ? "0" : cmbProduteDesign.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["Hours"] = cmbHours.SelectedValue == "" ? "0" : cmbHours.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["SMS_Download"] = chkSMS_Download.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["SMS_Uplaod"] = chkSMS_Upload.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["SMS_Download_Min"] = Convert.ToInt32(txtMinutes.Text == "" ? "0" : txtMinutes.Text);
                Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["SMS_Upload_Min"] = Convert.ToInt32(txtMinutes_Upload.Text == "" ? "0" : txtMinutes_Upload.Text);
                Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["PrintWarrantyCard"] = chkPrintWarrantyCard.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["WarrantyCardTemplateID"] = cmbWarrantyCardTemplate.SelectedValue == "" ? "0" : cmbWarrantyCardTemplate.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["Deactivate"] = chkbxDeactivate.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["RequiredShared"] = chkbxRequiredShared.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["IsSupplierWarrantyCard"] = chkbxSupplierWarrantyCard.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["ProductTypeID"] = cmbProductType.SelectedValue == "" ? "0" : cmbProductType.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["Description_OtherLang"] = txtDescriptionOtherLang.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["SalesCategoryID"] = cmbSalesCategory.SelectedValue == "" ? "0" : cmbSalesCategory.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["SalesCategory"] = cmbSalesCategory.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["DentalTypeID"] = cmbDentalType.SelectedValue == "" ? "0" : cmbDentalType.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["DentalType"] = cmbDentalType.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["Aligner_StageID"] = cmbStep.SelectedValue == "" ? "0" : cmbStep.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["Aligner_Stage"] = cmbStep.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["DoNotPrintonJobCart"] = chkDoNotPrintonJobCart.Checked;

                Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["RestorationTypeID"] = cmbRestorationType.SelectedValue == "" ? "0" : cmbRestorationType.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["Do_not_CountUnitin_InvoiceCharge_asper_arch"] = chkDonotCountUnitinInvoice.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["ExcludeInInvoice"] = chkExcludeInInvoice.Checked;

                Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["HSN"] = txtHSNcode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["UnlimitedUnits"] = chkUnlimitedUnits.Checked;

                

                string selectedJobDesign = (string)ViewState["JobDesign"];
                string selectedJobStage = (string)ViewState["JobStage"];

                cmbJobDesign.Items.Clear();
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbJobDesign, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_JobDesign, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 1, true);
                cmbJobDesign.Items.Remove(0);
                ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
                PAgeFill(selectedJobDesign);
                
                cmdJobStageIDs.Items.Clear();
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmdJobStageIDs, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_MJobStage, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                cmdJobStageIDs.Items.Remove(0);
                ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
                PAgeFillJobStage(selectedJobStage);
                Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["JobDesignID"] = selectedJobDesign;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["JobStageIDs"] = selectedJobStage;

                Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["IsCheckQualityMeasuring"] = chkQualityMeasuring.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["QualityMeasuringID"] = cmbQualityMeasuring.SelectedValue == "" ? "0" : cmbQualityMeasuring.SelectedValue;


                Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["TreatmentDuration"] = txtTreatmentDuration.Text.Trim();

                //*** Screen wise changes
                // for updating the value for check boxes..
                for (int i = 1; i <= 32; i++)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["TeethNumber" + i] = (FindControl("chkTeeth" + i) as CheckBox).Checked;
                }

                Sql_MyDataSet.AcceptChanges();
                ViewState["PP_MProduct_DataSet"] = Sql_MyDataSet;
            }
            catch (Exception ex)

            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
            }
            catch (Exception ex)

            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                varReturnVal = false;
            }
            return varReturnVal;
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            try
            {
                //*** Screen wise changes
                ViewState["ProductID"] = 0;
                txtCode.Text = "";
                txtDescription.Text = "";
                txtCode.Enabled = true;
                chkDonotCountUnitinInvoice.Checked = false;
                chkExcludeInInvoice.Checked = false;
                cmbRestorationType.SelectedValue = "4";
                txtProductGroupCode.Text = "";
                txtProductGroup.Text = "";
                hdfProductGroupID.Value = "";
                cmbJobDesign.SelectedValue = "0";
                cmbJobDesign.Text = "";
                cmbJobDesign.Items.Clear();
                cmdJobStageIDs.SelectedValue = "0";
                cmdJobStageIDs.Text = "";
                cmdJobStageIDs.Items.Clear();
                txtProductBrandCode.Text = "";
                txtProductBrand.Text = "";
                hdfProductBrandID.Value = "";
                txtTreatmentDuration.Text = "";
                chkbxDeactivate.Checked = false;
                chkbxRequiredShared.Checked = false;
                chkbxSupplierWarrantyCard.Checked = false;

                txtProductCategoryCode.Text = "";
                txtProductCategory.Text = "";
                hdfProductCategoryID.Value = "";
                txtLegacyCode.Text = "";
                txtDescriptionOtherLang.Text = "";
                txtAlloyCode.Text = "";
                txtAlloy.Text = "";
                hdfAlloyID.Value = "";
                txtAlloyCode.ReadOnly = true;
                chkAlloy.Checked = false;
                imgbtnAlloy.Enabled = false;
                chkUsercanchange.Checked = false;
                chkUsercanchange.Enabled = false;
                chkIsPremium.Checked = false;

                chkSkipSMS.Checked = false;
                chkSkipEmail.Checked = false;

                chkIsDesigningProduct.Checked = false;
                chkSkipProcess.Checked = false;
                txtMaxPoint.Text = "";
                txtMaxDiscountPercentage.Text = "0.00";
                cmbProduteDesign.SelectedValue = "0";
                cmbProduteDesign.Enabled = false;
                lblProduteDesign.Font.Bold = false;


                cmbHours.SelectedValue = "0";
                cmbHours.Enabled = false;
                lblHours.Font.Bold = false;


                chkSMS_Download.Checked = false;
                chkSMS_Download.Enabled = false;
                lblMinutes.Font.Bold = false;
                txtMinutes.Enabled = false;
                chkSMS_Upload.Checked = false;
                chkSMS_Upload.Enabled = false;
                lblMinutes_Upload.Font.Bold = false;
                txtMinutes_Upload.Enabled = false;
                txtMinutes.Text = "";
                txtMinutes_Upload.Text = "";
                lnkbtnProductMapped.Visible = false;
                lnkbtnProductMaterialMapping.Visible = false;
                lnkbtnPricelistCategroyMapping.Visible = false;
                lnkbtnAddAdditionalInformation.Visible = false;
                lnkbtnAddWarrantyInformation.Visible = false;
                lnkbtnProductDigitalModel.Visible = false;
                lnkbtnProductTaxMapping.Visible = false;
                chkPrintWarrantyCard.Checked = false;
                cmbWarrantyCardTemplate.SelectedValue = "0";
                cmbQualityMeasuring.Enabled = false;
                chkQualityMeasuring.Checked = false;
                cmbQualityMeasuring.SelectedValue = "0";
                cmbSalesCategory.SelectedValue = "0";
                cmbDentalType.SelectedValue = "0";
                cmbStep.SelectedValue = "0";
                cmbWarrantyCardTemplate.Enabled = false;
                cmbProductType.SelectedValue = "0";
                lblWarrantyCardTemplate.Font.Bold = false;
                lblQualityMeasuring.Font.Bold = false;
                chkDoNotPrintonJobCart.Checked = false;
                //*** Screen wise changes
                // for check box unchecking

                for (int i = 1; i <= 32; i++)
                {
                    (FindControl("chkTeeth" + i) as CheckBox).Checked = false;
                }

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";
                lblBooksID.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                ActivateRelatedButtons();
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["PP_MProduct_DataAdapter"] = null;
                ViewState["PP_MProduct_DataSet"] = null;

                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["ProductID"]), false);
                hdfSearchComponent.Value = "";
                //*** Screen wise changes set focus on first control of page.
                //$$$ If code generation setting is automatic.
                if ((bool)ViewState["AutomaticNumberingSystem"] == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                throw ex;
            }
        }

        #endregion

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(int varProductID, bool varFromPageLoad)
        {
            try
            {
                if (Search_Detail_Information(varProductID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdProcessPlanDetail.DataSource = (DataSet)ViewState["PP_MProduct_Detail"];
                    grdProcessPlanDetail.VirtualItemCount = (ViewState["PP_MProduct_Detail"] as DataSet).Tables[0].Rows.Count;

                    grdProcessPlanDetail.DataBind();
                }
            }
            catch (Exception ex)

            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varProductID, bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdProcessPlanDetail);
                if (varProductID == 0 && varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdProcessPlanDetail);
                    ViewState["PP_MProduct_Detail"] = SQL_MyDataSet_Detail_Information.Copy();
                    ViewState["PP_MProduct_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varProductID == 0 && varFromPageLoad == false)
                {
                    (ViewState["PP_MProduct_Detail"] as DataSet).Tables[0].Rows.Clear();
                    ViewState["PP_MProduct_Detail_Original"] = (ViewState["PP_MProduct_Detail"] as DataSet).Copy();
                }
                else
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_MProduct_Search_Detail_Information(objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, varProductID, 0, 0);

                    ViewState["PP_MProduct_Detail"] = SQL_MyDataSet_Detail_Information;
                    ViewState["PP_MProduct_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch

            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
            return returnVal;
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            try
            {
                if ((grdProcessPlanDetail.EditItems.Count != 0) || (grdProcessPlanDetail.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdProcessPlanDetail);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["PP_MProduct_Detail"] as DataSet).Tables[0], pconst_grdProcessPlanDetail_ProcessPlanCode, pconst_grdProcessPlanDetail_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdProcessPlanDetail);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdProcessPlanDetail, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["PP_MProduct_Detail"] as DataSet).Tables[0], pconst_grdProcessPlanDetail_ColIndex_ProductID, pconst_grdProcessPlanDetail_ColIndex_Delete, false, pconst_grdProcessPlanDetail_ColIndex_CaseTypeID, pconst_grdProcessPlanDetail_ColIndex_ProcessPlanID, pconst_grdProcessPlanDetail_ColIndex_OrganizationUnitID) == false)
                {
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdProcessPlanDetail);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_DefaultValue(ajxmngr, (ViewState["PP_MProduct_Detail"] as DataSet).Tables[0], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdProcessPlanDetail_IsDefault, pconst_grdProcessPlanDetail_Delete, "", false, true) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdProcessPlanDetail);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (chkIsDesigningProduct.Checked == true && cmbProduteDesign.SelectedValue == "0")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbProduteDesign);
                    ajxmngr.Alert("Please Select Designing Product Category");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (chkIsDesigningProduct.Checked == true && cmbHours.SelectedValue == "0")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbHours);
                    ajxmngr.Alert("Please Select Hours");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (chkSMS_Download.Checked == true && txtMinutes.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtMinutes);
                    ajxmngr.Alert("Please Select Download Minutes");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (chkSMS_Download.Checked == true && txtMinutes.Text == "0")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtMinutes);
                    ajxmngr.Alert("Download Minute(s) Can't Be Zero");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (chkSMS_Upload.Checked == true && txtMinutes_Upload.Text == "0")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtMinutes_Upload);
                    ajxmngr.Alert("Update Minute(s) Can't Be Zero");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (chkSMS_Upload.Checked == true && txtMinutes_Upload.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtMinutes_Upload);
                    ajxmngr.Alert("Please Select Upload Minutes");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (chkQualityMeasuring.Checked == true && cmbQualityMeasuring.SelectedValue == "0")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbQualityMeasuring);
                    ajxmngr.Alert("Please Select Quality Measuring");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (chkPrintWarrantyCard.Checked == true && cmbWarrantyCardTemplate.SelectedValue == "0")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbWarrantyCardTemplate);
                    ajxmngr.Alert("Please Select Warranty Card Template");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                bool varFound = false;
                for (int i = 1; i <= 32; i++)
                {
                    if ((FindControl("chkTeeth" + i) as CheckBox).Checked == true)
                    {
                        varFound = true;
                        break;
                    }

                }
                if (varFound == false)
                {
                    ajxmngr.Alert((ViewState["PP_MProduct_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (FindControl("chkTeeth" + 1) as CheckBox));
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                }

            }
            catch (Exception ex)

            {
                ajxmngr.Alert(ex.Message);

                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Set_Component_Search_Attribute

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, txtCode, txtCode.ID, imgbtnCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProductGroup, txtProductGroupCode, txtProductGroupCode.ID, imgbtnProductGroupCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProductBrand, txtProductBrandCode, txtProductBrandCode.ID, imgbtnProductBrandCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProductCategory, txtProductCategoryCode, txtProductCategoryCode.ID, imgbtnProductCategoryCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MAlloy, txtAlloyCode, txtAlloyCode.ID, imgbtnAlloy.ID, "", 0, "");

            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, hlnkHelp);
        }

        #endregion

        protected void imgbtnCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCode_TextChanged(sender, e);
        }

        protected void imgbtnProductGroupCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtProductGroupCode_TextChanged(sender, e);
        }

        protected void imgbtnProductCategoryCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtProductCategoryCode_TextChanged(sender, e);
        }

        protected void imgbtnProductBrandCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtProductBrandCode_TextChanged(sender, e);
        }

        protected void imgbtnAlloy_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtAlloyCode_TextChanged(sender, e);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_MProduct_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    Set_Validator_Error_Message();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    txtMaxDiscountPercentage.Text = "0.00";
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["Search_From_TextChange"] = false;
                    ViewState["ProductID"] = 0;

                    Set_Operation_Button();
                    Fill_Combo();
                    cmbJobDesign.Items.Remove(0);
                    cmdJobStageIDs.Items.Remove(0);
                    cmbRestorationType.SelectedValue = "4";
                    IsDesigningProduct();
                    txtwarrantyText.Text = "Warranty";
                    if (chkPrintWarrantyCard.Checked == true)
                    {
                        lblWarrantyCardTemplate.Font.Bold = true;
                        cmbWarrantyCardTemplate.Enabled = true;
                        txtwarrantyText.Enabled = true;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbWarrantyCardTemplate);
                    }
                    else
                    {
                        cmbWarrantyCardTemplate.SelectedValue = "0";
                        lblWarrantyCardTemplate.Font.Bold = false;
                        cmbWarrantyCardTemplate.Enabled = false;
                        txtwarrantyText.Enabled = false;
                    }
                    if (chkQualityMeasuring.Checked == true)
                    {
                        lblQualityMeasuring.Font.Bold = true;
                        cmbQualityMeasuring.Enabled = true;

                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbQualityMeasuring);
                    }
                    else
                    {
                        cmbQualityMeasuring.SelectedValue = "0";
                        lblQualityMeasuring.Font.Bold = false;
                        cmbQualityMeasuring.Enabled = false;

                    }
                    txtAlloyCode.ReadOnly = true;
                    imgbtnAlloy.Enabled = false;
                    chkUsercanchange.Enabled = false;
                    set_Link_Button_Information();
                    ActivateRelatedButtons();

                    Set_Grid_Value_From_DataSet((int)ViewState["ProductID"], true);

                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdProcessPlanDetail, null);

                    if (SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows.Count != 0)
                    {

                        if (((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtype"] == false) && ((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtypeIsDefault"] == false))
                        {
                            rqfvCode.Enabled = false;
                            ViewState["AutomaticNumberingSystem"] = true;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
                        }
                        else
                        {
                            ViewState["AutomaticNumberingSystem"] = false;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                        }
                    }
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    string varProductCode;
                    int varError_Number = 0;

                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                    if (cmbDentalType.SelectedValue == "2") // --Smile Aligner
                    {
                        if(cmbStep.SelectedValue=="0")
                        {
                            ajxmngr.Alert("Please Select Stage ..!");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStep);
                            return;
                        }
                       
                    }
                    

                    string varSelectedJobDesign = "";
                    string varSelectedJobDesignText = "";
                    int varSelectedJobDesignCount = 0;

                    for (int i = 0; i < cmbJobDesign.Items.Count; i++)
                    {
                        if ((cmbJobDesign.Items[i].FindControl("chkJobDesign") as CheckBox).Checked == true)
                        {
                            varSelectedJobDesign = varSelectedJobDesign + "," + (cmbJobDesign.Items[i].FindControl("lblJobDesignID") as Label).Text;
                            varSelectedJobDesignText = (cmbJobDesign.Items[i].FindControl("lblJobDesignID") as Label).Text;
                            varSelectedJobDesignCount++;
                        }
                    }
                    ViewState["JobDesign"] = varSelectedJobDesign;

                    if (varSelectedJobDesignCount == 0)
                    {
                        ajxmngr.Alert("Please Select Job Design ..!");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbJobDesign);
                        return;
                    }
                    if (varSelectedJobDesignText == "0")
                    {
                        ajxmngr.Alert("Please Select Job Design ..!");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbJobDesign);
                        return;
                    }

                    string varSelectedJobStage = "";
                    string varSelectedJobStageText = "";
                    int varSelectedJobStageCount = 0;

                    for (int i = 0; i < cmdJobStageIDs.Items.Count; i++)
                    {
                        if ((cmdJobStageIDs.Items[i].FindControl("chkcmdJobStageIDs") as CheckBox).Checked == true)
                        {
                            varSelectedJobStage = varSelectedJobStage + "," + (cmdJobStageIDs.Items[i].FindControl("lblcmdJobStageIDs") as Label).Text;
                            varSelectedJobStageText = (cmdJobStageIDs.Items[i].FindControl("lblcmdJobStageIDs") as Label).Text;
                            varSelectedJobStageCount++;
                        }
                    }
                    ViewState["JobStage"] = varSelectedJobStage;

                    //if (varSelectedJobStageCount == 0)
                    //{
                    //    ajxmngr.Alert("Please Select Job Stage ..!");
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmdJobStageIDs);
                    //    return;
                    //}
                    //if (varSelectedJobStageText == "0")
                    //{
                    //    ajxmngr.Alert("Please Select Job Stage ..!");
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmdJobStageIDs);
                    //    return;
                    //}


                    try
                    {
                        //$$$ If Screen is in edit mode then update record
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                            //*** Screen wise changes for parameters

                            varError_Number = objWS_ProductionPlanning.PP_MProduct_Update(Convert.ToInt32((ViewState["PP_MProduct_DataSet"] as DataSet).Tables[pconstDataSet_Table_Product].Rows[pvarDataSet_RowCounter]["ProductID"].ToString()), txtCode.Text.Trim(), txtDescription.Text.Trim(),
                            Convert.ToInt32(hdfProductGroupID.Value == "" ? "0" : hdfProductGroupID.Value), Convert.ToInt32(hdfProductCategoryID.Value == "" ? "0" : hdfProductCategoryID.Value),
                            Convert.ToInt32(hdfProductBrandID.Value == "" ? "0" : hdfProductBrandID.Value), objLogin_Information.LoginLanguageID,
                            chkAlloy.Checked, Convert.ToInt32(hdfAlloyID.Value == "" ? "0" : hdfAlloyID.Value), chkUsercanchange.Checked, chkTeeth1.Checked, chkTeeth2.Checked, chkTeeth3.Checked, chkTeeth4.Checked, chkTeeth5.Checked, chkTeeth6.Checked,
                            chkTeeth7.Checked, chkTeeth8.Checked, chkTeeth9.Checked, chkTeeth10.Checked, chkTeeth11.Checked, chkTeeth12.Checked, chkTeeth13.Checked, chkTeeth14.Checked, chkTeeth15.Checked, chkTeeth16.Checked, chkTeeth17.Checked, chkTeeth18.Checked,
                            chkTeeth19.Checked, chkTeeth20.Checked, chkTeeth21.Checked, chkTeeth22.Checked, chkTeeth23.Checked, chkTeeth24.Checked, chkTeeth25.Checked, chkTeeth26.Checked, chkTeeth27.Checked, chkTeeth28.Checked, chkTeeth29.Checked, chkTeeth30.Checked, chkTeeth31.Checked, chkTeeth32.Checked, objLogin_Information.LoginUserID,
                            (bool)ViewState["AutomaticNumberingSystem"], txtLegacyCode.Text.Trim(), chkIsPremium.Checked, chkIsDesigningProduct.Checked, chkSkipProcess.Checked, Convert.ToDouble(txtMaxPoint.Value == 0 ? 0 : txtMaxPoint.Value), Convert.ToInt32(cmbProduteDesign.SelectedValue == "0" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbProduteDesign.SelectedValue),
                            Convert.ToInt32(cmbHours.SelectedValue == "0" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbHours.SelectedValue),
                            chkPrintWarrantyCard.Checked, Convert.ToInt32(cmbWarrantyCardTemplate.SelectedValue == "0" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbWarrantyCardTemplate.SelectedValue), chkSMS_Download.Checked, Convert.ToInt32(txtMinutes.Text == "" ? "0" : txtMinutes.Text), chkSMS_Upload.Checked, Convert.ToInt32(txtMinutes_Upload.Text == "" ? "0" : txtMinutes_Upload.Text),
                            Convert.ToBoolean(chkbxDeactivate.Checked), Convert.ToBoolean(chkbxRequiredShared.Checked), Convert.ToBoolean(chkbxSupplierWarrantyCard.Checked), Convert.ToInt32(cmbProductType.SelectedValue == "0" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbProductType.SelectedValue),
                            txtDescriptionOtherLang.Text.Trim(), Convert.ToInt32(cmbSalesCategory.SelectedValue == "0" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSalesCategory.SelectedValue),
                            Convert.ToInt32(cmbDentalType.SelectedValue == "0" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDentalType.SelectedValue),
                           Convert.ToBoolean(chkDoNotPrintonJobCart.Checked),
                            (ViewState["PP_MProduct_Detail"] as DataSet),
                            Convert.ToInt32(cmbRestorationType.SelectedValue == "0" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRestorationType.SelectedValue),
                            Convert.ToBoolean(chkDonotCountUnitinInvoice.Checked), chkSkipSMS.Checked, chkSkipEmail.Checked, varSelectedJobDesign,
                             Convert.ToInt32(cmbStep.SelectedValue == "0" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStep.SelectedValue),
                             varSelectedJobStage,
                             Convert.ToDouble(txtMaxDiscountPercentage.Value == 0 ? 0 : txtMaxDiscountPercentage.Value)
                             ,txtHSNcode.Text.Trim(),Convert.ToBoolean(chkUnlimitedUnits.Checked), txtwarrantyText.Text.Trim(),
                             Convert.ToBoolean(chkQualityMeasuring.Checked), Convert.ToInt32(cmbQualityMeasuring.SelectedValue == "0" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbQualityMeasuring.SelectedValue),
                             Convert.ToBoolean(chkExcludeInInvoice.Checked), Convert.ToInt32(txtTreatmentDuration.Value == 0 ? 0 : txtTreatmentDuration.Value)
                             );

                            //$$$ If update into database is sucessful
                            if (varError_Number == 0)
                            {
                                //$$$ If insert into dataset is sucessful
                                if (Update_Into_DataSet() == true)
                                {
                                    Set_Control_Value_From_DataSet();

                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                }
                                //$$$ If update into dataset is not sucessful
                                else
                                {
                                    Clear_Page_Control();
                                    Set_Operation_Button();

                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                                }
                            }
                            //$$$ If update into database is not sucessful
                            else
                            {
                                //$$$ If Unique Key Violation 
                                if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                                }
                                //$$$ If Other than Unique Key Violation 
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                }
                            }
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                        }
                        //$$$ If Screen is in insert mode then insert record
                        else
                        {
                            //*** Screen wise changes for parameters
                            varError_Number = objWS_ProductionPlanning.PP_MProduct_Insert(BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, objLogin_Information.LoginLanguageID,
                                txtCode.Text.Trim(), txtDescription.Text.Trim(), Convert.ToInt32(hdfProductCategoryID.Value == "" ? "0" : hdfProductCategoryID.Value),
                                Convert.ToInt32(hdfProductGroupID.Value == "" ? "0" : hdfProductGroupID.Value), Convert.ToInt32(hdfProductBrandID.Value == "" ? "0" : hdfProductBrandID.Value), chkAlloy.Checked, chkUsercanchange.Checked,
                                Convert.ToInt32(hdfAlloyID.Value == "" ? "0" : hdfAlloyID.Value), chkTeeth1.Checked, chkTeeth2.Checked, chkTeeth3.Checked,
                                chkTeeth4.Checked, chkTeeth5.Checked, chkTeeth6.Checked, chkTeeth7.Checked, chkTeeth8.Checked, chkTeeth9.Checked, chkTeeth10.Checked,
                                chkTeeth11.Checked, chkTeeth12.Checked, chkTeeth13.Checked, chkTeeth14.Checked, chkTeeth15.Checked, chkTeeth16.Checked, chkTeeth17.Checked,
                                chkTeeth18.Checked, chkTeeth19.Checked, chkTeeth20.Checked, chkTeeth21.Checked, chkTeeth22.Checked, chkTeeth23.Checked, chkTeeth24.Checked,
                                chkTeeth25.Checked, chkTeeth26.Checked, chkTeeth27.Checked, chkTeeth28.Checked, chkTeeth29.Checked, chkTeeth30.Checked, chkTeeth31.Checked,
                                chkTeeth32.Checked, objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, (bool)ViewState["AutomaticNumberingSystem"],
                                txtLegacyCode.Text.Trim(), chkIsPremium.Checked, chkIsDesigningProduct.Checked, chkSkipProcess.Checked,
                                Convert.ToDouble(txtMaxPoint.Value == 0 ? 0 : txtMaxPoint.Value), Convert.ToInt32(cmbProduteDesign.SelectedValue == "0" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbProduteDesign.SelectedValue),
                                 Convert.ToInt32(cmbHours.SelectedValue == "0" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbHours.SelectedValue),
                                chkPrintWarrantyCard.Checked, Convert.ToInt32(cmbWarrantyCardTemplate.SelectedValue == "0" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbWarrantyCardTemplate.SelectedValue),
                                 chkSMS_Download.Checked, Convert.ToInt32(txtMinutes.Text == "" ? "0" : txtMinutes.Text), chkSMS_Upload.Checked, Convert.ToInt32(txtMinutes_Upload.Text == "" ? "0" : txtMinutes_Upload.Text),
                                 Convert.ToBoolean(chkbxDeactivate.Checked), Convert.ToBoolean(chkbxRequiredShared.Checked), Convert.ToBoolean(chkbxSupplierWarrantyCard.Checked), Convert.ToInt32(cmbProductType.SelectedValue == "0" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbProductType.SelectedValue),
                                 txtDescriptionOtherLang.Text.Trim(), Convert.ToInt32(cmbSalesCategory.SelectedValue == "0" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSalesCategory.SelectedValue),
                                 Convert.ToInt32(cmbDentalType.SelectedValue == "0" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDentalType.SelectedValue),
                                 Convert.ToBoolean(chkDoNotPrintonJobCart.Checked),
                                  Convert.ToInt32(cmbRestorationType.SelectedValue == "0" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRestorationType.SelectedValue),
                           Convert.ToBoolean(chkDonotCountUnitinInvoice.Checked),
                                 (ViewState["PP_MProduct_Detail"] as DataSet), out varProductCode, chkSkipSMS.Checked, chkSkipEmail.Checked, varSelectedJobDesign,
                                 Convert.ToInt32(cmbStep.SelectedValue == "0" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStep.SelectedValue),
                             varSelectedJobStage, Convert.ToDouble(txtMaxDiscountPercentage.Value == 0 ? 0 : txtMaxDiscountPercentage.Value)
                             , txtHSNcode.Text.Trim(), Convert.ToBoolean(chkUnlimitedUnits.Checked), txtwarrantyText.Text.Trim(),
                             Convert.ToBoolean(chkQualityMeasuring.Checked), Convert.ToInt32(cmbQualityMeasuring.SelectedValue == "0" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbQualityMeasuring.SelectedValue),
                               Convert.ToBoolean(chkExcludeInInvoice.Checked), Convert.ToInt32(txtTreatmentDuration.Value == 0 ? 0 : txtTreatmentDuration.Value)
                             );

                            //$$$ If insert into database is sucessful
                            if (varError_Number == 0)
                            {
                                Clear_Page_Control();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + varProductCode;
                            }
                            //$$$ If insert into database is not sucessful
                            else
                            {
                                //$$$ If Unique Key Violation 
                                if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                                }
                                //$$$ If Other than Unique Key Violation 
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                                }
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                            }
                        }
                    }
                    catch (Exception ex)

                    {
                        //$$$ If Screen is in edit mode
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            ajxmngr.Alert(ex.Message);
                        }
                        //$$$ If Screen is in insert mode
                        else
                        {
                            ajxmngr.Alert(ex.Message);
                        }
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                    }
                    finally
                    {
                        objWS_ProductionPlanning = null;
                    }
                }
            }
        }

        protected void lnkbtnProductMapped_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_Product_ItemMappedwindow('" + Convert.ToInt32(ViewState["ProductID"]) + "');", true);
        }
        protected void lnkbtnProductDigitalModel_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_MProduct_Digital_Model('" + Convert.ToInt32(ViewState["ProductID"]) + "');", true);
            lnkbtnProductDigitalModel.Attributes.Add("OnClick", "Open_MProduct_Digital_Model('" + Convert.ToInt32(ViewState["ProductID"]) + "')");
        }


        protected void lnkbtnProductMaterialMapping_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_PP_MProduct_MaterialMappingwindow('" + Convert.ToInt32(ViewState["ProductID"]) + "');", true);
            lnkbtnProductMaterialMapping.Attributes.Add("OnClick", "Open_PP_MProduct_MaterialMappingwindow('" + Convert.ToInt32(ViewState["ProductID"]) + "')");

        }

        protected void lnkbtnPricelistCategroy_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            string varCode, varDesc;
            int varProductID = Convert.ToInt32(ViewState["ProductID"]);
            //varEmpID = Convert.ToInt32((item[pconst_grdLoanSetupNew_EmployeeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdLoanSetupNew_EmployeeID].Controls[0] as RadNumericTextBox).Text);
            varCode = txtCode.Text.Trim();
            varDesc = txtDescription.Text.Trim();
            if (varProductID != 0)
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_pp_MProduct_PricelistCategory_Mappedwindow(" + Convert.ToInt32(ViewState["ProductID"]) + ",'" + varCode + "','" + varDesc + "');", true);
            }
        }



        protected void txtCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, txtCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCode.ID, out My_DataRow);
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

        protected void txtProductGroupCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProductGroup, txtProductGroupCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtProductGroupCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProductGroup, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, "", txtProductGroupCode.Text.Trim(), 0, false, true, false, true, 0);
            ViewState["ImageButtonClicked"] = false;
            hdfProductGroupID.Value = My_DataRow["ID"].ToString();
            txtProductGroupCode.Text = My_DataRow["Code"].ToString();
            txtProductGroup.Text = My_DataRow["Description"].ToString();

            if (hdfProductGroupID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductCategoryCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductGroupCode);
            }
        }

        protected void txtProductBrandCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProductBrand, txtProductBrandCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtProductBrandCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProductBrand, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, "", txtProductBrandCode.Text.Trim(), 0, false, true, false, true, 0);
            ViewState["ImageButtonClicked"] = false;
            hdfProductBrandID.Value = My_DataRow["ID"].ToString();
            txtProductBrandCode.Text = My_DataRow["Code"].ToString();
            txtProductBrand.Text = My_DataRow["Description"].ToString();

            if (hdfProductBrandID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkAlloy);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductBrandCode);
            }
        }







        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes for parameter
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_ProductionPlanning.PP_MProduct_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, txtCode.Text.Trim(), "", 0, 0, false, 0, false, out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchResult = objWS_ProductionPlanning.PP_MProduct_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, txtCode.Text.Trim(), txtDescription.Text.Trim(), Convert.ToInt32(hdfProductGroupID.Value == "" ? "0" : hdfProductGroupID.Value), Convert.ToInt32(hdfProductCategoryID.Value == "" ? "0" : hdfProductCategoryID.Value),
                        chkAlloy.Checked, Convert.ToInt32(hdfAlloyID.Value == "" ? "0" : hdfAlloyID.Value), false, out Sql_MyDataSet, out SQL_MyDataAdapter);
                }
                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["PP_MProduct_DataSet"] = Sql_MyDataSet;
                    Session["PP_MProduct_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    set_Link_Button_Information();
                    Set_Operation_Button();
                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();

                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
            }
            catch (Exception ex)

            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
            finally
            {
                objWS_ProductionPlanning = null;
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
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                int varError_Number = 0;
                DataSet Sql_MyDataSet = new DataSet();

                try
                {
                    Sql_MyDataSet = (DataSet)ViewState["PP_MProduct_DataSet"];

                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows.Count;
                    int varDeletedProductID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows[(int)ViewState["DataSet_RowCounter"]]["ProductID"].ToString());

                    //$$$ If delete from dataset is successful
                    if (Delete_From_DataSet(Sql_MyDataSet))
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_ProductionPlanning.PP_MProduct_Delete(varDeletedProductID);

                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            ViewState["PP_MProduct_DataSet"] = Sql_MyDataSet;

                            //$$$ If only one record was present and that was deleted suceessfully.
                            if ((varTotalCount == 1) && ((int)ViewState["DataSet_RowCounter"] == BL_Common.Common.Const_On_First_Record))
                            {
                                Clear_Page_Control();
                                Set_Operation_Button();
                            }
                            else
                            {
                                //$$$ If last record was deleted and that was deleted suceessfully.
                                if (varTotalCount == ((int)ViewState["DataSet_RowCounter"] + 1))
                                {
                                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                                }
                                Set_Control_Value_From_DataSet();
                                Set_Navigate_Button();
                            }
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                        }
                        //$$$ If delete from database is not successful
                        else
                        {
                            if (varError_Number == BL_Common.Common.Const_Foreign_Key_Violation)
                            {
                                Sql_MyDataSet.RejectChanges();
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString());
                            }
                            else
                            {
                                Sql_MyDataSet.RejectChanges();
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                            }
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                        }
                    }
                    //$$$ If delete from dataset is not successful
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                    }
                }
                catch (Exception ex)

                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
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
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
            }
            catch (Exception ex)

            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
        }

        protected void lnkbtnNext_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] + 1);
                Set_Control_Value_From_DataSet();
                Set_Navigate_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
            }
            catch (Exception ex)

            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            try
            {
                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= (ViewState["PP_MProduct_DataSet"] as DataSet).Tables[pconstDataSet_Table_Product].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(txtRecord.Text) - 1;
                    Set_Control_Value_From_DataSet();
                    Set_Navigate_Button();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveDesiredRecord]["Description"].ToString();
                }
                //$$$ If provided record count information is not valid.
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TotalCountExceed]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRecord);
                }
            }
            catch (Exception ex)

            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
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
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["PP_MProduct_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        ViewState["PP_MProduct_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();

                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Product].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        protected void txtProductCategoryCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProductCategory, txtProductCategoryCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtProductCategoryCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfProductCategoryID.Value = My_DataRow["ID"].ToString();
            txtProductCategoryCode.Text = My_DataRow["Code"].ToString();
            txtProductCategory.Text = My_DataRow["Description"].ToString();

            if (hdfProductCategoryID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkAlloy);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductCategoryCode);
            }
        }

        protected void txtAlloyCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MAlloy, txtAlloyCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtAlloyCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfAlloyID.Value = My_DataRow["ID"].ToString();
            txtAlloyCode.Text = My_DataRow["Code"].ToString();
            txtAlloy.Text = My_DataRow["Description"].ToString();

            if (hdfAlloyID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkUsercanchange);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAlloyCode);
            }

        }



        //protected void lnkbtnProductMapped_Click(object sender, EventArgs e)
        //{
        //    LinkButton lnkbtnViewedit = sender as LinkButton;
        //    GridEditableItem item = (GridEditableItem)lnkbtnViewedit.NamingContainer;
        //    int varProductID = 0;
        //    varProductID = Convert.ToInt32(item["ProductID"].Text);

        //    int varItemID = 0;
        //    varItemID = Convert.ToInt32(item["ItemID"].Text);

        //    Page page = HttpContext.Current.CurrentHandler as Page;
        // ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_Product_ItemMappedwindow('" + varProductID + "','" + varItemID + "')", true);
        //}


        private void ActivateRelatedButtons()
        {
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                lnkbtnAddAdditionalInformation.Enabled = true;
                lnkbtnAddAdditionalInformation.Attributes.Add("OnClick", "Open_Common_AddAdditionalInformationUser('" + Convert.ToInt32(ViewState["ProductID"]) + "' ,'" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct) + "')");


                lnkbtnAddWarrantyInformation.Enabled = true;
                lnkbtnAddWarrantyInformation.Attributes.Add("OnClick", "Open_Warranty_Information('" + Convert.ToInt32(ViewState["ProductID"]) + "' ,'" + Server.UrlEncode(txtCode.Text.Trim()).Replace("'", "\\'") + "','" + Server.UrlEncode(txtDescription.Text.Trim()).Replace("'", "\\'") + "')");
                //lnkbtnAddAdditionalInformation.Attributes.Add("OnClick", "Open_Common_AddAdditionalInformationUser('" + Convert.ToInt32(ViewState["ProductID"]) + "' ,'" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct) + "')");
                // lnkbtnAddWarrantyInformation.Attributes.Add("OnClick", "Open_Warranty_Information(" + Convert.ToInt32(ViewState["CustomerID"]) + " ,'" + Server.UrlEncode(txtCode.Text.Trim()).Replace("'", "\\'") + "','" + Server.UrlEncode(txtDescription.Text.Trim()).Replace("'", "\\'"));//sudhir



                lnkbtnProductDigitalModel.Enabled = true;
                lnkbtnProductDigitalModel.Attributes.Add("OnClick", "Open_MProduct_Digital_Model('" + Convert.ToInt32(ViewState["ProductID"]) + "' ,'" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct) + "')");

                lnkbtnProductTaxMapping.Visible = true;
                lnkbtnProductTaxMapping.Enabled = true;
                //lnkbtnProductTaxMapping.Attributes.Add("OnClick", "Open_ProductTaxMapping('" + Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct) + "','" + Convert.ToInt32(ViewState["ProductID"]) + "','" + txtCode.Text + "','" + txtDescription.Text + "');");
                
            }
            else
            {
                lnkbtnAddWarrantyInformation.Enabled = false;
                lnkbtnAddWarrantyInformation.Attributes.Remove("OnClick");
                lnkbtnAddAdditionalInformation.Enabled = false;
                lnkbtnAddAdditionalInformation.Attributes.Remove("OnClick");

                lnkbtnProductDigitalModel.Enabled = false;
                lnkbtnProductDigitalModel.Attributes.Remove("OnClick");
                lnkbtnProductTaxMapping.Visible = false;
                lnkbtnProductTaxMapping.Enabled = false;
                //lnkbtnProductTaxMapping.Attributes.Remove("OnClick");
            }
            //lnkbtnProductMapped.Attributes.Add("OnClick", "Open_Product_ItemMappedwindow('" + Convert.ToInt32(ViewState["ProductID"] + "',)"));

        }
        protected void chkAlloy_CheckedChanged(object sender, EventArgs e)
        {
            if (chkAlloy.Checked == true)
            {
                txtAlloyCode.ReadOnly = false;
                imgbtnAlloy.Enabled = true;
                chkUsercanchange.Enabled = true;
                txtAlloyCode.Focus();
            }
            else
            {
                txtAlloyCode.ReadOnly = true;
                txtAlloyCode.Text = "";
                txtAlloy.Text = "";
                hdfAlloyID.Value = "";
                chkUsercanchange.Enabled = false;
                chkUsercanchange.Checked = false;
                imgbtnAlloy.Enabled = false;
            }
        }

        protected void chkSelectAll_CheckedChanged(object sender, EventArgs e)
        {
            for (int i = 1; i <= 32; i++)
            {
                (FindControl("ChkTeeth" + i) as CheckBox).Checked = chkSelectAll.Checked;
            }
        }

        protected void grdProcessPlanDetail_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdProcessPlanDetail.DataSource = (DataSet)ViewState["PP_MProduct_Detail"];
            }
        }

        protected void grdProcessPlanDetail_PreRender(object source, EventArgs e)
        {
            try
            {



                if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
                {
                    for (int i = 0; i < grdProcessPlanDetail.Items.Count; i++)
                    {
                        BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdProcessPlanDetail, (ViewState["PP_MProduct_Detail"] as DataSet).Tables[pconstDataSet_Table_ProductDetail], pconst_grdProcessPlanDetail_Edit, pconst_grdProcessPlanDetail_Delete, i);
                    }
                    ViewState["Set_Edit_Delete_Column"] = false;
                    grdProcessPlanDetail.Controls[1].Focus();
                }
            }
            catch (Exception ex)
            {

                ajxmngr.Alert(ex.Message);
            }

        }

        protected void grdProcessPlanDetail_ItemCommand(object source, GridCommandEventArgs e)
        {
            hdfSearchComponent.Value = "";
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e);
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                ViewState["PP_MProduct_Detail"] = null;
                ViewState["PP_MProduct_Detail"] = (ViewState["PP_MProduct_Detail_Original"] as DataSet).Copy();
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
                    if ((grdProcessPlanDetail.EditItems.Count != 0) || (grdProcessPlanDetail.MasterTableView.IsItemInserted == true))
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
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_MProduct_Detail"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_ProductDetail].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_ProductDetail].Rows[e.Item.ItemIndex];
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
                                DataSet_Row[pconst_grdProcessPlanDetail_Delete] = false;
                                DataSet_Row[pconst_grdProcessPlanDetail_ProductID] = 0;

                                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_ProductDetail].Rows.Add(DataSet_Row);

                                ViewState["PP_MProduct_Detail"] = SQL_MyDataSet_Detail_Information;
                                grdProcessPlanDetail.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_ProductDetail].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdProcessPlanDetail_Edit] = true;
                                ViewState["PP_MProduct_Detail"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdProcessPlanDetail.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_MProduct_Detail"];
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_ProductDetail].Rows[e.Item.ItemIndex][pconst_grdProcessPlanDetail_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_ProductDetail].Rows[e.Item.ItemIndex][pconst_grdProcessPlanDetail_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_ProductDetail].Rows[e.Item.ItemIndex][pconst_grdProcessPlanDetail_Delete].ToString()));
                    ViewState["PP_MProduct_Detail"] = SQL_MyDataSet_Detail_Information;
                }

            }
            catch (Exception ex)

            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdProcessPlanDetail);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdProcessPlanDetail_CaseTypeID)
                {
                    ajxmngr.Alert("Please Provide Case Type");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdProcessPlanDetail, varItemIndex, pconst_grdProcessPlanDetail_CaseTypeID);
                }

                if (varColumnUniqueName == pconst_grdProcessPlanDetail_ProcessPlanID)
                {
                    ajxmngr.Alert((ViewState["PP_MProduct_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdProcessPlanDetail, varItemIndex, pconst_grdProcessPlanDetail_ProcessPlanCode);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdProcessPlanDetail, varItemIndex, pconst_grdProcessPlanDetail_ProcessPlan);
                    }
                }
            }
            catch (Exception ex)

            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdProcessPlanDetail);
            }
        }

        protected void grdProcessPlanDetail_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdProcessPlanDetail_Row"] = e;
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdProcessPlanDetail_ProcessPlanCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdProcessPlanDetail_ProcessPlanCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtProcessplan_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcessPlan, ((e.Item as GridEditableItem)[pconst_grdProcessPlanDetail_ProcessPlanCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdProcessPlanDetail_ProcessPlanCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdProcessPlanDetail.ID);

                    ((e.Item as GridEditableItem)[pconst_grdProcessPlanDetail_OrganizationUnitCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdProcessPlanDetail_OrganizationUnitCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtOrganizationUnit_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, ((e.Item as GridEditableItem)[pconst_grdProcessPlanDetail_OrganizationUnitCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdProcessPlanDetail_OrganizationUnitCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdProcessPlanDetail.ID);

                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdProcessPlanDetail_ProcessPlan].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdProcessPlanDetail_ProcessPlan].Controls[0] as TextBox).TextChanged += new EventHandler(txtProcessplan_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcessPlan, ((e.Item as GridEditableItem)[pconst_grdProcessPlanDetail_ProcessPlan].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdProcessPlanDetail_ProcessPlan.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdProcessPlanDetail.ID);

                    ((e.Item as GridEditableItem)[pconst_grdProcessPlanDetail_OrganizationUnit].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdProcessPlanDetail_OrganizationUnit].Controls[0] as TextBox).TextChanged += new EventHandler(txtOrganizationUnit_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, ((e.Item as GridEditableItem)[pconst_grdProcessPlanDetail_OrganizationUnit].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdProcessPlanDetail_OrganizationUnit.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdProcessPlanDetail.ID);

                }
            }
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcessPlan))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdProcessPlanDetail_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtProcessplan_TextChanged(((e1.Item as GridEditableItem)[pconst_grdProcessPlanDetail_ProcessPlanCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtProcessplan_TextChanged(((e1.Item as GridEditableItem)[pconst_grdProcessPlanDetail_ProcessPlan].Controls[0] as TextBox), e);
                    }
                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdProcessPlanDetail_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtOrganizationUnit_TextChanged(((e1.Item as GridEditableItem)[pconst_grdProcessPlanDetail_OrganizationUnitCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtOrganizationUnit_TextChanged(((e1.Item as GridEditableItem)[pconst_grdProcessPlanDetail_OrganizationUnit].Controls[0] as TextBox), e);
                    }
                }
            }
        }

        protected void txtProcessplan_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcessPlan, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdProcessPlanDetail_ProcessPlanCode.ToString()), out My_DataRow);
            ViewState["SearchComponentButtonClicked"] = false;
            (varGridEditableItem[pconst_grdProcessPlanDetail_ProcessPlanID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdProcessPlanDetail_ProcessPlanCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdProcessPlanDetail_ProcessPlan].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            if ((varGridEditableItem[pconst_grdProcessPlanDetail_ProcessPlanID].Controls[0] as RadNumericTextBox).Text != "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdProcessPlanDetail_OrganizationUnitCode].Controls[0] as TextBox);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdProcessPlanDetail_OrganizationUnit].Controls[0] as TextBox);
                }
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdProcessPlanDetail_ProcessPlanCode].Controls[0] as TextBox);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdProcessPlanDetail_ProcessPlan].Controls[0] as TextBox);
                }
            }
        }


        protected void txtOrganizationUnit_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdProcessPlanDetail_OrganizationUnitCode.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, (sender as TextBox).Text.ToString());

            ViewState["SearchComponentButtonClicked"] = false;
            (varGridEditableItem[pconst_grdProcessPlanDetail_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdProcessPlanDetail_OrganizationUnitCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdProcessPlanDetail_OrganizationUnit].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            if ((varGridEditableItem[pconst_grdProcessPlanDetail_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdProcessPlanDetail_IsDefault].Controls[0] as CheckBox);
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdProcessPlanDetail_OrganizationUnitCode].Controls[0] as TextBox);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdProcessPlanDetail_OrganizationUnit].Controls[0] as TextBox);
                }
            }
        }


        protected void grdProcessPlanDetail_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdProcessPlanDetail, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdProcessPlanDetail, e);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                //multilanguage          
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdProcessPlanDetail, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdProcessPlanDetail_ProcessPlanCode].Controls[0] as TextBox), (item[pconst_grdProcessPlanDetail_IsDefault].Controls[0] as CheckBox));
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdProcessPlanDetail, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdProcessPlanDetail_CaseTypeID].Controls[0] as RadComboBox), (item[pconst_grdProcessPlanDetail_IsDefault].Controls[0] as CheckBox));
                }
                 (item[pconst_grdProcessPlanDetail_CaseTypeID].Controls[0] as RadComboBox).Height = 70;

            }
            if (e.Item is GridCommandItem)
            {
                Session["Code"] = (e.Item as GridCommandItem).FindControl("lblFixedColumnValue");
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    hdfItemCommandLabelName.Value = pconst_grdProcessPlanDetail_ProcessPlanCode + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                }
                else
                {
                    hdfItemCommandLabelName.Value = pconst_grdProcessPlanDetail_ProcessPlan + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                }
            }
        }






        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
            //Exit
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct);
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(txtCode);
                                            varControlArrayList.Add(txtDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);
                                            if ((txtCode.Text != "") && (txtDescription.Text != ""))
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProductGroup:
                                    {
                                        if (varSearchComponent[2].ToString() == txtProductGroupCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfProductGroupID);
                                            varControlArrayList.Add(txtProductGroupCode);
                                            varControlArrayList.Add(txtProductGroup);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfProductGroupID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductCategoryCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductGroupCode);
                                            }
                                        }
                                    }
                                    break;


                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProductBrand:
                                    {
                                        if (varSearchComponent[2].ToString() == txtProductBrandCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfProductBrandID);
                                            varControlArrayList.Add(txtProductBrandCode);
                                            varControlArrayList.Add(txtProductBrand);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfProductBrandID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkAlloy);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductBrandCode);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProductCategory:
                                    {
                                        if (varSearchComponent[2].ToString() == txtProductCategoryCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfProductCategoryID);
                                            varControlArrayList.Add(txtProductCategoryCode);
                                            varControlArrayList.Add(txtProductCategory);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfProductCategoryID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductBrandCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductCategoryCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MAlloy:
                                    {
                                        if (varSearchComponent[2].ToString() == txtAlloyCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfAlloyID);
                                            varControlArrayList.Add(txtAlloyCode);
                                            varControlArrayList.Add(txtAlloy);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfAlloyID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkUsercanchange);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAlloyCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcessPlan:
                                    {
                                        if (varSearchComponent_Grid[2] == grdProcessPlanDetail.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdProcessPlanDetail_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdProcessPlanDetail_ProcessPlanCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdProcessPlanDetail_ProcessPlanID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdProcessPlanDetail_ProcessPlanCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdProcessPlanDetail_ProcessPlan].Controls[0] as TextBox);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                if (((e1.Item as GridEditableItem)[pconst_grdProcessPlanDetail_ProcessPlanID].Controls[0] as RadNumericTextBox).Text != "")
                                                {
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdProcessPlanDetail_OrganizationUnitCode].Controls[0] as TextBox);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdProcessPlanDetail_OrganizationUnit].Controls[0] as TextBox);
                                                    }
                                                }
                                                else
                                                {
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdProcessPlanDetail_ProcessPlanCode].Controls[0] as TextBox);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdProcessPlanDetail_ProcessPlan].Controls[0] as TextBox);
                                                    }
                                                }
                                                hdfSearchComponent.Value = "";
                                            }
                                            Session["grdProcessPlanDetail_Row"] = null;
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser:
                                    {
                                        if (varSearchComponent_Grid[2] == grdProcessPlanDetail.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdProcessPlanDetail_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdProcessPlanDetail_OrganizationUnitCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdProcessPlanDetail_OrganizationUnitID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdProcessPlanDetail_OrganizationUnitCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdProcessPlanDetail_OrganizationUnit].Controls[0] as TextBox);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                if (((e1.Item as GridEditableItem)[pconst_grdProcessPlanDetail_ProcessPlanID].Controls[0] as RadNumericTextBox).Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdProcessPlanDetail_IsDefault].Controls[0] as CheckBox);
                                                }
                                                else
                                                {
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdProcessPlanDetail_ProcessPlanCode].Controls[0] as TextBox);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdProcessPlanDetail_ProcessPlan].Controls[0] as TextBox);
                                                    }
                                                }
                                                hdfSearchComponent.Value = "";
                                            }
                                            Session["grdProcessPlanDetail_Row"] = null;
                                        }
                                    }
                                    break;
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
        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbProduteDesign, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_Design, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbHours, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_Hours, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 0);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbWarrantyCardTemplate, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_WarrantyCardTemplate, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbProductType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProductType, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSalesCategory, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_SalesCategory, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDentalType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_Dental_Type, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStep, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SA_Stepes, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbRestorationType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_TRestorationType, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbJobDesign, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_JobDesign, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmdJobStageIDs, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_MJobStage, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbJobDesign, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_JobDesign, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 1, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbQualityMeasuring, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MQualityMeasuring, BL_Common.Common.Enum_ComboListType.Clt_Boundid);//rupesh

            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);

        }
        protected void chkIsDesigningProduct_CheckedChanged(object sender, EventArgs e)
        {
            IsDesigningProduct();
        }
        protected void chkPrintWarrantyCard_CheckedChanged(object sender, EventArgs e)
        {
            if (chkPrintWarrantyCard.Checked == true)
            {
                lblWarrantyCardTemplate.Font.Bold = true;
                cmbWarrantyCardTemplate.Enabled = true;
                txtwarrantyText.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbWarrantyCardTemplate);
            }
            else
            {
                cmbWarrantyCardTemplate.SelectedValue = "0";
                lblWarrantyCardTemplate.Font.Bold = false;
                cmbWarrantyCardTemplate.Enabled = false;
                
            }
        }

        protected void chkQualityMeasuring_CheckedChanged(object sender, EventArgs e)
        {
            if (chkQualityMeasuring.Checked == true)
            {
                lblQualityMeasuring.Font.Bold = true;
                cmbQualityMeasuring.Enabled = true;
               
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbQualityMeasuring);
            }
            else
            {
                cmbQualityMeasuring.SelectedValue = "0";
                lblQualityMeasuring.Font.Bold = false;
                cmbQualityMeasuring.Enabled = false;
               
            }
        }

        protected void chkSMS_Download_CheckedChanged(object sender, EventArgs e)
        {
            if (chkSMS_Download.Checked == true)
            {
                lblMinutes.Font.Bold = true;
                txtMinutes.Enabled = true;
            }
            else
            {
                lblMinutes.Font.Bold = false;
                txtMinutes.Enabled = false;
                txtMinutes.Text = "";
            }
        }

        protected void chkSMS_Upload_CheckedChanged(object sender, EventArgs e)
        {
            if (chkSMS_Upload.Checked == true)
            {
                lblMinutes_Upload.Font.Bold = true;
                txtMinutes_Upload.Enabled = true;
            }
            else
            {
                lblMinutes_Upload.Font.Bold = false;
                txtMinutes_Upload.Enabled = false;
                txtMinutes_Upload.Text = "";
            }
        }

        protected void IsDesigningProduct()
        {
            if (chkIsDesigningProduct.Checked == true)
            {
                lblProduteDesign.Font.Bold = true;
                cmbProduteDesign.Enabled = true;
                lblHours.Font.Bold = true;
                cmbHours.Enabled = true;
                chkSMS_Download.Font.Bold = true;
                chkSMS_Download.Enabled = true;
                chkSMS_Upload.Font.Bold = true;
                chkSMS_Upload.Enabled = true;
                if (chkSMS_Download.Checked == true)
                {
                    lblMinutes.Font.Bold = true;
                    txtMinutes.Enabled = true;
                }
                else
                {
                    lblMinutes.Font.Bold = false;
                    txtMinutes.Enabled = false;
                }
                if (chkSMS_Upload.Checked == true)
                {
                    lblMinutes_Upload.Font.Bold = true;
                    txtMinutes_Upload.Enabled = true;
                }
                else
                {
                    lblMinutes_Upload.Font.Bold = false;
                    txtMinutes_Upload.Enabled = false;
                }
            }
            else
            {
                cmbProduteDesign.SelectedValue = "0";
                lblProduteDesign.Font.Bold = false;
                cmbProduteDesign.Enabled = false;
                cmbHours.SelectedValue = "0";
                lblHours.Font.Bold = false;
                cmbHours.Enabled = false;

                chkSMS_Download.Enabled = false;
                chkSMS_Download.Font.Bold = false;
                chkSMS_Download.Checked = false;
                chkSMS_Upload.Enabled = false;
                chkSMS_Upload.Font.Bold = false;
                chkSMS_Upload.Checked = false;
                txtMinutes.Enabled = false;
                txtMinutes_Upload.Enabled = false;
                lblMinutes.Font.Bold = false;
                lblMinutes_Upload.Font.Bold = false;
            }
        }

        //rupesh
        protected void set_Link_Button_Information()
        {
            if ((bool)ViewState["ScreenInEditMode"])
            {
                ActivateRelatedButtons();
            }
            else
            {
                DeactivateRelatedButtons();
            }
        }

        private void DeactivateRelatedButtons()
        {
            lnkbtnAddAdditionalInformation.Attributes.Remove("OnClick");
            lnkbtnAddWarrantyInformation.Attributes.Remove("OnClick");

        }
        protected void dsCaseTypeID_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsCaseTypeID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_CaseType, objLogin_Information.LoginLanguageID, true);
        }
        public void PAgeFill(string page)
        {
            string[] arrays = page.Split(',');
            for (int i = 0; i < arrays.Length; i++)
            {
                for (int j = 0; j < cmbJobDesign.Items.Count; j++)
                {
                    if ((cmbJobDesign.Items[j].FindControl("lblJobDesignID") as Label).Text == arrays[i].ToString())
                    {
                        (cmbJobDesign.Items[j].FindControl("chkJobDesign") as CheckBox).Checked = true;
                    }
                }
            }
        }
        public void PAgeFillJobStage(string page)
        {
            string[] arrays = page.Split(',');
            for (int i = 0; i < arrays.Length; i++)
            {
                for (int j = 0; j < cmdJobStageIDs.Items.Count; j++)
                {
                    if ((cmdJobStageIDs.Items[j].FindControl("lblcmdJobStageIDs") as Label).Text == arrays[i].ToString())
                    {
                        (cmdJobStageIDs.Items[j].FindControl("chkcmdJobStageIDs") as CheckBox).Checked = true;
                    }
                }
            }
        }

        protected void cmbDentalType_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if(cmbDentalType.SelectedValue == "2") // --Smile Aligner
            {
                cmbStep.Enabled = true;
                lblStep.Font.Bold = true;
            }
            else
            {
                cmbStep.SelectedValue = "0";
                cmbStep.Enabled =false;
                lblStep.Font.Bold = false;
            }
        }

        protected void lnkbtnProductTaxMapping_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
          
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_ProductTaxMapping('" + Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct) + "','" + Convert.ToInt32(ViewState["ProductID"]) + "','" + txtCode.Text + "','" + txtDescription.Text + "');", true);

        }
    }
}



