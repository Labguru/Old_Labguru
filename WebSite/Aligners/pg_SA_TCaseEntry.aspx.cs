using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;
using Telerik.Web.UI;
using System.Configuration;
using System.Collections;
using CrystalDecisions.CrystalReports.Engine;
using System.Drawing;
using System.IO;
using FireBaseProject.DataBase;
using BL_Common;

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_SA_TCaseEntry : System.Web.UI.Page
    {
        //*** Replace PP_TJobEntry With the your table name
        //*** Replace WS_ProductionPlanning With Your Module Name
        //*** Add Form related Message In Table.

        const string pconst_JobEntryLOCID = "JobEntryLocationID";
        const string pconst_JobEntryLOCCode = "JobEntryLOCCode";
        const string pconst_JobEntryLOC = "JobEntryLOC";
        const string pconst_grdBlankSpace = "&nbsp;";
        const string pconst_JobEntry_Source = BL_Common.Common.PP_TJOBENTRY_SOURCE_ALIGNERS;

        public List<BL_Common.PP_TJobEntry_OtherInfoDTO> ViewStateOtherInfo
        {
            get
            {
                return ViewState["ViewStateOtherInfo"] as List<BL_Common.PP_TJobEntry_OtherInfoDTO>;
            }
            set
            {
                ViewState["ViewStateOtherInfo"] = value;
            }
        }

        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_TJobEntry = 0;
        const byte pconstDataSet_Table_PP_TJobEntryDetail = 0;


        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        int pvarDataSet_RowCounter;
        string[] varShadePreference = new string[32];
        public static string[] varTeethstructure = new string[32];

        const string pconst_ProductToothNumberSequenceID = "ToothNumberSequenceID";
        const string pconst_AvailableTeethNumber = "TeethNumber";

        const string pconst_Edit = "Edit";
        const string pconst_Delete = "Delete";
        const string pconst_ToothDetailID = "ToothDetailID";
        const string pconst_ReferenceID = "ModuleReferenceID";
        const string pconst_JobEntryDetailID = "JobEntryDetailID";
        const string pconst_ToothNumberSequenceID = "ToothNumberSequenceID";
        const string pconst_JobDesignID = "JobDesignID";
        const string pconst_JobDesignCode = "JobDesignCode";
        const string pconst_JobDesign = "JobDesign";
        const string pconst_ShadeID = "ShadeID";
        const string pconst_ShadeID_Old = "ShadeID_Old";
        const string pconst_ShadeCode = "ShadeCode";
        const string pconst_Shade = "Shade";
        const string pconst_JobPreferenceID = "JobPreferenceID";
        const string pconst_JobPreferenceCode = "JobPreferenceCode";
        const string pconst_JobPreference = "JobPreference";
        const string pconst_HasMultipalShade = "HasMultipalShade";


        const string pconst_grdDetailInformation_Edit = "Edit";
        const string pconst_grdDetailInformation_Delete = "Delete";
        const string pconst_grdDetailInformation_JobEntryDetailID = "JobEntryDetailID";
        const string pconst_grdDetailInformation_ReferenceID = "ModuleReferenceID";
        const string pconst_grdDetailInformation_JobEntryID = "JobEntryID";
        const string pconst_grdDetailInformation_ProductID = "ProductID#";
        const string pconst_grdDetailInformation_ProductCode = "ProductCode";
        const string pconst_grdDetailInformation_Product = "Product";
        const string pconst_grdDetailInformation_JobDesignID = "JobDesignID#";
        const string pconst_grdDetailInformation_JobDesignCode = "JobDesignCode";
        const string pconst_grdDetailInformation_JobDesign = "JobDesign";
        const string pconst_grdDetailInformation_SelectedToothNumber = "SelectedToothNumber";
        const string pconst_grdDetailInformation_ToothNumberSequenceID = "ToothNumberSequenceID";
        const string pconst_grdDetailInformation_NoOfUnit = "NoOfUnit";

        const string pconst_grdDetailInformation_UpperAligner = "UpperAligner";
        const string pconst_grdDetailInformation_LowerAligner = "LowerAligner";

        const string pconst_grdDetailInformation_Weight = "Weight";
        const string pconst_grdDetailInformation_Price = "Price";
        const string pconst_grdDetailInformation_PriceListPrice = "PriceListPrice";
        const string pconst_grdDetailInformation_PriceAfterDiscount = "PriceAfterDiscount";
        const string pconst_grdDetailInformation_RefPrice = "RefPrice";
        const string pconst_grdDetailInformation_RefPriceListPrice = "RefPriceListPrice";

        const string pconst_grdDetailInformation_AlloyID = "AlloyID";
        const string pconst_grdDetailInformation_AlloyComID = "AlloyID";
        const string pconst_grdDetailInformation_AlloyCode = "AlloyCode@";
        const string pconst_grdDetailInformation_Alloy = "Alloy$";
        const string pconst_grdDetailInformation_AlloyComCode = "AlloyCode";
        const string pconst_grdDetailInformation_AlloyCom = "Alloy";
        const string pconst_grdDetailInformation_IsStageDesignWise = "RequiredDesignWise";
        const string pconst_grdDetailInformation_UserCanChangeAlloy = "UserCanChangeAlloy";
        const string pconst_grdDetailInformation_ProcessPlanID = "ProcessPlanID";
        const string pconst_grdDetailInformation_Latest = "Latest";
        const string pconst_grdDetailInformation_Remark = "Remark";
        const string pconst_grdDetailInformation_Remark1 = "Remark1";
        const string pconst_grdDetailInformation_Createdby = "Createdby";
        const string pconst_grdDetailInformation_CreationDate = "CreationDate";
        const string pconst_grdDetailInformation_ModifyBy = "ModifyBy";
        const string pconst_grdDetailInformation_ModificationDate = "ModificationDate";
        const string pconst_grdDetailInformation_JobEntryDesignDetailID = "JobEntryDesignDetailID";
        const string pconst_grdDetailInformation_CouponCode = "CouponCode";
        const string pconst_grdDetailInformation_RequiredShade = "RequiredShade";
        const string pconst_grdDetailInformation_IsProductChange = "IsProductChange";


        const int pconst_grdDetailInformation_ColIndex_Edit = 0;
        const int pconst_grdDetailInformation_ColIndex_Delete = 1;
        const int pconst_grdDetailInformation_ColIndex_JobEntryDetailID = 2;
        const int pconst_grdDetailInformation_ColIndex_ReferenceID = 3;
        const int pconst_grdDetailInformation_ColIndex_JobEntryID = 4;
        const int pconst_grdDetailInformation_ColIndex_ProductID = 5;
        const int pconst_grdDetailInformation_ColIndex_ProductCode = 6;
        const int pconst_grdDetailInformation_ColIndex_Product = 7;
        const int pconst_grdDetailInformation_ColIndex_JobDesignID = 8;
        const int pconst_grdDetailInformation_ColIndex_JobDesignCode = 9;
        const int pconst_grdDetailInformation_ColIndex_JobDesign = 10;
        const int pconst_grdDetailInformation_ColIndex_Price = 11;
        const int pconst_grdDetailInformation_ColIndex_UpperAligner = 12;
        const int pconst_grdDetailInformation_ColIndex_LowerAligner = 13;
        const int pconst_grdDetailInformation_ColIndex_NoOfUnit = 14;




        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button(((Session["PP_TJobEntry_AL_DataSet"] as DataSet) == null ? null : (Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
                BL_Common.Form_Common_Method.Set_Navigate_Button(((Session["PP_TJobEntry_AL_DataSet"] as DataSet) == null ? null : (Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton_Top);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }
        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, true);
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton_Top, true);
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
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
                ViewState["JobEntryID"] = (Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["JobEntryID"].ToString();
                ViewState["ReferenceID"] = (Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();

                dtpTransactiondate.SelectedDate = Convert.ToDateTime((Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["Transactiondate"]);
                txtReferenceEntryNo.Text = (Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["ReferenceEntryNo"].ToString();
                dtpEntryDate.SelectedDate = Convert.ToDateTime((Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["EntryDate"]);
                txtPatient.Text = (Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["Patient"].ToString();
                string strGender = (Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["Gender"].ToString();
                if (strGender == "F")
                    rblistGender.SelectedIndex = 1;
                else if (strGender == "M")
                    rblistGender.SelectedIndex = 0;
                else
                    rblistGender.SelectedIndex = -1;

                if ((Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["ExpectedDeliveryDate"] == DBNull.Value)
                {
                    dtpExpectedDeliveryDate.SelectedDate = null;
                }
                else
                {
                    if (Convert.ToDateTime((Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["ExpectedDeliveryDate"]) == objLogin_Information.NullDate)
                    {
                        dtpExpectedDeliveryDate.SelectedDate = null;
                    }
                    else
                    {
                        dtpExpectedDeliveryDate.SelectedDate = Convert.ToDateTime((Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["ExpectedDeliveryDate"]);
                    }
                }

                if ((Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["Production_DueDate"] == DBNull.Value)
                {
                    dtpExpectedDeliveryDate_New.SelectedDate = null;
                }
                else
                {
                    if (Convert.ToDateTime((Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["Production_DueDate"]) == objLogin_Information.NullDate)
                    {
                        dtpExpectedDeliveryDate_New.SelectedDate = null;
                    }
                    else
                    {
                        dtpExpectedDeliveryDate_New.SelectedDate = Convert.ToDateTime((Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["Production_DueDate"]);
                    }
                }

                cmbJobTypeSoftwareSubComponent.SelectedValue = (Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["JobTypeSoftwareSubComponentID"].ToString();
                EnableControlsOnJobType(Convert.ToInt16(cmbJobTypeSoftwareSubComponent.SelectedValue));


                hdfCustomerID.Value = (Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["CustomerID"].ToString();
                hdfReferenceCustomerID.Value = (Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["ReferenceCustomerID"].ToString();

                hdfBranchID.Value = (Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["BranchID"].ToString();
                txtRemarks.Text = (Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["Remark"].ToString();
                hdfOrganizationUnitID.Value = (Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOrganizationUnitCode.Text = (Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationUnit.Text = (Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();
                hdfOUCalendarStartingDate.Value = (Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["OUCalendarStartingDate"].ToString();

                rbNone.Checked = false;
                rbUrgentCase.Checked = false;
                rbOneDyRus.Checked = false;
                rbTwoDyRus.Checked = false;
                rbOnedayExtra.Checked = false;

                rbUrgentCase.Checked = Convert.ToBoolean((Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["EmergencyJob"]);
                rbOneDyRus.Checked = Convert.ToBoolean((Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["OneDayRush"]);
                rbTwoDyRus.Checked = Convert.ToBoolean((Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["TwoDayRush"]);
                rbOnedayExtra.Checked = Convert.ToBoolean((Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["OneDayExtra"]);
                chkFullAndFinal.Checked = Convert.ToBoolean((Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["FullAndFinal"]);
                hdfDoctorID.Value = (Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["DoctorID"].ToString();

                chkBadImpression.Checked = Convert.ToBoolean((Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["BadJobEntry"]);
                chkLabRedo.Checked = Convert.ToBoolean((Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["chkLabRedo"]);
                if (chkLabRedo.Checked)
                {
                    cmbLabRedo.Enabled = true;
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbLabRedo, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MReason, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry), objLogin_Information.LoginLanguageID, objLogin_Information.LoginLanguageID, "", 4, 0);
                    cmbLabRedo.SelectedValue = (Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["LabRedoReasonID"].ToString();
                }
                else
                {
                    cmbLabRedo.Items.Clear();
                    cmbLabRedo.Enabled = false;
                }
                chkDoctorRedo.Checked = Convert.ToBoolean((Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["chkDoctorRedo"]);
                if (chkDoctorRedo.Checked)
                {
                    cmbDoctorRedo.Enabled = true;
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDoctorRedo, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MReason, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry), objLogin_Information.LoginLanguageID, objLogin_Information.LoginLanguageID, "", 5, 0);
                    cmbDoctorRedo.SelectedValue = (Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["DoctorRedoReasonID"].ToString();
                }
                else
                {
                    cmbDoctorRedo.Items.Clear();
                    cmbDoctorRedo.Enabled = false;
                }
                cmbBadReasonCode.SelectedValue = (Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["BadReasionID"].ToString();

                cmbRedoAttempt.SelectedValue = (Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["RedoAttempt"].ToString();
                cmbJobEntryLocation.SelectedValue = (Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["JobEntryLocationID"].ToString();
                cmbAttention.SelectedValue = (Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["AttentionID"].ToString();

                hdfIsGroupCustomer.Value = (Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["IsGroupCustomer"].ToString();
                hdfPreferenceFeedBackID.Value = (Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["PreferenceFeedBackID"].ToString();

                txtReferenceImpressionNo.Text = (Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["ReferenceJobEntryNo"].ToString();
                hdfReferenceJobEntryID.Value = (Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["ReferenceJobEntryID"].ToString();
                hdfReferenceJobEntryReferenceID.Value = (Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["ReferenceJobEntryReferenceID"].ToString();
                cmbApprovedBy.SelectedValue = (Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["ApprovedByID"].ToString();
                cmbCaseAction.SelectedValue = (Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["CaseActionID"].ToString();

                chkIsDigitalCase.Checked = Convert.ToBoolean((Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["IsDigitalCase"]);

                cmbCorrectionAttempt.SelectedValue = (Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["CorrectionAttempt"].ToString();

                //if (chkIsDigitalCase.Checked == true)
                //{
                //    cmbApprovedBy.Enabled = true;
                //}
                //else
                //{
                //    cmbApprovedBy.SelectedValue = "0";
                //    cmbApprovedBy.Enabled = true;
                //}

                ViewState["ThirdPartyLab"] = (Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["ThirdPartylabID"].ToString();



                txtTransactionnumber.Text = (Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["Transactionnumber"].ToString();
                txtNumberingTypeDescription.Text = (Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["NumberingSystemDetail"].ToString();
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                cmbNumberingType.SelectedValue = (Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["NumberingSystemDetailID"].ToString();

                Set_Numbering_System_ViewState();
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnitCode.Enabled = false;
                cmbJobTypeSoftwareSubComponent.Enabled = false;
                cmbNumberingType.Enabled = false;


                hdfPatientEntryID.Value = (Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["PatientEntryID"].ToString();
                hdfPatientReferenceID.Value = (Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["PatientReferenceID"].ToString();
                txtPatientEntryCode.Text = (Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["PatientTransactionNumber"].ToString();
                txtAge.Text = (Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["Age"].ToString();
                ViewState["PatientReferenceID"] = hdfPatientReferenceID.Value;

                cmbStep.SelectedValue = (Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["StepID"].ToString();
                cmbFabricationMode.SelectedValue = (Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["FabricationModeID"].ToString();

                cmbStep.Enabled = false;
                cmbFabricationMode.Enabled = false;
                txtPatientEntryCode.Enabled = false;
                imgPatientEntry.Enabled = false;
                if (cmbCaseAction.SelectedValue == "0")
                {
                    cmbCaseAction.Enabled = true;
                }
                else
                {
                    cmbCaseAction.Enabled = false;
                }
                cmbVirtualStep.Enabled = false;
                btnVirtualSetup.Enabled = false;

                if (Convert.ToInt32(cmbStep.SelectedValue == "" ? "0" : cmbStep.SelectedValue) == (int)BL_Common.Common.Enum_SA_CaseEntry_Stage.Fabrication)
                {
                    grdDetailInformation.Columns[pconst_grdDetailInformation_ColIndex_NoOfUnit].Visible = true;
                    grdDetailInformation.Columns[pconst_grdDetailInformation_ColIndex_UpperAligner].Visible = true;
                    grdDetailInformation.Columns[pconst_grdDetailInformation_ColIndex_LowerAligner].Visible = true;

                }
                else
                {
                    grdDetailInformation.Columns[pconst_grdDetailInformation_ColIndex_NoOfUnit].Visible = false;
                    grdDetailInformation.Columns[pconst_grdDetailInformation_ColIndex_UpperAligner].Visible = false;
                    grdDetailInformation.Columns[pconst_grdDetailInformation_ColIndex_LowerAligner].Visible = false;
                }

                if (Convert.ToInt32(cmbFabricationMode.SelectedValue == "" ? "0" : cmbFabricationMode.SelectedValue) != 3
                && Convert.ToInt32(cmbFabricationMode.SelectedValue == "" ? "0" : cmbFabricationMode.SelectedValue) != 0
                && Convert.ToInt32(cmbFabricationMode.SelectedValue == "" ? "0" : cmbFabricationMode.SelectedValue) != 4)
                {

                    lblVirtualStep.Font.Bold = true;
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbVirtualStep, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SA_VirtualStep, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt32(hdfPatientEntryID.Value == "" ? "0" : hdfPatientEntryID.Value),
                        Convert.ToInt32(hdfPatientReferenceID.Value == "" ? "0" : hdfPatientReferenceID.Value), Convert.ToInt32(cmbStep.SelectedValue == "" ? "0" : cmbStep.SelectedValue));

                    cmbVirtualStep.SelectedValue = (Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["VirtualStepID"].ToString();
                    cmbVirtualStep_SelectedIndexChanged(null, null);
                    btnVirtualSetup.Enabled = true;
                }
                else
                {
                    lblVirtualStep.Font.Bold = false;
                    cmbVirtualStep.ClearSelection();
                    btnVirtualSetup.Enabled = false;
                }

                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["JobEntryID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, false);

                Search_OtherDetail_Information(Convert.ToInt32(ViewState["JobEntryID"]), Convert.ToInt32(ViewState["ReferenceID"]), txtTransactionnumber.Text.Trim());
                Set_OtherDetail_Dataset();
                ActivateRelatedButtons();

                cmbCaseType.SelectedValue = (Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["CaseTypeID"].ToString();
                cmbCaseType.Enabled = false;
                cmbDigitalDentist.SelectedValue = (Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["DigitalDentistID"].ToString();

                if (cmbCaseType.SelectedValue == Convert.ToInt16(BL_Common.Common.Enum_CaseType.Digital).ToString()) //Digital
                {
                    cmbDigitalDentist.Enabled = true;
                }
                else
                {
                    cmbDigitalDentist.SelectedValue = "0";
                    cmbDigitalDentist.Enabled = false;
                }

                //if (Convert.ToInt16(cmbJobTypeSoftwareSubComponent.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Correction))
                //{
                //    lnkbtnProcess.Visible = true;
                //    Search_Detail_Information_Process(Convert.ToInt32(ViewState["JobEntryID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(hdfProductID.Value), Convert.ToInt32(hdfDefultProcessPlanID.Value), Convert.ToInt32(hdfJobDesign.Value));
                //}
                //else
                //{
                //    lnkbtnProcess.Visible = false;
                //}

                lblCreatedBy.Text = (Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = (Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModifyBy.Text = (Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = (Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();

                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord.Text = (Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows.Count.ToString();
                txtRecordTop.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord_Top.Text = (Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows.Count.ToString();

                cmbPlanType.SelectedValue = (Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["PlanTypeID"].ToString();

                GridColumnhide();
                if (Convert.ToBoolean((Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["InvoiceGenerated"]) == true)
                {
                    btnSave.Enabled = false;
                    btnSave_Top.Enabled = false;
                }
                else
                {
                    btnSave.Enabled = true;
                    btnSave_Top.Enabled = true;
                }
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCorrectionJob, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MReason, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry), objLogin_Information.LoginLanguageID, objLogin_Information.LoginLanguageID, "", 2, 0);
                cmbCorrectionJob.SelectedValue = (Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["CorrectionReasionID"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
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
                Sql_MyDataSet = (Session["PP_TJobEntry_AL_DataSet"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["JobTypeSoftwareSubComponentID"] = Convert.ToInt32(cmbJobTypeSoftwareSubComponent.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["NumberingSystemDetail"] = txtNumberingTypeDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["Transactionnumber"] = txtTransactionnumber.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["Transactiondate"] = dtpTransactiondate.SelectedDate;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["ReferenceEntryNo"] = txtReferenceEntryNo.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["EntryDate"] = dtpEntryDate.SelectedDate;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["Patient"] = txtPatient.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["Gender"] = rblistGender.SelectedItem != null ? rblistGender.SelectedItem.Value : "";
                if (dtpExpectedDeliveryDate.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["ExpectedDeliveryDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["ExpectedDeliveryDate"] = dtpExpectedDeliveryDate.SelectedDate;
                }

                if (dtpExpectedDeliveryDate_New.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["Production_DueDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["Production_DueDate"] = dtpExpectedDeliveryDate_New.SelectedDate;
                }

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["CustomerID"] = Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["BranchID"] = Convert.ToInt32(hdfBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBranchID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemarks.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"] = hdfOrganizationUnitID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["OrganizationUnit"] = txtOrganizationUnit.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["EmergencyJob"] = rbUrgentCase.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["OneDayRush"] = rbOneDyRus.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["TwoDayRush"] = rbTwoDyRus.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["OneDayExtra"] = rbOnedayExtra.Checked;

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["BadJobEntry"] = chkBadImpression.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["BadReasionID"] = cmbDoctorRedo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDoctorRedo.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["chkLabRedo"] = chkLabRedo.Checked;
                if (chkLabRedo.Checked)
                {
                    cmbLabRedo.Enabled = true;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["LabRedoReasonID"] = cmbLabRedo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbLabRedo.SelectedValue;
                }
                else
                {
                    cmbLabRedo.Enabled = false;
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["chkDoctorRedo"] = chkDoctorRedo.Checked;
                if (chkDoctorRedo.Checked)
                {
                    cmbDoctorRedo.Enabled = true;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["DoctorRedoReasonID"] = cmbDoctorRedo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDoctorRedo.SelectedValue;
                }
                else
                {
                    cmbDoctorRedo.Enabled = false;
                }

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["RedoAttempt"] = cmbRedoAttempt.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["CorrectionAttempt"] = cmbCorrectionAttempt.SelectedValue;

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["ReferenceJobEntryNo"] = txtReferenceImpressionNo.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["ApprovedByID"] = cmbApprovedBy.SelectedValue == "" ? "0" : cmbApprovedBy.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["CaseActionID"] = cmbCaseAction.SelectedValue;

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["PlanTypeID"] = cmbPlanType.SelectedValue;

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["JobEntryLocationID"] = cmbJobEntryLocation.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["AttentionID"] = cmbAttention.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["IsDigitalCase"] = chkIsDigitalCase.Checked;

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["ReferenceCustomerID"] = hdfReferenceCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceCustomerID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["PreferenceFeedBackID"] = hdfPreferenceFeedBackID.Value;

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["ReferenceJobEntryID"] = hdfReferenceJobEntryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceJobEntryID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["ReferenceJobEntryReferenceID"] = hdfReferenceJobEntryReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceJobEntryReferenceID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["FullAndFinal"] = chkFullAndFinal.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["DoctorID"] = hdfDoctorID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDoctorID.Value;

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["DigitalDentistID"] = cmbDigitalDentist.SelectedValue;

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["StepID"] = cmbStep.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["FabricationModeID"] = cmbFabricationMode.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["VirtualStepID"] = cmbVirtualStep.SelectedValue == "" ? "0" : cmbVirtualStep.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["PatientEntryID"] = hdfPatientEntryID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["PatientReferenceID"] = hdfPatientReferenceID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["PatientTransactionNumber"] = txtPatientEntryCode.Text;



                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["PP_TJobEntry_AL_DataSet"] = Sql_MyDataSet;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                varReturnVal = false;
            }
            return varReturnVal;
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes
                ViewState["JobEntryID"] = 0;
                ViewState["ReferenceID"] = 0;
                ViewState["ThirdPartyLab"] = "0";
                txtTransactionnumber.Text = "";
                dtpTransactiondate.Clear();
                txtReferenceEntryNo.Text = "";
                ViewState["CaseType"] = 0;
                ViewState["CmbStep"] = 0;
                dtpEntryDate.Clear();
                txtPatient.Text = "";
                rblistGender.SelectedIndex = -1;
                dtpExpectedDeliveryDate.Clear();
                dtpExpectedDeliveryDate_New.Clear();
                txtRemarks.Text = "";
                cmbNumberingType.Enabled = true;
                txtNumberingTypeDescription.Text = "";
                cmbJobTypeSoftwareSubComponent.Enabled = true;
                lblReferenceImpressionNo.Font.Bold = false;
                lnkbtnProcess.Visible = false;

                txtTransactionnumber.Enabled = true;
                imgbtnImpressionCode.Enabled = true;
                hdfProductID.Value = "";
                hdfJobDesign.Value = "";
                hdfPreferenceFeedBackID.Value = "";
                ViewState["JobType_Old"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                ViewState["CheckValidation"] = true;



                if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                    txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                    hdfOrganizationUnitID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                    txtOrganizationUnitCode.ReadOnly = true;
                    imgbtnOrganizationUnitCode.Enabled = false;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbJobTypeSoftwareSubComponent);
                }
                else
                {

                    txtOrganizationUnitCode.ReadOnly = false;
                    imgbtnOrganizationUnitCode.Enabled = true;
                    hdfOrganizationUnitID.Value = "";
                    txtOrganizationUnitCode.Text = "";
                    txtOrganizationUnit.Text = "";
                }
                chkDesignWiseStage.Checked = false;
                rbUrgentCase.Checked = false;
                rbOneDyRus.Checked = false;
                rbTwoDyRus.Checked = false;
                rbOnedayExtra.Checked = false;
                hdfDoctorID.Value = "";
                chkBadImpression.Checked = false;
                cmbBadReasonCode.Enabled = false;
                chkLabRedo.Checked = false;
                cmbLabRedo.Enabled = false;
                chkDoctorRedo.Checked = false;
                cmbDoctorRedo.Enabled = false;
                cmbBadReasonCode.SelectedValue = "0";
                cmbRedoAttempt.Enabled = false;
                cmbRedoAttempt.SelectedValue = "0";
                txtReferenceImpressionNo.Text = "";
                hdfReferenceJobEntryID.Value = "";
                hdfReferenceJobEntryReferenceID.Value = "";
                txtReferenceImpressionNo.Text = "";
                chkIsDigitalCase.Checked = false;
                cmbApprovedBy.SelectedValue = "";
                cmbCaseAction.SelectedValue = "";

                cmbPlanType.SelectedValue = "";
                cmbAttention.SelectedValue = "";
                hdfEffectiveFrom.Value = "";
                hdfEffectiveTo.Value = "";
                chkDesignWiseStage.Enabled = true;
                hdfIsGroupCustomer.Value = "";
                hdfBranchID.Value = "";
                hdfReferenceCustomerID.Value = "";
                cmbCaseType.SelectedValue = "0";
                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModifyBy.Text = "";
                lblModificationDate.Text = "";
                cmbCaseType.Enabled = true;
                lblRecord.Text = "";
                txtRecord.Text = "";
                lblRecord_Top.Text = "";
                txtRecordTop.Text = "";

                txtPatientEntryCode.Text = "";

                cmbFabricationMode.SelectedValue = "0";
                cmbStep.SelectedValue = "0";
                hdfPatientEntryID.Value = "";
                hdfPatientReferenceID.Value = "";

                txtPatient.Enabled = true;
                chkDesignWiseStage.Enabled = true;
                txtCouponCode.Text = "";
                chkIsProductChange.Checked = false;

                txtPatientEntryCode.Enabled = true;
                imgPatientEntry.Enabled = true;

                txtFI_Upper_Fr.Text = "";
                txtFI_Upper_To.Text = "";
                txtFI_Lower_Fr.Text = "";
                txtFI_Lower_To.Text = "";

                cmbCaseAction.Enabled = true;

                cmbLabRedo.SelectedValue = "0";
                cmbDoctorRedo.SelectedValue = "0";
                cmbCorrectionJob.SelectedValue = "0";
                cmbCorrectionAttempt.SelectedValue = "0";

                cmbStep.Enabled = true;
                // cmbStep_SelectedIndexChanged(cmbStep, null);

                cmbFabricationMode.SelectedValue = "0";
                cmbFabricationMode.Enabled = false;
                lblFabricationMode.Font.Bold = false;

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Value_In_Controls();

                    if (Convert.ToBoolean(hdfIsGroupCustomer.Value == "" ? false.ToString() : hdfIsGroupCustomer.Value) == false)
                    {
                        hdfCustomerID.Value = "";
                    }
                }
                else
                {
                    cmbJobTypeSoftwareSubComponent.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    txtNumberingTypeDescription.Text = "";
                    hdfCustomerID.Value = "";
                }
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;


                Session["PP_TJobEntry_AL_DataAdapter"] = null;
                Session["PP_TJobEntry_AL_DataSet"] = null;

                //DesableAllTeeth();
                BL_Common.Grid_Common_Function.Clear_Grid(grdDetailInformation);

                lnkbtnScanDocument.Enabled = false;

                if (ViewState["PP_TJobEntryDetail_DataSet"] != null)
                {
                    (ViewState["PP_TJobEntryDetail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                    (ViewState["PP_TJobEntryProductDetail_DataSet_Original"] as DataSet).Tables[0].Rows.Clear();
                    grdDetailInformation.DataSource = (ViewState["PP_TJobEntryDetail_DataSet"] as DataSet).Copy();
                    grdDetailInformation.DataBind();
                }

                if (ViewState["PP_TJobEntry_TeethDetail_DataSet"] != null)
                {
                    (ViewState["PP_TJobEntry_TeethDetail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                    (ViewState["PP_TJobEntry_TeethDetail_DataSet"] as DataSet).AcceptChanges();
                }

                rblistLocalOutstation.ClearSelection();
                dtpOutstationPatient.SelectedDate = null;
                txtTentativePlan.Text = "";
                rblistLocalOutstation_SelectedIndexChanged1(null, null);

                cmbVirtualStep.Enabled = false;
                btnVirtualSetup.Enabled = false;
                lblVirtualStep.Font.Bold = false;
                cmbVirtualStep.ClearSelection();
                txtAge.Text = "";
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                rdtabJobEntryInformation.Tabs[0].Selected = true;
                rdtabJobEntryInformation.Tabs[0].Focus();
                if (objLogin_Information.LoginRoleTypeID == (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionnumber);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }

                rdmulpageJobEntryInformation.SelectedIndex = 0;

                ClearOtherDetails();
                ViewStateOtherInfo = null;
                cmbDigitalDentist.SelectedValue = "0";
                if (cmbCaseType.SelectedValue == Convert.ToInt16(BL_Common.Common.Enum_CaseType.Digital).ToString()) //Digital
                {
                    cmbDigitalDentist.Enabled = true;
                }
                else
                {
                    cmbDigitalDentist.SelectedValue = "0";
                    cmbDigitalDentist.Enabled = false;
                }
                btnSave.Enabled = Convert.ToBoolean((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Update]["Hasprivilege"]);
                btnSave_Top.Enabled = Convert.ToBoolean((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Update]["Hasprivilege"]);


            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
            try
            {
                SQL_MyScreenInitialInformation_DataSet = (DataSet)ViewState["PP_TJobEntry_Screen_Initial_Information"];

                //*** Screen wise changes

                //rqfvJobType.ErrorMessage = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                //rqfvNumberingType.ErrorMessage = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                //rqfvImpressionCode.ErrorMessage = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                //rqfvTransactiondate.ErrorMessage = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                //rqfvEntryDate.ErrorMessage = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                //rqfvPatient.ErrorMessage = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                //rqfvCustomerCode.ErrorMessage = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString();
                //rqfvCustomer.ErrorMessage = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString();
                //rqfvExpectedDeliveryDate.ErrorMessage = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
                //rqfvOrganizationUnit.ErrorMessage = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString();
                //rqfvShadeGuideCode.ErrorMessage = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString();
                //rqfvBadReasonCode.ErrorMessage = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString();
                //rqfvRedoReasonCode.ErrorMessage = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString();
                //rqfvCorrectionReason.ErrorMessage = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString();
                //rqfvReferenceCustomer.ErrorMessage = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString();
                //rqfvBranch.ErrorMessage = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive]["Description"].ToString();
                //rqfvReferenceImpressionNo.ErrorMessage = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix]["Description"].ToString();

                ////$$$ If code generation setting is automatic.
                //*** Screen wise changes
            }
            catch (Exception ex)
            {
                DataSet Sql_MyCommonErrorMessage_DataSet = new DataSet();
                Sql_MyCommonErrorMessage_DataSet = (DataSet)Session[BL_Common.Common.Const_Application_Initial_Information];

                ajxmngr.Alert(ex.Message);
                Sql_MyCommonErrorMessage_DataSet = null;
            }
            finally
            {
                SQL_MyScreenInitialInformation_DataSet = null;
            }
        }

        #endregion

        #region Fill_Combo

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbJobTypeSoftwareSubComponent, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SoftwareSubcomponent_usage, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.JobEntry_Type, false, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbRedoAttempt, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.For_Number, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbApprovedBy, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MApprovedBy, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCaseAction, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_Tjobentry_Casestatus, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbJobEntryLocation, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_JobEntryLocation, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAttention, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_Attention, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 1);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCaseType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_CaseType, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStep, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SA_Stepes, BL_Common.Common.Enum_ComboListType.Clt_Boundid);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCorrectionAttempt, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.For_Number, BL_Common.Common.Enum_ComboListType.Clt_Boundid);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDigitalDentist, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_pp_Digital_Dentist, BL_Common.Common.Enum_ComboListType.Clt_Boundid);

            for (int i = 0; i < cmbCaseType.Items.Count; i++)
            {
                if (cmbCaseType.Items[i].Value != ((int)BL_Common.Common.Enum_CaseType.Digital).ToString() && cmbCaseType.Items[i].Value != ((int)BL_Common.Common.Enum_CaseType.Normal).ToString())
                {
                    cmbCaseType.Items[i].Visible = false;
                }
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

        private void Set_Numbering_System_ViewState()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            txtNumberingTypeDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
            if (cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
            }
            else if (Convert.ToInt32(cmbNumberingType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))
            {
                ViewState["AutomaticNumberingSystem"] = false;
                lblImpressionCode.Font.Bold = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionnumber);
            }
            else
            {
                hdfEffectiveFrom.Value = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text;
                hdfEffectiveTo.Value = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text;
                ViewState["AutomaticNumberingSystem"] = true;
                lblImpressionCode.Font.Bold = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
            }

            if ((Convert.ToInt32(cmbNumberingType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual) ||
               cmbNumberingType.SelectedValue == "0"))
            {
                txtTransactionnumber.Enabled = true;
                imgbtnImpressionCode.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionnumber);
            }
            else
            {
                txtTransactionnumber.Enabled = false;
                imgbtnImpressionCode.Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceEntryNo);
            }
        }

        protected void cmbJobTypeSoftwareSubComponent_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (hdfOrganizationUnitID.Value != "")
            {
                if (cmbJobTypeSoftwareSubComponent.SelectedValue != "")
                {
                    EnableControlsOnJobType(Convert.ToInt16(cmbJobTypeSoftwareSubComponent.SelectedValue));
                }

                if (cmbJobTypeSoftwareSubComponent.SelectedValue != "" && cmbJobTypeSoftwareSubComponent.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && Convert.ToInt16(cmbJobTypeSoftwareSubComponent.SelectedValue) != Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Redo) && Convert.ToInt16(cmbJobTypeSoftwareSubComponent.SelectedValue) != Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Correction) && hdfReferenceJobEntryID.Value != "" && hdfReferenceJobEntryReferenceID.Value != "")
                {
                    BL_Common.Error_Message.ShowConfirm((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirty]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                    ViewState["ConfirmationPostBack_JobType"] = true;
                }
                else
                {
                    ViewState["JobType_Old"] = cmbJobTypeSoftwareSubComponent.SelectedValue;
                }
                GridColumnhide();
            }
            else
            {
                ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                cmbJobTypeSoftwareSubComponent.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        protected void Set_Default_Value_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            dtpTransactiondate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            dtpEntryDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            cmbJobTypeSoftwareSubComponent.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry);
            rbNone.Checked = true;
            chkFullAndFinal.Checked = true;
            SetLoginOrganizationUnitDetail();
            SearchDefaultShadeGuide();
        }

        private void SetLoginOrganizationUnitDetail()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOrganizationUnitID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnitCode.Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbJobTypeSoftwareSubComponent);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Set_Numbering_System_ViewState();
                }
            }
            else
            {
                //cmbThirdPartylab.Items.Clear();
                txtOrganizationUnitCode.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                txtOrganizationUnit.Text = "";
                hdfOrganizationUnitID.Value = "";
                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationUnitCode.Enabled = true;
            }
        }

        private void CreateNewEmptyDataSet()
        {
            DataSet SQL_MyDataSet_ToothDetail_Information = new DataSet();

            DataTable SQL_MyDataTable_ToothDetail_Information = new DataTable();

            SQL_MyDataTable_ToothDetail_Information.Columns.Add(pconst_Edit);
            SQL_MyDataTable_ToothDetail_Information.Columns.Add(pconst_Delete);
            SQL_MyDataTable_ToothDetail_Information.Columns.Add(pconst_ToothDetailID);
            SQL_MyDataTable_ToothDetail_Information.Columns.Add(pconst_ReferenceID);
            SQL_MyDataTable_ToothDetail_Information.Columns.Add(pconst_JobEntryDetailID);
            SQL_MyDataTable_ToothDetail_Information.Columns.Add(pconst_ToothNumberSequenceID);
            SQL_MyDataTable_ToothDetail_Information.Columns.Add(pconst_JobDesignID);
            SQL_MyDataTable_ToothDetail_Information.Columns.Add(pconst_JobDesignCode);
            SQL_MyDataTable_ToothDetail_Information.Columns.Add(pconst_JobDesign);
            SQL_MyDataTable_ToothDetail_Information.Columns.Add(pconst_ShadeID);
            SQL_MyDataTable_ToothDetail_Information.Columns.Add(pconst_ShadeID_Old);
            SQL_MyDataTable_ToothDetail_Information.Columns.Add(pconst_ShadeCode);
            SQL_MyDataTable_ToothDetail_Information.Columns.Add(pconst_Shade);
            SQL_MyDataTable_ToothDetail_Information.Columns.Add(pconst_JobPreferenceID);
            SQL_MyDataTable_ToothDetail_Information.Columns.Add("JobPreferenceID_old");
            SQL_MyDataTable_ToothDetail_Information.Columns.Add(pconst_JobPreferenceCode);
            SQL_MyDataTable_ToothDetail_Information.Columns.Add(pconst_JobPreference);
            SQL_MyDataTable_ToothDetail_Information.Columns.Add(pconst_HasMultipalShade);
            SQL_MyDataTable_ToothDetail_Information.Columns.Add("ProductID");
            SQL_MyDataTable_ToothDetail_Information.Columns.Add(pconst_grdDetailInformation_RequiredShade);
            SQL_MyDataTable_ToothDetail_Information.Columns.Add("ToothPreferenceDetailID");
            SQL_MyDataTable_ToothDetail_Information.Columns.Add("FeedBackDetailID");
            SQL_MyDataTable_ToothDetail_Information.Columns.Add("QuestionChoicesID");
            SQL_MyDataTable_ToothDetail_Information.Columns.Add("DescriptiveAnswer");

            SQL_MyDataTable_ToothDetail_Information.Columns.Add("ModuleID");
            SQL_MyDataSet_ToothDetail_Information.Tables.Add(SQL_MyDataTable_ToothDetail_Information);

            ViewState["PP_TJobEntry_TeethDetail_DataSet"] = SQL_MyDataSet_ToothDetail_Information;

        }



        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, txtTransactionnumber, txtTransactionnumber.ID, imgbtnImpressionCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnitCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, txtReferenceImpressionNo, txtReferenceImpressionNo.ID, imgbtnReferenceImpressionNo.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Aligners, BL_Common.Common.Enum_SoftwareSubComponent.SA_TPatientEntry, txtPatientEntryCode, txtPatientEntryCode.ID, imgPatientEntry.ID, "", 0, "");
            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, hlnkHelp);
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

                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.SA_TCaseEntry, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_TJobEntry_Screen_Initial_Information"] = SQL_MyScreenInitialInformation_DataSet;
                    Set_Validator_Error_Message();

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["AutomaticNumberingSystem"] = false;
                    ViewState["JobEntryID"] = 0;
                    ViewState["ReferenceID"] = 0;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["oldImpressionNo_Confirmation"] = false;
                    ViewState["CheckValidation"] = true;
                    ViewState["CaseType"] = 0;
                    ViewState["CmbStep"] = 0;
                    ViewState["ThirdPartyLab"] = "0";
                    ViewState["AllProductProcessDetail"] = null;

                    BL_Common.Form_Common_Method.ActivateTab(rdtabJobEntryInformation);
                    Set_Atribute_For_Search_Component_And_Link_Window();

                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["JobEntryID"]), Convert.ToInt32(ViewState["ReferenceID"]), true, false);



                    CreateNewEmptyDataSet();
                    Set_Operation_Button();
                    Set_Default_Value_In_Controls();
                   
                    Fill_Combo();

                    cmbJobTypeSoftwareSubComponent.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry);
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    rdtabJobEntryInformation.Tabs[0].Focus();


                    if (objLogin_Information.LoginRoleTypeID == (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionnumber);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    }
                    cmbCaseType_SelectedIndexChanged(null, null);
                    Get_Cookies();

                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdProcessDetail);
                    ViewState["ProcessDetail"] = SQL_MyDataSet_Detail_Information;
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                }
                finally
                {
                    objWS_ProductionPlanning.Dispose();
                }
            }
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful RequiredFieldValidation()
        {
            if (hdfOrganizationUnitID.Value == "")
            {
                ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                rdmulpageJobEntryInformation.SelectedIndex = 0;
                rdtabJobEntryInformation.SelectedIndex = 0;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

            }
            if (cmbJobTypeSoftwareSubComponent.SelectedValue == "" || cmbJobTypeSoftwareSubComponent.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                rdmulpageJobEntryInformation.SelectedIndex = 0;
                rdtabJobEntryInformation.SelectedIndex = 0;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbJobTypeSoftwareSubComponent);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            if (cmbNumberingType.SelectedValue == "" || cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                rdmulpageJobEntryInformation.SelectedIndex = 0;
                rdtabJobEntryInformation.SelectedIndex = 0;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            if (Convert.ToInt32(cmbNumberingType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual) && txtTransactionnumber.Text == "")
            {
                ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                rdmulpageJobEntryInformation.SelectedIndex = 0;
                rdtabJobEntryInformation.SelectedIndex = 0;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionnumber);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            if (dtpTransactiondate.SelectedDate == null)
            {
                ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                rdmulpageJobEntryInformation.SelectedIndex = 0;
                rdtabJobEntryInformation.SelectedIndex = 0;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpTransactiondate);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            if (dtpEntryDate.SelectedDate == null)
            {
                ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                rdmulpageJobEntryInformation.SelectedIndex = 0;
                rdtabJobEntryInformation.SelectedIndex = 0;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            if (txtPatientEntryCode.Text.Trim() == "")
            {
                ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                rdmulpageJobEntryInformation.SelectedIndex = 0;
                rdtabJobEntryInformation.SelectedIndex = 0;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatientEntryCode);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            if (dtpExpectedDeliveryDate.SelectedDate == null)
            {
                ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                rdmulpageJobEntryInformation.SelectedIndex = 0;
                rdtabJobEntryInformation.SelectedIndex = 0;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpExpectedDeliveryDate);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }

            if (dtpExpectedDeliveryDate_New.SelectedDate == null)
            {
                ajxmngr.Alert("Please Select Production Due Date");
                rdmulpageJobEntryInformation.SelectedIndex = 0;
                rdtabJobEntryInformation.SelectedIndex = 0;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpExpectedDeliveryDate_New);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }

            if (chkBadImpression.Checked == true && (cmbBadReasonCode.SelectedValue == "" || cmbBadReasonCode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType))
            {
                ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString());
                rdmulpageJobEntryInformation.SelectedIndex = 2;
                rdtabJobEntryInformation.SelectedIndex = 2;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbBadReasonCode);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            if (Convert.ToInt16(cmbJobTypeSoftwareSubComponent.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Correction) && (hdfReferenceJobEntryID.Value == "" || hdfReferenceJobEntryID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType))
            {
                ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                rdmulpageJobEntryInformation.SelectedIndex = 0;
                rdtabJobEntryInformation.SelectedIndex = 0;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceImpressionNo);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }

            if (Convert.ToInt16(cmbJobTypeSoftwareSubComponent.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Correction) && hdfReferenceJobEntryID.Value != "" && cmbCorrectionJob.SelectedValue == "0")
            {
                ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString());
                rdmulpageJobEntryInformation.SelectedIndex = 3;
                rdtabJobEntryInformation.SelectedIndex = 3;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCorrectionJob);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }

            if (Convert.ToInt16(cmbJobTypeSoftwareSubComponent.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Redo) && (hdfReferenceJobEntryID.Value == "" || hdfReferenceJobEntryID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType))
            {
                ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                rdmulpageJobEntryInformation.SelectedIndex = 0;
                rdtabJobEntryInformation.SelectedIndex = 0;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceImpressionNo);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }


            if (cmbJobEntryLocation.SelectedValue == "" || cmbJobEntryLocation.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ajxmngr.Alert("Please Select Location.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbJobEntryLocation);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }

            if (Convert.ToInt32(cmbStep.SelectedValue == "" ? "0" : cmbStep.SelectedValue) == 0)
            {
                ajxmngr.Alert("Please Select Stage.");
                rdmulpageJobEntryInformation.SelectedIndex = 0;
                rdtabJobEntryInformation.SelectedIndex = 0;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStep);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }

            if (Convert.ToInt32(cmbStep.SelectedValue == "" ? "0" : cmbStep.SelectedValue) == (int)BL_Common.Common.Enum_SA_CaseEntry_Stage.Fabrication)
            {
                if (Convert.ToInt32(cmbFabricationMode.SelectedValue == "" ? "0" : cmbFabricationMode.SelectedValue) == 0)
                {
                    ajxmngr.Alert("Please Select Fabrication Mode.");
                    rdmulpageJobEntryInformation.SelectedIndex = 0;
                    rdtabJobEntryInformation.SelectedIndex = 0;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbFabricationMode);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }

            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;

        }

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            DateTime varEffectiveFrom;
            DateTime varEffectiveTo;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {
                if (RequiredFieldValidation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                varEffectiveFrom = Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
                varEffectiveTo = Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));// == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)

                if (BL_Common.Form_Common_Method.TransactionDate_Validation(Session, ajxmngr, lblImpressionDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(dtpTransactiondate.SelectedDate), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToInt32(cmbNumberingType.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    rdmulpageJobEntryInformation.SelectedIndex = 0;
                    rdtabJobEntryInformation.SelectedIndex = 0;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpTransactiondate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Form_Common_Method.EntryDate_Validation(Session, ajxmngr, lblEntryDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(dtpEntryDate.SelectedDate), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    rdmulpageJobEntryInformation.SelectedIndex = 0;
                    rdtabJobEntryInformation.SelectedIndex = 0;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (Convert.ToInt16(cmbJobTypeSoftwareSubComponent.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Redo))
                {

                    if (chkLabRedo.Checked == false && chkDoctorRedo.Checked == false)
                    {
                        ajxmngr.Alert("Please Select Either Redo Reason (Lab, Doctor).");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbLabRedo);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }

                if (hdfPatientEntryID.Value == "")
                {
                    ajxmngr.Alert("Please Provide Patient ID.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatientEntryCode);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (chkLabRedo.Checked)
                {
                    if (Convert.ToInt32(cmbLabRedo.SelectedValue == "" ? "0" : cmbLabRedo.SelectedValue) == 0)
                    {
                        ajxmngr.Alert("Please Provide Lab Redo Reason.");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbLabRedo);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                if (chkDoctorRedo.Checked)
                {
                    if (Convert.ToInt32(cmbDoctorRedo.SelectedValue == "" ? "0" : cmbDoctorRedo.SelectedValue) == 0)
                    {
                        ajxmngr.Alert("Please Provide Doctor Redo Reason.");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDoctorRedo);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }

                if (cmbCaseType.SelectedValue == "0")
                {
                    ajxmngr.Alert("Please select Case Type");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCaseType);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (cmbPlanType.SelectedValue == "0")
                {
                    ajxmngr.Alert("Please select Plan Type");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPlanType);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (dtpExpectedDeliveryDate.SelectedDate != null && (bool)ViewState["ScreenInEditMode"] == false)
                {
                    if (dtpExpectedDeliveryDate.SelectedDate < objLogin_Information.ServerDate || dtpExpectedDeliveryDate.SelectedDate < dtpTransactiondate.SelectedDate)
                    {
                        ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix]["Description"].ToString());
                        rdmulpageJobEntryInformation.SelectedIndex = 0;
                        rdtabJobEntryInformation.SelectedIndex = 0;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpExpectedDeliveryDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }

                if (dtpExpectedDeliveryDate.SelectedDate != null && (bool)ViewState["ScreenInEditMode"] == true)
                {
                    if (dtpExpectedDeliveryDate.SelectedDate < dtpTransactiondate.SelectedDate)
                    {
                        ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix]["Description"].ToString());
                        rdmulpageJobEntryInformation.SelectedIndex = 0;
                        rdtabJobEntryInformation.SelectedIndex = 0;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpExpectedDeliveryDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }


                if (dtpExpectedDeliveryDate_New.SelectedDate != null && (bool)ViewState["ScreenInEditMode"] == false)
                {
                    if (dtpExpectedDeliveryDate_New.SelectedDate < objLogin_Information.ServerDate || dtpExpectedDeliveryDate_New.SelectedDate < dtpTransactiondate.SelectedDate)
                    {
                        ajxmngr.Alert("Production Due Date Can't be Less Than Server/Transaction Date");
                        rdmulpageJobEntryInformation.SelectedIndex = 0;
                        rdtabJobEntryInformation.SelectedIndex = 0;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpExpectedDeliveryDate_New);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }

                if (dtpExpectedDeliveryDate_New.SelectedDate != null && (bool)ViewState["ScreenInEditMode"] == true)
                {
                    if (dtpExpectedDeliveryDate_New.SelectedDate < dtpTransactiondate.SelectedDate)
                    {
                        ajxmngr.Alert("Production Due Date Can't be Less Than Server/Transaction Date");
                        rdmulpageJobEntryInformation.SelectedIndex = 0;
                        rdtabJobEntryInformation.SelectedIndex = 0;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpExpectedDeliveryDate_New);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }

                if (rblistLocalOutstation.SelectedValue == "")
                {
                    ajxmngr.Alert("Please select Patient Locality.");
                    rdmulpageJobEntryInformation.SelectedIndex = 1;
                    rdtabJobEntryInformation.SelectedIndex = 1;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, rblistLocalOutstation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (rblistLocalOutstation.SelectedValue == "Outstation Patient" && dtpOutstationPatient.SelectedDate == null)
                {
                    ajxmngr.Alert("Please select Patient Availability Date.");
                    rdmulpageJobEntryInformation.SelectedIndex = 1;
                    rdtabJobEntryInformation.SelectedIndex = 1;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpOutstationPatient);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //if (rblistLocalOutstation.SelectedValue == "Outstation Patient" && dtpOutstationPatient.SelectedDate != null && dtpOutstationPatient.SelectedDate < objLogin_Information.ServerDate)
                //{
                //    ajxmngr.Alert("Out Station Date Should not be less than Server Date.");
                //    rdmulpageJobEntryInformation.SelectedIndex = 1;
                //    rdtabJobEntryInformation.SelectedIndex = 1;
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpOutstationPatient);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                if ((grdDetailInformation.EditItems.Count != 0) || (grdDetailInformation.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    grdDetailInformation.Focus();
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["PP_TJobEntryDetail_DataSet"] as DataSet).Tables[0], pconst_grdDetailInformation_ProductID, pconst_grdDetailInformation_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    grdDetailInformation.Focus();
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdDetailInformation, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["PP_TJobEntryDetail_DataSet"] as DataSet).Tables[0], pconst_grdDetailInformation_ColIndex_JobEntryDetailID, pconst_grdDetailInformation_ColIndex_Delete, false, pconst_grdDetailInformation_ColIndex_ProductID, pconst_grdDetailInformation_ColIndex_JobDesignID) == false)
                {
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                    grdDetailInformation.Focus();
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }


                if (Saving_Validation_WeightPrice() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                SQL_MyDataSet_Detail_Information = (ViewState["PP_TJobEntryDetail_DataSet"] as DataSet).Copy();
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[i][pconst_grdDetailInformation_Delete]) == true && Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[i][pconst_grdDetailInformation_JobEntryDetailID]) != 0)
                    {

                        objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                        if (objWS_ProductionPlanning.PP_Common_Check_Referenceexist((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry,
                            Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[i][pconst_grdDetailInformation_JobEntryID]),
                            Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[i][pconst_grdDetailInformation_ReferenceID]), 0) == true)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReferenceExisNotAllowed]["Description"].ToString());
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                        }

                    }
                }

                if (Convert.ToInt16(cmbJobTypeSoftwareSubComponent.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Redo) || Convert.ToInt16(cmbJobTypeSoftwareSubComponent.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Correction))
                {
                    SQL_MyDataSet_Detail_Information = (ViewState["PP_TJobEntryDetail_DataSet"] as DataSet).Copy();

                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[i][pconst_grdDetailInformation_Delete]) == false && Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[i][pconst_grdDetailInformation_JobEntryDetailID]) == 0)
                        {
                            SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[i][pconst_grdDetailInformation_Price] = 0;
                            SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[i][pconst_grdDetailInformation_Weight] = 0;
                        }
                    }

                    ViewState["PP_TJobEntryDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
                }

                //add tooth detail data set..
                for (int i = 0; i < (ViewState["PP_TJobEntryDetail_DataSet"] as DataSet).Tables[0].Rows.Count; i++)
                {
                    int varJobEntryDetailID = Convert.ToInt32((ViewState["PP_TJobEntryDetail_DataSet"] as DataSet).Tables[0].Rows[i]["JobEntryDetailID"]);
                    hdfProductID.Value = (ViewState["PP_TJobEntryDetail_DataSet"] as DataSet).Tables[0].Rows[i]["ProductID"].ToString();
                    hdfJobDesign.Value = (ViewState["PP_TJobEntryDetail_DataSet"] as DataSet).Tables[0].Rows[i]["JobDesignID"].ToString();
                    bool varDelete = Convert.ToBoolean((ViewState["PP_TJobEntryDetail_DataSet"] as DataSet).Tables[0].Rows[i]["Delete"]);
                    Update_OtherDetail_Dataset(varDelete);

                    if (
                        Convert.ToBoolean((ViewState["PP_TJobEntryDetail_DataSet"] as DataSet).Tables[0].Rows[i][pconst_grdDetailInformation_Delete]) == false
                        && Convert.ToInt32(cmbStep.SelectedValue == "" ? "0" : cmbStep.SelectedValue) == (int)BL_Common.Common.Enum_SA_CaseEntry_Stage.Fabrication
                        && (Convert.ToInt32((ViewState["PP_TJobEntryDetail_DataSet"] as DataSet).Tables[0].Rows[i][pconst_grdDetailInformation_UpperAligner].ToString() == "" ? "0" : (ViewState["PP_TJobEntryDetail_DataSet"] as DataSet).Tables[0].Rows[i][pconst_grdDetailInformation_UpperAligner]) == 0
                        && Convert.ToInt32((ViewState["PP_TJobEntryDetail_DataSet"] as DataSet).Tables[0].Rows[i][pconst_grdDetailInformation_LowerAligner].ToString() == "" ? "0" : (ViewState["PP_TJobEntryDetail_DataSet"] as DataSet).Tables[0].Rows[i][pconst_grdDetailInformation_LowerAligner]) == 0)
                        //&& Convert.ToInt32((ViewState["PP_TJobEntryDetail_DataSet"] as DataSet).Tables[0].Rows[i]["ProductID"].ToString()) == BL_Common.Common.Const_Active_Aligner_ID
                        )
                    {
                        ajxmngr.Alert("Please Check Upper Aligner and Lower Aligner is not zero ..!");
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    else if (Convert.ToInt32(cmbStep.SelectedValue == "" ? "0" : cmbStep.SelectedValue) == (int)BL_Common.Common.Enum_SA_CaseEntry_Stage.Fabrication)
                    {
                        //if (Convert.ToInt32((ViewState["PP_TJobEntryDetail_DataSet"] as DataSet).Tables[0].Rows[i]["ProductID"].ToString()) == BL_Common.Common.Const_Active_Aligner_ID)
                        //{
                        (ViewState["PP_TJobEntryDetail_DataSet"] as DataSet).Tables[0].Rows[i][pconst_grdDetailInformation_NoOfUnit] = Convert.ToInt32((ViewState["PP_TJobEntryDetail_DataSet"] as DataSet).Tables[0].Rows[i][pconst_grdDetailInformation_UpperAligner].ToString() == "" ? "0" : (ViewState["PP_TJobEntryDetail_DataSet"] as DataSet).Tables[0].Rows[i][pconst_grdDetailInformation_UpperAligner]) + Convert.ToInt32((ViewState["PP_TJobEntryDetail_DataSet"] as DataSet).Tables[0].Rows[i][pconst_grdDetailInformation_LowerAligner].ToString() == "" ? "0" : (ViewState["PP_TJobEntryDetail_DataSet"] as DataSet).Tables[0].Rows[i][pconst_grdDetailInformation_LowerAligner]);
                        //}
                        //else
                        //{
                        //   // (ViewState["PP_TJobEntryDetail_DataSet"] as DataSet).Tables[0].Rows[i][pconst_grdDetailInformation_NoOfUnit] = Convert.ToInt32((ViewState["PP_TJobEntryDetail_DataSet"] as DataSet).Tables[0].Rows[i][pconst_grdDetailInformation_UpperAligner].ToString() == "" ? "0" : (ViewState["PP_TJobEntryDetail_DataSet"] as DataSet).Tables[0].Rows[i][pconst_grdDetailInformation_UpperAligner]) + Convert.ToInt32((ViewState["PP_TJobEntryDetail_DataSet"] as DataSet).Tables[0].Rows[i][pconst_grdDetailInformation_LowerAligner].ToString() == "" ? "0" : (ViewState["PP_TJobEntryDetail_DataSet"] as DataSet).Tables[0].Rows[i][pconst_grdDetailInformation_LowerAligner]);
                        //}
                    }

                    //else  if ((ViewStateOtherInfo.Where(x => (x.FI_Upper_Fr == 0 || x.FI_Upper_To == 0) && x.JobDesignID == 5 ).ToList().Count != 0) && 5 == Convert.ToInt32(hdfJobDesign.Value)) // Upper 
                    // {
                    //     ajxmngr.Alert("Please Select Finishing Instructions range for Upper Arch .");
                    //     rdmulpageJobEntryInformation.SelectedIndex = 1;
                    //     rdtabJobEntryInformation.SelectedIndex = 1;
                    //     return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    // }

                    //else if ((ViewStateOtherInfo.Where(x => (x.FI_Lower_Fr == 0 || x.FI_Lower_To == 0) && x.JobDesignID == 6  ).ToList().Count != 0) && 6 == Convert.ToInt32(hdfJobDesign.Value)) // Lower
                    // {
                    //     ajxmngr.Alert("Please Select Finishing Instructions range for Lower Arch.");
                    //     rdmulpageJobEntryInformation.SelectedIndex = 1;
                    //     rdtabJobEntryInformation.SelectedIndex = 1;
                    //     return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    // }

                    //else  if ((ViewStateOtherInfo.Where(x => (x.FI_Upper_Fr == 0 || x.FI_Upper_To == 0 ||
                    //         x.FI_Lower_Fr == 0 || x.FI_Lower_To == 0) && x.JobDesignID == 7).ToList().Count != 0) && 7 == Convert.ToInt32(hdfJobDesign.Value)) // Upper && Lower
                    // {
                    //     ajxmngr.Alert("Please Select Finishing Instructions range for Upper and Lower Arch.");
                    //     rdmulpageJobEntryInformation.SelectedIndex = 1;
                    //     rdtabJobEntryInformation.SelectedIndex = 1;
                    //     return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    // }


                    AddNewrowinDatasetForTooth(Convert.ToInt32(hdfProductID.Value), Convert.ToInt32(hdfJobDesign.Value), i, varDelete, varJobEntryDetailID);


                    //if (Convert.ToInt16(cmbJobTypeSoftwareSubComponent.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Correction))
                    //{
                    //    if (Convert.ToInt32(hdfProductID.Value == "" ? "0" : hdfProductID.Value) != 0)
                    //    {
                    //        objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    //        hdfDefultProcessPlanID.Value = objWS_ProductionPlanning.PP_TJobEntry_Default_Process_Plan_OU(Convert.ToInt32(hdfProductID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value), Convert.ToInt32(cmbCaseType.SelectedValue == "" ? "0" : cmbCaseType.SelectedValue)).ToString();
                    //        CorrectionImpDetails();
                    //    }
                    //}
                }



                if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == false)
                {
                    if (ViewStateOtherInfo != null && ViewStateOtherInfo.Count > 0)
                    {
                        int Count = 0;
                        for (int i = 0; i < ViewStateOtherInfo.Count; i++)
                        {
                            if (ViewStateOtherInfo[i].delete == false && ViewStateOtherInfo[i].ProductID != 0)
                            {
                                if ((ViewStateOtherInfo[i].ModelsLower == true || ViewStateOtherInfo[i].ModuleUL == true ||
                                                                ViewStateOtherInfo[i].ImpressionUL == true || ViewStateOtherInfo[i].ImpressionLower == true ||
                                                                 ViewStateOtherInfo[i].FinalImpU == true || ViewStateOtherInfo[i].FinalImpL == true ||
                                                                 ViewStateOtherInfo[i].finalmodellower == true || ViewStateOtherInfo[i].finalmodelupper == true))
                                {
                                    Count = Count + 1;
                                }
                            }
                        }

                        if (Count == 0)
                        {
                            ajxmngr.Alert("Atleast 1 of the Enclosed With Case(Diagnostic Imp. U/L, Diagnostic Models U/L, Final Imp U/L,Final Model U/L) preferences must be selected.");
                            rdmulpageJobEntryInformation.SelectedIndex = 1;
                            rdtabJobEntryInformation.SelectedIndex = 1;
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                        if (ViewStateOtherInfo.Where(x => x.ModelsLower == true || x.ModuleUL == true ||
                                        x.ImpressionUL == true || x.ImpressionLower == true ||
                                        x.FinalImpL == true || x.FinalImpU == true ||
                                        x.finalmodellower || x.finalmodelupper).ToList().Count == 0)
                        {
                            ajxmngr.Alert("Atleast 1 of the Enclosed With Case(Diagnostic Imp. U/L, Diagnostic Models U/L, Final Imp U/L,Final Model U/L) preferences must be selected.");
                            rdmulpageJobEntryInformation.SelectedIndex = 1;
                            rdtabJobEntryInformation.SelectedIndex = 1;
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                    }
                    else
                    {
                        bool isExist = true, IsExistCheck = true;
                        isExist = (chkModelsUL.Checked || chkModelsLower.Checked ||
                                                            chkImpressionUL.Checked ||
                                                            chkImpressionLower.Checked ||
                                                            chkFullArch.Checked ||
                                                            chkFinalImpU.Checked ||                    // chkTTHalfArch.Checked ||
                                                                                chkFinalImpL.Checked ||
                                                                                chkfinalmodelupper.Checked ||
                                                                                chkfinalmodellower.Checked//chkTTFullArch.Checked
                                                           );


                        if (!isExist)
                        {
                            ajxmngr.Alert("Atleast 1 of the Enclosed With Case(Diagnostic Imp. U/L, Diagnostic Models U/L, Final Imp U/L,Final Model U/L) preferences must be selected.");
                            rdmulpageJobEntryInformation.SelectedIndex = 1;
                            rdtabJobEntryInformation.SelectedIndex = 1;
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                    }

                }
                else
                {
                    int Count = 0;
                    for (int i = 0; i < ViewStateOtherInfo.Count; i++)
                    {
                        if (ViewStateOtherInfo[i].delete == false && ViewStateOtherInfo[i].ProductID != 0)
                        {
                            if (ViewStateOtherInfo[i].ModelsLower == true || ViewStateOtherInfo[i].ModuleUL == true || ViewStateOtherInfo[i].ImpressionUL == true ||
                                                         ViewStateOtherInfo[i].ImpressionLower == true ||
                                ViewStateOtherInfo[i].FinalImpL == true || ViewStateOtherInfo[i].FinalImpU == true
                                || ViewStateOtherInfo[i].finalmodelupper == true || ViewStateOtherInfo[i].finalmodellower == true)
                            {
                                Count = Count + 1;
                            }
                        }
                    }

                    if (Count == 0)
                    {
                        ajxmngr.Alert("Atleast 1 of the Enclosed With Case(Diagnostic Imp. U/L, Diagnostic Models U/L, Final Imp U/L) preferences must be selected.");
                        rdmulpageJobEntryInformation.SelectedIndex = 1;
                        rdtabJobEntryInformation.SelectedIndex = 1;
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }

                objWS_ProductionPlanning.Dispose();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                objWS_ProductionPlanning.Dispose();
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation_WeightPrice()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (ViewState["PP_TJobEntryDetail_DataSet"] as DataSet).Copy();
            DataRow[] dr;
            int varProoductID = 0;
            int varAlloyID = 0;
            decimal varWeight = 0;
            decimal varPrice = 0;
            decimal varRefCustPrice = 0;
            bool varIsValid = false;
            decimal varUnits = 0;
            decimal varMaximumRate = 0;
            decimal varMinimumRate = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows.Count; i++)
            {
                if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[i][pconst_grdDetailInformation_Delete]) == false)
                {
                    varProoductID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[i]["ProductID"]);
                    varAlloyID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[i][pconst_grdDetailInformation_AlloyID]);
                    varWeight = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[i][pconst_grdDetailInformation_Weight].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[i][pconst_grdDetailInformation_Weight]);
                    varPrice = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[i][pconst_grdDetailInformation_Price].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[i][pconst_grdDetailInformation_Price]);
                    varUnits = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[i][pconst_grdDetailInformation_NoOfUnit].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[i][pconst_grdDetailInformation_NoOfUnit]);
                    varRefCustPrice = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[i][pconst_grdDetailInformation_RefPrice].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[i][pconst_grdDetailInformation_RefPrice]);

                    //Commented to avoid conflict with new changes done for Designwise Weight for Products
                    //dr = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Select("ProductID = " + varProoductID + " and Weight <>" + varWeight + " and Weight <>" + 0);
                    //if (dr.Length > 0)
                    //{
                    //    ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySix]["Description"].ToString() + SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[i][pconst_grdDetailInformation_ProductCode]);
                    //    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdDetailInformation, i, pconst_grdDetailInformation_Weight);
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //}

                    dr = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Select("ProductID = " + varProoductID + " and Price <>" + varPrice + " and Price <>" + 0);
                    if (dr.Length > 0)
                    {
                        ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySeven]["Description"].ToString() + SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[i]["ProductID"]);
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdDetailInformation, i, pconst_grdDetailInformation_Price);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    dr = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Select("ProductID = " + varProoductID + " and AlloyID <>" + varAlloyID + " and AlloyID <>" + 0);
                    if (dr.Length > 0)
                    {
                        ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyEight]["Description"].ToString() + SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[i]["ProductID"]);
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdDetailInformation, i, pconst_grdDetailInformation_AlloyCode);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    if (varPrice != 0)
                    {
                        if (objWS_ProductionPlanning.Check_PP_MPricelist_Valid(Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToDateTime(dtpTransactiondate.SelectedDate), Convert.ToByte(objLogin_Information.LocalCurrencyID), varProoductID, varUnits, varPrice, out varIsValid, out varMaximumRate, out varMinimumRate) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        {
                            if (varIsValid == false)
                            {
                                ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forty]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdDetailInformation, i, pconst_grdDetailInformation_Price);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }

                    }

                    if (varRefCustPrice != 0)
                    {
                        if (objWS_ProductionPlanning.Check_PP_MPricelist_Valid(Convert.ToInt32(hdfReferenceCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceCustomerID.Value), Convert.ToDateTime(dtpTransactiondate.SelectedDate), Convert.ToByte(objLogin_Information.LocalCurrencyID), varProoductID, varUnits, varRefCustPrice, out varIsValid, out varMaximumRate, out varMinimumRate) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        {
                            if (varIsValid == false)
                            {
                                ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forty]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdDetailInformation, i, pconst_grdDetailInformation_Price);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }

                    }
                }
                objWS_ProductionPlanning.Dispose();
            }

            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }
        #endregion    

        protected void btnSave_Click(object sender, EventArgs e)
        {
            string confirmValue1 = Request.Form["confirm_value"];
            if (Page.IsValid)
            {
                //ViewState["ThirdPartyLab"] = cmbThirdPartylab.SelectedValue;
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);



                if (objLogin_Information.LoginUserID == 0)
                {
                    ajxmngr.Alert("Session Expired !");
                    rdmulpageJobEntryInformation.SelectedIndex = 0;
                    rdtabJobEntryInformation.SelectedIndex = 0;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceEntryNo);
                    return;
                }


                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    if (Convert.ToInt16(cmbJobTypeSoftwareSubComponent.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Correction))
                    {
                        if ((ViewState["PP_TJobEntryDetail_DataSet"] as DataSet) != null)
                        {
                            if (ViewState["ProcessDetail"] == null || (ViewState["ProcessDetail"] as DataSet).Tables[0].Rows.Count == 0)
                            {
                                ajxmngr.Alert("For Correction Case: Please Select atleast one process for Correction");
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDetailInformation);
                                return;
                            }

                            int Count = (ViewState["PP_TJobEntryDetail_DataSet"] as DataSet).Tables[0].Rows.Count;
                            for (int i = 0; i < (ViewState["PP_TJobEntryDetail_DataSet"] as DataSet).Tables[0].Rows.Count; i++)
                            {
                                msg.Text = "";
                                ViewState["ProcessDetail_Select"] = true;

                                string varProductID = (ViewState["PP_TJobEntryDetail_DataSet"] as DataSet).Tables[0].Rows[i]["ProductID"].ToString() == "" ? "0" : (ViewState["PP_TJobEntryDetail_DataSet"] as DataSet).Tables[0].Rows[i]["ProductID"].ToString();
                                string varJobDesignID = (ViewState["PP_TJobEntryDetail_DataSet"] as DataSet).Tables[0].Rows[i]["JobDesignID"].ToString() == "" ? "0" : (ViewState["PP_TJobEntryDetail_DataSet"] as DataSet).Tables[0].Rows[i]["JobDesignID"].ToString();

                                DataTable dt = new DataTable();

                                dt = (ViewState["ProcessDetail"] as DataSet).Tables[0].AsEnumerable().Where(row => row.Field<int>("ProductID") == Convert.ToInt32(varProductID) && row.Field<int>("DesignID") == Convert.ToInt32(varJobDesignID)).ToList().CopyToDataTable();
                                if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected(dt, "Select") == false)
                                {
                                    ajxmngr.Alert("For Correction Case: Please Select atleast one process for Correction");
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDetailInformation);
                                    return;
                                }
                            }
                        }
                    }

                    if (Convert.ToBoolean(ViewState["Save_Confirmation"]) == true)
                    {
                        ViewState["Save_Confirmation"] = false;
                        if ((hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1] == "" ? false : Convert.ToBoolean(hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1])) == false)
                        {
                            hdfSoftwareSubComponentID.Value = "";
                            return;
                        }
                    }
                    DataSet ds3;
                    ds3 = new DataSet();
                    string varTransactionNumberCode;
                    int varError_Number = 0;
                    int varJobEntryID = 0, varReferenceID = 0;
                    try
                    {
                        JobEntry_RelatedInfo Additional_Information = new JobEntry_RelatedInfo();
                        Additional_Information.ExpectedDeliveryDate_new = Convert.ToDateTime(dtpExpectedDeliveryDate_New.SelectedDate == null ? objLogin_Information.NullDate : dtpExpectedDeliveryDate_New.SelectedDate);
                        Additional_Information.PlanTypeID = Convert.ToInt32(cmbPlanType.SelectedValue == "" ? "0" : cmbPlanType.SelectedValue);
                        //$$$ If Screen is in edit mode then update record
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                            //Log("Update Started For: " + txtTransactionnumber.Text + System.DateTime.Now, w);

                            //*** Screen wise changes for parameters
                            varError_Number = objWS_ProductionPlanning.PP_TJobEntry_Update(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry,
                            Convert.ToInt32((Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["JobEntryID"].ToString()),
                            Convert.ToInt32((Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString()), txtTransactionnumber.Text.Trim(),

                            Convert.ToDateTime(dtpTransactiondate.SelectedDate),
                            txtReferenceEntryNo.Text.Trim(),

                            Convert.ToDateTime(dtpEntryDate.SelectedDate), Convert.ToInt32(hdfReferenceJobEntryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceJobEntryID.Value), Convert.ToInt32(hdfReferenceJobEntryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceJobEntryReferenceID.Value),
                            txtPatient.Text.Trim(),
                            Convert.ToDateTime(dtpExpectedDeliveryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpExpectedDeliveryDate.SelectedDate),
                            Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                            Convert.ToInt32(hdfReferenceCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceCustomerID.Value),
                            Convert.ToInt32(hdfBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBranchID.Value),
                            Convert.ToInt32(hdfDoctorID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDoctorID.Value),
                            Convert.ToInt32(hdfShadeGuide.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShadeGuide.Value),
                            "",
                            0,
                            txtRemarks.Text.Trim(), false, Convert.ToBoolean(rbUrgentCase.Checked), Convert.ToBoolean(rbOneDyRus.Checked),
                            Convert.ToBoolean(rbTwoDyRus.Checked), chkBadImpression.Checked, chkFullAndFinal.Checked,
                            Convert.ToInt32(cmbBadReasonCode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbBadReasonCode.SelectedValue),
                            0,
                            Convert.ToInt32(cmbCorrectionJob.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCorrectionJob.SelectedValue),
                            objLogin_Information.LoginUserID, (bool)ViewState["AutomaticNumberingSystem"],
                            rblistGender.SelectedItem != null ? rblistGender.SelectedItem.Value : "",
                            0,
                            chkLabRedo.Checked, Convert.ToInt32(cmbLabRedo.SelectedValue == "" ? "0" : cmbLabRedo.SelectedValue),
                            chkDoctorRedo.Checked, Convert.ToInt32(cmbDoctorRedo.SelectedValue == "" ? "0" : cmbDoctorRedo.SelectedValue),
                            Convert.ToByte(cmbRedoAttempt.SelectedValue), Convert.ToBoolean(rbOnedayExtra.Checked),
                            Convert.ToBoolean(chkIsDigitalCase.Checked),
                            Convert.ToInt32(cmbApprovedBy.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbApprovedBy.SelectedValue),
                            Convert.ToInt32(cmbJobEntryLocation.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbJobEntryLocation.SelectedValue),
                            Convert.ToInt32(cmbAttention.SelectedValue == "" ? "0" : cmbAttention.SelectedValue),
                            (ViewState["PP_TJobEntryDetail_DataSet"] as DataSet),
                            (ViewState["PP_TJobEntry_TeethDetail_DataSet"] as DataSet),
                            null, null, null, ViewStateOtherInfo, (ViewState["ProcessDetail"] as DataSet),
                            Convert.ToInt16(cmbJobTypeSoftwareSubComponent.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbJobTypeSoftwareSubComponent.SelectedValue),
                            Convert.ToInt16(hdfPatientEntryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPatientEntryID.Value),
                            Convert.ToInt16(hdfPatientReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPatientReferenceID.Value),
                            Convert.ToInt16(cmbStep.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStep.SelectedValue),
                            Convert.ToInt16(cmbFabricationMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbFabricationMode.SelectedValue),
                            pconst_JobEntry_Source,
                            Convert.ToInt32(cmbVirtualStep.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbVirtualStep.SelectedValue),
                            cmbVirtualStep.Text, Convert.ToInt32(cmbDigitalDentist.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDigitalDentist.SelectedValue), Convert.ToByte(cmbCorrectionAttempt.SelectedValue),
                            Convert.ToInt32(cmbCaseAction.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCaseAction.SelectedValue),
                            Additional_Information, null);

                            //$$$ If update into database is sucessful
                            if (varError_Number == 0)
                            {
                                //$$$ If insert into dataset is sucessful
                                if (Update_Into_DataSet() == true)
                                {

                                    ViewState["Set_Edit_Delete_Column"] = true;
                                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["JobEntryID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, false);
                                    Search_OtherDetail_Information(Convert.ToInt32(ViewState["JobEntryID"]), Convert.ToInt32(ViewState["ReferenceID"]), txtTransactionnumber.Text.Trim());
                                    grdDetailInformation.Rebind();
                                    ActivateRelatedButtons();

                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                }
                                //$$$ If update into dataset is not sucessful
                                else
                                {
                                    Clear_Page_Control();
                                    Set_Operation_Button();

                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                }

                                //Log("Update Ended For: " + txtTransactionnumber.Text + System.DateTime.Now, w);
                                //w.Close();
                            }
                            //$$$ If update into database is not sucessful
                            else
                            {
                                // w.Close();
                                //$$$ If Unique Key Violation 
                                if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString();
                                }
                                //$$$ If Other than Unique Key Violation 
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString();
                                }
                            }
                        }

                        //$$$ If Screen is in insert mode then insert record
                        else
                        {
                            //Log("Insert Started For: " + txtTransactionnumber.Text + System.DateTime.Now, w);
                            //*** Screen wise changes for parameters
                            //  BL_Common.Form_Common_Method.Get_Common_ReferenceID(0, Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(hdfOrganizationUnitID.Value), Convert.ToInt32(objLogin_Information.LoginFinancialYearID), 0)

                            //Start:Code Checking For Already for exist Customer and Patient AdDeD bY vIvEk
                            //if (Convert.ToBoolean(ViewState["oldImpressionNo_Confirmation"]) == false)
                            //{
                            //    int varReferenceCustomerID = Convert.ToInt32(hdfReferenceCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceCustomerID.Value);
                            //    string varPatient = txtPatient.Text.Trim();
                            //    string varoldImpressionNo = "";
                            //    varoldImpressionNo = BL_Common.Form_Common_Method.Customer_Patient_exit(varReferenceCustomerID, varPatient);
                            //    if (varoldImpressionNo != "")
                            //    {
                            //        BL_Common.Error_Message.ShowConfirm("Impression No. : " + varoldImpressionNo + " Already Exist With Same Customer and Patient", btnSave.ID, hdfSoftwareSubComponentID.ID);
                            //        ViewState["oldImpressionNo_Confirmation"] = true;
                            //        return;
                            //    }
                            //}
                            //if (Convert.ToBoolean(ViewState["oldImpressionNo_Confirmation"]) == true)
                            //{
                            //    ViewState["oldImpressionNo_Confirmation"] = false;
                            //    if ((hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1] == "" ? false : Convert.ToBoolean(hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1])) == false)
                            //    {
                            //        hdfSoftwareSubComponentID.Value = "";
                            //        return;
                            //    }
                            //}
                            //hdfSoftwareSubComponentID.Value = "";
                            //End
                            varError_Number = objWS_ProductionPlanning.PP_TJobEntry_Insert(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, objLogin_Information.LoginRoleTypeID,
                                Convert.ToInt32(hdfOrganizationUnitID.Value), objLogin_Information.LoginReferenceID, objLogin_Information.LoginLanguageID, Convert.ToInt16(cmbJobTypeSoftwareSubComponent.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbJobTypeSoftwareSubComponent.SelectedValue),
                            Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue),
                            txtTransactionnumber.Text.Trim(),
                            Convert.ToDateTime(dtpTransactiondate.SelectedDate),
                            txtReferenceEntryNo.Text.Trim(),
                            Convert.ToDateTime(dtpEntryDate.SelectedDate),
                            Convert.ToInt32(hdfReferenceJobEntryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceJobEntryID.Value), Convert.ToInt32(hdfReferenceJobEntryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceJobEntryReferenceID.Value),
                            txtPatient.Text.Trim(),
                            Convert.ToDateTime(dtpExpectedDeliveryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpExpectedDeliveryDate.SelectedDate),
                            Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                            Convert.ToInt32(hdfReferenceCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceCustomerID.Value),
                            "",
                            Convert.ToInt32(hdfBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBranchID.Value),
                            Convert.ToInt32(hdfDoctorID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDoctorID.Value),
                            Convert.ToInt32(hdfShadeGuide.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShadeGuide.Value),
                            "",
                            "",
                            0,
                            txtRemarks.Text.Trim(), false, Convert.ToBoolean(rbUrgentCase.Checked),
                            Convert.ToBoolean(rbOneDyRus.Checked),
                            Convert.ToBoolean(rbTwoDyRus.Checked),
                            chkBadImpression.Checked,
                            chkFullAndFinal.Checked,
                            Convert.ToInt32(cmbBadReasonCode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbBadReasonCode.SelectedValue),
                            0,
                            Convert.ToInt32(cmbCorrectionJob.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCorrectionJob.SelectedValue),
                            objLogin_Information.LoginUserID,
                            objLogin_Information.LoginUserID,
                            (bool)ViewState["AutomaticNumberingSystem"],
                            rblistGender.SelectedItem != null ? rblistGender.SelectedItem.Value : "",
                             0,
                             Convert.ToInt32(cmbApprovedBy.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbApprovedBy.SelectedValue),
                             Convert.ToBoolean(chkIsDigitalCase.Checked),
                             Convert.ToInt32(cmbJobEntryLocation.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbJobEntryLocation.SelectedValue),
                              Convert.ToInt32(cmbAttention.SelectedValue == "" ? "0" : cmbAttention.SelectedValue),
                            (ViewState["PP_TJobEntryDetail_DataSet"] as DataSet),
                            (ViewState["PP_TJobEntry_TeethDetail_DataSet"] as DataSet),
                            null, null, null, ViewStateOtherInfo, (ViewState["ProcessDetail"] as DataSet), txtOrganizationUnit.Text.Trim(),
                            chkLabRedo.Checked, Convert.ToInt32(cmbLabRedo.SelectedValue == "" ? "0" : cmbLabRedo.SelectedValue),
                            chkDoctorRedo.Checked, Convert.ToInt32(cmbDoctorRedo.SelectedValue == "" ? "0" : cmbDoctorRedo.SelectedValue),
                            Convert.ToByte(cmbRedoAttempt.SelectedValue), Convert.ToBoolean(rbOnedayExtra.Checked),
                            Convert.ToInt32(cmbCaseType.SelectedValue == "" ? "0" : cmbCaseType.SelectedValue),
                            out varTransactionNumberCode, out varJobEntryID, out varReferenceID,

                            Convert.ToInt16(hdfPatientEntryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPatientEntryID.Value),
                            Convert.ToInt16(hdfPatientReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPatientReferenceID.Value),
                            Convert.ToInt16(cmbStep.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStep.SelectedValue),
                            Convert.ToInt16(cmbFabricationMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbFabricationMode.SelectedValue),
                            pconst_JobEntry_Source,
                            Convert.ToInt32(cmbVirtualStep.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbVirtualStep.SelectedValue),
                            cmbVirtualStep.Text, Convert.ToInt32(cmbDigitalDentist.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDigitalDentist.SelectedValue), Convert.ToByte(cmbCorrectionAttempt.SelectedValue == "" ? "0" : cmbCorrectionAttempt.SelectedValue)
                            , Convert.ToInt32(cmbCaseAction.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCaseAction.SelectedValue)
                            , Additional_Information, null, txtOrganizationUnit.Text);


                            //$$$ If insert into database is sucessful
                            if (varError_Number == 0)
                            {
                                ViewState["JobEntryID"] = varJobEntryID;
                                ViewState["ReferenceID"] = varReferenceID;
                                txtTransactionnumber.Text = varTransactionNumberCode;
                                btnOpen_Click(null, null);
                                Clear_Page_Control(true);
                                ViewState["CheckValidation"] = true;
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + varTransactionNumberCode;

                            }
                            //$$$ If insert into database is not sucessful
                            else
                            {
                                //$$$ If Unique Key Violation 
                                if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString();
                                }
                                //$$$ If Other than Unique Key Violation 
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString();
                                }
                            }
                            //Log("Insert Ended For: " + txtTransactionnumber.Text + System.DateTime.Now, w);
                            //w.Close();
                        }
                    }
                    catch (Exception ex)
                    {
                        ajxmngr.Alert(ex.Message);
                    }
                    finally
                    {
                        objWS_ProductionPlanning.Dispose();
                    }
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //Start Date and EndDate both should be selected if any otherwise OK


                //*** Screen wise changes for parameter

                //Search_Component
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    Sql_MyDataSet = objWS_ProductionPlanning.PP_TJobEntry_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID, 0, objLogin_Information.LoginReferenceID, 0, 0, 0,
                    txtTransactionnumber.Text.Trim(), objLogin_Information.NullDate, "", objLogin_Information.NullDate, "", objLogin_Information.NullDate, 0, 0, 0, 0, 0, "", 0, "", 0, 0, 0, out SQL_MyDataAdapter, objLogin_Information.NullDate, objLogin_Information.NullDate, pconst_JobEntry_Source, objLogin_Information.NullDate);
                    ViewState["Search_From_TextChange"] = false;
                }

                //Search_Component
                else
                {
                    Sql_MyDataSet = objWS_ProductionPlanning.PP_TJobEntry_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID, 0, objLogin_Information.LoginReferenceID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt16(cmbJobTypeSoftwareSubComponent.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbJobTypeSoftwareSubComponent.SelectedValue), Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue),
                    txtTransactionnumber.Text.Trim(),
                    Convert.ToDateTime(dtpTransactiondate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpTransactiondate.SelectedDate)),
                    txtReferenceEntryNo.Text.Trim(),
                    Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEntryDate.SelectedDate)),
                    txtPatient.Text.Trim(),
                    Convert.ToDateTime(dtpExpectedDeliveryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpExpectedDeliveryDate.SelectedDate)),
                    Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                    Convert.ToInt32(hdfReferenceCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceCustomerID.Value),
                    Convert.ToInt32(hdfBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBranchID.Value),
                    Convert.ToInt32(hdfDoctorID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDoctorID.Value),
                    Convert.ToInt32(hdfShadeGuide.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShadeGuide.Value),
                    "",
                    0,
                    txtRemarks.Text.Trim(), Convert.ToInt32(cmbBadReasonCode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbBadReasonCode.SelectedValue), 0, 0,
                    out SQL_MyDataAdapter,
                    Convert.ToDateTime(objLogin_Information.NullDate),
                    Convert.ToDateTime(objLogin_Information.NullDate), pconst_JobEntry_Source,
                    Convert.ToDateTime(dtpExpectedDeliveryDate_New.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpExpectedDeliveryDate_New.SelectedDate))
                    );
                }

                //$$$ If in search system found records
                if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                {
                    Session["PP_TJobEntry_AL_DataSet"] = Sql_MyDataSet;
                    Session["PP_TJobEntry_AL_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                    ViewState["ScreenInEditMode"] = true;

                    Set_Operation_Button();
                    Set_Control_Value_From_DataSet();
                    

                    //if (Convert.ToBoolean((Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["JobDelivered"]) == true)
                    //{


                    //    btnSave.Enabled = false;
                    //    btnSave_Top.Enabled = false;
                    //    lnkbtnApplyCoupons.Enabled = false;
                    //    lnkbtnApplyCoupons.Attributes.Add("onclick", "this.disabled=false;");
                    //}
                    //else
                    //{
                    //    btnSave.Enabled = Convert.ToBoolean((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Update]["Hasprivilege"]);
                    //    btnSave_Top.Enabled = Convert.ToBoolean((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Update]["Hasprivilege"]);
                    //    if (cmbJobTypeSoftwareSubComponent.SelectedValue == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_New).ToString())
                    //    {
                    //        lnkbtnApplyCoupons.Enabled = true;
                    //    }
                    //    else
                    //    {
                    //        lnkbtnApplyCoupons.Enabled = false;
                    //        lnkbtnApplyCoupons.Attributes.Add("onclick", "this.disabled=false;");
                    //    }

                    //}
                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                objWS_ProductionPlanning.Dispose();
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

                    Sql_MyDataSet = (Session["PP_TJobEntry_AL_DataSet"] as DataSet);
                    int varTotalCount = (Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows.Count;
                    int varDeletedJobEntryID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[(int)ViewState["DataSet_RowCounter"]]["JobEntryID"]);
                    int varDeletedReferenceID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[(int)ViewState["DataSet_RowCounter"]]["ReferenceID"]);

                    if (objWS_ProductionPlanning.PP_Common_Check_Referenceexist((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry,
                        varDeletedJobEntryID, varDeletedReferenceID, 0) == false)
                    {
                        if (objWS_ProductionPlanning.PP_Common_Check_coupon_exist(varDeletedJobEntryID, varDeletedReferenceID, 0, 0) == false)
                        {
                            //$$$ If delete from dataset is successful
                            if (Delete_From_DataSet(Sql_MyDataSet))
                            {
                                //*** Screen wise changes for parameter

                               // varError_Number = new BL_Common.Form_Common_Method().Update_ALIGNER_CaseStatus(varDeletedJobEntryID, varDeletedReferenceID, (int)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, false);

                                varError_Number = objWS_ProductionPlanning.PP_TJobEntry_Delete(varDeletedJobEntryID, varDeletedReferenceID);

                                //$$$ If delete from database is successful
                                if (varError_Number == 0)
                                {
                                    string JobEntryNo = txtTransactionnumber.Text;
                                    if (JobEntryNo != "")
                                    {
                                        if (Convert.ToBoolean(ConfigurationManager.AppSettings["FireBaseApplicable"]) == true)
                                        {
                                            string varURL = Convert.ToString(ConfigurationManager.AppSettings["FireBaseURl"]);
                                            try
                                            {
                                                varURL += "Communications/" + JobEntryNo;
                                                FirebaseDB firebaseDB = new FirebaseDB(varURL);
                                                //firebaseDB.Delete();
                                            }
                                            catch (Exception)
                                            {
                                            }
                                        }
                                    }
                                    Sql_MyDataSet.AcceptChanges();
                                    Session["PP_TJobEntry_AL_DataSet"] = Sql_MyDataSet;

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

                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                                    }
                                }
                                //$$$ If delete from database is not successful
                                else
                                {
                                    if (varError_Number == BL_Common.Common.Const_Foreign_Key_Violation)
                                    {
                                        Sql_MyDataSet.RejectChanges();
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString();
                                    }
                                    else
                                    {
                                        Sql_MyDataSet.RejectChanges();
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString();
                                    }
                                }
                            }
                            //$$$ If delete from dataset is not successful
                            else
                            {
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString();
                            }
                        }
                        else
                        {
                            ajxmngr.Alert("Coupon has been Appiled On this Impression.Remove It First");
                        }
                    }
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReferenceExisNotAllowed]["Description"].ToString());
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                }
                finally
                {
                    objWS_ProductionPlanning.Dispose();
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
                //if (Convert.ToBoolean((Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["InvoiceGenerated"]) == true)
                //{
                //    btnSave.Enabled = false;
                //    btnSave_Top.Enabled = false;
                //    lnkbtnApplyCoupons.Enabled = false;
                //    lnkbtnApplyCoupons.Attributes.Add("onclick", "this.disabled=false;");
                //}
                //else
                //{
                //    //btnSave.Enabled = true;
                //    //btnSave_Top.Enabled = true;
                //    btnSave.Enabled = Convert.ToBoolean((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Update]["Hasprivilege"]);
                //    btnSave_Top.Enabled = Convert.ToBoolean((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Update]["Hasprivilege"]);

                //    if (cmbJobTypeSoftwareSubComponent.SelectedValue == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_New).ToString())
                //    {
                //        lnkbtnApplyCoupons.Enabled = true;
                //    }
                //    else
                //    {
                //        lnkbtnApplyCoupons.Enabled = false;
                //        lnkbtnApplyCoupons.Attributes.Add("onclick", "this.disabled=false;");
                //    }
                //    //lnkbtnApplyCoupons.Attributes.Add("onclick", "this.disabled=true;");

                //}
                Set_Navigate_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }

        protected void lnkbtnNext_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] + 1);
                Set_Control_Value_From_DataSet();
                //if (Convert.ToBoolean((Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["InvoiceGenerated"]) == true)
                //{
                //    btnSave.Enabled = false;
                //    btnSave_Top.Enabled = false;
                //    lnkbtnApplyCoupons.Enabled = false;
                //    lnkbtnApplyCoupons.Attributes.Add("onclick", "this.disabled=false;");
                //}
                //else
                //{
                //    btnSave.Enabled = Convert.ToBoolean((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Update]["Hasprivilege"]);
                //    btnSave_Top.Enabled = Convert.ToBoolean((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Update]["Hasprivilege"]);

                //    if (cmbJobTypeSoftwareSubComponent.SelectedValue == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_New).ToString())
                //    {
                //        lnkbtnApplyCoupons.Enabled = true;
                //    }
                //    else
                //    {
                //        lnkbtnApplyCoupons.Enabled = false;
                //        lnkbtnApplyCoupons.Attributes.Add("onclick", "this.disabled=false;");
                //    }
                //    //lnkbtnApplyCoupons.Attributes.Add("onclick", "this.disabled=true;");
                //}
                Set_Navigate_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            try
            {
                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= (Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(txtRecord.Text) - 1;
                    Set_Control_Value_From_DataSet();
                    //if (Convert.ToBoolean((Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["InvoiceGenerated"]) == true)
                    //{
                    //    btnSave.Enabled = false;
                    //    btnSave_Top.Enabled = false;
                    //    lnkbtnApplyCoupons.Enabled = false;
                    //    lnkbtnApplyCoupons.Attributes.Add("onclick", "this.disabled=false;");
                    //}
                    //else
                    //{
                    //    btnSave.Enabled = Convert.ToBoolean((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Update]["Hasprivilege"]);
                    //    btnSave_Top.Enabled = Convert.ToBoolean((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Update]["Hasprivilege"]);

                    //    if (cmbJobTypeSoftwareSubComponent.SelectedValue == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_New).ToString())
                    //    {
                    //        lnkbtnApplyCoupons.Enabled = true;
                    //    }
                    //    else
                    //    {
                    //        lnkbtnApplyCoupons.Enabled = false;
                    //        lnkbtnApplyCoupons.Attributes.Add("onclick", "this.disabled=false;");
                    //    }
                    //    //lnkbtnApplyCoupons.Attributes.Add("onclick", "this.disabled=true;");
                    //}
                    Set_Navigate_Button();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveDesiredRecord]["Description"].ToString();
                }
                //$$$ If provided record count information is not valid.
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TotalCountExceed]["Description"].ToString());
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
                Set_Operation_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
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
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["PP_TJobEntry_AL_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["PP_TJobEntry_AL_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Operation_Button();
                        Set_Control_Value_From_DataSet();
                       
                        //if (Convert.ToBoolean((Session["PP_TJobEntry_AL_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["JobDelivered"]) == true)
                        //{
                        //    btnSave.Enabled = true;
                        //    btnSave_Top.Enabled = true;
                        //}
                        //else
                        //{
                        //    btnSave.Enabled = true;
                        //    btnSave_Top.Enabled = true;

                        //}
                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString();
                    }
                }
                //$$$ If Screen in insert mode
                else
                {
                    Clear_Page_Control(true);
                    Get_Cookies();
                    Set_Operation_Button();
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }


        private void ActivateRelatedButtons()
        {
            lnkbtnScanDocument.Enabled = true;
            lnkbtnReminderForMaterial.Enabled = true;
            lnkbtnReasonAndComments.Enabled = true;
            if (cmbJobTypeSoftwareSubComponent.SelectedValue == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_New).ToString())
            {
                lnkbtnApplyCoupons.Enabled = true;
            }
            else
            {
                lnkbtnApplyCoupons.Enabled = false;
                lnkbtnApplyCoupons.Attributes.Add("onclick", "this.disabled=false;");
            }
            lnkbtnSupplierWarrantyInformation.Enabled = true;//srinivas

            //lnkbtnScanDocument.Attributes.Add("OnClick", "Open_ScanDocument('" + txtTransactionnumber.Text.Trim() + "');"); New
            lnkbtnScanDocument.Attributes.Add("OnClick", "Open_ScanDocument('" + txtTransactionnumber.Text.Trim() + "','" + false + "','')");
            //lnkbtnScanDocument.Attributes.Add("OnClick", "Open_ScanDocument('" + Convert.ToInt32(ViewState["JobEntryID"]) + "','" + Convert.ToInt32(ViewState["ReferenceID"]) + "'," + (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry + ")");
            lnkbtnReminderForMaterial.Attributes.Add("OnClick", "Open_ReminderForMaterial('" + Convert.ToInt32(ViewState["JobEntryID"]) + "','" + Convert.ToInt32(ViewState["ReferenceID"]) + "'," + (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry + ")");
            lnkbtnReasonAndComments.Attributes.Add("OnClick", "Open_ReasonAndComments('" + Convert.ToInt32(ViewState["JobEntryID"]) + "','" + Convert.ToInt32(ViewState["ReferenceID"]) + "'," + (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry + "," + Convert.ToInt32(hdfOrganizationUnitID.Value) + ")");
            lnkbtnApplyCoupons.Attributes.Add("OnClick", "Open_ApplyCoupons('" + Convert.ToInt32(hdfCustomerID.Value) + "','" + Convert.ToInt32(ViewState["JobEntryID"]) + "','" + Convert.ToInt32(ViewState["ReferenceID"]) + "','" + txtTransactionnumber.Text.Trim() + "'," + (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry + "," + Convert.ToInt32(hdfOrganizationUnitID.Value) + ")");
            lnkbtnSupplierWarrantyInformation.Attributes.Add("OnClick", "Open_SupplierWarrantInformation('" + Convert.ToInt32(ViewState["JobEntryID"]) + "','" + Convert.ToInt32(ViewState["ReferenceID"]) + "','" + txtTransactionnumber.Text.Trim() + "')");//Srinivas
        }

        protected void txtOrganizationUnitCode__TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtOrganizationUnitCode.Text.Trim());
            hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();
            hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["Description"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Set_Numbering_System_ViewState();
                }
                else
                {
                    cmbNumberingType.Items.Clear();
                    txtNumberingTypeDescription.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
            }
            else
            {
                cmbNumberingType.Items.Clear();
                txtNumberingTypeDescription.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        #region Numbering_Type_Defined

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Numbering_Type_Defined()
        {
            if (cmbNumberingType.Items.Count == 0)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumberingSystemNotExists]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            else
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
        }

        #endregion





        private void SearchDefaultShadeGuide()
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            SearchResult = objWS_ProductionPlanning.PP_MShadeGuide_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_MShadeGuide, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, "", "", true, false, false, out Sql_MyDataSet, out SQL_MyDataAdapter);
            if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                hdfShadeGuide.Value = Sql_MyDataSet.Tables[0].Rows[0]["ShadeGuideID"].ToString();
            }
            objWS_ProductionPlanning.Dispose();
        }



        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            try
            {
                string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
                string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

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
                    case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForConfirmationMessage:
                        {
                            if (Convert.ToBoolean(ViewState["ConfirmationPostBack_JobType"]) == true)
                            {
                                if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                                {
                                    Clear_Page_Control();
                                }
                                else
                                {
                                    cmbJobTypeSoftwareSubComponent.SelectedValue = ViewState["JobType_Old"].ToString();
                                }
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnClear.ID.ToString(), false);
                                ViewState["ConfirmationPostBack_JobType"] = false;
                            }

                            if (Convert.ToBoolean(ViewState["ConfirmationPostBack_RefDocCode"]) == true)
                            {
                                if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                                {

                                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["JobEntryID"]), Convert.ToInt32(ViewState["ReferenceID"]), true, false);

                                    ClearOtherDetails();

                                    grdDetailInformation.Rebind();

                                    hdfProductID.Value = "";
                                    hdfDefultProcessPlanID.Value = "";
                                    txtCouponCode.Text = "";
                                    hdfJobDesign.Value = "";
                                    lnkbtnProcess.Visible = false;

                                    chkIsProductChange.Checked = false;
                                }
                                else
                                {
                                    cmbCaseType.SelectedValue = Convert.ToInt32(ViewState["CaseType"]).ToString();

                                }
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbCaseType.ID.ToString(), false);
                                ViewState["ConfirmationPostBack_RefDocCode"] = false;
                                hdfSoftwareSubComponentID.Value = "";

                            }


                            if (Convert.ToBoolean(ViewState["ConfirmationPostBack_CmbStep"]) == true)
                            {
                                if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                                {

                                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["JobEntryID"]), Convert.ToInt32(ViewState["ReferenceID"]), true, false);

                                    ClearOtherDetails();

                                    grdDetailInformation.Rebind();

                                    hdfProductID.Value = "";
                                    hdfDefultProcessPlanID.Value = "";
                                    txtCouponCode.Text = "";
                                    hdfJobDesign.Value = "";
                                    lnkbtnProcess.Visible = false;

                                    chkIsProductChange.Checked = false;
                                }
                                else
                                {
                                    cmbStep.SelectedValue = Convert.ToInt32(ViewState["CmbStep"]).ToString();

                                }
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbStep.ID.ToString(), false);
                                ViewState["ConfirmationPostBack_CmbStep"] = false;
                                hdfSoftwareSubComponentID.Value = "";

                            }



                            if (Convert.ToBoolean(ViewState["ConfirmationPostBack_CmbVirtualStep"]) == true)
                            {
                                if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                                {

                                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["JobEntryID"]), Convert.ToInt32(ViewState["ReferenceID"]), true, false);

                                    ClearOtherDetails();

                                    grdDetailInformation.Rebind();

                                    hdfProductID.Value = "";
                                    hdfDefultProcessPlanID.Value = "";
                                    txtCouponCode.Text = "";
                                    hdfJobDesign.Value = "";
                                    lnkbtnProcess.Visible = false;

                                    chkIsProductChange.Checked = false;
                                }
                                else
                                {
                                    cmbVirtualStep.SelectedValue = Convert.ToInt32(ViewState["CmbVirtualStep"]).ToString();

                                }
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbStep.ID.ToString(), false);
                                ViewState["ConfirmationPostBack_CmbVirtualStep"] = false;
                                hdfSoftwareSubComponentID.Value = "";

                            }


                            if (Convert.ToBoolean(ViewState["ConfirmationPostBack_cmbFabricationMode"]) == true)
                            {
                                if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                                {

                                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["JobEntryID"]), Convert.ToInt32(ViewState["ReferenceID"]), true, false);

                                    ClearOtherDetails();

                                    grdDetailInformation.Rebind();

                                    hdfProductID.Value = "";
                                    hdfDefultProcessPlanID.Value = "";
                                    txtCouponCode.Text = "";
                                    hdfJobDesign.Value = "";
                                    lnkbtnProcess.Visible = false;

                                    chkIsProductChange.Checked = false;
                                }
                                else
                                {
                                    cmbFabricationMode.SelectedValue = Convert.ToInt32(ViewState["cmbFabricationMode"]).ToString();

                                }
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbStep.ID.ToString(), false);
                                ViewState["ConfirmationPostBack_cmbFabricationMode"] = false;
                                hdfSoftwareSubComponentID.Value = "";

                            }


                            //============================================\\
                            if (Convert.ToBoolean(ViewState["oldImpressionNo_Confirmation"]) == true)
                            {
                                if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                                {
                                    btnSave_Click(null, null);
                                }
                                else
                                {
                                    btnClear_Click(null, null);
                                }
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnClear.ID.ToString(), false);
                                ViewState["oldImpressionNo_Confirmation"] = false;
                            }
                            //============================================\\



                        }
                        break;

                    case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                        {
                            BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.SA_TCaseEntry);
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
                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch:
                                            {
                                                if (varSearchComponent[2].ToString() == txtTransactionnumber.ID.ToString())
                                                {
                                                    varControlArrayList.Add(null);
                                                    varControlArrayList.Add(null);
                                                    varControlArrayList.Add(txtTransactionnumber);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_6, varSearchComponent.Length);
                                                    if (txtTransactionnumber.Text != "")
                                                    {
                                                        ViewState["Search_From_TextChange"] = true;
                                                        btnSearch_Click(sender, e);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionnumber);
                                                    }
                                                }

                                                if (varSearchComponent[2].ToString() == txtReferenceImpressionNo.ID.ToString())
                                                {
                                                    varControlArrayList.Add(hdfReferenceJobEntryID);
                                                    varControlArrayList.Add(hdfReferenceJobEntryReferenceID);
                                                    varControlArrayList.Add(txtReferenceImpressionNo);
                                                    //varControlArrayList.Add(hdfCustomerID);
                                                    //varControlArrayList.Add(txtCustomerCode);
                                                    //varControlArrayList.Add(txtCustomerDescription);
                                                    //varControlArrayList.Add(hdfPreferenceFeedBackID);
                                                    //varControlArrayList.Add(hdfReferenceCustomerID);
                                                    //varControlArrayList.Add(txtReferenceCustomerCode);
                                                    //varControlArrayList.Add(txtReferenceCustomer);
                                                    //varControlArrayList.Add(hdfParentCustomerID);
                                                    //varControlArrayList.Add(txtParentCustomerCode);
                                                    //varControlArrayList.Add(txtParentDescription);
                                                    //varControlArrayList.Add(hdfBranchID);
                                                    //varControlArrayList.Add(txtBranchCode);
                                                    //varControlArrayList.Add(txtBranch);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_6, varSearchComponent.Length);

                                                    if (hdfReferenceJobEntryID.Value != "" && hdfReferenceJobEntryReferenceID.Value != "")
                                                    {
                                                        SearchReferenceInfo();

                                                    }
                                                    else
                                                    {
                                                        Clear_Page_Control();
                                                    }


                                                }
                                            }
                                            break;

                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser:
                                            {
                                                if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                                {
                                                    varControlArrayList.Add(hdfOrganizationUnitID);
                                                    varControlArrayList.Add(txtOrganizationUnitCode);
                                                    varControlArrayList.Add(txtOrganizationUnit);
                                                    varControlArrayList.Add(hdfOUCalendarStartingDate);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    if (hdfOrganizationUnitID.Value != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                                                        if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                        {
                                                            Set_Numbering_System_ViewState();
                                                        }
                                                        else
                                                        {
                                                            cmbNumberingType.Items.Clear();
                                                            txtNumberingTypeDescription.Text = "";
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                                        }
                                                    }
                                                    else
                                                    {
                                                        cmbNumberingType.Items.Clear();
                                                        txtNumberingTypeDescription.Text = "";
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                                    }
                                                }
                                            }
                                            break;


                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.SA_TPatientEntry:
                                            {
                                                rblistGender.ClearSelection();
                                                if (varSearchComponent[2].ToString() == txtPatientEntryCode.ID.ToString())
                                                {
                                                    varControlArrayList.Add(hdfPatientEntryID);
                                                    varControlArrayList.Add(hdfPatientReferenceID);
                                                    varControlArrayList.Add(txtPatientEntryCode);
                                                    varControlArrayList.Add(txtPatient);
                                                    varControlArrayList.Add(hdfCustomerID);
                                                    varControlArrayList.Add(hdfBranchID);
                                                    varControlArrayList.Add(hdfDoctorID);
                                                    varControlArrayList.Add(txtAge);
                                                    varControlArrayList.Add(rblistGender);



                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                    if (hdfPatientEntryID.Value != "")
                                                    {
                                                        hdfReferenceCustomerID.Value = hdfCustomerID.Value;
                                                        //if (Convert.ToInt32(cmbStep.SelectedValue == "" ? "0" : cmbStep.SelectedValue) != (int)BL_Common.Common.Enum_SA_CaseEntry_Stage.Review)
                                                        //{
                                                        //    Search_OtherDetail_Information_Aligners(Convert.ToInt32(hdfPatientEntryID.Value == "" ? "0" : hdfPatientEntryID.Value), Convert.ToInt32(hdfPatientReferenceID.Value == "" ? "0" : hdfPatientReferenceID.Value), 0, 0);
                                                        //    Set_OtherDetail_Dataset();
                                                        //}

                                                        if (Convert.ToInt32(hdfReferenceCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceCustomerID.Value) > 0)
                                                        {
                                                            string varErrorMsg = "";
                                                            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                                                            varErrorMsg = objWS_ProductionPlanning.Check_SD_MCustomer_Credit_Block_New(Convert.ToInt32(hdfReferenceCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceCustomerID.Value), objLogin_Information.LoginCompanyID, 0);
                                                            if (varErrorMsg != "")
                                                            {
                                                                hdfPatientEntryID.Value = "";
                                                                hdfPatientReferenceID.Value = "";
                                                                txtPatientEntryCode.Text = "";
                                                                txtPatient.Text = "";
                                                                hdfCustomerID.Value = "";
                                                                hdfReferenceCustomerID.Value = "";
                                                                hdfDoctorID.Value = "";
                                                                hdfBranchID.Value = "";
                                                                rblistGender.ClearSelection();
                                                                ajxmngr.Alert(varErrorMsg);
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatientEntryCode);
                                                                return;
                                                            }
                                                        }
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnCustomerDetail);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatientEntryCode);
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
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceEntryNo);
            }
        }

        protected void txtRecordTop_TextChanged(object sender, EventArgs e)
        {
            txtRecord.Text = txtRecordTop.Text;
        }

        protected void txtRecord_TextChanged(object sender, EventArgs e)
        {
            txtRecordTop.Text = txtRecord.Text;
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
            }
        }

        private decimal GetPriceListRate()
        {
            decimal varPrice = 0;
            try
            {
                //objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                //varPrice = objWS_ProductionPlanning.Get_PP_MPricelist_Rate(0, 0, Convert.ToInt32(hdfProductID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProductID.Value), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), 0, 0, 0, Convert.ToDateTime(dtpTransactiondate.SelectedDate), false);
                //return varPrice;

                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                if (Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value) !=
                    Convert.ToInt32(hdfReferenceCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceCustomerID.Value))
                    varPrice = objWS_ProductionPlanning.Get_PP_MPricelist_Rate(0, 0, Convert.ToInt32(hdfProductID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProductID.Value), Convert.ToInt32(hdfReferenceCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceCustomerID.Value), 0, 0, 0, Convert.ToDateTime(dtpTransactiondate.SelectedDate), true);
                else
                    varPrice = objWS_ProductionPlanning.Get_PP_MPricelist_Rate(0, 0, Convert.ToInt32(hdfProductID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProductID.Value), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), 0, 0, 0, Convert.ToDateTime(dtpTransactiondate.SelectedDate), false);
                return varPrice;
            }
            catch
            {
                return varPrice;
            }
            finally
            {
                objWS_ProductionPlanning.Dispose();
            }

        }

        private decimal GeRefCustPriceListRate()
        {
            decimal varRefCustPrice = 0;
            try
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                if (Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value) !=
                    Convert.ToInt32(hdfReferenceCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceCustomerID.Value))
                    varRefCustPrice = objWS_ProductionPlanning.Get_PP_MPricelist_Rate(0, 0, Convert.ToInt32(hdfProductID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProductID.Value), Convert.ToInt32(hdfReferenceCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceCustomerID.Value), 0, 0, 0, Convert.ToDateTime(dtpTransactiondate.SelectedDate), false);
                else
                    varRefCustPrice = objWS_ProductionPlanning.Get_PP_MPricelist_Rate(0, 0, Convert.ToInt32(hdfProductID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProductID.Value), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), 0, 0, 0, Convert.ToDateTime(dtpTransactiondate.SelectedDate), false);
                return varRefCustPrice;
            }
            catch
            {
                return varRefCustPrice;
            }
            finally
            {
                objWS_ProductionPlanning.Dispose();
            }

        }

        private void Update_Detail_Dataset(
            string varSelectedTeethSequenceID,
            string varSelectedTeeth,
            int varselectedTeethCount,
            int ProductID,
            int JobDesignID,
            GridEditableItem varGridEditableItem,
            int ProcessPlanID)
        {
            // new code on 14 noo to get price based on customer and product

            decimal varPrice = 0;
            decimal varRefCustPrice = 0;
            if (Convert.ToInt16(cmbJobTypeSoftwareSubComponent.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Redo) || Convert.ToInt16(cmbJobTypeSoftwareSubComponent.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Correction))
            {
                varPrice = 0;
                varRefCustPrice = 0;
            }
            else
            {
                varPrice = GetPriceListRate();
                varRefCustPrice = GeRefCustPriceListRate();
            }
            (varGridEditableItem[pconst_grdDetailInformation_JobEntryDesignDetailID].Controls[0] as RadNumericTextBox).Text = "0";


            (varGridEditableItem[pconst_grdDetailInformation_IsStageDesignWise].Controls[0] as CheckBox).Checked = false;
            (varGridEditableItem[pconst_grdDetailInformation_SelectedToothNumber].Controls[0] as TextBox).Text = varSelectedTeeth;
            (varGridEditableItem[pconst_grdDetailInformation_ToothNumberSequenceID].Controls[0] as TextBox).Text = varSelectedTeethSequenceID;
            (varGridEditableItem[pconst_grdDetailInformation_NoOfUnit].Controls[0] as RadNumericTextBox).Text = varselectedTeethCount.ToString();
            (varGridEditableItem[pconst_grdDetailInformation_Price].Controls[0] as RadNumericTextBox).Text = varPrice.ToString();
            (varGridEditableItem[pconst_grdDetailInformation_PriceListPrice].Controls[0] as RadNumericTextBox).Text = varPrice.ToString();
            (varGridEditableItem[pconst_grdDetailInformation_PriceAfterDiscount].Controls[0] as RadNumericTextBox).Text = varPrice.ToString();
            (varGridEditableItem[pconst_grdDetailInformation_ProcessPlanID].Controls[0] as RadNumericTextBox).Text = ProcessPlanID.ToString();
            (varGridEditableItem[pconst_grdDetailInformation_Latest].Controls[0] as CheckBox).Checked = true;
            (varGridEditableItem[pconst_grdDetailInformation_Remark].Controls[0] as TextBox).Text = "";
            (varGridEditableItem[pconst_grdDetailInformation_RefPrice].Controls[0] as RadNumericTextBox).Text = varRefCustPrice.ToString();
            (varGridEditableItem[pconst_grdDetailInformation_RefPriceListPrice].Controls[0] as RadNumericTextBox).Text = varRefCustPrice.ToString();

            if (Convert.ToInt32((varGridEditableItem[pconst_grdDetailInformation_ProductID].Controls[0] as RadComboBox).SelectedValue) == BL_Common.Common.Const_Active_Aligner_ID)
            {
                if (ViewState["VirtualSetup"] != null)
                {
                    if (((varGridEditableItem[pconst_grdDetailInformation_LowerAligner].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (varGridEditableItem[pconst_grdDetailInformation_LowerAligner].Controls[0] as RadNumericTextBox).Text) == "0")
                    {
                        (varGridEditableItem[pconst_grdDetailInformation_LowerAligner].Controls[0] as RadNumericTextBox).Text = (ViewState["VirtualSetup"] as DataSet).Tables[0].Rows[0]["LowerAligner"].ToString();
                    }
                    if (((varGridEditableItem[pconst_grdDetailInformation_UpperAligner].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (varGridEditableItem[pconst_grdDetailInformation_UpperAligner].Controls[0] as RadNumericTextBox).Text) == "0")
                    {
                        (varGridEditableItem[pconst_grdDetailInformation_UpperAligner].Controls[0] as RadNumericTextBox).Text = (ViewState["VirtualSetup"] as DataSet).Tables[0].Rows[0]["UpperAligner"].ToString();
                    }
                }
                if (Convert.ToInt32(cmbStep.SelectedValue == "" ? "0" : cmbStep.SelectedValue) == (int)BL_Common.Common.Enum_SA_CaseEntry_Stage.Fabrication)
                {
                    if (Convert.ToInt32(cmbFabricationMode.SelectedValue == "" ? "0" : cmbFabricationMode.SelectedValue) == 2)//Phase Delivery
                    {
                        (varGridEditableItem[pconst_grdDetailInformation_UpperAligner].Controls[0] as RadNumericTextBox).Enabled = true;
                        (varGridEditableItem[pconst_grdDetailInformation_LowerAligner].Controls[0] as RadNumericTextBox).Enabled = true;
                    }
                }
                else
                {
                    (varGridEditableItem[pconst_grdDetailInformation_UpperAligner].Controls[0] as RadNumericTextBox).Enabled = false;
                    (varGridEditableItem[pconst_grdDetailInformation_LowerAligner].Controls[0] as RadNumericTextBox).Enabled = false;
                }
            }
            else
            {
                if (Convert.ToInt32((varGridEditableItem[pconst_grdDetailInformation_JobDesignID].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (varGridEditableItem[pconst_grdDetailInformation_JobDesignID].Controls[0] as RadComboBox).SelectedValue) == 5) // Upper 
                {
                    (varGridEditableItem[pconst_grdDetailInformation_UpperAligner].Controls[0] as RadNumericTextBox).Enabled = true;
                    (varGridEditableItem[pconst_grdDetailInformation_LowerAligner].Controls[0] as RadNumericTextBox).Enabled = false;

                    (varGridEditableItem[pconst_grdDetailInformation_UpperAligner].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdDetailInformation_LowerAligner].Controls[0] as RadNumericTextBox).Text = "";
                }
                else if (Convert.ToInt32((varGridEditableItem[pconst_grdDetailInformation_JobDesignID].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (varGridEditableItem[pconst_grdDetailInformation_JobDesignID].Controls[0] as RadComboBox).SelectedValue) == 6) //Lower
                {
                    (varGridEditableItem[pconst_grdDetailInformation_UpperAligner].Controls[0] as RadNumericTextBox).Enabled = false;
                    (varGridEditableItem[pconst_grdDetailInformation_LowerAligner].Controls[0] as RadNumericTextBox).Enabled = true;

                    (varGridEditableItem[pconst_grdDetailInformation_UpperAligner].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdDetailInformation_LowerAligner].Controls[0] as RadNumericTextBox).Text = "";
                }
                else if (Convert.ToInt32((varGridEditableItem[pconst_grdDetailInformation_JobDesignID].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (varGridEditableItem[pconst_grdDetailInformation_JobDesignID].Controls[0] as RadComboBox).SelectedValue) == 7) //Upper && Lower
                {
                    (varGridEditableItem[pconst_grdDetailInformation_UpperAligner].Controls[0] as RadNumericTextBox).Enabled = true;
                    (varGridEditableItem[pconst_grdDetailInformation_LowerAligner].Controls[0] as RadNumericTextBox).Enabled = true;

                    (varGridEditableItem[pconst_grdDetailInformation_UpperAligner].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdDetailInformation_LowerAligner].Controls[0] as RadNumericTextBox).Text = "";
                }
            }
        }

        private void Update_OtherDetail_Dataset(bool varDelete)
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (ViewStateOtherInfo == null)
                ViewStateOtherInfo = new List<BL_Common.PP_TJobEntry_OtherInfoDTO>();

            BL_Common.PP_TJobEntry_OtherInfoDTO objOtherInfo = new BL_Common.PP_TJobEntry_OtherInfoDTO();

            objOtherInfo.ProductID = Convert.ToInt32(hdfProductID.Value == "" ? "0" : hdfProductID.Value);
            objOtherInfo.JobDesignID = Convert.ToInt32(hdfJobDesign.Value == "" ? "0" : hdfJobDesign.Value);
            objOtherInfo.JobEntryNo = "";
            //objOtherInfo.Shoulder = chkShoulder.Checked;
            //objOtherInfo.DeepChamper = chkDeepChamfer.Checked;
            //objOtherInfo.LightChamfer = chkLightChamfer.Checked;
            //objOtherInfo.Chamfer = chkChamfer.Checked;
            //objOtherInfo.ShoulderWithBevel = chkSWBevel.Checked;
            //objOtherInfo.FeatherEdge = chkFeather.Checked;
            //objOtherInfo.TrayIn = rdTrayIn.Checked;
            //objOtherInfo.BisqueBake = rbBisqueBake.Checked;
            //objOtherInfo.CopingTryIn = rbCopingTryIn.Checked;
            //objOtherInfo.PMMATryIn = rbPMMATryIn.Checked;
            //objOtherInfo.Final = rbFinal.Checked;
            //objOtherInfo.TrayIn_Other = rbOther.Checked;
            //objOtherInfo.TrayIn_Remarks = txtOther_1.Text;
            objOtherInfo.ImpressionUL = chkImpressionUL.Checked;


            //objOtherInfo.SettingTry = rbSettingTry.Checked;
            //objOtherInfo.DesignCPD = rbDesignCPD.Checked;
            //objOtherInfo.JIGGtry = rbJIGGtry.Checked;

            objOtherInfo.FullArch = chkFullArch.Checked;
            //objOtherInfo.HalfArch = chkHalfArch.Checked;
            //objOtherInfo.Articulator = chkArticulator.Checked;
            objOtherInfo.Bite = chkBite.Checked;
            objOtherInfo.ModuleUL = chkModelsUL.Checked;
            //objOtherInfo.Photos = chkPhotos.Checked;
            //objOtherInfo.Enclosed_Other = chkOthers.Checked;
            //objOtherInfo.Enclosed_Remarks = txtOther_2.Text;
            //objOtherInfo.Light = chkLight.Checked;
            //objOtherInfo.Medium = chkMedium.Checked;
            //objOtherInfo.Heavy = chkHeavy.Checked;
            //objOtherInfo.FollRelief = chkFollRelief.Checked;
            //objOtherInfo.PositiveContact = chkPositiveContact.Checked;
            //objOtherInfo.MetalOcculusal = chkMetalOcculusal.Checked;
            //objOtherInfo.ReductionCoping = chkReductionCoping.Checked;
            //objOtherInfo.AdjustOpposite = chkAdjustOpposing.Checked;
            //objOtherInfo.Broad_CE = chkBroad.Checked;
            //objOtherInfo.Light_CE = chkLight_CE.Checked;
            //objOtherInfo.Tight_CE = chkTight.Checked;
            //objOtherInfo.Facial180 = chkFacial.Checked;
            //objOtherInfo.AllAround360 = chkAllAround.Checked;
            //objOtherInfo.ModifiedRidge = chkModifiedRidge.Checked;
            //objOtherInfo.FullRidge = chkFullRidge.Checked;
            //objOtherInfo.Sanitary = chkSanitary.Checked;
            //objOtherInfo.Ovate = chkOvate.Checked;
            //objOtherInfo.NoMetalCollar = chkNoMetalCollar.Checked;
            //objOtherInfo.MetalLingualCollar = chkMetalLingualCollar.Checked;
            //objOtherInfo.MetalCollar360 = chkMetalCollar.Checked;
            //objOtherInfo.MetalOccusal_Lingual = chkMetalocclusalLingual.Checked;
            //objOtherInfo.MetalIsland = chkMetalIsland.Checked;
            objOtherInfo.OtherInstructions = txtOtherInstructions.Text;
            objOtherInfo.ImpressionLower = chkImpressionLower.Checked;
            objOtherInfo.ModelsLower = chkModelsLower.Checked;

            //New Options Added - May 4, 2015 --Vikash
            //objOtherInfo.Photos_Email = chkPhotos_Email.Checked;
            //objOtherInfo.Photos_Case = chkPhotos_Case.Checked;
            //objOtherInfo.Photos_Rx = chkPhotos_Rx.Checked;
            //objOtherInfo.Dark = chkDark.Checked;
            //objOtherInfo.Staining_Pan = chkStainingPan.Checked;
            //objOtherInfo.Tobacco = chkTobacco.Checked;
            //objOtherInfo.Florocis = chkFlorocis.Checked;
            //objOtherInfo.Occlusal_Others = chkOtherOC.Checked;
            //objOtherInfo.Occlusal_Remarks = txtOtherOC.Text;
            //objOtherInfo.CloseEmbrasures = chkCloseEmbrasure.Checked;
            //objOtherInfo.DiastemaCloseMesial = chkDiastema.Checked;
            //objOtherInfo.CloseDistal = chkCloseDistal.Checked;
            //objOtherInfo.Bullet = chkBullet.Checked;
            //objOtherInfo.MetalCollar180 = chk180MetalCollar.Checked;
            //objOtherInfo.pointMetalColor = chkPointMetalCollar.Checked;
            //objOtherInfo.GumsMargin = chkGumsMargin.Checked;
            //objOtherInfo.DeepMargin = chkDeepMargin.Checked;
            //objOtherInfo.StudyModel = chkStudyModel.Checked;
            //objOtherInfo.PD = chkPD.Checked;
            //objOtherInfo.ShoulderPorcelain = chkShoulderPorcelain.Checked;
            //objOtherInfo.PinkPorcelain = chkPinkPorcelain.Checked;
            //objOtherInfo.BiteRaise5mm = chkBiteRase5MM.Checked;
            //objOtherInfo.BiteRaise6mm = chkBiteRase6MM.Checked;
            //objOtherInfo.BiteRaise7mm = chkBiteRase7MM.Checked;
            //objOtherInfo.Jig = chkJig.Checked;
            //objOtherInfo.BallTop = chkBallTop.Checked;
            //objOtherInfo.ImpressionPostScrew = chkImpressionPostScrew.Checked;
            //objOtherInfo.Analog = chkAnalog.Checked;
            //objOtherInfo.GingivalMask = chkGingivalMask.Checked;
            //objOtherInfo.Abutment = chkAbutment.Checked;
            //objOtherInfo.CementRetained = chkCementRetained.Checked;
            //objOtherInfo.ScrewRetained = chkScrewRetained.Checked;
            //objOtherInfo.CRWithScrewAccessHole = chkCRWithScrewAccessHole.Checked;
            //objOtherInfo.AbutmentFinishLine = chkAbutmentFinishLine.Checked;
            //objOtherInfo.GingivalFinishLine = chkGingivalFinishLine.Checked;
            //objOtherInfo.Supragingival = chkSupragingival.Checked;
            //objOtherInfo.Dot5mm_Subgingival = chkdot5mmSubgingival.Checked;
            //objOtherInfo.Equigingival = chkEquigingival.Checked;
            //objOtherInfo.OnemmSubgingival = chk1mmSubgingival.Checked;


            //objOtherInfo.TTFullArch = chkTTFullArch.Checked;
            //objOtherInfo.TTHalfArch = chkTTHalfArch.Checked;
            objOtherInfo.TripleTray_Color = "";// cpTT.SelectedColor.Name;//chkTripleTray.ForeColor.Name;
            //objOtherInfo.NoHighPoint = chkNoHighPoint.Checked;
            //objOtherInfo.SmallScrew = chkSmallScrew.Checked;

            //objOtherInfo.SmallScrew_Qty = txtSmallScrew.Text.Trim();
            //objOtherInfo.Abutment_Qty = txtAbutment.Text.Trim();
            //objOtherInfo.GingivalMask_Qty = txtGingivalMask.Text.Trim();
            //objOtherInfo.Analog_Qty = txtAnalog.Text.Trim();
            //objOtherInfo.ImpPostScrew_Qty = txtImpPostScrew.Text.Trim();
            //objOtherInfo.BallTop_Qty = txtBallTop.Text.Trim();
            //objOtherInfo.Jig_Qty = txtJig.Text.Trim();
            objOtherInfo.FullArch_Qty = (txtFullArch.Text == "" ? "0" : txtFullArch.Text);
            //objOtherInfo.HalfArch_Qty = (txtHalfArch.Text == "" ? "0" : txtHalfArch.Text);
            //objOtherInfo.TTFullArch_Qty = (txtTTFullArch.Text == "" ? "0" : txtTTFullArch.Text);
            //objOtherInfo.TTHalfArch_Qty = (txtTTHalfArch.Text == "" ? "0" : txtTTHalfArch.Text);
            //objOtherInfo.Articulator_Qty = (txtArticulator.Text == "" ? "0" : txtArticulator.Text);
            //cmbAttention.SelectedValue = cmbAttention.SelectedValue == "" ? "0" : cmbAttention.SelectedValue;


            objOtherInfo.FinalImpU = chkFinalImpU.Checked;
            objOtherInfo.FinalImpL = chkFinalImpL.Checked;
            objOtherInfo.FrontOcclusionView = chkFrontOcclusionView.Checked;
            objOtherInfo.RightOcclusionView = chkRightOcclusionView.Checked;
            objOtherInfo.LeftOcclusionView = chkLeftOcclusionView.Checked;
            objOtherInfo.UpperOcclusalView = chkUpperOcclusalView.Checked;
            objOtherInfo.LowerOcclusalView = chkLowerOcclusalView.Checked;
            objOtherInfo.FrontFaceNotSmiling = chkFrontFaceNotSmiling.Checked;
            objOtherInfo.FrontFaceSmiling = chkFrontFaceSmiling.Checked;
            objOtherInfo.ProfileNotSmiling = chkProfileNotSmiling.Checked;
            objOtherInfo.ProfileSmiling = chkProfileSmiling.Checked;
            objOtherInfo.threeFourthFaceSmiling = chk34thFaceSmiling.Checked;
            objOtherInfo.OPG = chkOPG.Checked;
            objOtherInfo.LatCeph = chkLatCeph.Checked;
            objOtherInfo.CBCT = chkCBCT.Checked;

            objOtherInfo.Anterior = chkAnterior.Checked;
            objOtherInfo.FullArchOther = chkFullArchother.Checked;
            objOtherInfo.LocalOutstation = rblistLocalOutstation.SelectedValue;
            objOtherInfo.OutstationPatientDate = Convert.ToDateTime(dtpOutstationPatient.SelectedDate == null ? objLogin_Information.NullDate : dtpOutstationPatient.SelectedDate);
            objOtherInfo.TentativePlan = txtTentativePlan.Text;
            objOtherInfo.finalmodelupper = chkfinalmodelupper.Checked;
            objOtherInfo.finalmodellower = chkfinalmodellower.Checked;

            objOtherInfo.FI_Upper_Fr = Convert.ToInt32(txtFI_Upper_Fr.Text == "" ? "0" : txtFI_Upper_Fr.Text);
            objOtherInfo.FI_Upper_To = Convert.ToInt32(txtFI_Upper_To.Text == "" ? "0" : txtFI_Upper_To.Text);
            objOtherInfo.FI_Lower_Fr = Convert.ToInt32(txtFI_Lower_Fr.Text == "" ? "0" : txtFI_Lower_Fr.Text);
            objOtherInfo.FI_Lower_To = Convert.ToInt32(txtFI_Lower_To.Text == "" ? "0" : txtFI_Lower_To.Text);

            //bool isAlreadyExist = ViewStateOtherInfo.Exists(x => x.ProductID == Convert.ToInt32(hdfProductID.Value == "" ? "0" : hdfProductID.Value) && x.JobDesignID == Convert.ToInt32(hdfJobDesign.Value == "" ? "0" : hdfJobDesign.Value));
            //if (isAlreadyExist)
            //{
            //    objOtherInfo.OtherInfoID = ViewStateOtherInfo.Where(x => x.ProductID == Convert.ToInt32(hdfProductID.Value == "" ? "0" : hdfProductID.Value) && x.JobDesignID == Convert.ToInt32(hdfJobDesign.Value == "" ? "0" : hdfJobDesign.Value)).ToList().FirstOrDefault().OtherInfoID;
            //    objOtherInfo.ReferenceID = ViewStateOtherInfo.Where(x => x.ProductID == Convert.ToInt32(hdfProductID.Value == "" ? "0" : hdfProductID.Value) && x.JobDesignID == Convert.ToInt32(hdfJobDesign.Value == "" ? "0" : hdfJobDesign.Value)).ToList().FirstOrDefault().ReferenceID;
            //    objOtherInfo.edit = true;
            //    objOtherInfo.delete = false;
            //    ViewStateOtherInfo.RemoveAll(x => x.ProductID == Convert.ToInt32(hdfProductID.Value == "" ? "0" : hdfProductID.Value) && x.JobDesignID == Convert.ToInt32(hdfJobDesign.Value == "" ? "0" : hdfJobDesign.Value));

            //}


            ///Sudhir Change 
            bool isAlreadyExist = ViewStateOtherInfo.Exists(x => x.ProductID == Convert.ToInt32(hdfProductID.Value == "" ? "0" : hdfProductID.Value));
            if (isAlreadyExist)
            {
                objOtherInfo.OtherInfoID = ViewStateOtherInfo.Where(x => x.ProductID == Convert.ToInt32(hdfProductID.Value == "" ? "0" : hdfProductID.Value)).ToList().FirstOrDefault().OtherInfoID;
                objOtherInfo.ReferenceID = ViewStateOtherInfo.Where(x => x.ProductID == Convert.ToInt32(hdfProductID.Value == "" ? "0" : hdfProductID.Value)).ToList().FirstOrDefault().ReferenceID;
                objOtherInfo.edit = true;
                objOtherInfo.delete = false;
                ViewStateOtherInfo.RemoveAll(x => x.ProductID == Convert.ToInt32(hdfProductID.Value == "" ? "0" : hdfProductID.Value));
            }


            objOtherInfo.delete = varDelete;
            ViewState["objOtherInfo"] = objOtherInfo;
            ViewStateOtherInfo.Add(objOtherInfo);

            // int NoOfPrefsSelected = BL_Common.Helper.CheckForMaxPreferences(ViewStateOtherInfo);
            // if (NoOfPrefsSelected > 15)
            // {
            //     ajxmngr.Alert("Maximum 15 Preferences Are Allowed And If You Want More Then Please Write It To Other Instructions.");
            //     //return 1;
            // }
            // //else
            // //{
            //     //return 0;
            //// }

        }

        private void Set_OtherDetail_Dataset()
        {

            if (ViewStateOtherInfo != null)
            {
                BL_Common.PP_TJobEntry_OtherInfoDTO objOtherInfo = new BL_Common.PP_TJobEntry_OtherInfoDTO();
                objOtherInfo = ViewStateOtherInfo.Where(x => x.ProductID == x.ProductID).FirstOrDefault();
                if (objOtherInfo != null)
                {

                    //chkShoulder.Checked = objOtherInfo.Shoulder;
                    //chkDeepChamfer.Checked = objOtherInfo.DeepChamper;
                    //chkLightChamfer.Checked = objOtherInfo.LightChamfer;
                    //chkChamfer.Checked = objOtherInfo.Chamfer;
                    //chkSWBevel.Checked = objOtherInfo.ShoulderWithBevel;
                    //chkFeather.Checked = objOtherInfo.FeatherEdge;
                    //rdTrayIn.Checked = objOtherInfo.TrayIn;
                    //rbBisqueBake.Checked = objOtherInfo.BisqueBake;
                    //rbCopingTryIn.Checked = objOtherInfo.CopingTryIn;
                    //rbPMMATryIn.Checked = objOtherInfo.PMMATryIn;
                    //rbFinal.Checked = objOtherInfo.Final;
                    //rbOther.Checked = objOtherInfo.TrayIn_Other;
                    //txtOther_1.Text = objOtherInfo.TrayIn_Remarks;
                    chkImpressionUL.Checked = objOtherInfo.ImpressionUL;
                    chkfinalmodelupper.Checked = objOtherInfo.finalmodelupper;
                    chkfinalmodellower.Checked = objOtherInfo.finalmodellower;

                    //rbSettingTry.Checked = objOtherInfo.SettingTry;
                    //rbDesignCPD.Checked = objOtherInfo.DesignCPD;
                    //rbJIGGtry.Checked = objOtherInfo.JIGGtry;

                    chkFullArch.Checked = objOtherInfo.FullArch;
                    //chkHalfArch.Checked = objOtherInfo.HalfArch;

                    //chkArticulator.Checked = objOtherInfo.Articulator;
                    chkBite.Checked = objOtherInfo.Bite;
                    chkModelsUL.Checked = objOtherInfo.ModuleUL;
                    //chkPhotos.Checked = objOtherInfo.Photos;
                    //chkOthers.Checked = objOtherInfo.Enclosed_Other;
                    //txtOther_2.Text = objOtherInfo.Enclosed_Remarks;
                    //chkLight.Checked = objOtherInfo.Light;
                    //chkMedium.Checked = objOtherInfo.Medium;
                    //chkHeavy.Checked = objOtherInfo.Heavy;
                    //chkFollRelief.Checked = objOtherInfo.FollRelief;
                    //chkPositiveContact.Checked = objOtherInfo.PositiveContact;
                    //chkMetalOcculusal.Checked = objOtherInfo.MetalOcculusal;
                    //chkReductionCoping.Checked = objOtherInfo.ReductionCoping;
                    //chkAdjustOpposing.Checked = objOtherInfo.AdjustOpposite;
                    //chkBroad.Checked = objOtherInfo.Broad_CE;
                    //chkLight_CE.Checked = objOtherInfo.Light_CE;
                    //chkTight.Checked = objOtherInfo.Tight_CE;
                    //chkFacial.Checked = objOtherInfo.Facial180;
                    //chkAllAround.Checked = objOtherInfo.AllAround360;
                    //chkModifiedRidge.Checked = objOtherInfo.ModifiedRidge;
                    //chkFullRidge.Checked = objOtherInfo.FullRidge;
                    //chkSanitary.Checked = objOtherInfo.Sanitary;
                    //chkOvate.Checked = objOtherInfo.Ovate;
                    //chkNoMetalCollar.Checked = objOtherInfo.NoMetalCollar;
                    //chkMetalLingualCollar.Checked = objOtherInfo.MetalLingualCollar;
                    //chkMetalCollar.Checked = objOtherInfo.MetalCollar360;
                    //chkMetalocclusalLingual.Checked = objOtherInfo.MetalOccusal_Lingual;
                    //chkMetalIsland.Checked = objOtherInfo.MetalIsland;
                    txtOtherInstructions.Text = objOtherInfo.OtherInstructions;  //rupesh
                    chkImpressionLower.Checked = objOtherInfo.ImpressionLower;
                    chkModelsLower.Checked = objOtherInfo.ModelsLower;

                    //Vikash - New Options added - May 4, 2015
                    //chkPhotos_Email.Checked = objOtherInfo.Photos_Email;
                    //chkPhotos_Case.Checked = objOtherInfo.Photos_Case;
                    //chkPhotos_Rx.Checked = objOtherInfo.Photos_Rx;
                    //chkDark.Checked = objOtherInfo.Dark;
                    //chkStainingPan.Checked = objOtherInfo.Staining_Pan;
                    //chkTobacco.Checked = objOtherInfo.Tobacco;
                    //chkFlorocis.Checked = objOtherInfo.Florocis;
                    //chkOtherOC.Checked = objOtherInfo.Occlusal_Others;
                    //txtOtherOC.Text = objOtherInfo.Occlusal_Remarks;
                    //chkCloseEmbrasure.Checked = objOtherInfo.CloseEmbrasures;
                    //chkDiastema.Checked = objOtherInfo.DiastemaCloseMesial;
                    //chkCloseDistal.Checked = objOtherInfo.CloseDistal;
                    //chkBullet.Checked = objOtherInfo.Bullet;
                    //chk180MetalCollar.Checked = objOtherInfo.MetalCollar180;
                    //chkPointMetalCollar.Checked = objOtherInfo.pointMetalColor;
                    //chkGumsMargin.Checked = objOtherInfo.GumsMargin;
                    //chkDeepMargin.Checked = objOtherInfo.DeepMargin;
                    //chkStudyModel.Checked = objOtherInfo.StudyModel;
                    //chkPD.Checked = objOtherInfo.PD;
                    //chkShoulderPorcelain.Checked = objOtherInfo.ShoulderPorcelain;
                    //chkPinkPorcelain.Checked = objOtherInfo.PinkPorcelain;
                    //chkBiteRase5MM.Checked = objOtherInfo.BiteRaise5mm;
                    //chkBiteRase6MM.Checked = objOtherInfo.BiteRaise6mm;
                    //chkBiteRase7MM.Checked = objOtherInfo.BiteRaise7mm;
                    //chkJig.Checked = objOtherInfo.Jig;
                    //chkBallTop.Checked = objOtherInfo.BallTop;
                    //chkImpressionPostScrew.Checked = objOtherInfo.ImpressionPostScrew;
                    //chkAnalog.Checked = objOtherInfo.Analog;
                    //chkGingivalMask.Checked = objOtherInfo.GingivalMask;
                    //chkAbutment.Checked = objOtherInfo.Abutment;
                    //chkCementRetained.Checked = objOtherInfo.CementRetained;
                    //chkScrewRetained.Checked = objOtherInfo.ScrewRetained;
                    //chkCRWithScrewAccessHole.Checked = objOtherInfo.CRWithScrewAccessHole;
                    //chkAbutmentFinishLine.Checked = objOtherInfo.AbutmentFinishLine;
                    //chkGingivalFinishLine.Checked = objOtherInfo.GingivalFinishLine;
                    //chkSupragingival.Checked = objOtherInfo.Supragingival;
                    //chkdot5mmSubgingival.Checked = objOtherInfo.Dot5mm_Subgingival;
                    //chkEquigingival.Checked = objOtherInfo.Equigingival;
                    //chk1mmSubgingival.Checked = objOtherInfo.OnemmSubgingival;

                    //chkTTFullArch.Checked = objOtherInfo.TTFullArch;
                    //chkTTHalfArch.Checked = objOtherInfo.TTHalfArch;
                    //   chkTripleTray.ForeColor = System.Drawing.Color.FromName(objOtherInfo.TripleTray_Color);
                    //cpTT.SelectedColor = System.Drawing.Color.FromName(objOtherInfo.TripleTray_Color);
                    //chkTripleTray_CheckedChanged(null, null);


                    //chkNoHighPoint.Checked = objOtherInfo.NoHighPoint;
                    //chkSmallScrew.Checked = objOtherInfo.SmallScrew;

                    //txtSmallScrew.Text = objOtherInfo.SmallScrew_Qty;
                    //txtAbutment.Text = objOtherInfo.Abutment_Qty;
                    //txtGingivalMask.Text = objOtherInfo.GingivalMask_Qty;
                    //txtAnalog.Text = objOtherInfo.Analog_Qty;
                    //txtImpPostScrew.Text = objOtherInfo.ImpPostScrew_Qty;
                    //txtBallTop.Text = objOtherInfo.BallTop_Qty;
                    //txtJig.Text = objOtherInfo.Jig_Qty;
                    txtFullArch.Text = objOtherInfo.FullArch_Qty;
                    //txtHalfArch.Text = objOtherInfo.HalfArch_Qty;
                    //txtTTFullArch.Text = objOtherInfo.TTFullArch_Qty;
                    //txtTTHalfArch.Text = objOtherInfo.TTHalfArch_Qty;
                    //txtArticulator.Text = objOtherInfo.Articulator_Qty;



                    //chkJig_CheckedChanged(null, null);
                    //chkBallTop_CheckedChanged(null, null);
                    //chkImpressionPostScrew_CheckedChanged(null, null);
                    //chkAnalog_CheckedChanged(null, null);
                    //chkGingivalMask_CheckedChanged(null, null);
                    //chkAbutment_CheckedChanged(null, null);
                    //chkSmallScrew_CheckedChanged(null, null);
                    chkFullArch_CheckedChanged(null, null);
                    //chkHalfArch_CheckedChanged(null, null);
                    //chkTTFullArch_CheckedChanged(null, null);
                    //chkTTHalfArch_CheckedChanged(null, null);
                    //chkArticulator_CheckedChanged(null, null);

                    //New Options Ends here

                    //if (rbOther.Checked)
                    //{
                    //    txtOther_1.Visible = true;
                    //}
                    //if (chkOthers.Checked)
                    //{
                    //    txtOther_2.Visible = true;
                    //}
                    //Vikash
                    //if (chkOtherOC.Checked)
                    //{
                    //    txtOtherOC.Visible = true;
                    //}


                    chkFinalImpU.Checked = objOtherInfo.FinalImpU;

                    txtFI_Upper_Fr.Text = objOtherInfo.FI_Upper_Fr.ToString();
                    txtFI_Upper_To.Text = objOtherInfo.FI_Upper_To.ToString();
                    txtFI_Lower_Fr.Text = objOtherInfo.FI_Lower_Fr.ToString();
                    txtFI_Lower_To.Text = objOtherInfo.FI_Lower_To.ToString();


                    chkFinalImpL.Checked = objOtherInfo.FinalImpL;
                    chkFrontOcclusionView.Checked = objOtherInfo.FrontOcclusionView;
                    chkRightOcclusionView.Checked = objOtherInfo.RightOcclusionView;
                    chkLeftOcclusionView.Checked = objOtherInfo.LeftOcclusionView;
                    chkUpperOcclusalView.Checked = objOtherInfo.UpperOcclusalView;
                    chkLowerOcclusalView.Checked = objOtherInfo.LowerOcclusalView;
                    chkFrontFaceNotSmiling.Checked = objOtherInfo.FrontFaceNotSmiling;
                    chkFrontFaceSmiling.Checked = objOtherInfo.FrontFaceSmiling;
                    chkProfileNotSmiling.Checked = objOtherInfo.ProfileNotSmiling;
                    chkProfileSmiling.Checked = objOtherInfo.ProfileSmiling;
                    chk34thFaceSmiling.Checked = objOtherInfo.threeFourthFaceSmiling;
                    chkOPG.Checked = objOtherInfo.OPG;
                    chkLatCeph.Checked = objOtherInfo.LatCeph;
                    chkCBCT.Checked = objOtherInfo.CBCT;
                    chkAnterior.Checked = objOtherInfo.Anterior;
                    chkFullArchother.Checked = objOtherInfo.FullArchOther;
                    rblistLocalOutstation.SelectedValue = objOtherInfo.LocalOutstation;
                    cmbCaseType.SelectedValue = objOtherInfo.CaseTypeID.ToString();
                    cmbDigitalDentist.SelectedValue = objOtherInfo.DigitalDentistID.ToString();

                    if (cmbCaseType.SelectedValue == Convert.ToInt16(BL_Common.Common.Enum_CaseType.Digital).ToString()) //Digital
                    {
                        cmbDigitalDentist.Enabled = true;
                    }
                    else
                    {
                        cmbDigitalDentist.SelectedValue = "0";
                        cmbDigitalDentist.Enabled = false;
                    }
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                    if (objOtherInfo.OutstationPatientDate != objLogin_Information.NullDate)
                    {
                        dtpOutstationPatient.SelectedDate = objOtherInfo.OutstationPatientDate;
                    }
                    txtTentativePlan.Text = objOtherInfo.TentativePlan;
                    rblistLocalOutstation_SelectedIndexChanged1(null, null);
                    bool isExist = false;
                    isExist = (chkModelsUL.Checked || chkModelsLower.Checked ||
                                                        //chkHalfArch.Checked ||
                                                        chkFullArch.Checked //|| 
                                                                            //chkTTHalfArch.Checked ||
                                                                            //chkTTFullArch.Checked
                                                       );

                    if (isExist)
                    {
                        ViewState["CheckValidation"] = true;
                    }
                    else
                    {
                        ViewState["CheckValidation"] = false;
                    }

                }
                else
                {
                    ClearOtherDetails();
                }
            }
        }

        private void Set_OtherDetail_Dataset_StepWise(List<BL_Common.PP_TJobEntry_OtherInfoDTO> ViewStateOtherInfo)
        {

            if (ViewStateOtherInfo != null)
            {
                BL_Common.PP_TJobEntry_OtherInfoDTO objOtherInfo = new BL_Common.PP_TJobEntry_OtherInfoDTO();
                objOtherInfo = ViewStateOtherInfo.Where(x => x.ProductID == x.ProductID).FirstOrDefault();
                if (objOtherInfo != null)
                {

                    //chkShoulder.Checked = objOtherInfo.Shoulder;
                    //chkDeepChamfer.Checked = objOtherInfo.DeepChamper;
                    //chkLightChamfer.Checked = objOtherInfo.LightChamfer;
                    //chkChamfer.Checked = objOtherInfo.Chamfer;
                    //chkSWBevel.Checked = objOtherInfo.ShoulderWithBevel;
                    //chkFeather.Checked = objOtherInfo.FeatherEdge;
                    //rdTrayIn.Checked = objOtherInfo.TrayIn;
                    //rbBisqueBake.Checked = objOtherInfo.BisqueBake;
                    //rbCopingTryIn.Checked = objOtherInfo.CopingTryIn;
                    //rbPMMATryIn.Checked = objOtherInfo.PMMATryIn;
                    //rbFinal.Checked = objOtherInfo.Final;
                    //rbOther.Checked = objOtherInfo.TrayIn_Other;
                    //txtOther_1.Text = objOtherInfo.TrayIn_Remarks;
                    chkImpressionUL.Checked = objOtherInfo.ImpressionUL;
                    chkfinalmodelupper.Checked = objOtherInfo.finalmodelupper;
                    chkfinalmodellower.Checked = objOtherInfo.finalmodellower;
                    txtOtherInstructions.Text = objOtherInfo.OtherInstructions;  //rupeshnew
                    //rbSettingTry.Checked = objOtherInfo.SettingTry;
                    //rbDesignCPD.Checked = objOtherInfo.DesignCPD;
                    //rbJIGGtry.Checked = objOtherInfo.JIGGtry;

                    chkFullArch.Checked = objOtherInfo.FullArch;
                    //chkHalfArch.Checked = objOtherInfo.HalfArch;

                    //chkArticulator.Checked = objOtherInfo.Articulator;
                    chkBite.Checked = objOtherInfo.Bite;
                    chkModelsUL.Checked = objOtherInfo.ModuleUL;
                    //chkPhotos.Checked = objOtherInfo.Photos;
                    //chkOthers.Checked = objOtherInfo.Enclosed_Other;
                    //txtOther_2.Text = objOtherInfo.Enclosed_Remarks;
                    //chkLight.Checked = objOtherInfo.Light;
                    //chkMedium.Checked = objOtherInfo.Medium;
                    //chkHeavy.Checked = objOtherInfo.Heavy;
                    //chkFollRelief.Checked = objOtherInfo.FollRelief;
                    //chkPositiveContact.Checked = objOtherInfo.PositiveContact;
                    //chkMetalOcculusal.Checked = objOtherInfo.MetalOcculusal;
                    //chkReductionCoping.Checked = objOtherInfo.ReductionCoping;
                    //chkAdjustOpposing.Checked = objOtherInfo.AdjustOpposite;
                    //chkBroad.Checked = objOtherInfo.Broad_CE;
                    //chkLight_CE.Checked = objOtherInfo.Light_CE;
                    //chkTight.Checked = objOtherInfo.Tight_CE;
                    //chkFacial.Checked = objOtherInfo.Facial180;
                    //chkAllAround.Checked = objOtherInfo.AllAround360;
                    //chkModifiedRidge.Checked = objOtherInfo.ModifiedRidge;
                    //chkFullRidge.Checked = objOtherInfo.FullRidge;
                    //chkSanitary.Checked = objOtherInfo.Sanitary;
                    //chkOvate.Checked = objOtherInfo.Ovate;
                    //chkNoMetalCollar.Checked = objOtherInfo.NoMetalCollar;
                    //chkMetalLingualCollar.Checked = objOtherInfo.MetalLingualCollar;
                    //chkMetalCollar.Checked = objOtherInfo.MetalCollar360;
                    //chkMetalocclusalLingual.Checked = objOtherInfo.MetalOccusal_Lingual;
                    //chkMetalIsland.Checked = objOtherInfo.MetalIsland;
                    //txtOtherInstructions.Text = objOtherInfo.OtherInstructions;
                    chkImpressionLower.Checked = objOtherInfo.ImpressionLower;
                    chkModelsLower.Checked = objOtherInfo.ModelsLower;

                    //Vikash - New Options added - May 4, 2015
                    //chkPhotos_Email.Checked = objOtherInfo.Photos_Email;
                    //chkPhotos_Case.Checked = objOtherInfo.Photos_Case;
                    //chkPhotos_Rx.Checked = objOtherInfo.Photos_Rx;
                    //chkDark.Checked = objOtherInfo.Dark;
                    //chkStainingPan.Checked = objOtherInfo.Staining_Pan;
                    //chkTobacco.Checked = objOtherInfo.Tobacco;
                    //chkFlorocis.Checked = objOtherInfo.Florocis;
                    //chkOtherOC.Checked = objOtherInfo.Occlusal_Others;
                    //txtOtherOC.Text = objOtherInfo.Occlusal_Remarks;
                    //chkCloseEmbrasure.Checked = objOtherInfo.CloseEmbrasures;
                    //chkDiastema.Checked = objOtherInfo.DiastemaCloseMesial;
                    //chkCloseDistal.Checked = objOtherInfo.CloseDistal;
                    //chkBullet.Checked = objOtherInfo.Bullet;
                    //chk180MetalCollar.Checked = objOtherInfo.MetalCollar180;
                    //chkPointMetalCollar.Checked = objOtherInfo.pointMetalColor;
                    //chkGumsMargin.Checked = objOtherInfo.GumsMargin;
                    //chkDeepMargin.Checked = objOtherInfo.DeepMargin;
                    //chkStudyModel.Checked = objOtherInfo.StudyModel;
                    //chkPD.Checked = objOtherInfo.PD;
                    //chkShoulderPorcelain.Checked = objOtherInfo.ShoulderPorcelain;
                    //chkPinkPorcelain.Checked = objOtherInfo.PinkPorcelain;
                    //chkBiteRase5MM.Checked = objOtherInfo.BiteRaise5mm;
                    //chkBiteRase6MM.Checked = objOtherInfo.BiteRaise6mm;
                    //chkBiteRase7MM.Checked = objOtherInfo.BiteRaise7mm;
                    //chkJig.Checked = objOtherInfo.Jig;
                    //chkBallTop.Checked = objOtherInfo.BallTop;
                    //chkImpressionPostScrew.Checked = objOtherInfo.ImpressionPostScrew;
                    //chkAnalog.Checked = objOtherInfo.Analog;
                    //chkGingivalMask.Checked = objOtherInfo.GingivalMask;
                    //chkAbutment.Checked = objOtherInfo.Abutment;
                    //chkCementRetained.Checked = objOtherInfo.CementRetained;
                    //chkScrewRetained.Checked = objOtherInfo.ScrewRetained;
                    //chkCRWithScrewAccessHole.Checked = objOtherInfo.CRWithScrewAccessHole;
                    //chkAbutmentFinishLine.Checked = objOtherInfo.AbutmentFinishLine;
                    //chkGingivalFinishLine.Checked = objOtherInfo.GingivalFinishLine;
                    //chkSupragingival.Checked = objOtherInfo.Supragingival;
                    //chkdot5mmSubgingival.Checked = objOtherInfo.Dot5mm_Subgingival;
                    //chkEquigingival.Checked = objOtherInfo.Equigingival;
                    //chk1mmSubgingival.Checked = objOtherInfo.OnemmSubgingival;

                    //chkTTFullArch.Checked = objOtherInfo.TTFullArch;
                    //chkTTHalfArch.Checked = objOtherInfo.TTHalfArch;
                    //   chkTripleTray.ForeColor = System.Drawing.Color.FromName(objOtherInfo.TripleTray_Color);
                    //cpTT.SelectedColor = System.Drawing.Color.FromName(objOtherInfo.TripleTray_Color);
                    //chkTripleTray_CheckedChanged(null, null);


                    //chkNoHighPoint.Checked = objOtherInfo.NoHighPoint;
                    //chkSmallScrew.Checked = objOtherInfo.SmallScrew;

                    //txtSmallScrew.Text = objOtherInfo.SmallScrew_Qty;
                    //txtAbutment.Text = objOtherInfo.Abutment_Qty;
                    //txtGingivalMask.Text = objOtherInfo.GingivalMask_Qty;
                    //txtAnalog.Text = objOtherInfo.Analog_Qty;
                    //txtImpPostScrew.Text = objOtherInfo.ImpPostScrew_Qty;
                    //txtBallTop.Text = objOtherInfo.BallTop_Qty;
                    //txtJig.Text = objOtherInfo.Jig_Qty;
                    txtFullArch.Text = objOtherInfo.FullArch_Qty;
                    //txtHalfArch.Text = objOtherInfo.HalfArch_Qty;
                    //txtTTFullArch.Text = objOtherInfo.TTFullArch_Qty;
                    //txtTTHalfArch.Text = objOtherInfo.TTHalfArch_Qty;
                    //txtArticulator.Text = objOtherInfo.Articulator_Qty;



                    //chkJig_CheckedChanged(null, null);
                    //chkBallTop_CheckedChanged(null, null);
                    //chkImpressionPostScrew_CheckedChanged(null, null);
                    //chkAnalog_CheckedChanged(null, null);
                    //chkGingivalMask_CheckedChanged(null, null);
                    //chkAbutment_CheckedChanged(null, null);
                    //chkSmallScrew_CheckedChanged(null, null);
                    chkFullArch_CheckedChanged(null, null);
                    //chkHalfArch_CheckedChanged(null, null);
                    //chkTTFullArch_CheckedChanged(null, null);
                    //chkTTHalfArch_CheckedChanged(null, null);
                    //chkArticulator_CheckedChanged(null, null);

                    //New Options Ends here

                    //if (rbOther.Checked)
                    //{
                    //    txtOther_1.Visible = true;
                    //}
                    //if (chkOthers.Checked)
                    //{
                    //    txtOther_2.Visible = true;
                    //}
                    //Vikash
                    //if (chkOtherOC.Checked)
                    //{
                    //    txtOtherOC.Visible = true;
                    //}


                    chkFinalImpU.Checked = objOtherInfo.FinalImpU;

                    txtFI_Upper_Fr.Text = objOtherInfo.FI_Upper_Fr.ToString();
                    txtFI_Upper_To.Text = objOtherInfo.FI_Upper_To.ToString();
                    txtFI_Lower_Fr.Text = objOtherInfo.FI_Lower_Fr.ToString();
                    txtFI_Lower_To.Text = objOtherInfo.FI_Lower_To.ToString();


                    chkFinalImpL.Checked = objOtherInfo.FinalImpL;
                    chkFrontOcclusionView.Checked = objOtherInfo.FrontOcclusionView;
                    chkRightOcclusionView.Checked = objOtherInfo.RightOcclusionView;
                    chkLeftOcclusionView.Checked = objOtherInfo.LeftOcclusionView;
                    chkUpperOcclusalView.Checked = objOtherInfo.UpperOcclusalView;
                    chkLowerOcclusalView.Checked = objOtherInfo.LowerOcclusalView;
                    chkFrontFaceNotSmiling.Checked = objOtherInfo.FrontFaceNotSmiling;
                    chkFrontFaceSmiling.Checked = objOtherInfo.FrontFaceSmiling;
                    chkProfileNotSmiling.Checked = objOtherInfo.ProfileNotSmiling;
                    chkProfileSmiling.Checked = objOtherInfo.ProfileSmiling;
                    chk34thFaceSmiling.Checked = objOtherInfo.threeFourthFaceSmiling;
                    chkOPG.Checked = objOtherInfo.OPG;
                    chkLatCeph.Checked = objOtherInfo.LatCeph;
                    chkCBCT.Checked = objOtherInfo.CBCT;
                    chkAnterior.Checked = objOtherInfo.Anterior;
                    chkFullArchother.Checked = objOtherInfo.FullArchOther;
                    rblistLocalOutstation.SelectedValue = objOtherInfo.LocalOutstation;
                    cmbCaseType.SelectedValue = objOtherInfo.CaseTypeID.ToString();
                    cmbDigitalDentist.SelectedValue = objOtherInfo.DigitalDentistID.ToString();

                    if (cmbCaseType.SelectedValue == Convert.ToInt16(BL_Common.Common.Enum_CaseType.Digital).ToString()) //Digital
                    {
                        cmbDigitalDentist.Enabled = true;
                    }
                    else
                    {
                        cmbDigitalDentist.SelectedValue = "0";
                        cmbDigitalDentist.Enabled = false;
                    }
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                    if (objOtherInfo.OutstationPatientDate != objLogin_Information.NullDate)
                    {
                        dtpOutstationPatient.SelectedDate = objOtherInfo.OutstationPatientDate;
                    }
                    txtTentativePlan.Text = objOtherInfo.TentativePlan;
                    rblistLocalOutstation_SelectedIndexChanged1(null, null);
                    bool isExist = false;
                    isExist = (chkModelsUL.Checked || chkModelsLower.Checked ||
                                                        //chkHalfArch.Checked ||
                                                        chkFullArch.Checked //|| 
                                                                            //chkTTHalfArch.Checked ||
                                                                            //chkTTFullArch.Checked
                                                       );

                    if (isExist)
                    {
                        ViewState["CheckValidation"] = true;
                    }
                    else
                    {
                        ViewState["CheckValidation"] = false;
                    }

                }
                else
                {
                    ClearOtherDetails();
                }
            }
        }
        //protected void chkArticulator_CheckedChanged(object sender, EventArgs e)
        //{
        //    if (chkArticulator.Checked)
        //    {
        //        txtArticulator.Visible = true;
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtArticulator);
        //    }
        //    else
        //    {
        //        txtArticulator.Visible = false;
        //        txtArticulator.Text = "";
        //    }
        //}

        protected void grdDetailInformation_PreRender(object source, EventArgs e)
        {

            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdDetailInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdDetailInformation, (ViewState["PP_TJobEntryDetail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntryDetail], pconst_grdDetailInformation_Edit, pconst_grdDetailInformation_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }

        //Grid New Code
        protected void grdDetailInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdDetailInformation.DataSource = (DataSet)ViewState["PP_TJobEntryDetail_DataSet"];
            }
        }

        //Grid New Code
        //$$$ Sets edit grid row controls style property as per requirement.

        protected void grdDetailInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdDetailInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdDetailInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdDetailInformation);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdDetailInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdDetailInformation_ProductID].Controls[0] as RadComboBox), (item[pconst_grdDetailInformation_Remark].Controls[0] as TextBox));

                //(item[pconst_grdDetailInformation_Price].Controls[0] as RadNumericTextBox).ReadOnly = true;
                if (objLogin_Information.ChangePrice == true)
                {
                    (item[pconst_grdDetailInformation_Price].Controls[0] as RadNumericTextBox).ReadOnly = false;
                }
                else
                {
                    (item[pconst_grdDetailInformation_Price].Controls[0] as RadNumericTextBox).ReadOnly = true;
                    (item[pconst_grdDetailInformation_Price].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;
                }

                (item[pconst_grdDetailInformation_ProductID].Controls[0] as RadComboBox).DropDownWidth = 230;
                (item[pconst_grdDetailInformation_JobDesignID].Controls[0] as RadComboBox).DropDownWidth = 100;

                if (Convert.ToInt32(cmbStep.SelectedValue == "" ? "0" : cmbStep.SelectedValue) == (int)BL_Common.Common.Enum_SA_CaseEntry_Stage.Fabrication)
                {
                    if (ViewState["VirtualSetup"] != null && (ViewState["VirtualSetup"] as DataSet).Tables[0].Rows.Count != 0)
                    {
                        if (Convert.ToInt32(cmbFabricationMode.SelectedValue == "" ? "0" : cmbFabricationMode.SelectedValue) == 1) //All at One Go
                        {
                            if ((item[pconst_grdDetailInformation_JobDesignID].Controls[0] as RadComboBox).SelectedValue == "")
                            {
                                (item[pconst_grdDetailInformation_JobDesignID].Controls[0] as RadComboBox).SelectedValue = (ViewState["VirtualSetup"] as DataSet).Tables[0].Rows[0]["JobDesignID"].ToString();
                                (item[pconst_grdDetailInformation_JobDesignID].Controls[0] as RadComboBox).Enabled = false;
                            }

                            if ((ViewState["VirtualSetup"] as DataSet).Tables[0].Rows[0]["JobDesignID"].ToString() == "5") //Upper
                            {
                                if (Convert.ToInt32((item[pconst_grdDetailInformation_ProductID].Controls[0] as RadComboBox).SelectedValue) == BL_Common.Common.Const_Active_Aligner_ID)
                                {
                                    if (((item[pconst_grdDetailInformation_UpperAligner].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (item[pconst_grdDetailInformation_UpperAligner].Controls[0] as RadNumericTextBox).Text) == "0")
                                    {
                                        (item[pconst_grdDetailInformation_UpperAligner].Controls[0] as RadNumericTextBox).Text = (ViewState["VirtualSetup"] as DataSet).Tables[0].Rows[0]["UpperAligner"].ToString();
                                    }
                                }
                                (item[pconst_grdDetailInformation_UpperAligner].Controls[0] as RadNumericTextBox).Enabled = false;
                                //(item[pconst_grdDetailInformation_UpperAligner].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;

                                (item[pconst_grdDetailInformation_LowerAligner].Controls[0] as RadNumericTextBox).Enabled = false;
                                //(item[pconst_grdDetailInformation_LowerAligner].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;
                            }
                            else if ((ViewState["VirtualSetup"] as DataSet).Tables[0].Rows[0]["JobDesignID"].ToString() == "6") //Lower
                            {
                                (item[pconst_grdDetailInformation_UpperAligner].Controls[0] as RadNumericTextBox).Enabled = false;
                                //(item[pconst_grdDetailInformation_UpperAligner].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;
                                if (Convert.ToInt32((item[pconst_grdDetailInformation_ProductID].Controls[0] as RadComboBox).SelectedValue) == BL_Common.Common.Const_Active_Aligner_ID)
                                {
                                    if (((item[pconst_grdDetailInformation_LowerAligner].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (item[pconst_grdDetailInformation_LowerAligner].Controls[0] as RadNumericTextBox).Text) == "0")
                                    {
                                        (item[pconst_grdDetailInformation_LowerAligner].Controls[0] as RadNumericTextBox).Text = (ViewState["VirtualSetup"] as DataSet).Tables[0].Rows[0]["LowerAligner"].ToString();
                                    }
                                }
                                //(item[pconst_grdDetailInformation_LowerAligner].Controls[0] as RadNumericTextBox).Enabled = false;
                                //(item[pconst_grdDetailInformation_LowerAligner].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;
                            }
                            else
                            {
                                if (Convert.ToInt32((item[pconst_grdDetailInformation_ProductID].Controls[0] as RadComboBox).SelectedValue) == BL_Common.Common.Const_Active_Aligner_ID)
                                {
                                    if (((item[pconst_grdDetailInformation_UpperAligner].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (item[pconst_grdDetailInformation_UpperAligner].Controls[0] as RadNumericTextBox).Text) == "0")
                                    {
                                        (item[pconst_grdDetailInformation_UpperAligner].Controls[0] as RadNumericTextBox).Text = (ViewState["VirtualSetup"] as DataSet).Tables[0].Rows[0]["UpperAligner"].ToString();
                                    }
                                }
                                //(item[pconst_grdDetailInformation_UpperAligner].Controls[0] as RadNumericTextBox).Enabled = false;
                                //(item[pconst_grdDetailInformation_UpperAligner].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;
                                if (Convert.ToInt32((item[pconst_grdDetailInformation_ProductID].Controls[0] as RadComboBox).SelectedValue) == BL_Common.Common.Const_Active_Aligner_ID)
                                {
                                    if (((item[pconst_grdDetailInformation_LowerAligner].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (item[pconst_grdDetailInformation_LowerAligner].Controls[0] as RadNumericTextBox).Text) == "0")
                                    {
                                        (item[pconst_grdDetailInformation_LowerAligner].Controls[0] as RadNumericTextBox).Text = (ViewState["VirtualSetup"] as DataSet).Tables[0].Rows[0]["LowerAligner"].ToString();
                                    }
                                }
                                (item[pconst_grdDetailInformation_LowerAligner].Controls[0] as RadNumericTextBox).Enabled = false;
                                //(item[pconst_grdDetailInformation_LowerAligner].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;
                            }
                        }
                        else if (Convert.ToInt32(cmbFabricationMode.SelectedValue == "" ? "0" : cmbFabricationMode.SelectedValue) == 2) //Phase Delivery 
                        {
                            (item[pconst_grdDetailInformation_JobDesignID].Controls[0] as RadComboBox).SelectedValue = (ViewState["VirtualSetup"] as DataSet).Tables[0].Rows[0]["JobDesignID"].ToString();
                            (item[pconst_grdDetailInformation_JobDesignID].Controls[0] as RadComboBox).Enabled = false;

                            if ((ViewState["VirtualSetup"] as DataSet).Tables[0].Rows[0]["JobDesignID"].ToString() == "5") //Upper
                            {
                                if (((item[pconst_grdDetailInformation_UpperAligner].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (item[pconst_grdDetailInformation_UpperAligner].Controls[0] as RadNumericTextBox).Text) == "0")
                                {
                                    (item[pconst_grdDetailInformation_UpperAligner].Controls[0] as RadNumericTextBox).Text = "0";
                                }
                                else
                                {
                                    (item[pconst_grdDetailInformation_UpperAligner].Controls[0] as RadNumericTextBox).Enabled = true;
                                }

                                (item[pconst_grdDetailInformation_LowerAligner].Controls[0] as RadNumericTextBox).Enabled = false;
                                //(item[pconst_grdDetailInformation_LowerAligner].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;
                            }
                            else if ((ViewState["VirtualSetup"] as DataSet).Tables[0].Rows[0]["JobDesignID"].ToString() == "6") //Lower
                            {
                                (item[pconst_grdDetailInformation_UpperAligner].Controls[0] as RadNumericTextBox).Enabled = false;
                                //(item[pconst_grdDetailInformation_UpperAligner].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;

                                if (((item[pconst_grdDetailInformation_LowerAligner].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (item[pconst_grdDetailInformation_LowerAligner].Controls[0] as RadNumericTextBox).Text) == "0")
                                {
                                    (item[pconst_grdDetailInformation_LowerAligner].Controls[0] as RadNumericTextBox).Text = "0";
                                }
                                else
                                {
                                    (item[pconst_grdDetailInformation_LowerAligner].Controls[0] as RadNumericTextBox).Enabled = true;
                                }
                            }
                            else
                            {
                                if (Convert.ToInt32((item[pconst_grdDetailInformation_ProductID].Controls[0] as RadComboBox).SelectedValue) == BL_Common.Common.Const_Active_Aligner_ID)
                                {
                                    if (((item[pconst_grdDetailInformation_UpperAligner].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (item[pconst_grdDetailInformation_UpperAligner].Controls[0] as RadNumericTextBox).Text) == "0")
                                    {
                                        (item[pconst_grdDetailInformation_UpperAligner].Controls[0] as RadNumericTextBox).Text = (ViewState["VirtualSetup"] as DataSet).Tables[0].Rows[0]["UpperAligner"].ToString();
                                    }


                                    if (((item[pconst_grdDetailInformation_LowerAligner].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (item[pconst_grdDetailInformation_LowerAligner].Controls[0] as RadNumericTextBox).Text) == "0")
                                    {
                                        (item[pconst_grdDetailInformation_LowerAligner].Controls[0] as RadNumericTextBox).Text = (ViewState["VirtualSetup"] as DataSet).Tables[0].Rows[0]["LowerAligner"].ToString();
                                    }

                                    if (((item[pconst_grdDetailInformation_UpperAligner].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (item[pconst_grdDetailInformation_UpperAligner].Controls[0] as RadNumericTextBox).Text) != "0")
                                    {
                                        (item[pconst_grdDetailInformation_UpperAligner].Controls[0] as RadNumericTextBox).Enabled = true;
                                    }

                                    if (((item[pconst_grdDetailInformation_LowerAligner].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (item[pconst_grdDetailInformation_LowerAligner].Controls[0] as RadNumericTextBox).Text) != "0")
                                    {
                                        (item[pconst_grdDetailInformation_LowerAligner].Controls[0] as RadNumericTextBox).Enabled = true;
                                    }
                                }
                            }

                        }
                        else if (Convert.ToInt32(cmbFabricationMode.SelectedValue == "" ? "0" : cmbFabricationMode.SelectedValue) == 3 || Convert.ToInt32(cmbFabricationMode.SelectedValue == "" ? "0" : cmbFabricationMode.SelectedValue) == 4) //Manual //Retainer
                        {
                            (item[pconst_grdDetailInformation_JobDesignID].Controls[0] as RadComboBox).Enabled = true;
                        }
                    }
                }
                if (((item[pconst_grdDetailInformation_JobEntryDetailID].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (item[pconst_grdDetailInformation_JobEntryDetailID].Controls[0] as RadNumericTextBox).Text) == "0")
                {
                    (item[pconst_grdDetailInformation_JobDesignID].Controls[0] as RadComboBox).Enabled = true;
                    (item[pconst_grdDetailInformation_ProductID].Controls[0] as RadComboBox).Enabled = true;

                    (item[pconst_grdDetailInformation_Remark].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdDetailInformation_Remark].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                }
                //else if (((item[pconst_grdDetailInformation_Price].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (item[pconst_grdDetailInformation_Price].Controls[0] as RadNumericTextBox).Text) != "0")
                //{
                //    (item[pconst_grdDetailInformation_Price].Controls[0] as RadNumericTextBox).ReadOnly = false;
                //    (item[pconst_grdDetailInformation_JobDesignID].Controls[0] as RadComboBox).Enabled = false;
                //    (item[pconst_grdDetailInformation_ProductID].Controls[0] as RadComboBox).Enabled = false;

                //    (item[pconst_grdDetailInformation_Remark].Controls[0] as TextBox).ReadOnly = true;
                //    (item[pconst_grdDetailInformation_Remark].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //}
                //else
                //{
                //    (item[pconst_grdDetailInformation_Price].Controls[0] as RadNumericTextBox).ReadOnly = true;
                //    (item[pconst_grdDetailInformation_JobDesignID].Controls[0] as RadComboBox).Enabled = false;
                //    (item[pconst_grdDetailInformation_ProductID].Controls[0] as RadComboBox).Enabled = false;

                //    (item[pconst_grdDetailInformation_Remark].Controls[0] as TextBox).ReadOnly = true;
                //    (item[pconst_grdDetailInformation_Remark].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //}

                (item[pconst_grdDetailInformation_NoOfUnit].Controls[0] as RadNumericTextBox).ReadOnly = true;
                (item[pconst_grdDetailInformation_NoOfUnit].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;
            }
            if (e.Item is GridCommandItem)
            {
                hdfItemCommandLabelName.Value = pconst_grdDetailInformation_ProductID + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            }

        }



        protected void grdDetailInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    GridEditableItem item = (GridEditableItem)e.Item;
                    Session["grdDetailInformation_Row"] = e;

                    ((e.Item as GridEditableItem)[pconst_grdDetailInformation_ProductID].Controls[0] as RadComboBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdDetailInformation_ProductID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbProduct_SelectedIndexChanged);

                    ((e.Item as GridEditableItem)[pconst_grdDetailInformation_JobDesignID].Controls[0] as RadComboBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdDetailInformation_JobDesignID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbJobDesign_SelectedIndexChanged);

                    ((e.Item as GridEditableItem)[pconst_grdDetailInformation_UpperAligner].Controls[0] as RadNumericTextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdDetailInformation_UpperAligner].Controls[0] as RadNumericTextBox).TextChanged += new EventHandler(txtUpperAligner_TextChanged);

                    ((e.Item as GridEditableItem)[pconst_grdDetailInformation_LowerAligner].Controls[0] as RadNumericTextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdDetailInformation_LowerAligner].Controls[0] as RadNumericTextBox).TextChanged += new EventHandler(txtLowerAligner_TextChanged);
                }
            }
            catch (Exception ex)
            {

                ajxmngr.Alert(ex.Message);
            }
        }


        protected void grdDetailInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
            //if ((e.CommandName == RadGrid.EditCommandName))
            //{
            //    if ((bool)ViewState["ScreenInEditMode"] == true)
            //    {
            //        ajxmngr.Alert("Edit not Allowed.");
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDetailInformation);
            //        e.Canceled = true;
            //        return;
            //    }
            //}

            hdfSearchComponent.Value = "";

            if (hdfPatientEntryID.Value == "")
            {
                ajxmngr.Alert("Please Provide Patient ID.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatientEntryCode);
                e.Canceled = true;
                return;
            }


            if (Convert.ToInt32(cmbStep.SelectedValue == "" ? "0" : cmbStep.SelectedValue) == 0)
            {
                ajxmngr.Alert("Please Select Stage.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStep);
                e.Canceled = true;
                return;
            }


            if (Convert.ToInt32(cmbStep.SelectedValue == "" ? "0" : cmbStep.SelectedValue) == (int)BL_Common.Common.Enum_SA_CaseEntry_Stage.Fabrication
                && Convert.ToInt32(cmbFabricationMode.SelectedValue == "" ? "0" : cmbFabricationMode.SelectedValue) == 0)
            {
                ajxmngr.Alert("Please Select Fabrication Mode.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbFabricationMode);
                e.Canceled = true;
                return;
            }


            if (Convert.ToInt32(cmbStep.SelectedValue == "" ? "0" : cmbStep.SelectedValue) == (int)BL_Common.Common.Enum_SA_CaseEntry_Stage.Fabrication
                   && Convert.ToInt32(cmbFabricationMode.SelectedValue == "" ? "0" : cmbFabricationMode.SelectedValue) != 0 &&
                   Convert.ToInt32(cmbFabricationMode.SelectedValue == "" ? "0" : cmbFabricationMode.SelectedValue) != 3 &&
                   Convert.ToInt32(cmbFabricationMode.SelectedValue == "" ? "0" : cmbFabricationMode.SelectedValue) != 4
                   && Convert.ToInt32(cmbVirtualStep.SelectedValue == "" ? "0" : cmbVirtualStep.SelectedValue) == 0)
            {
                ajxmngr.Alert("Please Select Virtual Setup Impression No..");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbVirtualStep);
                e.Canceled = true;
                return;
            }

            //$$$ If New row or exiting row information confirmed by user
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e);
                ViewState["Enable_Edit_Delete_Column"] = true;
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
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
                    if ((grdDetailInformation.EditItems.Count != 0) || (grdDetailInformation.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                }
            }

        }


        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            try
            {

                if (varColumnUniqueName == pconst_grdDetailInformation_ProductID)
                {
                    ajxmngr.Alert("Please Select Product ..!");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDetailInformation, varItemIndex, pconst_grdDetailInformation_ProductID, false);
                }
                if (varColumnUniqueName == pconst_grdDetailInformation_JobDesignID)
                {
                    ajxmngr.Alert("Please Select Job Design ..!");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDetailInformation, varItemIndex, pconst_grdDetailInformation_JobDesignID, false);
                }

                if (varColumnUniqueName == pconst_grdDetailInformation_UpperAligner)
                {
                    ajxmngr.Alert("Please Provide Upper Aligner ..!");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDetailInformation, varItemIndex, pconst_grdDetailInformation_UpperAligner, false);
                }

                if (varColumnUniqueName == pconst_grdDetailInformation_LowerAligner)
                {
                    ajxmngr.Alert("Please Provide Lower Aligner ..!");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDetailInformation, varItemIndex, pconst_grdDetailInformation_LowerAligner, false);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }




        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varJobEntryID, int varReferenceID, bool varFromClearScreen, bool varOldJobEntry)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (varFromClearScreen == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdDetailInformation);
                    ViewState["PP_TJobEntryDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
                    ViewState["PP_TJobEntryProductDetail_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TJobEntry_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, 0, varReferenceID, varJobEntryID, varOldJobEntry);

                    ViewState["PP_TJobEntryDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
                    ViewState["PP_TJobEntryProductDetail_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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
            //objWS_ProductionPlanning.Dispose();
            return returnVal;

        }

        #endregion


        private void Search_OtherDetail_Information_DP(int varCustomerID, int varBranchID, int varDoctorID)
        {
            try
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                List<BL_Common.PP_TJobEntry_Preference1> ViewStateOtherInfo1 = new List<BL_Common.PP_TJobEntry_Preference1>();
                BL_Common.PP_TJobEntry_Preference1 ViewStateOtherInfo = new BL_Common.PP_TJobEntry_Preference1();
                ViewStateOtherInfo1 = objWS_ProductionPlanning.Common_EntryPref_Search(varCustomerID, varBranchID, varDoctorID);
                if (ViewStateOtherInfo1.Count > 0)
                {
                    ViewStateOtherInfo = ViewStateOtherInfo1[0];
                    if (ViewStateOtherInfo != null)
                    {

                        //chkShoulder.Checked = ViewStateOtherInfo.Shoulder;
                        //chkDeepChamfer.Checked = ViewStateOtherInfo.DeepChamper;
                        //chkLightChamfer.Checked = ViewStateOtherInfo.LightChamfer;
                        //chkChamfer.Checked = ViewStateOtherInfo.Chamfer;
                        //chkSWBevel.Checked = ViewStateOtherInfo.ShoulderWithBevel;
                        //chkFeather.Checked = ViewStateOtherInfo.FeatherEdge;
                        //rdTrayIn.Checked = ViewStateOtherInfo.TrayIn;
                        //rbBisqueBake.Checked = ViewStateOtherInfo.BisqueBake;
                        //rbCopingTryIn.Checked = ViewStateOtherInfo.CopingTryIn;
                        //rbPMMATryIn.Checked = ViewStateOtherInfo.PMMATryIn;
                        //rbFinal.Checked = ViewStateOtherInfo.Final;
                        //rbOther.Checked = ViewStateOtherInfo.TrayIn_Other;
                        //txtOther_1.Text = ViewStateOtherInfo.TrayIn_Remarks;
                        chkImpressionUL.Checked = ViewStateOtherInfo.ImpressionUL;

                        //rbSettingTry.Checked = ViewStateOtherInfo.SettingTry;
                        //rbDesignCPD.Checked = ViewStateOtherInfo.DesignCPD;
                        //rbJIGGtry.Checked = ViewStateOtherInfo.JIGGtry;

                        chkFullArch.Checked = ViewStateOtherInfo.FullArch;
                        //chkHalfArch.Checked = ViewStateOtherInfo.HalfArch;
                        //chkArticulator.Checked = ViewStateOtherInfo.Articulator;



                        chkBite.Checked = ViewStateOtherInfo.Bite;
                        chkModelsUL.Checked = ViewStateOtherInfo.ModuleUL;
                        //chkPhotos.Checked = ViewStateOtherInfo.Photos;
                        //chkOthers.Checked = ViewStateOtherInfo.Enclosed_Other;
                        //txtOther_2.Text = ViewStateOtherInfo.Enclosed_Remarks;
                        //chkLight.Checked = ViewStateOtherInfo.Light;
                        //chkMedium.Checked = ViewStateOtherInfo.Medium;
                        //chkHeavy.Checked = ViewStateOtherInfo.Heavy;
                        //chkFollRelief.Checked = ViewStateOtherInfo.FollRelief;
                        //chkPositiveContact.Checked = ViewStateOtherInfo.PositiveContact;
                        //chkMetalOcculusal.Checked = ViewStateOtherInfo.MetalOcculusal;
                        //chkReductionCoping.Checked = ViewStateOtherInfo.ReductionCoping;
                        //chkAdjustOpposing.Checked = ViewStateOtherInfo.AdjustOpposite;
                        //chkBroad.Checked = ViewStateOtherInfo.Broad_CE;
                        //chkLight_CE.Checked = ViewStateOtherInfo.Light_CE;
                        //chkTight.Checked = ViewStateOtherInfo.Tight_CE;
                        //chkFacial.Checked = ViewStateOtherInfo.Facial180;
                        //chkAllAround.Checked = ViewStateOtherInfo.AllAround360;
                        //chkModifiedRidge.Checked = ViewStateOtherInfo.ModifiedRidge;
                        //chkFullRidge.Checked = ViewStateOtherInfo.FullRidge;
                        //chkSanitary.Checked = ViewStateOtherInfo.Sanitary;
                        //chkOvate.Checked = ViewStateOtherInfo.Ovate;
                        //chkNoMetalCollar.Checked = ViewStateOtherInfo.NoMetalCollar;
                        //chkMetalLingualCollar.Checked = ViewStateOtherInfo.MetalLingualCollar;
                        //chkMetalCollar.Checked = ViewStateOtherInfo.MetalCollar360;
                        //chkMetalocclusalLingual.Checked = ViewStateOtherInfo.MetalOccusal_Lingual;
                        //chkMetalIsland.Checked = ViewStateOtherInfo.MetalIsland;
                        txtOtherInstructions.Text = ViewStateOtherInfo.OtherInstructions;
                        chkImpressionLower.Checked = ViewStateOtherInfo.ImpressionLower;
                        chkModelsLower.Checked = ViewStateOtherInfo.ModelsLower;

                        //Vikash - New Options added - May 4, 2015
                        //chkPhotos_Email.Checked = ViewStateOtherInfo.Photos_Email;
                        //chkPhotos_Case.Checked = ViewStateOtherInfo.Photos_Case;
                        //chkPhotos_Rx.Checked = ViewStateOtherInfo.Photos_Rx;
                        //chkDark.Checked = ViewStateOtherInfo.Dark;
                        //chkStainingPan.Checked = ViewStateOtherInfo.Staining_Pan;
                        //chkTobacco.Checked = ViewStateOtherInfo.Tobacco;
                        //chkFlorocis.Checked = ViewStateOtherInfo.Florocis;
                        //chkOtherOC.Checked = ViewStateOtherInfo.Occlusal_Others;
                        //txtOtherOC.Text = ViewStateOtherInfo.Occlusal_Remarks;
                        //chkCloseEmbrasure.Checked = ViewStateOtherInfo.CloseEmbrasures;
                        //chkDiastema.Checked = ViewStateOtherInfo.DiastemaCloseMesial;
                        //chkCloseDistal.Checked = ViewStateOtherInfo.CloseDistal;
                        //chkBullet.Checked = ViewStateOtherInfo.Bullet;
                        //chk180MetalCollar.Checked = ViewStateOtherInfo.MetalCollar180;
                        //chkPointMetalCollar.Checked = ViewStateOtherInfo.pointMetalColor;
                        //chkGumsMargin.Checked = ViewStateOtherInfo.GumsMargin;
                        //chkDeepMargin.Checked = ViewStateOtherInfo.DeepMargin;
                        //chkStudyModel.Checked = ViewStateOtherInfo.StudyModel;
                        //chkPD.Checked = ViewStateOtherInfo.PD;
                        //chkShoulderPorcelain.Checked = ViewStateOtherInfo.ShoulderPorcelain;
                        //chkPinkPorcelain.Checked = ViewStateOtherInfo.PinkPorcelain;
                        //chkBiteRase5MM.Checked = ViewStateOtherInfo.BiteRaise5mm;
                        //chkBiteRase6MM.Checked = ViewStateOtherInfo.BiteRaise6mm;
                        //chkBiteRase7MM.Checked = ViewStateOtherInfo.BiteRaise7mm;
                        //chkJig.Checked = ViewStateOtherInfo.Jig;
                        //chkBallTop.Checked = ViewStateOtherInfo.BallTop;
                        //chkImpressionPostScrew.Checked = ViewStateOtherInfo.ImpressionPostScrew;
                        //chkAnalog.Checked = ViewStateOtherInfo.Analog;
                        //chkGingivalMask.Checked = ViewStateOtherInfo.GingivalMask;
                        //chkAbutment.Checked = ViewStateOtherInfo.Abutment;
                        //chkCementRetained.Checked = ViewStateOtherInfo.CementRetained;
                        //chkScrewRetained.Checked = ViewStateOtherInfo.ScrewRetained;
                        //chkCRWithScrewAccessHole.Checked = ViewStateOtherInfo.CRWithScrewAccessHole;
                        //chkAbutmentFinishLine.Checked = ViewStateOtherInfo.AbutmentFinishLine;
                        //chkGingivalFinishLine.Checked = ViewStateOtherInfo.GingivalFinishLine;
                        //chkSupragingival.Checked = ViewStateOtherInfo.Supragingival;
                        //chkdot5mmSubgingival.Checked = ViewStateOtherInfo.Dot5mm_Subgingival;
                        //chkEquigingival.Checked = ViewStateOtherInfo.Equigingival;
                        //chk1mmSubgingival.Checked = ViewStateOtherInfo.OnemmSubgingival;

                        //chkTripleTray.Checked = ViewStateOtherInfo.TripleTray;
                        //   chkTripleTray.ForeColor = System.Drawing.Color.FromName(ViewStateOtherInfo.TripleTray_Color);
                        //cpTT.SelectedColor = System.Drawing.Color.FromName(ViewStateOtherInfo.TripleTray_Color);
                        //chkTripleTray_CheckedChanged(null, null);


                        //chkNoHighPoint.Checked = ViewStateOtherInfo.NoHighPoint;
                        //chkSmallScrew.Checked = ViewStateOtherInfo.SmallScrew;
                        //chkTTFullArch.Checked = ViewStateOtherInfo.TTFullArch;
                        //chkTTHalfArch.Checked = ViewStateOtherInfo.TTHalfArch;

                        //txtSmallScrew.Text = ViewStateOtherInfo.SmallScrew_Qty;
                        //txtAbutment.Text = ViewStateOtherInfo.Abutment_Qty;
                        //txtGingivalMask.Text = ViewStateOtherInfo.GingivalMask_Qty;
                        //txtAnalog.Text = ViewStateOtherInfo.Analog_Qty;
                        //txtImpPostScrew.Text = ViewStateOtherInfo.ImpPostScrew_Qty;
                        //txtBallTop.Text = ViewStateOtherInfo.BallTop_Qty;
                        //txtJig.Text = ViewStateOtherInfo.Jig_Qty;
                        txtFullArch.Text = ViewStateOtherInfo.FullArch_Qty;
                        //txtHalfArch.Text = ViewStateOtherInfo.HalfArch_Qty;
                        //txtTTFullArch.Text = ViewStateOtherInfo.TTFullArch_Qty;
                        //txtTTHalfArch.Text = ViewStateOtherInfo.TTHalfArch_Qty;
                        //txtArticulator.Text = ViewStateOtherInfo.Articulator_Qty;



                        //chkJig_CheckedChanged(null, null);
                        //chkBallTop_CheckedChanged(null, null);
                        //chkImpressionPostScrew_CheckedChanged(null, null);
                        //chkAnalog_CheckedChanged(null, null);
                        //chkGingivalMask_CheckedChanged(null, null);
                        //chkAbutment_CheckedChanged(null, null);
                        //chkSmallScrew_CheckedChanged(null, null);
                        chkFullArch_CheckedChanged(null, null);
                        //chkHalfArch_CheckedChanged(null, null);
                        //chkTTFullArch_CheckedChanged(null, null);
                        //chkTTHalfArch_CheckedChanged(null, null);
                        //chkArticulator_CheckedChanged(null, null);
                        //New Options Ends here

                        //if (rbOther.Checked)
                        //{
                        //    txtOther_1.Visible = true;
                        //}
                        //if (chkOthers.Checked)
                        //{
                        //    txtOther_2.Visible = true;
                        //}
                        //Vikash
                        //if (chkOtherOC.Checked)
                        //{
                        //    txtOtherOC.Visible = true;
                        //}

                        chkFinalImpU.Checked = ViewStateOtherInfo.FinalImpU;

                        txtFI_Upper_Fr.Text = ViewStateOtherInfo.FI_Upper_Fr.ToString();
                        txtFI_Upper_To.Text = ViewStateOtherInfo.FI_Upper_To.ToString();
                        txtFI_Lower_Fr.Text = ViewStateOtherInfo.FI_Lower_Fr.ToString();
                        txtFI_Lower_To.Text = ViewStateOtherInfo.FI_Lower_To.ToString();

                        chkFinalImpL.Checked = ViewStateOtherInfo.FinalImpL;
                        chkFrontOcclusionView.Checked = ViewStateOtherInfo.FrontOcclusionView;
                        chkRightOcclusionView.Checked = ViewStateOtherInfo.RightOcclusionView;
                        chkLeftOcclusionView.Checked = ViewStateOtherInfo.LeftOcclusionView;
                        chkUpperOcclusalView.Checked = ViewStateOtherInfo.UpperOcclusalView;
                        chkLowerOcclusalView.Checked = ViewStateOtherInfo.LowerOcclusalView;
                        chkFrontFaceNotSmiling.Checked = ViewStateOtherInfo.FrontFaceNotSmiling;
                        chkFrontFaceSmiling.Checked = ViewStateOtherInfo.FrontFaceSmiling;
                        chkProfileNotSmiling.Checked = ViewStateOtherInfo.ProfileNotSmiling;
                        chkProfileSmiling.Checked = ViewStateOtherInfo.ProfileSmiling;
                        chk34thFaceSmiling.Checked = ViewStateOtherInfo.threeFourthFaceSmiling;
                        chkOPG.Checked = ViewStateOtherInfo.OPG;
                        chkLatCeph.Checked = ViewStateOtherInfo.LatCeph;
                        chkCBCT.Checked = ViewStateOtherInfo.CBCT;

                        chkAnterior.Checked = ViewStateOtherInfo.Anterior;
                        chkFullArchother.Checked = ViewStateOtherInfo.FullArchOther;
                        rblistLocalOutstation.SelectedValue = ViewStateOtherInfo.LocalOutstation;
                        chkfinalmodelupper.Checked = ViewStateOtherInfo.finalmodelupper;
                        chkfinalmodellower.Checked = ViewStateOtherInfo.finalmodellower;



                        BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                        objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                        if (ViewStateOtherInfo.OutstationPatientDate != objLogin_Information.NullDate && ViewStateOtherInfo.OutstationPatientDate != Convert.ToDateTime("01-01-0001 12:00:00 AM"))
                        {
                            dtpOutstationPatient.SelectedDate = ViewStateOtherInfo.OutstationPatientDate;
                        }

                        txtTentativePlan.Text = ViewStateOtherInfo.TentativePlan;
                        rblistLocalOutstation_SelectedIndexChanged1(null, null);
                    }
                    else
                    {
                        ClearOtherDetails();
                    }
                }
                objWS_ProductionPlanning.Dispose();

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }

        }

        private void Search_OtherDetail_Information(int varJobentryID, int varReferenceID, string varJobEntryNo)
        {
            try
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                ViewStateOtherInfo = objWS_ProductionPlanning.Search_Other_Information(varJobentryID, varReferenceID, varJobEntryNo);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
            objWS_ProductionPlanning.Dispose();

        }


        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(int varJobEntryID, int varReferenceID, bool varFromClearScreen, bool varOldJobEntry)
        {
            try
            {
                if (Search_Detail_Information(varJobEntryID, varReferenceID, varFromClearScreen, varOldJobEntry) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdDetailInformation.DataSource = (ViewState["PP_TJobEntryDetail_DataSet"] as DataSet).Copy();
                    grdDetailInformation.VirtualItemCount = (ViewState["PP_TJobEntryDetail_DataSet"] as DataSet).Tables[0].Rows.Count;
                    grdDetailInformation.CurrentPageIndex = 0;
                    grdDetailInformation.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }

        #endregion           


        protected void txtTransactionnumber_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataRow My_DataRow;
            if (txtTransactionnumber.Text != "")
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch, txtTransactionnumber.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtTransactionnumber.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, txtTransactionnumber.Text.Trim(), "", 0, 0, 0, 0);

                ViewState["ImageButtonClicked"] = false;
                if (My_DataRow["Transactionnumber"].ToString() != "")
                {
                    txtTransactionnumber.Text = My_DataRow["Transactionnumber"].ToString();
                    ViewState["Search_From_TextChange"] = true;
                    btnSearch_Click(sender, e);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpTransactiondate);
                }
            }
            else
            {
                ajxmngr.Alert("Please Provide Impression No.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionnumber);
            }

        }

        protected void imgbtnOrganizationUnitCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode__TextChanged(sender, e);
        }

        protected void imgbtnImpressionCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtTransactionnumber_TextChanged(sender, e);
        }



        protected void chkBadImpression_CheckChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            if (chkBadImpression.Checked == true)
            {
                //txtBadReasonCode.ReadOnly = false;
                cmbBadReasonCode.Enabled = true;
                lblBadImpression.Font.Bold = true;
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbBadReasonCode, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MReason, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry), objLogin_Information.LoginLanguageID, objLogin_Information.LoginLanguageID, "", 3, 0);
            }
            else
            {
                //txtBadReasonCode.ReadOnly = true;
                cmbBadReasonCode.SelectedValue = "0";
                cmbBadReasonCode.Enabled = false;

                //txtBadReasonDescription.Text = "";
                //hdfBadReason.Value = "";
                lblBadImpression.Font.Bold = false;
            }
        }


        protected void EnableControlsOnJobType(short varJobType)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            if (varJobType == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Redo))
            {

                txtReferenceImpressionNo.ReadOnly = false;
                imgbtnReferenceImpressionNo.Enabled = true;
                lblReferenceImpressionNo.Font.Bold = true;
                chkDesignWiseStage.Enabled = false;
                //btnGetDetail.Enabled = true;
                //cmbLabRedo.Enabled = true;
                chkLabRedo.Enabled = true;
                //cmbDoctorRedo.Enabled = true;
                chkDoctorRedo.Enabled = true;
                cmbRedoAttempt.Enabled = true;
                cmbCorrectionJob.SelectedValue = "0";
                cmbCorrectionJob.Enabled = false;

                cmbCorrectionAttempt.SelectedValue = "0";
                cmbCorrectionAttempt.Enabled = false;

                //END 
            }
            else if (varJobType == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Correction))
            {

                cmbRedoAttempt.Enabled = false;
                cmbRedoAttempt.SelectedValue = "0";
                txtReferenceImpressionNo.ReadOnly = false;
                imgbtnReferenceImpressionNo.Enabled = true;
                lblReferenceImpressionNo.Font.Bold = true;

                cmbLabRedo.SelectedValue = "0";
                cmbLabRedo.Enabled = false;
                chkDoctorRedo.Enabled = false;
                cmbDoctorRedo.SelectedValue = "0";
                cmbDoctorRedo.Enabled = false;
                chkLabRedo.Enabled = false;

                cmbCorrectionJob.Enabled = true;
                cmbCorrectionAttempt.Enabled = true;

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCorrectionJob, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MReason, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry), objLogin_Information.LoginLanguageID, objLogin_Information.LoginLanguageID, "", 2, 0);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCorrectionJob);
            }
            else
            {

                cmbRedoAttempt.Enabled = false;
                cmbRedoAttempt.SelectedValue = "0";
                txtReferenceImpressionNo.ReadOnly = true;
                imgbtnReferenceImpressionNo.Enabled = false;
                lblReferenceImpressionNo.Font.Bold = false;
                txtPatient.Enabled = true;
                chkDesignWiseStage.Enabled = true;
                chkFullAndFinal.Enabled = true;
                cmbLabRedo.Enabled = false;
                chkLabRedo.Enabled = false;
                cmbDoctorRedo.Enabled = false;
                chkDoctorRedo.Enabled = false;

                chkLabRedo.Checked = false;
                cmbLabRedo.SelectedValue = "0";
                chkDoctorRedo.Checked = false;
                cmbLabRedo.SelectedValue = "0";
                cmbDoctorRedo.SelectedValue = "0";
                cmbCorrectionJob.SelectedValue = "0";
                cmbCorrectionJob.Enabled = false;

                cmbCorrectionAttempt.SelectedValue = "0";
                cmbCorrectionAttempt.Enabled = false;
            }
        }

        protected void SearchReferenceInfo()
        {
            //DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            rblistGender.ClearSelection();
            string varCaseNotavailable = "";
            DataSet ds = new DataSet();
            ds = new BL_Common.Form_Common_Method().PP_Reference_Search_RegardlessOU(
                 objLogin_Information.LoginOrganizationUnitID == 0 ? Convert.ToInt32(hdfOrganizationUnitID.Value) : objLogin_Information.LoginOrganizationUnitID,
                 txtReferenceImpressionNo.Text.Trim(), out varCaseNotavailable);

            if (varCaseNotavailable == "" || varCaseNotavailable == null)
            {
                hdfCustomerID.Value = ds.Tables[0].Rows[0]["CustomerID"].ToString();
                hdfPreferenceFeedBackID.Value = ds.Tables[0].Rows[0]["PreferenceFeedBackID"].ToString();
                hdfBranchID.Value = ds.Tables[0].Rows[0]["BranchID"].ToString();
                hdfIsGroupCustomer.Value = ds.Tables[0].Rows[0]["IsGroupCustomer"].ToString();

                hdfReferenceCustomerID.Value = ds.Tables[0].Rows[0]["ReferenceCustomerID"].ToString();
                hdfDoctorID.Value = ds.Tables[0].Rows[0]["DoctorID"].ToString();
                txtPatient.Text = ds.Tables[0].Rows[0]["Patient"].ToString();
                cmbCaseType.SelectedValue = ds.Tables[0].Rows[0]["CaseTypeID"].ToString();

                cmbStep.SelectedValue = ds.Tables[0].Rows[0]["StepID"].ToString();
                cmbFabricationMode.SelectedValue = ds.Tables[0].Rows[0]["FabricationModeID"].ToString();
                hdfPatientEntryID.Value = ds.Tables[0].Rows[0]["PatientEntryID"].ToString();
                hdfPatientReferenceID.Value = ds.Tables[0].Rows[0]["PatientReferenceID"].ToString();
                txtPatientEntryCode.Text = ds.Tables[0].Rows[0]["PatientEntryNo"].ToString();
                txtAge.Text = ds.Tables[0].Rows[0]["Age"].ToString();
                rblistGender.SelectedValue = ds.Tables[0].Rows[0]["Gender"].ToString();


                if (Convert.ToInt32(cmbStep.SelectedValue == "" ? "0" : cmbStep.SelectedValue) == (int)BL_Common.Common.Enum_SA_CaseEntry_Stage.Fabrication)
                {
                    cmbVirtualStep.Enabled = true;
                    lblVirtualStep.Font.Bold = true;
                }
                else
                {
                    cmbVirtualStep.Enabled = false;
                    lblVirtualStep.Font.Bold = false;
                }

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbVirtualStep, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SA_VirtualStep, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt32(hdfPatientEntryID.Value == "" ? "0" : hdfPatientEntryID.Value),
                        Convert.ToInt32(hdfPatientReferenceID.Value == "" ? "0" : hdfPatientReferenceID.Value), Convert.ToInt32(cmbStep.SelectedValue == "" ? "0" : cmbStep.SelectedValue));

                cmbVirtualStep.SelectedValue = ds.Tables[0].Rows[0]["VirtualStepID"].ToString();

                cmbCaseType.Enabled = false;

                if (cmbCaseType.SelectedValue == Convert.ToInt16(BL_Common.Common.Enum_CaseType.Digital).ToString()) //Digital
                {
                    cmbDigitalDentist.Enabled = true;
                }
                else
                {
                    cmbDigitalDentist.SelectedValue = "0";
                    cmbDigitalDentist.Enabled = false;
                }

                cmbStep.Enabled = false;
                cmbFabricationMode.Enabled = false;
                txtPatientEntryCode.Enabled = false;
                imgPatientEntry.Enabled = false;

            }
        }



        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MAlloy))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdDetailInformation_Row"];

                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MShade))
                {

                }
            }
        }








        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>


        //protected void rbOther_CheckChanged(object sender, EventArgs e)
        //{
        //    if (rbOther.Checked)
        //    {
        //        txtOther_1.Visible = true;
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOther_1);
        //    }
        //    else
        //    {
        //        txtOther_1.Text = "";
        //        txtOther_1.Visible = false;
        //    }

        //}
        //protected void chkOthers_CheckChanged(object sender, EventArgs e)
        //{
        //    if (chkOthers.Checked)
        //    {
        //        //  txtOther_2.Enabled = true;
        //        txtOther_2.Visible = true;
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOther_2);
        //    }
        //    else
        //    {
        //        txtOther_2.Text = "";
        //        //   txtOther_2.Enabled = false;
        //        txtOther_2.Visible = false;
        //    }
        //}

        //protected void chkOtherOC_CheckChanged(object sender, EventArgs e)
        //{
        //    if (chkOtherOC.Checked)
        //    {
        //        txtOtherOC.Visible = true;
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOtherOC);
        //    }
        //    else
        //    {
        //        txtOtherOC.Text = "";
        //        txtOtherOC.Visible = false;
        //    }

        //}

        private void ClearOtherDetails()
        {
            foreach (Control ctrl in ((pgvInvoiceInformation.Controls[1] as Panel).Controls))
            {
                if (ctrl is CheckBox)
                {
                    (ctrl as CheckBox).Checked = false;
                }
            }
            //txtOther_1.Text = "";
            //txtOther_2.Text = "";
            //txtOtherOC.Text = "";
            txtOtherInstructions.Text = "";
            //txtOther_1.Visible = false;
            //txtOther_2.Visible = false;
            //txtOtherOC.Visible = false;
            //cpTT.Visible = false;
            //txtSmallScrew.Visible = false;
            //txtAbutment.Visible = false;
            //txtGingivalMask.Visible = false;
            //txtAnalog.Visible = false;
            //txtImpPostScrew.Visible = false;
            //txtBallTop.Visible = false;
            //txtJig.Visible = false;
            rblistLocalOutstation.ClearSelection();
            rblistLocalOutstation_SelectedIndexChanged1(null, null);
            dtpOutstationPatient.SelectedDate = null;
            txtTentativePlan.Text = "";
            txtFullArch.Visible = false;
            //txtHalfArch.Visible = false;
            txtFullArch.Text = "";
            //txtHalfArch.Text = "";
            //txtTTFullArch.Visible = false;
            //txtTTHalfArch.Visible = false;
            //txtTTFullArch.Text = "";
            //txtTTHalfArch.Text = "";
            //txtArticulator.Visible = false;
            //txtArticulator.Text = "";
            //cmbAttention.SelectedValue = "";

        }

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            if (Convert.ToString(ViewState["ThirdPartyLab"]) == "0")
            {
                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                ReportDocument myReportDocument = new ReportDocument();


                myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_JobEntry.rpt"));

                if (objWS_ProductionPlanning.Print_Other_Information(this, myReportDocument,
               txtTransactionnumber.Text.Trim()
               // , pconst_JobEntry_Source, Convert.ToInt32(cmbStep.SelectedValue == "" ? "0" : cmbStep.SelectedValue)
               ) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    return;
                }
            }
            else
            {
                Print_Third_Party_Lab_Report();
            }
            //objWS_ProductionPlanning.Dispose();
        }
        protected void btnPrint1_Click(object sender, EventArgs e)
        {
            WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

            ReportDocument myReportDocument = new ReportDocument();


            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_JobEntry.rpt"));

            if (objWS_ProductionPlanning.Print_Other_Information_RPT(this, myReportDocument,
           txtTransactionnumber.Text.Trim()) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                return;
            }

            objWS_ProductionPlanning.Dispose();
        }
        protected void btnOpen_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            string varSource = pconst_JobEntry_Source;
            int varStepID = Convert.ToInt32(cmbStep.SelectedValue == "" ? "0" : cmbStep.SelectedValue);
            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_JobCardPrint( '" + ViewState["JobEntryID"] + "','" + ViewState["ReferenceID"] + "','" + txtTransactionnumber.Text + "','" + varSource + "','" + varStepID + "')", true);

        }
        //protected void chkTripleTray_CheckedChanged(object sender, EventArgs e)
        //{
        //    if (chkTripleTray.Checked)
        //    {
        //        //  cpTT.Visible = true;
        //    }
        //    else
        //    {
        //        cpTT.Visible = false;
        //    }
        //}

        //protected void chkJig_CheckedChanged(object sender, EventArgs e)
        //{
        //    if (chkJig.Checked)
        //    {
        //        txtJig.Visible = true;
        //    }
        //    else
        //    {
        //        txtJig.Visible = false;
        //        txtJig.Text = "";
        //    }
        //}

        //protected void chkBallTop_CheckedChanged(object sender, EventArgs e)
        //{
        //    if (chkBallTop.Checked)
        //    {
        //        txtBallTop.Visible = true;
        //    }
        //    else
        //    {
        //        txtBallTop.Visible = false;
        //        txtBallTop.Text = "";
        //    }
        //}

        //protected void chkImpressionPostScrew_CheckedChanged(object sender, EventArgs e)
        //{
        //    if (chkImpressionPostScrew.Checked)
        //    {
        //        txtImpPostScrew.Visible = true;
        //    }
        //    else
        //    {
        //        txtImpPostScrew.Visible = false;
        //        txtImpPostScrew.Text = "";
        //    }

        //}

        //protected void chkAnalog_CheckedChanged(object sender, EventArgs e)
        //{
        //    if (chkAnalog.Checked)
        //    {
        //        txtAnalog.Visible = true;
        //    }
        //    else
        //    {
        //        txtAnalog.Visible = false;
        //        txtAnalog.Text = "";
        //    }

        //}

        //protected void chkGingivalMask_CheckedChanged(object sender, EventArgs e)
        //{
        //    if (chkGingivalMask.Checked)
        //    {
        //        txtGingivalMask.Visible = true;
        //    }
        //    else
        //    {
        //        txtGingivalMask.Visible = false;
        //        txtGingivalMask.Text = "";
        //    }

        //}

        //protected void chkAbutment_CheckedChanged(object sender, EventArgs e)
        //{
        //    if (chkAbutment.Checked)
        //    {
        //        txtAbutment.Visible = true;
        //    }
        //    else
        //    {
        //        txtAbutment.Visible = false;
        //        txtAbutment.Text = "";
        //    }
        //}

        //protected void chkSmallScrew_CheckedChanged(object sender, EventArgs e)
        //{
        //    if (chkSmallScrew.Checked)
        //    {
        //        txtSmallScrew.Visible = true;
        //    }
        //    else
        //    {
        //        txtSmallScrew.Visible = false;
        //        txtSmallScrew.Text = "";
        //    }

        //}

        protected void chkFullArch_CheckedChanged(object sender, EventArgs e)
        {
            if (chkFullArch.Checked)
            {
                txtFullArch.Visible = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtFullArch);
            }
            else
            {
                txtFullArch.Visible = false;
                txtFullArch.Text = "";
            }

        }

        //protected void chkHalfArch_CheckedChanged(object sender, EventArgs e)
        //{
        //    if (chkHalfArch.Checked)
        //    {
        //        txtHalfArch.Visible = true;
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtHalfArch);
        //    }
        //    else
        //    {
        //        txtHalfArch.Visible = false;
        //        txtHalfArch.Text = "";
        //    }

        //}


        //protected void chkTTFullArch_CheckedChanged(object sender, EventArgs e)
        //{
        //    if (chkTTFullArch.Checked)
        //    {
        //        txtTTFullArch.Visible = true;
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTTFullArch);
        //    }
        //    else
        //    {
        //        txtTTFullArch.Visible = false;
        //        txtTTFullArch.Text = "";
        //    }

        //}

        //protected void chkTTHalfArch_CheckedChanged(object sender, EventArgs e)
        //{
        //    if (chkTTHalfArch.Checked)
        //    {
        //        txtTTHalfArch.Visible = true;
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTTHalfArch);
        //    }
        //    else
        //    {
        //        txtTTHalfArch.Visible = false;
        //        txtTTHalfArch.Text = "";
        //    }

        //}


        private void Print_Third_Party_Lab_Report()
        {
            WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();


            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_PP_JobEntry_ThirdPartyLab.rpt"));

            if (objWS_ProductionPlanning.Print_ThirdPartyLab_Information(this, myReportDocument,
           txtTransactionnumber.Text.Trim(), objLogin_Information.LoginUserID, objLogin_Information.LoginOrganizationUnitID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                return;
            }
        }

        // Job Correction Related Code      


        //protected void rbFinal_CheckedChanged(object sender, EventArgs e)
        //{
        //    rbOther_CheckChanged(null, null);
        //}


        protected void chkLabRedo_CheckChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            if (chkLabRedo.Checked == true)
            {
                //cmbBadReasonCode.Text = "";
                //txtLabRedoDescription.Text = "";
                cmbLabRedo.Enabled = true;
                //cmbBadReasonCode.SelectedValue= "0";
                //imgbtnLabRedoReason.Enabled = true;
                //txtLabRedo.ReadOnly = false;
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbLabRedo, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MReason, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry), objLogin_Information.LoginLanguageID, objLogin_Information.LoginLanguageID, "", 4, 0);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbLabRedo);
            }
            else
            {
                //txtLabRedo.Text = "";
                //txtLabRedoDescription.Text = "";
                cmbLabRedo.SelectedValue = "0";
                cmbLabRedo.Enabled = false;
                //imgbtnLabRedoReason.Enabled = false;
                //txtLabRedo.ReadOnly = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkDoctorRedo);
            }
        }
        protected void chkDoctorRedo_CheckChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            if (chkDoctorRedo.Checked == true)
            {
                //txtDoctorRedo.Text = "";
                //txtDoctorRedoDescription.Text = "";
                cmbDoctorRedo.Enabled = true;
                //imgbtnDoctorRedoReason.Enabled = true;
                //txtDoctorRedo.ReadOnly = false;
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDoctorRedo, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MReason, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry), objLogin_Information.LoginLanguageID, objLogin_Information.LoginLanguageID, "", 5, 0);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDoctorRedo);
            }
            else
            {
                //txtDoctorRedo.Text = "";
                //txtDoctorRedoDescription.Text = "";
                cmbDoctorRedo.SelectedValue = "0";
                cmbDoctorRedo.Enabled = false;
                //imgbtnDoctorRedoReason.Enabled = false;
                //txtDoctorRedo.ReadOnly = true;
                // BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductCode);
            }
        }


        private void Set_Cookies()
        {
            try
            {
                #region Job Entry Location

                HttpCookie JobEntryLOCID = new HttpCookie(pconst_JobEntryLOCID);
                JobEntryLOCID[pconst_JobEntryLOCID] = Convert.ToString(cmbJobEntryLocation.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbJobEntryLocation.SelectedValue);
                JobEntryLOCID.Expires = DateTime.MaxValue;
                Response.Cookies.Add(JobEntryLOCID);

                HttpCookie JobEntryCode = new HttpCookie(pconst_JobEntryLOCCode);
                JobEntryCode[pconst_JobEntryLOCCode] = cmbJobEntryLocation.SelectedItem.Text;
                JobEntryCode.Expires = DateTime.MaxValue;
                Response.Cookies.Add(JobEntryCode);

                HttpCookie JobEntryLOC = new HttpCookie(pconst_JobEntryLOC);
                JobEntryLOC[pconst_JobEntryLOC] = cmbJobEntryLocation.SelectedItem.Text;
                JobEntryLOC.Expires = DateTime.MaxValue;
                Response.Cookies.Add(JobEntryLOC);

                #endregion
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        private void Get_Cookies()
        {
            try
            {
                HttpCookie LocationID = Request.Cookies[pconst_JobEntryLOCID];
                cmbJobEntryLocation.SelectedValue = (LocationID == null ? "" : LocationID[pconst_JobEntryLOCID].ToString());
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void btnsetLocation_Click(object sender, EventArgs e)
        {
            Set_Cookies();
        }

        protected void cmbCaseType_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (grdDetailInformation.Items.Count != 0 || Convert.ToInt32(hdfProductID.Value == "" ? "0" : hdfProductID.Value) != 0)
            {
                ViewState["CaseType"] = e.OldValue; //= cmbCaseType.SelectedValue;                
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_RefDocCode"] = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDetailInformation);
                return;
            }
            if (cmbCaseType.SelectedValue == Convert.ToInt16(BL_Common.Common.Enum_CaseType.Digital).ToString()) //Digital
            {
                cmbDigitalDentist.Enabled = true;
            }
            else
            {
                cmbDigitalDentist.SelectedValue = "0";
                cmbDigitalDentist.Enabled = false;
            }
        }

        protected void dsProduct_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsProduct, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.SA_MDesignProduct, 0, 0);
        }

        protected void dsJobDesign_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsJobDesign, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.SA_MDesignProduct, 0, 1);
        }

        protected void imgPatientEntry_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPatientEntryCode_TextChanged(sender, e);
        }

        protected void txtPatientEntryCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr,
                (short)BL_Common.Common.Enum_SoftwareComponent.Aligners, (short)BL_Common.Common.Enum_SoftwareSubComponent.SA_TPatientEntry, txtPatientEntryCode.Text.Trim(),
                false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPatientEntryCode.ID, out My_DataRow, 0, objLogin_Information.LoginReferenceID, txtPatientEntryCode.Text.Trim(),
                objLogin_Information.NullDate, 1, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value));

            rblistGender.ClearSelection();

            hdfPatientEntryID.Value = My_DataRow["ID"].ToString();
            hdfPatientReferenceID.Value = My_DataRow["ReferenceID"].ToString();
            txtPatientEntryCode.Text = My_DataRow["TransactionNumber"].ToString();
            txtPatient.Text = My_DataRow["Patient"].ToString();
            hdfCustomerID.Value = My_DataRow["CustomerID"].ToString();
            hdfReferenceCustomerID.Value = My_DataRow["CustomerID"].ToString();

            hdfDoctorID.Value = My_DataRow["DoctorID"].ToString();
            hdfBranchID.Value = My_DataRow["BranchID"].ToString();
            if (Convert.ToInt32(hdfReferenceCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceCustomerID.Value) > 0)
            {
                string varErrorMsg = "";
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                varErrorMsg = objWS_ProductionPlanning.Check_SD_MCustomer_Credit_Block_New(Convert.ToInt32(hdfReferenceCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceCustomerID.Value), objLogin_Information.LoginCompanyID, 0);
                if (varErrorMsg != "")
                {
                    hdfPatientEntryID.Value = "";
                    hdfPatientReferenceID.Value = "";
                    txtPatientEntryCode.Text = "";
                    txtPatient.Text = "";
                    hdfCustomerID.Value = "";
                    hdfReferenceCustomerID.Value = "";
                    hdfDoctorID.Value = "";
                    hdfBranchID.Value = "";
                    ajxmngr.Alert(varErrorMsg);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatientEntryCode);
                    return;
                    
                }
            }
            if (My_DataRow["Gender"].ToString() != "" && My_DataRow["Gender"].ToString() != " ")
            {
                rblistGender.SelectedValue = My_DataRow["Gender"].ToString();
            }

            txtAge.Text = My_DataRow["Age"].ToString();
            hdfReferenceCustomerID.Value = hdfCustomerID.Value;

            ViewState["ImageButtonClicked"] = false;


            if (My_DataRow["TransactionNumber"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnCustomerDetail);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatientEntryCode);
            }
        }

        protected void cmbProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;
            DataSet My_DataSet = new DataSet();

            if (Convert.ToInt32(hdfCustomerID.Value == "" ? "0" : hdfCustomerID.Value) == 0)
            {
                (sender as RadComboBox).SelectedValue = "0";
                ajxmngr.Alert("Please Provide Patient ID.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatientEntryCode);
                return;
            }

            string varSelectedTeethSequenceID = ",1", varSelectedTeeth = ",1";

            int ProductID = Convert.ToInt32((sender as RadComboBox).SelectedValue == "" ? "0" : (sender as RadComboBox).SelectedValue);
            string Product = (sender as RadComboBox).Text;
            int JobDesignID = Convert.ToInt32((varGridEditableItem[pconst_grdDetailInformation_JobDesignID].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (varGridEditableItem[pconst_grdDetailInformation_JobDesignID].Controls[0] as RadComboBox).SelectedValue);


            hdfProductID.Value = ProductID.ToString();
            hdfJobDesign.Value = JobDesignID.ToString();


            string varMessage = "";
            new BL_Common.Form_Common_Method().Validate_Customerwise_Product(Product.Trim(), Convert.ToInt32(hdfCustomerID.Value == "" ? "0" : hdfCustomerID.Value), Convert.ToDateTime(dtpTransactiondate.SelectedDate), out varMessage, 1);
            if (varMessage != "")
            {
                (sender as RadComboBox).SelectedValue = "0";
                ajxmngr.Alert(varMessage);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as RadComboBox));
                return;
            }

            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            hdfDefultProcessPlanID.Value = objWS_ProductionPlanning.PP_TJobEntry_Default_Process_Plan_OU(ProductID, Convert.ToInt32(hdfOrganizationUnitID.Value), Convert.ToInt32(cmbCaseType.SelectedValue == "" ? "0" : cmbCaseType.SelectedValue)).ToString();

            if (Convert.ToInt32(hdfDefultProcessPlanID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDefultProcessPlanID.Value) != 0)
            {
                hdfAlloyID.Value = "0";
                hdfAlloyCode.Value = "";
                hdfAlloy.Value = "";
                hdfUserCanChangeAlloy.Value = "";
                hdfSharedRequiredID.Value = "";

                if (Product != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdDetailInformation_JobDesignID].Controls[0] as RadComboBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as RadComboBox));
                }
            }
            else
            {
                hdfProductID.Value = "";
                ajxmngr.Alert("Please provide product having process mapped with organization unit");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as RadComboBox));
            }

            if (ProductID != 0)
            {
                Update_Detail_Dataset(varSelectedTeethSequenceID.Substring(1), varSelectedTeeth.Substring(1), 1, ProductID, JobDesignID, varGridEditableItem, Convert.ToInt32(hdfDefultProcessPlanID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDefultProcessPlanID.Value));
            }
        }

        public void AddNewrowinDatasetForTooth(int ProductID, int JobDesignID, int index, bool varDelete, int varJobEntryDetailID)
        {
            if (varJobEntryDetailID == 0)
            {
                DataSet SQL_MyDataSet_TeethDetail_Information = new DataSet();
                if (index == 0)
                {
                    (ViewState["PP_TJobEntry_TeethDetail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                    (ViewState["PP_TJobEntry_TeethDetail_DataSet"] as DataSet).AcceptChanges();
                }
                SQL_MyDataSet_TeethDetail_Information = (ViewState["PP_TJobEntry_TeethDetail_DataSet"] as DataSet);
                DataRow dr_TeethDetailNewRow = SQL_MyDataSet_TeethDetail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].NewRow();

                dr_TeethDetailNewRow[pconst_ToothDetailID] = 0;
                dr_TeethDetailNewRow[pconst_ReferenceID] = 0;
                dr_TeethDetailNewRow[pconst_JobEntryDetailID] = 0;

                dr_TeethDetailNewRow["ModuleID"] = 0;

                dr_TeethDetailNewRow[pconst_ToothNumberSequenceID] = 1;
                dr_TeethDetailNewRow[pconst_JobDesignID] = JobDesignID;
                dr_TeethDetailNewRow[pconst_JobDesignCode] = "";
                dr_TeethDetailNewRow[pconst_JobDesign] = "";

                dr_TeethDetailNewRow[pconst_ShadeID] = 0.ToString();
                dr_TeethDetailNewRow[pconst_ShadeID_Old] = 0.ToString();

                dr_TeethDetailNewRow[pconst_ShadeCode] = "";
                dr_TeethDetailNewRow[pconst_Shade] = "";
                dr_TeethDetailNewRow["ToothPreferenceDetailID"] = 0;


                dr_TeethDetailNewRow[pconst_JobPreferenceID] = 0;
                dr_TeethDetailNewRow[pconst_JobPreferenceCode] = "";
                dr_TeethDetailNewRow[pconst_JobPreference] = "";
                dr_TeethDetailNewRow[pconst_HasMultipalShade] = false;

                dr_TeethDetailNewRow[pconst_HasMultipalShade] = false;

                dr_TeethDetailNewRow[pconst_Edit] = false;
                dr_TeethDetailNewRow[pconst_Delete] = varDelete;
                dr_TeethDetailNewRow["ProductID"] = ProductID;


                dr_TeethDetailNewRow["FeedBackDetailID"] = 0;
                dr_TeethDetailNewRow["QuestionChoicesID"] = 0;
                dr_TeethDetailNewRow["DescriptiveAnswer"] = "";

                SQL_MyDataSet_TeethDetail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows.Add(dr_TeethDetailNewRow);

                ViewState["PP_TJobEntry_TeethDetail_DataSet"] = SQL_MyDataSet_TeethDetail_Information;
            }
        }

        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {


            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_TJobEntryDetail_DataSet"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;
                    GridEditableItem item = (GridEditableItem)e.Item;
                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        if (e.Item.OwnerGridID == grdDetailInformation.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].NewRow();
                        }
                    }
                    else
                    {
                        if (e.Item.OwnerGridID == grdDetailInformation.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[e.Item.ItemIndex];
                        }
                    }

                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (Convert.ToInt32(cmbStep.SelectedValue == "" ? "0" : cmbStep.SelectedValue) == (int)BL_Common.Common.Enum_SA_CaseEntry_Stage.Fabrication
                            && Convert.ToInt16((item[pconst_grdDetailInformation_JobDesignID].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (item[pconst_grdDetailInformation_JobDesignID].Controls[0] as RadComboBox).SelectedValue) == 5 //Upper 
                            && Convert.ToInt16((item[pconst_grdDetailInformation_UpperAligner].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (item[pconst_grdDetailInformation_UpperAligner].Controls[0] as RadNumericTextBox).Text) == 0
                            && Convert.ToInt32((item[pconst_grdDetailInformation_ProductID].Controls[0] as RadComboBox).SelectedValue) == BL_Common.Common.Const_Active_Aligner_ID)
                        {
                            varCompulsary_Column_UniqueName = pconst_grdDetailInformation_UpperAligner;
                            Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdDetailInformation_UpperAligner].Controls[0] as RadNumericTextBox));
                            e.Canceled = true;
                        }
                        else if (Convert.ToInt32(cmbStep.SelectedValue == "" ? "0" : cmbStep.SelectedValue) == (int)BL_Common.Common.Enum_SA_CaseEntry_Stage.Fabrication
                            && Convert.ToInt16((item[pconst_grdDetailInformation_JobDesignID].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (item[pconst_grdDetailInformation_JobDesignID].Controls[0] as RadComboBox).SelectedValue) == 6 //Lower
                            && Convert.ToInt16((item[pconst_grdDetailInformation_LowerAligner].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (item[pconst_grdDetailInformation_LowerAligner].Controls[0] as RadNumericTextBox).Text) == 0
                            && Convert.ToInt32((item[pconst_grdDetailInformation_ProductID].Controls[0] as RadComboBox).SelectedValue) == BL_Common.Common.Const_Active_Aligner_ID)
                        {
                            varCompulsary_Column_UniqueName = pconst_grdDetailInformation_LowerAligner;
                            Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdDetailInformation_LowerAligner].Controls[0] as RadNumericTextBox));
                            e.Canceled = true;
                        }
                        else if (Convert.ToInt32(cmbStep.SelectedValue == "" ? "0" : cmbStep.SelectedValue) == (int)BL_Common.Common.Enum_SA_CaseEntry_Stage.Fabrication
                            && Convert.ToInt16((item[pconst_grdDetailInformation_JobDesignID].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (item[pconst_grdDetailInformation_JobDesignID].Controls[0] as RadComboBox).SelectedValue) == 7
                            && Convert.ToInt32((item[pconst_grdDetailInformation_ProductID].Controls[0] as RadComboBox).SelectedValue) == BL_Common.Common.Const_Active_Aligner_ID) // Upper & Lower
                        {
                            if (Convert.ToInt16((item[pconst_grdDetailInformation_UpperAligner].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (item[pconst_grdDetailInformation_UpperAligner].Controls[0] as RadNumericTextBox).Text) == 0)
                            {
                                varCompulsary_Column_UniqueName = pconst_grdDetailInformation_UpperAligner;
                                Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdDetailInformation_UpperAligner].Controls[0] as RadNumericTextBox));
                                e.Canceled = true;
                            }
                            else if (Convert.ToInt16((item[pconst_grdDetailInformation_LowerAligner].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (item[pconst_grdDetailInformation_LowerAligner].Controls[0] as RadNumericTextBox).Text) == 0
                                && Convert.ToInt32((item[pconst_grdDetailInformation_ProductID].Controls[0] as RadComboBox).SelectedValue) == BL_Common.Common.Const_Active_Aligner_ID)
                            {
                                varCompulsary_Column_UniqueName = pconst_grdDetailInformation_LowerAligner;
                                Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdDetailInformation_LowerAligner].Controls[0] as RadNumericTextBox));
                                e.Canceled = true;
                            }
                        }

                        if (e.Canceled == false) ///New added @@@@@@@@
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                if (e.Item.OwnerGridID == grdDetailInformation.ID)
                                {
                                    DataSet_Row[pconst_grdDetailInformation_Delete] = false;
                                    DataSet_Row[pconst_grdDetailInformation_JobEntryDetailID] = 0;
                                    DataSet_Row[pconst_grdDetailInformation_JobEntryID] = Convert.ToInt32(ViewState["JobEntryID"]);
                                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows.Add(DataSet_Row);
                                }
                                ViewState["PP_TJobEntryDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
                                grdDetailInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows.Count;
                            }
                            else
                            {
                                if (e.Item.OwnerGridID == grdDetailInformation.ID)
                                {
                                    DataSet_Row[pconst_grdDetailInformation_Edit] = true;
                                }
                                ViewState["PP_TJobEntryDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdDetailInformation.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_TJobEntryDetail_DataSet"];
                    if (e.Item.OwnerGridID == grdDetailInformation.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[e.Item.ItemIndex][pconst_grdDetailInformation_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[e.Item.ItemIndex][pconst_grdDetailInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[e.Item.ItemIndex][pconst_grdDetailInformation_Delete].ToString()));
                    }
                    ViewState["PP_TJobEntryDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
                }

            }
            catch (Exception ex)
            {
                e.Canceled = true;
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }


        }

        protected void btnCustomerDetail_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            int PatientEntryID = Convert.ToInt32(hdfPatientEntryID.Value == "" ? "0" : hdfPatientEntryID.Value);
            int PatientReferenceID = Convert.ToInt32(hdfPatientReferenceID.Value == "" ? "0" : hdfPatientReferenceID.Value);
            if (PatientEntryID == 0)
            {
                ajxmngr.Alert("Please Provide Patient ID.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatientEntryCode);
                return;
            }
            Sql_MyDataSet = objWS_ProductionPlanning.get_CustomerDetail(PatientEntryID, PatientReferenceID);
            if (Sql_MyDataSet != null && Sql_MyDataSet.Tables[0].Rows.Count != 0)
            {
                txtCustomerCode.Text = Sql_MyDataSet.Tables[0].Rows[0]["CustomerCode"].ToString();
                txtCustomer.Text = Sql_MyDataSet.Tables[0].Rows[0]["Customer"].ToString();

                txtBranchCode.Text = Sql_MyDataSet.Tables[0].Rows[0]["BranchCode"].ToString();
                txtBranch.Text = Sql_MyDataSet.Tables[0].Rows[0]["Branch"].ToString();
                txtDoctor.Text = Sql_MyDataSet.Tables[0].Rows[0]["Doctor"].ToString();

                tltpCustomerDetail.Visible = true;
                tltpCustomerDetail.Show();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnCustomerDetail);
            }
            else
            {
                ajxmngr.Alert("No Records Found ..");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatientEntryCode);
                return;
            }
        }

        protected void cmbStep_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (grdDetailInformation.EditItems.Count != 0 || grdDetailInformation.MasterTableView.IsItemInserted == true)
            {
                if (e != null)
                {
                    cmbStep.SelectedValue = e.OldValue;
                }
                ajxmngr.Alert("Grid Row in Edit Mode.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDetailInformation);
                return;
            }

            if (grdDetailInformation.Items.Count != 0 || Convert.ToInt32(hdfProductID.Value == "" ? "0" : hdfProductID.Value) != 0)
            {
                if (e != null)
                {
                    ViewState["CmbStep"] = e.OldValue; //= cmbCaseType.SelectedValue;                
                    BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                    ViewState["ConfirmationPostBack_CmbStep"] = true;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDetailInformation);
                    return;
                }
            }
            if (Convert.ToInt32(hdfPatientEntryID.Value == "" ? "0" : hdfPatientEntryID.Value) == 0)
            {
                ajxmngr.Alert("Please Provide Patient ID.");
                cmbStep.SelectedValue = "0";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatientEntryCode);
                return;
            }
            if (Convert.ToInt32(cmbStep.SelectedValue == "" ? "0" : cmbStep.SelectedValue) == (int)BL_Common.Common.Enum_SA_CaseEntry_Stage.Fabrication)
            {
                cmbFabricationMode.Enabled = true;
                lblFabricationMode.Font.Bold = true;
                cmbFabricationMode.SelectedValue = "0";
                grdDetailInformation.Columns[pconst_grdDetailInformation_ColIndex_NoOfUnit].Visible = true;
                grdDetailInformation.Columns[pconst_grdDetailInformation_ColIndex_UpperAligner].Visible = true;
                grdDetailInformation.Columns[pconst_grdDetailInformation_ColIndex_LowerAligner].Visible = true;
            }
            else
            {
                cmbFabricationMode.SelectedValue = "0";
                cmbFabricationMode.Enabled = false;
                lblFabricationMode.Font.Bold = false;

                cmbVirtualStep.SelectedValue = "0";
                cmbVirtualStep.Enabled = false;
                lblVirtualStep.Font.Bold = false;
                grdDetailInformation.Columns[pconst_grdDetailInformation_ColIndex_NoOfUnit].Visible = false;
                grdDetailInformation.Columns[pconst_grdDetailInformation_ColIndex_UpperAligner].Visible = false;
                grdDetailInformation.Columns[pconst_grdDetailInformation_ColIndex_LowerAligner].Visible = false;
            }

            Search_OtherDetail_Information_Aligners(Convert.ToInt32(hdfPatientEntryID.Value == "" ? "0" : hdfPatientEntryID.Value), Convert.ToInt32(hdfPatientReferenceID.Value == "" ? "0" : hdfPatientReferenceID.Value), 0, 0, Convert.ToInt32(cmbStep.SelectedValue == "" ? "0" : cmbStep.SelectedValue));
            //Set_OtherDetail_Dataset();

            //if (Convert.ToInt32(cmbStep.SelectedValue == "" ? "0" : cmbStep.SelectedValue) != (int)BL_Common.Common.Enum_SA_CaseEntry_Stage.Review)
            //{
            //    Search_OtherDetail_Information_Aligners(Convert.ToInt32(hdfPatientEntryID.Value == "" ? "0" : hdfPatientEntryID.Value), Convert.ToInt32(hdfPatientReferenceID.Value == "" ? "0" : hdfPatientReferenceID.Value), 0, 0,Convert.ToInt32(BL_Common.Common.Enum_SituationID.None));
            //    Set_OtherDetail_Dataset();
            //}
            //else
            //{

            //    List<BL_Common.PP_TJobEntry_OtherInfoDTO> BlankData = new List<BL_Common.PP_TJobEntry_OtherInfoDTO>();
            //    ViewStateOtherInfo = BlankData;
            //    Set_OtherDetail_Dataset();
            //}
        }

        protected void txtReferenceImpressionNo_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (txtReferenceImpressionNo.Text.Trim() != "")
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch, txtReferenceImpressionNo.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtReferenceImpressionNo.ID, out My_DataRow,
                BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry,
                objLogin_Information.OrganizationLanguageID,
                objLogin_Information.LoginLanguageID,
                objLogin_Information.LoginRoleTypeID,
                Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                 objLogin_Information.LoginUserID,
                 objLogin_Information.LoginReferenceID,
                  txtReferenceImpressionNo.Text.Trim(),
                  "",
                 Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_New),
                 0, 0, 0);

                string varCaseNotavailable = "";
                DataSet ds = new DataSet();
                ds = new BL_Common.Form_Common_Method().PP_Reference_Search_RegardlessOU(
                     objLogin_Information.LoginOrganizationUnitID == 0 ? Convert.ToInt32(hdfOrganizationUnitID.Value) : objLogin_Information.LoginOrganizationUnitID,
                     txtReferenceImpressionNo.Text.Trim(), out varCaseNotavailable);

                if (varCaseNotavailable != "")
                {
                    ajxmngr.Alert(varCaseNotavailable);
                    txtReferenceImpressionNo.Text = "";
                    return;
                }

                ViewState["ImageButtonClicked"] = false;
                if (ds.Tables[0].Rows[0]["TransactionNumber"].ToString() != "")
                {
                    txtReferenceImpressionNo.Text = ds.Tables[0].Rows[0]["TransactionNumber"].ToString();
                    hdfReferenceJobEntryID.Value = ds.Tables[0].Rows[0]["ID"].ToString();
                    hdfReferenceJobEntryReferenceID.Value = ds.Tables[0].Rows[0]["ReferenceID"].ToString();

                    SearchReferenceInfo();
                    Search_OtherDetail_Information_DP(Convert.ToInt32(hdfReferenceCustomerID.Value), Convert.ToInt32(hdfBranchID.Value), Convert.ToInt32(hdfDoctorID.Value));//11.09.2017
                    if (Convert.ToBoolean(hdfIsGroupCustomer.Value == "" ? false.ToString() : hdfIsGroupCustomer.Value) == false)
                    {
                        hdfReferenceCustomerID.Value = hdfCustomerID.Value;
                    }
                    if (hdfReferenceJobEntryID.Value != "")
                    {
                        Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfReferenceJobEntryID.Value), Convert.ToInt32(hdfReferenceJobEntryReferenceID.Value), false, true);
                    }
                    else
                    {
                        Clear_Page_Control();
                    }
                }
                else
                {
                    txtReferenceImpressionNo.Text = "";
                    hdfReferenceJobEntryID.Value = "";
                    hdfReferenceJobEntryReferenceID.Value = "";
                    hdfCustomerID.Value = "";
                    hdfPreferenceFeedBackID.Value = "";
                    hdfBranchID.Value = "";
                    hdfIsGroupCustomer.Value = "";
                    hdfReferenceCustomerID.Value = "";

                    cmbStep.SelectedValue = "0";
                    cmbFabricationMode.SelectedValue = "0";
                    hdfPatientEntryID.Value = "0";
                    hdfPatientReferenceID.Value = "0";
                    txtPatientEntryCode.Text = "";
                    txtAge.Text = "";
                    rblistGender.ClearSelection();
                }

                txtPatient.Enabled = false;
                chkDesignWiseStage.Enabled = false;

            }
            else
            {
                ajxmngr.Alert("Please Provide Old Impression No.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceImpressionNo);
            }
        }

        protected void imgbtnReferenceImpressionNo_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtReferenceImpressionNo_TextChanged(sender, e);
        }

        protected void cmbFabricationMode_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (grdDetailInformation.EditItems.Count != 0 || grdDetailInformation.MasterTableView.IsItemInserted == true)
            {
                if (e != null)
                {
                    cmbFabricationMode.SelectedValue = e.OldValue;
                }
                ajxmngr.Alert("Grid Row in Edit Mode.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDetailInformation);
                return;
            }

            if (grdDetailInformation.Items.Count != 0 || Convert.ToInt32(hdfProductID.Value == "" ? "0" : hdfProductID.Value) != 0)
            {
                if (e != null)
                {
                    ViewState["cmbFabricationMode"] = e.OldValue; //= cmbCaseType.SelectedValue;                
                    BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                    ViewState["ConfirmationPostBack_cmbFabricationMode"] = true;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDetailInformation);
                    return;
                }
            }


            if (Convert.ToInt32(hdfPatientEntryID.Value == "" ? "0" : hdfPatientEntryID.Value) == 0)
            {
                ajxmngr.Alert("Please Provide Patient ID.");
                cmbFabricationMode.SelectedValue = "0";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatientEntryCode);
                return;
            }


            if (Convert.ToInt32(cmbFabricationMode.SelectedValue == "" ? "0" : cmbFabricationMode.SelectedValue) != 3
                && Convert.ToInt32(cmbFabricationMode.SelectedValue == "" ? "0" : cmbFabricationMode.SelectedValue) != 0
                && Convert.ToInt32(cmbFabricationMode.SelectedValue == "" ? "0" : cmbFabricationMode.SelectedValue) != 4)
            {
                cmbVirtualStep.Enabled = true;
                btnVirtualSetup.Enabled = true;
                lblVirtualStep.Font.Bold = true;
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbVirtualStep, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SA_VirtualStep, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt32(hdfPatientEntryID.Value == "" ? "0" : hdfPatientEntryID.Value),
                    Convert.ToInt32(hdfPatientReferenceID.Value == "" ? "0" : hdfPatientReferenceID.Value), Convert.ToInt32(cmbStep.SelectedValue == "" ? "0" : cmbStep.SelectedValue));
            }
            else
            {
                cmbVirtualStep.Enabled = false;
                btnVirtualSetup.Enabled = false;
                lblVirtualStep.Font.Bold = false;
                cmbVirtualStep.ClearSelection();
            }
        }

        protected void rblistLocalOutstation_SelectedIndexChanged1(object sender, EventArgs e)
        {
            if (rblistLocalOutstation.SelectedValue == "Outstation Patient")
            {
                dtpOutstationPatient.Visible = true;
            }
            else
            {
                dtpOutstationPatient.Visible = false;
            }
        }

        private void Search_OtherDetail_Information_Aligners(int varPatientEntryID, int varPatientEntryReferenceID, int varProductID, int JobDesignID, int varStepID)
        {
            try
            {
                List<BL_Common.PP_TJobEntry_OtherInfoDTO> ViewStateOtherInfo;

                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                ViewStateOtherInfo = objWS_ProductionPlanning.Search_Other_Information_Aligners(varPatientEntryID, varPatientEntryReferenceID, varProductID, JobDesignID, varStepID);

                Set_OtherDetail_Dataset_StepWise(ViewStateOtherInfo);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
            objWS_ProductionPlanning.Dispose();

        }

        protected void cmbVirtualStep_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (grdDetailInformation.EditItems.Count != 0 || grdDetailInformation.MasterTableView.IsItemInserted == true)
            {
                if (e != null)
                {
                    cmbVirtualStep.SelectedValue = e.OldValue;
                }
                ajxmngr.Alert("Grid Row in Edit Mode.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDetailInformation);
                return;
            }

            if (grdDetailInformation.Items.Count != 0 || Convert.ToInt32(hdfProductID.Value == "" ? "0" : hdfProductID.Value) != 0)
            {
                if (e != null)
                {
                    ViewState["CmbVirtualStep"] = e.OldValue; //= cmbCaseType.SelectedValue;                
                    BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                    ViewState["ConfirmationPostBack_CmbVirtualStep"] = true;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDetailInformation);
                    return;
                }
            }

            DataSet varDataSet = new DataSet();
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            if (Convert.ToInt32(cmbVirtualStep.SelectedValue == "" ? "0" : cmbVirtualStep.SelectedValue) != 0)
            {
                varDataSet = objWS_ProductionPlanning.Search_Other_Information_VirtualSetup(Convert.ToInt32(cmbVirtualStep.SelectedValue == "" ? "0" : cmbVirtualStep.SelectedValue), cmbVirtualStep.Text, Convert.ToInt32(hdfPatientEntryID.Value == "" ? "0" : hdfPatientEntryID.Value), Convert.ToInt32(hdfPatientReferenceID.Value == "" ? "0" : hdfPatientReferenceID.Value));
                ViewState["VirtualSetup"] = varDataSet;
            }
        }

        protected void btnVirtualSetup_Click(object sender, EventArgs e)
        {
            if (ViewState["VirtualSetup"] != null && (ViewState["VirtualSetup"] as DataSet).Tables[0].Rows.Count != 0)
            {
                lblUpperAlignerVal.Text = (ViewState["VirtualSetup"] as DataSet).Tables[0].Rows[0]["UpperAligner"].ToString();
                lblLowerAlignerVal.Text = (ViewState["VirtualSetup"] as DataSet).Tables[0].Rows[0]["LowerAligner"].ToString();
                lblLowerAlignerValD.Text = (ViewState["VirtualSetup"] as DataSet).Tables[0].Rows[0]["LowerDelivered"].ToString();
                lblUpperAlignerValD.Text = (ViewState["VirtualSetup"] as DataSet).Tables[0].Rows[0]["UpperDelivered"].ToString();
                lblUpperAlignerValBal.Text = (ViewState["VirtualSetup"] as DataSet).Tables[0].Rows[0]["BalUpperAligner"].ToString();
                lblLowerAlignerValBal.Text = (ViewState["VirtualSetup"] as DataSet).Tables[0].Rows[0]["BalLowerAligner"].ToString();

                tltpVirtualsetupDetail.Visible = true;
                tltpVirtualsetupDetail.Show();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnVirtualSetup);
            }
            else
            {
                ajxmngr.Alert("No Records Found ..");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnVirtualSetup);
                return;
            }
        }


        protected void cmbJobDesign_SelectedIndexChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;
            DataSet My_DataSet = new DataSet();

            string varSelectedTeethSequenceID = ",1", varSelectedTeeth = ",1";

            int ProductID = Convert.ToInt32((varGridEditableItem[pconst_grdDetailInformation_ProductID].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (varGridEditableItem[pconst_grdDetailInformation_ProductID].Controls[0] as RadComboBox).SelectedValue);
            string Product = (sender as RadComboBox).Text;
            int JobDesignID = Convert.ToInt32((sender as RadComboBox).SelectedValue == "" ? "0" : (sender as RadComboBox).SelectedValue);

            hdfProductID.Value = ProductID.ToString();
            hdfJobDesign.Value = JobDesignID.ToString();

            if (Convert.ToInt32(hdfCustomerID.Value == "" ? "0" : hdfCustomerID.Value) == 0)
            {
                (sender as RadComboBox).SelectedValue = "0";
                ajxmngr.Alert("Please Provide Patient ID.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatientEntryCode);
                return;
            }
            if (Convert.ToInt32(cmbStep.SelectedValue == "" ? "0" : cmbStep.SelectedValue) == (int)BL_Common.Common.Enum_SA_CaseEntry_Stage.Fabrication)
            {
                if (Convert.ToInt32(cmbFabricationMode.SelectedValue == "" ? "0" : cmbFabricationMode.SelectedValue) == 3 || Convert.ToInt32(cmbFabricationMode.SelectedValue == "" ? "0" : cmbFabricationMode.SelectedValue) == 4)
                {
                    if (Convert.ToInt32((varGridEditableItem[pconst_grdDetailInformation_JobDesignID].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (varGridEditableItem[pconst_grdDetailInformation_JobDesignID].Controls[0] as RadComboBox).SelectedValue) == 5) // Upper 
                    {
                        (varGridEditableItem[pconst_grdDetailInformation_UpperAligner].Controls[0] as RadNumericTextBox).Enabled = true;
                        (varGridEditableItem[pconst_grdDetailInformation_LowerAligner].Controls[0] as RadNumericTextBox).Enabled = false;

                        (varGridEditableItem[pconst_grdDetailInformation_UpperAligner].Controls[0] as RadNumericTextBox).Text = "";
                        (varGridEditableItem[pconst_grdDetailInformation_LowerAligner].Controls[0] as RadNumericTextBox).Text = "";
                    }
                    else if (Convert.ToInt32((varGridEditableItem[pconst_grdDetailInformation_JobDesignID].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (varGridEditableItem[pconst_grdDetailInformation_JobDesignID].Controls[0] as RadComboBox).SelectedValue) == 6) //Lower
                    {
                        (varGridEditableItem[pconst_grdDetailInformation_UpperAligner].Controls[0] as RadNumericTextBox).Enabled = false;
                        (varGridEditableItem[pconst_grdDetailInformation_LowerAligner].Controls[0] as RadNumericTextBox).Enabled = true;

                        (varGridEditableItem[pconst_grdDetailInformation_UpperAligner].Controls[0] as RadNumericTextBox).Text = "";
                        (varGridEditableItem[pconst_grdDetailInformation_LowerAligner].Controls[0] as RadNumericTextBox).Text = "";
                    }
                    else if (Convert.ToInt32((varGridEditableItem[pconst_grdDetailInformation_JobDesignID].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (varGridEditableItem[pconst_grdDetailInformation_JobDesignID].Controls[0] as RadComboBox).SelectedValue) == 7) //Upper && Lower
                    {
                        (varGridEditableItem[pconst_grdDetailInformation_UpperAligner].Controls[0] as RadNumericTextBox).Enabled = true;
                        (varGridEditableItem[pconst_grdDetailInformation_LowerAligner].Controls[0] as RadNumericTextBox).Enabled = true;

                        (varGridEditableItem[pconst_grdDetailInformation_UpperAligner].Controls[0] as RadNumericTextBox).Text = "";
                        (varGridEditableItem[pconst_grdDetailInformation_LowerAligner].Controls[0] as RadNumericTextBox).Text = "";
                    }
                }
                else
                {
                    if (Convert.ToInt32((varGridEditableItem[pconst_grdDetailInformation_JobDesignID].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (varGridEditableItem[pconst_grdDetailInformation_JobDesignID].Controls[0] as RadComboBox).SelectedValue) == 5) // Upper 
                    {
                        (varGridEditableItem[pconst_grdDetailInformation_UpperAligner].Controls[0] as RadNumericTextBox).Enabled = true;
                        (varGridEditableItem[pconst_grdDetailInformation_LowerAligner].Controls[0] as RadNumericTextBox).Enabled = false;

                        (varGridEditableItem[pconst_grdDetailInformation_UpperAligner].Controls[0] as RadNumericTextBox).Text = "";
                        (varGridEditableItem[pconst_grdDetailInformation_LowerAligner].Controls[0] as RadNumericTextBox).Text = "";
                    }
                    else if (Convert.ToInt32((varGridEditableItem[pconst_grdDetailInformation_JobDesignID].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (varGridEditableItem[pconst_grdDetailInformation_JobDesignID].Controls[0] as RadComboBox).SelectedValue) == 6) //Lower
                    {
                        (varGridEditableItem[pconst_grdDetailInformation_UpperAligner].Controls[0] as RadNumericTextBox).Enabled = false;
                        (varGridEditableItem[pconst_grdDetailInformation_LowerAligner].Controls[0] as RadNumericTextBox).Enabled = true;

                        (varGridEditableItem[pconst_grdDetailInformation_UpperAligner].Controls[0] as RadNumericTextBox).Text = "";
                        (varGridEditableItem[pconst_grdDetailInformation_LowerAligner].Controls[0] as RadNumericTextBox).Text = "";
                    }
                    else if (Convert.ToInt32((varGridEditableItem[pconst_grdDetailInformation_JobDesignID].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (varGridEditableItem[pconst_grdDetailInformation_JobDesignID].Controls[0] as RadComboBox).SelectedValue) == 7) //Upper && Lower
                    {
                        (varGridEditableItem[pconst_grdDetailInformation_UpperAligner].Controls[0] as RadNumericTextBox).Enabled = true;
                        (varGridEditableItem[pconst_grdDetailInformation_LowerAligner].Controls[0] as RadNumericTextBox).Enabled = true;

                        (varGridEditableItem[pconst_grdDetailInformation_UpperAligner].Controls[0] as RadNumericTextBox).Text = "";
                        (varGridEditableItem[pconst_grdDetailInformation_LowerAligner].Controls[0] as RadNumericTextBox).Text = "";
                    }
                }
            }

            //if (ProductID != 0)
            //{
            //    Update_Detail_Dataset(varSelectedTeethSequenceID.Substring(1), varSelectedTeeth.Substring(1), 1, ProductID, JobDesignID, varGridEditableItem, Convert.ToInt32(hdfDefultProcessPlanID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDefultProcessPlanID.Value));
            //}
        }

        public void CorrectionImpDetails()
        {
            if (Convert.ToInt16(cmbJobTypeSoftwareSubComponent.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Correction))
            {
                msg.Text = "";
                ViewState["ProcessDetail_Select"] = true;
                Search_Detail_Information_Process(Convert.ToInt32(ViewState["JobEntryID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(hdfProductID.Value), Convert.ToInt32(hdfDefultProcessPlanID.Value == "" ? "0" : hdfDefultProcessPlanID.Value), Convert.ToInt32(hdfJobDesign.Value));
                grdProcessDetail.Rebind();
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((ViewState["ProcessDetail"] as DataSet).Tables[0], "Select") == false)
                {
                    ajxmngr.Alert("For Correction Case: Please Select atleast one process for Correction");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdProcessDetail);
                    tltpProcessDetail.Show();
                    return;
                }
            }
        }

        private void Search_Detail_Information_Process(int varJobEntryID, int varRefereceID, int varProductID, int varProcessPlanID, int varJobDesignID)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TJobEntry_Search_Process(varJobEntryID, varRefereceID, varProductID, varProcessPlanID, varJobDesignID);

            if (SearchForExistingProcess(varProcessPlanID, varProductID, varJobDesignID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {

            }
            else
            {
                SQL_MyDataSet_Detail_Information = UpdateJobDesign_Process(SQL_MyDataSet_Detail_Information, varProcessPlanID, varProductID, varJobDesignID);
                (ViewState["ProcessDetail"] as DataSet).Tables[0].Merge(SQL_MyDataSet_Detail_Information.Tables[0]); ;
            }

            objWS_ProductionPlanning.Dispose();
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchForExistingProcess(int varProcessPlanID, int varProductID, int varJobDesignID)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (ViewState["ProcessDetail"] as DataSet);
            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductID"]) == varProductID && Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DesignID"]) == varJobDesignID)
                    {
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                    }
                }
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        private DataSet UpdateJobDesign_Process(DataSet SQL_MyDataSet_StageDetail_Information, int varProcessPlanID, int varProductID, int varJobDesignID)
        {
            try
            {
                DataRow[] dr = SQL_MyDataSet_StageDetail_Information.Tables[0].Select("ProcessPlanID=" + varProcessPlanID);
                for (int i = 0; i < dr.Length; i++)
                {
                    //dr[i]["Select"] = true;
                    dr[i]["DesignID"] = varJobDesignID;
                    dr[i]["ProductID"] = varProductID;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
            finally
            {

            }
            return SQL_MyDataSet_StageDetail_Information;
        }

        protected void grdProcessDetail_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["ProcessDetail_Select"]) == true)
            {
                for (int i = 0; i < grdProcessDetail.Items.Count; i++)
                {
                    if (i < grdProcessDetail.Items.Count)
                    {
                        grdProcessDetail.Items[i].Edit = true;
                    }
                }
                ViewState["ProcessDetail_Select"] = false;
                grdProcessDetail.Rebind();
            }

        }

        protected void grdProcessDetail_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                if (ViewState["ProcessDetail"] != null)
                {

                }
            }

        }

        protected void grdProcessDetail_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                if ((item["IssuedReceivedTypeID"].Controls[0] as TextBox).Text != "3" &&
                           (item["IssuedReceivedTypeID"].Controls[0] as TextBox).Text != "&nbsp;" &&
                           (item["CorrectionID"].Controls[0] as TextBox).Text != "&nbsp;" &&
                           (item["CorrectionID"].Controls[0] as TextBox).Text != "0")
                {
                    (item["Select"].Controls[1] as CheckBox).Enabled = false;
                }
            }
        }

        protected void chkSelect_CheckedChanged1(object sender, EventArgs e)
        {
            GridEditableItem editedItem = (sender as CheckBox).NamingContainer as GridEditableItem;
            if ((sender as CheckBox).Checked == true)
            {
                for (int i = editedItem.ItemIndex; i < grdProcessDetail.Items.Count; i++)
                {
                    (grdProcessDetail.Items[i].FindControl("chkSelect") as CheckBox).Checked = true;
                }
            }
            tltpProcessDetail.Show();
        }


        protected void txtUpperAligner_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as RadNumericTextBox).NamingContainer as GridEditableItem;

            decimal LowerAligner = Convert.ToInt32((varGridEditableItem[pconst_grdDetailInformation_LowerAligner].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (varGridEditableItem[pconst_grdDetailInformation_LowerAligner].Controls[0] as RadNumericTextBox).Text);
            decimal UpperAligner = Convert.ToInt32((sender as RadNumericTextBox).Text == "" ? "0" : (sender as RadNumericTextBox).Text);

            (varGridEditableItem[pconst_grdDetailInformation_NoOfUnit].Controls[0] as RadNumericTextBox).Text = (LowerAligner + UpperAligner).ToString();
        }

        protected void txtLowerAligner_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as RadNumericTextBox).NamingContainer as GridEditableItem;

            decimal UpperAligner = Convert.ToInt32((varGridEditableItem[pconst_grdDetailInformation_UpperAligner].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (varGridEditableItem[pconst_grdDetailInformation_UpperAligner].Controls[0] as RadNumericTextBox).Text);
            decimal LowerAligner = Convert.ToInt32((sender as RadNumericTextBox).Text == "" ? "0" : (sender as RadNumericTextBox).Text);

            (varGridEditableItem[pconst_grdDetailInformation_NoOfUnit].Controls[0] as RadNumericTextBox).Text = (LowerAligner + UpperAligner).ToString();
        }

        protected void btnConfirm_Click(object sender, EventArgs e)
        {
            msg.Text = "";
            Update_Into_Detail_DataSet_Process();

            if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((ViewState["ProcessDetail"] as DataSet).Tables[0], "Select") == false)
            {
                msg.Text = "Please Select atleast one process for Correction";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdProcessDetail);
                tltpProcessDetail.Show();
                return;
            }

        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet_Process()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            DataSet SQL_MyDataSet_ProductDetail_Information = new DataSet();

            try
            {
                SQL_MyDataSet_Detail_Information = (ViewState["ProcessDetail"] as DataSet);
                if (SQL_MyDataSet_Detail_Information != null)
                {
                    DataRow[] dr = SQL_MyDataSet_Detail_Information.Tables[0].Select("ProductID = " + Convert.ToInt32(tltpProductID.Value) + " and DesignID= " + Convert.ToInt32(tltpJobDesignID.Value));

                    for (int i = 0; i < dr.Length; i++)
                    {
                        dr[(grdProcessDetail.CurrentPageIndex * grdProcessDetail.PageSize) + i]["Select"] = (grdProcessDetail.Items[i].FindControl("chkSelect") as CheckBox).Checked;
                    }
                    ViewState["ProcessDetail"] = SQL_MyDataSet_Detail_Information;
                }
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        protected void lnkbtnCorrectionDetails_Click(object sender, EventArgs e)
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet MyDataset = new DataSet();
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;

            if ((ViewState["PP_TJobEntryDetail_DataSet"] as DataSet) != null)
            {
                msg.Text = "";
                ViewState["ProcessDetail_Select"] = true;

                HiddenField varProductID = (HiddenField)item.FindControl("ProductID");//Convert.ToInt32((item[grdDetailInformation.Columns[pconst_grdDetailInformation_ColIndex_ProductID].UniqueName].Controls[0] as RadComboBox).SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[grdDetailInformation.Columns[pconst_grdDetailInformation_ColIndex_ProductID].UniqueName].Controls[0] as RadComboBox).SelectedValue);
                HiddenField varJobDesignID = (HiddenField)item.FindControl("JobDesignID");//Convert.ToInt32((item[grdDetailInformation.Columns[pconst_grdDetailInformation_ColIndex_JobDesignID].UniqueName].Controls[0] as RadComboBox).SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[grdDetailInformation.Columns[pconst_grdDetailInformation_ColIndex_JobDesignID].UniqueName].Controls[0] as RadComboBox).SelectedValue);

                hdfDefultProcessPlanID.Value = objWS_ProductionPlanning.PP_TJobEntry_Default_Process_Plan_OU(Convert.ToInt32(varProductID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value), Convert.ToInt32(cmbCaseType.SelectedValue == "" ? "0" : cmbCaseType.SelectedValue)).ToString();
                Search_Detail_Information_Process(Convert.ToInt32(ViewState["JobEntryID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(varProductID.Value), Convert.ToInt32(hdfDefultProcessPlanID.Value == "" ? "0" : hdfDefultProcessPlanID.Value), Convert.ToInt32(varJobDesignID.Value));
                grdProcessDetail.Rebind();
                tltpProductID.Value = varProductID.Value;
                tltpJobDesignID.Value = varJobDesignID.Value;

                DataTable dt = new DataTable();
                dt = (ViewState["ProcessDetail"] as DataSet).Tables[0].AsEnumerable().Where(row => row.Field<int>("ProductID") == Convert.ToInt32(tltpProductID.Value) && row.Field<int>("DesignID") == Convert.ToInt32(tltpJobDesignID.Value)).ToList().CopyToDataTable();

                //if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected(dt, "Select") == false)
                //{
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdProcessDetail);
                grdProcessDetail.DataSource = dt;
                tltpProcessDetail.Visible = true;
                tltpProcessDetail.Show();
                //return;
                //}

            }
        }


        public void GridColumnhide()
        {
            if (Convert.ToInt16(cmbJobTypeSoftwareSubComponent.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Correction))
            {
                grdDetailInformation.Columns[21].Visible = true;
            }
            else
            {
                grdDetailInformation.Columns[21].Visible = false;
            }
        }
    }
}