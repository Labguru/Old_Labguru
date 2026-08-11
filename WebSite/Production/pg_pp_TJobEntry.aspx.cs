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
using Newtonsoft.Json;
using System.Net;
using BarcodeLib.Barcode;
using RestSharp;

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_TJobEntry : System.Web.UI.Page
    {
        //*** Replace PP_TJobEntry With the your table name
        //*** Replace WS_ProductionPlanning With Your Module Name
        //*** Add Form related Message In Table
        //test12
        const string pconst_JobEntryLOCID = "JobEntryLocationID";
        const string pconst_JobEntryLOCCode = "JobEntryLOCCode";
        const string pconst_JobEntryLOC = "JobEntryLOC";
        const string pconst_grdBlankSpace = "&nbsp;";

        const string pconst_JobEntry_Source = BL_Common.Common.PP_TJOBENTRY_SOURCE_JOBENTRY;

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


        const string pconst_grdTeethNumberFreshInformation_Edit = "Edit";
        const string pconst_grdTeethNumberFreshInformation_Delete = "Delete";
        const string pconst_grdTeethNumberFreshInformation_JobEntryDetailID = "JobEntryDetailID";
        const string pconst_grdTeethNumberFreshInformation_ReferenceID = "ModuleReferenceID";
        const string pconst_grdTeethNumberFreshInformation_JobEntryID = "JobEntryID";
        const string pconst_grdTeethNumberFreshInformation_ProductID = "ProductID";
        const string pconst_grdTeethNumberFreshInformation_ProductCode = "ProductCode";
        const string pconst_grdTeethNumberFreshInformation_Product = "Product";
        const string pconst_grdTeethNumberFreshInformation_JobDesignID = "JobDesignID";
        const string pconst_grdTeethNumberFreshInformation_JobDesignCode = "JobDesignCode";
        const string pconst_grdTeethNumberFreshInformation_JobDesign = "JobDesign";
        const string pconst_grdTeethNumberFreshInformation_SelectedToothNumber = "SelectedToothNumber";
        const string pconst_grdTeethNumberFreshInformation_ToothNumberSequenceID = "ToothNumberSequenceID";
        const string pconst_grdTeethNumberFreshInformation_NoOfUnit = "NoOfUnit";
        const string pconst_grdTeethNumberFreshInformation_Weight = "Weight";
        const string pconst_grdTeethNumberFreshInformation_Price = "Price";
        const string pconst_grdTeethNumberFreshInformation_PriceListPrice = "PriceListPrice";
        const string pconst_grdTeethNumberFreshInformation_PriceAfterDiscount = "PriceAfterDiscount";
        const string pconst_grdTeethNumberFreshInformation_RefPrice = "RefPrice";
        const string pconst_grdTeethNumberFreshInformation_RefPriceListPrice = "RefPriceListPrice";

        const string pconst_grdTeethNumberFreshInformation_AlloyID = "AlloyID";
        const string pconst_grdTeethNumberFreshInformation_AlloyComID = "AlloyID";
        const string pconst_grdTeethNumberFreshInformation_AlloyCode = "AlloyCode@";
        const string pconst_grdTeethNumberFreshInformation_Alloy = "Alloy$";
        const string pconst_grdTeethNumberFreshInformation_AlloyComCode = "AlloyCode";
        const string pconst_grdTeethNumberFreshInformation_AlloyCom = "Alloy";
        const string pconst_grdTeethNumberFreshInformation_IsStageDesignWise = "RequiredDesignWise";
        const string pconst_grdTeethNumberFreshInformation_UserCanChangeAlloy = "UserCanChangeAlloy";
        const string pconst_grdTeethNumberFreshInformation_ProcessPlanID = "ProcessPlanID";
        const string pconst_grdTeethNumberFreshInformation_Latest = "Latest";
        const string pconst_grdTeethNumberFreshInformation_Remark = "Remark";
        const string pconst_grdTeethNumberFreshInformation_Remark1 = "Remark1";
        const string pconst_grdTeethNumberFreshInformation_Createdby = "Createdby";
        const string pconst_grdTeethNumberFreshInformation_CreationDate = "CreationDate";
        const string pconst_grdTeethNumberFreshInformation_ModifyBy = "ModifyBy";
        const string pconst_grdTeethNumberFreshInformation_ModificationDate = "ModificationDate";
        const string pconst_grdTeethNumberFreshInformation_JobEntryDesignDetailID = "JobEntryDesignDetailID";
        const string pconst_grdTeethNumberFreshInformation_CouponCode = "CouponCode";
        const string pconst_grdTeethNumberFreshInformation_RequiredShade = "RequiredShade";
        const string pconst_grdTeethNumberFreshInformation_IsProductChange = "IsProductChange";
        const string pconst_grdTeethNumberFreshInformation_IsSystemAdded = "IsSystemAdded";
        const string pconst_grdTeethNumberFreshInformation_IsDigitalModelProduct = "IsDigitalModelProduct";


        const int pconst_grdTeethNumberFreshInformation_ColIndex_Edit = 0;
        const int pconst_grdTeethNumberFreshInformation_ColIndex_Delete = 1;
        const int pconst_grdTeethNumberFreshInformation_ColIndex_JobEntryDetailID = 2;
        const int pconst_grdTeethNumberFreshInformation_ColIndex_ReferenceID = 3;
        const int pconst_grdTeethNumberFreshInformation_ColIndex_JobEntryID = 4;
        const int pconst_grdTeethNumberFreshInformation_ColIndex_ProductID = 5;
        const int pconst_grdTeethNumberFreshInformation_ColIndex_ProductCode = 6;
        const int pconst_grdTeethNumberFreshInformation_ColIndex_Product = 7;
        const int pconst_grdTeethNumberFreshInformation_ColIndex_JobDesignID = 8;
        const int pconst_grdTeethNumberFreshInformation_ColIndex_JobDesignCode = 9;
        const int pconst_grdTeethNumberFreshInformation_ColIndex_JobDesign = 10;
        const int pconst_grdTeethNumberFreshInformation_ColIndex_SelectedToothNumber = 11;
        const int pconst_grdTeethNumberFreshInformation_ColIndex_ToothNumberSequenceID = 12;
        const int pconst_grdTeethNumberFreshInformation_ColIndex_NoOfUnit = 13;
        const int pconst_grdTeethNumberFreshInformation_ColIndex_Weight = 14;
        const int pconst_grdTeethNumberFreshInformation_ColIndex_Price = 15;
        const int pconst_grdTeethNumberFreshInformation_ColIndex_RefPrice = 16;
        const int pconst_grdTeethNumberFreshInformation_ColIndex_AlloyID = 17;
        const int pconst_grdTeethNumberFreshInformation_ColIndex_AlloyCode = 18;
        const int pconst_grdTeethNumberFreshInformation_ColIndex_Alloy = 19;
        const int pconst_grdTeethNumberFreshInformation_ColIndex_IsStageDesignWise = 20;
        const int pconst_grdTeethNumberFreshInformation_ColIndex_Remark = 21;
        const int pconst_grdTeethNumberFreshInformation_ColIndex_Remark1 = 22;
        const int pconst_grdTeethNumberFreshInformation_ColIndex_Createdby = 23;
        const int pconst_grdTeethNumberFreshInformation_ColIndex_CreationDate = 24;
        const int pconst_grdTeethNumberFreshInformation_ColIndex_ModifyBy = 25;
        const int pconst_grdTeethNumberFreshInformation_ColIndex_ModificationDate = 26;
        const int pconst_grdTeethNumberFreshInformation_ColIndex_JobEntryDesignDetailID = 27;
        const int pconst_grdTeethNumberFreshInformation_ColIndex_CouponCode = 28;

        //<< Grid ---Stage info ---const

        const string pconst_grd_Select = "Select";
        const string pconst_grd_ProcessCode = "ProcessCode@";
        const string pconst_grd_Stage = "Process";
        const string pconst_grd_ProcessID = "ProcessID";
        const string pconst_grd_JobStage = "JobStageCode";
        const string pconst_grd_JobStageID = "JobStageID";
        const string pconst_grd_DueDate = "DueDate";
        const string pconst_grd_DueTime = "DueTime";
        const string pconst_grd_SendDate = "SendDate";
        const string pconst_grd_ReceiveDate = "ReceiveDate";
        const string pconst_grd_Remark = "Remark";
        const string pconst_grd_Remark1 = "Remark1";
        const string pconst_grd_ProductID = "ProductID";
        const string pconst_grd_JobDesignID = "JobDesignID";


        // const int pconst_grd_ColIndex_Select = 0;
        //const int pconst_grd_ColIndex_ProcessCode = 1;
        //const int pconst_grd_ColIndex_Stage = 2;
        //const int pconst_grd_ColIndex_ProcessID = 3;
        //const int pconst_grd_ColIndex_ExpectedDeliveryDate = 4;
        //const int pconst_grd_ColIndex_SendDate = 5;
        //const int pconst_grd_ColIndex_ReceiveDate = 6;
        //const int pconst_grd_ColIndex_Remark = 7;
        //const int pconst_grd_ColIndex_Remark1 = 8;



        const string pconst_grd_1 = "1";
        const string pconst_grd_2 = "2";
        const string pconst_grd_3 = "3";
        const string pconst_grd_4 = "4";
        const string pconst_grd_5 = "5";
        const string pconst_grd_6 = "6";
        const string pconst_grd_7 = "7";
        const string pconst_grd_8 = "8";
        const string pconst_grd_9 = "9";
        const string pconst_grd_10 = "10";
        const string pconst_grd_11 = "11";
        const string pconst_grd_12 = "12";
        const string pconst_grd_13 = "13";
        const string pconst_grd_14 = "12";
        const string pconst_grd_15 = "15";
        const string pconst_grd_16 = "16";
        //>>>>>>>>


        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button(((Session["PP_TJobEntry_DataSet"] as DataSet) == null ? null : (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
                BL_Common.Form_Common_Method.Set_Navigate_Button(((Session["PP_TJobEntry_DataSet"] as DataSet) == null ? null : (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton_Top);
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
                ViewState["JobEntryID"] = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["JobEntryID"].ToString();
                ViewState["ReferenceID"] = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();

                dtpTransactiondate.SelectedDate = Convert.ToDateTime((Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["Transactiondate"]);
                txtReferenceEntryNo.Text = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["ReferenceEntryNo"].ToString();
                dtpEntryDate.SelectedDate = Convert.ToDateTime((Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["EntryDate"]);
                txtPatient.Text = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["Patient"].ToString();
                //rblistGender.SelectedItem.Value = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["Gender"].ToString();
                string strGender = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["Gender"].ToString();
                if (strGender == "F")
                    rblistGender.SelectedIndex = 1;
                else if (strGender == "M")
                    rblistGender.SelectedIndex = 0;
                else
                    rblistGender.SelectedIndex = -1;
                // dtpExpectedDeliveryDate.SelectedDate = Convert.ToDateTime((Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["ExpectedDeliveryDate"]);


                if ((Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["ExpectedDeliveryDate"] == DBNull.Value)
                {
                    dtpExpectedDeliveryDate.SelectedDate = null;
                }
                else
                {
                    if (Convert.ToDateTime((Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["ExpectedDeliveryDate"]) == objLogin_Information.NullDate)
                    {
                        dtpExpectedDeliveryDate.SelectedDate = null;
                    }
                    else
                    {
                        dtpExpectedDeliveryDate.SelectedDate = Convert.ToDateTime((Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["ExpectedDeliveryDate"]);
                        var time = Convert.ToDateTime((Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["ExpectedDeliveryDate"]).ToString("hh");
                        cmbTimePart.SelectedValue = Convert.ToInt32(time).ToString();
                    }
                }


                txtParentCustomerCode.Text = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["ParentCustomerCode"].ToString();
                txtParentDescription.Text = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["ParentCustomer"].ToString();
                hdfParentCustomerID.Value = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["ParentCustomerID"].ToString();
                hdfCustomerID.Value = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["CustomerID"].ToString();
                txtCustomerCode.Text = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["CustomerCode"].ToString();
                txtCustomerDescription.Text = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["Customer"].ToString();
                hdfBranchID.Value = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["BranchID"].ToString();
                txtBranchCode.Text = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["BranchCode"].ToString();
                txtBranch.Text = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["Branch"].ToString();
                txtIncomingCourierAWBNo.Text = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["IncomingAWBNo"].ToString();
                // txtOutgoingCourierAWBNo.Text = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["IncomingAWBNo"].ToString();
                hdfCourierID.Value = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["CourierID"].ToString();
                txtIncomingCourierCode.Text = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["CourierCode"].ToString();
                txtIncomingCourierName.Text = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["Courier"].ToString();
                txtRemarks.Text = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["Remark"].ToString();
                hdfShadeGuide.Value = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["ShadeGuideID"].ToString();
                txtShadeGuideCode.Text = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["ShadeGuideCode"].ToString();
                txtShadeGuide.Text = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["ShadeGuide"].ToString();
                hdfOrganizationUnitID.Value = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOrganizationUnitCode.Text = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationUnit.Text = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();
                hdfOUCalendarStartingDate.Value = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["OUCalendarStartingDate"].ToString();
                //chkInvoiceGenerated.Checked = Convert.ToBoolean((Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["InvoiceGenerated"]);

                rbNone.Checked = false;
                rbUrgentCase.Checked = false;
                rbOneDyRus.Checked = false;
                rbTwoDyRus.Checked = false;
                rbOnedayExtra.Checked = false;

                rbUrgentCase.Checked = Convert.ToBoolean((Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["EmergencyJob"]);
                rbOneDyRus.Checked = Convert.ToBoolean((Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["OneDayRush"]);
                rbTwoDyRus.Checked = Convert.ToBoolean((Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["TwoDayRush"]);
                rbOnedayExtra.Checked = Convert.ToBoolean((Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["OneDayExtra"]);
                chkFullAndFinal.Checked = Convert.ToBoolean((Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["FullAndFinal"]);
                txtDoctorCode.Text = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["Doctor"].ToString();
                hdfDoctorID.Value = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["DoctorID"].ToString();

                chkBadImpression.Checked = Convert.ToBoolean((Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["BadJobEntry"]);
                txtBadReasonCode.Text = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["BadReasionCode"].ToString();
                //added by sudhir
                chkLabRedo.Checked = Convert.ToBoolean((Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["chkLabRedo"]);
                if (chkLabRedo.Checked)
                {
                    txtLabRedo.Enabled = true;
                    imgbtnLabRedoReason.Enabled = true;
                    txtLabRedo.ReadOnly = false;
                    txtLabRedo.Text = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["LabRedo"].ToString();
                    txtLabRedoDescription.Text = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["LabRedoDescription"].ToString();
                    hdfLabRedoReasonID.Value = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["LabRedoReasonID"].ToString();
                }
                else
                {
                    txtLabRedo.Text = "";
                    txtLabRedoDescription.Text = "";
                    txtLabRedo.Enabled = false;
                    imgbtnLabRedoReason.Enabled = false;
                    txtLabRedo.ReadOnly = true;
                }
                chkDoctorRedo.Checked = Convert.ToBoolean((Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["chkDoctorRedo"]);
                if (chkDoctorRedo.Checked)
                {
                    txtDoctorRedo.Enabled = true;
                    imgbtnDoctorRedoReason.Enabled = true;
                    txtDoctorRedo.ReadOnly = false;
                    txtDoctorRedo.Text = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["DoctorRedo"].ToString();
                    txtDoctorRedoDescription.Text = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["DoctorRedoDescription"].ToString();
                    hdfDoctorRedoReasonID.Value = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["DoctorRedoReasonID"].ToString();
                }
                else
                {
                    txtDoctorRedo.Text = "";
                    txtDoctorRedoDescription.Text = "";
                    txtDoctorRedo.Enabled = false;
                    imgbtnDoctorRedoReason.Enabled = false;
                    txtDoctorRedo.ReadOnly = true;
                }
                //
                txtBadReasonDescription.Text = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["BadReasion"].ToString();
                hdfBadReason.Value = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["BadReasionID"].ToString();
                txtRedoReasonCode.Text = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["RedoReasionCode"].ToString();

                cmbRedoAttempt.SelectedValue = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["RedoAttempt"].ToString();
                cmbJobEntryLocation.SelectedValue = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["JobEntryLocationID"].ToString();
                cmbAttention.SelectedValue = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["AttentionID"].ToString();
                txtRedoReasonDescription.Text = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["RedoReasion"].ToString();
                hdfRedoReason.Value = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["RedoReasionID"].ToString();
                txtCorrectionReasonCode.Text = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["CorrectionReasionCode"].ToString();
                txtCorrectionReasonDescription.Text = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["CorrectionReasion"].ToString();
                hdfCorrectionReason.Value = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["CorrectionReasionID"].ToString();

                hdfReferenceCustomerID.Value = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["ReferenceCustomerID"].ToString();
                txtReferenceCustomerCode.Text = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["ReferenceCustomerCode"].ToString();
                txtReferenceCustomer.Text = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["ReferenceCustomer"].ToString();
                hdfIsGroupCustomer.Value = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["IsGroupCustomer"].ToString();
                hdfPreferenceFeedBackID.Value = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["PreferenceFeedBackID"].ToString();

                txtReferenceImpressionNo.Text = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["ReferenceJobEntryNo"].ToString();
                hdfReferenceJobEntryID.Value = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["ReferenceJobEntryID"].ToString();
                hdfReferenceJobEntryReferenceID.Value = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["ReferenceJobEntryReferenceID"].ToString();
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbThirdPartylab, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MThirdPartyLab, BL_Common.Common.Enum_ComboListType.Clt_Boundid, hdfOrganizationUnitID.Value);
                cmbThirdPartylab.SelectedValue = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["ThirdPartylabID"].ToString();
                //rupesh
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbApprovedBy, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MApprovedBy, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                cmbApprovedBy.SelectedValue = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["ApprovedByID"].ToString();
                chkIsDigitalCase.Checked = Convert.ToBoolean((Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["IsDigitalCase"]);
                if (chkIsDigitalCase.Checked == true)
                {
                    cmbApprovedBy.Enabled = true;
                }
                else
                {
                    // cmbApprovedBy.SelectedValue = "";
                    cmbApprovedBy.Enabled = true;
                }

                ViewState["ThirdPartyLab"] = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["ThirdPartylabID"].ToString();


                if (Convert.ToBoolean(hdfIsGroupCustomer.Value == "" ? false.ToString() : hdfIsGroupCustomer.Value) == false)
                {

                    txtReferenceCustomerCode.ReadOnly = true;
                    imgbtnReferenceCustomer.Enabled = false;
                    GetModuleWiseTeethNumberingSystem(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer), Convert.ToInt32(hdfCustomerID.Value));
                    grdTeethNumberFreshInformation.Columns[pconst_grdTeethNumberFreshInformation_ColIndex_RefPrice].Visible = false;

                }
                else
                {
                    txtReferenceCustomerCode.ReadOnly = false;
                    imgbtnReferenceCustomer.Enabled = true;
                    GetModuleWiseTeethNumberingSystem(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer), Convert.ToInt32(hdfReferenceCustomerID.Value));
                    grdTeethNumberFreshInformation.Columns[pconst_grdTeethNumberFreshInformation_ColIndex_RefPrice].Visible = true;
                }
                cmbJobTypeSoftwareSubComponent.SelectedValue = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["JobTypeSoftwareSubComponentID"].ToString();
                txtTransactionnumber.Text = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["Transactionnumber"].ToString();
                txtNumberingTypeDescription.Text = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["NumberingSystemDetail"].ToString();
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                cmbNumberingType.SelectedValue = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["NumberingSystemDetailID"].ToString();

                Set_Numbering_System_ViewState();
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnitCode.Enabled = false;
                cmbJobTypeSoftwareSubComponent.Enabled = false;
                cmbNumberingType.Enabled = false;
                Search_OtherDetail_Information(Convert.ToInt32(ViewState["JobEntryID"]), Convert.ToInt32(ViewState["ReferenceID"]), txtTransactionnumber.Text.Trim());
                SetTeethAndStageDetails(Convert.ToInt32(ViewState["JobEntryID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, chkFullAndFinal.Checked);
                ActivateRelatedButtons();
                // GetModuleWiseTeethNumberingSystem(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer), Convert.ToInt32(hdfCustomerID.Value));
                //*** Screen wise changes
                // 
                cmbCaseType.SelectedValue = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["CaseTypeID"].ToString();
                cmbCaseType.Enabled = false;
                cmbDigitalDentist.SelectedValue = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["DigitalDentistID"].ToString();

                chkIsImplantCompany.Checked = Convert.ToBoolean((Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["IsImplantCompany"]);
                chkRubberBase.Checked = Convert.ToBoolean((Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["chkRubberBase"]);
                chkAlginate.Checked = Convert.ToBoolean((Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["chkAlginate"]);

                txtImpressionPost.Text = Convert.ToString((Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["ImpressionPost"]);
                txtLabAnalog.Text = Convert.ToString((Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["LabAnalog"]);
                txtImplant.Text = Convert.ToString((Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["Implant"]);
                chkIsProductPriceChange.Checked = Convert.ToBoolean((Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["IsProductPriceChange"]);
                //chkIsProductPriceChange.Enabled = false;
                GetImplantCase(chkIsImplantCompany.Checked);

                if (cmbCaseType.SelectedValue == Convert.ToInt16(BL_Common.Common.Enum_CaseType.Digital).ToString()) //Digital
                {
                    cmbDigitalDentist.Enabled = true;
                }
                else
                {
                    cmbDigitalDentist.SelectedValue = "0";
                    cmbDigitalDentist.Enabled = false;
                }
                lblCreatedBy.Text = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModifyBy.Text = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();

                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord.Text = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows.Count.ToString();
                txtRecordTop.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord_Top.Text = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows.Count.ToString();

                hdfDeliveryBoyEMPID.Value = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["DB_EmployeeID"].ToString();
                txtDeliveryBoyEMPCode.Text = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["DB_EmployeeCode"].ToString();
                txtDeliveryBoyEMP.Text = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["DB_Employee"].ToString();

                chkchargeRedoCase.Checked = Convert.ToBoolean((Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["chargeRedoCase"]);
                cmbchargeRedoCase.SelectedValue = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["chargeRedoCaseID"].ToString();

                hdfCaseEntryNo.Value = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["CaseEntryNo"].ToString();
                hdfPreRxNo.Value = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["PreRxNo"].ToString();
                hdfIsCaseReceived.Value = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["IsCaseReceived"].ToString();

                if (hdfCaseEntryNo.Value != "")
                {
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.Search_CaseEntry_Details(hdfCaseEntryNo.Value, 1);

                    //lblScreenInformation.Text = "JOB ENTRY INFORMATION ( Customer Portal Entry )";
                    lblScreenInformation.Text = "JOB ENTRY INFORMATION ( Design Portal No. " + hdfCaseEntryNo.Value + ")";
                    if (SQL_MyDataSet_Detail_Information != null && SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count != 0)
                    {
                        if (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[0]["StatusID"].ToString() == "1010"
                            || SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[0]["StatusID"].ToString() == "1013")
                        {
                            btnApproveAndFPTUpload.Visible = true;
                            btnApproveAndFPTUpload_Top.Visible = true;
                            btnRejectAndQuery.Visible = true;
                            btnRejectAndQuery_Top.Visible = true;
                        }
                        else
                        {
                            btnApproveAndFPTUpload.Visible = false;
                            btnApproveAndFPTUpload_Top.Visible = false;
                            btnRejectAndQuery.Visible = false;
                            btnRejectAndQuery_Top.Visible = false;
                        }
                    }
                }
                else if (hdfPreRxNo.Value != "")
                {
                    lblScreenInformation.Text = "JOB ENTRY INFORMATION ( Pre-Rx No. " + hdfPreRxNo.Value + ")";
                }
                else
                {
                    lblScreenInformation.Text = "JOB ENTRY INFORMATION";
                }

                if (objLogin_Information.AllowChargeRedoCase)
                {
                    chkchargeRedoCase.Enabled = true;
                }
                else
                {
                    chkchargeRedoCase.Enabled = false;
                    cmbchargeRedoCase.Enabled = false;
                }
                chkchargeRedoCase_CheckedChanged(null, null);

                //if (Convert.ToBoolean((Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["JobDelivered"]) == true)
                //{
                //    btnSave.Enabled = true;
                //    btnSave_Top.Enabled = true;
                //}
                //else
                //{
                //    btnSave.Enabled = true;
                //    btnSave_Top.Enabled = true;

                //}
                if (Convert.ToBoolean((Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["JobDelivered"]) == true && objLogin_Information.LoginCompanyCode != "IDL")
                {
                    // rdtabJobEntryInformation.Tabs[1].Controls.e.Enabled = false;

                    //Neha
                    //pgvCustomerInformation.Enabled = false;
                    txtCustomerCode.Enabled = false;
                    imgCustomerCode.Enabled = false;
                    txtReferenceCustomerCode.Enabled = false;
                    imgbtnReferenceCustomer.Enabled = false;
                    txtBranchCode.Enabled = false;
                    imgbtnBranchCode.Enabled = false;
                    txtParentCustomerCode.Enabled = false;
                    imgParentCustomerCode.Enabled = false;
                    ////Neha
                    //if (objLogin_Information.LoginCompany == "Illusion")
                    //{
                    //    pgvCustomerInformation.Enabled = true;
                    //}
                }
                else
                {
                    //  pgvCustomerInformation.Enabled = true;
                    txtCustomerCode.Enabled = true;
                    imgCustomerCode.Enabled = true;
                    txtReferenceCustomerCode.Enabled = true;
                    imgbtnReferenceCustomer.Enabled = true;
                    txtBranchCode.Enabled = true;
                    imgbtnBranchCode.Enabled = true;
                    txtParentCustomerCode.Enabled = true;
                    imgParentCustomerCode.Enabled = true;
                }

                EnableControlsOnJobType(Convert.ToInt16(cmbJobTypeSoftwareSubComponent.SelectedValue));
                cmbCorrectionType.SelectedValue = Convert.ToInt32((Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["CorrectionTypeID"]).ToString();
                if (objLogin_Information.LoginCompanyCode == "IDL")
                {
                    bool varIsExist = false;
                    varIsExist = new BL_Common.Form_Common_Method().Check_PP_TJobEntry_AppliedCoupons(
                        Convert.ToInt32(ViewState["JobEntryID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["JobEntryID"].ToString()),
                        Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"].ToString()));
                    if (varIsExist)
                    {
                        txtCustomerCode.Enabled = false;
                        imgCustomerCode.Enabled = false;
                        grdTeethLeft.Enabled = false;
                        grdTeethRight.Enabled = false;
                    }
                    else
                    {
                        txtCustomerCode.Enabled = true;
                        imgCustomerCode.Enabled = true;
                        grdTeethLeft.Enabled = true;
                        grdTeethRight.Enabled = true;
                    }
                }

                if (Convert.ToBoolean((Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["IsJobOut"]) == true)
                {
                    chkFullAndFinal.Enabled = false;
                    btnGetDetail.Enabled = false;
                }
                else
                {
                    chkFullAndFinal.Enabled = true;
                    btnGetDetail.Enabled = true;
                }

                DataSet ds = new DataSet();  //add by rupesh on 06Dec2019
                ds = new BL_Common.Form_Common_Method().usp_Get_SystemConfi_Field_ByOU(Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value));
                if (ds.Tables[0].Rows.Count > 0)
                {
                    bool varDoNotAllowPastDateEntry = (bool)(ds.Tables[0].Rows[0]["AllowPastDateEntry"].ToString() == "" ? "0" : ds.Tables[0].Rows[0]["AllowPastDateEntry"]);
                    bool varDoNotAllowFutureDateEntry = (bool)(ds.Tables[0].Rows[0]["AllowFutureDateEntry"].ToString() == "" ? "0" : ds.Tables[0].Rows[0]["AllowFutureDateEntry"]);
                    if (varDoNotAllowPastDateEntry == true || varDoNotAllowFutureDateEntry == true)
                    {
                        dtpTransactiondate.Enabled = false;
                    }
                    else
                    {
                        dtpTransactiondate.Enabled = true;
                    }
                }

                chkIsProductPriceChange.Visible = true;


                DataSet dset = new DataSet();
                dset = new BL_Common.Form_Common_Method().usp_Get_SystemConfi_Field_ByOU(Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value));
                if (dset.Tables[0].Rows.Count > 0)
                {
                    bool varAllowCustomerChange = (bool)(ds.Tables[0].Rows[0]["AllowCustomerChange"].ToString() == "" ? "0" : ds.Tables[0].Rows[0]["AllowCustomerChange"]);
                    if (varAllowCustomerChange)
                    {
                        txtCustomerCode.Enabled = true;
                        imgCustomerCode.Enabled = true;
                        txtReferenceCustomerCode.Enabled = true;
                        imgbtnReferenceCustomer.Enabled = true;
                    }
                    else
                    {
                        txtCustomerCode.Enabled = false;
                        imgCustomerCode.Enabled = false;
                        txtReferenceCustomerCode.Enabled = false;
                        imgbtnReferenceCustomer.Enabled = false;
                    }
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        private void SetTeethAndStageDetails(int varJobEntryID, int varReferenceID, bool varOldJobEntry, bool IsFullAndFinal)
        {
            ViewState["Set_Edit_Delete_Column"] = true;
            Session[BL_Common.Common.Const_JobEntry_MultipleShade_Session] = null;
            //ViewState["PP_JobEntry_MultipleShadeDetail_Dataset"] = null;
            //Session[BL_Common.Common.Const_JobEntry_ToothPreference_Session] = null;
            Set_Grid_Value_From_DataSet(varJobEntryID, varReferenceID, false, varOldJobEntry);
            Search_ToothDetail_Information(varJobEntryID, varReferenceID, varOldJobEntry);
            ClearControls(false);
            grdTeethNumberFreshInformation.Rebind();
            Session["ShadeIDs"] = varShadePreference;
            Session["JobPreferenceID"] = varTeethstructure;

            if (ViewState["PP_TJobEntryProductStageDetail_DataSet"] != null)
                (ViewState["PP_TJobEntryProductStageDetail_DataSet"] as DataSet).Tables[0].Rows.Clear();

            if (IsFullAndFinal == false)
            {
                Set_Grid_Value_From_DataSet_StageInformation(varJobEntryID, varReferenceID, 0, 0, 0, false, varOldJobEntry);
            }
            SetInitialProductDetail(varJobEntryID, varReferenceID);
            if (ViewState["PP_TJobEntryProductStageDetail_DataSet"] != null)
            {
                grdFreshStageInfo.DataSource = (ViewState["PP_TJobEntryProductStageDetail_DataSet"] as DataSet).Tables[0].Select("ProductID = " + ViewState["ProductID"] + " and JobDesignID= " + ViewState["JobDesignID"]);
                grdFreshStageInfo.DataBind();
            }
            imgbtnAdd.Enabled = true;
            grdFreshStageInfo.Enabled = true;
            grdShadeLeft.Enabled = true;
            grdShadeRight.Enabled = true;
            grdTeethLeft.Enabled = true;
            grdTeethRight.Enabled = true;
            //  grdTeethNumberFreshInformation.Enabled = true;
        }

        private void SetInitialProductDetail(int varJobEntryID, int varJobEntryReferenceID)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            SQL_MyDataSet_Detail_Information = (ViewState["PP_TJobEntryProductDetail_DataSet"] as DataSet).Copy();
            if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
            {
                SetControlValueFromDetailDataset(Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[0][pconst_grdTeethNumberFreshInformation_ProductID]), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[0][pconst_grdTeethNumberFreshInformation_JobDesignID]));
                Set_OtherDetail_Dataset();
                ViewState["ProcessPlanID"] = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0][pconst_grdTeethNumberFreshInformation_ProcessPlanID];
                ViewState["ProductID"] = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0][pconst_grdTeethNumberFreshInformation_ProductID];
                ViewState["JobDesignID"] = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0][pconst_grdTeethNumberFreshInformation_JobDesignID];
                ViewState["hdfSharedRequiredID"] = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0][pconst_grdTeethNumberFreshInformation_RequiredShade];

                if (Convert.ToInt16(cmbJobTypeSoftwareSubComponent.SelectedValue) != Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Redo) && Convert.ToInt16(cmbJobTypeSoftwareSubComponent.SelectedValue) != Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Correction))
                {
                    // EnableDesableTeethStructureControls(BL_Common.Form_Common_Method.JobEntry_ProcessStarted(varJobEntryID, varJobEntryReferenceID, Convert.ToInt32(ViewState["ProductID"].ToString()), Convert.ToInt32(ViewState["JobDesignID"])));
                }
                if (Convert.ToInt16(cmbJobTypeSoftwareSubComponent.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Correction))
                {
                    lnkbtnProcess.Visible = true;

                }
                else
                {
                    lnkbtnProcess.Visible = false;
                }
                SetMultipleShadeIndication(Convert.ToInt32(ViewState["ProductID"]), Convert.ToInt32(ViewState["JobDesignID"]));
                SetMultipleToothPreferenceDetailIndication(Convert.ToInt32(ViewState["ProductID"]), Convert.ToInt32(ViewState["JobDesignID"]));//**
                if (ViewState["ProductID"].ToString() != "" && ViewState["JobDesignID"].ToString() != "" && hdfPreferenceFeedBackID.Value != "" && hdfPreferenceFeedBackID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType && hdfCustomerID.Value != "")
                {
                    Search_JobPreferenceDetail_Information(
                    Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"].ToString()),
                    Convert.ToInt32(ViewState["JobEntryID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["JobEntryID"].ToString()),
                    Convert.ToInt32(ViewState["ProductID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ProductID"].ToString()),
                    Convert.ToInt32(ViewState["JobDesignID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["JobDesignID"].ToString()),
                    Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value));
                }
            }
        }

        private void SetGridNumberOfTeeth()
        {
            DataSet SQL_MyDataSet_ProductDetail_Information = new DataSet();
            DataSet SQL_MyDataSet_TeethDetail_Information = new DataSet();
            DataSet SQL_MyDataSet_ToothPreferenceDetail_Information = new DataSet();
            SQL_MyDataSet_ProductDetail_Information = (DataSet)ViewState["PP_TJobEntryProductDetail_DataSet"];
            SQL_MyDataSet_TeethDetail_Information = (DataSet)ViewState["PP_TJobEntry_TeethDetail_DataSet"];
            //**SQL_MyDataSet_ToothPreferenceDetail_Information = (DataSet)Session[BL_Common.Common.Const_JobEntry_ToothPreference_Session];
            DataRow[] dr;
            DataRow[] dr1;
            for (int i = 0; i < SQL_MyDataSet_ProductDetail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows.Count; i++)
            {
                string varSelectedTeeth = "";
                string varSelectedTeethSequenceID = "";
                dr = SQL_MyDataSet_TeethDetail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Select("ProductID = " + SQL_MyDataSet_ProductDetail_Information.Tables[0].Rows[i][pconst_grdTeethNumberFreshInformation_ProductID].ToString() + " and JobDesignID = " + SQL_MyDataSet_ProductDetail_Information.Tables[0].Rows[i][pconst_grdTeethNumberFreshInformation_JobDesignID].ToString());
                dr1 = SQL_MyDataSet_ToothPreferenceDetail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Select("ProductID = " + SQL_MyDataSet_ProductDetail_Information.Tables[0].Rows[i][pconst_grdTeethNumberFreshInformation_ProductID].ToString() + " and JobDesignID = " + SQL_MyDataSet_ProductDetail_Information.Tables[0].Rows[i][pconst_grdTeethNumberFreshInformation_JobDesignID].ToString());
                if (dr.Length > 0)
                {
                    for (int j = 0; j < dr.Length; j++)
                    {

                        if (Convert.ToInt32(dr[j][pconst_ToothNumberSequenceID]) <= 16)
                        {
                            varSelectedTeeth = varSelectedTeeth + "," + grdTeethLeft.Columns[Convert.ToInt32(dr[j][pconst_ToothNumberSequenceID]) - 1].HeaderText;//(FindControl(pconst_Lable + dr[j][pconst_ToothNumberSequenceID]) as Label).Text; //dr[j][pconst_ToothNumberSequenceID];
                            varSelectedTeethSequenceID = varSelectedTeethSequenceID + "," + dr[j][pconst_ToothNumberSequenceID].ToString();
                        }
                        else
                        {
                            varSelectedTeethSequenceID = varSelectedTeethSequenceID + "," + dr[j][pconst_ToothNumberSequenceID].ToString();
                            varSelectedTeeth = varSelectedTeeth + "," + grdTeethRight.Columns[Convert.ToInt32(dr[j][pconst_ToothNumberSequenceID]) - 17].HeaderText;//(FindControl(pconst_Lable + dr[j][pconst_ToothNumberSequenceID]) as Label).Text; //dr[j][pconst_ToothNumberSequenceID];
                        }
                    }

                    SQL_MyDataSet_ProductDetail_Information.Tables[0].Rows[i][pconst_grdTeethNumberFreshInformation_SelectedToothNumber] = varSelectedTeeth.Substring(1);
                    SQL_MyDataSet_ProductDetail_Information.Tables[0].Rows[i][pconst_grdTeethNumberFreshInformation_ToothNumberSequenceID] = varSelectedTeethSequenceID.Substring(1);
                }
            }
            ViewState["PP_TJobEntryProductDetail_DataSet"] = SQL_MyDataSet_ProductDetail_Information;
        }

        #region Update_Into_DataSet

        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (Session["PP_TJobEntry_DataSet"] as DataSet);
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


                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["ParentCustomerID"] = Convert.ToInt32(hdfParentCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentCustomerID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["ParentCustomerCode"] = txtParentCustomerCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["ParentCustomer"] = txtParentDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["CustomerID"] = Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["CustomerCode"] = txtCustomerCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["Customer"] = txtCustomerDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["BranchID"] = Convert.ToInt32(hdfBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBranchID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["BranchCode"] = txtBranchCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["Branch"] = txtBranch.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["IncomingAWBNo"] = txtIncomingCourierAWBNo.Text.Trim();
                //Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["IncomingAWBNo"] = txtOutgoingCourierAWBNo.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["CourierID"] = Convert.ToInt32(hdfCourierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCourierID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["CourierCode"] = txtIncomingCourierCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["Courier"] = txtIncomingCourierName.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemarks.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["ShadeGuideID"] = hdfShadeGuide.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["ShadeGuideCode"] = txtShadeGuideCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["ShadeGuide"] = txtShadeGuide.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"] = hdfOrganizationUnitID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["OrganizationUnit"] = txtOrganizationUnit.Text;
                //Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["InvoiceGenerated"] = chkInvoiceGenerated.Checked;

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["EmergencyJob"] = rbUrgentCase.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["OneDayRush"] = rbOneDyRus.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["TwoDayRush"] = rbTwoDyRus.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["OneDayExtra"] = rbOnedayExtra.Checked;

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["BadJobEntry"] = chkBadImpression.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["BadReasionCode"] = txtBadReasonCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["BadReasion"] = txtBadReasonDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["BadReasionID"] = hdfBadReason.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBadReason.Value;
                //Added by sudhir
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["chkLabRedo"] = chkLabRedo.Checked;
                if (chkLabRedo.Checked)
                {
                    txtLabRedo.Enabled = true;
                    imgbtnLabRedoReason.Enabled = true;
                    txtLabRedo.ReadOnly = false;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["LabRedo"] = txtLabRedo.Text.Trim();
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["LabRedoDescription"] = txtLabRedoDescription.Text.Trim();
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["LabRedoReasonID"] = hdfLabRedoReasonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfLabRedoReasonID.Value;
                }
                else
                {
                    txtLabRedo.Text = "";
                    txtLabRedoDescription.Text = "";
                    txtLabRedo.Enabled = false;
                    imgbtnLabRedoReason.Enabled = false;
                    txtLabRedo.ReadOnly = true;
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["chkDoctorRedo"] = chkDoctorRedo.Checked;
                if (chkDoctorRedo.Checked)
                {
                    txtDoctorRedo.Enabled = true;
                    imgbtnDoctorRedoReason.Enabled = true;
                    txtDoctorRedo.ReadOnly = false;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["DoctorRedo"] = txtDoctorRedo.Text.Trim();
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["DoctorRedoDescription"] = txtDoctorRedoDescription.Text.Trim();
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["DoctorRedoReasonID"] = hdfDoctorRedoReasonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDoctorRedoReasonID.Value;
                }
                else
                {
                    txtDoctorRedo.Text = "";
                    txtDoctorRedoDescription.Text = "";
                    txtDoctorRedo.Enabled = false;
                    imgbtnDoctorRedoReason.Enabled = false;
                    txtDoctorRedo.ReadOnly = true;
                }


                //
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["RedoReasionCode"] = txtRedoReasonCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["RedoAttempt"] = cmbRedoAttempt.SelectedValue;

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["RedoReasion"] = txtRedoReasonDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["RedoReasionID"] = hdfRedoReason.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRedoReason.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["CorrectionReasionCode"] = txtCorrectionReasonCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["CorrectionReasion"] = txtCorrectionReasonDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["CorrectionReasionID"] = hdfCorrectionReason.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCorrectionReason.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["ReferenceJobEntryNo"] = txtReferenceImpressionNo.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["ThirdPartylabID"] = cmbThirdPartylab.SelectedValue;
                //rupesh
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["ApprovedByID"] = cmbApprovedBy.SelectedValue;



                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["JobEntryLocationID"] = cmbJobEntryLocation.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["AttentionID"] = cmbAttention.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["IsDigitalCase"] = chkIsDigitalCase.Checked;

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["ReferenceCustomerID"] = hdfReferenceCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceCustomerID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["ReferenceCustomerCode"] = txtReferenceCustomerCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["ReferenceCustomer"] = txtReferenceCustomer.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["PreferenceFeedBackID"] = hdfPreferenceFeedBackID.Value;

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["ReferenceJobEntryID"] = hdfReferenceJobEntryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceJobEntryID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["ReferenceJobEntryReferenceID"] = hdfReferenceJobEntryReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceJobEntryReferenceID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["FullAndFinal"] = chkFullAndFinal.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["Doctor"] = txtDoctorCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["DoctorID"] = hdfDoctorID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDoctorID.Value;

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["DigitalDentistID"] = cmbDigitalDentist.SelectedValue;


                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["IsImplantCompany"] = chkIsImplantCompany.Checked; //Dhikiyon
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["chkRubberBase"] = chkRubberBase.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["chkAlginate"] = chkAlginate.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["ImpressionPost"] = txtImpressionPost.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["LabAnalog"] = txtLabAnalog.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["Implant"] = txtImplant.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["IsProductPriceChange"] = chkIsProductPriceChange.Checked; //Dhikiyon

                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["PP_TJobEntry_DataSet"] = Sql_MyDataSet;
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

                hdfCorrectionReason.Value = "";//add by rupesh 23oct2020
                ViewState["JobEntryID"] = 0;
                ViewState["ReferenceID"] = 0;
                ViewState["ThirdPartyLab"] = "0";
                txtTransactionnumber.Text = "";
                dtpTransactiondate.Clear();
                txtReferenceEntryNo.Text = "";
                ViewState["CaseType"] = 0;
                dtpEntryDate.Clear();
                txtPatient.Text = "";
                rblistGender.SelectedIndex = -1;
                dtpExpectedDeliveryDate.Clear();
                dtpExpectedDeliveryDate1.Clear();
                txtIncomingCourierAWBNo.Text = "";
                hdfCourierID.Value = "";
                txtOutgoingCourierCode.Text = "";
                txtOutgoingCourierName.Text = "";
                txtRemarks.Text = "";
                hdfShadeGuide.Value = "";
                txtShadeGuideCode.Text = "";
                txtShadeGuide.Text = "";
                cmbNumberingType.Enabled = true;
                txtNumberingTypeDescription.Text = "";
                cmbJobTypeSoftwareSubComponent.Enabled = true;
                lblCorrectionReason.Font.Bold = false;
                lblReferenceImpressionNo.Font.Bold = false;
                lblRedoReasonCode.Font.Bold = false;
                lnkbtnProcess.Visible = false;

                ViewState["ImplantEntry"] = false;
                txtTransactionnumber.Enabled = true;
                imgbtnImpressionCode.Enabled = true;

                txtProduct.Text = "";
                txtProductCode.Text = "";
                hdfProductID.Value = "";
                txtJobDesign.Text = "";
                hdfRedoReason.Value = "";

                txtJobDesignCode.Text = "";
                hdfJobDesign.Value = "";
                hdfPreferenceFeedBackID.Value = "";
                txtTeethNumber_Input.Text = "";
                ViewState["JobType_Old"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                ViewState["CheckValidation"] = true;
                ViewState["CaseEntryID"] = 0;
                chkIsImplantCompany.Checked = false;
                chkRubberBase.Checked = false;
                chkAlginate.Checked = false;
                chkIsProductPriceChange.Checked = false;
                GetImplantCase(chkIsImplantCompany.Checked);

                txtImplant.Text = "";
                txtLabAnalog.Text = "";
                txtImpressionPost.Text = "";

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
                txtIncomingCourierCode.Text = "";
                txtIncomingCourierName.Text = "";
                //chkInvoiceGenerated.Checked = false;
                chkDesignWiseStage.Checked = false;
                rbUrgentCase.Checked = false;
                rbOneDyRus.Checked = false;
                rbTwoDyRus.Checked = false;
                rbOnedayExtra.Checked = false;
                txtDoctorCode.Text = "";
                hdfDoctorID.Value = "";
                chkFullAndFinal.Checked = false;
                // txtInvoiceBalance.Text = "";
                // txtInvoiceValue.Text = "";
                chkBadImpression.Checked = false;
                txtBadReasonCode.ReadOnly = true;
                imgbtnBadReasonCode.Enabled = false;

                chkRubberBase.Enabled = false;
                chkAlginate.Enabled = false;

                //Added by sudhir
                chkLabRedo.Checked = false;
                txtLabRedo.ReadOnly = true;
                txtLabRedo.Text = "";
                txtLabRedoDescription.Text = "";
                imgbtnLabRedoReason.Enabled = false;

                chkDoctorRedo.Checked = false;
                txtDoctorRedo.ReadOnly = true;
                txtDoctorRedo.Text = "";
                txtDoctorRedoDescription.Text = "";
                imgbtnDoctorRedoReason.Enabled = false;

                //
                txtBadReasonCode.Text = "";

                chkRubberBase.Checked = false;
                chkAlginate.Checked = false;

                chkRubberBase.Enabled = true;
                chkAlginate.Enabled = true;

                txtBadReasonDescription.Text = "";
                txtRedoReasonCode.ReadOnly = true;
                imgbtnRedoReasonCode.Enabled = false;
                txtCorrectionReasonCode.ReadOnly = false;
                imgbtnCorrectionReasonCode.Enabled = false;
                txtRedoReasonCode.Text = "";

                cmbRedoAttempt.Enabled = false;
                cmbRedoAttempt.SelectedValue = "0";

                cmbCorrectionType.Enabled = false;
                cmbCorrectionType.SelectedValue = "0";

                txtRedoReasonDescription.Text = "";
                txtCorrectionReasonCode.Text = "";
                txtCorrectionReasonDescription.Text = "";
                txtReferenceImpressionNo.Text = "";
                hdfReferenceJobEntryID.Value = "";
                hdfReferenceJobEntryReferenceID.Value = "";
                txtReferenceImpressionNo.Text = "";
                cmbThirdPartylab.SelectedValue = "";
                //cmbThirdPartylab.Items.Clear();
                chkIsDigitalCase.Checked = false;
                cmbApprovedBy.SelectedValue = "";
                cmbAttention.SelectedValue = "";
                //cmbJobEntryLocation.SelectedValue = "0";
                //  cmbApprovedBy.Enabled = false;
                //cmbApprovedBy.Items.Clear();
                hdfEffectiveFrom.Value = "";
                hdfEffectiveTo.Value = "";
                imgbtnAdd.Enabled = true;
                grdShadeLeft.Enabled = true;
                grdShadeRight.Enabled = true;
                grdTeethLeft.Enabled = true;
                grdTeethRight.Enabled = true;
                txtProductCode.Enabled = true;
                txtJobDesignCode.Enabled = true;
                chkDesignWiseStage.Enabled = true;
                hdfIsGroupCustomer.Value = "";
                hdfParentCustomerID.Value = "";
                txtParentCustomerCode.Text = "";
                txtParentDescription.Text = "";
                hdfBranchID.Value = "";
                txtBranchCode.Text = "";
                txtBranch.Text = "";
                hdfReferenceCustomerID.Value = "";
                txtReferenceCustomerCode.Text = "";
                txtReferenceCustomer.Text = "";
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

                //Neha
                txtCustomerCode.Enabled = true;
                imgCustomerCode.Enabled = true;
                txtReferenceCustomerCode.Enabled = true;
                imgbtnReferenceCustomer.Enabled = true;
                txtBranchCode.Enabled = true;
                imgbtnBranchCode.Enabled = true;
                txtParentCustomerCode.Enabled = true;
                imgParentCustomerCode.Enabled = true;
                txtPatient.Enabled = true;
                txtDoctorCode.Enabled = true;
                txtProductCode.Enabled = true;
                imgbtnProductCode.Enabled = true;
                chkDesignWiseStage.Enabled = true;
                txtJobDesignCode.Enabled = true;
                imgbtnJobDesignCode.Enabled = true;
                chkFullAndFinal.Enabled = true;
                btnGetDetail.Enabled = true;
                txtCouponCode.Text = "";
                chkIsProductChange.Checked = false;
                chkIsProductPriceChange.Enabled = true;
                chkchargeRedoCase.Checked = false;
                cmbchargeRedoCase.SelectedValue = "";

                ViewState["chargeRedoCase"] = false;
                ViewState["chargeRedoCasePer"] = 0;

                hdfDeliveryBoyEMPID.Value = "";
                txtDeliveryBoyEMPCode.Text = "";
                txtDeliveryBoyEMP.Text = "";
                hdfCaseEntryNo.Value = "";
                hdfPreRxNo.Value = "";
                hdfIsCaseReceived.Value = "";
                ClearLable();
                grdFreshStageInfo.Enabled = true;
                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Value_In_Controls();

                    if (Convert.ToBoolean(hdfIsGroupCustomer.Value == "" ? false.ToString() : hdfIsGroupCustomer.Value) == false)
                    {
                        hdfCustomerID.Value = "";
                        txtCustomerCode.Text = "";
                        txtCustomerDescription.Text = "";
                    }
                }
                else
                {
                    cmbJobTypeSoftwareSubComponent.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    txtNumberingTypeDescription.Text = "";
                    hdfCustomerID.Value = "";
                    txtCustomerCode.Text = "";
                    txtCustomerDescription.Text = "";
                }
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session[BL_Common.Common.Const_JobEntry_MultipleShade_Session] = null;
                Session[BL_Common.Common.Const_JobEntry_ToothPreference_Session] = null;
                Session["PP_TJobEntry_DataAdapter"] = null;
                Session["PP_TJobEntry_DataSet"] = null;
                Session["ShadeIDs"] = null;
                Session["JobPreferenceID"] = null;
                ViewState["SetReadOnlyColumn_grdShadeLeft"] = true;
                ViewState["SetReadOnlyColumn_grdTeethLeft"] = true;
                ViewState["SetReadOnlyColumn_grdTeethRight"] = true;
                ViewState["SetReadOnlyColumn_grdShadeRight"] = true;
                DesableAllTeeth();
                AddShadesAttribute(false);
                BL_Common.Grid_Common_Function.Clear_Grid(grdTeethNumberFreshInformation);
                lnkbtnScanDocument.Enabled = false;
                lnkbtnApplyCoupons.Enabled = false;
                lnkbtnReminderForMaterial.Enabled = false;
                lnkbtnReasonAndComments.Enabled = false;
                lnkbtnSupplierWarrantyInformation.Enabled = false;//srinivas
                ViewState["PP_JobEntry_MultipleShadeDetail_Dataset"] = null;
                (Session[BL_Common.Common.Const_JobEntry_ToothPreference_Session]) = null;
                if (ViewState["PP_TJobEntryProductDetail_DataSet"] != null)
                {
                    (ViewState["PP_TJobEntryProductDetail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                    (ViewState["PP_TJobEntryProductDetail_DataSet_Original"] as DataSet).Tables[0].Rows.Clear();
                    grdTeethNumberFreshInformation.DataSource = (ViewState["PP_TJobEntryProductDetail_DataSet"] as DataSet).Copy();
                    grdTeethNumberFreshInformation.DataBind();
                }
                if (ViewState["PP_TJobEntry_TeethDetail_DataSet"] != null)
                {
                    (ViewState["PP_TJobEntry_TeethDetail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                }
                if (Session[BL_Common.Common.Const_JobEntry_ToothPreference_Session] != null)
                {
                    (Session[BL_Common.Common.Const_JobEntry_ToothPreference_Session] as DataSet).Tables[0].Rows.Clear();
                }

                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdProcessDetail);
                ViewState["ProcessDetail"] = SQL_MyDataSet_Detail_Information;

                (ViewState["PP_TJobEntryProductStageDetail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                grdFreshStageInfo.Rebind();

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
                //rdtabProductInfo.Tabs[0].Selected = true;
                //rdtabProductInfo.Tabs[0].Focus();
                rdmulpageJobEntryInformation.SelectedIndex = 0;
                // rdmulProductInfo.SelectedIndex = 0;

                ClearOtherDetails();
                ViewStateOtherInfo = null;
                cmbDigitalDentist.SelectedValue = "0";
                dtpStartDate.SelectedDate = null;
                if (cmbCaseType.SelectedValue == Convert.ToInt16(BL_Common.Common.Enum_CaseType.Digital).ToString()) //Digital
                {
                    cmbDigitalDentist.Enabled = true;
                }
                else
                {
                    cmbDigitalDentist.SelectedValue = "0";
                    cmbDigitalDentist.Enabled = false;
                }
                dtpEndDate.SelectedDate = null;
                pgvCustomerInformation.Enabled = true;
                dtpTransactiondate.Enabled = true;
                //btnSave.Enabled = true;
                //btnSave_Top.Enabled = true;

                lblScreenInformation.Text = "JOB ENTRY INFORMATION";

                btnSave.Enabled = Convert.ToBoolean((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Update]["Hasprivilege"]);
                btnSave_Top.Enabled = Convert.ToBoolean((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Update]["Hasprivilege"]);

                btnApproveAndFPTUpload.Visible = false;
                btnApproveAndFPTUpload_Top.Visible = false;
                btnRejectAndQuery.Visible = false;
                btnRejectAndQuery_Top.Visible = false;
                cmbTimePart.SelectedValue = "0";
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
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbThirdPartylab, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MThirdPartyLab, BL_Common.Common.Enum_ComboListType.Clt_Boundid, hdfOrganizationUnitID.Value);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbRedoAttempt, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.For_Number, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbApprovedBy, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MApprovedBy, BL_Common.Common.Enum_ComboListType.Clt_Boundid);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbJobEntryLocation, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_JobEntryLocation, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAttention, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_Attention, BL_Common.Common.Enum_ComboListType.Clt_Boundid);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCaseType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_CaseType, BL_Common.Common.Enum_ComboListType.Clt_Boundid);


            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDigitalDentist, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_pp_Digital_Dentist, BL_Common.Common.Enum_ComboListType.Clt_Boundid);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCorrectionType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_CorrectionType, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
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
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbThirdPartylab, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MThirdPartyLab, BL_Common.Common.Enum_ComboListType.Clt_Boundid, hdfOrganizationUnitID.Value);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbApprovedBy, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MApprovedBy, BL_Common.Common.Enum_ComboListType.Clt_Boundid);

                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Set_Numbering_System_ViewState();
                }
            }
            else
            {
                cmbThirdPartylab.Items.Clear();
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
            SQL_MyDataTable_ToothDetail_Information.Columns.Add(pconst_grdTeethNumberFreshInformation_ProductID);
            SQL_MyDataTable_ToothDetail_Information.Columns.Add(pconst_grdTeethNumberFreshInformation_RequiredShade);
            SQL_MyDataTable_ToothDetail_Information.Columns.Add("ToothPreferenceDetailID");
            SQL_MyDataTable_ToothDetail_Information.Columns.Add("FeedBackDetailID");
            SQL_MyDataTable_ToothDetail_Information.Columns.Add("QuestionChoicesID");
            SQL_MyDataTable_ToothDetail_Information.Columns.Add("DescriptiveAnswer");
            //SQL_MyDataTable_ToothDetail_Information.Columns.Add("TeethstructureID");
            //SQL_MyDataTable_ToothDetail_Information.Columns.Add("TeethstructureID_old");
            //SQL_MyDataTable_ToothDetail_Information.Columns.Add("Code");
            //SQL_MyDataTable_ToothDetail_Information.Columns.Add("Description");
            SQL_MyDataTable_ToothDetail_Information.Columns.Add("ModuleID");
            SQL_MyDataSet_ToothDetail_Information.Tables.Add(SQL_MyDataTable_ToothDetail_Information);

            ViewState["PP_TJobEntry_TeethDetail_DataSet"] = SQL_MyDataSet_ToothDetail_Information;
            (Session[BL_Common.Common.Const_JobEntry_ToothPreference_Session]) = SQL_MyDataSet_ToothDetail_Information;

        }



        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, txtTransactionnumber, txtTransactionnumber.ID, imgbtnImpressionCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnitCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MShadeGuide, txtShadeGuideCode, txtShadeGuideCode.ID, imgbtnShadeGuideCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtParentCustomerCode, txtParentCustomerCode.ID, imgParentCustomerCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgCustomerCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, txtProductCode, txtProductCode.ID, imgbtnProductCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobDesign, txtJobDesignCode, txtJobDesignCode.ID, imgbtnJobDesignCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MReason, txtBadReasonCode, txtBadReasonCode.ID, imgbtnBadReasonCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MReason, txtRedoReasonCode, txtRedoReasonCode.ID, imgbtnRedoReasonCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MReason, txtCorrectionReasonCode, txtCorrectionReasonCode.ID, imgbtnCorrectionReasonCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, txtReferenceImpressionNo, txtReferenceImpressionNo.ID, imgbtnReferenceImpressionNo.ID, "", 0, "");



            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, txtIncomingCourierCode, txtIncomingCourierCode.ID, imgbtnIncomingCourierCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtReferenceCustomerCode, txtReferenceCustomerCode.ID, imgbtnReferenceCustomer.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtBranchCode, txtBranchCode.ID, imgbtnBranchCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtDoctorCode, txtDoctorCode.ID, imgbtnDoctor.ID, "", 0, "");
            //sudhir
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MReason, txtLabRedo, txtLabRedo.ID, imgbtnLabRedoReason.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MReason, txtDoctorRedo, txtDoctorRedo.ID, imgbtnDoctorRedoReason.ID, "", 0, "");
            //            
            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, hlnkHelp);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "CheckScanner", "CheckScanner();", true);

            if (!Page.IsPostBack)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_TJobEntry_Screen_Initial_Information"] = SQL_MyScreenInitialInformation_DataSet;
                    Set_Validator_Error_Message();
                    ViewState["ImplantEntry"] = false;
                    ViewState["CaseEntryID"] = 0;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["ProcessPlanID"] = 0;
                    ViewState["ProductID"] = 0;
                    ViewState["JobDesignID"] = 0;
                    Session["ShadeIDs"] = varShadePreference;
                    Session["JobPreferenceID"] = varTeethstructure;
                    ViewState["AutomaticNumberingSystem"] = false;
                    ViewState["JobEntryID"] = 0;
                    ViewState["ReferenceID"] = 0;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["SetReadOnlyColumn_grdShadeLeft"] = true;
                    ViewState["SetReadOnlyColumn_grdTeethLeft"] = true;
                    ViewState["SetReadOnlyColumn_grdTeethRight"] = true;
                    ViewState["SetReadOnlyColumn_grdShadeRight"] = true;
                    ViewState["ConfirmationPostBack_Product"] = false;
                    ViewState["ConfirmationPostBack_JobDesign"] = false;
                    ViewState["oldImpressionNo_Confirmation"] = false;
                    ViewState["OrganizationMapping_Edit_Row"] = true;
                    ViewState["CheckValidation"] = true;
                    ViewState["ThirdPartyLab"] = "0";
                    ViewState["CaseType"] = 0;
                    ViewState["chargeRedoCase"] = false;
                    ViewState["chargeRedoCasePer"] = 0;
                    hdfPreRxNo.Value = "";
                    hdfIsCaseReceived.Value = "";
                    chkIsProductPriceChange.Visible = false;
                    //cmbApprovedBy.Enabled = false;
                    BL_Common.Form_Common_Method.ActivateTab(rdtabJobEntryInformation);
                    Set_Atribute_For_Search_Component_And_Link_Window();

                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["JobEntryID"]), Convert.ToInt32(ViewState["ReferenceID"]), true, false);
                    Set_Grid_Value_From_DataSet_StageInformation(Convert.ToInt32(ViewState["JobEntryID"]), Convert.ToInt32(ViewState["ReferenceID"]), 0, 0, 0, true, false);

                    ViewState["ProcessDetail_Select"] = true;
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdProcessDetail);
                    ViewState["ProcessDetail"] = SQL_MyDataSet_Detail_Information;


                    CreateNewEmptyDataSet();
                    Set_Default_Value_In_Controls();
                    Set_Operation_Button();
                    Fill_Combo();

                    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                    {
                        grdTeethNumberFreshInformation.Columns[pconst_grdTeethNumberFreshInformation_ColIndex_Remark1].Visible = true;
                    }
                    else
                    {
                        grdTeethNumberFreshInformation.Columns[pconst_grdTeethNumberFreshInformation_ColIndex_Remark1].Visible = false;
                    }


                    cmbJobTypeSoftwareSubComponent.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry);
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    rdtabJobEntryInformation.Tabs[0].Focus();
                    Session[BL_Common.Common.Const_JobEntry_MultipleShade_Session] = null;
                    Session[BL_Common.Common.Const_JobEntry_ToothPreference_Session] = null;
                    ViewState["PP_JobEntry_MultipleShadeDetail_Dataset"] = null;
                    if (objLogin_Information.LoginRoleTypeID == (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionnumber);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    }

                    if (!String.IsNullOrEmpty(Request.QueryString["ImpressionNo"]))
                    {
                        txtTransactionnumber.Text = Request.QueryString["ImpressionNo"].ToString();
                        if (txtTransactionnumber.Text == "...")
                        {
                            txtTransactionnumber.Text = "";
                        }
                        if (!String.IsNullOrEmpty(Request.QueryString["PreRxNo"]))
                        {
                            hdfPreRxNo.Value = Request.QueryString["PreRxNo"].ToString();
                            txtDeliveryBoyEMPCode.Text = Request.QueryString["DBEmployeeCode"].ToString();
                            if (txtDeliveryBoyEMPCode.Text != "")
                            {
                                txtDeliveryBoyEMPCode_TextChanged(null, null);
                            }
                            lblScreenInformation.Text = "JOB ENTRY INFORMATION ( Pre-Rx No. " + hdfPreRxNo.Value + ")";
                        }

                        if (!String.IsNullOrEmpty(Request.QueryString["CaseEntryNo"]))
                        {
                            hdfCaseEntryNo.Value = Request.QueryString["CaseEntryNo"].ToString();
                            if (objLogin_Information.LoginOrganizationUnitID == 0)
                            {
                                txtOrganizationUnitCode.Text = Request.QueryString["OrganizationUnitCode"].ToString();
                                txtOrganizationUnitCode__TextChanged(null, null);
                            }
                            get_CaseEntry_Details(hdfCaseEntryNo.Value);
                            lblScreenInformation.Text = "JOB ENTRY INFORMATION ( Design Portal No. " + hdfCaseEntryNo.Value + ")";
                        }

                        if (txtTransactionnumber.Text != "")
                        {
                            ViewState["Search_From_TextChange"] = true;
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "LoadImpression", "$(document).ready(function () {$('#" + btnSearch.UniqueID + "').click();});", true);
                        }
                        //btnRefresh_Click(sender, e);
                    }
                    else
                    {
                        lblScreenInformation.Text = "JOB ENTRY INFORMATION";
                    }

                    if (objLogin_Information.AllowChargeRedoCase)
                    {
                        if (Convert.ToInt16(cmbJobTypeSoftwareSubComponent.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_New))
                        {
                            chkchargeRedoCase.Enabled = true;
                        }
                    }
                    else
                    {
                        chkchargeRedoCase.Enabled = false;
                    }
                    chkchargeRedoCase_CheckedChanged(null, null);

                    //French Language - 24/10/2017
                    if (Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IsFrench"]) == true)
                        BL_Common.Form_Common_Method.Set_Screen_Control_Text(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmTJobEntry);

                    cmbCaseType_SelectedIndexChanged(null, null);
                    Get_Cookies();
                    if (Convert.ToBoolean(ViewState["ImplantEntry"]) == false)
                    {
                        GetImplantCase(false);
                    }
                    // BL_Common.Form_Common_Method.InsertPageContolLableInMultiLanguage(frmTJobEntry, 3036, 4, "", "labguru", "Common_I18N_New", 0);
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
            if (hdfShadeGuide.Value == "")
            {
                ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                rdmulpageJobEntryInformation.SelectedIndex = 0;
                rdtabJobEntryInformation.SelectedIndex = 0;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShadeGuideCode);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            if (txtPatient.Text.Trim() == "")
            {
                ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                rdmulpageJobEntryInformation.SelectedIndex = 1;
                rdtabJobEntryInformation.SelectedIndex = 1;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatient);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            if (hdfCustomerID.Value == "")
            {
                ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                rdmulpageJobEntryInformation.SelectedIndex = 1;
                rdtabJobEntryInformation.SelectedIndex = 1;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            if (hdfReferenceCustomerID.Value == "")
            {
                ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                rdmulpageJobEntryInformation.SelectedIndex = 1;
                rdtabJobEntryInformation.SelectedIndex = 1;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceCustomerCode);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            if (chkFullAndFinal.Checked == true && dtpExpectedDeliveryDate.SelectedDate == null)
            {
                ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                rdmulpageJobEntryInformation.SelectedIndex = 1;
                rdtabJobEntryInformation.SelectedIndex = 1;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpExpectedDeliveryDate);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            if (hdfBranchID.Value == "")
            {
                ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                rdmulpageJobEntryInformation.SelectedIndex = 1;
                rdtabJobEntryInformation.SelectedIndex = 1;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBranchCode);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            if (hdfDoctorID.Value == "" || hdfDoctorID.Value == "0")
            {
                ajxmngr.Alert("Please Provide Doctor");
                rdmulpageJobEntryInformation.SelectedIndex = 1;
                rdtabJobEntryInformation.SelectedIndex = 1;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDoctorCode);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            if (chkBadImpression.Checked == true && (hdfBadReason.Value == "" || hdfBadReason.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType))
            {
                ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString());
                rdmulpageJobEntryInformation.SelectedIndex = 4;
                rdtabJobEntryInformation.SelectedIndex = 4;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBadReasonCode);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            if (Convert.ToInt16(cmbJobTypeSoftwareSubComponent.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Redo) && (hdfRedoReason.Value == "" || hdfRedoReason.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType))
            {
                ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString());
                rdmulpageJobEntryInformation.SelectedIndex = 4;
                rdtabJobEntryInformation.SelectedIndex = 4;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRedoReasonCode);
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
            if (Convert.ToInt16(cmbJobTypeSoftwareSubComponent.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Redo) && (hdfReferenceJobEntryID.Value == "" || hdfReferenceJobEntryID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType))
            {
                ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                rdmulpageJobEntryInformation.SelectedIndex = 0;
                rdtabJobEntryInformation.SelectedIndex = 0;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceImpressionNo);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            if (Convert.ToInt16(cmbJobTypeSoftwareSubComponent.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Correction) && (hdfCorrectionReason.Value == "" || hdfCorrectionReason.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType))
            {
                ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString());
                rdmulpageJobEntryInformation.SelectedIndex = 4;
                rdtabJobEntryInformation.SelectedIndex = 4;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCorrectionReasonCode);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }

            if (cmbJobEntryLocation.SelectedValue == "" || cmbJobEntryLocation.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ajxmngr.Alert("Please Select Location.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbJobEntryLocation);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }

            if (chkFullAndFinal.Checked == false)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                if ((ViewState["PP_TJobEntryProductStageDetail_DataSet"] as DataSet).Tables[0].Select("Select= true and DueDate='" + objLogin_Information.NullDate + "'").Length > 0)
                {
                    ajxmngr.Alert("Please Select Due Date For Selected Process In Stage.");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                //for (int i = 0; i < (ViewState["PP_TJobEntryProductStageDetail_DataSet"] as DataSet).Tables[0].Rows.Count; i++)
                //{
                //if ((Convert.ToBoolean((ViewState["PP_TJobEntryProductStageDetail_DataSet"] as DataSet).Tables[0].Rows[i]["Select"]) == false).ToString().Count 
                //    && Convert.ToDateTime((ViewState["PP_TJobEntryProductStageDetail_DataSet"] as DataSet).Tables[0].Rows[i]["DueDate"]) == null)
                //{

                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}
                //}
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
                if ((bool)ViewState["ScreenInEditMode"] == false)
                {
                    if ((Convert.ToInt32(cmbNumberingType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual)
                    && (txtTransactionnumber.Text != "")))
                    {
                        string CheckUniqueKeyMessage = new BL_Common.Form_Common_Method().Fn_CheckUniqueKey_Transaction(txtTransactionnumber.Text.Trim(), Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry));
                        if (CheckUniqueKeyMessage != "")
                        {
                            ajxmngr.Alert(CheckUniqueKeyMessage);
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionnumber);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                    }
                }

                varEffectiveFrom = Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
                varEffectiveTo = Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));// == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)

                //if (BL_Common.Form_Common_Method.TransactionDate_Validation(Session, ajxmngr, lblImpressionDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(dtpTransactiondate.SelectedDate), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToInt32(cmbNumberingType.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                //{
                //    rdmulpageJobEntryInformation.SelectedIndex = 0;
                //    rdtabJobEntryInformation.SelectedIndex = 0;
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpTransactiondate);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                //if (BL_Common.Form_Common_Method.EntryDate_Validation(Session, ajxmngr, lblEntryDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(dtpEntryDate.SelectedDate), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                //{
                //    rdmulpageJobEntryInformation.SelectedIndex = 0;
                //    rdtabJobEntryInformation.SelectedIndex = 0;
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                if ((bool)ViewState["ScreenInEditMode"] == false)
                {
                    DataSet ds = new DataSet();  //add by rupesh on 06Dec2019
                    ds = new BL_Common.Form_Common_Method().usp_Get_SystemConfi_Field_ByOU(Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value));
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        bool varDoNotAllowPastDateEntry = (bool)(ds.Tables[0].Rows[0]["AllowPastDateEntry"].ToString() == "" ? "0" : ds.Tables[0].Rows[0]["AllowPastDateEntry"]);
                        bool varDoNotAllowFutureDateEntry = (bool)(ds.Tables[0].Rows[0]["AllowFutureDateEntry"].ToString() == "" ? "0" : ds.Tables[0].Rows[0]["AllowFutureDateEntry"]);
                        if (varDoNotAllowPastDateEntry == true && dtpTransactiondate.SelectedDate.Value < objLogin_Information.ServerDate.Date)
                        {
                            ajxmngr.Alert("System will not Allow Past Date Entry, Please Contact Labguru Support.");
                            rdmulpageJobEntryInformation.SelectedIndex = 1;
                            rdtabJobEntryInformation.SelectedIndex = 1;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpTransactiondate);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                        if (varDoNotAllowFutureDateEntry == true && dtpTransactiondate.SelectedDate.Value > objLogin_Information.ServerDate.Date)
                        {
                            ajxmngr.Alert("System will not Allow Future Date Entry, Please Contact Labguru Support.");
                            rdmulpageJobEntryInformation.SelectedIndex = 1;
                            rdtabJobEntryInformation.SelectedIndex = 1;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpTransactiondate);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }


                    }

                }

                if (chkFullAndFinal.Checked == false && dtpExpectedDeliveryDate1.SelectedDate != null)
                {
                    ajxmngr.Alert("For Stagewise case Expected Delivery Date is not allowed.");
                    rdmulpageJobEntryInformation.SelectedIndex = 1;
                    rdtabJobEntryInformation.SelectedIndex = 1;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpExpectedDeliveryDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (Convert.ToInt16(cmbJobTypeSoftwareSubComponent.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Redo))
                {
                    //objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    //if (objWS_ProductionPlanning.Check_SD_MCustomer_Credit_Block(Convert.ToInt32(hdfReferenceCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceCustomerID.Value), objLogin_Information.LoginCompanyID) == true)
                    //{
                    //    ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyOne]["Description"].ToString());
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //}
                    if (chkLabRedo.Checked == false && chkDoctorRedo.Checked == false)
                    {
                        ajxmngr.Alert("Please Select Either Redo Reason (Lab, Doctor).");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtLabRedo);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                if (chkLabRedo.Checked)
                {
                    if (hdfLabRedoReasonID.Value == "")
                    {
                        ajxmngr.Alert("Please Provide Lab Redo Reason.");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtLabRedo);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                if (chkDoctorRedo.Checked)
                {
                    if (hdfDoctorRedoReasonID.Value == "")
                    {
                        ajxmngr.Alert("Please Provide Doctor Redo Reason.");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDoctorRedo);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }

                if (cmbCaseType.SelectedValue == "0")
                {
                    ajxmngr.Alert("Please select Case Type");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCaseType);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (dtpExpectedDeliveryDate1.SelectedDate != null && (bool)ViewState["ScreenInEditMode"] == false)
                {
                    if (dtpExpectedDeliveryDate1.SelectedDate < objLogin_Information.ServerDate || dtpExpectedDeliveryDate1.SelectedDate < dtpTransactiondate.SelectedDate)
                    {
                        ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix]["Description"].ToString());
                        rdmulpageJobEntryInformation.SelectedIndex = 1;
                        rdtabJobEntryInformation.SelectedIndex = 1;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpExpectedDeliveryDate1);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }

                if (cmbTimePart.SelectedValue == "0" && chkFullAndFinal.Checked == true)
                {
                    ajxmngr.Alert("Please Select Delivery Time !");
                    rdmulpageJobEntryInformation.SelectedIndex = 1;
                    rdtabJobEntryInformation.SelectedIndex = 1;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbTimePart);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (dtpExpectedDeliveryDate1.SelectedDate != null && (bool)ViewState["ScreenInEditMode"] == true)
                {
                    if (dtpExpectedDeliveryDate1.SelectedDate < dtpTransactiondate.SelectedDate)
                    {
                        ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix]["Description"].ToString());
                        rdmulpageJobEntryInformation.SelectedIndex = 1;
                        rdtabJobEntryInformation.SelectedIndex = 1;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpExpectedDeliveryDate1);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }

                if ((grdTeethNumberFreshInformation.EditItems.Count != 0) || (grdTeethNumberFreshInformation.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    grdTeethNumberFreshInformation.Focus();
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["PP_TJobEntryProductDetail_DataSet"] as DataSet).Tables[0], pconst_grdTeethNumberFreshInformation_ProductCode, pconst_grdTeethNumberFreshInformation_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    grdTeethNumberFreshInformation.Focus();
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdFreshStageInfo, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["PP_TJobEntryProductDetail_DataSet"] as DataSet).Tables[0], pconst_grdTeethNumberFreshInformation_ColIndex_JobEntryDetailID, pconst_grdTeethNumberFreshInformation_ColIndex_Delete, false, pconst_grdTeethNumberFreshInformation_ColIndex_ProductCode, pconst_grdTeethNumberFreshInformation_ColIndex_JobDesignCode) == false)
                {
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                    grdTeethNumberFreshInformation.Focus();
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (chkchargeRedoCase.Checked == true && cmbchargeRedoCase.SelectedValue == "0")
                {
                    ajxmngr.Alert("Please Select Warranty Charge % in case of No Warranty.");
                    rdmulpageJobEntryInformation.SelectedIndex = 0;
                    rdtabJobEntryInformation.SelectedIndex = 0;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbchargeRedoCase);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (Convert.ToInt16(cmbJobTypeSoftwareSubComponent.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Correction))
                {
                    ViewState["ProcessDetail_Select"] = true;
                    for (int i = 0; i < (ViewState["PP_TJobEntryProductDetail_DataSet"] as DataSet).Tables[0].Rows.Count; i++)
                    {
                        if ((ViewState["PP_TJobEntryProductDetail_DataSet"] as DataSet).Tables[0].Rows[i]["delete"].ToString() == "False")
                        {
                            Search_Detail_Information_Process(
                             Convert.ToInt32(ViewState["JobEntryID"]),
                             Convert.ToInt32(ViewState["ReferenceID"]),
                             Convert.ToInt32((ViewState["PP_TJobEntryProductDetail_DataSet"] as DataSet).Tables[0].Rows[i]["ProductID"]),
                             Convert.ToInt32((ViewState["PP_TJobEntryProductDetail_DataSet"] as DataSet).Tables[0].Rows[i]["ProcessPlanID"]),
                             Convert.ToInt32((ViewState["PP_TJobEntryProductDetail_DataSet"] as DataSet).Tables[0].Rows[i]["JobDesignID"]));

                            if ((ViewState["ProcessDetail"] as DataSet).Tables[0].Select("ProductID = " + Convert.ToInt32((ViewState["PP_TJobEntryProductDetail_DataSet"] as DataSet).Tables[0].Rows[i]["ProductID"]) +
                                " and DesignID= " + Convert.ToInt32((ViewState["PP_TJobEntryProductDetail_DataSet"] as DataSet).Tables[0].Rows[i]["JobDesignID"]) + "  and Select = true").Length == 0)
                            {
                                ajxmngr.Alert("For Correction Case: Please Select atleast one process for Correction");
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdProcessDetail);
                                ViewState["ProductID"] = (ViewState["PP_TJobEntryProductDetail_DataSet"] as DataSet).Tables[0].Rows[i]["ProductID"];
                                ViewState["JobDesignID"] = (ViewState["PP_TJobEntryProductDetail_DataSet"] as DataSet).Tables[0].Rows[i]["JobDesignID"];
                                grdProcessDetail.Rebind();
                                tltpProcessDetail.Show();
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                            }
                        }
                    }
                }

                if (cmbCorrectionType.Enabled == true)
                {
                    if (Convert.ToInt32(cmbCorrectionType.SelectedValue == "" ? "0" : cmbCorrectionType.SelectedValue) == 0)
                    {
                        ajxmngr.Alert("Please Select Correction Type.");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDoctorRedo);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }

                if (Saving_Validation_WeightPrice() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                SQL_MyDataSet_Detail_Information = (ViewState["PP_TJobEntryProductDetail_DataSet"] as DataSet).Copy();
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[i][pconst_grdTeethNumberFreshInformation_Delete]) == true && Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[i][pconst_grdTeethNumberFreshInformation_JobEntryDetailID]) != 0)
                    {
                        //if (BL_Common.Form_Common_Method.JobEntry_ProcessStarted(
                        //    Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[i][pconst_grdTeethNumberFreshInformation_JobEntryID]),
                        //    Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[i][pconst_grdTeethNumberFreshInformation_ReferenceID]),
                        //    Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[i][pconst_grdTeethNumberFreshInformation_ProductID]),
                        //    Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[i][pconst_grdTeethNumberFreshInformation_JobDesignID])))
                        //{
                        //    ajxmngr.Alert("Process Started, You Cannot Delete Product");
                        //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                        //}
                        objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                        if (objWS_ProductionPlanning.PP_Common_Check_Referenceexist((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry,
                            Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[i][pconst_grdTeethNumberFreshInformation_JobEntryID]),
                            Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[i][pconst_grdTeethNumberFreshInformation_ReferenceID]), 0) == true)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReferenceExisNotAllowed]["Description"].ToString());
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                        }


                        if (objWS_ProductionPlanning.PP_Common_Check_coupon_exist(Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[i][pconst_grdTeethNumberFreshInformation_JobEntryID]),
                                                                                  Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[i][pconst_grdTeethNumberFreshInformation_ReferenceID]),
                                                                                  Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[i][pconst_grdTeethNumberFreshInformation_ProductID]), 1) == true)
                        {
                            ajxmngr.Alert("Coupon has been Applied On this Impression.Remove It First");
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                        }
                    }
                }

               
                if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == false)
                {
                    Update_OtherDetail_Dataset();
                    if (cmbCaseType.SelectedValue != Convert.ToInt16(BL_Common.Common.Enum_CaseType.Digital).ToString()) //Digital
                    {
                        if (ViewStateOtherInfo != null && ViewStateOtherInfo.Count > 0)
                        {
                            int Count = 0;
                            for (int i = 0; i < ViewStateOtherInfo.Count; i++)
                            {
                                if (ViewStateOtherInfo[i].delete == false && ViewStateOtherInfo[i].ProductID != 0)
                                {
                                    if (ViewStateOtherInfo[i].ModelsLower == true || ViewStateOtherInfo[i].ModuleUL == true || ViewStateOtherInfo[i].HalfArch == true ||
                                                                 ViewStateOtherInfo[i].FullArch == true || ViewStateOtherInfo[i].TTFullArch == true || ViewStateOtherInfo[i].TTHalfArch == true)
                                    {
                                        Count = Count + 1;
                                    }
                                }
                            }

                            if (Count == 0)
                            {
                                ajxmngr.Alert("Atleast 1 of the Enclosed With Case(Models U/L, Full/Half Arch Imp., Triple Tray Full/Half Arch Imp.) preferences must be selected.");
                                rdmulpageJobEntryInformation.SelectedIndex = 2;
                                rdtabJobEntryInformation.SelectedIndex = 2;
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }

                            if (ViewStateOtherInfo.Where(x => x.ModelsLower == true || x.ModuleUL == true || x.HalfArch == true ||
                                                                 x.FullArch == true || x.TTFullArch == true || x.TTHalfArch == true).ToList().Count == 0)
                            {
                                ajxmngr.Alert("Atleast 1 of the Enclosed With Case(Models U/L, Full/Half Arch Imp., Triple Tray Full/Half Arch Imp.) preferences must be selected.");
                                rdmulpageJobEntryInformation.SelectedIndex = 2;
                                rdtabJobEntryInformation.SelectedIndex = 2;
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                        else
                        {

                            bool isExist = true;
                            isExist = (chkModelsUL.Checked || chkModelsLower.Checked || chkHalfArch.Checked ||
                                                                chkFullArch.Checked ||
                                                                chkTTHalfArch.Checked ||
                                                               chkTTFullArch.Checked);

                            if (!isExist)
                            {
                                ajxmngr.Alert("Atleast 1 of the Enclosed With Case(Models U/L, Full/Half Arch Imp., Triple Tray Full/Half Arch Imp.) preferences must be selected.");
                                rdmulpageJobEntryInformation.SelectedIndex = 2;
                                rdtabJobEntryInformation.SelectedIndex = 2;
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }
                }
                else
                {
                    if (cmbCaseType.SelectedValue != Convert.ToInt16(BL_Common.Common.Enum_CaseType.Digital).ToString()) //Digital
                    {
                        int Count = 0;
                        for (int i = 0; i < ViewStateOtherInfo.Count; i++)
                        {
                            if (ViewStateOtherInfo[i].delete == false && ViewStateOtherInfo[i].ProductID != 0)
                            {
                                if (ViewStateOtherInfo[i].ModelsLower == true || ViewStateOtherInfo[i].ModuleUL == true || ViewStateOtherInfo[i].HalfArch == true ||
                                                             ViewStateOtherInfo[i].FullArch == true || ViewStateOtherInfo[i].TTFullArch == true || ViewStateOtherInfo[i].TTHalfArch == true)
                                {
                                    Count = Count + 1;
                                }
                            }
                        }

                        if (Count == 0)
                        {
                            ajxmngr.Alert("Atleast 1 of the Enclosed With Case(Models U/L, Full/Half Arch Imp., Triple Tray Full/Half Arch Imp.) preferences must be selected.");
                            rdmulpageJobEntryInformation.SelectedIndex = 2;
                            rdtabJobEntryInformation.SelectedIndex = 2;
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }

                if (chkFullAndFinal.Checked == false)
                {
                    DataRow[] foundRows;
                    foundRows = (ViewState["PP_TJobEntryProductStageDetail_DataSet"] as DataSet).Tables[0].Select("Select= true");

                    if (foundRows.Length == 0)
                    {
                        ajxmngr.Alert("Atleast One Process Have To Be Selected.");
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if ((ViewState["PP_TJobEntryProductStageDetail_DataSet"] as DataSet).Tables[0].Select("Select= true and DueDate='" + objLogin_Information.NullDate + "'").Length > 0)
                    {
                        ajxmngr.Alert("Please Select Due Date For Selected Process In Stage.");
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                //if (cmbCaseType.SelectedValue == Convert.ToInt16(BL_Common.Common.Enum_CaseType.Digital).ToString() && cmbDigitalDentist.SelectedValue == "0")
                //{
                //    ajxmngr.Alert("Please select Digital Dentist.");
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDigitalDentist);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                bool varchargeRedoCase = Convert.ToBoolean(ViewState["chargeRedoCase"]);
                decimal varchargeRedoCasePer = Convert.ToDecimal(ViewState["chargeRedoCasePer"]);   //change the sequence this code by rupesh 2April 2021
                if(Convert.ToInt16(cmbJobTypeSoftwareSubComponent.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Redo) 
                    || Convert.ToInt16(cmbJobTypeSoftwareSubComponent.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Correction))             
                {
                    SQL_MyDataSet_Detail_Information = (ViewState["PP_TJobEntryProductDetail_DataSet"] as DataSet).Copy();

                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[i][pconst_grdTeethNumberFreshInformation_Delete]) == false && Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[i][pconst_grdTeethNumberFreshInformation_JobEntryDetailID]) == 0)
                        {

                            if (Convert.ToInt16(cmbJobTypeSoftwareSubComponent.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Correction))
                            {
                                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[i][pconst_grdTeethNumberFreshInformation_Price] = 0;
                                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[i][pconst_grdTeethNumberFreshInformation_Weight] = 0;
                                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[i][pconst_grdTeethNumberFreshInformation_RefPrice] = 0;//rupeshCorrection

                            }
                            else
                            {
                                if (varchargeRedoCase)
                                {
                                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[i][pconst_grdTeethNumberFreshInformation_Price] = (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[i][pconst_grdTeethNumberFreshInformation_PriceAfterDiscount]) * (varchargeRedoCasePer / 100));
                                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[i][pconst_grdTeethNumberFreshInformation_Weight] = 0;
                                }
                                else
                                {
                                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[i][pconst_grdTeethNumberFreshInformation_Price] = 0;
                                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[i][pconst_grdTeethNumberFreshInformation_RefPrice] = 0;//rupeshCorrection
                                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[i][pconst_grdTeethNumberFreshInformation_Weight] = 0;
                                }
                            }
                        }
                    }

                    ViewState["PP_TJobEntryProductDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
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
            SQL_MyDataSet_Detail_Information = (ViewState["PP_TJobEntryProductDetail_DataSet"] as DataSet).Copy();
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
                if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[i][pconst_grdTeethNumberFreshInformation_Delete]) == false)
                {
                    varProoductID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[i][pconst_grdTeethNumberFreshInformation_ProductID]);
                    varAlloyID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[i][pconst_grdTeethNumberFreshInformation_AlloyID]);
                    varWeight = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[i][pconst_grdTeethNumberFreshInformation_Weight].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[i][pconst_grdTeethNumberFreshInformation_Weight]);
                    varPrice = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[i][pconst_grdTeethNumberFreshInformation_Price].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[i][pconst_grdTeethNumberFreshInformation_Price]);
                    varUnits = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[i][pconst_grdTeethNumberFreshInformation_Price].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[i][pconst_grdTeethNumberFreshInformation_NoOfUnit]);
                    varRefCustPrice = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[i][pconst_grdTeethNumberFreshInformation_RefPrice].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[i][pconst_grdTeethNumberFreshInformation_RefPrice]);

                    //Commented to avoid conflict with new changes done for Designwise Weight for Products
                    //dr = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Select("ProductID = " + varProoductID + " and Weight <>" + varWeight + " and Weight <>" + 0);
                    //if (dr.Length > 0)
                    //{
                    //    ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySix]["Description"].ToString() + SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[i][pconst_grdTeethNumberFreshInformation_ProductCode]);
                    //    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdTeethNumberFreshInformation, i, pconst_grdTeethNumberFreshInformation_Weight);
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //}

                    dr = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Select("ProductID = " + varProoductID + " and Price <>" + varPrice + " and Price <>" + 0);
                    if (dr.Length > 0)
                    {
                        ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySeven]["Description"].ToString() + SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[i][pconst_grdTeethNumberFreshInformation_ProductCode]);
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdTeethNumberFreshInformation, i, pconst_grdTeethNumberFreshInformation_Price);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    dr = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Select("ProductID = " + varProoductID + " and AlloyID <>" + varAlloyID + " and AlloyID <>" + 0);
                    if (dr.Length > 0)
                    {
                        ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyEight]["Description"].ToString() + SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[i][pconst_grdTeethNumberFreshInformation_ProductCode]);
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdTeethNumberFreshInformation, i, pconst_grdTeethNumberFreshInformation_AlloyCode);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    if (varPrice != 0)
                    {
                        if (objWS_ProductionPlanning.Check_PP_MPricelist_Valid(Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToDateTime(dtpTransactiondate.SelectedDate), Convert.ToByte(objLogin_Information.LocalCurrencyID), varProoductID, varUnits, varPrice, out varIsValid, out varMaximumRate, out varMinimumRate) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        {
                            if (varIsValid == false)
                            {
                                ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forty]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdTeethNumberFreshInformation, i, pconst_grdTeethNumberFreshInformation_Price);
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
                                BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdTeethNumberFreshInformation, i, pconst_grdTeethNumberFreshInformation_Price);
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


        public static void Log(string logMessage, TextWriter w)
        {
            //w.Write("\r\nLog Entry : ");
            //w.WriteLine("{0} {1}", DateTime.Now.ToLongTimeString(),
            //    DateTime.Now.ToLongDateString());
            //w.WriteLine("  :");
            w.WriteLine("  :{0}", logMessage);
            w.WriteLine("-------------------------------");
        }

        //public static void MainLog(string mainLogMessage, TextWriter wm)
        //{
        //    wm.WriteLine("  :{0}", mainLogMessage);
        //}

        protected void btnSave_Click(object sender, EventArgs e)
        {
            string confirmValue1 = Request.Form["confirm_value"];

            if (Page.IsValid)
            {
                ViewState["ThirdPartyLab"] = cmbThirdPartylab.SelectedValue == "" ? "0" : cmbThirdPartylab.SelectedValue;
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

                if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful) && (ViewState["PP_TJobEntryProductStageDetail_DataSet"] != null))
                {

                    if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        if (chkFullAndFinal.Checked == true)
                        {
                            DateTime varExpectedDeliveryDate = Convert.ToDateTime(dtpExpectedDeliveryDate.SelectedDate == null ? objLogin_Information.ServerDate : dtpExpectedDeliveryDate.SelectedDate);
                            var TimePart = cmbTimePart.SelectedValue;
                            var date = varExpectedDeliveryDate.AddHours(Convert.ToInt32(TimePart) + 12); // x,y,z are year.month and date respectivel        
                            var combo = date;
                            dtpExpectedDeliveryDate1.SelectedDate = combo;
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
                            JobEntry_RelatedInfo JobEntry_RelatedInfo = new JobEntry_RelatedInfo();
                            JobEntry_RelatedInfo.ExpectedDeliveryDate_new = objLogin_Information.NullDate;
                            JobEntry_RelatedInfo.cmbCorrectionTypeID = Convert.ToInt32(cmbCorrectionType.SelectedValue == "" ? "0" : cmbCorrectionType.SelectedValue);
                            JobEntry_RelatedInfo.chkAlginate = chkAlginate.Checked;
                            JobEntry_RelatedInfo.chkRubberBase = chkRubberBase.Checked;

                            JobEntry_RelatedInfo.chkISImplantCompany = chkIsImplantCompany.Checked;
                            JobEntry_RelatedInfo.txtImpressionPost = txtImpressionPost.Text;
                            JobEntry_RelatedInfo.txtLabAnalog = txtLabAnalog.Text;
                            JobEntry_RelatedInfo.PreRxNo = (hdfPreRxNo.Value == null ? "" : hdfPreRxNo.Value);
                            JobEntry_RelatedInfo.DB_EmployeeID = Convert.ToInt32(hdfDeliveryBoyEMPID.Value == "" ? "0" : hdfDeliveryBoyEMPID.Value);
                            JobEntry_RelatedInfo.chargeRedoCase = chkchargeRedoCase.Checked;
                            JobEntry_RelatedInfo.chargeRedoCaseID = Convert.ToInt32(cmbchargeRedoCase.SelectedValue == "" ? "0" : cmbchargeRedoCase.SelectedValue);
                            JobEntry_RelatedInfo.CaseEntryNo = (hdfCaseEntryNo.Value);
                            JobEntry_RelatedInfo.chkIsProductPriceChange = chkIsProductPriceChange.Checked;

                            if (chkIsImplantCompany.Checked)
                            {
                                Update_Implant_Into_Detail_DataSet();
                                if ((ViewState["ImplantCaseDetails"] as DataSet).Tables[0].Select("Select = 'True'").Count() < 1)
                                {
                                    ajxmngr.Alert("Please Select atleast one Implant Company as you have selected Implant Flag.");
                                    rdmulpageJobEntryInformation.SelectedIndex = 6;
                                    rdtabJobEntryInformation.SelectedIndex = 6;
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdImplantCaseDetails);
                                    return;
                                }

                                if ((ViewState["ImplantCaseDetails"] as DataSet).Tables[0].Select("Select = 'True' and ImplantDetails = ''").Count() > 0)
                                {
                                    ajxmngr.Alert("Please Select atleast one Implant Company attribute.");
                                    rdmulpageJobEntryInformation.SelectedIndex = 6;
                                    rdtabJobEntryInformation.SelectedIndex = 6;
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdImplantCaseDetails);
                                    return;
                                }

                                if ((ViewState["ImplantCaseDetails"] as DataSet).Tables[0].Select("Select = 'True' and ImplantDetails <> ''").Count() > 0)
                                {
                                    int Count = 0;
                                    for (int i = 0; i < (ViewState["ImplantCaseDetails"] as DataSet).Tables[0].Rows.Count; i++)
                                    {
                                        if ((ViewState["ImplantCaseDetails"] as DataSet).Tables[0].Rows[i]["ImplantDetails"].ToString() != "")
                                        {
                                            string ImplantDetails = (ViewState["ImplantCaseDetails"] as DataSet).Tables[0].Rows[i]["ImplantDetails"].ToString();
                                            string[] Arrays = ImplantDetails.Split('|');
                                            for (int j = 0; j < Arrays.Length; j++)
                                            {
                                                string[] arr = Arrays[j].Split('#');
                                                if (arr.Length > 1)
                                                {
                                                    if (arr[1] == "0")
                                                    {
                                                        ajxmngr.Alert("Please Provide Quantity value .");
                                                        rdmulpageJobEntryInformation.SelectedIndex = 6;
                                                        rdtabJobEntryInformation.SelectedIndex = 6;
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdImplantCaseDetails);
                                                        return;
                                                    }
                                                    else if (arr[1] != "")
                                                    {
                                                        int Count1 = Convert.ToInt32(arr[1].ToString());
                                                        if (Count == 0)
                                                        {
                                                            Count = Count1;
                                                        }
                                                        else
                                                        {
                                                            Count = Count + Count1;
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                    txtImplant.Text = Count.ToString();
                                }
                            }
                            JobEntry_RelatedInfo.txtImplant = txtImplant.Text;
                            //$$$ If Screen is in edit mode then update record
                            if ((bool)ViewState["ScreenInEditMode"] == true)
                            {
                                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                                //Log("Update Started For: " + txtTransactionnumber.Text + System.DateTime.Now, w);

                                //*** Screen wise changes for parameters
                                varError_Number = objWS_ProductionPlanning.PP_TJobEntry_Update(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry,
                                Convert.ToInt32((Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["JobEntryID"].ToString()),
                                Convert.ToInt32((Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString()), txtTransactionnumber.Text.Trim(),

                                Convert.ToDateTime(dtpTransactiondate.SelectedDate),
                                txtReferenceEntryNo.Text.Trim(),

                                Convert.ToDateTime(dtpEntryDate.SelectedDate), Convert.ToInt32(hdfReferenceJobEntryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceJobEntryID.Value), Convert.ToInt32(hdfReferenceJobEntryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceJobEntryReferenceID.Value),
                                txtPatient.Text.Trim(),
                                Convert.ToDateTime(dtpExpectedDeliveryDate1.SelectedDate == null ? objLogin_Information.NullDate : dtpExpectedDeliveryDate1.SelectedDate),
                                Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                                Convert.ToInt32(hdfReferenceCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceCustomerID.Value),
                                Convert.ToInt32(hdfBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBranchID.Value),
                                Convert.ToInt32(hdfDoctorID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDoctorID.Value),
                                Convert.ToInt32(hdfShadeGuide.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShadeGuide.Value),
                                txtIncomingCourierAWBNo.Text.Trim(),
                                Convert.ToInt32(hdfCourierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCourierID.Value),
                                txtRemarks.Text.Trim(), false, Convert.ToBoolean(rbUrgentCase.Checked), Convert.ToBoolean(rbOneDyRus.Checked), Convert.ToBoolean(rbTwoDyRus.Checked), chkBadImpression.Checked, chkFullAndFinal.Checked, Convert.ToInt32(hdfBadReason.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBadReason.Value), Convert.ToInt32(hdfRedoReason.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRedoReason.Value), Convert.ToInt32(hdfCorrectionReason.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCorrectionReason.Value),
                                objLogin_Information.LoginUserID, (bool)ViewState["AutomaticNumberingSystem"],
                               rblistGender.SelectedItem != null ? rblistGender.SelectedItem.Value : "",
                               Convert.ToInt32(cmbThirdPartylab.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbThirdPartylab.SelectedValue),
                                 chkLabRedo.Checked, Convert.ToInt32(hdfLabRedoReasonID.Value == "" ? "0" : hdfLabRedoReasonID.Value),
                                 chkDoctorRedo.Checked, Convert.ToInt32(hdfDoctorRedoReasonID.Value == "" ? "0" : hdfDoctorRedoReasonID.Value),
                               Convert.ToByte(cmbRedoAttempt.SelectedValue), Convert.ToBoolean(rbOnedayExtra.Checked),
                                 Convert.ToBoolean(chkIsDigitalCase.Checked),
                                   Convert.ToInt32(cmbApprovedBy.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbApprovedBy.SelectedValue),
                                   Convert.ToInt32(cmbJobEntryLocation.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbJobEntryLocation.SelectedValue),
                                   Convert.ToInt32(cmbAttention.SelectedValue == "" ? "0" : cmbAttention.SelectedValue),
                                (ViewState["PP_TJobEntryProductDetail_DataSet"] as DataSet), (ViewState["PP_TJobEntry_TeethDetail_DataSet"] as DataSet), (ViewState["PP_TJobEntryProductStageDetail_DataSet"] as DataSet), (Session[BL_Common.Common.Const_JobEntry_MultipleShade_Session] as DataSet) == null ? null : (Session[BL_Common.Common.Const_JobEntry_MultipleShade_Session] as DataSet), (Session[BL_Common.Common.Const_JobEntry_ToothPreference_Session] as DataSet) == null ? null : (Session[BL_Common.Common.Const_JobEntry_ToothPreference_Session] as DataSet), ViewStateOtherInfo, (ViewState["ProcessDetail"] as DataSet),
                                Convert.ToInt16(cmbJobTypeSoftwareSubComponent.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbJobTypeSoftwareSubComponent.SelectedValue),
                                0, 0, 0, 0, pconst_JobEntry_Source, 0, ""
                                , Convert.ToInt32(cmbDigitalDentist.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDigitalDentist.SelectedValue), 0, 0, JobEntry_RelatedInfo, (ViewState["ImplantCaseDetails"] as DataSet));

                                //$$$ If update into database is sucessful
                                if (varError_Number == 0)
                                {
                                    //$$$ If insert into dataset is sucessful
                                    if (Update_Into_DataSet() == true)
                                    {
                                        Session[BL_Common.Common.Const_JobEntry_ToothPreference_Session] = null;
                                        ViewState["Set_Edit_Delete_Column"] = true;
                                        Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["JobEntryID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, false);
                                        Search_ToothDetail_Information(Convert.ToInt32(ViewState["JobEntryID"]), Convert.ToInt32(ViewState["ReferenceID"]), false);
                                        // SetGridNumberOfTeeth();
                                        ClearControls(false);
                                        Search_OtherDetail_Information(Convert.ToInt32(ViewState["JobEntryID"]), Convert.ToInt32(ViewState["ReferenceID"]), txtTransactionnumber.Text.Trim());
                                        grdTeethNumberFreshInformation.Rebind();
                                        Session["ShadeIDs"] = varShadePreference;
                                        Session["JobPreferenceID"] = varTeethstructure;
                                        ActivateRelatedButtons();
                                        (ViewState["PP_TJobEntryProductStageDetail_DataSet"] as DataSet).Tables[0].Rows.Clear();

                                        if (chkFullAndFinal.Checked == false)
                                        {
                                            Set_Grid_Value_From_DataSet_StageInformation(Convert.ToInt32(ViewState["JobEntryID"]), Convert.ToInt32(ViewState["ReferenceID"]), 0, 0, 0, false, false);
                                            grdFreshStageInfo.DataSource = (ViewState["PP_TJobEntryProductStageDetail_DataSet"] as DataSet).Tables[0].Select("ProductID = " + ViewState["ProductID"] + " and JobDesignID= " + ViewState["JobDesignID"]);
                                            grdFreshStageInfo.DataBind();
                                        }
                                        SetInitialProductDetail(Convert.ToInt32(ViewState["JobEntryID"]), Convert.ToInt32(ViewState["ReferenceID"]));

                                        Session[BL_Common.Common.Const_JobEntry_MultipleShade_Session] = null;
                                        ViewState["PP_JobEntry_MultipleShadeDetail_Dataset"] = null;

                                        DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                                        SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdProcessDetail);
                                        ViewState["ProcessDetail"] = SQL_MyDataSet_Detail_Information;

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
                                if (Convert.ToBoolean(ViewState["oldImpressionNo_Confirmation"]) == false)
                                {
                                    int varReferenceCustomerID = Convert.ToInt32(hdfReferenceCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceCustomerID.Value);
                                    string varPatient = txtPatient.Text.Trim();
                                    string varoldImpressionNo = "";
                                    varoldImpressionNo = BL_Common.Form_Common_Method.Customer_Patient_exit(varReferenceCustomerID, varPatient, 0);
                                    if (varoldImpressionNo != "")
                                    {
                                        BL_Common.Error_Message.ShowConfirm("Impression No. : " + varoldImpressionNo + " Already Exist With Same Customer and Patient", btnSave.ID, hdfSoftwareSubComponentID.ID);
                                        ViewState["oldImpressionNo_Confirmation"] = true;
                                        return;
                                    }
                                }
                                if (Convert.ToBoolean(ViewState["oldImpressionNo_Confirmation"]) == true)
                                {
                                    ViewState["oldImpressionNo_Confirmation"] = false;
                                    if ((hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1] == "" ? false : Convert.ToBoolean(hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1])) == false)
                                    {
                                        hdfSoftwareSubComponentID.Value = "";
                                        return;
                                    }
                                }
                                hdfSoftwareSubComponentID.Value = "";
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
                                Convert.ToDateTime(dtpExpectedDeliveryDate1.SelectedDate == null ? objLogin_Information.NullDate : dtpExpectedDeliveryDate1.SelectedDate),
                                Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                                Convert.ToInt32(hdfReferenceCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceCustomerID.Value),
                                txtBranch.Text,
                                Convert.ToInt32(hdfBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBranchID.Value),
                                Convert.ToInt32(hdfDoctorID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDoctorID.Value),
                                Convert.ToInt32(hdfShadeGuide.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShadeGuide.Value),
                                txtIncomingCourierAWBNo.Text.Trim(),
                                txtIncomingCourierName.Text,
                                Convert.ToInt32(hdfCourierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCourierID.Value),
                                txtRemarks.Text.Trim(), false, Convert.ToBoolean(rbUrgentCase.Checked), Convert.ToBoolean(rbOneDyRus.Checked), Convert.ToBoolean(rbTwoDyRus.Checked), chkBadImpression.Checked, chkFullAndFinal.Checked, Convert.ToInt32(hdfBadReason.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBadReason.Value), Convert.ToInt32(hdfRedoReason.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRedoReason.Value), Convert.ToInt32(hdfCorrectionReason.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCorrectionReason.Value),
                                objLogin_Information.LoginUserID,
                                objLogin_Information.LoginUserID,
                                (bool)ViewState["AutomaticNumberingSystem"],
                                rblistGender.SelectedItem != null ? rblistGender.SelectedItem.Value : "",
                                 Convert.ToInt32(cmbThirdPartylab.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbThirdPartylab.SelectedValue),
                                 Convert.ToInt32(cmbApprovedBy.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbApprovedBy.SelectedValue),
                                 Convert.ToBoolean(chkIsDigitalCase.Checked),
                                 Convert.ToInt32(cmbJobEntryLocation.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbJobEntryLocation.SelectedValue),
                                  Convert.ToInt32(cmbAttention.SelectedValue == "" ? "0" : cmbAttention.SelectedValue),
                                (ViewState["PP_TJobEntryProductDetail_DataSet"] as DataSet), (ViewState["PP_TJobEntry_TeethDetail_DataSet"] as DataSet), (ViewState["PP_TJobEntryProductStageDetail_DataSet"] as DataSet), (Session[BL_Common.Common.Const_JobEntry_MultipleShade_Session] as DataSet) == null ? null : (Session[BL_Common.Common.Const_JobEntry_MultipleShade_Session] as DataSet), (Session[BL_Common.Common.Const_JobEntry_ToothPreference_Session] as DataSet) == null ? null : (Session[BL_Common.Common.Const_JobEntry_ToothPreference_Session] as DataSet), ViewStateOtherInfo, (ViewState["ProcessDetail"] as DataSet), txtOrganizationUnit.Text.Trim(),
                                chkLabRedo.Checked, Convert.ToInt32(hdfLabRedoReasonID.Value == "" ? "0" : hdfLabRedoReasonID.Value), chkDoctorRedo.Checked, Convert.ToInt32(hdfDoctorRedoReasonID.Value == "" ? "0" : hdfDoctorRedoReasonID.Value),
                                Convert.ToByte(cmbRedoAttempt.SelectedValue), Convert.ToBoolean(rbOnedayExtra.Checked),
                                Convert.ToInt32(cmbCaseType.SelectedValue == "" ? "0" : cmbCaseType.SelectedValue),
                                out varTransactionNumberCode, out varJobEntryID, out varReferenceID, 0, 0, 0, 0, pconst_JobEntry_Source, 0, "", Convert.ToInt32(cmbDigitalDentist.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDigitalDentist.SelectedValue), 0, 0,
                                JobEntry_RelatedInfo, (ViewState["ImplantCaseDetails"] as DataSet), txtOrganizationUnit.Text);




                                //$$$ If insert into database is sucessful
                                if (varError_Number == 0)
                                {
                                    ViewState["JobEntryID"] = varJobEntryID;
                                    ViewState["ReferenceID"] = varReferenceID;
                                    txtTransactionnumber.Text = varTransactionNumberCode;

                                    if (hdfCaseEntryNo.Value == "" && hdfPreRxNo.Value == "")
                                    {
                                        btnOpen_Click(null, null);
                                        Clear_Page_Control(true);
                                    }
                                    else if (hdfCaseEntryNo.Value != "" || hdfPreRxNo.Value != "")
                                    {
                                        txtTransactionnumber_TextChanged(null, null);
                                    }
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
                    //Log("btnSave_Click Ended " + System.DateTime.Now, w);
                    //w.Close();


                }
                // }
                //    MainLog("==============================Job Entry Save Ended==================================" + System.DateTime.Now, wm);
                //    wm.Close();
                //}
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
                if (dtpStartDate.SelectedDate != null || dtpEndDate.SelectedDate != null)
                {
                    if (dtpStartDate.SelectedDate == null)
                    {
                        ajxmngr.Alert("Both date should be selected.");
                        dtpStartDate.Focus();
                        return;
                    }
                    if (dtpEndDate.SelectedDate == null)
                    {
                        ajxmngr.Alert("Both date should be selected.");
                        dtpEndDate.Focus();
                        return;
                    }

                }

                //*** Screen wise changes for parameter

                //Search_Component
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    //Sql_MyDataSet = objWS_ProductionPlanning.PP_TJobEntry_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID, 0, objLogin_Information.LoginReferenceID, 0, 0, 0,
                    //txtTransactionnumber.Text.Trim(), objLogin_Information.NullDate, "", objLogin_Information.NullDate, "", objLogin_Information.NullDate, 0, 0, 0, 0, 0, "", 0, "", 0, 0, 0, out SQL_MyDataAdapter);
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
                    txtIncomingCourierAWBNo.Text.Trim(),
                    Convert.ToInt32(hdfCourierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCourierID.Value),
                    txtRemarks.Text.Trim(), Convert.ToInt32(hdfBadReason.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBadReason.Value), Convert.ToInt32(hdfRedoReason.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRedoReason.Value), Convert.ToInt32(hdfCorrectionReason.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCorrectionReason.Value),
                    out SQL_MyDataAdapter,
                    Convert.ToDateTime(dtpStartDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartDate.SelectedDate)),
                    Convert.ToDateTime(dtpEndDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEndDate.SelectedDate)), pconst_JobEntry_Source,
                    objLogin_Information.NullDate
                    );
                }

                //$$$ If in search system found records
                if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                {
                    Session["PP_TJobEntry_DataSet"] = Sql_MyDataSet;
                    Session["PP_TJobEntry_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();
                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();

                    bool varIsExist = new BL_Common.Form_Common_Method().Check_PP_TJobEntry_AppliedCoupons(
                        Convert.ToInt32(ViewState["JobEntryID"]), Convert.ToInt32(ViewState["ReferenceID"]));

                    //if (Convert.ToBoolean((Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["JobDelivered"]) == true)
                    //{
                    //    btnSave.Enabled = true;
                    //    btnSave_Top.Enabled = true;
                    //}
                    //else
                    //{
                    //    btnSave.Enabled = true;
                    //    btnSave_Top.Enabled = true;

                    //}
                    if (varIsExist == true)
                    {
                        btnSave.Enabled = false;
                        btnSave_Top.Enabled = false;
                        lblMessage.Text = lblMessage.Text + " -- Coupons are applied on this case hence Editing prohibited";
                    }
                    else
                    {
                        btnSave.Enabled = Convert.ToBoolean((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Update]["Hasprivilege"]);
                        btnSave_Top.Enabled = Convert.ToBoolean((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Update]["Hasprivilege"]);

                    }
                    if (Convert.ToBoolean((Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["InvoiceGenerated"]) == true)
                    {
                        btnSave.Enabled = false;
                        btnSave_Top.Enabled = false;
                        lnkbtnApplyCoupons.Enabled = false;
                        lnkbtnApplyCoupons.Attributes.Add("onclick", "this.disabled=false;");
                        lblMessage.Text = lblMessage.Text + " -- Invoice generated for this case hence Editing prohibited";
                    }
                    else
                    {
                        btnSave.Enabled = Convert.ToBoolean((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Update]["Hasprivilege"]);
                        btnSave_Top.Enabled = Convert.ToBoolean((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Update]["Hasprivilege"]);
                        if (cmbJobTypeSoftwareSubComponent.SelectedValue == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_New).ToString())
                        {
                            lnkbtnApplyCoupons.Enabled = true;
                        }
                        else
                        {
                            lnkbtnApplyCoupons.Enabled = false;
                            lnkbtnApplyCoupons.Attributes.Add("onclick", "this.disabled=false;");
                        }
                        ////lnkbtnApplyCoupons.Attributes.Add("onclick", "this.disabled=true;");
                    }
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

                    Sql_MyDataSet = (Session["PP_TJobEntry_DataSet"] as DataSet);
                    int varTotalCount = (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows.Count;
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
                                varError_Number = objWS_ProductionPlanning.PP_TJobEntry_Delete(varDeletedJobEntryID, varDeletedReferenceID);

                                //$$$ If delete from database is successful
                                if (varError_Number == 0)
                                {
                                    string JobEntryNo = txtTransactionnumber.Text;
                                    if (JobEntryNo != "")
                                    {
                                        //if (Convert.ToBoolean(ConfigurationManager.AppSettings["FireBaseApplicable"]) == true)
                                        //{
                                        //    string varURL = Convert.ToString(ConfigurationManager.AppSettings["FireBaseURl"]);
                                        //    try
                                        //    {
                                        //        varURL += "Communications/" + JobEntryNo;
                                        //        FirebaseDB firebaseDB = new FirebaseDB(varURL);
                                        //        //firebaseDB.Delete();
                                        //    }
                                        //    catch (Exception)
                                        //    {
                                        //    }
                                        //}

                                        if (Convert.ToBoolean(ConfigurationManager.AppSettings["Chat_21Applicable"]) == true)
                                        {
                                            try
                                            {

                                                Cometchat_Activity(JobEntryNo.Trim(), 3036);
                                            }
                                            catch (Exception ex)
                                            {
                                                ajxmngr.Alert(ex.Message);
                                                //
                                                throw;
                                            }
                                        }

                                    }
                                    Sql_MyDataSet.AcceptChanges();
                                    Session["PP_TJobEntry_DataSet"] = Sql_MyDataSet;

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
        public void Cometchat_Activity(string varImpNo, int SSCID)
        {
            // Comet chat API call
            var client = new RestClient(Convert.ToString(ConfigurationManager.AppSettings["API_URL"]) + "/Mobile/Cometchat_DeleteGroup"); 

            client.Timeout = -1;
            var request = new RestRequest(Method.POST);
            request.AlwaysMultipartFormData = true;
            request.AddParameter("Cometchat", "{\"TransactionNumber\":\"" + varImpNo + "\",\"SSCID\":\"" + SSCID + "\",\"Notify\":\"" + true + "\"}");
            IRestResponse response = client.Execute(request);
            Console.WriteLine(response.Content);
        }
        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);

                Set_Control_Value_From_DataSet();
                if (Convert.ToBoolean((Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["InvoiceGenerated"]) == true)
                {
                    btnSave.Enabled = false;
                    btnSave_Top.Enabled = false;
                    lnkbtnApplyCoupons.Enabled = false;
                    lnkbtnApplyCoupons.Attributes.Add("onclick", "this.disabled=false;");
                }
                else
                {
                    //btnSave.Enabled = true;
                    //btnSave_Top.Enabled = true;
                    btnSave.Enabled = Convert.ToBoolean((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Update]["Hasprivilege"]);
                    btnSave_Top.Enabled = Convert.ToBoolean((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Update]["Hasprivilege"]);

                    if (cmbJobTypeSoftwareSubComponent.SelectedValue == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_New).ToString())
                    {
                        lnkbtnApplyCoupons.Enabled = true;
                    }
                    else
                    {
                        lnkbtnApplyCoupons.Enabled = false;
                        lnkbtnApplyCoupons.Attributes.Add("onclick", "this.disabled=false;");
                    }
                    //lnkbtnApplyCoupons.Attributes.Add("onclick", "this.disabled=true;");

                }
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
                if (Convert.ToBoolean((Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["InvoiceGenerated"]) == true)
                {
                    btnSave.Enabled = false;
                    btnSave_Top.Enabled = false;
                    lnkbtnApplyCoupons.Enabled = false;
                    lnkbtnApplyCoupons.Attributes.Add("onclick", "this.disabled=false;");
                }
                else
                {
                    btnSave.Enabled = Convert.ToBoolean((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Update]["Hasprivilege"]);
                    btnSave_Top.Enabled = Convert.ToBoolean((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Update]["Hasprivilege"]);

                    if (cmbJobTypeSoftwareSubComponent.SelectedValue == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_New).ToString())
                    {
                        lnkbtnApplyCoupons.Enabled = true;
                    }
                    else
                    {
                        lnkbtnApplyCoupons.Enabled = false;
                        lnkbtnApplyCoupons.Attributes.Add("onclick", "this.disabled=false;");
                    }
                    //lnkbtnApplyCoupons.Attributes.Add("onclick", "this.disabled=true;");
                }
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
                if (((varMoveToRecordCounter + 1) <= (Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(txtRecord.Text) - 1;
                    Set_Control_Value_From_DataSet();
                    if (Convert.ToBoolean((Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["InvoiceGenerated"]) == true)
                    {
                        btnSave.Enabled = false;
                        btnSave_Top.Enabled = false;
                        lnkbtnApplyCoupons.Enabled = false;
                        lnkbtnApplyCoupons.Attributes.Add("onclick", "this.disabled=false;");
                    }
                    else
                    {
                        btnSave.Enabled = Convert.ToBoolean((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Update]["Hasprivilege"]);
                        btnSave_Top.Enabled = Convert.ToBoolean((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Update]["Hasprivilege"]);

                        if (cmbJobTypeSoftwareSubComponent.SelectedValue == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_New).ToString())
                        {
                            lnkbtnApplyCoupons.Enabled = true;
                        }
                        else
                        {
                            lnkbtnApplyCoupons.Enabled = false;
                            lnkbtnApplyCoupons.Attributes.Add("onclick", "this.disabled=false;");
                        }
                        //lnkbtnApplyCoupons.Attributes.Add("onclick", "this.disabled=true;");
                    }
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
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["PP_TJobEntry_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["PP_TJobEntry_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobEntry].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();
                        //if (Convert.ToBoolean((Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["JobDelivered"]) == true)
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
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbThirdPartylab, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MThirdPartyLab, BL_Common.Common.Enum_ComboListType.Clt_Boundid, hdfOrganizationUnitID.Value);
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
                cmbThirdPartylab.Items.Clear();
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

        private void GetModuleWiseTeethNumberingSystem(short varModuleSoftwareSubComponentID, int varModuleID)
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            DataSet Sql_MyDataSet = new DataSet();
            Sql_MyDataSet = objWS_ProductionPlanning.PP_TJobEntry_Module_TeethNumberingSystem(varModuleSoftwareSubComponentID, varModuleID);
            if (varModuleSoftwareSubComponentID == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer))
            {
                setTeethNumberingLabel(Sql_MyDataSet);
            }
            else if (varModuleSoftwareSubComponentID == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct))
            {
                EnableProductWiseTeethNumber(Sql_MyDataSet);
            }
            objWS_ProductionPlanning.Dispose();
        }

        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);



            // BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            if (hdfOrganizationUnitID.Value != "")
            {
                DataRow My_DataRow;
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch_ForJobEntry, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow,
                    (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, txtCustomerCode.Text.Trim(), false, false, true, Convert.ToInt32(hdfParentCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentCustomerID.Value), 0);

                //hdfCustomerID.Value = My_DataRow["ID"].ToString();
                //txtCustomerCode.Text = My_DataRow["Code"].ToString();
                //txtCustomerDescription.Text = My_DataRow["Description"].ToString();
                //hdfIsGroupCustomer.Value = My_DataRow["IsGroupCustomer"].ToString();
                //hdfPreferenceFeedBackID.Value = My_DataRow["PreferenceFeedBackID"].ToString();
                //hdfBranchID.Value = My_DataRow["BranchID"].ToString();
                //txtBranchCode.Text = My_DataRow["BranchCode"].ToString();
                //txtBranch.Text = My_DataRow["Branch"].ToString();

                // hdfBranchID.Value = My_DataRow["BranchID"].ToString();  
                // txtBranchCode.Text = My_DataRow["BranchCode"].ToString();
                // txtBranch.Text = My_DataRow["Branch"].ToString();

                hdfCustomerID.Value = My_DataRow["ID"].ToString();
                txtCustomerCode.Text = My_DataRow["Code"].ToString();
                txtCustomerDescription.Text = My_DataRow["Description"].ToString();

                hdfIsGroupCustomer.Value = My_DataRow["IsGroupCustomer"].ToString();
                hdfPreferenceFeedBackID.Value = My_DataRow["PreferenceFeedBackID"].ToString();
                hdfDoctorID.Value = My_DataRow["DoctorID"].ToString();
                txtDoctorCode.Text = My_DataRow["Doctor"].ToString();

                if (hdfCustomerID.Value != "")
                {
                    hdfParentCustomerID.Value = My_DataRow["ParentCustomerID"].ToString();
                    txtParentCustomerCode.Text = My_DataRow["ParentCustomerCode"].ToString();
                    txtParentDescription.Text = My_DataRow["ParentCustomer"].ToString();
                    //start rupesh
                    try
                    {
                        DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                        SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().Get_Query_Information(Convert.ToInt32(hdfCustomerID.Value == "" ? "0" : hdfCustomerID.Value),
                                                                    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value),
                                                                     Convert.ToInt32(hdfBranchID.Value == "" ? "0" : hdfBranchID.Value),
                                                                      Convert.ToInt32(hdfDoctorID.Value == "" ? "0" : hdfDoctorID.Value));
                        grdQueryInfo.DataSource = SQL_MyDataSet_Detail_Information;
                        DataTable table;
                        table = SQL_MyDataSet_Detail_Information.Tables[0];
                        if (table != null)
                        {
                            if (table.Rows.Count > 0)
                            {
                                grdQueryInfo.DataBind();
                                tltpQueryInfo.Show();
                            }
                        }

                    }
                    catch (Exception ex)
                    {
                        ajxmngr.Alert(ex.Message);
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParentCustomerCode);
                    }
                    //end rupesh
                    if (My_DataRow["ProductID"].ToString() != "")
                    {
                        hdfProductID.Value = My_DataRow["ProductID"].ToString();
                        txtProductCode.Text = My_DataRow["ProductCode"].ToString();
                        txtProduct.Text = My_DataRow["Product"].ToString();
                    }

                    //if (hdfProductID.Value != "" && hdfJobDesign.Value != "" && hdfPreferenceFeedBackID.Value != "" && hdfPreferenceFeedBackID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType && hdfCustomerID.Value != "")
                    //{
                    //    Search_JobPreferenceDetail_Information(
                    //   Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"].ToString()),
                    //    Convert.ToInt32(ViewState["JobEntryID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["JobEntryID"].ToString()),
                    //    Convert.ToInt32(hdfProductID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProductID.Value),
                    //    Convert.ToInt32(hdfJobDesign.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobDesign.Value),
                    //    Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value));
                    //}
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpExpectedDeliveryDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }

                //if (hdfCustomerID.Value != "" && Convert.ToBoolean(hdfIsGroupCustomer.Value == "" ? false.ToString() : hdfIsGroupCustomer.Value) == false)
                //{
                //    GetModuleWiseTeethNumberingSystem(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer), Convert.ToInt32(hdfCustomerID.Value));
                //}
                //else
                //{
                //    ClearLable();
                //}

                //hdfDoctorID.Value = "";
                //txtDoctorCode.Text = "";

                if (Convert.ToBoolean(hdfIsGroupCustomer.Value == "" ? false.ToString() : hdfIsGroupCustomer.Value) == false)
                {
                    hdfReferenceCustomerID.Value = hdfCustomerID.Value;
                    txtReferenceCustomerCode.Text = txtCustomerCode.Text;
                    txtReferenceCustomer.Text = txtCustomerDescription.Text;

                    hdfBranchID.Value = My_DataRow["BranchID"].ToString();
                    txtBranchCode.Text = My_DataRow["BranchCode"].ToString();
                    txtBranch.Text = My_DataRow["Branch"].ToString();

                    grdTeethNumberFreshInformation.Columns[pconst_grdTeethNumberFreshInformation_ColIndex_RefPrice].Visible = false;

                    if (Convert.ToInt32(hdfReferenceCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceCustomerID.Value) > 0)
                    {
                        objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                        //if (objWS_ProductionPlanning.Check_SD_MCustomer_Credit_Block(Convert.ToInt32(hdfReferenceCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceCustomerID.Value), objLogin_Information.LoginCompanyID) == true)
                        string varErrorMsg = "";
                        varErrorMsg = objWS_ProductionPlanning.Check_SD_MCustomer_Credit_Block_New(Convert.ToInt32(hdfReferenceCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceCustomerID.Value), objLogin_Information.LoginCompanyID, 0);
                        if (varErrorMsg != "")
                        {
                            hdfCustomerID.Value = "";
                            txtCustomerCode.Text = "";
                            txtCustomerDescription.Text = "";
                            hdfReferenceCustomerID.Value = "";
                            txtReferenceCustomerCode.Text = "";
                            txtReferenceCustomer.Text = "";
                            hdfBranchID.Value = "";
                            txtBranchCode.Text = "";
                            txtBranch.Text = "";
                            hdfDoctorID.Value = "";
                            txtDoctorCode.Text = "";

                            //ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyOne]["Description"].ToString());
                            ajxmngr.Alert(varErrorMsg);
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                            return;
                        }
                        objWS_ProductionPlanning.Dispose();
                    }
                    txtReferenceCustomerCode.ReadOnly = true;
                    imgbtnReferenceCustomer.Enabled = false;
                    if (hdfBranchID.Value != "" && hdfBranchID.Value != "0")
                        txtDoctorCode_Search(sender, e);

                    //if (hdfCustomerID.Value != "" && hdfCustomerID.Value != "0")
                    //    txtBranchCode_TextChange(sender, e);
                }
                else
                {
                    hdfReferenceCustomerID.Value = "";
                    txtReferenceCustomerCode.Text = "";
                    txtReferenceCustomer.Text = "";
                    txtReferenceCustomerCode.ReadOnly = false;
                    imgbtnReferenceCustomer.Enabled = true;
                    grdTeethNumberFreshInformation.Columns[pconst_grdTeethNumberFreshInformation_ColIndex_RefPrice].Visible = true;
                }

            }
            else
            {
                txtCustomerCode.Text = "";
                ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                rdmulpageJobEntryInformation.SelectedIndex = 0;
                rdtabJobEntryInformation.SelectedIndex = 0;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                grdTeethNumberFreshInformation.Columns[pconst_grdTeethNumberFreshInformation_ColIndex_RefPrice].Visible = false;
            }

            ViewState["ImageButtonClicked"] = false;


        }

        private void EnableProductWiseTeethNumber(DataSet Sql_MyDataSet)
        {
            if (Sql_MyDataSet.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < Sql_MyDataSet.Tables[0].Rows.Count; i++)
                {
                    if (i < 16)
                    {
                        if (cmbJobTypeSoftwareSubComponent.SelectedValue == "3038" && ((grdTeethLeft.Items[0][Sql_MyDataSet.Tables[0].Rows[i][pconst_ToothNumberSequenceID].ToString()].Controls[0] as CheckBox).Checked == false))
                        {
                            (grdTeethLeft.Items[0][Sql_MyDataSet.Tables[0].Rows[i][pconst_ToothNumberSequenceID].ToString()].Controls[0] as CheckBox).Enabled = false;
                        }
                        else
                        {
                            (grdTeethLeft.Items[0][Sql_MyDataSet.Tables[0].Rows[i][pconst_ProductToothNumberSequenceID].ToString()].Controls[0] as CheckBox).Enabled = Convert.ToBoolean(Sql_MyDataSet.Tables[0].Rows[i][pconst_AvailableTeethNumber]);
                            if (grdShadeLeft.Items.Count > 0)
                                (grdShadeLeft.Items[0][Sql_MyDataSet.Tables[0].Rows[i][pconst_ProductToothNumberSequenceID].ToString()].Controls[0] as TextBox).Enabled = (Convert.ToBoolean(Sql_MyDataSet.Tables[0].Rows[i][pconst_AvailableTeethNumber]));
                            if (grdShadeLeft.Items.Count > 1)
                                (grdShadeLeft.Items[1][Sql_MyDataSet.Tables[0].Rows[i][pconst_ProductToothNumberSequenceID].ToString()].Controls[0] as TextBox).Enabled = (Convert.ToBoolean(Sql_MyDataSet.Tables[0].Rows[i][pconst_AvailableTeethNumber]));
                        }

                    }
                    else
                    {
                        if (cmbJobTypeSoftwareSubComponent.SelectedValue == "3038" && ((grdTeethRight.Items[0][Sql_MyDataSet.Tables[0].Rows[i][pconst_ToothNumberSequenceID].ToString()].Controls[0] as CheckBox).Checked == false))
                        {
                            (grdTeethRight.Items[0][Sql_MyDataSet.Tables[0].Rows[i][pconst_ToothNumberSequenceID].ToString()].Controls[0] as CheckBox).Enabled = false;
                        }
                        else
                        {
                            (grdTeethRight.Items[0][Sql_MyDataSet.Tables[0].Rows[i][pconst_ProductToothNumberSequenceID].ToString()].Controls[0] as CheckBox).Enabled = Convert.ToBoolean(Sql_MyDataSet.Tables[0].Rows[i][pconst_AvailableTeethNumber]);
                            if (grdShadeRight.Items.Count > 0)
                                (grdShadeRight.Items[0][Sql_MyDataSet.Tables[0].Rows[i][pconst_ProductToothNumberSequenceID].ToString()].Controls[0] as TextBox).Enabled = (Convert.ToBoolean(Sql_MyDataSet.Tables[0].Rows[i][pconst_AvailableTeethNumber]));
                            if (grdShadeRight.Items.Count > 1)
                                (grdShadeRight.Items[1][Sql_MyDataSet.Tables[0].Rows[i][pconst_ProductToothNumberSequenceID].ToString()].Controls[0] as TextBox).Enabled = (Convert.ToBoolean(Sql_MyDataSet.Tables[0].Rows[i][pconst_AvailableTeethNumber]));

                        }
                    }
                }
                //grdTeethLeft.Rebind();
                //grdTeethRight.Rebind();

            }
        }


        private void setTeethNumberingLabel(DataSet Sql_MyDataSet)
        {
            if (Sql_MyDataSet.Tables[0].Rows.Count > 0)
            {
                int varRowIndex = 0;
                for (int i = 1; i <= 17; i++)
                {
                    if (i == 9)
                    {
                        i++;
                    }
                    grdTeethLeft.Columns[i].HeaderText = Sql_MyDataSet.Tables[0].Rows[0][varRowIndex].ToString();
                    grdTeethRight.Columns[i].HeaderText = Sql_MyDataSet.Tables[0].Rows[0][(varRowIndex + 16)].ToString();
                    varRowIndex++;
                }
                grdTeethLeft.Rebind();
                grdTeethRight.Rebind();


            }
        }
        private void DesableAllTeeth()
        {
            for (int i = 1; i <= 16; i++)
            {
                (grdTeethLeft.Items[0][i.ToString()].Controls[0] as CheckBox).Enabled = true;
                if (grdShadeLeft.Items.Count > 0)
                    (grdShadeLeft.Items[0][i.ToString()].Controls[0] as TextBox).Enabled = true;
                if (grdShadeLeft.Items.Count > 1)
                    (grdShadeLeft.Items[1][i.ToString()].Controls[0] as TextBox).Enabled = true;

            }
            for (int i = 17; i <= 32; i++)
            {
                (grdTeethRight.Items[0][i.ToString()].Controls[0] as CheckBox).Enabled = true;
                if (grdShadeRight.Items.Count > 0)
                    (grdShadeRight.Items[0][i.ToString()].Controls[0] as TextBox).Enabled = true;
                if (grdShadeRight.Items.Count > 1)
                    (grdShadeRight.Items[1][i.ToString()].Controls[0] as TextBox).Enabled = true;

            }
        }
        private void ClearLable()
        {
            for (int i = 1; i <= 17; i++)
            {
                grdTeethLeft.Columns[i].HeaderText = "";
                grdTeethRight.Columns[i].HeaderText = "";
            }

        }

        protected void txtParentCustomerCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfOrganizationUnitID.Value != "")
            {
                DataRow My_DataRow;
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtParentCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtParentCustomerCode.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, txtParentCustomerCode.Text.Trim(), true, false, true, 0, 0);
                hdfParentCustomerID.Value = My_DataRow["ID"].ToString();
                txtParentCustomerCode.Text = My_DataRow["Code"].ToString();
                txtParentDescription.Text = My_DataRow["Description"].ToString();
                ViewState["ImageButtonClicked"] = false;
                if (My_DataRow["Description"].ToString() != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatient);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParentCustomerCode);
                }
            }
            else
            {
                ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                rdmulpageJobEntryInformation.SelectedIndex = 0;
                rdtabJobEntryInformation.SelectedIndex = 0;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        protected void txtReferenceCustomerCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfOrganizationUnitID.Value != "")
            {
                if (hdfCustomerID.Value != "")
                {
                    DataRow My_DataRow;
                    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtReferenceCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtReferenceCustomerCode.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, txtReferenceCustomerCode.Text.Trim(), false, true, true, 0, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value));
                    hdfReferenceCustomerID.Value = My_DataRow["ID"].ToString();
                    txtReferenceCustomerCode.Text = My_DataRow["Code"].ToString();
                    txtReferenceCustomer.Text = My_DataRow["Description"].ToString();
                    hdfBranchID.Value = My_DataRow["BranchID"].ToString();
                    txtBranchCode.Text = My_DataRow["BranchCode"].ToString();
                    txtBranch.Text = My_DataRow["Branch"].ToString();
                    ViewState["ImageButtonClicked"] = false;
                    if (My_DataRow["Description"].ToString() != "")
                    {
                        objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                        string varErrorMsg = "";
                        //if (objWS_ProductionPlanning.Check_SD_MCustomer_Credit_Block(Convert.ToInt32(hdfReferenceCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceCustomerID.Value), objLogin_Information.LoginCompanyID) == true)
                        varErrorMsg = objWS_ProductionPlanning.Check_SD_MCustomer_Credit_Block_New(Convert.ToInt32(hdfReferenceCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceCustomerID.Value), objLogin_Information.LoginCompanyID, 0);
                        if (varErrorMsg != "")
                        {
                            hdfReferenceCustomerID.Value = "";
                            txtReferenceCustomerCode.Text = "";
                            txtReferenceCustomer.Text = "";
                            hdfBranchID.Value = "";
                            txtBranchCode.Text = "";
                            txtBranch.Text = "";
                            hdfDoctorID.Value = "";
                            txtDoctorCode.Text = "";
                            ajxmngr.Alert(varErrorMsg);
                            //ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyOne]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceCustomerCode);
                            return;
                        }
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBranchCode);
                        if (hdfBranchID.Value != "" && hdfBranchID.Value != "0")
                            txtDoctorCode_Search(sender, e);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceCustomerCode);
                    }
                }
                else
                {
                    ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
            }
            else
            {
                ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                rdmulpageJobEntryInformation.SelectedIndex = 0;
                rdtabJobEntryInformation.SelectedIndex = 0;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
            //objWS_ProductionPlanning.Dispose();
        }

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
                txtShadeGuideCode.Text = Sql_MyDataSet.Tables[0].Rows[0]["Code"].ToString();
                txtShadeGuide.Text = Sql_MyDataSet.Tables[0].Rows[0]["Description"].ToString();
            }
            objWS_ProductionPlanning.Dispose();
        }

        protected void txtProductCode_TextChanged(object sender, EventArgs e)
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            if (hdfProductID.Value != "" && hdfProductID.Value != "0")
            {
                BL_Common.Error_Message.ShowConfirm((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFour]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_Product"] = true;
                return;
            }
            if (hdfShadeGuide.Value == "")
            {
                txtProductCode.Text = "";
                ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                rdmulpageJobEntryInformation.SelectedIndex = 0;
                rdtabJobEntryInformation.SelectedIndex = 0;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShadeGuideCode);
                return;
            }
            else if (hdfCustomerID.Value == "")
            {
                txtProductCode.Text = "";
                ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                rdmulpageJobEntryInformation.SelectedIndex = 1;
                rdtabJobEntryInformation.SelectedIndex = 1;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                return;

            }
            else if (hdfReferenceCustomerID.Value == "")
            {
                txtProductCode.Text = "";
                ajxmngr.Alert("Please Provide Reference Customer");
                rdmulpageJobEntryInformation.SelectedIndex = 1;
                rdtabJobEntryInformation.SelectedIndex = 1;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceCustomerCode);
                return;

            }
            else
            {
                string varMessage = "";
                new BL_Common.Form_Common_Method().Validate_Customerwise_Product(txtProductCode.Text.Trim(), Convert.ToInt32(hdfReferenceCustomerID.Value == "" ? "0" : hdfReferenceCustomerID.Value), Convert.ToDateTime(dtpTransactiondate.SelectedDate), out varMessage, 0);
                if (varMessage != "")
                {
                    txtProductCode.Text = "";
                    hdfProductID.Value = "";
                    txtProduct.Text = "";
                    ajxmngr.Alert(varMessage);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductCode);
                    return;
                }
                DataRow My_DataRow;
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct_Customer,
                    txtProductCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtProductCode.ID, out My_DataRow,
                    txtProductCode.Text.Trim(), Convert.ToInt32(hdfReferenceCustomerID.Value == "" ? "0" : hdfReferenceCustomerID.Value), Convert.ToString(hdfSharedRequiredID.Value == "" ? "0" : hdfSharedRequiredID.Value));
                if ((My_DataRow["ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_DataRow["ID"].ToString()) != "0")
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    hdfDefultProcessPlanID.Value = objWS_ProductionPlanning.PP_TJobEntry_Default_Process_Plan_OU(Convert.ToInt32(My_DataRow["ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_DataRow["ID"].ToString()), Convert.ToInt32(hdfOrganizationUnitID.Value), Convert.ToInt32(cmbCaseType.SelectedValue == "" ? "0" : cmbCaseType.SelectedValue)).ToString();

                    if (Convert.ToInt32(hdfDefultProcessPlanID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDefultProcessPlanID.Value) != 0)
                    {
                        hdfProductID.Value = My_DataRow["ID"].ToString();
                        txtProductCode.Text = My_DataRow["Code"].ToString();
                        txtProduct.Text = My_DataRow["Description"].ToString();
                        hdfAlloyID.Value = My_DataRow["AlloyID"].ToString();
                        hdfAlloyCode.Value = My_DataRow["AlloyCode"].ToString();
                        hdfAlloy.Value = My_DataRow["Alloy"].ToString();
                        hdfUserCanChangeAlloy.Value = My_DataRow["UserCanChangeAlloy"].ToString();
                        hdfSharedRequiredID.Value = My_DataRow["RequiredShared"].ToString();


                        ViewState["ImageButtonClicked"] = false;
                        if (My_DataRow["Description"].ToString() != "")
                        {
                            GetModuleWiseTeethNumberingSystem(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct), Convert.ToInt32(hdfProductID.Value));
                            GetModuleWiseTeethNumberingSystem(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer), Convert.ToInt32(hdfCustomerID.Value));
                            ViewState["SetReadOnlyColumn_grdTeethLeft"] = true;
                            ViewState["SetReadOnlyColumn_grdTeethRight"] = true;
                            AddShadesAttribute(true);
                            ViewState["hdfProductID"] = hdfProductID.Value;
                            ViewState["ProductID"] = hdfProductID.Value;
                            ViewState["txtProductCode"] = txtProductCode.Text;
                            ViewState["txtProduct"] = txtProduct.Text;
                            ViewState["hdfAlloyID"] = hdfAlloyID.Value;
                            ViewState["hdfAlloyCode"] = hdfAlloyCode.Value;
                            ViewState["hdfAlloy"] = hdfAlloy.Value;
                            ViewState["hdfUserCanChangeAlloy"] = hdfUserCanChangeAlloy.Value;
                            ViewState["hdfDefultProcessPlanID"] = hdfDefultProcessPlanID.Value;

                            txtJobDesignCode.Text = "";
                            txtJobDesign.Text = "";
                            hdfJobDesign.Value = "";
                            if (hdfProductID.Value != "" && hdfJobDesign.Value != "" && hdfDefultProcessPlanID.Value != "")
                            {

                                ClearControls(false);
                                ViewState["SetReadOnlyColumn_grdTeethLeft"] = false;
                                ViewState["SetReadOnlyColumn_grdTeethRight"] = false;
                                GetModuleWiseTeethNumberingSystem(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct), Convert.ToInt32(hdfProductID.Value));
                                AddShadesAttribute(true);
                            }
                            else
                            {
                                AddShadesAttribute(false);
                                // DesableAllTeeth();
                            }

                            //if (hdfProductID.Value != "" && hdfJobDesign.Value != "" && hdfDefultProcessPlanID.Value != "")
                            //{
                            //    GetModuleWiseTeethNumberingSystem(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct), Convert.ToInt32(hdfProductID.Value));
                            //    GetModuleWiseTeethNumberingSystem(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer), Convert.ToInt32(hdfCustomerID.Value));

                            //    //ClearControls(false);
                            //   // AddShadesAttribute(true);
                            //    ViewState["ProcessPlanID"] = hdfDefultProcessPlanID.Value;
                            //    ViewState["ProductID"] = hdfProductID.Value;
                            //   // ViewState["JobDesignID"] = hdfJobDesign.Value;
                            //    // Set_Grid_Value_From_DataSet_StageInformation(0, 0, Convert.ToInt32(hdfProductID.Value), Convert.ToInt32(hdfDefultProcessPlanID.Value), Convert.ToInt32(hdfJobDesign.Value), false, false);
                            //    //grdFreshStageInfo.Rebind();
                            //    //if (hdfPreferenceFeedBackID.Value != "" && hdfPreferenceFeedBackID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType && hdfCustomerID.Value != "")
                            //    //{
                            //    //    Search_JobPreferenceDetail_Information(
                            //    //    Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"].ToString()),
                            //    //    Convert.ToInt32(ViewState["JobEntryID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["JobEntryID"].ToString()),
                            //    //    Convert.ToInt32(hdfProductID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProductID.Value),
                            //    //    Convert.ToInt32(hdfJobDesign.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobDesign.Value),
                            //    //    Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value));
                            //    //}
                            //}

                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobDesignCode);


                        }
                        else
                        {
                            // AddShadesAttribute(false);
                            // DesableAllTeeth();
                            // ClearControls(false);
                            //ClearLable();
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductCode);
                        }
                    }
                    else
                    {
                        hdfProductID.Value = "";
                        txtProductCode.Text = "";
                        txtProduct.Text = "";
                        ajxmngr.Alert("Please provide product having process mapped with organization unit");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductCode);
                    }
                }
                else
                {
                    hdfProductID.Value = "";
                    txtProductCode.Text = "";
                    txtProduct.Text = "";

                }
                objWS_ProductionPlanning.Dispose();
            }

            int varproductID = 0;
            DataSet ds = new DataSet();  //add by rupesh on 07Nov2020
            ds = new BL_Common.Form_Common_Method().usp_Get_ProductPrice_ByProductID((Convert.ToInt32(hdfProductID.Value == "" ? "0" : hdfProductID.Value)));
            if (ds.Tables[0].Rows.Count > 0)
            {
                varproductID = Convert.ToInt32(ds.Tables[0].Rows[0]["ProductID"].ToString() == "" ? "0" : ds.Tables[0].Rows[0]["ProductID"]);

            }

            if (hdfProductID.Value == Convert.ToString(varproductID))
            {
                chkIsProductPriceChange.Visible = true;
            }
            else
            {
                chkIsProductPriceChange.Visible = false;
            }
        }

        private void DesignWiseStage()
        {
            if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == false)
            {
                if (ViewState["ProductID"].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    chkDesignWiseStage.Enabled = true;
                }
                else if (ViewState["ProductID"].ToString() != BL_Common.Common.Const_Zero_Value_In_String_DataType && ViewState["ProductID"].ToString() != hdfProductID.Value)
                {
                    chkDesignWiseStage.Enabled = true;
                }
                else
                {
                    chkDesignWiseStage.Enabled = false;
                }
            }
            else
            {
                chkDesignWiseStage.Enabled = false;
            }
            ViewState["ProductID"] = hdfProductID.Value;

        }

        protected void txtJobDesignCode_TextChanged(object sender, EventArgs e)
        {
            if (hdfJobDesign.Value != "")
            {
                BL_Common.Error_Message.ShowConfirm((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_JobDesign"] = true;
                return;
            }
            if (hdfShadeGuide.Value == "")
            {
                txtJobDesignCode.Text = "";
                ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                rdmulpageJobEntryInformation.SelectedIndex = 0;
                rdtabJobEntryInformation.SelectedIndex = 0;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShadeGuide);
                return;
            }
            else if (hdfCustomerID.Value == "")
            {
                txtJobDesignCode.Text = "";
                ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                rdmulpageJobEntryInformation.SelectedIndex = 1;
                rdtabJobEntryInformation.SelectedIndex = 1;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                return;
            }
            else if (hdfProductID.Value == "")
            {
                txtJobDesignCode.Text = "";
                ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductCode);
                return;
            }
            else
            {
                DataRow My_DataRow;

                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobDesign, txtJobDesignCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtJobDesignCode.ID, out My_DataRow);
                hdfJobDesign.Value = My_DataRow["ID"].ToString();
                txtJobDesignCode.Text = My_DataRow["Code"].ToString();
                txtJobDesign.Text = My_DataRow["Description"].ToString();
                ViewState["ImageButtonClicked"] = false;
                if (My_DataRow["Description"].ToString() != "")
                {
                    ViewState["hdfJobDesign"] = hdfJobDesign.Value;
                    ViewState["JobDesignID"] = hdfJobDesign.Value;
                    ViewState["txtJobDesignCode"] = txtJobDesignCode.Text;
                    ViewState["txtJobDesign"] = txtJobDesign.Text;

                    if (hdfProductID.Value != "" && hdfJobDesign.Value != "" && hdfDefultProcessPlanID.Value != "")
                    {
                        Set_OtherDetail_Dataset();
                        ClearControls(false);
                        ViewState["SetReadOnlyColumn_grdTeethLeft"] = false;
                        ViewState["SetReadOnlyColumn_grdTeethRight"] = false;
                        GetModuleWiseTeethNumberingSystem(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct), Convert.ToInt32(hdfProductID.Value));

                        AddShadesAttribute(true);
                        //txt_grdShadeLeft_TextChanged(sender, e);
                    }
                    else
                    {
                        AddShadesAttribute(false);
                        // DesableAllTeeth();
                    }
                    ViewState["ProcessPlanID"] = hdfDefultProcessPlanID.Value;
                    ViewState["ProductID"] = hdfProductID.Value;
                    ViewState["JobDesignID"] = hdfJobDesign.Value;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTeethNumber_Input);
                }
                else
                {
                    //AddShadesAttribute(false);
                    //DesableAllTeeth();
                    //ClearControls(false);
                    ViewState["SetReadOnlyColumn_grdTeethLeft"] = false;
                    ViewState["SetReadOnlyColumn_grdTeethRight"] = false;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobDesignCode);
                }

                //if (My_DataRow["Description"].ToString() != "")
                //{
                //if (hdfProductID.Value != "" && hdfJobDesign.Value != "" && hdfDefultProcessPlanID.Value != "")
                //{
                //    //GetModuleWiseTeethNumberingSystem(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct), Convert.ToInt32(hdfProductID.Value));                   
                //    AddShadesAttribute(true);
                //    ClearControls(false);
                //    ViewState["ProcessPlanID"] = hdfDefultProcessPlanID.Value;
                //    ViewState["ProductID"] = hdfProductID.Value;
                //    ViewState["JobDesignID"] = hdfJobDesign.Value;
                //    //Set_Grid_Value_From_DataSet_StageInformation(0, 0, Convert.ToInt32(hdfProductID.Value), Convert.ToInt32(hdfDefultProcessPlanID.Value), Convert.ToInt32(hdfJobDesign.Value), false, false);
                //    //grdFreshStageInfo.Rebind();
                //    //if (hdfPreferenceFeedBackID.Value != "" && hdfPreferenceFeedBackID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType && hdfCustomerID.Value != "")
                //    //{
                //    //    Search_JobPreferenceDetail_Information(
                //    //   Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"].ToString()),
                //    //    Convert.ToInt32(ViewState["JobEntryID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["JobEntryID"].ToString()),
                //    //    Convert.ToInt32(hdfProductID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProductID.Value),
                //    //    Convert.ToInt32(hdfJobDesign.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobDesign.Value),
                //    //    Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value));
                //    //}
                //}
                //}
                //else
                //{
                //    AddShadesAttribute(false);
                //    DesableAllTeeth();
                //    ClearControls(false);
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobDesignCode);
                //}
                //txtJobDesignCode.Attributes.Add("OnKeypress", "SetPreFerenceGrid('" + grdShadeLeft.ClientID + "');return false");
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Key", "Checked();", true);
            }
        }

        protected void txtShadeGuideCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MShadeGuide, txtShadeGuideCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtShadeGuideCode.ID, out My_DataRow);
            hdfShadeGuide.Value = My_DataRow["ID"].ToString();
            txtShadeGuideCode.Text = My_DataRow["Code"].ToString();
            txtShadeGuide.Text = My_DataRow["Description"].ToString();
            if (My_DataRow["Description"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, rdtabJobEntryInformation);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShadeGuideCode);
            }
        }

        protected void txtIncomingCourierCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, txtIncomingCourierCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtIncomingCourierCode.ID, out My_DataRow);
            hdfCourierID.Value = My_DataRow["ID"].ToString();
            txtIncomingCourierCode.Text = My_DataRow["Code"].ToString();
            txtIncomingCourierName.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["Description"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIncomingCourierAWBNo);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIncomingCourierCode);
            }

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

                                    //if ((bool)ViewState["ScreenInEditMode"] == true)
                                    //{
                                    //    // delete from job entry details as to change new process plan....
                                    //    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                                    //    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_TJobEntryProductDetail_DataSet"];
                                    //    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows.Count; i++)
                                    //    {
                                    //        objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                                    //        objWS_ProductionPlanning.Delete_JobEntry_Detail_Information_OnDigitalChange((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, Convert.ToInt32(ViewState["JobEntryID"]), Convert.ToInt32(ViewState["ReferenceID"]), SQL_MyDataSet_Detail_Information);
                                    //    }
                                    //}

                                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["JobEntryID"]), Convert.ToInt32(ViewState["ReferenceID"]), true, false);


                                    if (ViewState["PP_TJobEntry_TeethDetail_DataSet"] != null)
                                    {
                                        (ViewState["PP_TJobEntry_TeethDetail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                                    }
                                    if (Session[BL_Common.Common.Const_JobEntry_ToothPreference_Session] != null)
                                    {
                                        (Session[BL_Common.Common.Const_JobEntry_ToothPreference_Session] as DataSet).Tables[0].Rows.Clear();
                                    }

                                    DataSet SQL_MyDataSet_Detail_Information1 = new DataSet();
                                    SQL_MyDataSet_Detail_Information1 = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdProcessDetail);
                                    ViewState["ProcessDetail"] = SQL_MyDataSet_Detail_Information1;

                                    (ViewState["PP_TJobEntryProductStageDetail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                                    grdFreshStageInfo.Rebind();

                                    ClearOtherDetails();

                                    grdTeethNumberFreshInformation.Rebind();
                                    ViewState["SetReadOnlyColumn_grdShadeLeft"] = true;
                                    ViewState["SetReadOnlyColumn_grdTeethLeft"] = true;
                                    ViewState["SetReadOnlyColumn_grdTeethRight"] = true;
                                    ViewState["SetReadOnlyColumn_grdShadeRight"] = true;
                                    ViewState["ProductID"] = 0;
                                    txtProductCode.Text = "";
                                    txtProduct.Text = "";
                                    hdfProductID.Value = "";
                                    txtJobDesignCode.Text = "";
                                    hdfDefultProcessPlanID.Value = "";
                                    txtJobDesign.Text = "";
                                    txtCouponCode.Text = "";
                                    hdfJobDesign.Value = "";
                                    lnkbtnProcess.Visible = false;
                                    grdFreshStageInfo.DataSource = (ViewState["PP_TJobEntryProductStageDetail_DataSet"] as DataSet).Tables[0].Select("ProductID = " + ViewState["ProductID"] + " and JobDesignID= " + ViewState["JobDesignID"]);
                                    grdFreshStageInfo.DataBind();
                                    txtTeethNumber_Input.Text = "";
                                    chkIsProductChange.Checked = false;

                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductCode);
                                }
                                else
                                {
                                    cmbCaseType.SelectedValue = Convert.ToInt32(ViewState["CaseType"]).ToString();
                                    //if (Convert.ToByte(ViewState["CaseType"]) == 0)
                                    //{
                                    //    //chkIsDigitalCase.Checked = !chkIsDigitalCase.Checked;
                                    //}
                                }
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbCaseType.ID.ToString(), false);
                                ViewState["ConfirmationPostBack_RefDocCode"] = false;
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
                            if (Convert.ToBoolean(ViewState["ConfirmationPostBack_FullAndFinal"]) == true)
                            {
                                if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                                {
                                    UnSelectAllStageConfirmation();
                                }
                                else
                                {
                                    chkFullAndFinal.Checked = false;
                                }
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, chkFullAndFinal.ID.ToString(), false);
                                ViewState["ConfirmationPostBack_FullAndFinal"] = false;
                            }
                            if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Product"]) == true)
                            {
                                if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                                {
                                    //if (ViewStateOtherInfo == null)
                                    //    ViewStateOtherInfo = new List<BL_Common.PP_TJobEntry_OtherInfoDTO>();

                                    //if (ViewStateOtherInfo == null)
                                    //    ViewStateOtherInfo = new List<BL_Common.PP_TJobEntry_OtherInfoDTO>();

                                    //BL_Common.PP_TJobEntry_OtherInfoDTO objOtherInfo = new BL_Common.PP_TJobEntry_OtherInfoDTO();
                                    //if (ViewStateOtherInfo.Count > 0)
                                    //{
                                    //    ViewStateOtherInfo.Find(x => x.ProductID == Convert.ToInt32(hdfProductID.Value == "" ? "0" : hdfProductID.Value) && x.JobDesignID == Convert.ToInt32(hdfJobDesign.Value == "" ? "0" : hdfJobDesign.Value)).delete = true;
                                    //}
                                    hdfProductID.Value = "";
                                    //txtProductCode.Text = "";
                                    //txtProduct.Text = "";
                                    //hdfAlloyID.Value = "";
                                    //hdfAlloyCode.Value = "";
                                    //hdfAlloy.Value = "";
                                    //hdfUserCanChangeAlloy.Value = "";
                                    //hdfDefultProcessPlanID.Value = "";
                                    ClearControls(false);
                                    DesableAllTeeth();
                                    SetMultipleShadeIndication(0, 0);
                                    SetMultipleToothPreferenceDetailIndication(0, 0);//**
                                    AddShadesAttribute(false);
                                    txtProductCode_TextChanged(sender, e);
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductCode);
                                }
                                else
                                {
                                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                                    hdfDefultProcessPlanID.Value = objWS_ProductionPlanning.PP_TJobEntry_Default_Process_Plan_OU(Convert.ToInt32(ViewState["hdfProductID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["hdfProductID"].ToString()), Convert.ToInt32(hdfOrganizationUnitID.Value), Convert.ToInt32(cmbCaseType.SelectedValue == "" ? "0" : cmbCaseType.SelectedValue)).ToString();
                                    if (Convert.ToInt32(hdfDefultProcessPlanID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDefultProcessPlanID.Value) != 0)
                                    {
                                        hdfProductID.Value = ViewState["hdfProductID"].ToString();
                                        txtProductCode.Text = ViewState["txtProductCode"].ToString();
                                        txtProduct.Text = ViewState["txtProduct"].ToString();
                                        hdfAlloyID.Value = ViewState["hdfAlloyID"].ToString();
                                        hdfAlloyCode.Value = ViewState["hdfAlloyCode"].ToString();
                                        hdfAlloy.Value = ViewState["hdfAlloy"].ToString();
                                        hdfUserCanChangeAlloy.Value = ViewState["hdfUserCanChangeAlloy"].ToString();
                                        //hdfDefultProcessPlanID.Value = ViewState["hdfDefultProcessPlanID"].ToString();
                                    }
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobDesignCode);

                                }
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtProductCode.ID.ToString(), false);
                                ViewState["ConfirmationPostBack_Product"] = false;
                                hdfSoftwareSubComponentID.Value = "";

                            }
                            if (Convert.ToBoolean(ViewState["ConfirmationPostBack_JobDesign"]) == true)
                            {
                                if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                                {
                                    //if (ViewStateOtherInfo == null)
                                    //    ViewStateOtherInfo = new List<BL_Common.PP_TJobEntry_OtherInfoDTO>();

                                    //BL_Common.PP_TJobEntry_OtherInfoDTO objOtherInfo = new BL_Common.PP_TJobEntry_OtherInfoDTO();
                                    //if (ViewStateOtherInfo.Count > 0)
                                    //{
                                    //    ViewStateOtherInfo.Find(x => x.ProductID == Convert.ToInt32(hdfProductID.Value == "" ? "0" : hdfProductID.Value) && x.JobDesignID == Convert.ToInt32(hdfJobDesign.Value == "" ? "0" : hdfJobDesign.Value)).delete = true;
                                    //}

                                    hdfJobDesign.Value = "";
                                    //txtJobDesignCode.Text = "";
                                    //txtJobDesign.Text = "";
                                    ClearControls(false);
                                    DesableAllTeeth();
                                    SetMultipleShadeIndication(0, 0);
                                    SetMultipleToothPreferenceDetailIndication(0, 0);//**
                                    AddShadesAttribute(false);
                                    txtJobDesignCode_TextChanged(sender, e);
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobDesignCode);
                                }
                                else
                                {
                                    hdfJobDesign.Value = ViewState["hdfJobDesign"].ToString();
                                    txtJobDesignCode.Text = ViewState["txtJobDesignCode"].ToString();
                                    txtJobDesign.Text = ViewState["txtJobDesign"].ToString();
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTeethNumber_Input);
                                }
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtJobDesignCode.ID.ToString(), false);
                                ViewState["ConfirmationPostBack_JobDesign"] = false;
                                hdfSoftwareSubComponentID.Value = "";
                            }
                        }
                        break;

                    case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                        {
                            BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry);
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
                                                    if (hdfCustomerID.Value != "")
                                                    {
                                                        //GetModuleWiseTeethNumberingSystem(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer), Convert.ToInt32(hdfCustomerID.Value));
                                                    }
                                                    if (hdfReferenceJobEntryID.Value != "" && hdfReferenceJobEntryReferenceID.Value != "")
                                                    {
                                                        SearchReferenceInfo();
                                                        SetTeethAndStageDetails(Convert.ToInt32(hdfReferenceJobEntryID.Value), Convert.ToInt32(hdfReferenceJobEntryReferenceID.Value), true, chkFullAndFinal.Checked);

                                                    }
                                                    else
                                                    {
                                                        Clear_Page_Control();
                                                    }
                                                    if (hdfProductID.Value != "" && hdfJobDesign.Value != "" && hdfPreferenceFeedBackID.Value != "" && hdfPreferenceFeedBackID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType && hdfCustomerID.Value != "")
                                                    {
                                                        Search_JobPreferenceDetail_Information(
                                                       Convert.ToInt32(hdfReferenceJobEntryReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceJobEntryReferenceID.Value),
                                                        Convert.ToInt32(hdfReferenceJobEntryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceJobEntryID.Value),
                                                        Convert.ToInt32(hdfProductID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProductID.Value),
                                                        Convert.ToInt32(hdfJobDesign.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobDesign.Value),
                                                        Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value));
                                                    }

                                                }
                                            }
                                            break;
                                        //case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch:
                                        //    {

                                        //    }
                                        //    break;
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
                                                        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbThirdPartylab, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MThirdPartyLab, BL_Common.Common.Enum_ComboListType.Clt_Boundid, hdfOrganizationUnitID.Value);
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
                                                        cmbThirdPartylab.Items.Clear();
                                                        cmbNumberingType.Items.Clear();
                                                        txtNumberingTypeDescription.Text = "";
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                                    }
                                                }
                                            }
                                            break;
                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MShadeGuide:
                                            {
                                                if (varSearchComponent[2].ToString() == txtShadeGuideCode.ID.ToString())
                                                {
                                                    varControlArrayList.Add(hdfShadeGuide);
                                                    varControlArrayList.Add(txtShadeGuideCode);
                                                    varControlArrayList.Add(txtShadeGuide);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    if (hdfShadeGuide.Value != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, rdtabJobEntryInformation);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShadeGuideCode);
                                                    }

                                                }
                                            }
                                            break;
                                        //============
                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch_ForJobEntry:
                                            {
                                                if (varSearchComponent[2].ToString() == txtParentCustomerCode.ID.ToString())
                                                {
                                                    varControlArrayList.Add(hdfParentCustomerID);
                                                    varControlArrayList.Add(txtParentCustomerCode);
                                                    varControlArrayList.Add(txtParentDescription);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                                    if (hdfParentCustomerID.Value != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatient);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParentCustomerCode);
                                                    }
                                                }

                                                if (varSearchComponent[2].ToString() == txtCustomerCode.ID.ToString())
                                                {
                                                    varControlArrayList.Add(null);

                                                    varControlArrayList.Add(hdfCustomerID);
                                                    varControlArrayList.Add(txtCustomerCode);
                                                    varControlArrayList.Add(txtCustomerDescription);
                                                    varControlArrayList.Add(hdfBranchID);
                                                    varControlArrayList.Add(txtBranchCode);
                                                    varControlArrayList.Add(txtBranch);
                                                    varControlArrayList.Add(txtDoctorCode);
                                                    varControlArrayList.Add(hdfDoctorID);
                                                    varControlArrayList.Add(hdfParentCustomerID);
                                                    varControlArrayList.Add(txtParentCustomerCode);
                                                    varControlArrayList.Add(txtParentDescription);
                                                    varControlArrayList.Add(hdfIsGroupCustomer);
                                                    varControlArrayList.Add(null);
                                                    varControlArrayList.Add(null);
                                                    varControlArrayList.Add(null); // PRODUCT
                                                    varControlArrayList.Add(hdfPreferenceFeedBackID);



                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_44, varSearchComponent.Length);

                                                    if (hdfCustomerID.Value != "")
                                                    {
                                                        try
                                                        {
                                                            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                                                            SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().Get_Query_Information(Convert.ToInt32(hdfCustomerID.Value == "" ? "0" : hdfCustomerID.Value),
                                                                    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value),
                                                                     Convert.ToInt32(hdfBranchID.Value == "" ? "0" : hdfBranchID.Value),
                                                                      Convert.ToInt32(hdfDoctorID.Value == "" ? "0" : hdfDoctorID.Value));
                                                            grdQueryInfo.DataSource = SQL_MyDataSet_Detail_Information;
                                                            DataTable table;
                                                            table = SQL_MyDataSet_Detail_Information.Tables[0];
                                                            if (table != null)
                                                            {
                                                                if (table.Rows.Count > 0)
                                                                {
                                                                    grdQueryInfo.DataBind();
                                                                    tltpQueryInfo.Show();
                                                                }
                                                            }

                                                        }
                                                        catch (Exception ex)
                                                        {
                                                            ajxmngr.Alert(ex.Message);
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParentCustomerCode);
                                                        }
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpExpectedDeliveryDate);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);

                                                    }
                                                    if (Convert.ToBoolean(hdfIsGroupCustomer.Value == "" ? false.ToString() : hdfIsGroupCustomer.Value) == false)
                                                    {
                                                        hdfReferenceCustomerID.Value = hdfCustomerID.Value;
                                                        txtReferenceCustomerCode.Text = txtCustomerCode.Text;
                                                        txtReferenceCustomer.Text = txtCustomerDescription.Text;

                                                        grdTeethNumberFreshInformation.Columns[pconst_grdTeethNumberFreshInformation_ColIndex_RefPrice].Visible = false;

                                                        objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                                                        if (Convert.ToInt32(hdfReferenceCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceCustomerID.Value) > 0)
                                                        {
                                                            string varErrorMsg = "";
                                                            varErrorMsg = objWS_ProductionPlanning.Check_SD_MCustomer_Credit_Block_New(Convert.ToInt32(hdfReferenceCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceCustomerID.Value), objLogin_Information.LoginCompanyID, 0);
                                                            if (varErrorMsg != "")
                                                            {
                                                                hdfCustomerID.Value = "";
                                                                txtCustomerCode.Text = "";
                                                                txtCustomerDescription.Text = "";
                                                                hdfReferenceCustomerID.Value = "";
                                                                txtReferenceCustomerCode.Text = "";
                                                                txtReferenceCustomer.Text = "";
                                                                hdfBranchID.Value = "";
                                                                txtBranchCode.Text = "";
                                                                txtBranch.Text = "";
                                                                hdfDoctorID.Value = "";
                                                                txtDoctorCode.Text = "";
                                                                ajxmngr.Alert(varErrorMsg);
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceCustomerCode);
                                                                return;
                                                            }
                                                        }
                                                        txtReferenceCustomerCode.ReadOnly = true;
                                                        imgbtnReferenceCustomer.Enabled = false;
                                                        if (hdfBranchID.Value != "" && hdfBranchID.Value != "0")
                                                            txtDoctorCode_Search(sender, e);

                                                    }
                                                    else
                                                    {
                                                        hdfReferenceCustomerID.Value = "";
                                                        txtReferenceCustomerCode.Text = "";
                                                        txtReferenceCustomer.Text = "";
                                                        txtReferenceCustomerCode.ReadOnly = false;
                                                        imgbtnReferenceCustomer.Enabled = true;


                                                        hdfBranchID.Value = "";
                                                        txtBranchCode.Text = "";
                                                        txtBranch.Text = "";
                                                        txtBranchCode.ReadOnly = false;
                                                        imgbtnBranchCode.Enabled = true;
                                                        grdTeethNumberFreshInformation.Columns[pconst_grdTeethNumberFreshInformation_ColIndex_RefPrice].Visible = true;
                                                    }
                                                }

                                                if (varSearchComponent[2].ToString() == txtReferenceCustomerCode.ID.ToString())
                                                {

                                                    varControlArrayList.Add(hdfReferenceCustomerID);
                                                    varControlArrayList.Add(txtReferenceCustomerCode);
                                                    varControlArrayList.Add(txtReferenceCustomer);
                                                    varControlArrayList.Add(hdfBranchID);
                                                    varControlArrayList.Add(txtBranchCode);
                                                    varControlArrayList.Add(txtBranch);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_9, varSearchComponent.Length);
                                                    if (txtReferenceCustomerCode.Text != "")
                                                    {
                                                        string varErrorMsg = "";
                                                        objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                                                        varErrorMsg = objWS_ProductionPlanning.Check_SD_MCustomer_Credit_Block_New(Convert.ToInt32(hdfReferenceCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceCustomerID.Value), objLogin_Information.LoginCompanyID, 0);
                                                        if (varErrorMsg != "")
                                                        {
                                                            hdfReferenceCustomerID.Value = "";
                                                            txtReferenceCustomerCode.Text = "";
                                                            txtReferenceCustomer.Text = "";
                                                            hdfBranchID.Value = "";
                                                            txtBranchCode.Text = "";
                                                            txtBranch.Text = "";
                                                            hdfDoctorID.Value = "";
                                                            txtDoctorCode.Text = "";
                                                            ajxmngr.Alert(varErrorMsg);
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceCustomerCode);
                                                            return;
                                                        }
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBranchCode);
                                                        //if (hdfBranchID.Value != "" && hdfBranchID.Value != "0")
                                                        //    txtDoctorCode_Search(sender, e);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceCustomerCode);
                                                    }
                                                }
                                            }
                                            break;
                                        //=============

                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch:
                                            {
                                                if (varSearchComponent[2].ToString() == txtParentCustomerCode.ID.ToString())
                                                {
                                                    varControlArrayList.Add(hdfParentCustomerID);
                                                    varControlArrayList.Add(txtParentCustomerCode);
                                                    varControlArrayList.Add(txtParentDescription);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                                    if (hdfParentCustomerID.Value != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatient);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParentCustomerCode);
                                                    }
                                                }

                                                if (varSearchComponent[2].ToString() == txtCustomerCode.ID.ToString())
                                                {

                                                    varControlArrayList.Add(hdfCustomerID);
                                                    varControlArrayList.Add(txtCustomerCode);
                                                    varControlArrayList.Add(txtCustomerDescription);
                                                    varControlArrayList.Add(hdfParentCustomerID);
                                                    varControlArrayList.Add(txtParentCustomerCode);
                                                    varControlArrayList.Add(txtParentDescription);
                                                    varControlArrayList.Add(hdfIsGroupCustomer);
                                                    varControlArrayList.Add(null);
                                                    varControlArrayList.Add(null);
                                                    varControlArrayList.Add(null); // PRODUCT
                                                    varControlArrayList.Add(hdfPreferenceFeedBackID);
                                                    varControlArrayList.Add(hdfBranchID);
                                                    varControlArrayList.Add(txtBranchCode);
                                                    varControlArrayList.Add(txtBranch);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_7, varSearchComponent.Length);
                                                    //if (hdfProductID.Value != "" && hdfJobDesign.Value != "" && hdfPreferenceFeedBackID.Value != "" && hdfPreferenceFeedBackID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType && hdfCustomerID.Value != "")
                                                    //{
                                                    //    Search_JobPreferenceDetail_Information(
                                                    //   Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"].ToString()),
                                                    //    Convert.ToInt32(ViewState["JobEntryID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["JobEntryID"].ToString()),
                                                    //    Convert.ToInt32(hdfProductID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProductID.Value),
                                                    //    Convert.ToInt32(hdfJobDesign.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobDesign.Value),
                                                    //    Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value));
                                                    //}
                                                    if (hdfCustomerID.Value != "")
                                                    {
                                                        //GetModuleWiseTeethNumberingSystem(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer), Convert.ToInt32(hdfCustomerID.Value));
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpExpectedDeliveryDate);
                                                    }
                                                    else
                                                    {
                                                        //ClearLable();
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);

                                                    }
                                                    if (Convert.ToBoolean(hdfIsGroupCustomer.Value == "" ? false.ToString() : hdfIsGroupCustomer.Value) == false)
                                                    {
                                                        hdfReferenceCustomerID.Value = hdfCustomerID.Value;
                                                        txtReferenceCustomerCode.Text = txtCustomerCode.Text;
                                                        txtReferenceCustomer.Text = txtCustomerDescription.Text;

                                                        grdTeethNumberFreshInformation.Columns[pconst_grdTeethNumberFreshInformation_ColIndex_RefPrice].Visible = false;

                                                        objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                                                        if (Convert.ToInt32(hdfReferenceCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceCustomerID.Value) > 0)
                                                        {
                                                            string varErrorMsg = "";
                                                            varErrorMsg = objWS_ProductionPlanning.Check_SD_MCustomer_Credit_Block_New(Convert.ToInt32(hdfReferenceCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceCustomerID.Value), objLogin_Information.LoginCompanyID, 0);
                                                            //if (objWS_ProductionPlanning.Check_SD_MCustomer_Credit_Block(Convert.ToInt32(hdfReferenceCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceCustomerID.Value), objLogin_Information.LoginCompanyID) == true)
                                                            if (varErrorMsg != "")
                                                            {
                                                                hdfCustomerID.Value = "";
                                                                txtCustomerCode.Text = "";
                                                                txtCustomerDescription.Text = "";
                                                                hdfReferenceCustomerID.Value = "";
                                                                txtReferenceCustomerCode.Text = "";
                                                                txtReferenceCustomer.Text = "";
                                                                hdfBranchID.Value = "";
                                                                txtBranchCode.Text = "";
                                                                txtBranch.Text = "";
                                                                hdfDoctorID.Value = "";
                                                                txtDoctorCode.Text = "";
                                                                //ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyOne]["Description"].ToString());
                                                                ajxmngr.Alert(varErrorMsg);
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceCustomerCode);
                                                                return;
                                                            }
                                                        }
                                                        txtReferenceCustomerCode.ReadOnly = true;
                                                        imgbtnReferenceCustomer.Enabled = false;
                                                        if (hdfBranchID.Value != "" && hdfBranchID.Value != "0")
                                                            txtDoctorCode_Search(sender, e);

                                                    }
                                                    else
                                                    {
                                                        hdfReferenceCustomerID.Value = "";
                                                        txtReferenceCustomerCode.Text = "";
                                                        txtReferenceCustomer.Text = "";
                                                        txtReferenceCustomerCode.ReadOnly = false;
                                                        imgbtnReferenceCustomer.Enabled = true;
                                                        grdTeethNumberFreshInformation.Columns[pconst_grdTeethNumberFreshInformation_ColIndex_RefPrice].Visible = true;
                                                    }
                                                }

                                                if (varSearchComponent[2].ToString() == txtReferenceCustomerCode.ID.ToString())
                                                {

                                                    varControlArrayList.Add(hdfReferenceCustomerID);
                                                    varControlArrayList.Add(txtReferenceCustomerCode);
                                                    varControlArrayList.Add(txtReferenceCustomer);
                                                    varControlArrayList.Add(hdfBranchID);
                                                    varControlArrayList.Add(txtBranchCode);
                                                    varControlArrayList.Add(txtBranch);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_9, varSearchComponent.Length);
                                                    if (txtReferenceCustomerCode.Text != "")
                                                    {
                                                        string varErrorMsg = "";
                                                        objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                                                        //if (objWS_ProductionPlanning.Check_SD_MCustomer_Credit_Block(Convert.ToInt32(hdfReferenceCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceCustomerID.Value), objLogin_Information.LoginCompanyID) == true)
                                                        varErrorMsg = objWS_ProductionPlanning.Check_SD_MCustomer_Credit_Block_New(Convert.ToInt32(hdfReferenceCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceCustomerID.Value), objLogin_Information.LoginCompanyID, 0);
                                                        if (varErrorMsg != "")
                                                        {
                                                            hdfReferenceCustomerID.Value = "";
                                                            txtReferenceCustomerCode.Text = "";
                                                            txtReferenceCustomer.Text = "";
                                                            hdfBranchID.Value = "";
                                                            txtBranchCode.Text = "";
                                                            txtBranch.Text = "";
                                                            hdfDoctorID.Value = "";
                                                            txtDoctorCode.Text = "";
                                                            ajxmngr.Alert(varErrorMsg);
                                                            //ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyOne]["Description"].ToString());
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceCustomerCode);
                                                            return;
                                                        }
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBranchCode);
                                                        if (hdfBranchID.Value != "" && hdfBranchID.Value != "0")
                                                            txtDoctorCode_Search(sender, e);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceCustomerCode);
                                                    }
                                                }
                                            }
                                            break;
                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct:
                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct_Customer:
                                            {
                                                if (varSearchComponent[2].ToString() == txtProductCode.ID.ToString())
                                                {

                                                    varControlArrayList.Add(hdfProductID);
                                                    varControlArrayList.Add(txtProductCode);
                                                    varControlArrayList.Add(txtProduct);
                                                    varControlArrayList.Add(hdfAlloyID);
                                                    varControlArrayList.Add(hdfUserCanChangeAlloy);
                                                    varControlArrayList.Add(hdfAlloyCode);
                                                    varControlArrayList.Add(hdfAlloy);
                                                    varControlArrayList.Add(hdfDefultProcessPlanID);
                                                    varControlArrayList.Add(hdfSharedRequiredID);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    if (hdfProductID.Value != "")
                                                    {
                                                        string varMessage = "";
                                                        new BL_Common.Form_Common_Method().Validate_Customerwise_Product(txtProductCode.Text.Trim(), Convert.ToInt32(hdfReferenceCustomerID.Value == "" ? "0" : hdfReferenceCustomerID.Value), Convert.ToDateTime(dtpTransactiondate.SelectedDate), out varMessage, 0);
                                                        if (varMessage != "")
                                                        {
                                                            txtProductCode.Text = "";
                                                            hdfProductID.Value = "";
                                                            txtProduct.Text = "";
                                                            ajxmngr.Alert(varMessage);
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductCode);
                                                            return;
                                                        }

                                                        objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                                                        hdfDefultProcessPlanID.Value = objWS_ProductionPlanning.PP_TJobEntry_Default_Process_Plan_OU(Convert.ToInt32(hdfProductID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProductID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value), Convert.ToInt32(cmbCaseType.SelectedValue == "" ? "0" : cmbCaseType.SelectedValue)).ToString();
                                                        int varproductID = 0;
                                                        DataSet ds = new DataSet();  //add by rupesh on 07Nov2020
                                                        ds = new BL_Common.Form_Common_Method().usp_Get_ProductPrice_ByProductID((Convert.ToInt32(hdfProductID.Value == "" ? "0" : hdfProductID.Value)));
                                                        if (ds.Tables[0].Rows.Count > 0)
                                                        {
                                                            varproductID = Convert.ToInt32(ds.Tables[0].Rows[0]["ProductID"].ToString() == "" ? "0" : ds.Tables[0].Rows[0]["ProductID"]);

                                                        }
                                                        if (hdfProductID.Value == Convert.ToString(varproductID))
                                                        {
                                                            chkIsProductPriceChange.Visible = true;
                                                        }
                                                        else
                                                        {
                                                            chkIsProductPriceChange.Visible = false;
                                                        }
                                                    }
                                                    if (hdfDefultProcessPlanID.Value != "" && hdfDefultProcessPlanID.Value != "0")
                                                    {
                                                        if (hdfProductID.Value != "" && hdfDefultProcessPlanID.Value != "")
                                                        {
                                                            GetModuleWiseTeethNumberingSystem(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct), Convert.ToInt32(hdfProductID.Value));
                                                            GetModuleWiseTeethNumberingSystem(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer), Convert.ToInt32(hdfCustomerID.Value));
                                                            ViewState["hdfProductID"] = hdfProductID.Value;
                                                            ViewState["ProductID"] = hdfProductID.Value;
                                                            ViewState["txtProductCode"] = txtProductCode.Text;
                                                            ViewState["txtProduct"] = txtProduct.Text;
                                                            ViewState["hdfAlloyID"] = hdfAlloyID.Value;
                                                            ViewState["hdfAlloyCode"] = hdfAlloyCode.Value;
                                                            ViewState["hdfAlloy"] = hdfAlloy.Value;
                                                            ViewState["hdfUserCanChangeAlloy"] = hdfUserCanChangeAlloy.Value;
                                                            ViewState["hdfDefultProcessPlanID"] = hdfDefultProcessPlanID.Value;
                                                            ViewState["hdfSharedRequiredID"] = hdfSharedRequiredID.Value;
                                                            txtJobDesignCode.Text = "";
                                                            txtJobDesign.Text = "";
                                                            hdfJobDesign.Value = "";
                                                            if (hdfProductID.Value != "" && hdfJobDesign.Value != "" && hdfDefultProcessPlanID.Value != "")
                                                            {

                                                                ClearControls(false);
                                                                ViewState["SetReadOnlyColumn_grdTeethLeft"] = false;
                                                                ViewState["SetReadOnlyColumn_grdTeethRight"] = false;

                                                                AddShadesAttribute(true);
                                                            }
                                                            else
                                                            {
                                                                AddShadesAttribute(false);
                                                                //DesableAllTeeth();
                                                            }
                                                            //GetModuleWiseTeethNumberingSystem(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct), Convert.ToInt32(hdfProductID.Value));
                                                            //GetModuleWiseTeethNumberingSystem(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer), Convert.ToInt32(hdfCustomerID.Value));
                                                            //AddShadesAttribute(true);
                                                            //ClearControls(false);
                                                            //ViewState["ProcessPlanID"] = hdfDefultProcessPlanID.Value;
                                                            //ViewState["ProductID"] = hdfProductID.Value;
                                                            // ViewState["JobDesignID"] = hdfJobDesign.Value;
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobDesignCode);
                                                        }
                                                        else
                                                        {
                                                            //AddShadesAttribute(false);
                                                            //DesableAllTeeth();
                                                            //ClearControls(false);
                                                            //ClearLable();
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductCode);
                                                        }
                                                    }
                                                    else
                                                    {
                                                        hdfProductID.Value = "";
                                                        txtProductCode.Text = "";
                                                        txtProduct.Text = "";
                                                        ajxmngr.Alert("Please provide product having process mapped with organization unit");
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductCode);
                                                    }

                                                    //if (hdfProductID.Value != "" && hdfJobDesign.Value != "" && hdfDefultProcessPlanID.Value != "")
                                                    //{
                                                    //    AddShadesAttribute(true);
                                                    //    GetModuleWiseTeethNumberingSystem(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct), Convert.ToInt32(hdfProductID.Value));
                                                    //    GetModuleWiseTeethNumberingSystem(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer), Convert.ToInt32(hdfCustomerID.Value));
                                                    //    ClearControls(false);
                                                    //    ViewState["ProcessPlanID"] = hdfDefultProcessPlanID.Value;
                                                    //    ViewState["ProductID"] = hdfProductID.Value;
                                                    //    ViewState["JobDesignID"] = hdfJobDesign.Value;
                                                    //    //Set_Grid_Value_From_DataSet_StageInformation(0, 0, Convert.ToInt32(hdfProductID.Value), Convert.ToInt32(hdfDefultProcessPlanID.Value), Convert.ToInt32(hdfJobDesign.Value), false, false);
                                                    //    //grdFreshStageInfo.Rebind();
                                                    //    //if (hdfPreferenceFeedBackID.Value != "" && hdfPreferenceFeedBackID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType && hdfCustomerID.Value != "")
                                                    //    //{
                                                    //    //    Search_JobPreferenceDetail_Information(
                                                    //    //   Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"].ToString()),
                                                    //    //    Convert.ToInt32(ViewState["JobEntryID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["JobEntryID"].ToString()),
                                                    //    //    Convert.ToInt32(hdfProductID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProductID.Value),
                                                    //    //    Convert.ToInt32(hdfJobDesign.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobDesign.Value),
                                                    //    //    Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value));
                                                    //    //}
                                                    //}
                                                    //else
                                                    //{
                                                    //    AddShadesAttribute(false);
                                                    //    DesableAllTeeth();
                                                    //    ClearControls(false);
                                                    //    //ClearLable();
                                                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobDesignCode);
                                                    //}
                                                }
                                            }
                                            break;

                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobDesign:
                                            {
                                                if (varSearchComponent[2].ToString() == txtJobDesignCode.ID.ToString())
                                                {
                                                    varControlArrayList.Add(hdfJobDesign);
                                                    varControlArrayList.Add(txtJobDesignCode);
                                                    varControlArrayList.Add(txtJobDesign);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);


                                                    if (hdfJobDesign.Value != "")
                                                    {
                                                        Set_OtherDetail_Dataset();
                                                        ViewState["hdfJobDesign"] = hdfJobDesign.Value;
                                                        ViewState["JobDesignID"] = hdfJobDesign.Value;
                                                        ViewState["txtJobDesignCode"] = txtJobDesignCode.Text;
                                                        ViewState["txtJobDesign"] = txtJobDesign.Text;
                                                        if (hdfProductID.Value != "" && hdfJobDesign.Value != "" && hdfDefultProcessPlanID.Value != "")
                                                        {

                                                            ClearControls(false);
                                                            ViewState["SetReadOnlyColumn_grdTeethLeft"] = false;
                                                            ViewState["SetReadOnlyColumn_grdTeethRight"] = false;
                                                            GetModuleWiseTeethNumberingSystem(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct), Convert.ToInt32(hdfProductID.Value));

                                                            AddShadesAttribute(true);
                                                        }
                                                        else
                                                        {
                                                            AddShadesAttribute(false);
                                                            //DesableAllTeeth();
                                                        }
                                                        ViewState["ProcessPlanID"] = hdfDefultProcessPlanID.Value;
                                                        ViewState["ProductID"] = hdfProductID.Value;
                                                        ViewState["JobDesignID"] = hdfJobDesign.Value;
                                                        //txt_grdShadeLeft_TextChanged(sender, e);
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTeethNumber_Input);
                                                    }
                                                    else
                                                    {
                                                        //AddShadesAttribute(false);
                                                        //DesableAllTeeth();
                                                        //ClearControls(false);
                                                        ViewState["SetReadOnlyColumn_grdTeethLeft"] = false;
                                                        ViewState["SetReadOnlyColumn_grdTeethRight"] = false;
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobDesignCode);
                                                    }


                                                    //if (hdfJobDesign.Value != "")
                                                    //{
                                                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTeethNumber_Input);
                                                    //}
                                                    //else
                                                    //{
                                                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobDesignCode);
                                                    //}
                                                    //if (hdfProductID.Value != "" && hdfJobDesign.Value != "" && hdfDefultProcessPlanID.Value != "")
                                                    //{
                                                    //GetModuleWiseTeethNumberingSystem(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct), Convert.ToInt32(hdfProductID.Value));                   
                                                    //AddShadesAttribute(true);
                                                    //ClearControls(false);
                                                    //ViewState["ProcessPlanID"] = hdfDefultProcessPlanID.Value;
                                                    //ViewState["ProductID"] = hdfProductID.Value;
                                                    //ViewState["JobDesignID"] = hdfJobDesign.Value;
                                                    //Set_Grid_Value_From_DataSet_StageInformation(0, 0, Convert.ToInt32(hdfProductID.Value), Convert.ToInt32(hdfDefultProcessPlanID.Value), Convert.ToInt32(hdfJobDesign.Value), false, false);
                                                    //grdFreshStageInfo.Rebind();

                                                    //if (hdfPreferenceFeedBackID.Value != "" && hdfPreferenceFeedBackID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType && hdfCustomerID.Value != "")
                                                    //{
                                                    //    Search_JobPreferenceDetail_Information(
                                                    //   Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"].ToString()),
                                                    //    Convert.ToInt32(ViewState["JobEntryID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["JobEntryID"].ToString()),
                                                    //    Convert.ToInt32(hdfProductID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProductID.Value),
                                                    //    Convert.ToInt32(hdfJobDesign.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobDesign.Value),
                                                    //    Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value));
                                                    //}
                                                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobDesignCode);
                                                    //}
                                                    //else
                                                    //{
                                                    //    AddShadesAttribute(false);
                                                    //    DesableAllTeeth();
                                                    //    ClearControls(false);
                                                    //}
                                                }
                                            }
                                            break;

                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier:
                                            {
                                                if (varSearchComponent[2].ToString() == txtIncomingCourierCode.ID.ToString())
                                                {
                                                    varControlArrayList.Add(hdfCourierID);
                                                    varControlArrayList.Add(txtIncomingCourierCode);
                                                    varControlArrayList.Add(txtIncomingCourierName);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                    if (hdfCourierID.Value != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIncomingCourierAWBNo);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIncomingCourierCode);
                                                    }
                                                }
                                            }
                                            break;

                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MReason_Type:
                                            {
                                                if (varSearchComponent[2].ToString() == txtBadReasonCode.ID.ToString())
                                                {
                                                    varControlArrayList.Add(hdfBadReason);
                                                    varControlArrayList.Add(txtBadReasonCode);
                                                    varControlArrayList.Add(txtBadReasonDescription);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    if (hdfBadReason.Value != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRedoReasonCode);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBadReasonCode);
                                                    }
                                                }

                                                if (varSearchComponent[2].ToString() == txtRedoReasonCode.ID.ToString())
                                                {
                                                    varControlArrayList.Add(hdfRedoReason);
                                                    varControlArrayList.Add(txtRedoReasonCode);
                                                    varControlArrayList.Add(txtRedoReasonDescription);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    if (hdfRedoReason.Value != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCorrectionReasonCode);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRedoReasonCode);
                                                    }


                                                }

                                                if (varSearchComponent[2].ToString() == txtCorrectionReasonCode.ID.ToString())
                                                {
                                                    varControlArrayList.Add(hdfCorrectionReason);
                                                    varControlArrayList.Add(txtCorrectionReasonCode);
                                                    varControlArrayList.Add(txtCorrectionReasonDescription);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    if (hdfCorrectionReason.Value != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkDoctorRedo);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCorrectionReasonCode);
                                                    }
                                                }
                                                if (varSearchComponent[2].ToString() == txtLabRedo.ID.ToString())
                                                {
                                                    varControlArrayList.Add(hdfLabRedoReasonID);
                                                    varControlArrayList.Add(txtLabRedo);
                                                    varControlArrayList.Add(txtLabRedoDescription);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    if (hdfLabRedoReasonID.Value != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkDoctorRedo);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtLabRedo);
                                                    }
                                                }
                                                if (varSearchComponent[2].ToString() == txtDoctorRedo.ID.ToString())
                                                {
                                                    varControlArrayList.Add(hdfDoctorRedoReasonID);
                                                    varControlArrayList.Add(txtDoctorRedo);
                                                    varControlArrayList.Add(txtDoctorRedoDescription);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    if (hdfLabRedoReasonID.Value != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductCode);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDoctorRedo);
                                                    }
                                                }
                                            }
                                            break;
                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MAlloy:
                                            {
                                                if (hdfSearchComponent.Value != "")
                                                {
                                                    if (varSearchComponent_Grid[2] == grdTeethNumberFreshInformation.ID)
                                                    {
                                                        GridItemEventArgs e1 = (GridItemEventArgs)Session["grdTeethNumberFreshInformation_Row"];
                                                        if (varSearchComponent[2].ToString() == pconst_grdTeethNumberFreshInformation_AlloyCode)
                                                        {

                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdTeethNumberFreshInformation_AlloyID].Controls[0] as RadNumericTextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdTeethNumberFreshInformation_AlloyCode].Controls[0] as TextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdTeethNumberFreshInformation_Alloy].Controls[0] as TextBox);
                                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                            Session["grdTeethNumberFreshInformation_Row"] = null;
                                                            hdfSearchComponent.Value = "";

                                                            if (((e1.Item as GridEditableItem)[pconst_grdTeethNumberFreshInformation_AlloyID].Controls[0] as RadNumericTextBox).Text == "")
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdTeethNumberFreshInformation_Alloy].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdTeethNumberFreshInformation_Remark].Controls[0] as TextBox));
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                            break;

                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info:
                                            {
                                                if (varSearchComponent[2].ToString() == txtBranchCode.ID.ToString())
                                                {
                                                    varControlArrayList.Add(hdfBranchID);
                                                    varControlArrayList.Add(txtBranchCode);
                                                    varControlArrayList.Add(txtBranch);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    if (hdfBranchID.Value != "")
                                                    {
                                                        if (hdfBranchID.Value != "" && hdfBranchID.Value != "0")
                                                            txtDoctorCode_Search(sender, e);
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDoctorCode);
                                                    }
                                                    else
                                                    {
                                                        hdfDoctorID.Value = "";
                                                        txtDoctorCode.Text = "";
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBranchCode);
                                                    }
                                                }
                                            }
                                            break;

                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Doctor:
                                            {
                                                if (varSearchComponent[2].ToString() == txtDoctorCode.ID.ToString())
                                                {
                                                    varControlArrayList.Add(hdfDoctorID);
                                                    varControlArrayList.Add(txtDoctorCode);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_8, varSearchComponent.Length);
                                                    if (hdfDoctorID.Value != "")
                                                    {
                                                        Search_OtherDetail_Information_DP(Convert.ToInt32(hdfReferenceCustomerID.Value), Convert.ToInt32(hdfBranchID.Value), Convert.ToInt32(hdfDoctorID.Value));
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpExpectedDeliveryDate);
                                                    }
                                                    else
                                                    {
                                                        ClearOtherDetails();
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDoctorCode);
                                                    }
                                                }
                                            }
                                            break;

                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MShade:
                                            {
                                                if (hdfSearchComponent.Value != "")
                                                {
                                                    if (varSearchComponent_Grid[2] == grdShadeLeft.ID)
                                                    {
                                                        GridItemEventArgs e1 = (GridItemEventArgs)Session["grdShadeLeft_Row"];
                                                        varShadePreference = (Session["ShadeIDs"] as string[]);
                                                        varControlArrayList.Add(hdfShadeID);
                                                        varControlArrayList.Add(grdShadeLeft.Items[Convert.ToInt32(varSearchComponent_Grid[0])][varSearchComponent[2]].Controls[0] as TextBox);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                        varShadePreference[Convert.ToInt32(varSearchComponent[2]) - 1] = hdfShadeID.Value;
                                                        if ((grdShadeLeft.Items[Convert.ToInt32(varSearchComponent_Grid[0])][varSearchComponent[2]].Controls[0] as TextBox).Text == "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdShadeLeft.Items[Convert.ToInt32(varSearchComponent_Grid[0])][varSearchComponent[2]].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdShadeLeft.Items[Convert.ToInt32(varSearchComponent_Grid[0])][varSearchComponent[2]].Controls[0] as TextBox));
                                                        }
                                                    }
                                                    if (varSearchComponent_Grid[2] == grdShadeRight.ID)
                                                    {
                                                        GridItemEventArgs e1 = (GridItemEventArgs)Session["grdShadeRight_Row"];
                                                        varShadePreference = (Session["ShadeIDs"] as string[]);
                                                        varControlArrayList.Add(hdfShadeID);
                                                        varControlArrayList.Add(grdShadeRight.Items[Convert.ToInt32(varSearchComponent_Grid[0])][varSearchComponent[2]].Controls[0] as TextBox);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                        varShadePreference[Convert.ToInt32(varSearchComponent[2]) - 1] = hdfShadeID.Value;
                                                        if ((grdShadeRight.Items[Convert.ToInt32(varSearchComponent_Grid[0])][varSearchComponent[2]].Controls[0] as TextBox).Text == "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdShadeRight.Items[Convert.ToInt32(varSearchComponent_Grid[0])][varSearchComponent[2]].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdShadeRight.Items[Convert.ToInt32(varSearchComponent_Grid[0])][varSearchComponent[2]].Controls[0] as TextBox));
                                                        }
                                                    }
                                                    Session["ShadeIDs"] = varShadePreference;
                                                }
                                                hdfSearchComponent.Value = "";

                                            }
                                            break;
                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_PP_TTeethstructure:
                                            {
                                                if (hdfSearchComponent.Value != "")
                                                {
                                                    if (varSearchComponent_Grid[2] == grdShadeLeft.ID)
                                                    {
                                                        GridItemEventArgs e1 = (GridItemEventArgs)Session["grdShadeLeft_Row"];
                                                        varTeethstructure = (Session["JobPreferenceID"] as string[]);
                                                        varControlArrayList.Add(hdfTeethstructureID);
                                                        varControlArrayList.Add(grdShadeLeft.Items[Convert.ToInt32(varSearchComponent_Grid[0])][varSearchComponent[2]].Controls[0] as TextBox);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                                        varTeethstructure[Convert.ToInt32(varSearchComponent[2]) - 1] = hdfTeethstructureID.Value;
                                                        if ((grdShadeLeft.Items[Convert.ToInt32(varSearchComponent_Grid[0])][varSearchComponent[2]].Controls[0] as TextBox).Text == "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdShadeLeft.Items[Convert.ToInt32(varSearchComponent_Grid[0])][varSearchComponent[2]].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdShadeLeft.Items[Convert.ToInt32(varSearchComponent_Grid[0])][varSearchComponent[2]].Controls[0] as TextBox));
                                                        }
                                                    }
                                                    if (varSearchComponent_Grid[2] == grdShadeRight.ID)
                                                    {
                                                        GridItemEventArgs e1 = (GridItemEventArgs)Session["grdShadeRight_Row"];
                                                        varTeethstructure = (Session["JobPreferenceID"] as string[]);
                                                        varControlArrayList.Add(hdfTeethstructureID);
                                                        varControlArrayList.Add(grdShadeRight.Items[Convert.ToInt32(varSearchComponent_Grid[0])][varSearchComponent[2]].Controls[0] as TextBox);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                                        varTeethstructure[Convert.ToInt32(varSearchComponent[2]) - 1] = hdfTeethstructureID.Value;
                                                        if ((grdShadeRight.Items[Convert.ToInt32(varSearchComponent_Grid[0])][varSearchComponent[2]].Controls[0] as TextBox).Text == "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdShadeRight.Items[Convert.ToInt32(varSearchComponent_Grid[0])][varSearchComponent[2]].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdShadeRight.Items[Convert.ToInt32(varSearchComponent_Grid[0])][varSearchComponent[2]].Controls[0] as TextBox));
                                                        }
                                                    }
                                                    Session["JobPreferenceID"] = varTeethstructure;
                                                }
                                                hdfSearchComponent.Value = "";
                                            }
                                            break;
                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch:
                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                            {
                                                if (varSearchComponent[2].ToString() == txtDeliveryBoyEMPCode.ID.ToString())
                                                {
                                                    varControlArrayList.Add(hdfDeliveryBoyEMPID);
                                                    varControlArrayList.Add(txtDeliveryBoyEMPCode);
                                                    varControlArrayList.Add(txtDeliveryBoyEMP);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);//Result_Pattern_1
                                                    if (hdfDeliveryBoyEMPID.Value == "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliveryBoyEMPCode);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductCode);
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

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_ValidationForStages()
        {
            try
            {
                if (chkDesignWiseStage.Checked == true)
                {
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((ViewState["PP_TJobEntryProductStageDetail_DataSet"] as DataSet).Tables[0], pconst_grd_Select) == false)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());

                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdFreshStageInfo);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    chkDesignWiseStage.Enabled = false;
                }
                else
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {

            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }


        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_ValidationForTeeth(string varSelectedTeethSequenceID)
        {
            try
            {
                string[] arr = varSelectedTeethSequenceID.Split(',');
                for (int i = 0; i < arr.Length; i++)
                {
                    if (Convert.ToInt32(arr[i]) <= 16)
                    {
                        if ((grdShadeLeft.Items[0][arr[i]].Controls[0] as TextBox).Text == "")
                        {
                            if (CheckForMultipleShadesForTeethSequence(arr[i]) == false)
                            {
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }
                    else
                    {
                        if ((grdShadeRight.Items[0][arr[i]].Controls[0] as TextBox).Text == "")
                        {
                            if (CheckForMultipleShadesForTeethSequence(arr[i]) == false)
                            {
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }

                        }
                    }
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {

            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }


        protected void imgbtnAdd_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {


                if (hdfCustomerID.Value == "")
                {
                    ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                    rdmulpageJobEntryInformation.SelectedIndex = 1;
                    rdtabJobEntryInformation.SelectedIndex = 1;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                    return;

                }

                else if (hdfProductID.Value == "")
                {
                    ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductCode);
                    return;
                }
                else if (hdfJobDesign.Value == "")
                {
                    ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobDesignCode);
                    return;
                }

                if (Convert.ToInt16(cmbJobTypeSoftwareSubComponent.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Correction))
                {
                    msg.Text = "";
                    ViewState["ProcessDetail_Select"] = true;
                    Search_Detail_Information_Process(Convert.ToInt32(ViewState["JobEntryID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(hdfProductID.Value), Convert.ToInt32(hdfDefultProcessPlanID.Value), Convert.ToInt32(hdfJobDesign.Value));
                    grdProcessDetail.Rebind();
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((ViewState["ProcessDetail"] as DataSet).Tables[0], "Select") == false)
                    {
                        ajxmngr.Alert("For Correction Case: Please Select atleast one process for Correction");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdProcessDetail);
                        tltpProcessDetail.Show();
                        return;
                    }
                }
                if (cmbCaseType.SelectedValue != Convert.ToInt16(BL_Common.Common.Enum_CaseType.Digital).ToString()) //Digital
                //if (cmbCaseType.SelectedValue != "2") //Digital
                {
                    bool isExist = false;
                    isExist = (chkModelsUL.Checked || chkModelsLower.Checked || chkHalfArch.Checked ||
                                                        chkFullArch.Checked || chkTTHalfArch.Checked ||
                                                       chkTTFullArch.Checked);
                    if (!isExist && Convert.ToBoolean(ViewState["CheckValidation"]) == true)
                    {
                        ajxmngr.Alert("Atleast 1 of the Enclosed With Case(Models U/L, Full/Half Arch Imp., Triple Tray Full/Half Arch Imp.) preferences must be selected with Quantity.");
                        return;
                    }

                    if (chkHalfArch.Checked && (txtHalfArch.Text == "" ? "0" : txtHalfArch.Text) == "0" && Convert.ToBoolean(ViewState["CheckValidation"]) == true)
                    {
                        ajxmngr.Alert("Please Enter Half Arch Imp Units.");
                        return;
                    }
                    if (chkFullArch.Checked && (txtFullArch.Text == "" ? "0" : txtFullArch.Text) == "0" && Convert.ToBoolean(ViewState["CheckValidation"]) == true)
                    {
                        ajxmngr.Alert("Please Enter Full Arch Imp Units.");
                        return;
                    }


                    if (chkTTHalfArch.Checked && (txtTTHalfArch.Text == "" ? "0" : txtTTHalfArch.Text) == "0" && Convert.ToBoolean(ViewState["CheckValidation"]) == true)
                    {
                        ajxmngr.Alert("Please Enter Triple Tray Half Arch Imp Units.");
                        return;
                    }
                    if (chkTTFullArch.Checked && (txtTTFullArch.Text == "" ? "0" : txtTTFullArch.Text) == "0" && Convert.ToBoolean(ViewState["CheckValidation"]) == true)
                    {
                        ajxmngr.Alert("Please Enter Triple Tray Full Arch Imp Units.");
                        return;
                    }
                }
                if (chkArticulator.Checked && (txtArticulator.Text == "" ? "0" : txtArticulator.Text) == "0" && Convert.ToBoolean(ViewState["CheckValidation"]) == true)
                {
                    ajxmngr.Alert("Please Enter Number of Articulator.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtArticulator);
                    return;
                }
                // new changes to check shade mandatory...

                varShadePreference = (Session["ShadeIDs"] as string[]);
                varTeethstructure = (Session["JobPreferenceID"] as string[]);

                if (
                       ViewState["PP_JobEntry_MultipleShadeDetail_Dataset"] != null &&
                      (ViewState["PP_JobEntry_MultipleShadeDetail_Dataset"] as DataSet).Tables[0].Select("Delete = False").Length == 0
                     )
                {
                    ajxmngr.Alert("Please Provide Shade as this product is configured to have at least one shade");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductCode);
                    return;
                }

                else if (
                   ViewState["PP_JobEntry_MultipleShadeDetail_Dataset"] == null &&
                   hdfSharedRequiredID.Value != "" &&
                   hdfSharedRequiredID.Value == "True" &&
                   varShadePreference.Count(s => s != null && s != "0" && s != "") == 0

                   )
                {
                    ajxmngr.Alert("Please Provide Shade as this product is configured to have atleast one shade");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductCode);
                    return;
                }


                if (
                   Session["JobPreferenceID"] != null &&
                   Convert.ToInt32(hdfJobDesign.Value == "" ? "0" : hdfJobDesign.Value) == 4 &&
                   varTeethstructure.Contains("2") == false
                   )
                {
                    ajxmngr.Alert("Please Select atleast one teeth of type Pontic.");
                    return;
                }

                if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful) && (ViewState["PP_TJobEntryProductStageDetail_DataSet"] != null))
                {
                    if (chkFullAndFinal.Checked == false)
                    {
                        DataRow[] foundRows;
                        foundRows = (ViewState["PP_TJobEntryProductStageDetail_DataSet"] as DataSet).Tables[0].Select("Select= true");

                        if (foundRows.Length == 0)
                        {
                            ajxmngr.Alert("Atleast One Process Have To Be Selected.");
                            return;
                        }


                        BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                        objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                        if ((ViewState["PP_TJobEntryProductStageDetail_DataSet"] as DataSet).Tables[0].Select("Select= true and DueDate='" + objLogin_Information.NullDate + "'").Length > 0)
                        {
                            ajxmngr.Alert("Please Select Due Date For Selected Process In Stage.");
                            return;
                        }

                        if ((ViewState["PP_TJobEntryProductStageDetail_DataSet"] as DataSet).Tables[0].Select("Select= true and DueTime='" + 0 + "'").Length > 0)
                        {
                            ajxmngr.Alert("Please Select Due Time For Selected Process In Stage.");
                            return;
                        }
                    }



                    CountNoOfSelectedTeethAndUpdateDetailDataSet();

                    SetMultipleShadeIndication(0, 0);
                    SetMultipleToothPreferenceDetailIndication(0, 0);//**  

                    hdfSearchComponent.Value = "";
                    varShadePreference = new string[32];
                    varTeethstructure = new string[32];
                    // ViewState["PP_JobEntry_MultipleShadeDetail_Dataset"] = null;
                    ViewState["CheckValidation"] = false;
                }
            }
        }

        private void ClearControls(bool ClearLabels)
        {
            for (int i = 1; i <= 16; i++)
            {
                (grdTeethLeft.Items[0][i.ToString()].Controls[0] as CheckBox).Checked = false;
                if (grdShadeLeft.Items.Count > 0)
                    (grdShadeLeft.Items[0][i.ToString()].Controls[0] as TextBox).Text = "";
                (grdShadeLeft.Items[1][i.ToString()].Controls[0] as TextBox).Text = "";//**
            }
            for (int i = 17; i <= 32; i++)
            {
                (grdTeethRight.Items[0][i.ToString()].Controls[0] as CheckBox).Checked = false;
                if (grdShadeRight.Items.Count > 0)
                    (grdShadeRight.Items[0][i.ToString()].Controls[0] as TextBox).Text = "";
                (grdShadeRight.Items[1][i.ToString()].Controls[0] as TextBox).Text = "";//**
            }

            Session["ShadeIDs"] = varShadePreference;
            Session["JobPreferenceID"] = varTeethstructure;
        }

        private bool CheckForExistingTeethSequence(int varProductID, int varJobDesignID, string varSelectedTeethSequence, string[] varShadePreferenceIDs)
        {
            //varShadePreference= (Session["ShadeIDs"] as string[]);
            DataSet SQL_MyDataSet_TeethDetail_Information = new DataSet();
            DataSet SQL_MyDataSet_TeethDetail_Information_ToothPreferenceDetail = new DataSet();
            SQL_MyDataSet_TeethDetail_Information = (ViewState["PP_TJobEntry_TeethDetail_DataSet"] as DataSet);
            SQL_MyDataSet_TeethDetail_Information_ToothPreferenceDetail = (Session[BL_Common.Common.Const_JobEntry_ToothPreference_Session] as DataSet);
            DataRow[] dr_TeethDetail = SQL_MyDataSet_TeethDetail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Select("ProductID = " + varProductID + "and JobDesignID= " + varJobDesignID + " and Delete =" + false);
            //DataRow[] dr_ToothPreferenceDetail = 
            try
            {
                if (dr_TeethDetail.Length > 0)
                {
                    for (int i = 0; i < dr_TeethDetail.Length; i++)
                    {
                        if (dr_TeethDetail[i][pconst_ToothNumberSequenceID].ToString() == varSelectedTeethSequence)
                        {
                            if (varShadePreferenceIDs[Convert.ToInt32(varSelectedTeethSequence) - 1] != dr_TeethDetail[i][pconst_ShadeID_Old].ToString())
                            {
                                if (varShadePreferenceIDs[Convert.ToInt32(varSelectedTeethSequence) - 1] != null && varShadePreferenceIDs[Convert.ToInt32(varSelectedTeethSequence) - 1] != "")
                                {
                                    dr_TeethDetail[i][pconst_ShadeID] = varShadePreferenceIDs[Convert.ToInt32(varSelectedTeethSequence) - 1];// varShadePreference[Convert.ToInt32((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.Substring((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.IndexOf('e') + 1)) - 1] == null ? 0.ToString() : varShadePreference[Convert.ToInt32((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.Substring((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.IndexOf('e') + 1)) - 1];
                                    dr_TeethDetail[i][pconst_ShadeID_Old] = varShadePreferenceIDs[Convert.ToInt32(varSelectedTeethSequence) - 1];// == null ? 0.ToString() : varShadePreference[Convert.ToInt32(varSelectedTeethSequence[i]) - 1];// varShadePreference[Convert.ToInt32((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.Substring((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.IndexOf('e') + 1)) - 1] == null ? 0.ToString() : varShadePreference[Convert.ToInt32((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.Substring((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.IndexOf('e') + 1)) - 1];
                                }
                                else
                                {
                                    dr_TeethDetail[i][pconst_ShadeID] = 0.ToString();//: varShadePreference[Convert.ToInt32(varSelectedTeethSequence[i]) - 1];// varShadePreference[Convert.ToInt32((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.Substring((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.IndexOf('e') + 1)) - 1] == null ? 0.ToString() : varShadePreference[Convert.ToInt32((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.Substring((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.IndexOf('e') + 1)) - 1];
                                    dr_TeethDetail[i][pconst_ShadeID_Old] = 0.ToString();
                                }
                                // dr_TeethDetail[i][pconst_ShadeID] = varShadePreferenceIDs[Convert.ToInt32(varSelectedTeethSequence) - 1] == null ? 0.ToString() : varShadePreferenceIDs[Convert.ToInt32(varSelectedTeethSequence) - 1];
                                // dr_TeethDetail[i][pconst_ShadeID_Old] = varShadePreferenceIDs[Convert.ToInt32(varSelectedTeethSequence) - 1] == null ? 0.ToString() : varShadePreferenceIDs[Convert.ToInt32(varSelectedTeethSequence) - 1];
                                if (Convert.ToInt32(varSelectedTeethSequence) <= 16)
                                {
                                    dr_TeethDetail[i][pconst_ShadeCode] = (grdShadeLeft.Items[0][varSelectedTeethSequence].Controls[0] as TextBox).Text; // (FindControl(pconst_txtShade + varSelectedTeethSequence.ToString()) as RadTextBox).Text;
                                    dr_TeethDetail[i][pconst_Shade] = (grdShadeLeft.Items[0][varSelectedTeethSequence].Controls[0] as TextBox).Text;// (FindControl(pconst_txtShade + varSelectedTeethSequence.ToString()) as RadTextBox).Text;
                                }
                                else
                                {
                                    dr_TeethDetail[i][pconst_ShadeCode] = (grdShadeRight.Items[0][varSelectedTeethSequence].Controls[0] as TextBox).Text; // (FindControl(pconst_txtShade + varSelectedTeethSequence.ToString()) as RadTextBox).Text;
                                    dr_TeethDetail[i][pconst_Shade] = (grdShadeRight.Items[0][varSelectedTeethSequence].Controls[0] as TextBox).Text; // (FindControl(pconst_txtShade + varSelectedTeethSequence.ToString()) as RadTextBox).Text;

                                }


                            }
                            if (CheckForMultipleShadesForTeethSequence(varSelectedTeethSequence) == true)
                            {
                                dr_TeethDetail[i][pconst_HasMultipalShade] = true;
                                dr_TeethDetail[i][pconst_ShadeID] = 0.ToString();
                                dr_TeethDetail[i][pconst_ShadeID_Old] = 0.ToString();
                                dr_TeethDetail[i][pconst_ShadeCode] = "";
                                dr_TeethDetail[i][pconst_Shade] = "";
                            }
                            else
                            {
                                dr_TeethDetail[i][pconst_HasMultipalShade] = false;

                            }
                            dr_TeethDetail[i][pconst_Edit] = true;

                            ViewState["PP_TJobEntry_TeethDetail_DataSet"] = SQL_MyDataSet_TeethDetail_Information;
                            return true;
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
            finally
            {

            }
            return false;
        }

        private bool CheckForNotExistingTeethSequence(int varProductID, int varJobDesignID)
        {
            DataSet SQL_MyDataSet_ProductDetail_Information = new DataSet();
            SQL_MyDataSet_ProductDetail_Information = (ViewState["PP_TJobEntryProductDetail_DataSet"] as DataSet).Copy();
            DataSet SQL_MyDataSet_TeethDetail_Information = new DataSet();
            SQL_MyDataSet_TeethDetail_Information = (ViewState["PP_TJobEntry_TeethDetail_DataSet"] as DataSet);

            DataSet SQL_MyDataSet_ToothPreferenceDetail_Information = new DataSet();
            SQL_MyDataSet_ToothPreferenceDetail_Information = (Session[BL_Common.Common.Const_JobEntry_ToothPreference_Session] as DataSet);

            DataRow[] dr_ProductDetail = SQL_MyDataSet_ProductDetail_Information.Tables[0].Select("ProductID = " + varProductID + "and JobDesignID= " + varJobDesignID);
            DataRow[] dr_TeethDetail = SQL_MyDataSet_TeethDetail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Select("ProductID = " + varProductID + "and JobDesignID= " + varJobDesignID);
            string varToothNumberSequenceID = dr_ProductDetail[0][pconst_grdTeethNumberFreshInformation_ToothNumberSequenceID].ToString();
            string[] arr = varToothNumberSequenceID.Split(',');
            int varCount = 0;
            try
            {
                if (SQL_MyDataSet_TeethDetail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows.Count > 0)
                {
                    for (int i = 0; i < dr_TeethDetail.Length; i++)
                    {
                        varCount = 0;
                        for (int j = 0; j < arr.Length; j++)
                        {
                            if (dr_TeethDetail[i][pconst_ToothNumberSequenceID].ToString() != arr[j].ToString() == true)
                            {
                                varCount++;
                            }
                        }
                        if (varCount == arr.Length)
                        {
                            dr_TeethDetail[i][pconst_Delete] = true;
                        }
                    }
                    SQL_MyDataSet_TeethDetail_Information.AcceptChanges();
                    ViewState["PP_TJobEntry_TeethDetail_DataSet"] = SQL_MyDataSet_TeethDetail_Information;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
            finally
            {

            }
            return false;
        }


        private bool CheckForNotExistingTeethToothPreferenceDetail(int varProductID, int varJobDesignID)
        {
            DataSet SQL_MyDataSet_ProductDetail_Information = new DataSet();
            SQL_MyDataSet_ProductDetail_Information = (ViewState["PP_TJobEntryProductDetail_DataSet"] as DataSet).Copy();
            DataSet SQL_MyDataSet_TeethDetail_Information = new DataSet();
            SQL_MyDataSet_TeethDetail_Information = (ViewState["PP_TJobEntry_TeethDetail_DataSet"] as DataSet);
            DataSet SQL_MyDataSet_ToothPreferenceDetail_Information = new DataSet();
            SQL_MyDataSet_ToothPreferenceDetail_Information = (Session[BL_Common.Common.Const_JobEntry_ToothPreference_Session] as DataSet);


            DataRow[] dr_ProductDetail = SQL_MyDataSet_ProductDetail_Information.Tables[0].Select("ProductID = " + varProductID + "and JobDesignID= " + varJobDesignID);
            DataRow[] dr_TeethDetail = SQL_MyDataSet_TeethDetail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Select("ProductID = " + varProductID + "and JobDesignID= " + varJobDesignID);
            string varToothNumberSequenceID = dr_ProductDetail[0][pconst_grdTeethNumberFreshInformation_ToothNumberSequenceID].ToString();
            string[] arr = varToothNumberSequenceID.Split(',');
            int varCount = 0;
            try
            {
                if (SQL_MyDataSet_TeethDetail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows.Count > 0)
                {
                    for (int i = 0; i < dr_TeethDetail.Length; i++)
                    {
                        varCount = 0;
                        for (int j = 0; j < arr.Length; j++)
                        {
                            if (dr_TeethDetail[i][pconst_ToothNumberSequenceID].ToString() != arr[j].ToString() == true)
                            {
                                varCount++;
                            }
                        }
                        if (varCount == arr.Length)
                        {
                            dr_TeethDetail[i][pconst_Delete] = true;
                        }
                    }
                    SQL_MyDataSet_TeethDetail_Information.AcceptChanges();
                    (Session[BL_Common.Common.Const_JobEntry_ToothPreference_Session]) = SQL_MyDataSet_TeethDetail_Information;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
            finally
            {

            }
            return false;
        }
        private void CreateNewDatasetForTeethDetail(int varProductID, int varJobDesignID)
        {
            string[] varShadePreference = (Session["ShadeIDs"] as string[]);
            string[] varTeethstructure = (Session["JobPreferenceID"] as string[]);
            DataSet SQL_MyDataSet_TeethDetail_Information = new DataSet();
            DataSet SQL_MyDataSet_ProductDetail_Information = new DataSet();
            SQL_MyDataSet_ProductDetail_Information = (ViewState["PP_TJobEntryProductDetail_DataSet"] as DataSet).Copy();
            SQL_MyDataSet_TeethDetail_Information = (ViewState["PP_TJobEntry_TeethDetail_DataSet"] as DataSet);
            DataSet SQL_MyDataSet_ToothPreferenceDetail_Information = new DataSet();
            //SQL_MyDataSet_ToothPreferenceDetail_Information = (Session[BL_Common.Common.Const_JobEntry_ToothPreference_Session] as DataSet);
            DataRow[] dr_TeethDetail = SQL_MyDataSet_TeethDetail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Select("ProductID = '" + varProductID + "' and JobDesignID= '" + varJobDesignID + "' and Delete =" + false);
            DataRow[] dr_Detail = SQL_MyDataSet_ProductDetail_Information.Tables[0].Select("ProductID = '" + varProductID + "' and JobDesignID= '" + varJobDesignID + "'");
            string[] varSelectedTeethSequence = dr_Detail[0][pconst_grdTeethNumberFreshInformation_ToothNumberSequenceID].ToString().Split(',');
            for (int i = 0; i < varSelectedTeethSequence.Length; i++)
            {
                if (CheckForExistingTeethSequence(varProductID, varJobDesignID, varSelectedTeethSequence[i], varShadePreference) == false)
                {
                    DataRow dr_TeethDetailNewRow = SQL_MyDataSet_TeethDetail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].NewRow();
                    dr_TeethDetailNewRow[pconst_ToothDetailID] = 0;
                    dr_TeethDetailNewRow[pconst_ReferenceID] = 0;
                    dr_TeethDetailNewRow[pconst_JobEntryDetailID] = 0;


                    //dr_TeethDetailNewRow["ToothPreferenceDetailID"] = 0;
                    //dr_TeethDetailNewRow["FeedBackDetailID"] = 0;
                    //dr_TeethDetailNewRow["QuestionChoicesID"] = 0;
                    //dr_TeethDetailNewRow["DescriptiveAnswer"] = 0;
                    //dr_TeethDetailNewRow["ModuleID"] = 0;
                    dr_TeethDetailNewRow[pconst_ToothNumberSequenceID] = varSelectedTeethSequence[i].ToString();
                    dr_TeethDetailNewRow[pconst_JobDesignID] = dr_Detail[0][pconst_JobDesignID];
                    dr_TeethDetailNewRow[pconst_JobDesignCode] = dr_Detail[0][pconst_JobDesignCode];
                    dr_TeethDetailNewRow[pconst_JobDesign] = dr_Detail[0][pconst_JobDesign];
                    if (varShadePreference[Convert.ToInt32(varSelectedTeethSequence[i]) - 1] != null && varShadePreference[Convert.ToInt32(varSelectedTeethSequence[i]) - 1] != "")
                    {
                        dr_TeethDetailNewRow[pconst_ShadeID] = varShadePreference[Convert.ToInt32(varSelectedTeethSequence[i]) - 1];// varShadePreference[Convert.ToInt32((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.Substring((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.IndexOf('e') + 1)) - 1] == null ? 0.ToString() : varShadePreference[Convert.ToInt32((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.Substring((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.IndexOf('e') + 1)) - 1];
                        dr_TeethDetailNewRow[pconst_ShadeID_Old] = varShadePreference[Convert.ToInt32(varSelectedTeethSequence[i]) - 1];// == null ? 0.ToString() : varShadePreference[Convert.ToInt32(varSelectedTeethSequence[i]) - 1];// varShadePreference[Convert.ToInt32((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.Substring((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.IndexOf('e') + 1)) - 1] == null ? 0.ToString() : varShadePreference[Convert.ToInt32((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.Substring((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.IndexOf('e') + 1)) - 1];
                    }
                    else
                    {
                        dr_TeethDetailNewRow[pconst_ShadeID] = 0.ToString();//: varShadePreference[Convert.ToInt32(varSelectedTeethSequence[i]) - 1];// varShadePreference[Convert.ToInt32((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.Substring((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.IndexOf('e') + 1)) - 1] == null ? 0.ToString() : varShadePreference[Convert.ToInt32((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.Substring((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.IndexOf('e') + 1)) - 1];
                        dr_TeethDetailNewRow[pconst_ShadeID_Old] = 0.ToString();
                    }
                    if (Convert.ToInt32(varSelectedTeethSequence[i]) <= 16)
                    {
                        dr_TeethDetailNewRow[pconst_ShadeCode] = (grdShadeLeft.Items[0][varSelectedTeethSequence[i].ToString()].Controls[0] as TextBox).Text;// == null ? (grdShadeRight.Items[0][varSelectedTeethSequence[i].ToString()].Controls[0] as TextBox) : (grdShadeLeft.Items[0][varSelectedTeethSequence[i].ToString()].Controls[0] as TextBox).Text;
                        dr_TeethDetailNewRow[pconst_Shade] = (grdShadeLeft.Items[0][varSelectedTeethSequence[i].ToString()].Controls[0] as TextBox).Text;
                    }
                    else
                    {
                        dr_TeethDetailNewRow[pconst_ShadeCode] = (grdShadeRight.Items[0][varSelectedTeethSequence[i].ToString()].Controls[0] as TextBox).Text;// == null ? (grdShadeRight.Items[0][varSelectedTeethSequence[i].ToString()].Controls[0] as TextBox) : (grdShadeLeft.Items[0][varSelectedTeethSequence[i].ToString()].Controls[0] as TextBox).Text;
                        dr_TeethDetailNewRow[pconst_Shade] = (grdShadeRight.Items[0][varSelectedTeethSequence[i].ToString()].Controls[0] as TextBox).Text;
                    }

                    dr_TeethDetailNewRow[pconst_JobPreferenceID] = 0;
                    dr_TeethDetailNewRow[pconst_JobPreferenceCode] = "";
                    dr_TeethDetailNewRow[pconst_JobPreference] = "";
                    dr_TeethDetailNewRow[pconst_HasMultipalShade] = false;
                    if (CheckForMultipleShadesForTeethSequence(varSelectedTeethSequence[i].ToString()) == true)
                    {
                        dr_TeethDetailNewRow[pconst_HasMultipalShade] = true;
                        dr_TeethDetailNewRow[pconst_ShadeID] = 0.ToString();
                        dr_TeethDetailNewRow[pconst_ShadeID_Old] = 0.ToString();
                        dr_TeethDetailNewRow[pconst_ShadeCode] = "";
                        dr_TeethDetailNewRow[pconst_Shade] = "";
                    }
                    else
                    {
                        dr_TeethDetailNewRow[pconst_HasMultipalShade] = false;

                    }
                    dr_TeethDetailNewRow[pconst_Edit] = false;
                    dr_TeethDetailNewRow[pconst_Delete] = false;
                    dr_TeethDetailNewRow[pconst_grdTeethNumberFreshInformation_ProductID] = dr_Detail[0][pconst_grdTeethNumberFreshInformation_ProductID];

                    SQL_MyDataSet_TeethDetail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows.Add(dr_TeethDetailNewRow);
                }


                if (CheckForExistingToothPreferenceDetail(varProductID, varJobDesignID, varSelectedTeethSequence[i], varTeethstructure) == false)
                {
                    DataRow dr_TeethDetailNewRow = SQL_MyDataSet_TeethDetail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].NewRow();
                    dr_TeethDetailNewRow[pconst_ToothDetailID] = 0;
                    dr_TeethDetailNewRow[pconst_ReferenceID] = 0;
                    dr_TeethDetailNewRow[pconst_JobEntryDetailID] = 0;


                    dr_TeethDetailNewRow["ToothPreferenceDetailID"] = 0;
                    dr_TeethDetailNewRow["FeedBackDetailID"] = 0;
                    dr_TeethDetailNewRow["QuestionChoicesID"] = 0;
                    dr_TeethDetailNewRow["DescriptiveAnswer"] = 0;

                    //dr_TeethDetailNewRow[pconst_ToothNumberSequenceID] = varSelectedTeethSequence[i].ToString();**
                    //dr_TeethDetailNewRow[pconst_JobDesignID] = dr_Detail[0][pconst_JobDesignID];
                    //dr_TeethDetailNewRow[pconst_JobDesignCode] = dr_Detail[0][pconst_JobDesignCode];
                    //dr_TeethDetailNewRow[pconst_JobDesign] = dr_Detail[0][pconst_JobDesign];
                    if (varTeethstructure[Convert.ToInt32(varSelectedTeethSequence[i]) - 1] != null && varTeethstructure[Convert.ToInt32(varSelectedTeethSequence[i]) - 1] != "")
                    {
                        dr_TeethDetailNewRow["JobPreferenceID"] = varTeethstructure[Convert.ToInt32(varSelectedTeethSequence[i]) - 1];// varShadePreference[Convert.ToInt32((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.Substring((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.IndexOf('e') + 1)) - 1] == null ? 0.ToString() : varShadePreference[Convert.ToInt32((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.Substring((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.IndexOf('e') + 1)) - 1];
                        dr_TeethDetailNewRow["JobPreferenceID_Old"] = varShadePreference[Convert.ToInt32(varSelectedTeethSequence[i]) - 1];// == null ? 0.ToString() : varShadePreference[Convert.ToInt32(varSelectedTeethSequence[i]) - 1];// varShadePreference[Convert.ToInt32((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.Substring((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.IndexOf('e') + 1)) - 1] == null ? 0.ToString() : varShadePreference[Convert.ToInt32((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.Substring((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.IndexOf('e') + 1)) - 1];
                    }
                    else
                    {
                        dr_TeethDetailNewRow["JobPreferenceID"] = 0.ToString();//: varShadePreference[Convert.ToInt32(varSelectedTeethSequence[i]) - 1];// varShadePreference[Convert.ToInt32((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.Substring((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.IndexOf('e') + 1)) - 1] == null ? 0.ToString() : varShadePreference[Convert.ToInt32((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.Substring((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.IndexOf('e') + 1)) - 1];
                        dr_TeethDetailNewRow["JobPreferenceID_Old"] = 0.ToString();
                    }
                    if (Convert.ToInt32(varSelectedTeethSequence[i]) <= 16)
                    {
                        dr_TeethDetailNewRow["Description"] = (grdShadeLeft.Items[0][varSelectedTeethSequence[i].ToString()].Controls[0] as TextBox).Text;// == null ? (grdShadeRight.Items[0][varSelectedTeethSequence[i].ToString()].Controls[0] as TextBox) : (grdShadeLeft.Items[0][varSelectedTeethSequence[i].ToString()].Controls[0] as TextBox).Text;
                        //dr_TeethDetailNewRow["Description"] = (grdShadeLeft.Items[0][varSelectedTeethSequence[i].ToString()].Controls[0] as TextBox).Text;
                    }
                    else
                    {
                        dr_TeethDetailNewRow["Code"] = (grdShadeRight.Items[0][varSelectedTeethSequence[i].ToString()].Controls[0] as TextBox).Text;// == null ? (grdShadeRight.Items[0][varSelectedTeethSequence[i].ToString()].Controls[0] as TextBox) : (grdShadeLeft.Items[0][varSelectedTeethSequence[i].ToString()].Controls[0] as TextBox).Text;
                        //dr_TeethDetailNewRow["Code"] = (grdShadeRight.Items[0][varSelectedTeethSequence[i].ToString()].Controls[0] as TextBox).Text;
                    }

                    dr_TeethDetailNewRow[pconst_JobPreferenceID] = 0;
                    dr_TeethDetailNewRow[pconst_JobPreferenceCode] = "";
                    dr_TeethDetailNewRow[pconst_JobPreference] = "";
                    dr_TeethDetailNewRow[pconst_HasMultipalShade] = false;
                    //if (CheckForMultipleShadesForTeethSequence(varSelectedTeethSequence[i].ToString()) == true)
                    //{
                    //    dr_TeethDetailNewRow[pconst_HasMultipalShade] = true;
                    //    dr_TeethDetailNewRow[pconst_ShadeID] = 0.ToString();
                    //    dr_TeethDetailNewRow[pconst_ShadeID_Old] = 0.ToString();
                    //    dr_TeethDetailNewRow[pconst_ShadeCode] = "";
                    //    dr_TeethDetailNewRow[pconst_Shade] = "";

                    //    dr_TeethDetailNewRow["TeethstructureID"] = 0.ToString();
                    //    dr_TeethDetailNewRow["Code"] = "";
                    //    dr_TeethDetailNewRow["Description"] = "";
                    //}
                    //else
                    //{
                    //    dr_TeethDetailNewRow[pconst_HasMultipalShade] = false;

                    //}
                    dr_TeethDetailNewRow[pconst_Edit] = false;
                    dr_TeethDetailNewRow[pconst_Delete] = false;
                    dr_TeethDetailNewRow[pconst_grdTeethNumberFreshInformation_ProductID] = dr_Detail[0][pconst_grdTeethNumberFreshInformation_ProductID];

                    SQL_MyDataSet_TeethDetail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows.Add(dr_TeethDetailNewRow);
                }

            }

            (Session[BL_Common.Common.Const_JobEntry_ToothPreference_Session]) = SQL_MyDataSet_TeethDetail_Information;
            CheckForNotExistingTeethSequence(varProductID, varJobDesignID);
            CheckForNotExistingTeethToothPreferenceDetail(varProductID, varJobDesignID);
            // SetMultipleShadeIndication();
            CheckingCheckboxForTeethPreferences(varProductID, varJobDesignID);
        }

        private void SetControlValueFromDetailDataset(int varProductID, int varJobDesignID)
        {
            varShadePreference = Session["ShadeIDs"] as string[];
            varTeethstructure = Session["JobPreferenceID"] as string[];
            DataSet SQL_MyDataSet_TeethDetail_Information = new DataSet();
            SQL_MyDataSet_TeethDetail_Information = (ViewState["PP_TJobEntry_TeethDetail_DataSet"] as DataSet);
            DataSet SQL_MyDataSet_ProductDetail_Information = new DataSet();
            SQL_MyDataSet_ProductDetail_Information = (ViewState["PP_TJobEntryProductDetail_DataSet"] as DataSet).Copy();

            //DataSet SQL_MyDataSet_ToothPreferenceDetail_Information = new DataSet();
            //SQL_MyDataSet_ToothPreferenceDetail_Information = (Session[BL_Common.Common.Const_JobEntry_ToothPreference_Session] as DataSet);
            DataRow[] dr_TeethDetail = SQL_MyDataSet_TeethDetail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Select("ProductID = " + varProductID + "and JobDesignID= " + varJobDesignID + " and Delete =" + false);
            DataRow[] dr_ProductDetail = SQL_MyDataSet_ProductDetail_Information.Tables[0].Select("ProductID = " + varProductID + "and JobDesignID= " + varJobDesignID);
            //DataRow[] dr_ToothPreferenceDetail = SQL_MyDataSet_ToothPreferenceDetail_Information.Tables[0].Select("ProductID = " + varProductID + "and JobDesignID= " + varJobDesignID);
            if (dr_ProductDetail.Length > 0)
            {
                txtProductCode.Text = dr_ProductDetail[0][pconst_grdTeethNumberFreshInformation_ProductCode].ToString();
                txtProduct.Text = dr_ProductDetail[0][pconst_grdTeethNumberFreshInformation_Product].ToString();
                hdfProductID.Value = dr_ProductDetail[0][pconst_grdTeethNumberFreshInformation_ProductID].ToString();
                hdfAlloyID.Value = dr_ProductDetail[0][pconst_grdTeethNumberFreshInformation_AlloyComID].ToString();
                hdfAlloyCode.Value = dr_ProductDetail[0][pconst_grdTeethNumberFreshInformation_AlloyComCode].ToString();
                hdfAlloy.Value = dr_ProductDetail[0][pconst_grdTeethNumberFreshInformation_AlloyCom].ToString();
                hdfUserCanChangeAlloy.Value = dr_ProductDetail[0][pconst_grdTeethNumberFreshInformation_UserCanChangeAlloy].ToString();
                hdfDefultProcessPlanID.Value = dr_ProductDetail[0][pconst_grdTeethNumberFreshInformation_ProcessPlanID].ToString();
                txtJobDesignCode.Text = dr_ProductDetail[0][pconst_grdTeethNumberFreshInformation_JobDesignCode].ToString();
                txtJobDesign.Text = dr_ProductDetail[0][pconst_grdTeethNumberFreshInformation_JobDesign].ToString();
                txtCouponCode.Text = dr_ProductDetail[0][pconst_grdTeethNumberFreshInformation_CouponCode].ToString();
                hdfJobDesign.Value = dr_ProductDetail[0][pconst_grdTeethNumberFreshInformation_JobDesignID].ToString();
                chkIsProductChange.Checked = Convert.ToBoolean(dr_ProductDetail[0][pconst_grdTeethNumberFreshInformation_IsProductChange]); //product change added by rupesh on 08-04-2019
                hdfSharedRequiredID.Value = dr_ProductDetail[0][pconst_grdTeethNumberFreshInformation_RequiredShade].ToString();

                chkDesignWiseStage.Checked = Convert.ToBoolean(dr_ProductDetail[0][pconst_grdTeethNumberFreshInformation_IsStageDesignWise]);
                ViewState["ProductID"] = hdfProductID.Value;
                ViewState["ProcessPlanID"] = hdfDefultProcessPlanID.Value;
                ViewState["JobDesignID"] = hdfJobDesign.Value;
                GetModuleWiseTeethNumberingSystem(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct), Convert.ToInt32(hdfProductID.Value));
                AddShadesAttribute(true);

                if (Convert.ToInt16(cmbJobTypeSoftwareSubComponent.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Correction))
                {
                    lnkbtnProcess.Visible = true;
                    Search_Detail_Information_Process(Convert.ToInt32(ViewState["JobEntryID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(hdfProductID.Value), Convert.ToInt32(hdfDefultProcessPlanID.Value), Convert.ToInt32(hdfJobDesign.Value));

                }
                else
                {
                    lnkbtnProcess.Visible = false;
                }

                for (int i = 0; i < dr_TeethDetail.Length; i++)
                {

                    if (Convert.ToInt32(dr_TeethDetail[i][pconst_ToothNumberSequenceID]) <= 16)
                    {
                        (grdTeethLeft.Items[0][dr_TeethDetail[i][pconst_ToothNumberSequenceID].ToString()].Controls[0] as CheckBox).Checked = true;
                        (grdTeethLeft.Items[0][dr_TeethDetail[i][pconst_ToothNumberSequenceID].ToString()].Controls[0] as CheckBox).Enabled = true;
                        if (grdShadeLeft.Items.Count > 0)
                            (grdShadeLeft.Items[0][dr_TeethDetail[i][pconst_ToothNumberSequenceID].ToString()].Controls[0] as TextBox).Text = dr_TeethDetail[i][pconst_ShadeCode].ToString();

                        (grdShadeLeft.Items[1][dr_TeethDetail[i][pconst_ToothNumberSequenceID].ToString()].Controls[0] as TextBox).Text = dr_TeethDetail[i][pconst_JobPreferenceCode].ToString();
                        //(grdShadeLeft.Items[0][dr_TeethDetail[i][pconst_ToothNumberSequenceID].ToString()].Controls[0] as TextBox).ReadOnly = false;
                        // (grdShadeLeft.Items[0][dr_TeethDetail[i][pconst_ToothNumberSequenceID].ToString()].Controls[0] as TextBox).Attributes.Add("ondblclick", "OpenFormForMultipleShade('" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry) + "','" + ViewState["JobEntryID"] + "','" + ViewState["ReferenceID"] + "','" + hdfShadeGuide.Value + "','" + dr_TeethDetail[i][pconst_ToothNumberSequenceID] + "','" + hdfProductID.Value + "','" + hdfJobDesign.Value + "',' " + (ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString() + "')");
                        //if (hdfPreferenceFeedBackID.Value != "" && hdfPreferenceFeedBackID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                        //{
                        //    (grdShadeLeft.Items[1][dr_TeethDetail[i][pconst_ToothNumberSequenceID].ToString()].Controls[0] as TextBox).Attributes.Add("ondblclick", "OpenFormForJobPreference('" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry) + "','" + ViewState["JobEntryID"] + "','" + ViewState["ReferenceID"] + "','" + dr_TeethDetail[i][pconst_ToothNumberSequenceID] + "','" + hdfProductID.Value + "','" + txtProductCode.Text + "','" + txtProduct.Text + "','" + hdfJobDesign.Value + "', '" + txtJobDesignCode.Text + "','" + txtJobDesign.Text + "','" + hdfCustomerID.Value + "',' " + (ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine]["Description"].ToString() + "')");
                        //}
                        varShadePreference[Convert.ToByte(dr_TeethDetail[i][pconst_ToothNumberSequenceID]) - 1] = dr_TeethDetail[i][pconst_ShadeID].ToString();
                        varTeethstructure[Convert.ToByte(dr_TeethDetail[i][pconst_ToothNumberSequenceID]) - 1] = dr_TeethDetail[i]["JobPreferenceID"].ToString();
                    }
                    else
                    {
                        (grdTeethRight.Items[0][dr_TeethDetail[i][pconst_ToothNumberSequenceID].ToString()].Controls[0] as CheckBox).Checked = true;
                        (grdTeethRight.Items[0][dr_TeethDetail[i][pconst_ToothNumberSequenceID].ToString()].Controls[0] as CheckBox).Enabled = true;
                        if (grdShadeRight.Items.Count > 0)
                            (grdShadeRight.Items[0][dr_TeethDetail[i][pconst_ToothNumberSequenceID].ToString()].Controls[0] as TextBox).Text = dr_TeethDetail[i][pconst_ShadeCode].ToString();

                        (grdShadeRight.Items[1][dr_TeethDetail[i][pconst_ToothNumberSequenceID].ToString()].Controls[0] as TextBox).Text = dr_TeethDetail[i][pconst_JobPreferenceCode].ToString();
                        //(grdShadeRight.Items[0][dr_TeethDetail[i][pconst_ToothNumberSequenceID].ToString()].Controls[0] as TextBox).ReadOnly = false;
                        //(grdShadeRight.Items[0][dr_TeethDetail[i][pconst_ToothNumberSequenceID].ToString()].Controls[0] as TextBox).Attributes.Add("ondblclick", "OpenFormForMultipleShade('" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry) + "','" + ViewState["JobEntryID"] + "','" + ViewState["ReferenceID"] + "','" + hdfShadeGuide.Value + "','" + dr_TeethDetail[i][pconst_ToothNumberSequenceID] + "','" + hdfProductID.Value + "','" + hdfJobDesign.Value + "',' " + (ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString() + "')");
                        //if (hdfPreferenceFeedBackID.Value != "" && hdfPreferenceFeedBackID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                        //{
                        //    (grdShadeRight.Items[1][dr_TeethDetail[i][pconst_ToothNumberSequenceID].ToString()].Controls[0] as TextBox).Attributes.Add("ondblclick", "OpenFormForJobPreference('" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry) + "','" + ViewState["JobEntryID"] + "','" + ViewState["ReferenceID"] + "','" + dr_TeethDetail[i][pconst_ToothNumberSequenceID] + "','" + hdfProductID.Value + "','" + txtProductCode.Text + "','" + txtProduct.Text + "','" + hdfJobDesign.Value + "', '" + txtJobDesignCode.Text + "','" + txtJobDesign.Text + "','" + hdfCustomerID.Value + "',' " + (ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine]["Description"].ToString() + "')");
                        //}
                        varShadePreference[Convert.ToByte(dr_TeethDetail[i][pconst_ToothNumberSequenceID]) - 1] = dr_TeethDetail[i][pconst_ShadeID].ToString();
                        varTeethstructure[Convert.ToByte(dr_TeethDetail[i][pconst_ToothNumberSequenceID]) - 1] = dr_TeethDetail[i]["JobPreferenceID"].ToString();
                    }
                }
                Session["ShadeIDs"] = varShadePreference;
                Session["JobPreferenceID"] = varTeethstructure;
            }


        }

        private decimal GetPriceListRate()
        {
            decimal varPrice = 0;
            int varProductID = 0;
            try
            {
                //objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                //varPrice = objWS_ProductionPlanning.Get_PP_MPricelist_Rate(0, 0, Convert.ToInt32(hdfProductID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProductID.Value), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), 0, 0, 0, Convert.ToDateTime(dtpTransactiondate.SelectedDate), false);
                //return varPrice;

                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                //if (Convert.ToBoolean(hdfProductID.Value == "897") && (chkIsProductPriceChange.Checked==true))
                //{
                //    varPrice = (Decimal)700.00;
                //}

                DataSet ds = new DataSet();  //add by rupesh on 07Nov2020
                ds = new BL_Common.Form_Common_Method().usp_Get_ProductPrice_ByProductID(Convert.ToInt32(hdfProductID.Value));
                if (ds.Tables[0].Rows.Count > 0)
                {
                    varProductID = Convert.ToInt32(ds.Tables[0].Rows[0]["ProductID"].ToString() == "" ? "0" : ds.Tables[0].Rows[0]["ProductID"]);

                }
                if (chkIsProductPriceChange.Checked == true && (Convert.ToBoolean(hdfProductID.Value == Convert.ToString(varProductID))))
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        varPrice = Convert.ToDecimal(ds.Tables[0].Rows[0]["ProductPrice"].ToString() == "" ? "0" : ds.Tables[0].Rows[0]["ProductPrice"]);

                    }
                }
                else if (Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value) !=
                    Convert.ToInt32(hdfReferenceCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceCustomerID.Value))
                {
                    varPrice = objWS_ProductionPlanning.Get_PP_MPricelist_Rate(0, 0, Convert.ToInt32(hdfProductID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProductID.Value), Convert.ToInt32(hdfReferenceCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceCustomerID.Value), 0, 0, 0, Convert.ToDateTime(dtpTransactiondate.SelectedDate), true);
                }

                else
                {
                    varPrice = objWS_ProductionPlanning.Get_PP_MPricelist_Rate(0, 0, Convert.ToInt32(hdfProductID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProductID.Value), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), 0, 0, 0, Convert.ToDateTime(dtpTransactiondate.SelectedDate), false);
                }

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
            int varProductID = 0;
            try
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                DataSet ds = new DataSet();  //add by rupesh on 07Nov2020
                ds = new BL_Common.Form_Common_Method().usp_Get_ProductPrice_ByProductID(Convert.ToInt32(hdfProductID.Value));
                if (ds.Tables[0].Rows.Count > 0)
                {
                    varProductID = Convert.ToInt32(ds.Tables[0].Rows[0]["ProductID"].ToString() == "" ? "0" : ds.Tables[0].Rows[0]["ProductID"]);

                }
                if (chkIsProductPriceChange.Checked == true && (Convert.ToBoolean(hdfProductID.Value == Convert.ToString(varProductID))))
                {
                    ds = new BL_Common.Form_Common_Method().usp_Get_ProductPrice_ByProductID(Convert.ToInt32(hdfProductID.Value));
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        varRefCustPrice = Convert.ToDecimal(ds.Tables[0].Rows[0]["ProductPrice"].ToString() == "" ? "0" : ds.Tables[0].Rows[0]["ProductPrice"]);
                    }
                }
                else if (Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value) !=
                    Convert.ToInt32(hdfReferenceCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceCustomerID.Value))
                {
                    varRefCustPrice = objWS_ProductionPlanning.Get_PP_MPricelist_Rate(0, 0, Convert.ToInt32(hdfProductID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProductID.Value), Convert.ToInt32(hdfReferenceCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceCustomerID.Value), 0, 0, 0, Convert.ToDateTime(dtpTransactiondate.SelectedDate), false);
                }
                else
                {
                    varRefCustPrice = objWS_ProductionPlanning.Get_PP_MPricelist_Rate(0, 0, Convert.ToInt32(hdfProductID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProductID.Value), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), 0, 0, 0, Convert.ToDateTime(dtpTransactiondate.SelectedDate), false);
                }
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

        private void Update_Detail_Dataset(string varSelectedTeethSequenceID, string varSelectedTeeth, int varselectedTeethCount)
        {
            // new code on 14 noo to get price based on customer and product

            decimal varPrice = 0;
            decimal varRefCustPrice = 0;

            bool varchargeRedoCase = Convert.ToBoolean(ViewState["chargeRedoCase"]);
            decimal varchargeRedoCasePer = Convert.ToDecimal(ViewState["chargeRedoCasePer"]);

            varPrice = GetPriceListRate();
            varRefCustPrice = GeRefCustPriceListRate();


            if (Convert.ToInt16(cmbJobTypeSoftwareSubComponent.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Redo)
                || Convert.ToInt16(cmbJobTypeSoftwareSubComponent.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Correction))
            {
                //if (varchargeRedoCase == false)
                //{
                //    varPrice = 0;
                //    varRefCustPrice = 0;
                //}
                //else
                //{
                //    varPrice = (varPrice * (varchargeRedoCasePer / 100));
                //    varRefCustPrice = (varRefCustPrice * (varchargeRedoCasePer / 100));
                //}
                varPrice = 0;
                varRefCustPrice = 0;


            }
            else
            {
                varPrice = GetPriceListRate();
                varRefCustPrice = GeRefCustPriceListRate();
            }
            //if (Convert.ToInt16(cmbJobTypeSoftwareSubComponent.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Redo) || Convert.ToInt16(cmbJobTypeSoftwareSubComponent.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Correction))
            //{
            //    if (varchargeRedoCase == false)
            //    {
            //        varPrice = 0;
            //        varRefCustPrice = 0;
            //    }
            //    else
            //    {
            //        varPrice = (varPrice * (varchargeRedoCasePer / 100));
            //        varRefCustPrice = (varRefCustPrice * (varchargeRedoCasePer / 100));
            //    }

            //}
            //else
            //{
            //    varPrice = GetPriceListRate();
            //    varRefCustPrice = GeRefCustPriceListRate();
            //}
            //>>>>>>>>>>>>>>>

            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (ViewState["PP_TJobEntryProductDetail_DataSet"] as DataSet).Copy();
            DataRow[] dr;
            DataRow dr_NewRow;

            dr = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Select("ProductID = " + Convert.ToInt32(hdfProductID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProductID.Value) + " and JobDesignID = " + Convert.ToInt32(hdfJobDesign.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobDesign.Value));
            if ((Convert.ToInt16(cmbJobTypeSoftwareSubComponent.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Redo)) && varchargeRedoCase == true)
            {
                varPrice = Convert.ToDecimal(dr[0][pconst_grdTeethNumberFreshInformation_Price]);
                varRefCustPrice = Convert.ToDecimal(dr[0][pconst_grdTeethNumberFreshInformation_Price]);   // by add sriniwas  for warrany charge only for Redo Case not Correction
            }
            dr_NewRow = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].NewRow();

            if (dr.Length == 0)
            {
                dr_NewRow[pconst_grdTeethNumberFreshInformation_Edit] = false;
                dr_NewRow[pconst_grdTeethNumberFreshInformation_Delete] = false;
                dr_NewRow[pconst_grdTeethNumberFreshInformation_JobEntryDetailID] = 0;
                dr_NewRow[pconst_grdTeethNumberFreshInformation_JobEntryDesignDetailID] = 0;
                dr_NewRow[pconst_grdTeethNumberFreshInformation_ReferenceID] = 0;
                dr_NewRow[pconst_grdTeethNumberFreshInformation_JobEntryID] = 0;
                dr_NewRow[pconst_grdTeethNumberFreshInformation_ProductID] = hdfProductID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProductID.Value;
                dr_NewRow[pconst_grdTeethNumberFreshInformation_ProductCode] = txtProductCode.Text.Trim();
                dr_NewRow[pconst_grdTeethNumberFreshInformation_Product] = txtProduct.Text.Trim();
                dr_NewRow[pconst_grdTeethNumberFreshInformation_JobDesignID] = hdfJobDesign.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobDesign.Value;
                dr_NewRow[pconst_grdTeethNumberFreshInformation_JobDesignCode] = txtJobDesignCode.Text.Trim();
                dr_NewRow[pconst_grdTeethNumberFreshInformation_JobDesign] = txtJobDesign.Text.Trim();
                dr_NewRow[pconst_grdTeethNumberFreshInformation_IsStageDesignWise] = chkDesignWiseStage.Checked;
                dr_NewRow[pconst_grdTeethNumberFreshInformation_SelectedToothNumber] = varSelectedTeeth;
                dr_NewRow[pconst_grdTeethNumberFreshInformation_ToothNumberSequenceID] = varSelectedTeethSequenceID;
                dr_NewRow[pconst_grdTeethNumberFreshInformation_NoOfUnit] = varselectedTeethCount;

                dr_NewRow[pconst_grdTeethNumberFreshInformation_Price] = varPrice;
                dr_NewRow[pconst_grdTeethNumberFreshInformation_PriceListPrice] = varPrice;
                dr_NewRow[pconst_grdTeethNumberFreshInformation_PriceAfterDiscount] = varPrice;

                dr_NewRow[pconst_grdTeethNumberFreshInformation_AlloyComID] = hdfAlloyID.Value;
                dr_NewRow[pconst_grdTeethNumberFreshInformation_AlloyComCode] = hdfAlloyCode.Value;
                dr_NewRow[pconst_grdTeethNumberFreshInformation_AlloyCom] = hdfAlloy.Value;
                dr_NewRow[pconst_grdTeethNumberFreshInformation_UserCanChangeAlloy] = Convert.ToBoolean(hdfUserCanChangeAlloy.Value == "" ? false : Convert.ToBoolean(hdfUserCanChangeAlloy.Value));
                dr_NewRow[pconst_grdTeethNumberFreshInformation_ProcessPlanID] = hdfDefultProcessPlanID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDefultProcessPlanID.Value; ;
                dr_NewRow[pconst_grdTeethNumberFreshInformation_Latest] = true;
                dr_NewRow[pconst_grdTeethNumberFreshInformation_Remark] = "";

                dr_NewRow[pconst_grdTeethNumberFreshInformation_RefPrice] = varRefCustPrice;
                dr_NewRow[pconst_grdTeethNumberFreshInformation_RefPriceListPrice] = varRefCustPrice;

                dr_NewRow[pconst_grdTeethNumberFreshInformation_CouponCode] = txtCouponCode.Text.Trim();
                dr_NewRow[pconst_grdTeethNumberFreshInformation_RequiredShade] = hdfSharedRequiredID.Value;
                dr_NewRow[pconst_grdTeethNumberFreshInformation_IsProductChange] = chkIsProductChange.Checked;//product change added by rupesh on 08-04-2019
                dr_NewRow[pconst_grdTeethNumberFreshInformation_IsSystemAdded] = false;
                dr_NewRow[pconst_grdTeethNumberFreshInformation_IsDigitalModelProduct] = false;



                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows.Add(dr_NewRow);

            }
            else
            {
                if (dr[0][pconst_grdTeethNumberFreshInformation_JobEntryDetailID].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    dr[0][pconst_grdTeethNumberFreshInformation_ReferenceID] = 0;
                    dr[0][pconst_grdTeethNumberFreshInformation_JobEntryID] = 0;
                    dr[0][pconst_grdTeethNumberFreshInformation_JobEntryDetailID] = 0;
                    dr[0][pconst_grdTeethNumberFreshInformation_JobEntryDesignDetailID] = 0;
                    dr[0][pconst_grdTeethNumberFreshInformation_Edit] = false;
                }
                else
                {
                    dr[0][pconst_grdTeethNumberFreshInformation_Edit] = true;
                }
                dr[0][pconst_grdTeethNumberFreshInformation_ProductID] = hdfProductID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProductID.Value;
                dr[0][pconst_grdTeethNumberFreshInformation_ProductCode] = txtProductCode.Text.Trim();
                dr[0][pconst_grdTeethNumberFreshInformation_Product] = txtProduct.Text.Trim();
                dr[0][pconst_grdTeethNumberFreshInformation_JobDesignID] = hdfJobDesign.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobDesign.Value;
                dr[0][pconst_grdTeethNumberFreshInformation_JobDesignCode] = txtJobDesignCode.Text.Trim();
                dr[0][pconst_grdTeethNumberFreshInformation_JobDesign] = txtJobDesign.Text.Trim();
                dr[0][pconst_grdTeethNumberFreshInformation_IsStageDesignWise] = chkDesignWiseStage.Checked;
                dr[0][pconst_grdTeethNumberFreshInformation_SelectedToothNumber] = varSelectedTeeth;
                dr[0][pconst_grdTeethNumberFreshInformation_ToothNumberSequenceID] = varSelectedTeethSequenceID;
                dr[0][pconst_grdTeethNumberFreshInformation_NoOfUnit] = varselectedTeethCount;
                dr[0][pconst_grdTeethNumberFreshInformation_CouponCode] = txtCouponCode.Text.Trim();
                dr[0][pconst_grdTeethNumberFreshInformation_RequiredShade] = hdfSharedRequiredID.Value;
                dr[0][pconst_grdTeethNumberFreshInformation_IsProductChange] = chkIsProductChange.Checked;//product change added by rupesh on 08-04-2019

                //if (Convert.ToDecimal(dr[0][pconst_grdTeethNumberFreshInformation_Price].ToString() == "" ? 0 : dr[0][pconst_grdTeethNumberFreshInformation_Price]) > 0)
                //{
                //    dr[0][pconst_grdTeethNumberFreshInformation_Price] = dr[0][pconst_grdTeethNumberFreshInformation_Price];
                //}
                //else
                //{
                //    dr[0][pconst_grdTeethNumberFreshInformation_Price] = varPrice;
                //}

                //if ((bool)ViewState["ScreenInEditMode"] == false)
                //{
                //    dr[0][pconst_grdTeethNumberFreshInformation_Price] = varPrice; //sanjay on 30/1/2017
                //}

                dr[0][pconst_grdTeethNumberFreshInformation_PriceListPrice] = varPrice;
                dr[0][pconst_grdTeethNumberFreshInformation_PriceAfterDiscount] = varPrice;
                dr[0][pconst_grdTeethNumberFreshInformation_RefPrice] = varRefCustPrice;
                dr[0][pconst_grdTeethNumberFreshInformation_RefPriceListPrice] = varRefCustPrice;

                dr[0][pconst_grdTeethNumberFreshInformation_AlloyComID] = hdfAlloyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAlloyID.Value;
                dr[0][pconst_grdTeethNumberFreshInformation_AlloyComCode] = hdfAlloyCode.Value;
                dr[0][pconst_grdTeethNumberFreshInformation_AlloyCom] = hdfAlloy.Value;
                dr[0][pconst_grdTeethNumberFreshInformation_ProcessPlanID] = hdfDefultProcessPlanID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDefultProcessPlanID.Value; ;
                dr[0][pconst_grdTeethNumberFreshInformation_Latest] = true;
                dr[0][pconst_grdTeethNumberFreshInformation_UserCanChangeAlloy] = Convert.ToBoolean(hdfUserCanChangeAlloy.Value == "" ? false : Convert.ToBoolean(hdfUserCanChangeAlloy.Value));


            }
            ViewState["PP_TJobEntryProductDetail_DataSet"] = SQL_MyDataSet_Detail_Information;

        }

        private void Update_OtherDetail_Dataset()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (ViewStateOtherInfo == null)
                ViewStateOtherInfo = new List<BL_Common.PP_TJobEntry_OtherInfoDTO>();

            BL_Common.PP_TJobEntry_OtherInfoDTO objOtherInfo = new BL_Common.PP_TJobEntry_OtherInfoDTO();

            objOtherInfo.ProductID = Convert.ToInt32(hdfProductID.Value == "" ? "0" : hdfProductID.Value);
            objOtherInfo.JobDesignID = Convert.ToInt32(hdfJobDesign.Value == "" ? "0" : hdfJobDesign.Value);
            objOtherInfo.JobEntryNo = "";
            objOtherInfo.Shoulder = chkShoulder.Checked;
            objOtherInfo.DeepChamper = chkDeepChamfer.Checked;
            objOtherInfo.LightChamfer = chkLightChamfer.Checked;
            objOtherInfo.Chamfer = chkChamfer.Checked;
            objOtherInfo.ShoulderWithBevel = chkSWBevel.Checked;
            objOtherInfo.FeatherEdge = chkFeather.Checked;
            objOtherInfo.TrayIn = rdTrayIn.Checked;
            objOtherInfo.BisqueBake = rbBisqueBake.Checked;
            objOtherInfo.CopingTryIn = rbCopingTryIn.Checked;
            objOtherInfo.PMMATryIn = rbPMMATryIn.Checked;
            objOtherInfo.Final = rbFinal.Checked;
            objOtherInfo.TrayIn_Other = rbOther.Checked;
            objOtherInfo.TrayIn_Remarks = txtOther_1.Text;
            objOtherInfo.ImpressionUL = chkImpressionUL.Checked;


            objOtherInfo.SettingTry = rbSettingTry.Checked;
            objOtherInfo.DesignCPD = rbDesignCPD.Checked;
            objOtherInfo.JIGGtry = rbJIGGtry.Checked;

            objOtherInfo.FullArch = chkFullArch.Checked;
            objOtherInfo.HalfArch = chkHalfArch.Checked;
            objOtherInfo.Articulator = chkArticulator.Checked;
            objOtherInfo.Bite = chkBite.Checked;
            objOtherInfo.ModuleUL = chkModelsUL.Checked;
            objOtherInfo.Photos = chkPhotos.Checked;
            objOtherInfo.Enclosed_Other = chkOthers.Checked;
            objOtherInfo.Enclosed_Remarks = txtOther_2.Text;
            objOtherInfo.Light = chkLight.Checked;
            objOtherInfo.Medium = chkMedium.Checked;
            objOtherInfo.Heavy = chkHeavy.Checked;
            objOtherInfo.FollRelief = chkFollRelief.Checked;
            objOtherInfo.PositiveContact = chkPositiveContact.Checked;
            objOtherInfo.MetalOcculusal = chkMetalOcculusal.Checked;
            objOtherInfo.ReductionCoping = chkReductionCoping.Checked;
            objOtherInfo.AdjustOpposite = chkAdjustOpposing.Checked;
            objOtherInfo.Broad_CE = chkBroad.Checked;
            objOtherInfo.Light_CE = chkLight_CE.Checked;
            objOtherInfo.Tight_CE = chkTight.Checked;
            objOtherInfo.Facial180 = chkFacial.Checked;
            objOtherInfo.AllAround360 = chkAllAround.Checked;
            objOtherInfo.ModifiedRidge = chkModifiedRidge.Checked;
            objOtherInfo.FullRidge = chkFullRidge.Checked;
            objOtherInfo.Sanitary = chkSanitary.Checked;
            objOtherInfo.Ovate = chkOvate.Checked;
            objOtherInfo.NoMetalCollar = chkNoMetalCollar.Checked;
            objOtherInfo.MetalLingualCollar = chkMetalLingualCollar.Checked;
            objOtherInfo.MetalCollar360 = chkMetalCollar.Checked;
            objOtherInfo.MetalOccusal_Lingual = chkMetalocclusalLingual.Checked;
            objOtherInfo.MetalIsland = chkMetalIsland.Checked;
            objOtherInfo.OtherInstructions = txtOtherInstructions.Text;
            objOtherInfo.ImpressionLower = chkImpressionLower.Checked;
            objOtherInfo.ModelsLower = chkModelsLower.Checked;

            //New Options Added - May 4, 2015 --Vikash
            objOtherInfo.Photos_Email = chkPhotos_Email.Checked;
            objOtherInfo.Photos_Case = chkPhotos_Case.Checked;
            objOtherInfo.Photos_Rx = chkPhotos_Rx.Checked;
            objOtherInfo.AlginateImpression = chkAlginateImpression.Checked;
            objOtherInfo.Dark = chkDark.Checked;
            objOtherInfo.Staining_Pan = chkStainingPan.Checked;
            objOtherInfo.Tobacco = chkTobacco.Checked;
            objOtherInfo.Florocis = chkFlorocis.Checked;
            objOtherInfo.Occlusal_Others = chkOtherOC.Checked;
            objOtherInfo.Occlusal_Remarks = txtOtherOC.Text;
            objOtherInfo.CloseEmbrasures = chkCloseEmbrasure.Checked;
            objOtherInfo.DiastemaCloseMesial = chkDiastema.Checked;
            objOtherInfo.CloseDistal = chkCloseDistal.Checked;
            objOtherInfo.Bullet = chkBullet.Checked;
            objOtherInfo.MetalCollar180 = chk180MetalCollar.Checked;
            objOtherInfo.pointMetalColor = chkPointMetalCollar.Checked;
            objOtherInfo.GumsMargin = chkGumsMargin.Checked;
            objOtherInfo.DeepMargin = chkDeepMargin.Checked;
            objOtherInfo.StudyModel = chkStudyModel.Checked;
            objOtherInfo.PD = chkPD.Checked;
            objOtherInfo.ShoulderPorcelain = chkShoulderPorcelain.Checked;
            objOtherInfo.PinkPorcelain = chkPinkPorcelain.Checked;
            objOtherInfo.BiteRaise5mm = chkBiteRase5MM.Checked;
            objOtherInfo.BiteRaise6mm = chkBiteRase6MM.Checked;
            objOtherInfo.BiteRaise7mm = chkBiteRase7MM.Checked;
            objOtherInfo.Jig = chkJig.Checked;
            objOtherInfo.BallTop = chkBallTop.Checked;
            objOtherInfo.ImpressionPostScrew = chkImpressionPostScrew.Checked;
            objOtherInfo.Analog = chkAnalog.Checked;
            objOtherInfo.GingivalMask = chkGingivalMask.Checked;
            objOtherInfo.Abutment = chkAbutment.Checked;
            objOtherInfo.CementRetained = chkCementRetained.Checked;
            objOtherInfo.ScrewRetained = chkScrewRetained.Checked;
            objOtherInfo.CRWithScrewAccessHole = chkCRWithScrewAccessHole.Checked;
            objOtherInfo.AbutmentFinishLine = chkAbutmentFinishLine.Checked;
            objOtherInfo.GingivalFinishLine = chkGingivalFinishLine.Checked;
            objOtherInfo.Supragingival = chkSupragingival.Checked;
            objOtherInfo.Dot5mm_Subgingival = chkdot5mmSubgingival.Checked;
            objOtherInfo.Equigingival = chkEquigingival.Checked;
            objOtherInfo.OnemmSubgingival = chk1mmSubgingival.Checked;


            objOtherInfo.TTFullArch = chkTTFullArch.Checked;
            objOtherInfo.TTHalfArch = chkTTHalfArch.Checked;
            objOtherInfo.TripleTray_Color = "";// cpTT.SelectedColor.Name;//chkTripleTray.ForeColor.Name;
            objOtherInfo.NoHighPoint = chkNoHighPoint.Checked;
            objOtherInfo.SmallScrew = chkSmallScrew.Checked;

            objOtherInfo.SmallScrew_Qty = txtSmallScrew.Text.Trim();
            objOtherInfo.Abutment_Qty = txtAbutment.Text.Trim();
            objOtherInfo.GingivalMask_Qty = txtGingivalMask.Text.Trim();
            objOtherInfo.Analog_Qty = txtAnalog.Text.Trim();
            objOtherInfo.ImpPostScrew_Qty = txtImpPostScrew.Text.Trim();
            objOtherInfo.BallTop_Qty = txtBallTop.Text.Trim();
            objOtherInfo.Jig_Qty = txtJig.Text.Trim();
            objOtherInfo.FullArch_Qty = (txtFullArch.Text == "" ? "0" : txtFullArch.Text);
            objOtherInfo.HalfArch_Qty = (txtHalfArch.Text == "" ? "0" : txtHalfArch.Text);
            objOtherInfo.TTFullArch_Qty = (txtTTFullArch.Text == "" ? "0" : txtTTFullArch.Text);
            objOtherInfo.TTHalfArch_Qty = (txtTTHalfArch.Text == "" ? "0" : txtTTHalfArch.Text);
            objOtherInfo.Articulator_Qty = (txtArticulator.Text == "" ? "0" : txtArticulator.Text);
            objOtherInfo.OutstationPatientDate = objLogin_Information.NullDate;

            //cmbAttention.SelectedValue = cmbAttention.SelectedValue == "" ? "0" : cmbAttention.SelectedValue;


            bool isAlreadyExist = ViewStateOtherInfo.Exists(x => x.ProductID == Convert.ToInt32(hdfProductID.Value == "" ? "0" : hdfProductID.Value) && x.JobDesignID == Convert.ToInt32(hdfJobDesign.Value == "" ? "0" : hdfJobDesign.Value));
            if (isAlreadyExist)
            {
                objOtherInfo.OtherInfoID = ViewStateOtherInfo.Where(x => x.ProductID == Convert.ToInt32(hdfProductID.Value == "" ? "0" : hdfProductID.Value) && x.JobDesignID == Convert.ToInt32(hdfJobDesign.Value == "" ? "0" : hdfJobDesign.Value)).ToList().FirstOrDefault().OtherInfoID;
                objOtherInfo.ReferenceID = ViewStateOtherInfo.Where(x => x.ProductID == Convert.ToInt32(hdfProductID.Value == "" ? "0" : hdfProductID.Value) && x.JobDesignID == Convert.ToInt32(hdfJobDesign.Value == "" ? "0" : hdfJobDesign.Value)).ToList().FirstOrDefault().ReferenceID;
                objOtherInfo.edit = true;
                objOtherInfo.delete = false;
                ViewStateOtherInfo.RemoveAll(x => x.ProductID == Convert.ToInt32(hdfProductID.Value == "" ? "0" : hdfProductID.Value) && x.JobDesignID == Convert.ToInt32(hdfJobDesign.Value == "" ? "0" : hdfJobDesign.Value));

            }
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
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (ViewStateOtherInfo != null)
            {
                BL_Common.PP_TJobEntry_OtherInfoDTO objOtherInfo = new BL_Common.PP_TJobEntry_OtherInfoDTO();
                objOtherInfo = ViewStateOtherInfo.Where(x => x.ProductID == Convert.ToInt32(hdfProductID.Value == "" ? "0" : hdfProductID.Value) && x.JobDesignID == Convert.ToInt32(hdfJobDesign.Value == "" ? "0" : hdfJobDesign.Value)).FirstOrDefault();
                if (objOtherInfo != null)
                {

                    chkShoulder.Checked = objOtherInfo.Shoulder;
                    chkDeepChamfer.Checked = objOtherInfo.DeepChamper;
                    chkLightChamfer.Checked = objOtherInfo.LightChamfer;
                    chkChamfer.Checked = objOtherInfo.Chamfer;
                    chkSWBevel.Checked = objOtherInfo.ShoulderWithBevel;
                    chkFeather.Checked = objOtherInfo.FeatherEdge;
                    rdTrayIn.Checked = objOtherInfo.TrayIn;
                    rbBisqueBake.Checked = objOtherInfo.BisqueBake;
                    rbCopingTryIn.Checked = objOtherInfo.CopingTryIn;
                    rbPMMATryIn.Checked = objOtherInfo.PMMATryIn;
                    rbFinal.Checked = objOtherInfo.Final;
                    rbOther.Checked = objOtherInfo.TrayIn_Other;
                    txtOther_1.Text = objOtherInfo.TrayIn_Remarks;
                    chkImpressionUL.Checked = objOtherInfo.ImpressionUL;


                    rbSettingTry.Checked = objOtherInfo.SettingTry;
                    rbDesignCPD.Checked = objOtherInfo.DesignCPD;
                    rbJIGGtry.Checked = objOtherInfo.JIGGtry;

                    chkFullArch.Checked = objOtherInfo.FullArch;
                    chkHalfArch.Checked = objOtherInfo.HalfArch;

                    chkArticulator.Checked = objOtherInfo.Articulator;
                    chkBite.Checked = objOtherInfo.Bite;
                    chkModelsUL.Checked = objOtherInfo.ModuleUL;
                    chkPhotos.Checked = objOtherInfo.Photos;
                    chkOthers.Checked = objOtherInfo.Enclosed_Other;
                    txtOther_2.Text = objOtherInfo.Enclosed_Remarks;
                    chkLight.Checked = objOtherInfo.Light;
                    chkMedium.Checked = objOtherInfo.Medium;
                    chkHeavy.Checked = objOtherInfo.Heavy;
                    chkFollRelief.Checked = objOtherInfo.FollRelief;
                    chkPositiveContact.Checked = objOtherInfo.PositiveContact;
                    chkMetalOcculusal.Checked = objOtherInfo.MetalOcculusal;
                    chkReductionCoping.Checked = objOtherInfo.ReductionCoping;
                    chkAdjustOpposing.Checked = objOtherInfo.AdjustOpposite;
                    chkBroad.Checked = objOtherInfo.Broad_CE;
                    chkLight_CE.Checked = objOtherInfo.Light_CE;
                    chkTight.Checked = objOtherInfo.Tight_CE;
                    chkFacial.Checked = objOtherInfo.Facial180;
                    chkAllAround.Checked = objOtherInfo.AllAround360;
                    chkModifiedRidge.Checked = objOtherInfo.ModifiedRidge;
                    chkFullRidge.Checked = objOtherInfo.FullRidge;
                    chkSanitary.Checked = objOtherInfo.Sanitary;
                    chkOvate.Checked = objOtherInfo.Ovate;
                    chkNoMetalCollar.Checked = objOtherInfo.NoMetalCollar;
                    chkMetalLingualCollar.Checked = objOtherInfo.MetalLingualCollar;
                    chkMetalCollar.Checked = objOtherInfo.MetalCollar360;
                    chkMetalocclusalLingual.Checked = objOtherInfo.MetalOccusal_Lingual;
                    chkMetalIsland.Checked = objOtherInfo.MetalIsland;
                    txtOtherInstructions.Text = objOtherInfo.OtherInstructions;
                    chkImpressionLower.Checked = objOtherInfo.ImpressionLower;
                    chkModelsLower.Checked = objOtherInfo.ModelsLower;

                    //Vikash - New Options added - May 4, 2015
                    chkPhotos_Email.Checked = objOtherInfo.Photos_Email;
                    chkPhotos_Case.Checked = objOtherInfo.Photos_Case;
                    chkPhotos_Rx.Checked = objOtherInfo.Photos_Rx;
                    chkAlginateImpression.Checked = objOtherInfo.AlginateImpression;
                    chkDark.Checked = objOtherInfo.Dark;
                    chkStainingPan.Checked = objOtherInfo.Staining_Pan;
                    chkTobacco.Checked = objOtherInfo.Tobacco;
                    chkFlorocis.Checked = objOtherInfo.Florocis;
                    chkOtherOC.Checked = objOtherInfo.Occlusal_Others;
                    txtOtherOC.Text = objOtherInfo.Occlusal_Remarks;
                    chkCloseEmbrasure.Checked = objOtherInfo.CloseEmbrasures;
                    chkDiastema.Checked = objOtherInfo.DiastemaCloseMesial;
                    chkCloseDistal.Checked = objOtherInfo.CloseDistal;
                    chkBullet.Checked = objOtherInfo.Bullet;
                    chk180MetalCollar.Checked = objOtherInfo.MetalCollar180;
                    chkPointMetalCollar.Checked = objOtherInfo.pointMetalColor;
                    chkGumsMargin.Checked = objOtherInfo.GumsMargin;
                    chkDeepMargin.Checked = objOtherInfo.DeepMargin;
                    chkStudyModel.Checked = objOtherInfo.StudyModel;
                    chkPD.Checked = objOtherInfo.PD;
                    chkShoulderPorcelain.Checked = objOtherInfo.ShoulderPorcelain;
                    chkPinkPorcelain.Checked = objOtherInfo.PinkPorcelain;
                    chkBiteRase5MM.Checked = objOtherInfo.BiteRaise5mm;
                    chkBiteRase6MM.Checked = objOtherInfo.BiteRaise6mm;
                    chkBiteRase7MM.Checked = objOtherInfo.BiteRaise7mm;
                    chkJig.Checked = objOtherInfo.Jig;
                    chkBallTop.Checked = objOtherInfo.BallTop;
                    chkImpressionPostScrew.Checked = objOtherInfo.ImpressionPostScrew;
                    chkAnalog.Checked = objOtherInfo.Analog;
                    chkGingivalMask.Checked = objOtherInfo.GingivalMask;
                    chkAbutment.Checked = objOtherInfo.Abutment;
                    chkCementRetained.Checked = objOtherInfo.CementRetained;
                    chkScrewRetained.Checked = objOtherInfo.ScrewRetained;
                    chkCRWithScrewAccessHole.Checked = objOtherInfo.CRWithScrewAccessHole;
                    chkAbutmentFinishLine.Checked = objOtherInfo.AbutmentFinishLine;
                    chkGingivalFinishLine.Checked = objOtherInfo.GingivalFinishLine;
                    chkSupragingival.Checked = objOtherInfo.Supragingival;
                    chkdot5mmSubgingival.Checked = objOtherInfo.Dot5mm_Subgingival;
                    chkEquigingival.Checked = objOtherInfo.Equigingival;
                    chk1mmSubgingival.Checked = objOtherInfo.OnemmSubgingival;

                    chkTTFullArch.Checked = objOtherInfo.TTFullArch;
                    chkTTHalfArch.Checked = objOtherInfo.TTHalfArch;
                    //   chkTripleTray.ForeColor = System.Drawing.Color.FromName(objOtherInfo.TripleTray_Color);
                    //cpTT.SelectedColor = System.Drawing.Color.FromName(objOtherInfo.TripleTray_Color);
                    //chkTripleTray_CheckedChanged(null, null);


                    chkNoHighPoint.Checked = objOtherInfo.NoHighPoint;
                    chkSmallScrew.Checked = objOtherInfo.SmallScrew;

                    txtSmallScrew.Text = objOtherInfo.SmallScrew_Qty;
                    txtAbutment.Text = objOtherInfo.Abutment_Qty;
                    txtGingivalMask.Text = objOtherInfo.GingivalMask_Qty;
                    txtAnalog.Text = objOtherInfo.Analog_Qty;
                    txtImpPostScrew.Text = objOtherInfo.ImpPostScrew_Qty;
                    txtBallTop.Text = objOtherInfo.BallTop_Qty;
                    txtJig.Text = objOtherInfo.Jig_Qty;
                    txtFullArch.Text = objOtherInfo.FullArch_Qty;
                    txtHalfArch.Text = objOtherInfo.HalfArch_Qty;
                    txtTTFullArch.Text = objOtherInfo.TTFullArch_Qty;
                    txtTTHalfArch.Text = objOtherInfo.TTHalfArch_Qty;
                    txtArticulator.Text = objOtherInfo.Articulator_Qty;

                    chkJig_CheckedChanged(null, null);
                    chkBallTop_CheckedChanged(null, null);
                    chkImpressionPostScrew_CheckedChanged(null, null);
                    chkAnalog_CheckedChanged(null, null);
                    chkGingivalMask_CheckedChanged(null, null);
                    chkAbutment_CheckedChanged(null, null);
                    chkSmallScrew_CheckedChanged(null, null);
                    chkFullArch_CheckedChanged(null, null);
                    chkHalfArch_CheckedChanged(null, null);
                    chkTTFullArch_CheckedChanged(null, null);
                    chkTTHalfArch_CheckedChanged(null, null);
                    chkArticulator_CheckedChanged(null, null);

                    //New Options Ends here

                    if (rbOther.Checked)
                    {
                        txtOther_1.Visible = true;
                    }
                    if (chkOthers.Checked)
                    {
                        txtOther_2.Visible = true;
                    }
                    //Vikash
                    if (chkOtherOC.Checked)
                    {
                        txtOtherOC.Visible = true;
                    }

                    bool isExist = false;
                    isExist = (chkModelsUL.Checked || chkModelsLower.Checked || chkHalfArch.Checked ||
                                                        chkFullArch.Checked || chkTTHalfArch.Checked ||
                                                       chkTTFullArch.Checked);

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


        protected void grdTeethNumberFreshInformation_PreRender(object source, EventArgs e)
        {

            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdTeethNumberFreshInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdTeethNumberFreshInformation, (ViewState["PP_TJobEntryProductDetail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntryDetail], pconst_grdTeethNumberFreshInformation_Edit, pconst_grdTeethNumberFreshInformation_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }

        //Grid New Code
        protected void grdTeethNumberFreshInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdTeethNumberFreshInformation.DataSource = (DataSet)ViewState["PP_TJobEntryProductDetail_DataSet"];
            }
        }

        //Grid New Code
        //$$$ Sets edit grid row controls style property as per requirement.

        protected void grdTeethNumberFreshInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdTeethNumberFreshInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdTeethNumberFreshInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdTeethNumberFreshInformation);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdTeethNumberFreshInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdTeethNumberFreshInformation_Weight].Controls[0] as RadNumericTextBox), (item[pconst_grdTeethNumberFreshInformation_Remark].Controls[0] as TextBox));

                if ((item[pconst_grdTeethNumberFreshInformation_UserCanChangeAlloy].Controls[0] as CheckBox).Checked == true)
                {
                    (item[pconst_grdTeethNumberFreshInformation_AlloyCode].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdTeethNumberFreshInformation_Alloy].Controls[0] as TextBox).ReadOnly = false;
                }
                else
                {
                    (item[pconst_grdTeethNumberFreshInformation_AlloyCode].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdTeethNumberFreshInformation_Alloy].Controls[0] as TextBox).ReadOnly = true;
                }
                (item[pconst_grdTeethNumberFreshInformation_Weight].Controls[0] as RadNumericTextBox).MinValue = 0;
                (item[pconst_grdTeethNumberFreshInformation_Weight].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
                (item[pconst_grdTeethNumberFreshInformation_Weight].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;
                (item[pconst_grdTeethNumberFreshInformation_Weight].Controls[0] as RadNumericTextBox).MaxValue = BL_Common.Common.Const_Decimal_Max_Value;
                (item[pconst_grdTeethNumberFreshInformation_Price].Controls[0] as RadNumericTextBox).MinValue = 0;
                (item[pconst_grdTeethNumberFreshInformation_Price].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
                (item[pconst_grdTeethNumberFreshInformation_Price].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;
                (item[pconst_grdTeethNumberFreshInformation_Price].Controls[0] as RadNumericTextBox).MaxValue = BL_Common.Common.Const_Decimal_Max_Value;

                if (objLogin_Information.ChangePrice == true)
                {
                    (item[pconst_grdTeethNumberFreshInformation_Price].Controls[0] as RadNumericTextBox).ReadOnly = false;
                    (item[pconst_grdTeethNumberFreshInformation_RefPrice].Controls[0] as RadNumericTextBox).ReadOnly = false;
                }
                else
                {
                    (item[pconst_grdTeethNumberFreshInformation_Price].Controls[0] as RadNumericTextBox).ReadOnly = true;
                    (item[pconst_grdTeethNumberFreshInformation_RefPrice].Controls[0] as RadNumericTextBox).ReadOnly = true;
                }
            }
            if (e.Item is GridCommandItem)
            {
                hdfItemCommandLabelName.Value = pconst_grdTeethNumberFreshInformation_ProductCode + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            }

        }

        //Grid New Code
        //$$$ binds dropdown columns combo with event.

        protected void grdTeethNumberFreshInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    GridEditableItem item = (GridEditableItem)e.Item;
                    Session["grdTeethNumberFreshInformation_Row"] = e;
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {

                        ((e.Item as GridEditableItem)[pconst_grdTeethNumberFreshInformation_AlloyCode].Controls[0] as TextBox).AutoPostBack = true;
                        ((e.Item as GridEditableItem)[pconst_grdTeethNumberFreshInformation_AlloyCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtAlloy_TextChanged);
                        BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MAlloy, ((e.Item as GridEditableItem)[pconst_grdTeethNumberFreshInformation_AlloyCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdTeethNumberFreshInformation_AlloyCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdTeethNumberFreshInformation.ID);

                    }
                    else
                    {
                        ((e.Item as GridEditableItem)[pconst_grdTeethNumberFreshInformation_Alloy].Controls[0] as TextBox).AutoPostBack = true;
                        ((e.Item as GridEditableItem)[pconst_grdTeethNumberFreshInformation_Alloy].Controls[0] as TextBox).TextChanged += new EventHandler(txtAlloy_TextChanged);
                        BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MAlloy, ((e.Item as GridEditableItem)[pconst_grdTeethNumberFreshInformation_Alloy].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdTeethNumberFreshInformation_AlloyCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdTeethNumberFreshInformation.ID);
                    }

                }
            }
            catch (Exception ex)
            {

                ajxmngr.Alert(ex.Message);
            }
        }

        private void SetStageDesignWise(int varProductID, int varJobDesignID)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (ViewState["PP_TJobEntryProductStageDetail_DataSet"] as DataSet);
            DataRow[] dr = SQL_MyDataSet_Detail_Information.Tables[0].Select("ProductID =" + varProductID);
            for (int i = 0; i < dr.Length; i++)
            {
                dr[i][pconst_grd_JobDesignID] = varJobDesignID;
            }
            ViewState["PP_TJobEntryProductStageDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
        }

        protected void txtAlloy_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MAlloy, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdTeethNumberFreshInformation_AlloyCode.ToString()), out My_DataRow);
            (varGridEditableItem[pconst_grdTeethNumberFreshInformation_AlloyID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdTeethNumberFreshInformation_AlloyCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdTeethNumberFreshInformation_Alloy].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            if ((varGridEditableItem[pconst_grdTeethNumberFreshInformation_AlloyID].Controls[0] as RadNumericTextBox).Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdTeethNumberFreshInformation_Remark].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdTeethNumberFreshInformation_Alloy].Controls[0] as TextBox));
            }
            ViewState["SearchComponentButtonClicked"] = false;
        }

        protected void grdTeethNumberFreshInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
            if ((e.CommandName == RadGrid.DeleteCommandName))//Comment as Per Sujit 
            {
                if ((grdTeethNumberFreshInformation.Items[e.Item.ItemIndex][pconst_grdTeethNumberFreshInformation_JobEntryDetailID].Text != BL_Common.Common.Const_Zero_Value_In_String_DataType) && (grdTeethNumberFreshInformation.Items[e.Item.ItemIndex][pconst_grdTeethNumberFreshInformation_JobEntryDetailID].Text != pconst_grdBlankSpace)
                     && (Convert.ToBoolean(grdTeethNumberFreshInformation.Items[e.Item.ItemIndex]["IsSystemAdded"].Text) == true)
                     && (e.CommandName == RadGrid.DeleteCommandName))
                {
                    e.Canceled = true;
                    ajxmngr.Alert("This is System Added Product. Delete Not Allowed");
                    return;
                }
            }

            //if ((e.CommandName == RadGrid.EditCommandName))
            //{
            //    if ((grdTeethNumberFreshInformation.Items[e.Item.ItemIndex][pconst_grdTeethNumberFreshInformation_JobEntryDetailID].Text != BL_Common.Common.Const_Zero_Value_In_String_DataType) && (grdTeethNumberFreshInformation.Items[e.Item.ItemIndex][pconst_grdTeethNumberFreshInformation_JobEntryDetailID].Text != pconst_grdBlankSpace)
            //         && (Convert.ToBoolean(grdTeethNumberFreshInformation.Items[e.Item.ItemIndex]["IsDigitalModelProduct"].Text) == true)
            //         && ((e.CommandName == RadGrid.EditCommandName)))
            //    {
            //        e.Canceled = true;
            //        ajxmngr.Alert("This is Digital Model Product. Edit Not Allowed");
            //        return;
            //    }
            //}
            hdfSearchComponent.Value = "";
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
                    if ((grdTeethNumberFreshInformation.EditItems.Count != 0) || (grdTeethNumberFreshInformation.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                }
            }

            if (e.CommandName == "RowClick")
            {
                if ((grdTeethNumberFreshInformation.EditItems.Count != 0) || (grdTeethNumberFreshInformation.MasterTableView.IsItemInserted == true))
                {
                    e.Canceled = true;
                    return;
                }
                if (e.Item.IsInEditMode == false)
                {
                    ClearControls(false);

                    SetControlValueFromDetailDataset(Convert.ToInt32(grdTeethNumberFreshInformation.Items[e.Item.ItemIndex][pconst_grdTeethNumberFreshInformation_ProductID].Text), Convert.ToInt32(grdTeethNumberFreshInformation.Items[e.Item.ItemIndex][pconst_grdTeethNumberFreshInformation_JobDesignID].Text));

                    ViewState["ProcessPlanID"] = grdTeethNumberFreshInformation.Items[e.Item.ItemIndex][pconst_grdTeethNumberFreshInformation_ProcessPlanID].Text;
                    ViewState["ProductID"] = grdTeethNumberFreshInformation.Items[e.Item.ItemIndex][pconst_grdTeethNumberFreshInformation_ProductID].Text;
                    ViewState["JobDesignID"] = grdTeethNumberFreshInformation.Items[e.Item.ItemIndex][pconst_grdTeethNumberFreshInformation_JobDesignID].Text;
                    ViewState["hdfSharedRequiredID"] = grdTeethNumberFreshInformation.Items[e.Item.ItemIndex][pconst_grdTeethNumberFreshInformation_RequiredShade].Text;



                    grdFreshStageInfo.Rebind();
                    SetMultipleShadeIndication(Convert.ToInt32(ViewState["ProductID"]), Convert.ToInt32(ViewState["JobDesignID"]));
                    SetMultipleToothPreferenceDetailIndication(Convert.ToInt32(ViewState["ProductID"]), Convert.ToInt32(ViewState["JobDesignID"]));//**
                    Set_OtherDetail_Dataset();
                    if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true)
                    {
                        int varJobEntryID, varJobEntryReferenceID, varProductID, varJobDesignID;

                        varJobEntryID = Convert.ToInt32(grdTeethNumberFreshInformation.Items[e.Item.ItemIndex][pconst_grdTeethNumberFreshInformation_JobEntryID].Text);
                        varJobEntryReferenceID = Convert.ToInt32(grdTeethNumberFreshInformation.Items[e.Item.ItemIndex][pconst_grdTeethNumberFreshInformation_ReferenceID].Text);
                        varProductID = Convert.ToInt32(grdTeethNumberFreshInformation.Items[e.Item.ItemIndex][pconst_grdTeethNumberFreshInformation_ProductID].Text);
                        varJobDesignID = Convert.ToInt32(grdTeethNumberFreshInformation.Items[e.Item.ItemIndex][pconst_grdTeethNumberFreshInformation_JobDesignID].Text);

                        //txtCouponCode.Text = Convert.ToInt32(grdTeethNumberFreshInformation.Items[e.Item.ItemIndex][pconst_grdTeethNumberFreshInformation_ColIndex_CouponCode].Text);

                        if (grdTeethNumberFreshInformation.Items[e.Item.ItemIndex][pconst_grdTeethNumberFreshInformation_JobEntryDetailID].Text != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                        {
                            if (Convert.ToInt16(cmbJobTypeSoftwareSubComponent.SelectedValue) != Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Redo) && Convert.ToInt16(cmbJobTypeSoftwareSubComponent.SelectedValue) != Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Correction))
                            {
                                //  EnableDesableTeethStructureControls(BL_Common.Form_Common_Method.JobEntry_ProcessStarted(varJobEntryID, varJobEntryReferenceID, varProductID, varJobDesignID));
                            }
                        }
                    }
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (ViewState["PP_TJobEntryProductDetail_DataSet"] as DataSet).Copy();
                    ViewState["PP_TJobEntryProductDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
                }
            }
        }

        private void EnableDesableTeethStructureControls(bool varEnable)
        {
            if (varEnable == true)
            {
                imgbtnAdd.Enabled = false;
                grdFreshStageInfo.Enabled = false;
                //grdTeethNumberFreshInformation.Enabled = false;
                grdShadeLeft.Enabled = false;
                grdShadeRight.Enabled = false;
                grdTeethLeft.Enabled = false;
                grdTeethRight.Enabled = false;
                txtProductCode.Enabled = false;
                imgbtnProductCode.Enabled = false;
                txtJobDesignCode.Enabled = false;
                imgbtnJobDesignCode.Enabled = false;
                chkDesignWiseStage.Enabled = false;

            }
            else
            {
                imgbtnAdd.Enabled = true;
                grdFreshStageInfo.Enabled = true;
                grdShadeLeft.Enabled = true;
                grdShadeRight.Enabled = true;
                grdTeethLeft.Enabled = true;
                grdTeethRight.Enabled = true;
                //grdTeethNumberFreshInformation.Enabled = true;
                txtProductCode.Enabled = true;
                imgbtnProductCode.Enabled = true;
                txtJobDesignCode.Enabled = true;
                imgbtnJobDesignCode.Enabled = true;
                chkDesignWiseStage.Enabled = true;

            }
        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName)
        {
            try
            {
                if (varColumnUniqueName == pconst_grdTeethNumberFreshInformation_AlloyID)
                {
                    ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString());
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }

        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_TJobEntryProductDetail_DataSet"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[e.Item.ItemIndex];

                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false)
                        {

                            DataSet_Row[pconst_grdTeethNumberFreshInformation_Edit] = true;
                            ViewState["PP_TJobEntryProductDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
                        }
                    }
                }
                else
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_TJobEntryProductDetail_DataSet"];
                    ViewState["Item_Deleted"] = !Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[(grdTeethNumberFreshInformation.CurrentPageIndex * grdTeethNumberFreshInformation.PageSize) + e.Item.ItemIndex][pconst_grdTeethNumberFreshInformation_Delete]);
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[(grdTeethNumberFreshInformation.CurrentPageIndex * grdTeethNumberFreshInformation.PageSize) + e.Item.ItemIndex][pconst_grdTeethNumberFreshInformation_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[(grdTeethNumberFreshInformation.CurrentPageIndex * grdTeethNumberFreshInformation.PageSize) + e.Item.ItemIndex][pconst_grdTeethNumberFreshInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[(grdTeethNumberFreshInformation.CurrentPageIndex * grdTeethNumberFreshInformation.PageSize) + e.Item.ItemIndex][pconst_grdTeethNumberFreshInformation_Delete].ToString()));
                    ViewState["PP_TJobEntryProductDetail_DataSet"] = SQL_MyDataSet_Detail_Information;

                    if (ViewStateOtherInfo == null)
                        ViewStateOtherInfo = new List<BL_Common.PP_TJobEntry_OtherInfoDTO>();

                    BL_Common.PP_TJobEntry_OtherInfoDTO objOtherInfo = new BL_Common.PP_TJobEntry_OtherInfoDTO();
                    if (ViewStateOtherInfo.Count > 0)
                    {
                        ViewStateOtherInfo.Find(x => x.ProductID == Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[(grdTeethNumberFreshInformation.CurrentPageIndex * grdTeethNumberFreshInformation.PageSize) + e.Item.ItemIndex][pconst_grdTeethNumberFreshInformation_ProductID]) &&
                         x.JobDesignID == Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[(grdTeethNumberFreshInformation.CurrentPageIndex * grdTeethNumberFreshInformation.PageSize) + e.Item.ItemIndex][pconst_grdTeethNumberFreshInformation_JobDesignID])).delete = true;
                    }

                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        private bool CheckForMultipleShadesForTeethSequence(string varSelectedTeeth)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == false)
            {
                if ((Session[BL_Common.Common.Const_JobEntry_MultipleShade_Session] as DataSet) == null)
                {
                    return false;
                }
                else if ((Session[BL_Common.Common.Const_JobEntry_MultipleShade_Session] as DataSet) != null)
                {
                    DataRow[] dr = (Session[BL_Common.Common.Const_JobEntry_MultipleShade_Session] as DataSet).Tables[0].Select("ProductID = " + ViewState["ProductID"] + " and JobDesignID= " + ViewState["JobDesignID"] + " and ToothNumberSequenceID = " + varSelectedTeeth + " and Delete = " + false);
                    if (dr.Length > 1)
                    {
                        return true;
                    }
                }
            }
            else
            {
                if ((Session[BL_Common.Common.Const_JobEntry_MultipleShade_Session] as DataSet) == null)
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TJobEntry_Search_ShadeDetail(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(ViewState["JobEntryID"]), Convert.ToInt32(hdfShadeGuide.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShadeGuide.Value), false);
                    Session[BL_Common.Common.Const_JobEntry_MultipleShade_Session] = SQL_MyDataSet_Detail_Information;
                    DataRow[] dr = (Session[BL_Common.Common.Const_JobEntry_MultipleShade_Session] as DataSet).Tables[0].Select("ProductID = " + ViewState["ProductID"] + " and JobDesignID= " + ViewState["JobDesignID"] + " and ToothNumberSequenceID = " + varSelectedTeeth + " and Delete = " + false);
                    Session[BL_Common.Common.Const_JobEntry_MultipleShade_Session] = null;
                    if (dr.Length > 1)
                    {
                        return true;
                    }
                }
                else if ((Session[BL_Common.Common.Const_JobEntry_MultipleShade_Session] as DataSet) != null)
                {
                    DataRow[] dr = (Session[BL_Common.Common.Const_JobEntry_MultipleShade_Session] as DataSet).Tables[0].Select("ProductID = " + ViewState["ProductID"] + " and JobDesignID= " + ViewState["JobDesignID"] + " and ToothNumberSequenceID = " + varSelectedTeeth + " and Delete = " + false);
                    if (dr.Length > 1)
                    {
                        return true;
                    }
                }
            }
            objWS_ProductionPlanning.Dispose();

            return false;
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
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdTeethNumberFreshInformation);
                    ViewState["PP_TJobEntryProductDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
                    ViewState["PP_TJobEntryProductDetail_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TJobEntry_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, 0, varReferenceID, varJobEntryID, varOldJobEntry);

                    ViewState["PP_TJobEntryProductDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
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
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                List<BL_Common.PP_TJobEntry_Preference1> ViewStateOtherInfo1 = new List<BL_Common.PP_TJobEntry_Preference1>();
                BL_Common.PP_TJobEntry_Preference1 ViewStateOtherInfo = new BL_Common.PP_TJobEntry_Preference1();
                ViewStateOtherInfo1 = objWS_ProductionPlanning.Common_EntryPref_Search(varCustomerID, varBranchID, varDoctorID);
                if (ViewStateOtherInfo1.Count > 0)
                {
                    ViewStateOtherInfo = ViewStateOtherInfo1[0];
                    if (ViewStateOtherInfo != null)
                    {

                        chkShoulder.Checked = ViewStateOtherInfo.Shoulder;
                        chkDeepChamfer.Checked = ViewStateOtherInfo.DeepChamper;
                        chkLightChamfer.Checked = ViewStateOtherInfo.LightChamfer;
                        chkChamfer.Checked = ViewStateOtherInfo.Chamfer;
                        chkSWBevel.Checked = ViewStateOtherInfo.ShoulderWithBevel;
                        chkFeather.Checked = ViewStateOtherInfo.FeatherEdge;
                        rdTrayIn.Checked = ViewStateOtherInfo.TrayIn;
                        rbBisqueBake.Checked = ViewStateOtherInfo.BisqueBake;
                        rbCopingTryIn.Checked = ViewStateOtherInfo.CopingTryIn;
                        rbPMMATryIn.Checked = ViewStateOtherInfo.PMMATryIn;
                        rbFinal.Checked = ViewStateOtherInfo.Final;
                        rbOther.Checked = ViewStateOtherInfo.TrayIn_Other;
                        txtOther_1.Text = ViewStateOtherInfo.TrayIn_Remarks;
                        chkImpressionUL.Checked = ViewStateOtherInfo.ImpressionUL;

                        rbSettingTry.Checked = ViewStateOtherInfo.SettingTry;
                        rbDesignCPD.Checked = ViewStateOtherInfo.DesignCPD;
                        rbJIGGtry.Checked = ViewStateOtherInfo.JIGGtry;

                        chkFullArch.Checked = ViewStateOtherInfo.FullArch;
                        chkHalfArch.Checked = ViewStateOtherInfo.HalfArch;
                        chkArticulator.Checked = ViewStateOtherInfo.Articulator;



                        chkBite.Checked = ViewStateOtherInfo.Bite;
                        chkModelsUL.Checked = ViewStateOtherInfo.ModuleUL;
                        chkPhotos.Checked = ViewStateOtherInfo.Photos;
                        chkOthers.Checked = ViewStateOtherInfo.Enclosed_Other;
                        txtOther_2.Text = ViewStateOtherInfo.Enclosed_Remarks;
                        chkLight.Checked = ViewStateOtherInfo.Light;
                        chkMedium.Checked = ViewStateOtherInfo.Medium;
                        chkHeavy.Checked = ViewStateOtherInfo.Heavy;
                        chkFollRelief.Checked = ViewStateOtherInfo.FollRelief;
                        chkPositiveContact.Checked = ViewStateOtherInfo.PositiveContact;
                        chkMetalOcculusal.Checked = ViewStateOtherInfo.MetalOcculusal;
                        chkReductionCoping.Checked = ViewStateOtherInfo.ReductionCoping;
                        chkAdjustOpposing.Checked = ViewStateOtherInfo.AdjustOpposite;
                        chkBroad.Checked = ViewStateOtherInfo.Broad_CE;
                        chkLight_CE.Checked = ViewStateOtherInfo.Light_CE;
                        chkTight.Checked = ViewStateOtherInfo.Tight_CE;
                        chkFacial.Checked = ViewStateOtherInfo.Facial180;
                        chkAllAround.Checked = ViewStateOtherInfo.AllAround360;
                        chkModifiedRidge.Checked = ViewStateOtherInfo.ModifiedRidge;
                        chkFullRidge.Checked = ViewStateOtherInfo.FullRidge;
                        chkSanitary.Checked = ViewStateOtherInfo.Sanitary;
                        chkOvate.Checked = ViewStateOtherInfo.Ovate;
                        chkNoMetalCollar.Checked = ViewStateOtherInfo.NoMetalCollar;
                        chkMetalLingualCollar.Checked = ViewStateOtherInfo.MetalLingualCollar;
                        chkMetalCollar.Checked = ViewStateOtherInfo.MetalCollar360;
                        chkMetalocclusalLingual.Checked = ViewStateOtherInfo.MetalOccusal_Lingual;
                        chkMetalIsland.Checked = ViewStateOtherInfo.MetalIsland;
                        txtOtherInstructions.Text = ViewStateOtherInfo.OtherInstructions;
                        chkImpressionLower.Checked = ViewStateOtherInfo.ImpressionLower;
                        chkModelsLower.Checked = ViewStateOtherInfo.ModelsLower;

                        //Vikash - New Options added - May 4, 2015
                        chkPhotos_Email.Checked = ViewStateOtherInfo.Photos_Email;
                        chkPhotos_Case.Checked = ViewStateOtherInfo.Photos_Case;
                        chkPhotos_Rx.Checked = ViewStateOtherInfo.Photos_Rx;
                        chkAlginateImpression.Checked = ViewStateOtherInfo.AlginateImpression;
                        chkDark.Checked = ViewStateOtherInfo.Dark;
                        chkStainingPan.Checked = ViewStateOtherInfo.Staining_Pan;
                        chkTobacco.Checked = ViewStateOtherInfo.Tobacco;
                        chkFlorocis.Checked = ViewStateOtherInfo.Florocis;
                        chkOtherOC.Checked = ViewStateOtherInfo.Occlusal_Others;
                        txtOtherOC.Text = ViewStateOtherInfo.Occlusal_Remarks;
                        chkCloseEmbrasure.Checked = ViewStateOtherInfo.CloseEmbrasures;
                        chkDiastema.Checked = ViewStateOtherInfo.DiastemaCloseMesial;
                        chkCloseDistal.Checked = ViewStateOtherInfo.CloseDistal;
                        chkBullet.Checked = ViewStateOtherInfo.Bullet;
                        chk180MetalCollar.Checked = ViewStateOtherInfo.MetalCollar180;
                        chkPointMetalCollar.Checked = ViewStateOtherInfo.pointMetalColor;
                        chkGumsMargin.Checked = ViewStateOtherInfo.GumsMargin;
                        chkDeepMargin.Checked = ViewStateOtherInfo.DeepMargin;
                        chkStudyModel.Checked = ViewStateOtherInfo.StudyModel;
                        chkPD.Checked = ViewStateOtherInfo.PD;
                        chkShoulderPorcelain.Checked = ViewStateOtherInfo.ShoulderPorcelain;
                        chkPinkPorcelain.Checked = ViewStateOtherInfo.PinkPorcelain;
                        chkBiteRase5MM.Checked = ViewStateOtherInfo.BiteRaise5mm;
                        chkBiteRase6MM.Checked = ViewStateOtherInfo.BiteRaise6mm;
                        chkBiteRase7MM.Checked = ViewStateOtherInfo.BiteRaise7mm;
                        chkJig.Checked = ViewStateOtherInfo.Jig;
                        chkBallTop.Checked = ViewStateOtherInfo.BallTop;
                        chkImpressionPostScrew.Checked = ViewStateOtherInfo.ImpressionPostScrew;
                        chkAnalog.Checked = ViewStateOtherInfo.Analog;
                        chkGingivalMask.Checked = ViewStateOtherInfo.GingivalMask;
                        chkAbutment.Checked = ViewStateOtherInfo.Abutment;
                        chkCementRetained.Checked = ViewStateOtherInfo.CementRetained;
                        chkScrewRetained.Checked = ViewStateOtherInfo.ScrewRetained;
                        chkCRWithScrewAccessHole.Checked = ViewStateOtherInfo.CRWithScrewAccessHole;
                        chkAbutmentFinishLine.Checked = ViewStateOtherInfo.AbutmentFinishLine;
                        chkGingivalFinishLine.Checked = ViewStateOtherInfo.GingivalFinishLine;
                        chkSupragingival.Checked = ViewStateOtherInfo.Supragingival;
                        chkdot5mmSubgingival.Checked = ViewStateOtherInfo.Dot5mm_Subgingival;
                        chkEquigingival.Checked = ViewStateOtherInfo.Equigingival;
                        chk1mmSubgingival.Checked = ViewStateOtherInfo.OnemmSubgingival;

                        //chkTripleTray.Checked = ViewStateOtherInfo.TripleTray;
                        //   chkTripleTray.ForeColor = System.Drawing.Color.FromName(ViewStateOtherInfo.TripleTray_Color);
                        //cpTT.SelectedColor = System.Drawing.Color.FromName(ViewStateOtherInfo.TripleTray_Color);
                        //chkTripleTray_CheckedChanged(null, null);


                        chkNoHighPoint.Checked = ViewStateOtherInfo.NoHighPoint;
                        chkSmallScrew.Checked = ViewStateOtherInfo.SmallScrew;
                        chkTTFullArch.Checked = ViewStateOtherInfo.TTFullArch;
                        chkTTHalfArch.Checked = ViewStateOtherInfo.TTHalfArch;

                        txtSmallScrew.Text = ViewStateOtherInfo.SmallScrew_Qty;
                        txtAbutment.Text = ViewStateOtherInfo.Abutment_Qty;
                        txtGingivalMask.Text = ViewStateOtherInfo.GingivalMask_Qty;
                        txtAnalog.Text = ViewStateOtherInfo.Analog_Qty;
                        txtImpPostScrew.Text = ViewStateOtherInfo.ImpPostScrew_Qty;
                        txtBallTop.Text = ViewStateOtherInfo.BallTop_Qty;
                        txtJig.Text = ViewStateOtherInfo.Jig_Qty;
                        txtFullArch.Text = ViewStateOtherInfo.FullArch_Qty;
                        txtHalfArch.Text = ViewStateOtherInfo.HalfArch_Qty;
                        txtTTFullArch.Text = ViewStateOtherInfo.TTFullArch_Qty;
                        txtTTHalfArch.Text = ViewStateOtherInfo.TTHalfArch_Qty;
                        txtArticulator.Text = ViewStateOtherInfo.Articulator_Qty;


                        if (objLogin_Information.AllowChargeRedoCase)
                        {
                            chkchargeRedoCase.Enabled = true;
                        }
                        else
                        {
                            chkchargeRedoCase.Enabled = false;
                        }
                        chkchargeRedoCase_CheckedChanged(null, null);

                        chkJig_CheckedChanged(null, null);
                        chkBallTop_CheckedChanged(null, null);
                        chkImpressionPostScrew_CheckedChanged(null, null);
                        chkAnalog_CheckedChanged(null, null);
                        chkGingivalMask_CheckedChanged(null, null);
                        chkAbutment_CheckedChanged(null, null);
                        chkSmallScrew_CheckedChanged(null, null);
                        chkFullArch_CheckedChanged(null, null);
                        chkHalfArch_CheckedChanged(null, null);
                        chkTTFullArch_CheckedChanged(null, null);
                        chkTTHalfArch_CheckedChanged(null, null);
                        chkArticulator_CheckedChanged(null, null);
                        //New Options Ends here

                        if (rbOther.Checked)
                        {
                            txtOther_1.Visible = true;
                        }
                        if (chkOthers.Checked)
                        {
                            txtOther_2.Visible = true;
                        }
                        //Vikash
                        if (chkOtherOC.Checked)
                        {
                            txtOtherOC.Visible = true;
                        }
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
                    grdTeethNumberFreshInformation.DataSource = (ViewState["PP_TJobEntryProductDetail_DataSet"] as DataSet).Copy();
                    grdTeethNumberFreshInformation.VirtualItemCount = (ViewState["PP_TJobEntryProductDetail_DataSet"] as DataSet).Tables[0].Rows.Count;
                    grdTeethNumberFreshInformation.CurrentPageIndex = 0;
                    grdTeethNumberFreshInformation.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }

        #endregion

        #region Search_ToothDetail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_ToothDetail_Information(int varJobEntryID, int varReferenceID, bool varOldJobEntry)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                //Grid New Code
                //*** Screen wise changes for parameter
                SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TJobEntry_Search_ToothDetail(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, 0, varReferenceID, varJobEntryID, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry), varJobEntryID, true, varOldJobEntry);

                ViewState["PP_TJobEntry_TeethDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
                ViewState["PP_TJobEntry_TeethDetail_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();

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
            objWS_ProductionPlanning.Dispose();
            return returnVal;


        }

        #endregion
        //>>>>

        // <<<<<< Stage grid Coding part

        //New Added Code
        protected void grdFreshStageInfo_PreRender(object source, EventArgs e)
        {

            for (int i = 0; i < grdFreshStageInfo.Items.Count; i++)
            {
                if (i < grdFreshStageInfo.Items.Count)
                {
                    grdFreshStageInfo.Items[i].Edit = true;
                }
            }
            if (Convert.ToString(ViewState["Rebind"]) != "1")
            {
                grdFreshStageInfo.Rebind();
            }

        }

        #region Update_Into_Detail_DataSet

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            DataSet SQL_MyDataSet_ProductDetail_Information = new DataSet();

            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataSet_Detail_Information = (ViewState["PP_TJobEntryProductStageDetail_DataSet"] as DataSet);
                if (SQL_MyDataSet_Detail_Information != null)
                {
                    DataRow[] dr = SQL_MyDataSet_Detail_Information.Tables[0].Select("ProductID = " + ViewState["ProductID"] + " and JobDesignID= " + ViewState["JobDesignID"]);
                    if (chkFullAndFinal.Checked == true)
                    {
                        for (int i = 0; i < dr.Length; i++)
                        {
                            if ((grdFreshStageInfo.Items[i][pconst_grd_Select].FindControl("chkSelect") as CheckBox).Checked == true)
                            {
                                ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo]["Description"].ToString());
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }
                    if (chkFullAndFinal.Checked == false)
                    {
                        for (int i = 0; i < dr.Length; i++)
                        {
                            if ((grdFreshStageInfo.Items[i][pconst_grd_Select].FindControl("chkSelect") as CheckBox).Checked == true &&
                                (grdFreshStageInfo.Items[i][pconst_grd_Select].FindControl("chkSelect") as CheckBox).Enabled == true)
                            {

                                DateTime varExpectedDeliveryDate = Convert.ToDateTime((grdFreshStageInfo.Items[i][pconst_grd_DueDate].Controls[0] as RadDatePicker).SelectedDate == null ? objLogin_Information.ServerDate : (grdFreshStageInfo.Items[i][pconst_grd_DueDate].Controls[0] as RadDatePicker).SelectedDate);
                                var TimePart = (grdFreshStageInfo.Items[i][pconst_grd_DueTime].Controls[0] as RadComboBox).SelectedValue;
                                var date = varExpectedDeliveryDate.AddHours(Convert.ToInt32(TimePart) + 12); // x,y,z are year.month and date respectivel        
                                var varDueDate = date;

                                if (
                                    (grdFreshStageInfo.Items[i][pconst_grd_DueDate].Controls[0] as RadDatePicker).SelectedDate != null &&
                                    varDueDate < objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate())
                                {

                                    ajxmngr.Alert("Due date should not be less than server date for selected process stage.");
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }

                            }
                        }
                    }

                    for (int i = 0; i < dr.Length; i++)
                    {

                        DateTime varExpectedDeliveryDate = Convert.ToDateTime((grdFreshStageInfo.Items[i][pconst_grd_DueDate].Controls[0] as RadDatePicker).SelectedDate == null ? objLogin_Information.ServerDate : (grdFreshStageInfo.Items[i][pconst_grd_DueDate].Controls[0] as RadDatePicker).SelectedDate);
                        var TimePart = (grdFreshStageInfo.Items[i][pconst_grd_DueTime].Controls[0] as RadComboBox).SelectedValue;
                        var date = varExpectedDeliveryDate.AddHours(Convert.ToInt32(TimePart) + 12); // x,y,z are year.month and date respectivel        
                        var varDueDate = date;

                        dr[(grdFreshStageInfo.CurrentPageIndex * grdFreshStageInfo.PageSize) + i][pconst_grd_Select] = (grdFreshStageInfo.Items[i].FindControl("chkSelect") as CheckBox).Checked;
                        //dr[(grdFreshStageInfo.CurrentPageIndex * grdFreshStageInfo.PageSize) + i][pconst_grd_DueDate] = (grdFreshStageInfo.Items[i][pconst_grd_DueDate].Controls[0] as RadDatePicker).SelectedDate == null ? objLogin_Information.NullDate : (grdFreshStageInfo.Items[i][pconst_grd_DueDate].Controls[0] as RadDatePicker).SelectedDate;
                        dr[(grdFreshStageInfo.CurrentPageIndex * grdFreshStageInfo.PageSize) + i][pconst_grd_DueDate] = varDueDate;
                        dr[(grdFreshStageInfo.CurrentPageIndex * grdFreshStageInfo.PageSize) + i][pconst_grd_DueTime] = (grdFreshStageInfo.Items[i][pconst_grd_DueTime].Controls[0] as RadComboBox).SelectedValue;
                        dr[(grdFreshStageInfo.CurrentPageIndex * grdFreshStageInfo.PageSize) + i][pconst_grd_SendDate] = (grdFreshStageInfo.Items[i][pconst_grd_SendDate].Controls[0] as RadDatePicker).SelectedDate == null ? objLogin_Information.NullDate : (grdFreshStageInfo.Items[i][pconst_grd_SendDate].Controls[0] as RadDatePicker).SelectedDate;
                        dr[(grdFreshStageInfo.CurrentPageIndex * grdFreshStageInfo.PageSize) + i][pconst_grd_ReceiveDate] = (grdFreshStageInfo.Items[i][pconst_grd_ReceiveDate].Controls[0] as RadDatePicker).SelectedDate == null ? objLogin_Information.NullDate : (grdFreshStageInfo.Items[i][pconst_grd_ReceiveDate].Controls[0] as RadDatePicker).SelectedDate;
                        dr[(grdFreshStageInfo.CurrentPageIndex * grdFreshStageInfo.PageSize) + i][pconst_grd_Remark] = (grdFreshStageInfo.Items[i][pconst_grd_Remark].Controls[0] as TextBox).Text;
                        dr[(grdFreshStageInfo.CurrentPageIndex * grdFreshStageInfo.PageSize) + i][pconst_grd_Remark1] = (grdFreshStageInfo.Items[i][pconst_grd_Remark1].Controls[0] as TextBox).Text;
                    }
                    ViewState["PP_TJobEntryProductStageDetail_DataSet"] = SQL_MyDataSet_Detail_Information;

                    //if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true && Convert.ToInt32(ViewState["ProductID"]) != 0 && Convert.ToInt32(ViewState["ProductID"]) != 0 && Convert.ToInt32(ViewState["JobDesignID"]) !=0)
                    //{
                    //    SQL_MyDataSet_ProductDetail_Information = (ViewState["PP_TJobEntryProductDetail_DataSet"] as DataSet).Copy();
                    //    DataRow[] dr_Detail = SQL_MyDataSet_ProductDetail_Information.Tables[0].Select("ProductID = " + ViewState["ProductID"] + " and JobDesignID= " + ViewState["JobDesignID"]);
                    //    dr_Detail[0][pconst_grdTeethNumberFreshInformation_Edit] = true;
                    //    ViewState["PP_TJobEntryProductDetail_DataSet"] = SQL_MyDataSet_ProductDetail_Information;
                    //}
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
                objWS_ProductionPlanning.Dispose();
            }
        }

        #endregion

        #region Set_Grid_Value_From_DataSet_StageInformation

        private void Set_Grid_Value_From_DataSet_StageInformation(int varJobEntryID, int varRefereceID, int varProductID, int varProcessPlanID, int varJobDesignID, bool varFromPageLoad, bool varOldJobEntry)
        {
            Search_Detail_Information_StageInformation(varJobEntryID, varRefereceID, varProductID, varProcessPlanID, varJobDesignID, varFromPageLoad, varOldJobEntry);
            grdFreshStageInfo.VirtualItemCount = (ViewState["PP_TJobEntryProductStageDetail_DataSet"] as DataSet).Tables[0].Select("ProductID = " + varProductID + " and JobDesignID= " + varJobDesignID).Length;
            grdFreshStageInfo.DataSource = (ViewState["PP_TJobEntryProductStageDetail_DataSet"] as DataSet).Tables[0].Select("ProductID = " + varProductID + " and JobDesignID= " + varJobDesignID);
            grdFreshStageInfo.Rebind();
        }

        #endregion

        #region Search_Detail_Information_StageInformation //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_StageInformation(int varJobEntryID, int varRefereceID, int varProductID, int varProcessPlanID, int varJobDesignID, bool varFromPageLoad, bool varOldJobEntry)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdFreshStageInfo);
                    ViewState["PP_TJobEntryProductStageDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
                }
                else
                {       // ClearControls(false);

                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TJobEntry_Search_StageDetail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, varRefereceID, varJobEntryID, varProductID, varProcessPlanID, 0, 0, false, varOldJobEntry);

                    if (SearchForExistingProcessPlan(varProcessPlanID, varProductID, varJobDesignID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {

                    }
                    else
                    {
                        SQL_MyDataSet_Detail_Information = UpdateJobDesign(SQL_MyDataSet_Detail_Information, varProcessPlanID, varProductID, varJobDesignID);

                        (ViewState["PP_TJobEntryProductStageDetail_DataSet"] as DataSet).Tables[0].Merge(SQL_MyDataSet_Detail_Information.Tables[0]);
                    }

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
            objWS_ProductionPlanning.Dispose();
            return returnVal;
        }

        #endregion

        private DataSet UpdateJobDesign(DataSet SQL_MyDataSet_StageDetail_Information, int varProcessPlanID, int varProductID, int varJobDesignID)
        {
            try
            {
                DataRow[] dr = SQL_MyDataSet_StageDetail_Information.Tables[0].Select("ProcessPlanID=" + varProcessPlanID);
                for (int i = 0; i < dr.Length; i++)
                {
                    dr[i][pconst_grd_JobDesignID] = varJobDesignID;
                    dr[i][pconst_grd_ProductID] = varProductID;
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

        private DataSet UnSelectAllStageConfirmation()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataSet_Detail_Information = (ViewState["PP_TJobEntryProductStageDetail_DataSet"] as DataSet);
                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Clear();
                //for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                //{
                //    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grd_Select] = false;
                //    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grd_DueDate] = objLogin_Information.NullDate;
                //    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grd_SendDate] = objLogin_Information.NullDate;
                //    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grd_ReceiveDate] = objLogin_Information.NullDate;
                //    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grd_Remark] = "";
                //    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grd_Remark1] = "";
                //}
                ViewState["PP_TJobEntryProductStageDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
                grdFreshStageInfo.Rebind();
                lblExpectedDeliveryDate.Font.Bold = true;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
            finally
            {

            }
            return SQL_MyDataSet_Detail_Information;
        }



        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchForExistingProcessPlan(int varProcessPlanID, int varProductID, int varJobDesignID)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (ViewState["PP_TJobEntryProductStageDetail_DataSet"] as DataSet);
            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdTeethNumberFreshInformation_ProductID]) == varProductID && Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdTeethNumberFreshInformation_JobDesignID]) == varJobDesignID)
                    {
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                    }
                    //if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdTeethNumberFreshInformation_ProductID]) == varProductID && Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdTeethNumberFreshInformation_ProcessPlanID]) == varProcessPlanID)
                    //{
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                    //}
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

        protected void grdFreshStageInfo_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdFreshStageInfo, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdFreshStageInfo, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                if ((item[pconst_grd_DueDate].Controls[0] as RadDatePicker).SelectedDate == objLogin_Information.NullDate)
                {
                    (item[pconst_grd_DueDate].Controls[0] as RadDatePicker).SelectedDate = null;
                }
                //if ((item[pconst_grd_SendDate].Controls[0] as RadDatePicker).SelectedDate == objLogin_Information.NullDate)
                //{
                //    (item[pconst_grd_SendDate].Controls[0] as RadDatePicker).SelectedDate = null;
                //}
                //if ((item[pconst_grd_ReceiveDate].Controls[0] as RadDatePicker).SelectedDate == objLogin_Information.NullDate)
                //{
                //    (item[pconst_grd_ReceiveDate].Controls[0] as RadDatePicker).SelectedDate = null;
                //}



                (item[pconst_grd_ReceiveDate].Controls[0] as RadDatePicker).SelectedDate = null;
                if ((item[pconst_grd_SendDate].Controls[0] as RadDatePicker).SelectedDate != objLogin_Information.NullDate &&
                    (item[pconst_grd_SendDate].Controls[0] as RadDatePicker).SelectedDate != null)
                {
                    (item[pconst_grd_Select].FindControl("chkSelect") as CheckBox).Enabled = false;
                    (item[pconst_grd_DueDate].Controls[0] as RadDatePicker).Enabled = false;
                    (item[pconst_grd_DueTime].Controls[0] as RadComboBox).Enabled = false;
                }
                if ((item[pconst_grd_Select].FindControl("chkSelect") as CheckBox).Checked == false)
                {
                    (item[pconst_grd_DueDate].Controls[0] as RadDatePicker).Enabled = false;
                    (item[pconst_grd_DueTime].Controls[0] as RadComboBox).Enabled = false;
                }


                //(item[pconst_grd_DueDate].Controls[0] as RadDatePicker).DateInput.DateFormat = "dd-MM-yyyy hh:mm tt";
                //(item[pconst_grd_DueDate].Controls[0] as RadDatePicker).DateInput.DisplayDateFormat = "dd-MM-yyyy hh:mm tt";

                (item[pconst_grd_DueDate].Controls[0] as RadDatePicker).DateInput.DateFormat = "dd-MM-yyyy";
                (item[pconst_grd_DueDate].Controls[0] as RadDatePicker).DateInput.DisplayDateFormat = "dd-MM-yyyy";
                (item[pconst_grd_DueDate].Controls[0] as RadDatePicker).Width = System.Web.UI.WebControls.Unit.Percentage(99);

                (item[pconst_grd_SendDate].Controls[0] as RadDatePicker).DateInput.DateFormat = "dd-MM-yyyy hh:mm tt";
                (item[pconst_grd_SendDate].Controls[0] as RadDatePicker).DateInput.DisplayDateFormat = "dd-MM-yyyy hh:mm tt";
                (item[pconst_grd_SendDate].Controls[0] as RadDatePicker).Width = System.Web.UI.WebControls.Unit.Percentage(99);

                (item[pconst_grd_ReceiveDate].Controls[0] as RadDatePicker).DateInput.DateFormat = "dd-MM-yyyy hh:mm tt";
                (item[pconst_grd_ReceiveDate].Controls[0] as RadDatePicker).DateInput.DisplayDateFormat = "dd-MM-yyyy hh:mm tt";
                (item[pconst_grd_ReceiveDate].Controls[0] as RadDatePicker).Width = System.Web.UI.WebControls.Unit.Percentage(99);

                (item[pconst_grd_SendDate].Controls[0] as RadDatePicker).Enabled = false;
                (item[pconst_grd_ReceiveDate].Controls[0] as RadDatePicker).Enabled = false;
            }
        }

        protected void grdFreshStageInfo_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                if (ViewState["PP_TJobEntryProductStageDetail_DataSet"] != null)
                {
                    grdFreshStageInfo.DataSource = (ViewState["PP_TJobEntryProductStageDetail_DataSet"] as DataSet).Tables[0].Select("ProductID = " + ViewState["ProductID"] + " and JobDesignID= " + ViewState["JobDesignID"]);
                }
            }
            //     ViewState["Set_Edit_Column"] = true;
        }
        //>>>>>>>>>>
        // << Component Searc Code//

        //Search_Component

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

        protected void imgbtnShadeGuideCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtShadeGuideCode_TextChanged(sender, e);
        }

        protected void imgbtnIncomingCourierCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtIncomingCourierCode_TextChanged(sender, e);

        }

        protected void imgbtnProductCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtProductCode_TextChanged(sender, e);
        }

        protected void imgbtnJobDesignCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtJobDesignCode_TextChanged(sender, e);
        }

        protected void imgParentCustomerCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtParentCustomerCode_TextChanged(sender, e);
        }

        protected void imgCustomerCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerCode_TextChanged(sender, e);
        }

        protected void imgReferenceCustomer_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtReferenceCustomerCode_TextChanged(sender, e);
        }

        protected void imgbtnBadReasonCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtBadReasonCode_TextChanged(sender, e);
        }

        protected void imgbtnRedoReasonCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtRedoReasonCode_TextChanged(sender, e);
        }

        protected void imgbtnCorrectionReasonCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCorrectionReasonCode_TextChanged(sender, e);
        }

        protected void imgbtnBranchCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtBranchCode_TextChange(sender, e);
        }
        protected void imgbtnDoctor_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDoctorCode_TextChange(sender, e);
        }

        protected void txtBranchCode_TextChange(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfCustomerID.Value != "")
            {
                DataRow My_DataRow;
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, txtBranchCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtBranchCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfReferenceCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceCustomerID.Value), 0, "", txtBranchCode.Text.Trim(), 0, true, 0, true);
                hdfBranchID.Value = My_DataRow["ID"].ToString();
                txtBranchCode.Text = My_DataRow["Code"].ToString();
                txtBranch.Text = My_DataRow["Description"].ToString();
                ViewState["ImageButtonClicked"] = false;
                if (My_DataRow["Description"].ToString() != "")
                {
                    if (hdfBranchID.Value != "" && hdfBranchID.Value != "0")
                        txtDoctorCode_Search(sender, e);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDoctorCode);
                }
                else
                {
                    hdfDoctorID.Value = "";
                    txtDoctorCode.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBranchCode);
                }
            }
            else
            {
                ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
        }

        protected void txtDoctorCode_TextChange(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfBranchID.Value != "")
            {
                DataRow My_DataRow;
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Doctor, txtDoctorCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDoctorCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Doctor, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, Convert.ToInt32(hdfReferenceCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceCustomerID.Value), Convert.ToInt32(hdfBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBranchID.Value), "", txtDoctorCode.Text.Trim(), true);//Convert.ToBoolean(ViewState["ImageButtonClicked"])
                hdfDoctorID.Value = My_DataRow["ID"].ToString();
                txtDoctorCode.Text = My_DataRow["Description"].ToString();
                ViewState["ImageButtonClicked"] = false;
                if (My_DataRow["Description"].ToString() != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductCode);
                    Search_OtherDetail_Information_DP(Convert.ToInt32(hdfReferenceCustomerID.Value), Convert.ToInt32(hdfBranchID.Value), Convert.ToInt32(hdfDoctorID.Value));
                }
                else
                {
                    ClearOtherDetails();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDoctorCode);
                }
            }
            else
            {
                ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBranchCode);
            }
        }

        protected void txtDoctorCode_Search(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfBranchID.Value != "")
            {
                DataRow My_DataRow;
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Doctor, txtDoctorCode.Text.Trim(), true, true, txtDoctorCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Doctor, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, Convert.ToInt32(hdfReferenceCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceCustomerID.Value), Convert.ToInt32(hdfBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBranchID.Value), "", txtDoctorCode.Text.Trim(), true);//Convert.ToBoolean(ViewState["ImageButtonClicked"])
                hdfDoctorID.Value = My_DataRow["ID"].ToString();
                txtDoctorCode.Text = My_DataRow["Description"].ToString();
                ViewState["ImageButtonClicked"] = false;
                if (My_DataRow["Description"].ToString() != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpExpectedDeliveryDate);
                    Search_OtherDetail_Information_DP(Convert.ToInt32(hdfReferenceCustomerID.Value), Convert.ToInt32(hdfBranchID.Value), Convert.ToInt32(hdfDoctorID.Value));
                }
                else
                {
                    ClearOtherDetails();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDoctorCode);
                }
            }
            else
            {
                ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBranchCode);
            }
        }
        protected void txtBadReasonCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MReason_Type, txtBadReasonCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtBadReasonCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MReason, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, txtBadReasonCode.Text.Trim(), Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReasonType.Bad_Imperssion));
            hdfBadReason.Value = My_DataRow["ID"].ToString();
            txtBadReasonCode.Text = My_DataRow["Code"].ToString();
            txtBadReasonDescription.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["Description"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRedoReasonCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBadReasonCode);
            }
        }

        protected void txtRedoReasonCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MReason_Type, txtRedoReasonCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRedoReasonCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MReason, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, txtRedoReasonCode.Text.Trim(), Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReasonType.Redo));
            hdfRedoReason.Value = My_DataRow["ID"].ToString();
            txtRedoReasonCode.Text = My_DataRow["Code"].ToString();
            txtRedoReasonDescription.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["Description"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCorrectionReasonCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRedoReasonCode);
            }

        }

        protected void txtCorrectionReasonCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MReason_Type, txtCorrectionReasonCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCorrectionReasonCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MReason, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, txtCorrectionReasonCode.Text.Trim(), Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReasonType.Correction));
            hdfCorrectionReason.Value = My_DataRow["ID"].ToString();
            txtCorrectionReasonCode.Text = My_DataRow["Code"].ToString();
            txtCorrectionReasonDescription.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["Description"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCorrectionReasonCode);
            }
        }

        protected void chkBadImpression_CheckChanged(object sender, EventArgs e)
        {
            if (chkBadImpression.Checked == true)
            {
                txtBadReasonCode.ReadOnly = false;
                imgbtnBadReasonCode.Enabled = true;
                lblBadReasonCode.Font.Bold = true;

                chkRubberBase.Enabled = true;
                chkAlginate.Enabled = true;

                chkRubberBase.Checked = false;
                chkAlginate.Checked = false;
            }
            else
            {
                txtBadReasonCode.ReadOnly = true;
                imgbtnBadReasonCode.Enabled = false;
                txtBadReasonCode.Text = "";
                txtBadReasonDescription.Text = "";
                hdfBadReason.Value = "";
                lblBadReasonCode.Font.Bold = false;

                chkRubberBase.Enabled = false;
                chkAlginate.Enabled = false;

                chkRubberBase.Checked = false;
                chkAlginate.Checked = false;
            }
        }

        protected void chkFullAndFinal_CheckChanged(object sender, EventArgs e)
        {
            if (chkFullAndFinal.Checked == true)
            {
                BL_Common.Error_Message.ShowConfirm((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_FullAndFinal"] = true;
            }
            else
            {
                dtpExpectedDeliveryDate.SelectedDate = null;
                cmbTimePart.SelectedValue = "0";
                lblExpectedDeliveryDate.Font.Bold = false;
            }

        }

        protected void EnableControlsOnJobType(short varJobType)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (varJobType == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Redo))
            {
                txtRedoReasonCode.ReadOnly = false;
                imgbtnRedoReasonCode.Enabled = true;
                lblRedoReasonCode.Font.Bold = true;
                txtCorrectionReasonCode.ReadOnly = true;
                imgbtnCorrectionReasonCode.Enabled = false;
                lblCorrectionReason.Font.Bold = false;
                txtCorrectionReasonCode.Text = "";
                txtCorrectionReasonDescription.Text = "";
                txtReferenceImpressionNo.ReadOnly = false;
                imgbtnReferenceImpressionNo.Enabled = true;
                lblReferenceImpressionNo.Font.Bold = true;

                txtCustomerCode.Enabled = false;
                imgCustomerCode.Enabled = false;
                txtReferenceCustomerCode.Enabled = false;
                imgbtnReferenceCustomer.Enabled = false;
                txtBranchCode.Enabled = false;
                imgbtnBranchCode.Enabled = false;
                txtParentCustomerCode.Enabled = false;
                imgParentCustomerCode.Enabled = false;
                txtPatient.Enabled = false;
                txtDoctorCode.Enabled = false;
                txtProductCode.Enabled = false;
                imgbtnProductCode.Enabled = false;
                chkDesignWiseStage.Enabled = false;
                txtJobDesignCode.Enabled = false;
                imgbtnJobDesignCode.Enabled = false;
                //chkFullAndFinal.Enabled = false;
                //btnGetDetail.Enabled = false;
                btnGetDetail.Enabled = true;
                //SUDHIR
                txtLabRedo.ReadOnly = false;
                imgbtnLabRedoReason.Enabled = true;
                chkLabRedo.Enabled = true;

                txtDoctorRedo.ReadOnly = false;
                imgbtnDoctorRedoReason.Enabled = true;
                chkDoctorRedo.Enabled = true;
                cmbRedoAttempt.Enabled = true;


                cmbCorrectionType.Enabled = false;
                cmbCorrectionType.SelectedValue = "0";

                chkchargeRedoCase.Enabled = false;
                //END 
            }
            else if (varJobType == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Correction))
            {
                txtRedoReasonCode.ReadOnly = true;
                imgbtnRedoReasonCode.Enabled = false;
                txtCorrectionReasonCode.ReadOnly = false;
                imgbtnCorrectionReasonCode.Enabled = true;
                txtRedoReasonCode.Text = "";
                cmbRedoAttempt.Enabled = false;
                cmbRedoAttempt.SelectedValue = "0";
                txtRedoReasonDescription.Text = "";
                txtReferenceImpressionNo.ReadOnly = false;
                imgbtnReferenceImpressionNo.Enabled = true;

                lblRedoReasonCode.Font.Bold = false;
                lblReferenceImpressionNo.Font.Bold = true;
                lblCorrectionReason.Font.Bold = true;

                btnGetDetail.Enabled = false;

                cmbCorrectionType.Enabled = true;
                cmbCorrectionType.SelectedValue = "0";

                chkchargeRedoCase.Enabled = false;
            }
            else
            {
                txtRedoReasonCode.ReadOnly = true;
                imgbtnRedoReasonCode.Enabled = false;
                txtCorrectionReasonCode.ReadOnly = true;
                imgbtnCorrectionReasonCode.Enabled = false;
                txtRedoReasonCode.Text = "";
                cmbRedoAttempt.Enabled = false;
                cmbRedoAttempt.SelectedValue = "0";
                txtRedoReasonDescription.Text = "";
                txtCorrectionReasonCode.Text = "";
                txtCorrectionReasonDescription.Text = "";
                txtReferenceImpressionNo.ReadOnly = true;
                imgbtnReferenceImpressionNo.Enabled = false;

                lblRedoReasonCode.Font.Bold = false;
                lblReferenceImpressionNo.Font.Bold = false;
                lblCorrectionReason.Font.Bold = false;

                txtCustomerCode.Enabled = true;
                imgCustomerCode.Enabled = true;
                txtReferenceCustomerCode.Enabled = true;
                imgbtnReferenceCustomer.Enabled = true;
                txtBranchCode.Enabled = true;
                imgbtnBranchCode.Enabled = true;
                txtParentCustomerCode.Enabled = true;
                imgParentCustomerCode.Enabled = true;
                txtPatient.Enabled = true;
                txtDoctorCode.Enabled = true;
                txtProductCode.Enabled = true;
                imgbtnProductCode.Enabled = true;
                chkDesignWiseStage.Enabled = true;
                txtJobDesignCode.Enabled = true;
                imgbtnJobDesignCode.Enabled = true;
                chkFullAndFinal.Enabled = true;
                btnGetDetail.Enabled = true;

                txtLabRedo.ReadOnly = true;
                imgbtnLabRedoReason.Enabled = false;
                chkLabRedo.Enabled = false;

                txtDoctorRedo.ReadOnly = true;
                imgbtnDoctorRedoReason.Enabled = false;
                chkDoctorRedo.Enabled = false;

                chkLabRedo.Checked = false;
                txtLabRedo.Text = "";
                chkDoctorRedo.Checked = false;
                txtLabRedoDescription.Text = "";
                hdfLabRedoReasonID.Value = "";
                hdfDoctorRedoReasonID.Value = "";
                txtDoctorRedoDescription.Text = "";

                cmbCorrectionType.Enabled = false;
                cmbCorrectionType.SelectedValue = "0";

                if (objLogin_Information.AllowChargeRedoCase)
                {
                    chkchargeRedoCase.Enabled = true;
                }
                else
                {
                    chkchargeRedoCase.Enabled = false;
                }
                chkchargeRedoCase_CheckedChanged(null, null);
            }
        }

        protected void imgbtnReferenceImpressionNo_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtReferenceImpressionNo_TextChanged(sender, e);
        }

        protected void SearchReferenceInfo()
        {
            //DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, txtReferenceImpressionNo.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtReferenceImpressionNo.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID,
            //   Convert.ToInt32(hdfReferenceJobEntryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceJobEntryID.Value),
            //   Convert.ToInt32(hdfReferenceJobEntryReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceJobEntryReferenceID.Value),
            //   Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
            //   Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_New), 0, txtReferenceImpressionNo.Text.Trim(), objLogin_Information.NullDate, "", objLogin_Information.NullDate, "", objLogin_Information.NullDate, 0, 0, 0, 0, 0, "", 0, "", 0, 0, 0, objLogin_Information.NullDate, objLogin_Information.NullDate);


            string varCaseNotavailable = "";
            DataSet ds = new DataSet();
            ds = new BL_Common.Form_Common_Method().PP_Reference_Search_RegardlessOU(
                 objLogin_Information.LoginOrganizationUnitID == 0 ? Convert.ToInt32(hdfOrganizationUnitID.Value) : objLogin_Information.LoginOrganizationUnitID,
                 txtReferenceImpressionNo.Text.Trim(), out varCaseNotavailable);

            if (varCaseNotavailable == "" || varCaseNotavailable == null)
            {
                hdfCustomerID.Value = ds.Tables[0].Rows[0]["CustomerID"].ToString();
                txtCustomerCode.Text = ds.Tables[0].Rows[0]["CustomerCode"].ToString();
                txtCustomerDescription.Text = ds.Tables[0].Rows[0]["Customer"].ToString();
                hdfPreferenceFeedBackID.Value = ds.Tables[0].Rows[0]["PreferenceFeedBackID"].ToString();
                hdfParentCustomerID.Value = ds.Tables[0].Rows[0]["ParentCustomerID"].ToString();
                txtParentCustomerCode.Text = ds.Tables[0].Rows[0]["ParentCustomerCode"].ToString();
                txtParentDescription.Text = ds.Tables[0].Rows[0]["ParentCustomer"].ToString();
                hdfBranchID.Value = ds.Tables[0].Rows[0]["BranchID"].ToString();
                txtBranchCode.Text = ds.Tables[0].Rows[0]["BranchCode"].ToString();
                txtBranch.Text = ds.Tables[0].Rows[0]["Branch"].ToString();
                hdfIsGroupCustomer.Value = ds.Tables[0].Rows[0]["IsGroupCustomer"].ToString();

                hdfReferenceCustomerID.Value = ds.Tables[0].Rows[0]["ReferenceCustomerID"].ToString();
                txtReferenceCustomerCode.Text = ds.Tables[0].Rows[0]["ReferenceCustomerCode"].ToString();
                txtReferenceCustomer.Text = ds.Tables[0].Rows[0]["ReferenceCustomer"].ToString();
                hdfDoctorID.Value = ds.Tables[0].Rows[0]["DoctorID"].ToString();
                txtDoctorCode.Text = ds.Tables[0].Rows[0]["Doctor"].ToString();
                txtPatient.Text = ds.Tables[0].Rows[0]["Patient"].ToString();
                cmbCaseType.SelectedValue = ds.Tables[0].Rows[0]["CaseTypeID"].ToString();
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
            }
        }

        protected void txtReferenceImpressionNo_TextChanged(object sender, EventArgs e)
        {
            //DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (txtReferenceImpressionNo.Text.Trim() != "")
            {
                //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch, txtReferenceImpressionNo.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtReferenceImpressionNo.ID, out My_DataRow,
                //BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry,
                //objLogin_Information.OrganizationLanguageID,
                //objLogin_Information.LoginLanguageID,
                //objLogin_Information.LoginRoleTypeID,
                //Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                // objLogin_Information.LoginUserID,
                // objLogin_Information.LoginReferenceID,
                //  txtReferenceImpressionNo.Text.Trim(),
                //  "",
                // Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_New),
                // 0, 0, 0);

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

                    ViewState["chargeRedoCase"] = ds.Tables[0].Rows[0]["chargeRedoCase"];
                    ViewState["chargeRedoCasePer"] = ds.Tables[0].Rows[0]["chargeRedoCasePer"];

                    SearchReferenceInfo();
                    Search_OtherDetail_Information_DP(Convert.ToInt32(hdfReferenceCustomerID.Value), Convert.ToInt32(hdfBranchID.Value), Convert.ToInt32(hdfDoctorID.Value));//11.09.2017
                    if (Convert.ToBoolean(hdfIsGroupCustomer.Value == "" ? false.ToString() : hdfIsGroupCustomer.Value) == false)
                    {
                        hdfReferenceCustomerID.Value = hdfCustomerID.Value;
                        txtReferenceCustomerCode.Text = txtCustomerCode.Text;
                        txtReferenceCustomer.Text = txtCustomerDescription.Text;
                        txtReferenceCustomerCode.ReadOnly = true;
                        imgbtnReferenceCustomer.Enabled = false;
                    }

                    if (hdfReferenceJobEntryID.Value != "")
                    {
                        if (hdfCustomerID.Value != "")
                        {
                            GetModuleWiseTeethNumberingSystem(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer), Convert.ToInt32(hdfCustomerID.Value));
                        }
                        SetTeethAndStageDetails(Convert.ToInt32(hdfReferenceJobEntryID.Value), Convert.ToInt32(hdfReferenceJobEntryReferenceID.Value), true, chkFullAndFinal.Checked);
                        if (hdfProductID.Value != "" && hdfJobDesign.Value != "" && hdfPreferenceFeedBackID.Value != "" && hdfPreferenceFeedBackID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType && hdfCustomerID.Value != "")
                        {
                            Search_JobPreferenceDetail_Information(
                           Convert.ToInt32(hdfReferenceJobEntryReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceJobEntryReferenceID.Value),
                            Convert.ToInt32(hdfReferenceJobEntryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceJobEntryID.Value),
                            Convert.ToInt32(hdfProductID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProductID.Value),
                            Convert.ToInt32(hdfJobDesign.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobDesign.Value),
                            Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value));
                        }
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
                    txtCustomerCode.Text = "";
                    txtCustomerDescription.Text = "";
                    hdfPreferenceFeedBackID.Value = "";
                    hdfParentCustomerID.Value = "";
                    txtParentCustomerCode.Text = "";
                    txtParentDescription.Text = "";
                    hdfBranchID.Value = "";
                    txtBranchCode.Text = "";
                    txtBranch.Text = "";
                    hdfIsGroupCustomer.Value = "";
                    hdfReferenceCustomerID.Value = "";
                    txtReferenceCustomerCode.Text = "";
                    txtReferenceCustomer.Text = "";
                    txtReferenceCustomerCode.ReadOnly = false;
                    imgbtnReferenceCustomer.Enabled = true;
                }

                txtCustomerCode.Enabled = false;
                imgCustomerCode.Enabled = false;
                txtReferenceCustomerCode.Enabled = false;
                imgbtnReferenceCustomer.Enabled = false;
                txtBranchCode.Enabled = false;
                imgbtnBranchCode.Enabled = false;
                txtParentCustomerCode.Enabled = false;
                imgParentCustomerCode.Enabled = false;
                txtPatient.Enabled = false;
                txtDoctorCode.Enabled = false;
                txtProductCode.Enabled = false;
                imgbtnProductCode.Enabled = false;
                chkDesignWiseStage.Enabled = false;
                txtJobDesignCode.Enabled = false;
                imgbtnJobDesignCode.Enabled = false;
                //chkFullAndFinal.Enabled = false;
                //btnGetDetail.Enabled = false;

            }
            else
            {
                ajxmngr.Alert("Please Provide Old Impression No.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceImpressionNo);
            }
        }
        //>>>>

        private void CheckForStageDesignWise()
        {
            DataSet SQL_MyDataSet_ProductDetail_Information = new DataSet();
            SQL_MyDataSet_ProductDetail_Information = (ViewState["PP_TJobEntryProductDetail_DataSet"] as DataSet).Copy();
            DataRow[] dr = SQL_MyDataSet_ProductDetail_Information.Tables[0].Select("ProductID =" + Convert.ToInt32(hdfProductID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProductID.Value));
            for (int i = 0; i < dr.Length; i++)
            {
                dr[i][pconst_grdTeethNumberFreshInformation_IsStageDesignWise] = chkDesignWiseStage.Checked;
            }

            ViewState["PP_TJobEntryProductDetail_DataSet"] = SQL_MyDataSet_ProductDetail_Information;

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
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdTeethNumberFreshInformation_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtAlloy_TextChanged(((e1.Item as GridEditableItem)[pconst_grdTeethNumberFreshInformation_AlloyCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtAlloy_TextChanged(((e1.Item as GridEditableItem)[pconst_grdTeethNumberFreshInformation_Alloy].Controls[0] as TextBox), e);
                    }
                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MShade))
                {
                    if (varGridSearchComponent[2] == grdShadeLeft.ID)
                    {
                        ViewState["SearchComponentButtonClicked"] = true;
                        GridItemEventArgs e1 = (GridItemEventArgs)Session["grdShadeLeft_Row"];
                        txt_grdShadeLeft_TextChanged(((e1.Item as GridEditableItem)[varGridSearchComponent[3]].Controls[0] as TextBox), e);
                    }
                    if (varGridSearchComponent[2] == grdShadeRight.ID)
                    {
                        ViewState["SearchComponentButtonClicked"] = true;
                        GridItemEventArgs e1 = (GridItemEventArgs)Session["grdShadeRight_Row"];
                        //****
                        txt_grdShadeLeft_TextChanged(((e1.Item as GridEditableItem)[varGridSearchComponent[3]].Controls[0] as TextBox), e);
                    }
                }
            }
        }

        //<< job entr new formate coding part--------

        //<<<<<<<<<<<--------Left Grid-----------

        protected void grdTeethLeft_ItemCreated(object sender, GridItemEventArgs e)
        {
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    GridEditableItem item = (GridEditableItem)e.Item;
                    for (int i = 1; i <= 16; i++)
                    {
                        ((e.Item as GridEditableItem)[i.ToString()].Controls[0] as CheckBox).ID = i.ToString();
                        //((e.Item as GridEditableItem)[i.ToString()].Controls[0] as CheckBox).AutoPostBack = true;
                        //((e.Item as GridEditableItem)[i.ToString()].Controls[0] as CheckBox).CheckedChanged += new EventHandler(chk_grdTeethLeft_CheckChanged);

                        string ID = "";
                        string varGridName = "grdTeethLeft";
                        CheckBox chkbox = (CheckBox)(e.Item as GridEditableItem)[i.ToString()].Controls[0];
                        ID = chkbox.ClientID;
                        ID = ID.Substring(ID.Length - 2);
                        if (ID != "10" && ID != "20" && ID != "30" && ID != "40" && ID.IndexOf("0") != -1 && ID.IndexOf("_") != -1)
                        {
                            ID = ID.Substring(ID.Length - 1);
                        }
                        chkbox.Enabled = true;
                        chkbox.Attributes.Add("onclick", "oncheckedChaned('" + ID + "','" + varGridName + "');");
                    }
                }
            }
            catch (Exception ex)
            {

                ajxmngr.Alert(ex.Message);
            }
        }

        protected void grdTeethLeft_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdTeethLeft, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
        }

        protected void grdTeethLeft_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["SetReadOnlyColumn_grdTeethLeft"]) == true)
            {
                for (int i = 0; i < grdTeethLeft.Items.Count; i++)
                {
                    if (i < grdTeethLeft.Items.Count)
                    {
                        grdTeethLeft.Items[i].Edit = true;
                    }
                }
                grdTeethLeft.Rebind();
                ViewState["SetReadOnlyColumn_grdTeethLeft"] = false;
            }
        }

        protected void grdTeethRight_ItemCreated(object sender, GridItemEventArgs e)
        {
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    GridEditableItem item = (GridEditableItem)e.Item;
                    for (int i = 17; i <= 32; i++)
                    {
                        ((e.Item as GridEditableItem)[i.ToString()].Controls[0] as CheckBox).ID = i.ToString();
                        //((e.Item as GridEditableItem)[i.ToString()].Controls[0] as CheckBox).AutoPostBack = true;
                        //((e.Item as GridEditableItem)[i.ToString()].Controls[0] as CheckBox).CheckedChanged += new EventHandler(chk_grdTeethLeft_CheckChanged);

                        string ID = "";
                        string varGridName = "grdTeethRight";
                        CheckBox chkbox = (CheckBox)(e.Item as GridEditableItem)[i.ToString()].Controls[0];
                        ID = chkbox.ClientID;
                        ID = ID.Substring(ID.Length - 2);
                        if (ID != "10" && ID != "20" && ID != "30" && ID != "40" && ID.IndexOf("0") != -1 && ID.IndexOf("_") != -1)
                        {
                            ID = ID.Substring(ID.Length - 1);
                        }
                        chkbox.Enabled = true;
                        chkbox.Attributes.Add("onclick", "oncheckedChaned('" + ID + "','" + varGridName + "');");
                    }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }

        protected void grdTeethRight_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdTeethRight, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
        }

        protected void grdTeethRight_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["SetReadOnlyColumn_grdTeethRight"]) == true)
            {
                for (int i = 0; i < grdTeethRight.Items.Count; i++)
                {
                    if (i < grdTeethRight.Items.Count)
                    {
                        grdTeethRight.Items[i].Edit = true;
                    }
                }
                grdTeethRight.Rebind();
                ViewState["SetReadOnlyColumn_grdTeethRight"] = false;
            }
        }


        protected void grdShadeLeft_ItemCreated(object sender, GridItemEventArgs e)
        {
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    GridEditableItem item = (GridEditableItem)e.Item;
                    Session["grdShadeLeft_Row"] = e;

                    for (int i = 1; i <= 16; i++)
                    {
                        // if (e.Item.OwnerTableView.DataMember == "ShadeID")
                        // {

                        // For Testing Purpose *****
                        ((e.Item as GridEditableItem)[i.ToString()].Controls[0] as TextBox).ID = i.ToString();
                        ((e.Item as GridEditableItem)[i.ToString()].Controls[0] as TextBox).AutoPostBack = true;
                        //((e.Item as GridEditableItem)[i.ToString()].Controls[0] as TextBox).ReadOnly = true;
                        ((e.Item as GridEditableItem)[i.ToString()].Controls[0] as TextBox).TextChanged += new EventHandler(txt_grdShadeLeft_TextChanged);
                        BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MShade, ((e.Item as GridEditableItem)[i.ToString()].Controls[0] as TextBox), HttpUtility.UrlEncode(i.ToString().ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdShadeLeft.ID);
                        // }

                        //((e.Item as GridEditableItem)[i.ToString()].Controls[0] as TextBox).ID = i.ToString();
                        //((e.Item as GridEditableItem)[i.ToString()].Controls[0] as TextBox).AutoPostBack = true;
                        ////((e.Item as GridEditableItem)[i.ToString()].Controls[0] as TextBox).ReadOnly = true;
                        //((e.Item as GridEditableItem)[i.ToString()].Controls[0] as TextBox).TextChanged += new EventHandler(txt_grdTeethstructureLeft_TextChanged);
                        //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_PP_TTeethstructure, ((e.Item as GridEditableItem)[i.ToString()].Controls[0] as TextBox), HttpUtility.UrlEncode(i.ToString().ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdShadeLeft.ID);
                    }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }

        protected void grdShadeLeft_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdShadeLeft, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
        }

        protected void grdShadeLeft_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdShadeLeft.DataSource = (DataSet)Session["PP_TJobEntry_ShadeLeft"];
            }
        }

        protected void grdShadeLeft_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["SetReadOnlyColumn_grdShadeLeft"]) == true)
            {

                for (int i = 0; i < grdShadeLeft.Items.Count; i++)
                {
                    if (i < grdShadeLeft.Items.Count)
                    {
                        grdShadeLeft.Items[i].Edit = true;
                    }
                }
                grdShadeLeft.Rebind();
                ViewState["SetReadOnlyColumn_grdShadeLeft"] = false;
            }
        }

        protected void grdShadeRight_ItemCreated(object sender, GridItemEventArgs e)
        {
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    GridEditableItem item = (GridEditableItem)e.Item;
                    Session["grdShadeRight_Row"] = e;

                    for (int i = 17; i <= 32; i++)
                    {
                        ((e.Item as GridEditableItem)[i.ToString()].Controls[0] as TextBox).ID = i.ToString();
                        ((e.Item as GridEditableItem)[i.ToString()].Controls[0] as TextBox).AutoPostBack = true;
                        //((e.Item as GridEditableItem)[i.ToString()].Controls[0] as TextBox).ReadOnly = true;
                        ((e.Item as GridEditableItem)[i.ToString()].Controls[0] as TextBox).TextChanged += new EventHandler(txt_grdShadeLeft_TextChanged);
                        BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MShade, ((e.Item as GridEditableItem)[i.ToString()].Controls[0] as TextBox), HttpUtility.UrlEncode(i.ToString().ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdShadeRight.ID);

                    }

                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }

        protected void grdShadeRight_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdShadeRight, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
        }

        protected void grdShadeRight_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdShadeRight.DataSource = (DataSet)Session["PP_TJobEntry_grdShadeRight"];
            }
        }

        protected void grdShadeRight_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["SetReadOnlyColumn_grdShadeRight"]) == true)
            {
                for (int i = 0; i < grdShadeRight.Items.Count; i++)
                {
                    if (i < grdShadeRight.Items.Count)
                    {
                        grdShadeRight.Items[i].Edit = true;
                    }
                }
                grdShadeRight.Rebind();
                ViewState["SetReadOnlyColumn_grdShadeRight"] = false;
            }

        }

        //protected void chk_grdTeethLeft_CheckChanged(object sender, EventArgs e)
        //{
        //    varTeethstructure = (Session["JobPreferenceID"] as string[]);
        //    if (hdfShadeGuide.Value == "")
        //    {
        //        ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
        //        (sender as CheckBox).Checked = false;
        //        return;
        //    }
        //    else if (hdfCustomerID.Value == "")
        //    {
        //        ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
        //        (sender as CheckBox).Checked = false;
        //        return;

        //    }
        //    else if (hdfProductID.Value == "")
        //    {
        //        ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
        //        (sender as CheckBox).Checked = false;
        //        return;

        //    }
        //    else if (hdfJobDesign.Value == "")
        //    {
        //        ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
        //        (sender as CheckBox).Checked = false;
        //        return;

        //    }
        //    else
        //    {
        //        if ((sender as CheckBox).Checked == true)
        //        {
        //            if (Convert.ToInt32((sender as CheckBox).ID) <= 16)
        //            {
        //                if (grdShadeLeft.Items.Count > 0)
        //                {
        //                    (grdShadeLeft.Items[0][(sender as CheckBox).ID].Controls[0] as TextBox).ReadOnly = false;
        //                    (grdShadeLeft.Items[0][(sender as CheckBox).ID].Controls[0] as TextBox).Attributes.Add("ondblclick", "OpenFormForMultipleShade('" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry) + "','" + ViewState["JobEntryID"] + "','" + ViewState["ReferenceID"] + "','" + hdfShadeGuide.Value + "','" + (sender as CheckBox).ID + "','" + hdfProductID.Value + "','" + hdfJobDesign.Value + "', ' " + (ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString() + "')");
        //                }
        //                if (hdfPreferenceFeedBackID.Value != "" && hdfPreferenceFeedBackID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
        //                {
        //                    if (grdShadeLeft.Items.Count > 1)
        //                        (grdShadeLeft.Items[1][(sender as CheckBox).ID].Controls[0] as TextBox).Attributes.Add("ondblclick", "OpenFormForJobPreference('" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry) + "','" + ViewState["JobEntryID"] + "','" + ViewState["ReferenceID"] + "','" + (sender as CheckBox).ID + "','" + hdfProductID.Value + "','" + txtProductCode.Text + "','" + txtProduct.Text + "','" + hdfJobDesign.Value + "', '" + txtJobDesignCode.Text + "','" + txtJobDesign.Text + "','" + hdfCustomerID.Value + "',' " + (ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine]["Description"].ToString() + "')");
        //                }

        //                if (Convert.ToInt32(hdfJobDesign.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobDesign.Value) != BL_Common.Common.Const_BridgeID && (sender as CheckBox).Checked == true)
        //                {
        //                    varTeethstructure[Convert.ToInt32((sender as CheckBox).ID) - 1] = "1";
        //                    (grdShadeLeft.Items[1][(sender as CheckBox).ID].Controls[0] as TextBox).Text = "A";
        //                }

        //            }
        //            else
        //            {
        //                if (grdShadeRight.Items.Count > 0)
        //                {
        //                    (grdShadeRight.Items[0][(sender as CheckBox).ID].Controls[0] as TextBox).ReadOnly = false;
        //                    (grdShadeRight.Items[0][(sender as CheckBox).ID].Controls[0] as TextBox).Attributes.Add("ondblclick", "OpenFormForMultipleShade('" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry) + "','" + ViewState["JobEntryID"] + "','" + ViewState["ReferenceID"] + "','" + hdfShadeGuide.Value + "','" + (sender as CheckBox).ID + "','" + hdfProductID.Value + "','" + hdfJobDesign.Value + "', ' " + (ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString() + "')");
        //                }
        //                if (hdfPreferenceFeedBackID.Value != "" && hdfPreferenceFeedBackID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
        //                {
        //                    if (grdShadeRight.Items.Count > 1)
        //                        (grdShadeRight.Items[1][(sender as CheckBox).ID].Controls[0] as TextBox).Attributes.Add("ondblclick", "OpenFormForJobPreference('" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry) + "','" + ViewState["JobEntryID"] + "','" + ViewState["ReferenceID"] + "','" + (sender as CheckBox).ID + "','" + hdfProductID.Value + "','" + txtProductCode.Text + "','" + txtProduct.Text + "','" + hdfJobDesign.Value + "', '" + txtJobDesignCode.Text + "','" + txtJobDesign.Text + "','" + hdfCustomerID.Value + "',' " + (ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine]["Description"].ToString() + "')");
        //                }
        //                if (Convert.ToInt32(hdfJobDesign.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobDesign.Value) != BL_Common.Common.Const_BridgeID && (sender as CheckBox).Checked == true)
        //                {
        //                    varTeethstructure[Convert.ToInt32((sender as CheckBox).ID) - 1] = "1";
        //                    (grdShadeRight.Items[1][(sender as CheckBox).ID].Controls[0] as TextBox).Text = "A";
        //                }
        //                else
        //                {
        //                    varTeethstructure[Convert.ToInt32((sender as CheckBox).ID) - 1] = "";
        //                    (grdShadeRight.Items[1][(sender as CheckBox).ID].Controls[0] as TextBox).Text = "";
        //                }
        //            }

        //        }
        //        else
        //        {
        //            if (Convert.ToInt32((sender as CheckBox).ID) <= 16)
        //            {
        //                if (grdShadeLeft.Items.Count > 0)
        //                {
        //                    (grdShadeLeft.Items[0][(sender as CheckBox).ID].Controls[0] as TextBox).ReadOnly = true;
        //                    (grdShadeLeft.Items[0][(sender as CheckBox).ID].Controls[0] as TextBox).Text = "";
        //                    (grdShadeLeft.Items[0][(sender as CheckBox).ID].Controls[0] as TextBox).Attributes.Remove("ondblclick");
        //                    varTeethstructure[Convert.ToInt32((sender as CheckBox).ID) - 1] = "";
        //                    (grdShadeLeft.Items[1][(sender as CheckBox).ID].Controls[0] as TextBox).Text = "";
        //                }
        //                if (hdfPreferenceFeedBackID.Value != "" && hdfPreferenceFeedBackID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
        //                {
        //                    if (grdShadeLeft.Items.Count > 1)
        //                        (grdShadeLeft.Items[1][(sender as CheckBox).ID].Controls[0] as TextBox).Attributes.Remove("ondblclick");
        //                }
        //            }
        //            else
        //            {
        //                if (grdShadeRight.Items.Count > 0)
        //                {
        //                    (grdShadeRight.Items[0][(sender as CheckBox).ID].Controls[0] as TextBox).ReadOnly = true;
        //                    (grdShadeRight.Items[0][(sender as CheckBox).ID].Controls[0] as TextBox).Text = "";
        //                    (grdShadeRight.Items[0][(sender as CheckBox).ID].Controls[0] as TextBox).Attributes.Remove("ondblclick");
        //                    varTeethstructure[Convert.ToInt32((sender as CheckBox).ID) - 1] = "";
        //                    (grdShadeRight.Items[1][(sender as CheckBox).ID].Controls[0] as TextBox).Text = "";
        //                }
        //                if (hdfPreferenceFeedBackID.Value != "" && hdfPreferenceFeedBackID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
        //                {
        //                    if (grdShadeRight.Items.Count > 1)
        //                        (grdShadeRight.Items[1][(sender as CheckBox).ID].Controls[0] as TextBox).Attributes.Remove("ondblclick");
        //                }

        //            }
        //        }

        //        Session["JobPreferenceID"] = varTeethstructure;
        //    }
        //}

        private void AddShadesAttribute(bool varAddAttribute)
        {
            if (varAddAttribute == true)
            {
                for (int i = 1; i <= 32; i++)
                {
                    if (i <= 16)
                    {
                        if (grdShadeLeft.Items.Count > 0)
                            (grdShadeLeft.Items[0][i.ToString()].Controls[0] as TextBox).Attributes.Add("ondblclick", "OpenFormForMultipleShade('" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry) + "','" + ViewState["JobEntryID"] + "','" + ViewState["ReferenceID"] + "','" + hdfShadeGuide.Value + "','" + i.ToString() + "','" + hdfProductID.Value + "','" + hdfJobDesign.Value + "', ' " + (ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString() + "')");
                        if (hdfPreferenceFeedBackID.Value != "" && hdfPreferenceFeedBackID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                        {
                            if (grdShadeLeft.Items.Count > 1)
                                (grdShadeLeft.Items[1][i.ToString()].Controls[0] as TextBox).Attributes.Add("ondblclick", "OpenFormForJobPreference('" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry) + "','" + ViewState["JobEntryID"] + "','" + ViewState["ReferenceID"] + "','" + i.ToString() + "','" + hdfProductID.Value + "','" + txtProductCode.Text + "','" + txtProduct.Text + "','" + hdfJobDesign.Value + "', '" + txtJobDesignCode.Text + "','" + txtJobDesign.Text + "','" + hdfCustomerID.Value + "',' " + (ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine]["Description"].ToString() + "')");
                        }
                    }
                    else
                    {
                        if (grdShadeRight.Items.Count > 0)
                            (grdShadeRight.Items[0][i.ToString()].Controls[0] as TextBox).Attributes.Add("ondblclick", "OpenFormForMultipleShade('" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry) + "','" + ViewState["JobEntryID"] + "','" + ViewState["ReferenceID"] + "','" + hdfShadeGuide.Value + "','" + i.ToString() + "','" + hdfProductID.Value + "','" + hdfJobDesign.Value + "', ' " + (ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString() + "')");
                        if (hdfPreferenceFeedBackID.Value != "" && hdfPreferenceFeedBackID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                        {
                            if (grdShadeRight.Items.Count > 1)
                                (grdShadeRight.Items[1][i.ToString()].Controls[0] as TextBox).Attributes.Add("ondblclick", "OpenFormForJobPreference('" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry) + "','" + ViewState["JobEntryID"] + "','" + ViewState["ReferenceID"] + "','" + i.ToString() + "','" + hdfProductID.Value + "','" + txtProductCode.Text + "','" + txtProduct.Text + "','" + hdfJobDesign.Value + "', '" + txtJobDesignCode.Text + "','" + txtJobDesign.Text + "','" + hdfCustomerID.Value + "',' " + (ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine]["Description"].ToString() + "')");
                        }
                    }
                }
            }
            else
            {
                for (int i = 1; i <= 32; i++)
                {
                    if (i <= 16)
                    {
                        if (grdShadeLeft.Items.Count > 0)
                            (grdShadeLeft.Items[0][i.ToString()].Controls[0] as TextBox).Attributes.Remove("ondblclick");//, "OpenFormForMultipleShade('" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry) + "','" + ViewState["JobEntryID"] + "','" + ViewState["ReferenceID"] + "','" + hdfShadeGuide.Value + "','" + i.ToString() + "','" + hdfProductID.Value + "','" + hdfJobDesign.Value + "', ' " + (ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString() + "')");
                        if (grdShadeLeft.Items.Count > 1)
                            (grdShadeLeft.Items[1][i.ToString()].Controls[0] as TextBox).Attributes.Remove("ondblclick");//, "OpenFormForJobPreference('" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry) + "','" + ViewState["JobEntryID"] + "','" + ViewState["ReferenceID"] + "','" + i.ToString() + "','" + hdfProductID.Value + "','" + txtProductCode.Text + "','" + txtProduct.Text + "','" + hdfJobDesign.Value + "', '" + txtJobDesignCode.Text + "','" + txtJobDesign.Text + "','" + hdfCustomerID.Value + "',' " + (ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine]["Description"].ToString() + "')");
                    }
                    else
                    {
                        if (grdShadeRight.Items.Count > 0)
                            (grdShadeRight.Items[0][i.ToString()].Controls[0] as TextBox).Attributes.Remove("ondblclick");//, "OpenFormForMultipleShade('" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry) + "','" + ViewState["JobEntryID"] + "','" + ViewState["ReferenceID"] + "','" + hdfShadeGuide.Value + "','" + i.ToString() + "','" + hdfProductID.Value + "','" + hdfJobDesign.Value + "', ' " + (ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString() + "')");
                        if (grdShadeRight.Items.Count > 1)
                            (grdShadeRight.Items[1][i.ToString()].Controls[0] as TextBox).Attributes.Remove("ondblclick");//, "OpenFormForJobPreference('" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry) + "','" + ViewState["JobEntryID"] + "','" + ViewState["ReferenceID"] + "','" + i.ToString() + "','" + hdfProductID.Value + "','" + txtProductCode.Text + "','" + txtProduct.Text + "','" + hdfJobDesign.Value + "', '" + txtJobDesignCode.Text + "','" + txtJobDesign.Text + "','" + hdfCustomerID.Value + "',' " + (ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine]["Description"].ToString() + "')");
                    }
                }
            }
        }
        protected void txt_grdShadeLeft_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

            string shade = (sender as TextBox).Text.Trim();

            if (varSearchComponent_Grid[0] == "0")
            {
                if (hdfShadeGuide.Value != "")
                {

                    if (CheckForMultipleShadesForTeethSequence((sender as TextBox).ID) == true)
                    {
                        ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                        (sender as TextBox).Text = "";
                        return;
                    }
                    varShadePreference = (Session["ShadeIDs"] as string[]);

                    GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

                    DataRow My_DataRow;
                    if (varSearchComponent_Grid[2] == "grdShadeLeft" && Convert.ToInt32(varSearchComponent_Grid[3]) <= 16 && Convert.ToInt32((sender as TextBox).ID.ToString() == "" ? "0" : (sender as TextBox).ID.ToString()) <= 16)
                    {
                        Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MShade, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode((sender as TextBox).ID.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MShade, (byte)objLogin_Information.OrganizationLanguageID, (byte)objLogin_Information.LoginLanguageID, (grdShadeLeft.Items[Convert.ToInt32(varSearchComponent_Grid[0])][(sender as TextBox).ID].Controls[0] as TextBox).Text, "", Convert.ToInt32(hdfShadeGuide.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShadeGuide.Value), false);
                        varShadePreference[Convert.ToInt32((sender as TextBox).ID) - 1] = My_DataRow["ID"].ToString();
                        (grdShadeLeft.Items[Convert.ToInt32(varSearchComponent_Grid[0])][(sender as TextBox).ID].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                    }
                    else if (varSearchComponent_Grid[2] == "grdShadeRight" && Convert.ToInt32((sender as TextBox).ID.ToString() == "" ? "0" : (sender as TextBox).ID.ToString()) >= 16)
                    {
                        Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MShade, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode((sender as TextBox).ID.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MShade, (byte)objLogin_Information.OrganizationLanguageID, (byte)objLogin_Information.LoginLanguageID, (grdShadeRight.Items[Convert.ToInt32(varSearchComponent_Grid[0])][(sender as TextBox).ID].Controls[0] as TextBox).Text, "", Convert.ToInt32(hdfShadeGuide.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShadeGuide.Value), false);
                        varShadePreference[Convert.ToInt32((sender as TextBox).ID) - 1] = My_DataRow["ID"].ToString();
                        (grdShadeRight.Items[Convert.ToInt32(varSearchComponent_Grid[0])][(sender as TextBox).ID].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                    }
                    ViewState["SearchComponentButtonClicked"] = false;
                    Session["ShadeIDs"] = varShadePreference;
                    if ((varGridEditableItem[(sender as TextBox).ID].Controls[0] as TextBox).Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[(sender as TextBox).ID].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[(sender as TextBox).ID].Controls[0] as TextBox));
                    }
                }
            }
            else if (varSearchComponent_Grid[0] == "1")
            {
                varTeethstructure = (Session["JobPreferenceID"] as string[]);
                GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
                DataRow My_DataRow;
                if ((varGridEditableItem[(sender as TextBox).ID].Controls[0] as TextBox).Text == "")
                {
                    varTeethstructure[Convert.ToInt32((sender as TextBox).ID) - 1] = "";
                    (varGridEditableItem[(sender as TextBox).ID].Controls[0] as TextBox).Text = "";
                }
                else if (Convert.ToInt32(hdfJobDesign.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobDesign.Value) != BL_Common.Common.Const_BridgeID)
                {
                    varTeethstructure[Convert.ToInt32((sender as TextBox).ID) - 1] = "1";
                    (varGridEditableItem[(sender as TextBox).ID].Controls[0] as TextBox).Text = "A";
                }
                if (Convert.ToInt32(hdfJobDesign.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobDesign.Value) == BL_Common.Common.Const_BridgeID)
                {
                    if (varSearchComponent_Grid[2] == "grdShadeLeft" && Convert.ToInt32(varSearchComponent_Grid[3]) <= 16 && Convert.ToInt32((sender as TextBox).ID.ToString() == "" ? "0" : (sender as TextBox).ID.ToString()) <= 16)
                    {
                        Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_PP_TTeethstructure, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode((sender as TextBox).ID.ToString()), out My_DataRow, (grdShadeLeft.Items[Convert.ToInt32(varSearchComponent_Grid[0])][(sender as TextBox).ID].Controls[0] as TextBox).Text, "", txtJobDesignCode.Text, false);
                        varTeethstructure[Convert.ToInt32((sender as TextBox).ID) - 1] = My_DataRow["ID"].ToString();
                        (grdShadeLeft.Items[Convert.ToInt32(varSearchComponent_Grid[0])][(sender as TextBox).ID].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                    }
                    else if (varSearchComponent_Grid[2] == "grdShadeRight" && Convert.ToInt32((sender as TextBox).ID.ToString() == "" ? "0" : (sender as TextBox).ID.ToString()) >= 16)
                    {
                        Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_PP_TTeethstructure, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode((sender as TextBox).ID.ToString()), out My_DataRow, (grdShadeRight.Items[Convert.ToInt32(varSearchComponent_Grid[0])][(sender as TextBox).ID].Controls[0] as TextBox).Text, "", txtJobDesignCode.Text, false);
                        varTeethstructure[Convert.ToInt32((sender as TextBox).ID) - 1] = My_DataRow["ID"].ToString();
                        (grdShadeRight.Items[Convert.ToInt32(varSearchComponent_Grid[0])][(sender as TextBox).ID].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                    }

                    Session["JobPreferenceID"] = varTeethstructure;
                    ViewState["SearchComponentButtonClicked"] = false;
                }
                if ((varGridEditableItem[(sender as TextBox).ID].Controls[0] as TextBox).Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[(sender as TextBox).ID].Controls[0] as TextBox));
                    (varGridEditableItem[(sender as TextBox).ID].Controls[0] as TextBox).Text = "";
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[(sender as TextBox).ID].Controls[0] as TextBox));

                }
            }

            else if (varSearchComponent_Grid[0] == "0")
            {

                ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
            }


            //confusion code  //no idea..
            if (varSearchComponent_Grid[0] == "1" && (varSearchComponent_Grid[3] == "1" || varSearchComponent_Grid[3] == "17")
                && ((sender as TextBox).ID == "16" || (sender as TextBox).ID == "32" || (sender as TextBox).ID == "17"))
            {
                DataRow My_DataRow1;
                varShadePreference = (Session["ShadeIDs"] as string[]);
                if (varSearchComponent_Grid[2] == "grdShadeLeft" && Convert.ToInt32(varSearchComponent_Grid[3]) <= 16 && Convert.ToInt32((sender as TextBox).ID.ToString() == "" ? "0" : (sender as TextBox).ID.ToString()) <= 16)
                {
                    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MShade, shade.ToString(), true, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode((sender as TextBox).ID.ToString()), out My_DataRow1, BL_Common.Common.Enum_SoftwareSubComponent.PP_MShade, (byte)objLogin_Information.OrganizationLanguageID, (byte)objLogin_Information.LoginLanguageID, shade, "", Convert.ToInt32(hdfShadeGuide.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShadeGuide.Value), false);
                    varShadePreference[Convert.ToInt32((sender as TextBox).ID) - 1] = My_DataRow1["ID"].ToString();
                    (grdShadeLeft.Items[Convert.ToInt32(0)][(sender as TextBox).ID].Controls[0] as TextBox).Text = My_DataRow1["Code"].ToString();
                }
                else if (varSearchComponent_Grid[2] == "grdShadeRight" && Convert.ToInt32((sender as TextBox).ID.ToString() == "" ? "0" : (sender as TextBox).ID.ToString()) >= 16)
                {
                    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MShade, shade.ToString(), true, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode((sender as TextBox).ID.ToString()), out My_DataRow1, BL_Common.Common.Enum_SoftwareSubComponent.PP_MShade, (byte)objLogin_Information.OrganizationLanguageID, (byte)objLogin_Information.LoginLanguageID, shade, "", Convert.ToInt32(hdfShadeGuide.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShadeGuide.Value), false);
                    varShadePreference[Convert.ToInt32((sender as TextBox).ID) - 1] = My_DataRow1["ID"].ToString();
                    (grdShadeRight.Items[Convert.ToInt32(0)][(sender as TextBox).ID].Controls[0] as TextBox).Text = My_DataRow1["Code"].ToString();
                }
                Session["ShadeIDs"] = varShadePreference;
            }

        }

        private void CountNoOfSelectedTeethAndUpdateDetailDataSet()
        {

            bool varSelectedTooth = false;
            string varSelectedTeethSequenceID = "", varSelectedTeeth = ""; ;
            int varselectedTeethCount = 0;
            int varCounter = 1;
            List<int> selectedNumbers = new List<int>();
            try
            {
                for (int i = 1; i <= 16; i++)
                {
                    varSelectedTooth = (grdTeethLeft.Items[0][i.ToString()].Controls[0] as CheckBox).Checked;
                    if (varCounter == 9)
                    {
                        varCounter++;
                    }
                    if (varSelectedTooth == true)
                    {
                        varSelectedTeethSequenceID = varSelectedTeethSequenceID + "," + i;
                        selectedNumbers.Add(i);
                        varSelectedTeeth = varSelectedTeeth + "," + grdTeethLeft.Columns[varCounter].HeaderText;
                        varselectedTeethCount++;
                    }
                    varCounter++;
                }
                varCounter = 1;
                for (int i = 17; i <= 32; i++)
                {
                    varSelectedTooth = (grdTeethRight.Items[0][i.ToString()].Controls[0] as CheckBox).Checked;
                    if (varCounter == 9)
                    {
                        varCounter++;
                    }
                    if (varSelectedTooth == true)
                    {
                        varSelectedTeethSequenceID = varSelectedTeethSequenceID + "," + i;
                        selectedNumbers.Add(i);
                        varSelectedTeeth = varSelectedTeeth + "," + grdTeethRight.Columns[varCounter].HeaderText;
                        varselectedTeethCount++;
                    }
                    varCounter++;
                }
                if (varselectedTeethCount != 0)
                {
                    if (hdfJobDesign.Value == "4")
                    {
                        if (selectedNumbers.Count == 1)
                        {
                            ajxmngr.Alert("This is not a valid teeth selection for selected job design.");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobDesignCode);
                            return;

                        }
                        int ok = 0;
                        for (int i = 1; i < selectedNumbers.Count; i++)
                        {
                            //if (selectedNumbers.Count > i + 1)
                            //{
                            if (selectedNumbers[i] == selectedNumbers[i - 1] + 1 && ok > 0)
                            {
                                ok = 0;
                            }
                            if (selectedNumbers[i] != selectedNumbers[i - 1] + 1)
                            {
                                ok = ok + 1;
                            }
                            // }
                        }
                        if (ok > 0)
                        {
                            ajxmngr.Alert("This is not a valid teeth selection for selected job design.");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobDesignCode);
                            return;

                        }

                    }


                    Update_Detail_Dataset(varSelectedTeethSequenceID.Substring(1), varSelectedTeeth.Substring(1), varselectedTeethCount);
                    Update_OtherDetail_Dataset();

                    CreateNewDatasetForTeethDetail(Convert.ToInt32(hdfProductID.Value), Convert.ToInt32(hdfJobDesign.Value));
                    //if (CheckingCheckboxForTeethPreferences(Convert.ToInt32(hdfProductID.Value), Convert.ToInt32(hdfJobDesign.Value)) == "Done")
                    //{
                    //    ajxmngr.Alert("Please Provide Teeth Preferences for all Selected Teeth.");
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdShadeLeft);
                    //    return;
                    //}
                    ClearOtherDetails();


                    grdTeethNumberFreshInformation.Rebind();
                    ViewState["SetReadOnlyColumn_grdShadeLeft"] = true;
                    ViewState["SetReadOnlyColumn_grdTeethLeft"] = true;
                    ViewState["SetReadOnlyColumn_grdTeethRight"] = true;
                    ViewState["SetReadOnlyColumn_grdShadeRight"] = true;
                    ViewState["ProductID"] = 0;
                    txtProductCode.Text = "";
                    txtProduct.Text = "";
                    hdfProductID.Value = "";
                    txtJobDesignCode.Text = "";
                    txtJobDesign.Text = "";
                    txtCouponCode.Text = "";
                    chkIsProductChange.Checked = false;
                    hdfJobDesign.Value = "";
                    lnkbtnProcess.Visible = false;
                    grdFreshStageInfo.DataSource = (ViewState["PP_TJobEntryProductStageDetail_DataSet"] as DataSet).Tables[0].Select("ProductID = " + ViewState["ProductID"] + " and JobDesignID= " + ViewState["JobDesignID"]);
                    grdFreshStageInfo.DataBind();
                    txtTeethNumber_Input.Text = "";

                    //  return;
                    //}
                    //else
                    //{
                    //    ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven]["Description"].ToString()); 

                    //}
                }
                else
                {
                    ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString());
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
            finally
            {

            }
        }

        #region Search_Detail_Information_New //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_New()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            try
            {

                SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.JobEntry_Create_EmptyDataset();
                Session["PP_TJobEntry_ShadeLeft"] = SQL_MyDataSet_Detail_Information;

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

        #region Set_Grid_Value_From_New//Grid New Code

        private void Set_Grid_Value_ShadeAndTeeth()
        {
            try
            {
                if (Search_Detail_Information_New() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdShadeLeft.DataSource = (DataSet)Session["PP_TJobEntry_ShadeLeft"];
                    grdShadeLeft.VirtualItemCount = (Session["PP_TJobEntry_ShadeLeft"] as DataSet).Tables[0].Rows.Count;
                    grdShadeLeft.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_JobPreferenceDetail_Information(int varModuleReferenceID, int varModuleID, int varProductID, int varJobDesignID, int varCustomerID)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (Session[BL_Common.Common.Const_JobEntry_ToothPreference_Session] == null)
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TJobEntry_Search_ToothPreferenceDetail(
                        BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry,
                        objLogin_Information.OrganizationLanguageID,
                        objLogin_Information.LoginLanguageID,
                        varModuleReferenceID,
                        varModuleID,
                        varProductID,
                        varJobDesignID,
                        varCustomerID
                        );
                    Session[BL_Common.Common.Const_JobEntry_ToothPreference_Session] = SQL_MyDataSet_Detail_Information;
                }
                else
                {
                    if (CheckForExistingProductDesign(0, varProductID, varJobDesignID) == false)
                    {
                        objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                        SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TJobEntry_Search_ToothPreferenceDetail(
                            BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry,
                            objLogin_Information.OrganizationLanguageID,
                            objLogin_Information.LoginLanguageID,
                            varModuleReferenceID,
                            varModuleID,
                            varProductID,
                            varJobDesignID,
                            varCustomerID
                            );
                        (Session[BL_Common.Common.Const_JobEntry_ToothPreference_Session] as DataSet).Tables[0].Merge(SQL_MyDataSet_Detail_Information.Tables[0]);
                    }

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

            objWS_ProductionPlanning.Dispose();
            return returnVal;
        }

        #endregion

        private bool CheckForExistingProductDesign(int varToothNumberSequenceID, int varProductID, int varJobDesignID)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            if (Session[BL_Common.Common.Const_JobEntry_ToothPreference_Session] == null)
            {
                return false;
            }
            else
            {
                SQL_MyDataSet_Detail_Information = (Session[BL_Common.Common.Const_JobEntry_ToothPreference_Session] as DataSet);
                DataRow[] dr = SQL_MyDataSet_Detail_Information.Tables[0].Select("ProductID = " + varProductID + " and JobDesignID =" + varJobDesignID);

                if (dr.Length > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }

            }
        }

        //>>> ends here

        protected void grdFreshStageInfo_ItemCommand(object source, GridCommandEventArgs e)
        {
            //$$$ If New row or exiting row information confirmed by user
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
            }
        }

        protected void txtTeethNumber_Input_TextChanged(object sender, EventArgs e)
        {
            varTeethstructure = (Session["JobPreferenceID"] as string[]);
            if (txtTeethNumber_Input.Text.Trim() == "" || txtTeethNumber_Input.Text == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                for (int i = 1; i <= 16; i++)
                {
                    (grdTeethLeft.Items[0][i.ToString()].Controls[0] as CheckBox).Checked = false;
                    varTeethstructure[Convert.ToInt32((grdTeethLeft.Items[0][i.ToString()].Controls[0] as CheckBox).ID) - 1] = "";
                    (grdShadeLeft.Items[1][(grdTeethLeft.Items[0][i.ToString()].Controls[0] as CheckBox).ID].Controls[0] as TextBox).Text = "";

                }
                for (int i = 17; i <= 32; i++)
                {
                    (grdTeethRight.Items[0][i.ToString()].Controls[0] as CheckBox).Checked = false;
                    varTeethstructure[Convert.ToInt32((grdTeethRight.Items[0][i.ToString()].Controls[0] as CheckBox).ID) - 1] = "";
                    (grdShadeRight.Items[1][(grdTeethRight.Items[0][i.ToString()].Controls[0] as CheckBox).ID].Controls[0] as TextBox).Text = "";

                }
            }
            else
            {
                if (hdfCustomerID.Value != "")
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    DataSet Sql_MyDataSet = new DataSet();
                    Sql_MyDataSet = objWS_ProductionPlanning.PP_TJobEntry_Module_TeethNumberingSystem(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer), Convert.ToInt32(hdfCustomerID.Value));

                    string[] varTeethNumber_Input = txtTeethNumber_Input.Text.Trim().Split(new Char[] { ',' });
                    string[] varTeethNumberRange;
                    #region //left teeth
                    for (int a = 0; a < grdTeethLeft.Columns.Count; a++)
                    {
                        for (int i = 0; i < varTeethNumber_Input.Length; i++)
                        {
                            if (varTeethNumber_Input[i].Contains("-") == true)
                            {
                                varTeethNumberRange = varTeethNumber_Input[i].Trim().Split(new Char[] { '-' });
                                if (varTeethNumberRange.Length != 2)
                                {
                                    ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyThree]["Description"].ToString());
                                    return;
                                }
                                else
                                {
                                    try
                                    {
                                        if (Convert.ToInt32(varTeethNumberRange[0]) > Convert.ToInt32(varTeethNumberRange[1]))
                                        {
                                            for (int k = Convert.ToInt32(varTeethNumberRange[1]); k <= Convert.ToInt32(varTeethNumberRange[0]); k++)
                                            {
                                                if (grdTeethLeft.Columns[a].HeaderText == k.ToString())
                                                {
                                                    if (a > 9)
                                                    {
                                                        if ((grdTeethLeft.Items[0][(a - 1).ToString()].Controls[0] as CheckBox).Enabled == true)
                                                        {
                                                            (grdTeethLeft.Items[0][(a - 1).ToString()].Controls[0] as CheckBox).Checked = true;
                                                        }
                                                        if ((grdTeethLeft.Items[0][(a - 1).ToString()].Controls[0] as CheckBox).Checked == true)
                                                        {
                                                            varTeethstructure[Convert.ToInt32((grdTeethLeft.Items[0][a.ToString()].Controls[0] as CheckBox).ID) - 1] = "1";
                                                            (grdShadeLeft.Items[1][(grdTeethLeft.Items[0][(a - 1).ToString()].Controls[0] as CheckBox).ID].Controls[0] as TextBox).Text = "A";
                                                        }
                                                    }
                                                    else
                                                    {
                                                        if ((grdTeethLeft.Items[0][a.ToString()].Controls[0] as CheckBox).Enabled == true)
                                                        {
                                                            (grdTeethLeft.Items[0][a.ToString()].Controls[0] as CheckBox).Checked = true;
                                                        }
                                                        if ((grdTeethLeft.Items[0][a.ToString()].Controls[0] as CheckBox).Checked == true)
                                                        {
                                                            varTeethstructure[Convert.ToInt32((grdTeethLeft.Items[0][a.ToString()].Controls[0] as CheckBox).ID) - 1] = "1";
                                                            (grdShadeLeft.Items[1][(grdTeethLeft.Items[0][a.ToString()].Controls[0] as CheckBox).ID].Controls[0] as TextBox).Text = "A";
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                        else
                                        {
                                            for (int k = Convert.ToInt32(varTeethNumberRange[0]); k <= Convert.ToInt32(varTeethNumberRange[1]); k++)
                                            {
                                                if (grdTeethLeft.Columns[a].HeaderText == k.ToString())
                                                {
                                                    if (a > 9)
                                                    {
                                                        if ((grdTeethLeft.Items[0][(a - 1).ToString()].Controls[0] as CheckBox).Enabled == true)
                                                        {
                                                            (grdTeethLeft.Items[0][(a - 1).ToString()].Controls[0] as CheckBox).Checked = true;
                                                        }
                                                        if ((grdTeethLeft.Items[0][(a - 1).ToString()].Controls[0] as CheckBox).Checked == true)
                                                        {
                                                            varTeethstructure[Convert.ToInt32((grdTeethLeft.Items[0][(a - 1).ToString()].Controls[0] as CheckBox).ID) - 1] = "1";
                                                            (grdShadeLeft.Items[1][(grdTeethLeft.Items[0][(a - 1).ToString()].Controls[0] as CheckBox).ID].Controls[0] as TextBox).Text = "A";
                                                        }
                                                    }
                                                    else
                                                    {
                                                        if ((grdTeethLeft.Items[0][a.ToString()].Controls[0] as CheckBox).Enabled == true)
                                                        {
                                                            (grdTeethLeft.Items[0][a.ToString()].Controls[0] as CheckBox).Checked = true;
                                                        }
                                                        if ((grdTeethLeft.Items[0][a.ToString()].Controls[0] as CheckBox).Checked == true)
                                                        {
                                                            varTeethstructure[Convert.ToInt32((grdTeethLeft.Items[0][a.ToString()].Controls[0] as CheckBox).ID) - 1] = "1";
                                                            (grdShadeLeft.Items[1][(grdTeethLeft.Items[0][a.ToString()].Controls[0] as CheckBox).ID].Controls[0] as TextBox).Text = "A";
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        ajxmngr.Alert(ex.Message);
                                        return;
                                    }
                                }
                            }
                            else
                            {
                                try
                                {
                                    if (grdTeethLeft.Columns[a].HeaderText == varTeethNumber_Input[i].ToString())
                                    {
                                        if (a > 9)
                                        {
                                            if ((grdTeethLeft.Items[0][(a - 1).ToString()].Controls[0] as CheckBox).Enabled == true)
                                            {
                                                (grdTeethLeft.Items[0][(a - 1).ToString()].Controls[0] as CheckBox).Checked = true;
                                            }
                                            if ((grdTeethLeft.Items[0][(a - 1).ToString()].Controls[0] as CheckBox).Enabled == true)
                                            {
                                                varTeethstructure[Convert.ToInt32((grdTeethLeft.Items[0][(a - 1).ToString()].Controls[0] as CheckBox).ID) - 1] = "1";
                                                (grdShadeLeft.Items[1][(grdTeethLeft.Items[0][(a - 1).ToString()].Controls[0] as CheckBox).ID].Controls[0] as TextBox).Text = "A";
                                            }
                                        }
                                        else
                                        {
                                            if ((grdTeethLeft.Items[0][a.ToString()].Controls[0] as CheckBox).Enabled == true)
                                            {
                                                (grdTeethLeft.Items[0][a.ToString()].Controls[0] as CheckBox).Checked = true;
                                            }

                                            if ((grdTeethLeft.Items[0][a.ToString()].Controls[0] as CheckBox).Enabled == true)
                                            {
                                                varTeethstructure[Convert.ToInt32((grdTeethLeft.Items[0][a.ToString()].Controls[0] as CheckBox).ID) - 1] = "1";
                                                (grdShadeLeft.Items[1][(grdTeethLeft.Items[0][a.ToString()].Controls[0] as CheckBox).ID].Controls[0] as TextBox).Text = "A";
                                            }
                                        }

                                    }
                                }
                                catch (Exception ex)
                                {
                                    ajxmngr.Alert(ex.Message);
                                    return;
                                }
                            }
                        }
                    }
                    #endregion
                    #region //right teeth
                    for (int a = 0; a < grdTeethRight.Columns.Count; a++)
                    {
                        for (int i = 0; i < varTeethNumber_Input.Length; i++)
                        {
                            if (varTeethNumber_Input[i].Contains("-") == true)
                            {
                                varTeethNumberRange = varTeethNumber_Input[i].Trim().Split(new Char[] { '-' });
                                if (varTeethNumberRange.Length != 2)
                                {
                                    ajxmngr.Alert(((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyThree]["Description"].ToString()));
                                    return;
                                }
                                else
                                {
                                    try
                                    {
                                        if (Convert.ToInt32(varTeethNumberRange[0]) > Convert.ToInt32(varTeethNumberRange[1]))
                                        {
                                            for (int k = Convert.ToInt32(varTeethNumberRange[1]); k <= Convert.ToInt32(varTeethNumberRange[0]); k++)
                                            {
                                                if (grdTeethRight.Columns[a].HeaderText == k.ToString())
                                                {
                                                    if (a > 9)
                                                    {
                                                        if ((grdTeethRight.Items[0][(a + 15).ToString()].Controls[0] as CheckBox).Enabled == true)
                                                        {
                                                            (grdTeethRight.Items[0][(a + 15).ToString()].Controls[0] as CheckBox).Checked = true;
                                                        }

                                                        if ((grdTeethRight.Items[0][(a + 15).ToString()].Controls[0] as CheckBox).Enabled == true)
                                                        {
                                                            varTeethstructure[Convert.ToInt32((grdTeethRight.Items[0][(a + 15).ToString()].Controls[0] as CheckBox).ID) - 1] = "1";
                                                            (grdShadeRight.Items[1][(grdTeethRight.Items[0][(a + 15).ToString()].Controls[0] as CheckBox).ID].Controls[0] as TextBox).Text = "A";
                                                        }
                                                    }
                                                    else
                                                    {
                                                        if ((grdTeethRight.Items[0][(a + 16).ToString()].Controls[0] as CheckBox).Enabled == true)
                                                        {
                                                            (grdTeethRight.Items[0][(a + 16).ToString()].Controls[0] as CheckBox).Checked = true;
                                                        }


                                                    }
                                                }
                                            }
                                        }
                                        else
                                        {
                                            for (int k = Convert.ToInt32(varTeethNumberRange[0]); k <= Convert.ToInt32(varTeethNumberRange[1]); k++)
                                            {
                                                if (grdTeethRight.Columns[a].HeaderText == k.ToString())
                                                {
                                                    if (a > 9)
                                                    {
                                                        if ((grdTeethRight.Items[0][(a + 15).ToString()].Controls[0] as CheckBox).Enabled == true)
                                                        {
                                                            (grdTeethRight.Items[0][(a + 15).ToString()].Controls[0] as CheckBox).Checked = true;
                                                        }

                                                        if ((grdTeethRight.Items[0][(a + 15).ToString()].Controls[0] as CheckBox).Enabled == true)
                                                        {
                                                            varTeethstructure[Convert.ToInt32((grdTeethRight.Items[0][(a + 15).ToString()].Controls[0] as CheckBox).ID) - 1] = "1";
                                                            (grdShadeRight.Items[1][(grdTeethRight.Items[0][(a + 15).ToString()].Controls[0] as CheckBox).ID].Controls[0] as TextBox).Text = "A";
                                                        }
                                                    }
                                                    else
                                                    {
                                                        if ((grdTeethRight.Items[0][(a + 16).ToString()].Controls[0] as CheckBox).Enabled == true)
                                                        {
                                                            (grdTeethRight.Items[0][(a + 16).ToString()].Controls[0] as CheckBox).Checked = true;
                                                        }
                                                        if ((grdTeethRight.Items[0][(a + 16).ToString()].Controls[0] as CheckBox).Enabled == true)
                                                        {
                                                            varTeethstructure[Convert.ToInt32((grdTeethRight.Items[0][(a + 16).ToString()].Controls[0] as CheckBox).ID) - 1] = "1";
                                                            (grdShadeRight.Items[1][(grdTeethRight.Items[0][(a + 16).ToString()].Controls[0] as CheckBox).ID].Controls[0] as TextBox).Text = "A";
                                                        }
                                                    }

                                                }
                                            }
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        ajxmngr.Alert(ex.Message);
                                        return;
                                    }
                                }
                            }
                            else
                            {
                                try
                                {
                                    if (grdTeethRight.Columns[a].HeaderText == varTeethNumber_Input[i].ToString())
                                    {
                                        if (a > 9)
                                        {
                                            if ((grdTeethRight.Items[0][(a + 15).ToString()].Controls[0] as CheckBox).Enabled == true)
                                            {
                                                (grdTeethRight.Items[0][(a + 15).ToString()].Controls[0] as CheckBox).Checked = true;
                                            }

                                            if ((grdTeethRight.Items[0][(a + 15).ToString()].Controls[0] as CheckBox).Enabled == true)
                                            {
                                                varTeethstructure[Convert.ToInt32((grdTeethRight.Items[0][(a + 15).ToString()].Controls[0] as CheckBox).ID) - 1] = "1";
                                                (grdShadeRight.Items[1][(grdTeethRight.Items[0][(a + 15).ToString()].Controls[0] as CheckBox).ID].Controls[0] as TextBox).Text = "A";
                                            }
                                        }
                                        else
                                        {
                                            if ((grdTeethRight.Items[0][(a + 16).ToString()].Controls[0] as CheckBox).Enabled == true)
                                            {
                                                (grdTeethRight.Items[0][(a + 16).ToString()].Controls[0] as CheckBox).Checked = true;
                                            }

                                            if ((grdTeethRight.Items[0][(a + 16).ToString()].Controls[0] as CheckBox).Enabled == true)
                                            {
                                                varTeethstructure[Convert.ToInt32((grdTeethRight.Items[0][(a + 16).ToString()].Controls[0] as CheckBox).ID) - 1] = "1";
                                                (grdShadeRight.Items[1][(grdTeethRight.Items[0][(a + 16).ToString()].Controls[0] as CheckBox).ID].Controls[0] as TextBox).Text = "A";
                                            }
                                        }


                                    }
                                }
                                catch (Exception ex)
                                {
                                    ajxmngr.Alert(ex.Message);
                                    return;
                                }
                            }
                        }
                    }

                    objWS_ProductionPlanning.Dispose();
                    #endregion
                }

                Session["JobPreferenceID"] = varTeethstructure;

            }
        }


        private void SetMultipleShadeIndication(int varProductID, int varDesignID)
        {
            for (int i = 1; i <= 16; i++)
            {
                if (grdShadeLeft.Items.Count > 0)
                    (grdShadeLeft.Items[0][i.ToString()].Controls[0] as TextBox).ControlStyle.BackColor = System.Drawing.Color.White;
            }
            for (int i = 17; i <= 32; i++)
            {
                if (grdShadeRight.Items.Count > 0)
                    (grdShadeRight.Items[0][i.ToString()].Controls[0] as TextBox).ControlStyle.BackColor = System.Drawing.Color.White;
            }
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (ViewState["PP_TJobEntry_TeethDetail_DataSet"] as DataSet);
            DataRow[] dr;
            dr = SQL_MyDataSet_Detail_Information.Tables[0].Select("ProductID = " + varProductID + " and JobDesignID= " + varDesignID);
            if (dr.Length > 0)
            {
                for (int i = 0; i < dr.Length; i++)
                {
                    if (Convert.ToBoolean(dr[i][pconst_HasMultipalShade]) == true)
                    {
                        if (Convert.ToInt32(dr[i][pconst_ToothNumberSequenceID]) <= 16)
                        {
                            if (grdShadeLeft.Items.Count > 0)
                                (grdShadeLeft.Items[0][dr[i][pconst_ToothNumberSequenceID].ToString()].Controls[0] as TextBox).ControlStyle.BackColor = System.Drawing.ColorTranslator.FromHtml(BL_Common.Common.Const_MultiShadeIndication);

                        }
                        else
                        {
                            if (grdShadeRight.Items.Count > 0)
                                (grdShadeRight.Items[0][dr[i][pconst_ToothNumberSequenceID].ToString()].Controls[0] as TextBox).ControlStyle.BackColor = System.Drawing.ColorTranslator.FromHtml(BL_Common.Common.Const_MultiShadeIndication); ;
                        }
                    }
                }
            }
        }

        private void SetMultipleToothPreferenceDetailIndication(int varProductID, int varDesignID)
        {
            for (int i = 1; i <= 16; i++)
            {
                if (grdShadeLeft.Items.Count > 0)
                    (grdShadeLeft.Items[1][i.ToString()].Controls[0] as TextBox).ControlStyle.BackColor = System.Drawing.Color.White;
            }
            for (int i = 17; i <= 32; i++)
            {
                if (grdShadeRight.Items.Count > 0)
                    (grdShadeRight.Items[1][i.ToString()].Controls[0] as TextBox).ControlStyle.BackColor = System.Drawing.Color.White;
            }
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (ViewState["PP_TJobEntry_TeethDetail_DataSet"] as DataSet);
            //DataSet SQL_MyDataSet_ProductDetail_Information = new DataSet();
            //SQL_MyDataSet_ProductDetail_Information = (ViewState["PP_TJobEntryProductDetail_DataSet"] as DataSet).Copy();

            DataRow[] dr;
            dr = SQL_MyDataSet_Detail_Information.Tables[0].Select("ProductID = " + varProductID + " and JobDesignID= " + varDesignID);
            if (dr.Length > 0)
            {
                for (int i = 0; i < dr.Length; i++)
                {
                    if (Convert.ToBoolean(dr[i][pconst_HasMultipalShade]) == true)
                    {
                        if (Convert.ToInt32(dr[i][pconst_ToothNumberSequenceID]) <= 16)
                        {
                            if (grdShadeLeft.Items.Count > 0)
                                (grdShadeLeft.Items[1][dr[i][pconst_ToothNumberSequenceID].ToString()].Controls[0] as TextBox).ControlStyle.BackColor = System.Drawing.ColorTranslator.FromHtml(BL_Common.Common.Const_MultiShadeIndication);

                        }
                        else
                        {
                            if (grdShadeRight.Items.Count > 0)
                                (grdShadeRight.Items[1][dr[i][pconst_ToothNumberSequenceID].ToString()].Controls[0] as TextBox).ControlStyle.BackColor = System.Drawing.ColorTranslator.FromHtml(BL_Common.Common.Const_MultiShadeIndication); ;
                        }
                    }
                }




            }
        }
        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            if (chkFullAndFinal.Checked == false)
            {
                if (hdfCustomerID.Value == "")
                {
                    ajxmngr.Alert("Please Provide Customer");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                    return;
                }
                else if (hdfProductID.Value == "")
                {
                    ajxmngr.Alert("Please Provide Product");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductCode);
                    return;
                }
                else if (hdfJobDesign.Value == "")
                {
                    ajxmngr.Alert("Please Provide Job Design");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobDesignCode);
                    return;
                }

                Set_Grid_Value_From_DataSet_StageInformation(0, 0, Convert.ToInt32(hdfProductID.Value), Convert.ToInt32(hdfDefultProcessPlanID.Value), Convert.ToInt32(hdfJobDesign.Value), false, false);

                if (hdfPreferenceFeedBackID.Value != "" && hdfPreferenceFeedBackID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType && hdfCustomerID.Value != "")
                {
                    Search_JobPreferenceDetail_Information(
                   Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"].ToString()),
                    Convert.ToInt32(ViewState["JobEntryID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["JobEntryID"].ToString()),
                    Convert.ToInt32(hdfProductID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProductID.Value),
                    Convert.ToInt32(hdfJobDesign.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobDesign.Value),
                    Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value));
                }
            }
            else
            {
                ajxmngr.Alert("Not Allowed for Full and final");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
            }
        }

        protected void chkSelect_CheckedChanged(object sender, EventArgs e)
        {
            GridEditableItem editedItem = (sender as CheckBox).NamingContainer as GridEditableItem;
            if ((sender as CheckBox).Checked == true)
            {
                (grdFreshStageInfo.Items[editedItem.ItemIndex]["DueDate"].Controls[0] as RadDatePicker).Enabled = true;
                (grdFreshStageInfo.Items[editedItem.ItemIndex]["DueTime"].Controls[0] as RadComboBox).Enabled = true;

                for (int i = 0; i < grdFreshStageInfo.Items.Count; i++)
                {
                    if (editedItem.ItemIndex != i && (grdFreshStageInfo.Items[i].FindControl("chkSelect") as CheckBox).Enabled == true)
                    {
                        (grdFreshStageInfo.Items[i]["DueDate"].Controls[0] as RadDatePicker).SelectedDate = null;
                        (grdFreshStageInfo.Items[i]["DueDate"].Controls[0] as RadDatePicker).Enabled = false;
                        (grdFreshStageInfo.Items[i]["DueTime"].Controls[0] as RadComboBox).Enabled = false;
                        (grdFreshStageInfo.Items[i].FindControl("chkSelect") as CheckBox).Checked = false;
                    }
                }
            }
            else
            {
                (grdFreshStageInfo.Items[editedItem.ItemIndex]["DueDate"].Controls[0] as RadDatePicker).SelectedDate = null;
                (grdFreshStageInfo.Items[editedItem.ItemIndex]["DueDate"].Controls[0] as RadDatePicker).Enabled = false;
                (grdFreshStageInfo.Items[editedItem.ItemIndex]["DueTime"].Controls[0] as RadComboBox).Enabled = false;
            }
            ViewState["Rebind"] = "1";

        }

        protected void rbOther_CheckChanged(object sender, EventArgs e)
        {
            if (rbOther.Checked)
            {
                txtOther_1.Visible = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOther_1);
            }
            else
            {
                txtOther_1.Text = "";
                txtOther_1.Visible = false;
            }

        }
        protected void chkOthers_CheckChanged(object sender, EventArgs e)
        {
            if (chkOthers.Checked)
            {
                //  txtOther_2.Enabled = true;
                txtOther_2.Visible = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOther_2);
            }
            else
            {
                txtOther_2.Text = "";
                //   txtOther_2.Enabled = false;
                txtOther_2.Visible = false;
            }
        }

        protected void chkOtherOC_CheckChanged(object sender, EventArgs e)
        {
            if (chkOtherOC.Checked)
            {
                txtOtherOC.Visible = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOtherOC);
            }
            else
            {
                txtOtherOC.Text = "";
                txtOtherOC.Visible = false;
            }

        }

        private void ClearOtherDetails()
        {
            foreach (Control ctrl in ((pgvInvoiceInformation.Controls[1] as Panel).Controls))
            {
                if (ctrl is CheckBox)
                {
                    (ctrl as CheckBox).Checked = false;
                }
            }
            txtOther_1.Text = "";
            txtOther_2.Text = "";
            txtOtherOC.Text = "";
            txtOtherInstructions.Text = "";
            txtOther_1.Visible = false;
            txtOther_2.Visible = false;
            txtOtherOC.Visible = false;
            cpTT.Visible = false;
            txtSmallScrew.Visible = false;
            txtAbutment.Visible = false;
            txtGingivalMask.Visible = false;
            txtAnalog.Visible = false;
            txtImpPostScrew.Visible = false;
            txtBallTop.Visible = false;
            txtJig.Visible = false;
            txtFullArch.Visible = false;
            txtHalfArch.Visible = false;
            txtFullArch.Text = "";
            txtHalfArch.Text = "";
            txtTTFullArch.Visible = false;
            txtTTHalfArch.Visible = false;
            txtTTFullArch.Text = "";
            txtTTHalfArch.Text = "";
            txtArticulator.Visible = false;
            txtArticulator.Text = "";
            //cmbAttention.SelectedValue = "";
        }

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            if (Convert.ToString(ViewState["ThirdPartyLab"]) == "0")
            {
                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();


                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                ReportDocument myReportDocument = new ReportDocument();


                myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_JobEntry.rpt"));

                if (objWS_ProductionPlanning.Print_Other_Information(this, myReportDocument,
               txtTransactionnumber.Text.Trim()) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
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
            if (txtTransactionnumber.Text.Trim() == "")
            {
                ajxmngr.Alert("Please Search job entry Before Print..");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionnumber);
                return;
            }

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
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

            if (txtTransactionnumber.Text.Trim() == "")
            {
                ajxmngr.Alert("Please Search job entry Before Print..");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionnumber);
                return;
            }

            if (Convert.ToString(ViewState["ThirdPartyLab"]) == "0")
            {
                Page page = HttpContext.Current.CurrentHandler as Page;
                string varSource = pconst_JobEntry_Source;
                int varStepID = 0;
                //ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_JobCardPrint( '" + ViewState["JobEntryID"] + "','" + ViewState["ReferenceID"] + "','" + txtTransactionnumber.Text + "')", true);
                ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_JobCardPrint( '" + ViewState["JobEntryID"] + "','" + ViewState["ReferenceID"] + "','" + txtTransactionnumber.Text + "','" + varSource + "','" + varStepID + "')", true);

                {
                    if (hdfPreRxNo.Value != "" && Convert.ToBoolean(hdfIsCaseReceived.Value == "" ? "false" : hdfIsCaseReceived.Value) == false)
                    {
                        DateTime varExpectedDeliveryDate = Convert.ToDateTime(dtpExpectedDeliveryDate.SelectedDate == null ? objLogin_Information.ServerDate : dtpExpectedDeliveryDate.SelectedDate);
                        var TimePart = cmbTimePart.SelectedValue;
                        var date = varExpectedDeliveryDate.AddHours(Convert.ToInt32(TimePart) + 12); // x,y,z are year.month and date respectivel        
                        var combo = date;
                        dtpExpectedDeliveryDate1.SelectedDate = combo;
                        // as per sujit- SMS will be sent from job verify page, so below line commented...on  09th june 2021

                        //objWS_ProductionPlanning.Send_SMS_For_PreRX(
                        //    Convert.ToInt32(hdfCustomerID.Value), Convert.ToInt32(hdfBranchID.Value), Convert.ToInt32(hdfDoctorID.Value),
                        //    hdfPreRxNo.Value, "Job Entry", (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, Convert.ToDateTime(dtpExpectedDeliveryDate1.SelectedDate),
                        //    txtTransactionnumber.Text, txtPatient.Text, txtOrganizationUnit.Text, Convert.ToDateTime(dtpTransactiondate.SelectedDate),
                        //    objLogin_Information.LoginUser,
                        //    Convert.ToInt32((Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["JobEntryID"].ToString()),
                        //    Convert.ToInt32((Session["PP_TJobEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobEntry].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString())
                        //    );
                        string varQueryNo;
                        int varReturn = objWS_ProductionPlanning.Insert_PP_TJobEntry_RejectAndQuery(txtTransactionnumber.Text, "", hdfPreRxNo.Value, 2, objLogin_Information.LoginUserID, out varQueryNo, "");
                        hdfIsCaseReceived.Value = "1";
                    }
                }
            }
            else
            {
                Print_Third_Party_Lab_Report();
            }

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

        protected void chkJig_CheckedChanged(object sender, EventArgs e)
        {
            if (chkJig.Checked)
            {
                txtJig.Visible = true;
            }
            else
            {
                txtJig.Visible = false;
                txtJig.Text = "";
            }
        }

        protected void chkBallTop_CheckedChanged(object sender, EventArgs e)
        {
            if (chkBallTop.Checked)
            {
                txtBallTop.Visible = true;
            }
            else
            {
                txtBallTop.Visible = false;
                txtBallTop.Text = "";
            }
        }

        protected void chkImpressionPostScrew_CheckedChanged(object sender, EventArgs e)
        {
            if (chkImpressionPostScrew.Checked)
            {
                txtImpPostScrew.Visible = true;
            }
            else
            {
                txtImpPostScrew.Visible = false;
                txtImpPostScrew.Text = "";
            }

        }

        protected void chkAnalog_CheckedChanged(object sender, EventArgs e)
        {
            if (chkAnalog.Checked)
            {
                txtAnalog.Visible = true;
            }
            else
            {
                txtAnalog.Visible = false;
                txtAnalog.Text = "";
            }

        }

        protected void chkGingivalMask_CheckedChanged(object sender, EventArgs e)
        {
            if (chkGingivalMask.Checked)
            {
                txtGingivalMask.Visible = true;
            }
            else
            {
                txtGingivalMask.Visible = false;
                txtGingivalMask.Text = "";
            }

        }

        protected void chkAbutment_CheckedChanged(object sender, EventArgs e)
        {
            if (chkAbutment.Checked)
            {
                txtAbutment.Visible = true;
            }
            else
            {
                txtAbutment.Visible = false;
                txtAbutment.Text = "";
            }
        }

        protected void chkSmallScrew_CheckedChanged(object sender, EventArgs e)
        {
            if (chkSmallScrew.Checked)
            {
                txtSmallScrew.Visible = true;
            }
            else
            {
                txtSmallScrew.Visible = false;
                txtSmallScrew.Text = "";
            }

        }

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

        protected void chkHalfArch_CheckedChanged(object sender, EventArgs e)
        {
            if (chkHalfArch.Checked)
            {
                txtHalfArch.Visible = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtHalfArch);
            }
            else
            {
                txtHalfArch.Visible = false;
                txtHalfArch.Text = "";
            }

        }


        protected void chkTTFullArch_CheckedChanged(object sender, EventArgs e)
        {
            if (chkTTFullArch.Checked)
            {
                txtTTFullArch.Visible = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTTFullArch);
            }
            else
            {
                txtTTFullArch.Visible = false;
                txtTTFullArch.Text = "";
            }

        }

        protected void chkTTHalfArch_CheckedChanged(object sender, EventArgs e)
        {
            if (chkTTHalfArch.Checked)
            {
                txtTTHalfArch.Visible = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTTHalfArch);
            }
            else
            {
                txtTTHalfArch.Visible = false;
                txtTTHalfArch.Text = "";
            }

        }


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

        protected void grdProcessDetail_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                if (ViewState["ProcessDetail"] != null)
                {
                    grdProcessDetail.DataSource = (ViewState["ProcessDetail"] as DataSet).Tables[0].Select("ProductID = " + ViewState["ProductID"] + " and DesignID= " + ViewState["JobDesignID"]);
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

        protected void lnkbtnProcess_Click(object sender, EventArgs e)
        {
            msg.Text = "";
            ViewState["ProcessDetail_Select"] = true;
            Search_Detail_Information_Process(Convert.ToInt32(ViewState["JobEntryID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(hdfProductID.Value), Convert.ToInt32(hdfDefultProcessPlanID.Value), Convert.ToInt32(hdfJobDesign.Value));
            grdProcessDetail.Rebind();
            tltpProcessDetail.Show();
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
                    if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdTeethNumberFreshInformation_ProductID]) == varProductID && Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DesignID"]) == varJobDesignID)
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
                    DataRow[] dr = SQL_MyDataSet_Detail_Information.Tables[0].Select("ProductID = " + ViewState["ProductID"] + " and DesignID= " + ViewState["JobDesignID"]);

                    for (int i = 0; i < dr.Length; i++)
                    {
                        dr[(grdProcessDetail.CurrentPageIndex * grdProcessDetail.PageSize) + i][pconst_grd_Select] = (grdProcessDetail.Items[i].FindControl("chkSelect") as CheckBox).Checked;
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

        private DataSet UpdateJobDesign_Process(DataSet SQL_MyDataSet_StageDetail_Information, int varProcessPlanID, int varProductID, int varJobDesignID)
        {
            try
            {
                DataRow[] dr = SQL_MyDataSet_StageDetail_Information.Tables[0].Select("ProcessPlanID=" + varProcessPlanID);
                for (int i = 0; i < dr.Length; i++)
                {
                    dr[i]["DesignID"] = varJobDesignID;
                    dr[i][pconst_grd_ProductID] = varProductID;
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

        protected void rbFinal_CheckedChanged(object sender, EventArgs e)
        {
            rbOther_CheckChanged(null, null);
        }

        protected void txtCouponCode_TextChanged(object sender, EventArgs e)
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                string varCouponCode = txtCouponCode.Text.Trim();

                if (hdfCustomerID.Value == "")
                {
                    ajxmngr.Alert("Please Provide Customer.");
                    txtCouponCode.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                    return;
                }

                if (hdfProductID.Value == "")
                {
                    ajxmngr.Alert("Please Provide Product.");
                    txtCouponCode.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductCode);
                    return;
                }

                //objWS_ProductionPlanning.PP_TJobEntry_Coupon_Search(Convert.ToInt32(hdfCustomerID.Value), Convert.ToInt32(hdfProductID.Value), varCouponCode);
                //if (varCouponCode != "")
                //{
                //    txtCouponCode.Text = varCouponCode;
                //}
                //else
                //{
                //    txtCouponCode.Text = "";
                //    ajxmngr.Alert("This Coupon Code is not applicable for selected Customer and Product.");
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCouponCode);
                //}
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
        protected void imgbtnLabRedoReason_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtLabRedo_TextChanged(sender, e);
        }
        protected void imgbtnDoctorRedoReason_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDoctorRedo_TextChanged(sender, e);
        }
        protected void chkLabRedo_CheckChanged(object sender, EventArgs e)
        {
            if (chkLabRedo.Checked == true)
            {
                txtLabRedo.Text = "";
                txtLabRedoDescription.Text = "";
                txtLabRedo.Enabled = true;
                imgbtnLabRedoReason.Enabled = true;
                txtLabRedo.ReadOnly = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtLabRedo);
            }
            else
            {
                txtLabRedo.Text = "";
                txtLabRedoDescription.Text = "";
                txtLabRedo.Enabled = false;
                imgbtnLabRedoReason.Enabled = false;
                txtLabRedo.ReadOnly = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkDoctorRedo);
            }
        }
        protected void chkDoctorRedo_CheckChanged(object sender, EventArgs e)
        {
            if (chkDoctorRedo.Checked == true)
            {
                txtDoctorRedo.Text = "";
                txtDoctorRedoDescription.Text = "";
                txtDoctorRedo.Enabled = true;
                imgbtnDoctorRedoReason.Enabled = true;
                txtDoctorRedo.ReadOnly = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDoctorRedo);
            }
            else
            {
                txtDoctorRedo.Text = "";
                txtDoctorRedoDescription.Text = "";
                txtDoctorRedo.Enabled = false;
                imgbtnDoctorRedoReason.Enabled = false;
                txtDoctorRedo.ReadOnly = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductCode);
            }
        }
        protected void txtLabRedo_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MReason_Type, txtLabRedo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtLabRedo.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MReason, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, txtLabRedo.Text.Trim(), Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReasonType.LabRedo));
            hdfLabRedoReasonID.Value = My_DataRow["ID"].ToString();
            txtLabRedo.Text = My_DataRow["Code"].ToString();
            txtLabRedoDescription.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["Description"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCorrectionReasonCode);
            }
        }
        protected void txtDoctorRedo_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MReason_Type, txtDoctorRedo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDoctorRedo.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MReason, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, txtDoctorRedo.Text.Trim(), Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReasonType.DoctorRedo));
            hdfDoctorRedoReasonID.Value = My_DataRow["ID"].ToString();
            txtDoctorRedo.Text = My_DataRow["Code"].ToString();
            txtDoctorRedoDescription.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["Description"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCorrectionReasonCode);
            }
        }


        private bool CheckForExistingToothPreferenceDetail(int varProductID, int varJobDesignID, string varSelectedTeethSequence, string[] varTeethstructures)
        {
            //varShadePreference= (Session["ShadeIDs"] as string[]);
            DataSet SQL_MyDataSet_TeethDetail_Information = new DataSet();
            SQL_MyDataSet_TeethDetail_Information = (ViewState["PP_TJobEntry_TeethDetail_DataSet"] as DataSet);
            DataRow[] dr_TeethDetail = SQL_MyDataSet_TeethDetail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Select("ProductID = " + varProductID + "and JobDesignID= " + varJobDesignID + " and Delete =" + false);
            try
            {
                if (dr_TeethDetail.Length > 0)
                {
                    for (int i = 0; i < dr_TeethDetail.Length; i++)
                    {
                        if (dr_TeethDetail[i][pconst_ToothNumberSequenceID].ToString() == varSelectedTeethSequence)
                        {
                            if (varTeethstructures[Convert.ToInt32(varSelectedTeethSequence) - 1] != dr_TeethDetail[i]["JobPreferenceID_Old"].ToString())
                            {
                                if (varTeethstructures[Convert.ToInt32(varSelectedTeethSequence) - 1] != null && varTeethstructures[Convert.ToInt32(varSelectedTeethSequence) - 1] != "")
                                {
                                    dr_TeethDetail[i]["JobPreferenceID"] = varTeethstructures[Convert.ToInt32(varSelectedTeethSequence) - 1];
                                    dr_TeethDetail[i]["JobPreferenceID_Old"] = varTeethstructures[Convert.ToInt32(varSelectedTeethSequence) - 1];
                                }
                                else
                                {
                                    if (Convert.ToInt32(varSelectedTeethSequence) <= 16)
                                    {
                                        if ((grdShadeLeft.Items[1][varSelectedTeethSequence].Controls[0] as TextBox).Text == "")
                                        {
                                            dr_TeethDetail[i]["JobPreferenceID"] = 0.ToString();
                                            dr_TeethDetail[i]["JobPreferenceID_Old"] = 0.ToString();
                                        }
                                        else
                                        {
                                            if ((grdShadeLeft.Items[1][varSelectedTeethSequence].Controls[0] as TextBox).Text == "A")
                                            {
                                                dr_TeethDetail[i]["JobPreferenceID"] = 1.ToString();
                                                dr_TeethDetail[i]["JobPreferenceID_Old"] = 1.ToString();
                                            }
                                        }
                                    }
                                    else
                                    {
                                        if ((grdShadeRight.Items[1][varSelectedTeethSequence].Controls[0] as TextBox).Text == "")
                                        {
                                            dr_TeethDetail[i]["JobPreferenceID"] = 0.ToString();
                                            dr_TeethDetail[i]["JobPreferenceID_Old"] = 0.ToString();
                                        }
                                        else
                                        {
                                            if ((grdShadeRight.Items[1][varSelectedTeethSequence].Controls[0] as TextBox).Text == "A")
                                            {
                                                dr_TeethDetail[i]["JobPreferenceID"] = 1.ToString();
                                                dr_TeethDetail[i]["JobPreferenceID_Old"] = 1.ToString();
                                            }
                                        }
                                    }
                                }
                                if (Convert.ToInt32(varSelectedTeethSequence) <= 16)
                                {
                                    dr_TeethDetail[i][pconst_JobPreferenceCode] = (grdShadeLeft.Items[1][varSelectedTeethSequence].Controls[0] as TextBox).Text;
                                    dr_TeethDetail[i][pconst_JobPreference] = (grdShadeLeft.Items[1][varSelectedTeethSequence].Controls[0] as TextBox).Text;
                                }
                                else
                                {
                                    dr_TeethDetail[i][pconst_JobPreferenceCode] = (grdShadeRight.Items[1][varSelectedTeethSequence].Controls[0] as TextBox).Text;
                                    dr_TeethDetail[i][pconst_JobPreference] = (grdShadeRight.Items[1][varSelectedTeethSequence].Controls[0] as TextBox).Text;

                                }
                            }
                            //if (CheckForMultipleShadesForTeethSequence(varSelectedTeethSequence) == true)
                            //{
                            //    dr_TeethDetail[i][pconst_HasMultipalShade] = true;
                            //    dr_TeethDetail[i][pconst_ShadeID] = 0.ToString();
                            //    dr_TeethDetail[i][pconst_ShadeID_Old] = 0.ToString();
                            //    dr_TeethDetail[i][pconst_ShadeCode] = "";
                            //    dr_TeethDetail[i][pconst_Shade] = "";

                            //    dr_TeethDetail[i]["TeethstructureID"] = 0.ToString();
                            //    dr_TeethDetail[i]["Code"] = "";
                            //    dr_TeethDetail[i]["Description"] = "";
                            //}
                            //else
                            //{
                            //    dr_TeethDetail[i][pconst_HasMultipalShade] = false;

                            //}
                            dr_TeethDetail[i][pconst_Edit] = true;

                            ViewState["PP_TJobEntry_TeethDetail_DataSet"] = SQL_MyDataSet_TeethDetail_Information;
                            return true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
            finally
            {

            }
            return false;
        }
        private string CheckingCheckboxForTeethPreferences(int varProductID, int varDesignID)
        {
            DataSet SQL_MyDataSet_ProductDetail_Information = new DataSet();
            SQL_MyDataSet_ProductDetail_Information = (ViewState["PP_TJobEntryProductDetail_DataSet"] as DataSet).Copy();
            DataSet SQL_MyDataSet_TeethDetail_Information = new DataSet();
            SQL_MyDataSet_TeethDetail_Information = (ViewState["PP_TJobEntry_TeethDetail_DataSet"] as DataSet);
            string varReturn = "NotDone";
            DataRow[] dr_ProductDetail = SQL_MyDataSet_ProductDetail_Information.Tables[0].Select("ProductID = " + varProductID + "and JobDesignID= " + varDesignID);
            DataRow[] dr_TeethDetail = SQL_MyDataSet_TeethDetail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Select("ProductID = " + varProductID + "and JobDesignID= " + varDesignID);
            string varToothNumberSequenceID = dr_ProductDetail[0][pconst_grdTeethNumberFreshInformation_ToothNumberSequenceID].ToString();
            string[] arr = varToothNumberSequenceID.Split(',');

            for (int i = 0; i < SQL_MyDataSet_TeethDetail_Information.Tables[0].Rows.Count; i++)
            {
                if (Convert.ToInt32(SQL_MyDataSet_TeethDetail_Information.Tables[0].Rows[i][pconst_ProductToothNumberSequenceID].ToString() == "" ? "0" : SQL_MyDataSet_TeethDetail_Information.Tables[0].Rows[i][pconst_ProductToothNumberSequenceID].ToString()) != 0 && Convert.ToInt32(SQL_MyDataSet_TeethDetail_Information.Tables[0].Rows[i]["JobPreferenceID"].ToString() == "" ? "0" : SQL_MyDataSet_TeethDetail_Information.Tables[0].Rows[i]["JobPreferenceID"].ToString()) == 0)
                {
                    varReturn = "Done";
                }
            }
            return varReturn;
        }

        [System.Web.Services.WebMethod]
        public static void CheckboxForTeethPreferences(string ClientID, bool Checked)
        {
            varTeethstructure = (HttpContext.Current.Session["JobPreferenceID"] as string[]);
            if (varTeethstructure != null && varTeethstructure.Length >= 0)
            {
                if (Checked)
                {
                    if (ClientID.IndexOf("_") != -1)
                    {
                        varTeethstructure[Convert.ToInt32(ClientID.Substring(ClientID.Length - 1)) - 1] = 1.ToString();
                    }
                    else
                    {
                        if (Convert.ToInt32(ClientID) > 9)
                        {
                            varTeethstructure[Convert.ToInt32(ClientID) - 1] = 1.ToString();
                        }
                        else
                        {
                            varTeethstructure[Convert.ToInt32(ClientID) - 1] = 1.ToString();
                        }
                    }
                }
                else
                {
                    if (ClientID.IndexOf("_") != -1)
                    {
                        varTeethstructure[Convert.ToInt32(ClientID.Substring(ClientID.Length - 1)) - 1] = 0.ToString();
                    }
                    else
                    {
                        if (Convert.ToInt32(ClientID) > 9)
                        {
                            varTeethstructure[Convert.ToInt32(ClientID) - 1] = 0.ToString();
                        }
                        else
                        {
                            varTeethstructure[Convert.ToInt32(ClientID) - 1] = 0.ToString();
                        }
                    }
                }

            }
            HttpContext.Current.Session["JobPreferenceID"] = varTeethstructure;
        }

        protected void chkArticulator_CheckedChanged(object sender, EventArgs e)
        {
            if (chkArticulator.Checked)
            {
                txtArticulator.Visible = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtArticulator);
            }
            else
            {
                txtArticulator.Visible = false;
                txtArticulator.Text = "";
            }
        }

        protected void chkIsDigitalCase_CheckedChanged(object sender, EventArgs e)
        {
            //if (chkIsDigitalCase.Checked == true)
            //{
            //    cmbApprovedBy.Enabled = true;
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbApprovedBy);
            //}
            //else
            //{
            //    cmbApprovedBy.SelectedValue = "";
            //    cmbApprovedBy.Enabled = false;
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductCode);
            //}
            if (grdTeethNumberFreshInformation.Items.Count != 0)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkIsDigitalCase);
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_RefDocCode"] = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductCode);
                return;
            }

        }



        private void Set_Cookies()
        {
            try
            {
                #region Job Entry Location

                System.Web.HttpCookie JobEntryLOCID = new System.Web.HttpCookie(pconst_JobEntryLOCID);
                JobEntryLOCID[pconst_JobEntryLOCID] = Convert.ToString(cmbJobEntryLocation.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbJobEntryLocation.SelectedValue);
                JobEntryLOCID.Expires = DateTime.MaxValue;
                Response.Cookies.Add(JobEntryLOCID);

                System.Web.HttpCookie JobEntryCode = new System.Web.HttpCookie(pconst_JobEntryLOCCode);
                JobEntryCode[pconst_JobEntryLOCCode] = cmbJobEntryLocation.SelectedItem.Text;
                JobEntryCode.Expires = DateTime.MaxValue;
                Response.Cookies.Add(JobEntryCode);

                System.Web.HttpCookie JobEntryLOC = new System.Web.HttpCookie(pconst_JobEntryLOC);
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
                System.Web.HttpCookie LocationID = Request.Cookies[pconst_JobEntryLOCID];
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
            if (grdTeethNumberFreshInformation.Items.Count != 0 || Convert.ToInt32(hdfProductID.Value == "" ? "0" : hdfProductID.Value) != 0 || grdFreshStageInfo.Items.Count != 0)
            {
                ViewState["CaseType"] = e.OldValue; //= cmbCaseType.SelectedValue;                
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_RefDocCode"] = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductCode);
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
        #region IS Implant Case
        protected void chkIsImplantCase_CheckedChanged(object sender, EventArgs e)
        {
            GetImplantCase(chkIsImplantCompany.Checked);
        }

        public void GetImplantCase(bool varIsImplantCase)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["ImplantCompanyDetails"];
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

            if (varIsImplantCase)
            {
                txtImpressionPost.Enabled = true;
                txtLabAnalog.Enabled = true;
                txtImplant.Enabled = true;
                grdImplantCaseDetails.Enabled = true;


                int varJobEntryID = Convert.ToInt32(ViewState["JobEntryID"].ToString() == "" ? "0" : ViewState["JobEntryID"]);
                int varReferenceID = Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? "0" : ViewState["ReferenceID"]);
                SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.Search_ImplantCaseDetail(1, 0, varJobEntryID, varReferenceID);
            }
            else
            {
                txtImpressionPost.Enabled = false;
                txtLabAnalog.Enabled = false;
                txtImplant.Enabled = false;

                txtImpressionPost.Text = "";
                txtLabAnalog.Text = "";
                txtImplant.Text = "";
                grdImplantCaseDetails.Enabled = false;
                SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdImplantCaseDetails);
            }

            try
            {
                ViewState["OrganizationMapping_Edit_Row"] = true;
                ViewState["ImplantCaseDetails"] = SQL_MyDataSet_Detail_Information;
                grdImplantCaseDetails.DataSource = SQL_MyDataSet_Detail_Information;
                grdImplantCaseDetails.DataBind();
            }
            catch (Exception)
            {


            }
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Implant_Into_Detail_DataSet()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                for (int i = 0; i < grdImplantCaseDetails.Items.Count; i++)
                {
                    int varSelectedProductCount = 0;
                    string varSelectedProductAndPrice = "";

                    var combo = (grdImplantCaseDetails.Items[i]["ImplantDetails"].FindControl("cmbImplantDetail") as RadComboBox);
                    (ViewState["ImplantCaseDetails"] as DataSet).Tables[0].Rows[i]["Select"] = (grdImplantCaseDetails.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked;

                    if ((grdImplantCaseDetails.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked)
                    {
                        for (int j = 0; j < combo.Items.Count; j++)
                        {
                            string varQuantity = "";
                            if ((combo.Items[j].FindControl("chkSize") as CheckBox).Checked == true)
                            {
                                varQuantity = (combo.Items[j].FindControl("txtQuantity") as TextBox).Text;
                                if (varQuantity == "")
                                {
                                    varSelectedProductAndPrice = varSelectedProductAndPrice + "|" + (combo.Items[j].FindControl("lblImplantCompanyDetailID") as Label).Text + "#" + "0";
                                }
                                else
                                {
                                    varSelectedProductAndPrice = varSelectedProductAndPrice + "|" + (combo.Items[j].FindControl("lblImplantCompanyDetailID") as Label).Text + "#" + varQuantity;
                                }
                                varSelectedProductCount++;
                            }
                        }
                    }
                    (ViewState["ImplantCaseDetails"] as DataSet).Tables[0].Rows[i]["ImplantDetails"] = varSelectedProductAndPrice;
                }
                ViewState["ImplantCaseDetails"] = (ViewState["ImplantCaseDetails"] as DataSet);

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

        protected void grdImplantCaseDetails_ToggleSelectedState(object sender, EventArgs e)//vivek
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdImplantCaseDetails.MasterTableView.Items)
                {
                    if ((dataItem.FindControl("chkSelectAll") as CheckBox).Enabled == true)
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                        dataItem.Selected = true;
                    }
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdImplantCaseDetails.MasterTableView.Items)
                {
                    if ((dataItem.FindControl("chkSelectAll") as CheckBox).Enabled == true)
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                        dataItem.Selected = false;
                    }
                }
            }
        }



        protected void grdImplantCaseDetails_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["OrganizationMapping_Edit_Row"] == true)
            {
                for (int i = 0; i < grdImplantCaseDetails.Items.Count; i++)
                {
                    grdImplantCaseDetails.Items[i].Edit = true;
                }
                grdImplantCaseDetails.Rebind();
                SetSelectColumnForAttributes();
                ViewState["OrganizationMapping_Edit_Row"] = false;
            }
        }

        private void SetSelectColumnForAttributes()
        {
            //for  Attributes//
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = ViewState["ImplantCaseDetails"] as DataSet;
            for (int i = 0; i < grdImplantCaseDetails.Items.Count; i++)
            {
                //(grdImplantCaseDetails.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"]);
            }
            // CheckChanged();
        }

        protected void grdImplantCaseDetails_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdImplantCaseDetails.DataSource = (ViewState["ImplantCaseDetails"] as DataSet).Tables[0];
            }
        }
        protected void grdImplantCaseDetails_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdImplantCaseDetails, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdImplantCaseDetails, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                int varImplantCaseID = Convert.ToInt32((item["ImplantCompanyID"].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (item["ImplantCompanyID"].Controls[0] as RadNumericTextBox).Text);
                int varJobEntryID = Convert.ToInt32(ViewState["JobEntryID"].ToString() == "" ? "0" : ViewState["JobEntryID"]);
                int varReferenceID = Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? "0" : ViewState["ReferenceID"]);
                if (varJobEntryID != 0 && varReferenceID != 0)
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, (item["ImplantDetails"].FindControl("cmbImplantDetail") as RadComboBox), BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MImplantCompany, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, varImplantCaseID, varJobEntryID, varReferenceID, 1);
                }
                else if (Convert.ToInt32(ViewState["CaseEntryID"]) != 0)
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, (item["ImplantDetails"].FindControl("cmbImplantDetail") as RadComboBox), BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MImplantCompany, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, varImplantCaseID, Convert.ToInt32(ViewState["CaseEntryID"]), varReferenceID, 3);
                }

            }
        }
        #endregion

        //protected void grdImplantCaseDetails_ItemCreated(object sender, GridItemEventArgs e)
        //{
        //    try
        //    {
        //        BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //        objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

        //        if (e.Item is GridEditableItem && e.Item.IsInEditMode)
        //        {
        //            GridEditableItem item = (GridEditableItem)e.Item;
        //            ((e.Item as GridEditableItem)["Select"].Controls[0] as CheckBox).AutoPostBack = true;
        //            ((e.Item as GridEditableItem)["Select"].Controls[0] as CheckBox).CheckedChanged += new EventHandler(chkSelectImplantCase_CheckedChanged);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ajxmngr.Alert(ex.Message);
        //    }
        //}

        //protected void chkSelectImplantCase_CheckedChanged(object sender, EventArgs e)
        //{
        //    GridEditableItem editedItem = (sender as CheckBox).NamingContainer as GridEditableItem;
        //    if ((sender as CheckBox).Checked == true)
        //    {
        //        int varImplantCaseID = Convert.ToInt32((editedItem["ImplantCompanyID"].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (editedItem["ImplantCompanyID"].Controls[0] as RadNumericTextBox).Text);
        //        int varJobEntryID = Convert.ToInt32(ViewState["JobEntryID"].ToString() == "" ? "0" : ViewState["JobEntryID"]);
        //        int varReferenceID = Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? "0" : ViewState["ReferenceID"]);
        //        BL_Common.Form_Common_Method.Combo_Fill(Session, (editedItem["ImplantDetails"].FindControl("cmbImplantDetail") as RadComboBox), BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MImplantCompany, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, varImplantCaseID, varJobEntryID, varReferenceID);
        //    }
        //    else
        //    {
        //        (editedItem["ImplantDetails"].FindControl("cmbImplantDetail") as RadComboBox).ClearSelection();
        //        (editedItem["ImplantDetails"].FindControl("cmbImplantDetail") as RadComboBox).Enabled = false;
        //    }
        //}

        protected void chkSelectAll_CheckedChanged(object sender, EventArgs e)
        {
            GridEditableItem editedItem = (sender as CheckBox).NamingContainer as GridEditableItem;
            if ((sender as CheckBox).Checked == true)
            {
                (editedItem["ImplantDetails"].FindControl("cmbImplantDetail") as RadComboBox).Enabled = true;
                int varImplantCaseID = Convert.ToInt32((editedItem["ImplantCompanyID"].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (editedItem["ImplantCompanyID"].Controls[0] as RadNumericTextBox).Text);
                int varJobEntryID = Convert.ToInt32(ViewState["JobEntryID"].ToString() == "" ? "0" : ViewState["JobEntryID"]);
                int varReferenceID = Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? "0" : ViewState["ReferenceID"]);
                BL_Common.Form_Common_Method.Combo_Fill(Session, (editedItem["ImplantDetails"].FindControl("cmbImplantDetail") as RadComboBox), BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MImplantCompany, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, varImplantCaseID, varJobEntryID, varReferenceID, 1);
            }
            else
            {
                (editedItem["ImplantDetails"].FindControl("cmbImplantDetail") as RadComboBox).Items.Clear();
                (editedItem["ImplantDetails"].FindControl("cmbImplantDetail") as RadComboBox).Enabled = false;
            }
        }

        protected void chkchargeRedoCase_CheckedChanged(object sender, EventArgs e)
        {
            cmbchargeRedoCase.Enabled = chkchargeRedoCase.Checked;
        }

        protected void txtDeliveryBoyEMPCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtDeliveryBoyEMPCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDeliveryBoyEMPCode.ID, out My_DataRow
                , (byte)BL_Common.Common.Enum_SituationID.Five, 0, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID);

            ViewState["ImageButtonClicked"] = false;
            hdfDeliveryBoyEMPID.Value = My_DataRow["ID"].ToString();
            txtDeliveryBoyEMPCode.Text = My_DataRow["Code"].ToString();
            txtDeliveryBoyEMP.Text = My_DataRow["Description"].ToString();

            if (hdfDeliveryBoyEMPID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliveryBoyEMPCode);
            }
        }

        protected void imgbtnDeliveryBoyEMP_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDeliveryBoyEMPCode_TextChanged(sender, e);
        }

        public void get_CaseEntry_Details(string TransactionNumber)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

            SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.Search_CaseEntry_Details(TransactionNumber, 0);
            if (SQL_MyDataSet_Detail_Information != null && SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count != 0)
            {

                hdfCustomerID.Value = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["CustomerID"].ToString();
                txtCustomerCode.Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["CustomerCode"].ToString();
                txtCustomerDescription.Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["Customer"].ToString();

                hdfReferenceCustomerID.Value = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["CustomerID"].ToString();
                txtReferenceCustomerCode.Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["CustomerCode"].ToString();
                txtReferenceCustomer.Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["Customer"].ToString();

                hdfBranchID.Value = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["BranchID"].ToString();
                txtBranchCode.Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["BranchCode"].ToString();
                txtBranch.Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["Branch"].ToString();
                hdfDoctorID.Value = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["DoctorID"].ToString();
                txtDoctorCode.Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["DoctorCode"].ToString();
                txtPatient.Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["PatientFName"].ToString();

                txtOtherInstructions.Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["Instructions"].ToString();

                cmbCaseType.SelectedValue = Convert.ToInt16(BL_Common.Common.Enum_CaseType.Digital).ToString();
                cmbCaseType.Enabled = false;

                cmbDigitalDentist.SelectedValue = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["DigitalDentist"].ToString();
                cmbDigitalDentist.Enabled = false;

                string strGender = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["Gender"].ToString();
                if (strGender == "F")
                    rblistGender.SelectedIndex = 1;
                else if (strGender == "M")
                    rblistGender.SelectedIndex = 0;
                else
                    rblistGender.SelectedIndex = -1;

                if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["DeliveryDate"].ToString() != "")
                {
                    dtpExpectedDeliveryDate.SelectedDate = Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["DeliveryDate"].ToString());
                    var time = Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntry].Rows[0]["DeliveryDate"]).ToString("hh");
                    cmbTimePart.SelectedValue = Convert.ToInt32(time).ToString();
                }
                int RTID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["RestorationTypeID"].ToString());
                if (RTID == 5) //--Implant
                {
                    ViewState["ImplantEntry"] = true;
                    chkIsImplantCompany.Checked = true;
                    txtImpressionPost.Enabled = true;
                    txtLabAnalog.Enabled = true;
                    txtImplant.Enabled = true;
                    grdImplantCaseDetails.Enabled = true;
                    ViewState["CaseEntryID"] = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["CaseEntryID"]);
                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.Search_ImplantCaseDetail(1, 2, Convert.ToInt32(ViewState["CaseEntryID"]), 0);

                    ViewState["OrganizationMapping_Edit_Row"] = true;
                    ViewState["ImplantCaseDetails"] = SQL_MyDataSet_Detail_Information;
                    grdImplantCaseDetails.DataSource = SQL_MyDataSet_Detail_Information;
                    grdImplantCaseDetails.DataBind();
                }

            }
        }

        protected void btnRejectAndQuery_Click(object sender, EventArgs e)
        {
            // txtChecklistRemarks.Content = "";
            tltpRejectAndQuery.Visible = true;
            tltpRejectAndQuery.Show();
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnRejectAndQuery.ID.ToString(), false);
        }

        public string MakeDirectory(string FTPPath, string Folder, string UserID, string Password)
        {
            FtpWebRequest reqFTP = null;
            Stream ftpStream = null;

            string[] subDirs = Folder.Split('/');

            string currentDir = string.Format(FTPPath);

            foreach (string subDir in subDirs)
            {
                try
                {
                    currentDir = currentDir + "/" + subDir;
                    reqFTP = (FtpWebRequest)FtpWebRequest.Create(currentDir);
                    reqFTP.Method = WebRequestMethods.Ftp.MakeDirectory;
                    reqFTP.UseBinary = true;
                    reqFTP.Credentials = new NetworkCredential(UserID, Password);
                    FtpWebResponse response = (FtpWebResponse)reqFTP.GetResponse();
                    ftpStream = response.GetResponseStream();
                    ftpStream.Close();
                    response.Close();
                }
                catch (Exception ex)
                {
                    //directory already exist I know that is weak but there is no way to check if a folder exist on ftp...
                }
            }


            return "";
        }

        protected void btnApproveAndFPTUpload_Click(object sender, EventArgs e)
        {

            try
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                string varQueryNo = "";
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                DataSet Ds = new BL_Common.Form_Common_Method().SelectServerFolderPath();
                bool FTPEnable = false;
                string FTP_URL = "", FTP_ID = "", FTP_Pwd = "", FTP_API = "", FTP_API_Replace = "", Response = "";

                //string Message = "01. Processing started";

                if (Ds != null && Ds.Tables[0].Rows.Count != 0)
                {
                    FTPEnable = Convert.ToBoolean(Ds.Tables[0].Rows[0]["FTPEnable"]);
                    FTP_URL = Ds.Tables[0].Rows[0]["FTP_URL"].ToString();
                    FTP_ID = Ds.Tables[0].Rows[0]["FTP_ID"].ToString();
                    FTP_Pwd = Ds.Tables[0].Rows[0]["FTP_Pwd"].ToString();
                    FTP_API = Ds.Tables[0].Rows[0]["FTP_API"].ToString();
                    FTP_API_Replace = Ds.Tables[0].Rows[0]["FTP_API_Replace"].ToString();
                }

                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().SearchDocumentFiles(hdfCaseEntryNo.Value,
                (int)BL_Common.Common.Enum_FolderID.CustomerDesignDocuments);

                //New code for FTP
                Response = BL_Common.Form_Common_Method.FileTransferAllRecordSend(SQL_MyDataSet_Detail_Information, txtTransactionnumber.Text, hdfCaseEntryNo.Value, FTP_API, "");

                lblMessage.Text = lblMessage.Text + " FTP API call response : " + Response;
                int varReturn = objWS_ProductionPlanning.Insert_PP_TJobEntry_RejectAndQuery(txtTransactionnumber.Text, txtChecklistRemarks.Text, hdfCaseEntryNo.Value, 0, objLogin_Information.LoginUserID, out varQueryNo, "");

                ajxmngr.Alert("FTP upload successful ..!");
                lblMessage.Text = lblMessage.Text + " FTP upload successful ..!";
                btnRejectAndQuery_Top.Visible = false;
                btnRejectAndQuery.Visible = false;
                btnApproveAndFPTUpload.Visible = false;
                btnApproveAndFPTUpload_Top.Visible = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnApproveAndFPTUpload);



                //objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                //string varQueryNo = "";
                //BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                //objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                //DataSet Ds = new BL_Common.Form_Common_Method().SelectServerFolderPath();
                //bool FTPEnable = false;
                //string FTP_URL = "", FTP_ID = "", FTP_Pwd = "", FTP_API = "", FTP_API_Replace = "";

                //string Message = "01. Processing started";

                //if (Ds != null && Ds.Tables[0].Rows.Count != 0)
                //{
                //    FTPEnable = Convert.ToBoolean(Ds.Tables[0].Rows[0]["FTPEnable"]);
                //    FTP_URL = Ds.Tables[0].Rows[0]["FTP_URL"].ToString();
                //    FTP_ID = Ds.Tables[0].Rows[0]["FTP_ID"].ToString();
                //    FTP_Pwd = Ds.Tables[0].Rows[0]["FTP_Pwd"].ToString();
                //    FTP_API = Ds.Tables[0].Rows[0]["FTP_API"].ToString();
                //    FTP_API_Replace = Ds.Tables[0].Rows[0]["FTP_API_Replace"].ToString();
                //}
                ////Start File Upload Part

                //DataSet SQL_MyDataSet_Detail_Information = new DataSet();

                //if (FTPEnable && (FTP_URL != "" && FTP_ID != "" && FTP_Pwd != "" && FTP_API != ""))
                //{
                //    if (BL_Common.Form_Common_Method.RemoteFileExists(FTP_API.Replace(FTP_API_Replace, "")))
                //    {
                //        Message += " 02. FTP Server accessible.";
                //    }
                //    else
                //    {
                //        Message += " 03. FTP Server not accessible.";
                //        ajxmngr.Alert("FTP Server is not accessible.You cannot proceed with auto FTP of this case from Labguru.Kindly contact Labguru Support");
                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnApproveAndFPTUpload);
                //        return;
                //    }

                //    SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().SearchDocumentFiles(hdfCaseEntryNo.Value,
                //    (int)BL_Common.Common.Enum_FolderID.CustomerDesignDocuments);

                //    if (SQL_MyDataSet_Detail_Information != null && SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count != 0)
                //    {
                //        string Path = "Zircon/DesignFiles/" + System.DateTime.Now.Year.ToString() + "/" + System.DateTime.Now.ToString("MMMM") + "/" + SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["Product"].ToString() + "/" + txtTransactionnumber.Text.Trim();
                //        string DBPath = "Zircon/DesignFiles/" + System.DateTime.Now.Year.ToString() + "/" + System.DateTime.Now.ToString("MMMM") + "/" + SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["Product"].ToString() + "/" + txtTransactionnumber.Text.Trim();

                //        MakeDirectory(FTP_URL, Path, FTP_ID, FTP_Pwd);

                //        for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                //        {
                //            string sRetVal = string.Empty;
                //            //"C:/Users/admin/Desktop/E Books/VideoFile.webm"
                //            string CompleteFilePath = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CompleteFilePath"].ToString();
                //            string FileName = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FileName"].ToString();
                //            string FileType = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FileType"].ToString();

                //            string sFullDestination = FTP_URL + "/" + Path + "/" + FileName + "." + FileType;
                //            if (File.Exists(CompleteFilePath))
                //            {
                //                try
                //                {
                //                    FtpWebRequest ftpRequest = (FtpWebRequest)WebRequest.Create(sFullDestination);
                //                    ftpRequest.Method = WebRequestMethods.Ftp.UploadFile;
                //                    ftpRequest.Credentials = new NetworkCredential(FTP_ID, FTP_Pwd);
                //                    ftpRequest.UsePassive = true;
                //                    ftpRequest.UseBinary = true;
                //                    ftpRequest.EnableSsl = false;

                //                    byte[] fileContents;
                //                    using (BinaryReader binReader = new BinaryReader(File.OpenRead(CompleteFilePath)))
                //                    {
                //                        FileInfo fi = new FileInfo(CompleteFilePath);
                //                        binReader.BaseStream.Position = 0;
                //                        fileContents = binReader.ReadBytes((int)fi.Length);
                //                    }

                //                    ftpRequest.ContentLength = fileContents.Length;
                //                    using (Stream requestStream = ftpRequest.GetRequestStream())
                //                    {
                //                        requestStream.Write(fileContents, 0, fileContents.Length);
                //                    }

                //                    using (FtpWebResponse response = (FtpWebResponse)ftpRequest.GetResponse())
                //                    {
                //                        sRetVal = string.Format("Upload File Complete, status {0}", response.StatusDescription);
                //                    }
                //                    Message += ", File:" + FileName + " Uploaded ";
                //                }
                //                catch (WebException ex)
                //                {
                //                    //throw new Exception((ex.Response as FtpWebResponse).StatusDescription);
                //                    ajxmngr.Alert(ex.Message);
                //                    ajxmngr.Alert(((ex.Response as FtpWebResponse).StatusDescription));
                //                    Message += ex.Message;
                //                }
                //            }
                //            else
                //            {
                //                ajxmngr.Alert("File Not Available At Source");
                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnApproveAndFPTUpload);
                //                Message += "File Not Available At Source";
                //            }
                //        }
                //        //API Calling Here   
                //        lblMessage.Text = Message + " File upload successfully ..!";
                //        BL_Common.Form_Common_Method.FileTransferAllRecordSend(SQL_MyDataSet_Detail_Information, txtTransactionnumber.Text, hdfCaseEntryNo.Value, FTP_API, FTP_URL + "/" + Path + "/");
                //        lblMessage.Text = Message + " FTP API call successfull ..!";
                //        int varReturn = objWS_ProductionPlanning.Insert_PP_TJobEntry_RejectAndQuery(txtTransactionnumber.Text, txtChecklistRemarks.Text, hdfCaseEntryNo.Value, 0, objLogin_Information.LoginUserID, out varQueryNo, FTP_URL + "/" + Path);
                //        ajxmngr.Alert("FTP upload successful ..!");
                //        lblMessage.Text = Message + " FTP upload successful ..!";
                //        btnRejectAndQuery_Top.Visible = false;
                //        btnRejectAndQuery.Visible = false;
                //        btnApproveAndFPTUpload.Visible = false;
                //        btnApproveAndFPTUpload_Top.Visible = false;
                //    }
                //}
                //else
                //{
                //    ajxmngr.Alert("FTP Server Configuration not Found kindly contact Admin ..!");
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnApproveAndFPTUpload);
                //}
                //End File Uplaod Part     
            }
            catch (Exception EX)
            {
                ajxmngr.Alert(EX.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnApproveAndFPTUpload);
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            string varQueryNo = "";

            if (txtChecklistRemarks.Text != "")
            {
                int varReturn = objWS_ProductionPlanning.Insert_PP_TJobEntry_RejectAndQuery(txtTransactionnumber.Text, txtChecklistRemarks.Text, hdfCaseEntryNo.Value, 1, objLogin_Information.LoginUserID, out varQueryNo, "");
                ajxmngr.Alert("Reject and Query generated successfully ..!");
                btnRejectAndQuery_Top.Visible = false;
                btnRejectAndQuery.Visible = false;
                btnApproveAndFPTUpload.Visible = false;
                btnApproveAndFPTUpload_Top.Visible = false;

                if (Convert.ToBoolean(ConfigurationManager.AppSettings["FireBaseApplicable"]) == true)
                {
                    try
                    {
                        FireBaseActivity(varQueryNo, "ChatPage", "", 9005, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value));
                    }
                    catch (Exception ex)
                    {
                        ajxmngr.Alert(ex.Message);
                        //
                        throw;
                    }
                }
            }
            else
            {
                ajxmngr.Alert("Please Provide Rejection Reason ..!");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtChecklistRemarks);
                tltpRejectAndQuery.Visible = true;
                tltpRejectAndQuery.Show();
            }
        }

        public void FireBaseActivity(string varQueryNo, string varRoute, string varTransactionNo, int SSCID, int varCustomerID1)
        {
            DataSet NewQueryrRegistration_Mobile = new BL_Common.Form_Common_Method().NewQueryrRegistration_Mobile(Convert.ToString(varQueryNo), varCustomerID1, null);
            for (int j = 0; j < NewQueryrRegistration_Mobile.Tables[0].Rows.Count; j++)
            {
                if (NewQueryrRegistration_Mobile != null && NewQueryrRegistration_Mobile.Tables[0].Rows.Count != 0)
                {
                    string varQuery1 = NewQueryrRegistration_Mobile.Tables[0].Rows[0]["Query"].ToString();
                    string varImpressionNo = NewQueryrRegistration_Mobile.Tables[0].Rows[0]["ImpressionNo"].ToString();
                    string varCreatedby = NewQueryrRegistration_Mobile.Tables[0].Rows[0]["Createdby"].ToString();
                    string varQuerybyID = NewQueryrRegistration_Mobile.Tables[0].Rows[0]["CreatedbyID"].ToString();
                    varQuerybyID = varQuerybyID + "-0";
                    string varQueryDate = NewQueryrRegistration_Mobile.Tables[0].Rows[0]["QueryDate"].ToString();
                    DateTimeOffset dateOffsetValue = DateTimeOffset.Parse(varQueryDate.ToString());

                    string Message = NewQueryrRegistration_Mobile.Tables[0].Rows[0]["Message"].ToString();

                    long milliseconds = dateOffsetValue.ToUnixTimeMilliseconds();

                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                    varQuerybyID = objLogin_Information.LoginUserID + "-0";
                    string varUrl1 = "";

                    new BL_Common.Form_Common_Method().Set_Query_Firebase_Update_Message(Message, Message, "Post", varImpressionNo, Message, varQuerybyID, varCreatedby, milliseconds, null, "Text", false);

                    DataSet NewQueryrRegistration_Att = new BL_Common.Form_Common_Method().NewQueryrRegistration_Attachments(Convert.ToString(varQueryNo), null);

                    for (int i = 0; i < NewQueryrRegistration_Att.Tables[0].Rows.Count; i++)
                    {
                        string varMessageType = "Image";//NewQueryrRegistration_Att.Tables[0].Rows[0]["FileType"].ToString();
                        string varURL = NewQueryrRegistration_Att.Tables[0].Rows[i]["VirtualFilePath"].ToString();
                        string varMessage = "";
                        milliseconds = milliseconds + 1;
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Query" + i.ToString(), "Set_Query_Firebase('" + varMessage + "','" + varMessage + "','" + varImpressionNo + "','" + varMessage + "'," + milliseconds + ",'" + varMessageType + "',true,'" + objLogin_Information.LoginUserDescription + "','" + varQuerybyID + "','" + varURL + "');", true);
                    }

                    ScriptManager.RegisterStartupScript(this, this.GetType(), "NewQuery", "NewQuery_OnFirebase(" + Convert.ToInt32(NewQueryrRegistration_Mobile.Tables[0].Rows[0]["BranchID"].ToString()) + ",'" + varQuerybyID + "','" + NewQueryrRegistration_Mobile.Tables[0].Rows[0]["Doctor"].ToString() + "','" + NewQueryrRegistration_Mobile.Tables[0].Rows[0]["Patient"].ToString() + "','" + NewQueryrRegistration_Mobile.Tables[0].Rows[0]["ReferenceEntryNo"].ToString() + "','" + NewQueryrRegistration_Mobile.Tables[0].Rows[0]["Transactionnumber"].ToString() + "','" + NewQueryrRegistration_Mobile.Tables[0].Rows[0]["ImpressionNo"].ToString() + "');", true);


                    //Activity 2
                    DataSet PendingNotification_Mobile = new BL_Common.Form_Common_Method().PendingNotification_Mobile(Convert.ToString(varImpressionNo), SSCID, 0, "", null, "");
                    if (PendingNotification_Mobile != null && PendingNotification_Mobile.Tables[0].Rows.Count != 0)
                    {
                        string Languages = PendingNotification_Mobile.Tables[0].Rows[0]["AllLanguage"].ToString();
                        var French_T = "";
                        var Spenish_T = "";
                        if (Languages.Contains("fr"))
                        {
                            string French = new BL_Common.Form_Common_Method().Transalate_API("en", "fr", varQuery1.ToString());
                            French_T = JsonConvert.DeserializeXmlNode(French).InnerText;
                            French_T = French_T.Replace("\n", String.Empty);
                            French_T = French_T.Replace("\r", String.Empty);
                            French_T = French_T.Replace("\t", String.Empty);
                        }
                        else if (Languages.Contains("es"))
                        {
                            string Spenish = new BL_Common.Form_Common_Method().Transalate_API("en", "es", varQuery1.ToString());
                            Spenish_T = JsonConvert.DeserializeXmlNode(Spenish).InnerText;
                            Spenish_T = Spenish_T.Replace("\n", String.Empty);
                            Spenish_T = Spenish_T.Replace("\r", String.Empty);
                            Spenish_T = Spenish_T.Replace("\t", String.Empty);
                        }

                        for (int i = 0; i < PendingNotification_Mobile.Tables[0].Rows.Count; i++)
                        {
                            try
                            {
                                BL_Common.Message_DTP Message_DTP_new = new BL_Common.Message_DTP();
                                Message_DTP_new.ServerKey = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["ServerKey"]);
                                Message_DTP_new.To = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["PlayersID"]);
                                Message_DTP_new.Page = varRoute;
                                Message_DTP_new.Params = Convert.ToString(varQueryNo);
                                Message_DTP_new.Params1 = Convert.ToString(varImpressionNo);

                                if (PendingNotification_Mobile.Tables[0].Rows[i]["MyLanguage"].ToString() == "fr")
                                {
                                    string French = new BL_Common.Form_Common_Method().Transalate_API("en", "fr", Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["Message"].ToString()));
                                    French_T = JsonConvert.DeserializeXmlNode(French).InnerText;
                                    Message_DTP_new.Text = French_T;
                                }
                                else if (PendingNotification_Mobile.Tables[0].Rows[i]["MyLanguage"].ToString() == "es")
                                {
                                    string Spenish = new BL_Common.Form_Common_Method().Transalate_API("en", "es", Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["Message"].ToString()));
                                    Spenish_T = JsonConvert.DeserializeXmlNode(Spenish).InnerText;
                                    Message_DTP_new.Text = Spenish_T;
                                }
                                else
                                {
                                    Message_DTP_new.Text = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["Message"]);

                                }
                                Message_DTP_new.Badge = 0;
                                Message_DTP_new.Title = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["Title"]);
                                Message_DTP_new.OnlyData = false;
                                Message_DTP_new.Sound = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["Sound"]);
                                Message_DTP_new.DeviceOS = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["DeviceOS"]);
                                Message_DTP_new.URL = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["URL"]);
                                Message_DTP_new.OneSignalAppID = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["OneSignalAppID"]);
                                Message_DTP_new.RESTAPIKey = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["RESTAPIKey"]);

                                int varLoginTypeID = Convert.ToInt32(PendingNotification_Mobile.Tables[0].Rows[i]["LoginTypeID"]);
                                string varParent = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["Parent"]);
                                string varChild = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["Child"]);
                                int varBranchID = Convert.ToInt32(PendingNotification_Mobile.Tables[0].Rows[i]["BranchID"]);
                                string varDoctor = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["Doctor"]);
                                int varQuery = Convert.ToInt32(PendingNotification_Mobile.Tables[0].Rows[i]["Query"]);
                                int varPickup = Convert.ToInt32(PendingNotification_Mobile.Tables[0].Rows[i]["Pickup"]);
                                int varCase = Convert.ToInt32(PendingNotification_Mobile.Tables[0].Rows[i]["Case"]);
                                int varTotal = Convert.ToInt32(PendingNotification_Mobile.Tables[0].Rows[i]["Total"]);
                                int varUserID = Convert.ToInt32(PendingNotification_Mobile.Tables[0].Rows[i]["UserID"]);

                                ScriptManager.RegisterStartupScript(this, this.GetType(), "Badge" + i.ToString(), "Set_Badge_Count('Query','" + varChild + "'," + varPickup + "," + varQuery + "," + varCase + "," + varTotal + ");", true);
                                if (varLoginTypeID != 1)
                                {
                                    DataSet DS12 = new BL_Common.Form_Common_Method().GET_DASHBOARDNOTIFICATIONCOUNT(varUserID, 0, 0, varLoginTypeID, 1, varBranchID, null);
                                    if (DS12 != null && DS12.Tables[0].Rows.Count != 0)
                                    {
                                        for (int k = 0; k < DS12.Tables[0].Rows.Count; k++)
                                        {
                                            int varCaseSearch_BranchCount = Convert.ToInt32(DS12.Tables[0].Rows[k]["CaseSearch_BranchCount"]);
                                            int varCommunication_BranchCount = Convert.ToInt32(DS12.Tables[0].Rows[k]["Communication_BranchCount"]);
                                            int varCustomerID = Convert.ToInt32(DS12.Tables[0].Rows[k]["CustomerID"]);
                                            string varCustomerName = Convert.ToString(DS12.Tables[0].Rows[k]["CustomerName"]);

                                            ScriptManager.RegisterStartupScript(this, this.GetType(), "Office" + (i + k).ToString(), "Set_OfficeList_Count('" + varChild + "'," + varBranchID + "," + varCaseSearch_BranchCount + "," + varCommunication_BranchCount + "," + varCustomerID + ",'" + varCustomerName + "');", true);
                                        }
                                    }
                                }
                                if (Message_DTP_new.To != "" && Convert.ToBoolean(PendingNotification_Mobile.Tables[0].Rows[i]["Alert_Communication"].ToString()) == true)
                                {
                                    //<<<<<< one signal
                                    try
                                    {
                                        Message_DTP_new.Badge = varTotal;
                                        string responseLine1 = new BL_Common.Form_Common_Method().OneSignal_notification(Message_DTP_new);
                                    }
                                    catch (Exception ex)
                                    {
                                        ajxmngr.Alert(ex.Message);
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                ajxmngr.Alert(ex.Message);
                            }
                        }
                    }
                }
            }

        }

        protected void btnPrintBarcode_Click(object sender, EventArgs e)
        {

            if (txtTransactionnumber.Text.Trim() == "")
            {
                ajxmngr.Alert("Please Search job entry Before Print..");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionnumber);
                return;
            }

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            Page page = this;
            try
            {
                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                DataTable dataTable = new DataTable();

                dataTable.Columns.Add("TransactionNo_Star", typeof(string));
                dataTable.Columns.Add("Barcode", typeof(byte[]));

                DataRow workRow = dataTable.NewRow();

                workRow["TransactionNo_Star"] = txtTransactionnumber.Text.Trim();
                workRow["Barcode"] = null;


                dataTable.Rows.Add(workRow);

                SQL_MyDataSet_Detail_Information.Tables.Add(dataTable);

                int varError_Number = 0;
                if (varError_Number == 0)
                {
                    ReportDocument myReportDocument = new ReportDocument();
                    myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_RePrintBarCode.rpt"));

                    //LinearCrystal barcode = new LinearCrystal();
                    ////Barcode settings
                    //barcode.Type = BarcodeType.CODE128;
                    BarcodeLib.Barcode.Linear barcode = new BarcodeLib.Barcode.Linear();
                    barcode.Type = BarcodeLib.Barcode.BarcodeType.CODE128;
                    barcode.BarHeight = 70; //50 pixel
                    barcode.ImageFormat = System.Drawing.Imaging.ImageFormat.Png;
                    barcode.TextFont = new System.Drawing.Font("Arial", 15);
                    // barcode.bo = Color.Blue;


                    //barcode. = "Free 3 of 9 Regular";

                    foreach (DataRow dr in SQL_MyDataSet_Detail_Information.Tables[0].Rows)
                    {
                        barcode.Data = (string)dr["TransactionNo_Star"];
                        byte[] imageData = barcode.drawBarcodeAsBytes();
                        dr["Barcode"] = imageData;
                    }
                    //////////////////////////                    

                    myReportDocument.SetDataSource(SQL_MyDataSet_Detail_Information.Tables[0]);
                    myReportDocument = BL_Common.Common_Report.Set_Common_Report_Activity(Session, myReportDocument);


                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer1", "Open_Report_Viewer1(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_GenerateBarcodeForImpression + ");", true);
                    // CreatePNRFile();
                }
                else
                {
                    //$$$ If Unique Key Violation 
                    if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                    {
                    }
                    //$$$ If Other than Unique Key Violation 
                    else
                    {
                    }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }

        protected void dtsDueTime_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dtsDueTime, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_TimePart);
        }

        protected void chkIsProductPriceChange_CheckedChanged(object sender, EventArgs e)
        {

            decimal varPrice = 0;
            decimal varRefCustPrice = 0;
            try
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (ViewState["PP_TJobEntryProductDetail_DataSet"] as DataSet);


                if (SQL_MyDataSet_Detail_Information != null && SQL_MyDataSet_Detail_Information.Tables.Count > 0 && SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
                {

                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                    {
                        int productID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[i][pconst_grdTeethNumberFreshInformation_ProductID]);
                        hdfProductID.Value = Convert.ToString(productID);
                        varPrice = GetPriceListRate();
                        varRefCustPrice = GeRefCustPriceListRate();
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[i][pconst_grdTeethNumberFreshInformation_PriceListPrice] = varPrice;
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[i][pconst_grdTeethNumberFreshInformation_Price] = varPrice;
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[i][pconst_grdTeethNumberFreshInformation_PriceAfterDiscount] = varPrice;
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[i][pconst_grdTeethNumberFreshInformation_RefPrice] = varRefCustPrice;
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobEntryDetail].Rows[i][pconst_grdTeethNumberFreshInformation_RefPriceListPrice] = varRefCustPrice;
                    }

                    SQL_MyDataSet_Detail_Information.AcceptChanges();
                    ViewState["PP_TJobEntryProductDetail_DataSet"] = SQL_MyDataSet_Detail_Information;

                    grdTeethNumberFreshInformation.DataSource = (ViewState["PP_TJobEntryProductDetail_DataSet"] as DataSet).Copy();
                    grdTeethNumberFreshInformation.DataBind();
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }

        }

    }
}