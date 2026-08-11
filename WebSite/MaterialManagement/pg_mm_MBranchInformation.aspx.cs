using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using Telerik.Web.UI.Grid;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using AjaxControlToolkit;

namespace DentaSoft.MaterialManagement
{
    public partial class pg_mm_MBranchInformation : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_MM_msupplier_branch_info = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;
        int pvarDataSet_RowCounter;
        const byte pconstDataSet_Table_MM_MBranchInformation = 0;
        const byte pconstDataSet_Table_MM_MBranchInformation_Detail_DataSet = 0;

        const string pconst_grdQualityManagementInformation_Edit = "Edit";
        const string pconst_grdQualityManagementInformation_Delete = "Delete";
        const string pconst_grdQualityManagementInformation_SupplierBranchQualityTypeID = "SupplierBranchQualityTypeID";
        const string pconst_grdQualityManagementInformation_SupplierBranchID = "SupplierBranchID";
        const string pconst_grdQualityManagementInformation_QualityTypeUserDefineTypeID = "QualityTypeUserDefineTypeID#";
        const string pconst_grdQualityManagementInformation_QualityTypeUserDefineTypeCode = "QualityTypeUserDefineTypeCode@";
        const string pconst_grdQualityManagementInformation_QualityTypeUserDefineType = "QualityTypeUserDefineType$";
        const string pconst_grdQualityManagementInformation_ValidityDate = "ValidityDate";
        const string pconst_grdQualityManagementInformation_Remark = "Remark";
        const string pconst_grdQualityManagementInformation_Language = "Language";
        const string pconst_grdQualityManagementInformation_Remark1 = "Remark1";
        const string pconst_grdQualityManagementInformation_Createdby = "Createdby";
        const string pconst_grdQualityManagementInformation_CreationDate = "CreationDate";
        const string pconst_grdQualityManagementInformation_ModifyBy = "ModifyBy";
        const string pconst_grdQualityManagementInformation_ModificationDate = "ModificationDate";
        const string pconst_grdQualityManagementInformation_ValidityDate_TextBoxID = "txtValidityDate";
        const string pconst_grdQualityManagementInformation_ValidityDate_CalendarID = "calValidityDate";

        const int pconst_grdQualityManagementInformation_ColIndex_Edit = 0;
        const int pconst_grdQualityManagementInformation_ColIndex_Delete = 1;
        const int pconst_grdQualityManagementInformation_ColIndex_SupplierBranchQualityTypeID = 2;
        const int pconst_grdQualityManagementInformation_ColIndex_SupplierBranchID = 3;
        const int pconst_grdQualityManagementInformation_ColIndex_QualityTypeUserDefineTypeID = 4;
        const int pconst_grdQualityManagementInformation_ColIndex_QualityTypeUserDefineTypeCode = 5;
        const int pconst_grdQualityManagementInformation_ColIndex_QualityTypeUserDefineType = 6;
        const int pconst_grdQualityManagementInformation_ColIndex_ValidityDate = 7;
        const int pconst_grdQualityManagementInformation_ColIndex_Remark = 8;
        const int pconst_grdQualityManagementInformation_ColIndex_Language = 9;
        const int pconst_grdQualityManagementInformation_ColIndex_Remark1 = 10;
        const int pconst_grdQualityManagementInformation_ColIndex_Createdby = 11;
        const int pconst_grdQualityManagementInformation_ColIndex_CreationDate = 12;
        const int pconst_grdQualityManagementInformation_ColIndex_ModifyBy = 13;
        const int pconst_grdQualityManagementInformation_ColIndex_ModificationDate = 14;

        //*** Address Contact Grid
        const string pconst_grd_Code = "Code";
        const string pconst_grd_Attribute = "Attribute";
        const string pconst_grd_Attribute1 = "Attribute1";
        const string pconst_grd_Description = "Description";
        const string pconst_grd_OtherLanguage = "Language";
        const string pconst_grd_Description1 = "Description1";
        const string pconst_grd_AttributeID = "AttributeID";
        const string pconst_grd_ValidRange = "ValidRange";
        const string pconst_grd_AttributeFormatTypeID = "AttributeFormatTypeID";
        const string pconst_grd_InfoTypeID = "InfoTypeID";
        const string pconst_grd_Compulsory = "Compulsory";
        const string pconst_grd_AttributeValidRangeID = "AttributeValidRangeID";
        const string pconst_grd_ClassManagementID = "ClassManagementID";
        const string pconst_grd_ClassAttributeID = "ClassAttributeID";

        const int pconst_grd_ColIndex_Code = 0;
        const int pconst_grd_ColIndex_Attribute = 1;
        const int pconst_grd_ColIndex_Attribute1 = 2;
        const int pconst_grd_ColIndex_Description = 3;
        const int pconst_grd_ColIndex_OtherLanguage = 4;
        const int pconst_grd_ColIndex_Description1 = 5;
        const int pconst_grd_ColIndex_AttributeID = 6;
        const int pconst_grd_ColIndex_ValidRange = 7;
        const int pconst_grd_ColIndex_AttributeFormatTypeID = 8;
        const int pconst_grd_ColIndex_InfoTypeID = 9;
        const int pconst_grd_ColIndex_Compulsory = 10;
        const int pconst_grd_ColIndex_AttributeValidRangeID = 11;
        const int pconst_grd_ColIndex_ClassManagementID = 12;
        const int pconst_grd_ColIndex_ClassAttributeID = 13;
        //*** Address Contact Grid

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                ////*** Screen wise changes
                //rqfvSupplierCode.ErrorMessage = ((DataSet)Session["MM_MSupplier_Branch_Info_Screen_Initial_Information_Session"]).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                //rqfvBranchCode.ErrorMessage = ((DataSet)Session["MM_MSupplier_Branch_Info_Screen_Initial_Information_Session"]).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                //rqfvBranchDescription.ErrorMessage = ((DataSet)Session["MM_MSupplier_Branch_Info_Screen_Initial_Information_Session"]).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                //*** Screen wise changes
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                //BL_Common.Form_Common_Method.Set_Operation_Button(ajxmngr, (Session["MM_msupplier_branch_info_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["MM_msupplier_branch_info_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, true);
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["MM_msupplier_branch_info_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["MM_msupplier_branch_info_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                //BL_Common.Form_Common_Method.Set_Operation_Button(ajxmngr,(Session["MM_msupplier_branch_info_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["MM_msupplier_branch_info_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton_Top, true);
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["MM_MSupplier_Branch_Info_DataSet"] == null ? null : (Session["MM_MSupplier_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_msupplier_branch_info]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
                //BL_Common.Form_Common_Method.Set_Navigate_Button((Session["MM_MSupplier_Branch_Info_DataSet"] == null ? null : (Session["MM_MSupplier_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_msupplier_branch_info]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton_Top);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }
        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            try
            {
                //*** Screen wise changes
                ViewState["BranchID"] = 0;
                hdfBranchID.Value = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtContactperson.Text = "";
                txtBranchDescription.Text.Trim();
                txtParticular.Text = "";
                txtCode.Text = "";
                txtBranchDescription.Text = "";
                txtAddressClassDescription.Text = "";
                txtContactClassDescription.Text = "";
                txtSupplierCode.Enabled = true;
                imgbtnSupplierCode.Enabled = true;
                chkIsheadoffice.Checked = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);

                //*** Screen wise changes
                Session[BL_Common.Common.Const_Languagewise_Data_Session + BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info] = null;
                Session["MM_MSupplier_Branch_Info_DataAdapter"] = null;
                Session["MM_MSupplier_Branch_Info_DataSet"] = null;

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Fill_Combo();
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["BranchID"]), false);
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info)] = null;
                

                Set_Grid_Value_From_DataSet_For_ClassInformation();
                Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info)] = null;
                Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info_QualityType) + BL_Common.Common.Const_Zero_Value_In_String_DataType] = null;
                

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";
                //lblRecord_Top.Text = "";
                //txtRecord_Top.Text = "";

                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBranchDescription);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString()); throw ex;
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
                Sql_MyDataSet = (Session["MM_MSupplier_Branch_Info_DataSet"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_msupplier_branch_info].Rows[pvarDataSet_RowCounter]["SupplierID"] = hdfSupplierID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_msupplier_branch_info].Rows[pvarDataSet_RowCounter]["SupplierCode"] = txtSupplierCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_msupplier_branch_info].Rows[pvarDataSet_RowCounter]["Supplier"] = txtSupplier.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_msupplier_branch_info].Rows[pvarDataSet_RowCounter]["SupplierBranchID"] = Convert.ToInt32(hdfBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBranchID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_msupplier_branch_info].Rows[pvarDataSet_RowCounter]["Code"] = txtCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_msupplier_branch_info].Rows[pvarDataSet_RowCounter]["Description"] = txtBranchDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_msupplier_branch_info].Rows[pvarDataSet_RowCounter]["ContactPerson"] = txtContactperson.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_msupplier_branch_info].Rows[pvarDataSet_RowCounter]["IsHeadOffice"] = chkIsheadoffice.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_msupplier_branch_info].Rows[pvarDataSet_RowCounter]["Remark"] = txtParticular.Text.Trim();

                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["MM_MSupplier_Branch_Info_DataSet"] = Sql_MyDataSet;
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_msupplier_branch_info].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                varReturnVal = false;
            }
            return varReturnVal;
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            try
            {
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                ViewState["BranchID"] = (Session["MM_MSupplier_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_msupplier_branch_info].Rows[pvarDataSet_RowCounter]["SupplierBranchID"];
                hdfBranchID.Value = (Session["MM_MSupplier_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_msupplier_branch_info].Rows[pvarDataSet_RowCounter]["SupplierBranchID"].ToString();
                hdfSupplierID.Value = (Session["MM_MSupplier_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_msupplier_branch_info].Rows[pvarDataSet_RowCounter]["SupplierID"].ToString();
                txtSupplierCode.Text = (Session["MM_MSupplier_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_msupplier_branch_info].Rows[pvarDataSet_RowCounter]["SupplierCode"].ToString();
                txtSupplier.Text = (Session["MM_MSupplier_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_msupplier_branch_info].Rows[pvarDataSet_RowCounter]["Supplier"].ToString();
                txtCode.Text = (Session["MM_MSupplier_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_msupplier_branch_info].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                txtBranchDescription.Text = (Session["MM_MSupplier_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_msupplier_branch_info].Rows[pvarDataSet_RowCounter]["Description"].ToString();
                txtContactperson.Text = (Session["MM_MSupplier_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_msupplier_branch_info].Rows[pvarDataSet_RowCounter]["ContactPerson"].ToString();
                if (Convert.ToBoolean((Session["MM_MSupplier_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_msupplier_branch_info].Rows[pvarDataSet_RowCounter]["IsHeadOffice"]) == true)
                {
                    chkIsheadoffice.Checked = true;
                }
                else
                {
                    chkIsheadoffice.Checked = false;
                }
                txtParticular.Text = (Session["MM_MSupplier_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_msupplier_branch_info].Rows[pvarDataSet_RowCounter]["Remark"].ToString();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);

                Fill_Combo();
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["BranchID"]), false);
                Set_Grid_Value_From_DataSet_For_ClassInformation();

                BL_Common.Common_Admin_ClassDetailInformation.Deselect_For_Repeated_Infosubtype(cmbAddress);
                BL_Common.Common_Admin_ClassDetailInformation.Deselect_For_Repeated_Infosubtype(cmbContact);
                BL_Common.Common_Admin_ClassDetailInformation.Deselect_For_Repeated_Infosubtype(cmbTax);


                
                Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info)] = null;
                Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info_QualityType) + BL_Common.Common.Const_Zero_Value_In_String_DataType] = null;
                

                lblCreatedBy.Text = (Session["MM_MSupplier_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_msupplier_branch_info].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Session["MM_MSupplier_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_msupplier_branch_info].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModifyBy.Text = (Session["MM_MSupplier_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_msupplier_branch_info].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Session["MM_MSupplier_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_msupplier_branch_info].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());

                txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Session["MM_MSupplier_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_msupplier_branch_info].Rows.Count.ToString());

                //////txtRecord_Top.Text = (pvarDataSet_RowCounter + 1).ToString();
                //////lblRecord_Top.Text = (Session["MM_MSupplier_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_msupplier_branch_info].Rows.Count.ToString();

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button btn)
        {
            DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
            SQL_MyScreenInitialInformation_DataSet = (Session["MM_MSupplier_Branch_Info_Screen_Initial_Information_Session"] as DataSet);


            if (btn == BL_Common.Common.Enum_Operation_Button.Delete)
            {
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                int varReturnValue = 0;
                varReturnValue = objWS_MaterialManagement.MM_MSupplierBranch_SavingValidations(Convert.ToInt32(ViewState["BranchID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["BranchID"]));

                switch (varReturnValue)
                {
                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six:
                        {
                            ajxmngr.Alert((Session["MM_MSupplier_Branch_Info_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                }
            }

            if (txtSupplierCode.Text == "")
            {
                ajxmngr.Alert(((DataSet)Session["MM_MSupplier_Branch_Info_Screen_Initial_Information_Session"]).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                rdtabBranchInformation.SelectedIndex = 0;
                rdmulpageBranchInformation.SelectedIndex = 0;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            if (SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows.Count != 0)
            {
                if (((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtype"] == true) && ((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtypeIsDefault"] == true))
                {
                    if (txtCode.Text == "")
                    {
                        ajxmngr.Alert(((DataSet)Session["MM_MSupplier_Branch_Info_Screen_Initial_Information_Session"]).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                        rdtabBranchInformation.SelectedIndex = 0;
                        rdmulpageBranchInformation.SelectedIndex = 0;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    else
                    {
                        rdtabBranchInformation.SelectedIndex = 0;
                        rdmulpageBranchInformation.SelectedIndex = 0;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBranchDescription);
                    }
                }
            }

            if (txtBranchDescription.Text == "")
            {
                ajxmngr.Alert(((DataSet)Session["MM_MSupplier_Branch_Info_Screen_Initial_Information_Session"]).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                rdtabBranchInformation.SelectedIndex = 0;
                rdmulpageBranchInformation.SelectedIndex = 0;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBranchDescription);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }

            if (objWS_MaterialManagement.MM_MSupplier_Branch_Info_Check_For_HeadOffice_Exists(Convert.ToInt32(hdfSupplierID.Value), Convert.ToInt32(ViewState["BranchID"])) && chkIsheadoffice.Checked == true)
            {
                ajxmngr.Alert((Session["MM_MSupplier_Branch_Info_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkIsheadoffice);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }

            if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdQualityManagementInformation, false) == false)
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            //if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["MM_MBranchInformation_Detail_DataSet"] as DataSet).Tables[0], pconst_grdQualityManagementInformation_QualityTypeUserDefineTypeID, pconst_grdQualityManagementInformation_Delete, false) == false)
            //{
            //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
            //    rdtabBranchInformation.SelectedIndex = 1;
            //    rdmulpageBranchInformation.SelectedIndex = 1;
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdQualityManagementInformation);
            //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //}

            //DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info)] as DataSet);
            //if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Material_Management), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info), Convert.ToInt32(ViewState["BranchID"]), 0, 0) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
            //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //}
            Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info)] = null;


            if (Check_And_Update_Address_Contact_Information(BL_Common.Common.Enum_Auto_admin_infotype.All, true) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }

            //if (BL_Common.Common_Admin_ClassDetailInformation.Address_Contact_Validation(Session, ajxmngr, (Session["MM_MBranchInformation_InfoType_DataSet"] as DataSet), BL_Common.Common.Enum_Auto_admin_infotype.Address, cmbAddress, txtAddressClassDescription, grdAddressInformation, rdtabDetailInformation, rdmulpageDetailInformation) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            //{
            //    ViewState["Edit_Address_GridRow"] = true;
            //    ViewState["Set_Address_Grid_ControlWise_Information"] = true;

            //    ViewState["Address_SelectedIndex"] = cmbAddress.SelectedIndex;
            //    ViewState["Address_Class_ID"] = cmbAddress.SelectedValue;
            //   // ViewState["Address_SelectedIndex_Deactivate"] = (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("hdfDeactivate") as HiddenField).Value;

            //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //}

            if (BL_Common.Common_Admin_ClassDetailInformation.Address_Contact_Validation(Session, ajxmngr, (Session["MM_MBranchInformation_InfoType_DataSet"] as DataSet), BL_Common.Common.Enum_Auto_admin_infotype.Contact, cmbContact, txtContactClassDescription, grdContactInformation, rdtabDetailInformation, rdmulpageDetailInformation) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ViewState["Edit_Contact_GridRow"] = true;
                ViewState["Set_Contact_Grid_ControlWise_Information"] = true;

                ViewState["Contact_SelectedIndex"] = cmbContact.SelectedIndex;
                ViewState["Contact_Class_ID"] = cmbContact.SelectedValue;
               // ViewState["Contact_SelectedIndex_Deactivate"] = (cmbContact.Items[cmbContact.SelectedIndex].FindControl("hdfDeactivate") as HiddenField).Value;

                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            if (BL_Common.Common_Admin_ClassDetailInformation.Address_Contact_Validation(Session, ajxmngr, (Session["MM_MBranchInformation_InfoType_DataSet"] as DataSet), BL_Common.Common.Enum_Auto_admin_infotype.Tax, cmbTax, txtTaxClassDescription, grdTaxInformation, rdtabDetailInformation, rdmulpageDetailInformation) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ViewState["Edit_Tax_GridRow"] = true;
                ViewState["Set_Tax_Grid_ControlWise_Information"] = true;

                ViewState["Tax_SelectedIndex"] = cmbTax.SelectedIndex;
                ViewState["Tax_Class_ID"] = cmbTax.SelectedValue;
                //ViewState["Tax_SelectedIndex_Deactivate"] = (cmbTax.Items[cmbTax.SelectedIndex].FindControl("hdfDeactivate") as HiddenField).Value;

                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }

            //if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdQualityManagementInformation, (Session["MM_MBranchInformation_Detail_DataSet"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdQualityManagementInformation_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdQualityManagementInformation_ColIndex_QualityTypeUserDefineTypeID) == false)
            //{
            //    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
            //    pgvQualityManagementInformation.Focus();
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdQualityManagementInformation);
            //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //}




            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["MM_MBranchInformation_Detail_DataSet"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_MBranchInformation_Detail_DataSet].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_MBranchInformation_Detail_DataSet].Rows[e.Item.ItemIndex];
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
                                DataSet_Row[pconst_grdQualityManagementInformation_Delete] = false;
                                DataSet_Row[pconst_grdQualityManagementInformation_ColIndex_SupplierBranchQualityTypeID] = 0;
                                //DataSet_Row[pconst_grdQualityManagementInformation_SerialNo] = grdQualityManagementInformation.Items.Count + 1;
                                //ViewState["pconst_grdQualityManagementInformation_DetailSerialNo"] = grdQualityManagementInformation.Items.Count + 1;
                                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_MBranchInformation_Detail_DataSet].Rows.Add(DataSet_Row);

                                Session["MM_MBranchInformation_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdQualityManagementInformation_Edit] = true;
                                Session["MM_MBranchInformation_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdQualityManagementInformation.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["MM_MBranchInformation_Detail_DataSet"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdQualityManagementInformation_Delete] = !Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdQualityManagementInformation_Delete]);
                    Session["MM_MBranchInformation_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseRequestNumber);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            try
            {
                if (varColumnUniqueName == pconst_grdQualityManagementInformation_QualityTypeUserDefineTypeID)
                {
                    ajxmngr.Alert((Session["MM_MSupplier_Branch_Info_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdQualityManagementInformation, varItemIndex, pconst_grdQualityManagementInformation_QualityTypeUserDefineTypeCode, false);
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
        }

        //protected void Set_MultiLanguage_Attribute()
        //{
        //    btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info) + ",'" + ViewState["BranchID"].ToString() + "',0,0,true,'')");
        //}

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Material_Management) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info) + ",'" + ViewState["BranchID"].ToString() + "','" + 0.ToString() + "',0,true," + 0 + ")", true);
        }

        //Search_Component
        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False",null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info, txtCode, txtCode.ID, imgbtnBranch.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtSupplierCode, txtSupplierCode.ID, imgbtnSupplierCode.ID, "", 0, "");
        }

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(int varSupplierBranchID, bool varFromClearScreen)
        {
            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdQualityManagementInformation);
                if (Search_Detail_Information(varSupplierBranchID, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdQualityManagementInformation.DataSource = (DataSet)Session["MM_MBranchInformation_Detail_DataSet"];
                    grdQualityManagementInformation.DataBind();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varSupplierBranchID, bool varFromClearScreen)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (varFromClearScreen == true && varSupplierBranchID == 0)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdQualityManagementInformation);
                    Session["MM_MBranchInformation_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                    Session["MM_MBranchInformation_Detail_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varFromClearScreen == false && varSupplierBranchID == 0)
                {
                    (Session["MM_MBranchInformation_Detail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                    Session["MM_MBranchInformation_Detail_DataSet_Original"] = (Session["MM_MBranchInformation_Detail_DataSet"] as DataSet).Copy();
                }
                else
                {
                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_MaterialManagement.MM_MSupplier_Branch_Info_Search_Detail_Information(0, varSupplierBranchID);

                    Session["MM_MBranchInformation_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                    Session["MM_MBranchInformation_Detail_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

            ArrayList varControlArrayList = new ArrayList();

            if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
            {
                string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
                if (varSearchComponent.Length > 1)
                {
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
                                BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info);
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
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                                                    }
                                                }
                                            }
                                            break;

                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info:
                                            {
                                                if (varSearchComponent[2].ToString() == txtCode.ID.ToString())
                                                {
                                                    varControlArrayList.Add(hdfBranchID);
                                                    varControlArrayList.Add(txtCode);
                                                    varControlArrayList.Add(txtBranchDescription);


                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                    if (txtCode.Text != "" && txtBranchDescription.Text != "")
                                                    {
                                                        ViewState["Search_From_TextChange"] = true;
                                                        btnSearch_Click(sender, e);
                                                    }
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                                                }
                                            }
                                            break;

                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype:
                                            {
                                                if (hdfSearchComponent.Value != "")
                                                {
                                                    if (varSearchComponent_Grid[2] == grdQualityManagementInformation.ID)
                                                    {
                                                        GridItemEventArgs e1 = (GridItemEventArgs)Session["grdQualityManagementInformation_Row"];
                                                        if (varSearchComponent[2].ToString() == pconst_grdQualityManagementInformation_QualityTypeUserDefineTypeCode)
                                                        {
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdQualityManagementInformation_QualityTypeUserDefineTypeID].Controls[0] as RadNumericTextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdQualityManagementInformation_QualityTypeUserDefineTypeCode].Controls[0] as TextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdQualityManagementInformation_QualityTypeUserDefineType].Controls[0] as TextBox);

                                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                            if (((e1.Item as GridEditableItem)[pconst_grdQualityManagementInformation_QualityTypeUserDefineTypeID].Controls[0] as RadNumericTextBox).Text == "")
                                                            {
                                                                if (objLogin_Information.MultiLanguageSupported == true)
                                                                {
                                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdQualityManagementInformation_QualityTypeUserDefineTypeCode].Controls[0] as TextBox);
                                                                }
                                                                else
                                                                {

                                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdQualityManagementInformation_QualityTypeUserDefineType].Controls[0] as TextBox);
                                                                }
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdQualityManagementInformation_ValidityDate].FindControl("txtValidityDate") as TextBox);
                                                            }
                                                        }
                                                        Session["AccountDefinationInformationCommon"] = null;
                                                        hdfSearchComponent.Value = "";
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
        }

        protected void txtCode_TextChanged(object sender, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["ImageButtonClicked"]) == true)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info, txtCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCode.ID, out My_DataRow,
                Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), 0, txtCode.Text, BL_Common.Common.Enum_SituationID.One);
                ViewState["ImageButtonClicked"] = false;
                if (My_DataRow["Code"].ToString() != "")
                {
                    txtCode.Text = My_DataRow["Code"].ToString();
                    txtBranchDescription.Text = My_DataRow["Description"].ToString();
                    ViewState["Search_From_TextChange"] = true;
                    btnSearch_Click(sender, e);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBranchDescription);
                }
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            if (!Page.IsPostBack)
            {
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                try
                {
                    ViewState["SupplierID"] = Convert.ToInt32(Request.QueryString["ModuleID"]);
                    hdfSupplierID.Value = ViewState["SupplierID"].ToString();
                    txtSupplierCode.Text = Server.UrlDecode(Request.QueryString["Code"].ToString());
                    txtSupplier.Text = Server.UrlDecode(Request.QueryString["Description"].ToString());
                    //*** Screen wise changes for softwaresubcomponent

                    SQL_MyScreenInitialInformation_DataSet = objWS_MaterialManagement.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info);
                    Session["MM_MSupplier_Branch_Info_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info, HyperLinkScreen_Help);

                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                    if (SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows.Count != 0)
                    {
                        if (((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtype"] == false) && ((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtypeIsDefault"] == false))
                        {
                            //rqfvBranchCode.Enabled = false;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBranchDescription);
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                        }
                        
                    }

                    Fill_Combo();
                //  BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmMBrachInformation);

                    //BL_Common.Form_Common_Method.InsertPageContolLableInMultiLanguage(frmMBrachInformation, 5098, 2, "A", "Metacube", "Common_i18N", 0);

                    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.LoginLanguageID == (byte)BL_Common.Common.Enum_Auto_Common_Language.English))
                    {
                        grdQualityManagementInformation.Columns[pconst_grdQualityManagementInformation_ColIndex_Remark1].Visible = false;
                        grdQualityManagementInformation.Columns[pconst_grdQualityManagementInformation_ColIndex_Language].Visible = true;
                    }
                    else
                    {
                        grdQualityManagementInformation.Columns[pconst_grdQualityManagementInformation_ColIndex_Remark1].Visible = true;
                        grdQualityManagementInformation.Columns[pconst_grdQualityManagementInformation_ColIndex_Language].Visible = false;
                    }

                    ViewState["BranchID"] = 0;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdQualityManagementInformation, null);
                    Set_Validator_Error_Message();
                    Set_Operation_Button();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    
                    //*** Address Contact Grid
                    ViewState["Set_Edit_Delete_Column"] = true;
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["BranchID"]), true);

                    Set_Grid_Value_From_DataSet_For_ClassInformation();

                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.LoginLanguageID == objLogin_Information.OrganizationLanguageID)
                    {
                        grdAddressInformation.Columns[pconst_grd_ColIndex_Attribute1].Visible = false;
                        grdAddressInformation.Columns[pconst_grd_ColIndex_Description1].Visible = false;
                        grdAddressInformation.Columns[pconst_grd_ColIndex_OtherLanguage].Visible = true;

                        grdContactInformation.Columns[pconst_grd_ColIndex_Attribute1].Visible = false;
                        grdContactInformation.Columns[pconst_grd_ColIndex_Description1].Visible = false;
                        grdContactInformation.Columns[pconst_grd_ColIndex_OtherLanguage].Visible = true;

                        grdTaxInformation.Columns[pconst_grd_ColIndex_Attribute1].Visible = false;
                        grdTaxInformation.Columns[pconst_grd_ColIndex_Description1].Visible = false;
                        grdTaxInformation.Columns[pconst_grd_ColIndex_OtherLanguage].Visible = true;
                    }
                    if (objLogin_Information.MultiLanguageSupported == false)
                    {
                        grdAddressInformation.Columns[pconst_grd_ColIndex_Code].Visible = false;
                        grdAddressInformation.Columns[pconst_grd_ColIndex_Attribute1].Visible = false;
                        grdAddressInformation.Columns[pconst_grd_ColIndex_Description1].Visible = false;

                        grdContactInformation.Columns[pconst_grd_ColIndex_Code].Visible = false;
                        grdContactInformation.Columns[pconst_grd_ColIndex_Attribute1].Visible = false;
                        grdContactInformation.Columns[pconst_grd_ColIndex_Description1].Visible = false;

                        grdTaxInformation.Columns[pconst_grd_ColIndex_Code].Visible = false;
                        grdTaxInformation.Columns[pconst_grd_ColIndex_Attribute1].Visible = false;
                        grdTaxInformation.Columns[pconst_grd_ColIndex_Description1].Visible = false;
                    }


                    //grdTaxInformation.Columns[pconst_grd_ColIndex_Attribute1].Visible = false;
                    //grdTaxInformation.Columns[pconst_grd_ColIndex_Description1].Visible = false;
                    //grdTaxInformation.Columns[pconst_grd_ColIndex_OtherLanguage].Visible = true;

                   
                    btnSearch_Click(sender, e);
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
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

        #region Fill_Combo

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true)
            {
               // BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAddress, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info, Convert.ToInt32(ViewState["BranchID"]), 0, false, true, false, true);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAddress, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info, objLogin_Information.LoginLanguageID, Convert.ToInt32(ViewState["BranchID"]), 0, false, true, false, true);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbContact, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Contact, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info, objLogin_Information.LoginLanguageID, Convert.ToInt32(ViewState["BranchID"]), 0, false, true, false, true);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbTax, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Tax, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info, objLogin_Information.LoginLanguageID, Convert.ToInt32(ViewState["BranchID"]), 0, false, true, false, true);
            }
            else
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAddress, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info, 0, 0, false, false, false, true);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbContact, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Contact, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info, 0, 0, false, false, false, true);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbTax, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Tax, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info, 0, 0, false, false, false, true);
            }
            ViewState["Address_Class_ID"] = cmbAddress.SelectedValue;
        }

        #endregion

        protected void imgbtnSupplier_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSupplierCode_TextChanged(sender, e);
        }

        protected void imgbtnBranch_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCode_TextChanged(sender, e);
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                //if (Check_And_Update_Address_Contact_Information(BL_Common.Common.Enum_Auto_admin_infotype.All) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                    string varBranchCode = "";
                    int varError_Number = 0;

                    try
                    {
                        if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        {
                            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                            //$$$ If Screen is in edit mode then update record
                            if ((bool)ViewState["ScreenInEditMode"] == true)
                            {
                                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                                //*** Screen wise changes for parameters
                                varError_Number = objWS_MaterialManagement.MM_MSupplier_Branch_Info_Update(
                                Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value),
                                Convert.ToInt32(hdfBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBranchID.Value),
                                txtCode.Text.Trim(),
                                txtBranchDescription.Text.Trim(),
                                txtContactperson.Text.Trim(), chkIsheadoffice.Checked, txtParticular.Text.Trim(),
                                (Session["MM_MBranchInformation_Detail_DataSet"] as DataSet),
                                (DataSet)Session["MM_MBranchInformation_Infotype_DataSet"], (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info)] as DataSet), ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info)] as DataSet).Copy()),
                                ((Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info_QualityType) + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent_Functions.None)] as DataSet) == null ? null : ((Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info_QualityType) + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent_Functions.None)] as DataSet))));

                                //$$$ If update into database is sucessful
                                if (varError_Number == 0)
                                {
                                    //$$$ If insert into dataset is sucessful
                                    if (Update_Into_DataSet() == true)
                                    {
                                        Set_Control_Value_From_DataSet();
                                        //Set_Grid_Value_From_DataSet_For_ClassInformation();                                          
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                    }
                                    //$$$ If update into dataset is not sucessful
                                    else
                                    {
                                        Clear_Page_Control();
                                        Set_Operation_Button();
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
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
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                                }
                            }

                            //$$$ If Screen is in insert mode then insert record
                            else
                            {
                                //*** Screen wise changes for parameters
                                varError_Number = objWS_MaterialManagement.MM_MSupplier_Branch_Info_Insert(
                                Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value),
                                txtCode.Text.Trim(),
                                txtBranchDescription.Text.Trim(),
                                txtContactperson.Text.Trim(),
                                chkIsheadoffice.Checked,
                                txtParticular.Text.Trim(),
                                out varBranchCode,
                                (Session["MM_MBranchInformation_Detail_DataSet"] as DataSet),
                                (DataSet)Session["MM_MBranchInformation_Infotype_DataSet"],
                                (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info)] as DataSet),
                                ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info)] as DataSet).Copy()),
                                ((Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info_QualityType) + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent_Functions.None)] as DataSet) == null ? null : ((Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info_QualityType) + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent_Functions.None)] as DataSet))));

                                //$$$ If insert into database is sucessful
                                if (varError_Number == 0)
                                {
                                    Clear_Page_Control();
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + varBranchCode;
                                }
                                //$$$ If insert into database is not sucessfull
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
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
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
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                    }
                    finally
                    {
                        objWS_MaterialManagement = null;
                    }
                }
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
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                    int varError_Number = 0;

                    DataSet Sql_MyDataSet = new DataSet();

                    try
                    {
                        Sql_MyDataSet = (Session["MM_MSupplier_Branch_Info_DataSet"] as DataSet);
                        int varTotalCount = (Session["MM_MSupplier_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_msupplier_branch_info].Rows.Count;
                        int varDeletedSupplierID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_msupplier_branch_info].Rows[(int)ViewState["DataSet_RowCounter"]]["SupplierID"]);
                        byte varBranchID = Convert.ToByte(hdfBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBranchID.Value);
                        //$$$ If delete from dataset is successful
                        if (Delete_From_DataSet(Sql_MyDataSet))
                        {
                            //*** Screen wise changes for parameter
                            varError_Number = objWS_MaterialManagement.MM_MSupplier_Branch_Info_Delete(varDeletedSupplierID, varBranchID);

                            //$$$ If delete from database is successful
                            if (varError_Number == 0)
                            {
                                Sql_MyDataSet.AcceptChanges();
                                Session["MM_MSupplier_Branch_Info_DataSet"] = Sql_MyDataSet;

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
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                            }
                        }
                        //$$$ If delete from dataset is not successful
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                        }
                    }
                    catch
                    {
                        Sql_MyDataSet.RejectChanges();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                    }
                    finally
                    {
                        objWS_MaterialManagement = null;
                        Sql_MyDataSet = null;
                    }
                }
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
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["MM_MSupplier_Branch_Info_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_MM_msupplier_branch_info].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["MM_MSupplier_Branch_Info_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_MM_msupplier_branch_info].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                    }
                }
                //$$$ If Screen in insert mode
                else
                {
                    Clear_Page_Control();
                    Set_Operation_Button();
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

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            //if (Page.IsPostBack)
            //{
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                DataSet Sql_MyDataSet = new DataSet();
                BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

                try
                {
                    if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                    {
                        SearchResult = objWS_MaterialManagement.MM_MSupplier_Branch_Info_Search(0,0,
                             txtCode.Text.Trim(), txtBranchDescription.Text.Trim(), false, false, out Sql_MyDataSet, out SQL_MyDataAdapter);
                        ViewState["Search_From_TextChange"] = false;
                    }
                    else
                    {
                        SearchResult = objWS_MaterialManagement.MM_MSupplier_Branch_Info_Search(Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), Convert.ToByte(hdfBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBranchID.Value),
                        txtCode.Text.Trim(), txtBranchDescription.Text.Trim(), true, chkIsheadoffice.Checked, out Sql_MyDataSet, out SQL_MyDataAdapter);
                    }

                    //$$$ If in search system found records
                    if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        Session["MM_MSupplier_Branch_Info_DataSet"] = Sql_MyDataSet;
                        Session["MM_MSupplier_Branch_Info_DataAdapter"] = SQL_MyDataAdapter;

                        ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        ViewState["ScreenInEditMode"] = true;

                        ViewState["CheckForUpdate_Address"] = true;

                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();
                        txtSupplierCode.Enabled = false;
                        imgbtnSupplierCode.Enabled = false;

                        lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_msupplier_branch_info].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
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
                }
                finally
                {
                    objWS_MaterialManagement = null;
                    Sql_MyDataSet = null;
                    SQL_MyDataAdapter = null;
                }
            //}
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
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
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
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            try
            {
                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtRecord.Text)) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= (Session["MM_MSupplier_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_msupplier_branch_info].Rows.Count) && ((varMoveToRecordCounter) >= 0))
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
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
                Set_Operation_Button();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
            }
        }

        protected void txtSupplierCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtSupplierCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSupplierCode.ID, out My_DataRow);//, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, BL_Common.Login_Information.OrganizationLanguageID, BL_Common.Login_Information.LoginLanguageID, 0, 0, 0, "", txtCustomerCode.Text.Trim());
            hdfSupplierID.Value = My_DataRow["ID"].ToString();
            txtSupplierCode.Text = My_DataRow["Code"].ToString();
            txtSupplier.Text = My_DataRow["Description"].ToString();

            ViewState["CustomerID"] = My_DataRow["ID"].ToString();
            if (My_DataRow["Description"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
            }
            ViewState["ImageButtonClicked"] = false;
        }

        //*** Address Contact 
        #region Address_Grid_Related_Code

        protected void cmbAddress_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbAddress.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                txtAddressClassDescription.Text = (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("lblDescription") as Label).Text;

                ViewState["Edit_Address_GridRow"] = true;
                ViewState["Set_Address_Grid_ControlWise_Information"] = true;
                ViewState["Set_Address_Grid_Focus"] = true;
                ViewState["Address_SelectedIndex"] = cmbAddress.SelectedIndex;
                ViewState["Address_Class_ID"] = cmbAddress.SelectedValue;
             //   ViewState["Address_SelectedIndex_Deactivate"] = (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("hdfDeactivate") as HiddenField).Value;
                grdAddressInformation.DataSource = (Session["MM_MBranchInformation_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"].ToString()));
                grdAddressInformation.Rebind();
            }
            else
            {
                txtAddressClassDescription.Text = "";

                ViewState["Address_SelectedIndex"] = 0;
                ViewState["Address_Class_ID"] = 0;
                grdAddressInformation.Rebind();
            }
        }

        protected void imgbtnAddressClassCancel_OnClick(object sender, EventArgs e)
        {
            if (cmbAddress.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ViewState["Set_Address_Grid_ControlWise_Information"] = true;
                BL_Common.Common_Admin_ClassDetailInformation.Reset_GridAndDataSet_AddressContactInfo((Session["MM_MBranchInformation_InfoType_DataSet"] as DataSet), (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info)] as DataSet), Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"]), false);
                grdAddressInformation.Rebind();
                //(cmbAddress.Items[Convert.ToInt32(ViewState["Address_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_SelectedIndex"].ToString())].FindControl("ckValidationFailed") as CheckBox).Checked = false;
                (cmbAddress.Items[Convert.ToInt32(ViewState["Address_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_SelectedIndex"])].FindControl("ckInfoAvailable") as CheckBox).Checked = false;
                BL_Common.Common_Admin_ClassDetailInformation.Select_For_Repeated_Infosubtype(cmbAddress);
            }
        }

        protected void imgbtnAddressClassConfirm_OnClick(object sender, EventArgs e)
        {
            if (cmbAddress.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                Check_And_Update_Address_Contact_Information(BL_Common.Common.Enum_Auto_admin_infotype.Address, false);
            }
        }

        protected void grdAddressInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Edit_Address_GridRow"]) == true)
            {
                for (int i = 0; i < grdAddressInformation.Items.Count; i++)
                {
                    grdAddressInformation.Items[i].Edit = true;
                }
                grdAddressInformation.Rebind();
                ViewState["Edit_Address_GridRow"] = false;
            }

            if (Convert.ToBoolean(ViewState["Set_Address_Grid_ControlWise_Information"]) == true)
            {
                if (BL_Common.Common_Admin_ClassDetailInformation.Set_AddressContact_Value_From_Datail_DataSet_New(Session,ajxmngr,(DataSet)Session["MM_MBranchInformation_InfoType_DataSet"], grdAddressInformation, Convert.ToInt32(cmbAddress.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAddress.SelectedValue)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["Set_Address_Grid_ControlWise_Information"] = false;
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetAddressContactDetail]["Description"].ToString());
                }
            }
            if (Convert.ToBoolean(ViewState["Set_Address_Grid_Focus"]) == true)
            {
                BL_Common.Common_Admin_ClassDetailInformation.SetGridControlFocus_New(grdAddressInformation, ajxmngr);
                ViewState["Set_Address_Grid_Focus"] = false;
            }
        }

        protected void grdAddressInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Common_Admin_ClassDetailInformation.Set_Grid_Control_New(Session, grdAddressInformation, cmbAddress, imgbtnAddressClassCancel, imgbtnAddressClassConfirm, pconst_grd_OtherLanguage, e);
            if (e.Item.IsInEditMode == true)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                ImageButton btnOtherLanguage = (ImageButton)item[pconst_grd_OtherLanguage].FindControl("imgbtnLanguage");
                btnOtherLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window_ForAddCont(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info) + ",'" + ViewState["BranchID"].ToString() + "'," + 0 + ", " + (item[pconst_grd_ClassAttributeID].Controls[0] as TextBox).Text + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Address) + ")");
            }

            if (cmbAddress.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                imgbtnAddressClassCancel.Attributes.Add("onClick", "if(confirm('" + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteConfirmation]["Description"].ToString() + "') == true) {document.getElementById('" + imgbtnAddressClassCancel.ID + "').click();} else {return false;}");
            }
            else
            {
                imgbtnAddressClassCancel.Attributes.Remove("onClick");
            }
        }

        protected void grdAddressInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdAddressInformation.DataSource = (Session["MM_MBranchInformation_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"]));//txtAddressClassCode.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAddressClassCode.Text));
            }
        }

        #endregion

        #region Contact_Grid_Related_Code

        protected void cmbContact_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbContact.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                txtContactClassDescription.Text = (cmbContact.Items[cmbContact.SelectedIndex].FindControl("lblDescription") as Label).Text;
                ViewState["Edit_Contact_GridRow"] = true;
                ViewState["Set_Contact_Grid_ControlWise_Information"] = true;
                ViewState["Set_Contact_Grid_Focus"] = true;
                ViewState["Contact_SelectedIndex"] = cmbContact.SelectedIndex;
               // ViewState["Contact_SelectedIndex_Deactivate"] = (cmbContact.Items[cmbContact.SelectedIndex].FindControl("hdfDeactivate") as HiddenField).Value;
                ViewState["Contact_Class_ID"] = cmbContact.SelectedValue;

                grdContactInformation.Rebind();
            }
            else
            {
                txtContactClassDescription.Text = "";

                ViewState["Contact_SelectedIndex"] = 0;
                ViewState["Contact_Class_ID"] = 0;
                grdContactInformation.Rebind();
            }
        }

        protected void imgbtnContactClassCancel_OnClick(object sender, EventArgs e)
        {
            if (cmbContact.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ViewState["Set_Contact_Grid_ControlWise_Information"] = true;
                BL_Common.Common_Admin_ClassDetailInformation.Reset_GridAndDataSet_AddressContactInfo((Session["MM_MBranchInformation_InfoType_DataSet"] as DataSet), (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info)] as DataSet), Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"].ToString()), false);
                grdContactInformation.Rebind();
                //(cmbContact.Items[Convert.ToInt32(ViewState["Contact_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_SelectedIndex"].ToString())].FindControl("ckValidationFailed") as CheckBox).Checked = false;
                (cmbContact.Items[Convert.ToInt32(ViewState["Contact_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_SelectedIndex"].ToString())].FindControl("ckInfoAvailable") as CheckBox).Checked = false;
            }
        }

        protected void imgbtnContactClassConfirm_OnClick(object sender, EventArgs e)
        {
            if (cmbContact.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                Check_And_Update_Address_Contact_Information(BL_Common.Common.Enum_Auto_admin_infotype.Contact, false);
            }
        }

        protected void grdContactInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Edit_Contact_GridRow"]) == true)
            {
                for (int i = 0; i < grdContactInformation.Items.Count; i++)
                {
                    grdContactInformation.Items[i].Edit = true;
                }
                grdContactInformation.Rebind();
                ViewState["Edit_Contact_GridRow"] = false;
            }
            if (Convert.ToBoolean(ViewState["Set_Contact_Grid_ControlWise_Information"]) == true)
            {
                if (BL_Common.Common_Admin_ClassDetailInformation.Set_AddressContact_Value_From_Datail_DataSet_New(Session,ajxmngr,(DataSet)Session["MM_MBranchInformation_InfoType_DataSet"], grdContactInformation, Convert.ToInt32(cmbContact.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbContact.SelectedValue)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["Set_Contact_Grid_ControlWise_Information"] = false;
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetAddressContactDetail]["Description"].ToString());
                }
            }
            if (Convert.ToBoolean(ViewState["Set_Contact_Grid_Focus"]) == true)
            {
                BL_Common.Common_Admin_ClassDetailInformation.SetGridControlFocus_New(grdContactInformation, ajxmngr);
                ViewState["Set_Contact_Grid_Focus"] = false;
            }
        }

        protected void grdContactInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Common_Admin_ClassDetailInformation.Set_Grid_Control_New(Session, grdContactInformation, cmbContact, imgbtnContactClassCancel, imgbtnContactClassConfirm, pconst_grd_OtherLanguage, e);
            if (e.Item.IsInEditMode == true)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                ImageButton btnOtherLanguage = (ImageButton)item[pconst_grd_OtherLanguage].FindControl("imgbtnLanguage");
                btnOtherLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window_ForAddCont(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info) + ",'" + ViewState["BranchID"].ToString() + "'," + 0 + ", " + (item[pconst_grd_ClassAttributeID].Controls[0] as TextBox).Text + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Contact) + ")");
            }
            if (cmbContact.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                imgbtnContactClassCancel.Attributes.Add("onClick", "if(confirm('" + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteConfirmation]["Description"].ToString() + "') == true) {document.getElementById('" + imgbtnContactClassCancel.ID + "').click();} else {return false;}");
            }
            else
            {
                imgbtnContactClassCancel.Attributes.Remove("onClick");
            }
        }

        protected void grdContactInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdContactInformation.DataSource = (Session["MM_MBranchInformation_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"].ToString()));
            }
        }

        #endregion

        #region Tax_Grid_Related_Code

        protected void cmbTax_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbTax.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                txtTaxClassDescription.Text = (cmbTax.Items[cmbTax.SelectedIndex].FindControl("lblDescription") as Label).Text;

                ViewState["Edit_Tax_GridRow"] = true;
                ViewState["Set_Tax_Grid_ControlWise_Information"] = true;
                ViewState["Set_Tax_Grid_Focus"] = true;
                ViewState["Tax_SelectedIndex"] = cmbTax.SelectedIndex;
                ViewState["Tax_Class_ID"] = cmbTax.SelectedValue;
               // ViewState["Tax_SelectedIndex_Deactivate"] = (cmbTax.Items[cmbTax.SelectedIndex].FindControl("hdfDeactivate") as HiddenField).Value;
                grdTaxInformation.DataSource = (Session["MM_MBranchInformation_Infotype_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Tax_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Tax_Class_ID"].ToString()));
                grdTaxInformation.Rebind();
            }
            else
            {
                txtTaxClassDescription.Text = "";

                ViewState["Tax_SelectedIndex"] = 0;
                ViewState["Tax_Class_ID"] = 0;
                grdTaxInformation.Rebind();
            }
        }

        protected void imgbtnTaxClassCancel_OnClick(object sender, EventArgs e)
        {
            if (cmbTax.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ViewState["Set_Tax_Grid_ControlWise_Information"] = true;
                BL_Common.Common_Admin_ClassDetailInformation.Reset_GridAndDataSet_AddressContactInfo((Session["MM_MBranchInformation_Infotype_DataSet"] as DataSet), (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info)] as DataSet), Convert.ToInt32(ViewState["Tax_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Tax_Class_ID"]), false);
                grdTaxInformation.Rebind();
                (cmbTax.Items[Convert.ToInt32(ViewState["Tax_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Tax_SelectedIndex"])].FindControl("ckInfoAvailable") as CheckBox).Checked = false;
            }
        }

        protected void imgbtnTaxClassConfirm_OnClick(object sender, EventArgs e)
        {
            if (cmbTax.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                Check_And_Update_Address_Contact_Information(BL_Common.Common.Enum_Auto_admin_infotype.Tax, false);
            }
        }

        protected void grdTaxInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Edit_Tax_GridRow"]) == true)
            {
                for (int i = 0; i < grdTaxInformation.Items.Count; i++)
                {
                    grdTaxInformation.Items[i].Edit = true;
                }
                grdTaxInformation.Rebind();
                ViewState["Edit_Tax_GridRow"] = false;
            }

            if (Convert.ToBoolean(ViewState["Set_Tax_Grid_ControlWise_Information"]) == true)
            {
                if (BL_Common.Common_Admin_ClassDetailInformation.Set_AddressContact_Value_From_Datail_DataSet_New(Session,ajxmngr,(DataSet)Session["MM_MBranchInformation_Infotype_DataSet"], grdTaxInformation, Convert.ToInt32(cmbTax.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbTax.SelectedValue)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["Set_Tax_Grid_ControlWise_Information"] = false;
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetAddressContactDetail]["Description"].ToString());
                }
            }
            if (Convert.ToBoolean(ViewState["Set_Tax_Grid_Focus"]) == true)
            {
                BL_Common.Common_Admin_ClassDetailInformation.SetGridControlFocus_New(grdTaxInformation, ajxmngr);
                ViewState["Set_Tax_Grid_Focus"] = false;
            }
        }

        protected void grdTaxInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Common_Admin_ClassDetailInformation.Set_Grid_Control_New(Session, grdTaxInformation, cmbTax, imgbtnTaxClassCancel, imgbtnTaxClassConfirm, pconst_grd_OtherLanguage, e);
            if (e.Item.IsInEditMode == true)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                ImageButton btnOtherLanguage = (ImageButton)item[pconst_grd_OtherLanguage].FindControl("imgbtnLanguage");
                btnOtherLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window_ForAddCont(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info_QualityType) + ",'" + ViewState["BranchID"].ToString() + "'," + 0 + ", " + (item[pconst_grd_ClassAttributeID].Controls[0] as TextBox).Text + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Tax) + ")");
            }
        }

        protected void grdTaxInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdTaxInformation.DataSource = (Session["MM_MBranchInformation_Infotype_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Tax_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Tax_Class_ID"]));//txtTaxClassCode.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTaxClassCode.Text));
            }
        }

        #endregion

        protected BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Check_And_Update_Address_Contact_Information(BL_Common.Common.Enum_Auto_admin_infotype enuminfotype, bool varFrombtnSave)
        {
            try
            {
                if ((enuminfotype == BL_Common.Common.Enum_Auto_admin_infotype.Address || enuminfotype == BL_Common.Common.Enum_Auto_admin_infotype.All) && cmbAddress.SelectedIndex != -1)
                {
                    //if (Convert.ToBoolean((cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("hdfDeactivate") as HiddenField).Value == "" ? "false" : (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("hdfDeactivate") as HiddenField).Value) == false)
                    //{
                        DataSet SQL_MyDataSet_Address_Information = new DataSet();
                        SQL_MyDataSet_Address_Information = (Session["MM_MBranchInformation_InfoType_DataSet"] as DataSet);

                        ViewState["Edit_Address_GridRow"] = true;
                        ViewState["Set_Address_Grid_ControlWise_Information"] = true;

                        BL_Common.Common_Admin_ClassDetailInformation.Update_AddressContactInfo_Into_DataSet(Session, SQL_MyDataSet_Address_Information, grdAddressInformation, Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"].ToString()));
                        if (BL_Common.Common_Admin_ClassDetailInformation.AddreessContact_Information_Exists(Session, SQL_MyDataSet_Address_Information, Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"].ToString())))
                        {
                            if (BL_Common.Common_Admin_ClassDetailInformation.AddressContact_Saving_Validation_MM(Session, ajxmngr, grdAddressInformation, SQL_MyDataSet_Address_Information, Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"].ToString())) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                            {
                                cmbAddress.SelectedValue = ViewState["Address_Class_ID"].ToString();
                                txtAddressClassDescription.Text = (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("lblDescription") as Label).Text;

                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CompulsaryField]["Description"].ToString());
                                rdtabDetailInformation.SelectedIndex = 0;
                                rdmulpageDetailInformation.SelectedIndex = 0;
                                //(cmbAddress.Items[Convert.ToInt32(ViewState["Address_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_SelectedIndex"].ToString())].FindControl("ckValidationFailed") as CheckBox).Checked = true;
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                            //(cmbAddress.Items[Convert.ToInt32(ViewState["Address_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_SelectedIndex"].ToString())].FindControl("ckValidationFailed") as CheckBox).Checked = false;
                            (cmbAddress.Items[Convert.ToInt32(ViewState["Address_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_SelectedIndex"].ToString())].FindControl("ckInfoAvailable") as CheckBox).Checked = true;
                            BL_Common.Common_Admin_ClassDetailInformation.Deselect_For_Repeated_Infosubtype(cmbAddress);
                        }
                        else
                        {
                            if (varFrombtnSave == true)
                            {
                                if (BL_Common.Common_Admin_ClassDetailInformation.AddressContact_Saving_Validation_MM(Session, ajxmngr, grdAddressInformation, SQL_MyDataSet_Address_Information, Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"].ToString())) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                {
                                    cmbAddress.SelectedValue = ViewState["Address_Class_ID"].ToString();
                                    txtAddressClassDescription.Text = (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("lblDescription") as Label).Text;

                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CompulsaryField]["Description"].ToString());
                                    rdtabDetailInformation.SelectedIndex = 0;
                                    rdmulpageDetailInformation.SelectedIndex = 0;
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }
                            //(cmbAddress.Items[Convert.ToInt32(ViewState["Address_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_SelectedIndex"].ToString())].FindControl("ckValidationFailed") as CheckBox).Checked = false;
                            (cmbAddress.Items[Convert.ToInt32(ViewState["Address_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_SelectedIndex"].ToString())].FindControl("ckInfoAvailable") as CheckBox).Checked = false;
                            BL_Common.Common_Admin_ClassDetailInformation.Select_For_Repeated_Infosubtype(cmbAddress);
                        }
                        ViewState["Address_SelectedIndex"] = cmbAddress.SelectedIndex;
                        ViewState["Address_Class_ID"] = cmbAddress.SelectedValue;
                        //ViewState["Address_SelectedIndex_Deactivate"] = (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("hdfDeactivate") as HiddenField).Value;
                        Session["MM_MBranchInformation_InfoType_DataSet"] = SQL_MyDataSet_Address_Information;
                        grdAddressInformation.DataSource = (Session["MM_MBranchInformation_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"].ToString()));
                        grdAddressInformation.Rebind();
                    }
               // }

                if ((enuminfotype == BL_Common.Common.Enum_Auto_admin_infotype.Contact || enuminfotype == BL_Common.Common.Enum_Auto_admin_infotype.All) && cmbContact.SelectedIndex != -1)
                {
                    //if (Convert.ToBoolean((cmbContact.Items[cmbContact.SelectedIndex].FindControl("hdfDeactivate") as HiddenField).Value == "" ? "false" : (cmbContact.Items[cmbContact.SelectedIndex].FindControl("hdfDeactivate") as HiddenField).Value) == false)
                    //{

                        DataSet SQL_MyDataSet_Contact_Information = new DataSet();
                        SQL_MyDataSet_Contact_Information = (Session["MM_MBranchInformation_InfoType_DataSet"] as DataSet);

                        ViewState["Edit_Contact_GridRow"] = true;
                        ViewState["Set_Contact_Grid_ControlWise_Information"] = true;

                        BL_Common.Common_Admin_ClassDetailInformation.Update_AddressContactInfo_Into_DataSet(Session, SQL_MyDataSet_Contact_Information, grdContactInformation, Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"].ToString()));
                        if (BL_Common.Common_Admin_ClassDetailInformation.AddreessContact_Information_Exists(Session, SQL_MyDataSet_Contact_Information, Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"].ToString())))
                        {
                            if (BL_Common.Common_Admin_ClassDetailInformation.AddressContact_Saving_Validation_MM(Session, ajxmngr, grdContactInformation, SQL_MyDataSet_Contact_Information, Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"].ToString())) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                            {
                                cmbContact.SelectedValue = ViewState["Contact_Class_ID"].ToString();
                                txtContactClassDescription.Text = (cmbContact.Items[cmbContact.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CompulsaryField]["Description"].ToString());
                                rdtabDetailInformation.SelectedIndex = 1;
                                rdmulpageDetailInformation.SelectedIndex = 1;
                                //(cmbContact.Items[Convert.ToInt32(ViewState["Contact_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_SelectedIndex"].ToString())].FindControl("ckValidationFailed") as CheckBox).Checked = true;
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                            //(cmbContact.Items[Convert.ToInt32(ViewState["Contact_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_SelectedIndex"].ToString())].FindControl("ckValidationFailed") as CheckBox).Checked = false;
                            (cmbContact.Items[Convert.ToInt32(ViewState["Contact_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_SelectedIndex"].ToString())].FindControl("ckInfoAvailable") as CheckBox).Checked = true;

                        }
                        else
                        {
                            if (varFrombtnSave == true)
                            {
                                if (BL_Common.Common_Admin_ClassDetailInformation.AddressContact_Saving_Validation_MM(Session, ajxmngr, grdContactInformation, SQL_MyDataSet_Contact_Information, Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"].ToString())) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                {
                                    cmbContact.SelectedValue = ViewState["Contact_Class_ID"].ToString();
                                    txtContactClassDescription.Text = (cmbContact.Items[cmbContact.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CompulsaryField]["Description"].ToString());
                                    rdtabDetailInformation.SelectedIndex = 1;
                                    rdmulpageDetailInformation.SelectedIndex = 1;
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }
                            //(cmbContact.Items[Convert.ToInt32(ViewState["Contact_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_SelectedIndex"].ToString())].FindControl("ckValidationFailed") as CheckBox).Checked = false;
                            (cmbContact.Items[Convert.ToInt32(ViewState["Contact_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_SelectedIndex"].ToString())].FindControl("ckInfoAvailable") as CheckBox).Checked = false;
                        }
                        ViewState["Contact_SelectedIndex"] = cmbContact.SelectedIndex;
                        ViewState["Contact_Class_ID"] = cmbContact.SelectedValue;
                       // ViewState["Contact_SelectedIndex_Deactivate"] = (cmbContact.Items[cmbContact.SelectedIndex].FindControl("hdfDeactivate") as HiddenField).Value;
                        Session["MM_MBranchInformation_InfoType_DataSet"] = SQL_MyDataSet_Contact_Information;
                        grdContactInformation.DataSource = (Session["MM_MBranchInformation_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"].ToString()));
                        grdContactInformation.Rebind();
                    }
                //}

                if ((enuminfotype == BL_Common.Common.Enum_Auto_admin_infotype.Tax || enuminfotype == BL_Common.Common.Enum_Auto_admin_infotype.All) && cmbTax.SelectedIndex != -1)
                {
                    //if (Convert.ToBoolean((cmbTax.Items[cmbTax.SelectedIndex].FindControl("hdfDeactivate") as HiddenField).Value == "" ? "false" : (cmbTax.Items[cmbTax.SelectedIndex].FindControl("hdfDeactivate") as HiddenField).Value) == false)
                    //{

                        DataSet SQL_MyDataSet_Tax_Information = new DataSet();
                        SQL_MyDataSet_Tax_Information = (Session["MM_MBranchInformation_InfoType_DataSet"] as DataSet);

                        ViewState["Edit_Tax_GridRow"] = true;
                        ViewState["Set_Tax_Grid_ControlWise_Information"] = true;

                        BL_Common.Common_Admin_ClassDetailInformation.Update_AddressContactInfo_Into_DataSet(Session, SQL_MyDataSet_Tax_Information, grdTaxInformation, Convert.ToInt32(ViewState["Tax_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Tax_Class_ID"].ToString()));
                        if (BL_Common.Common_Admin_ClassDetailInformation.AddreessContact_Information_Exists(Session, SQL_MyDataSet_Tax_Information, Convert.ToInt32(ViewState["Tax_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Tax_Class_ID"].ToString())))
                        {
                            if (BL_Common.Common_Admin_ClassDetailInformation.AddressContact_Saving_Validation_MM(Session, ajxmngr, grdTaxInformation, SQL_MyDataSet_Tax_Information, Convert.ToInt32(ViewState["Tax_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Tax_Class_ID"].ToString())) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                            {
                                cmbTax.SelectedValue = ViewState["Tax_Class_ID"].ToString();
                                txtTaxClassDescription.Text = (cmbTax.Items[cmbTax.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CompulsaryField]["Description"].ToString());
                                rdtabDetailInformation.SelectedIndex = 2;
                                rdmulpageDetailInformation.SelectedIndex = 2;
                                //(cmbTax.Items[Convert.ToInt32(ViewState["Tax_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Tax_SelectedIndex"].ToString())].FindControl("ckValidationFailed") as CheckBox).Checked = true;
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                            //(cmbTax.Items[Convert.ToInt32(ViewState["Tax_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Tax_SelectedIndex"].ToString())].FindControl("ckValidationFailed") as CheckBox).Checked = false;
                            (cmbTax.Items[Convert.ToInt32(ViewState["Tax_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Tax_SelectedIndex"].ToString())].FindControl("ckInfoAvailable") as CheckBox).Checked = true;

                        }
                        else
                        {
                            if (varFrombtnSave == true)
                            {
                                if (BL_Common.Common_Admin_ClassDetailInformation.AddressContact_Saving_Validation_MM(Session, ajxmngr, grdTaxInformation, SQL_MyDataSet_Tax_Information, Convert.ToInt32(ViewState["Tax_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Tax_Class_ID"].ToString())) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                {
                                    cmbTax.SelectedValue = ViewState["Tax_Class_ID"].ToString();
                                    txtTaxClassDescription.Text = (cmbTax.Items[cmbTax.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CompulsaryField]["Description"].ToString());
                                    rdtabDetailInformation.SelectedIndex = 2;
                                    rdmulpageDetailInformation.SelectedIndex = 2;
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }
                            //(cmbTax.Items[Convert.ToInt32(ViewState["Tax_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Tax_SelectedIndex"].ToString())].FindControl("ckValidationFailed") as CheckBox).Checked = false;
                            (cmbTax.Items[Convert.ToInt32(ViewState["Tax_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Tax_SelectedIndex"].ToString())].FindControl("ckInfoAvailable") as CheckBox).Checked = false;
                        }
                        ViewState["Tax_SelectedIndex"] = cmbTax.SelectedIndex;
                        ViewState["Tax_Class_ID"] = cmbTax.SelectedValue;
                      //  ViewState["Tax_SelectedIndex_Deactivate"] = (cmbTax.Items[cmbTax.SelectedIndex].FindControl("hdfDeactivate") as HiddenField).Value;
                        Session["MM_MBranchInformation_InfoType_DataSet"] = SQL_MyDataSet_Tax_Information;
                        grdTaxInformation.DataSource = (Session["MM_MBranchInformation_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Tax_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Tax_Class_ID"].ToString()));
                        grdTaxInformation.Rebind();
                    }
               // }

                //if ((enuminfotype == BL_Common.Common.Enum_Auto_admin_infotype.Document || enuminfotype == BL_Common.Common.Enum_Auto_admin_infotype.All) && cmbDocument.SelectedIndex != -1)
                //{
                //    if (Convert.ToBoolean((cmbDocument.Items[cmbDocument.SelectedIndex].FindControl("hdfDeactivate") as HiddenField).Value == "" ? "false" : (cmbDocument.Items[cmbDocument.SelectedIndex].FindControl("hdfDeactivate") as HiddenField).Value) == false)
                //    {

                //        DataSet SQL_MyDataSet_Document_Information = new DataSet();
                //        SQL_MyDataSet_Document_Information = (Session["MM_MBranchInformation_InfoType_DataSet"] as DataSet);

                //        ViewState["Edit_Document_GridRow"] = true;
                //        ViewState["Set_Document_Grid_ControlWise_Information"] = true;

                //        BL_Common.Common_Admin_ClassDetailInformation.Update_AddressContactInfo_Into_DataSet_New(Session, SQL_MyDataSet_Document_Information, grdDocumentInformation, Convert.ToInt32(ViewState["Document_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Document_Class_ID"].ToString()));
                //        if (BL_Common.Common_Admin_ClassDetailInformation.AddreessContact_Information_Exists(Session, SQL_MyDataSet_Document_Information, Convert.ToInt32(ViewState["Document_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Document_Class_ID"].ToString())))
                //        {
                //            if (BL_Common.Common_Admin_ClassDetailInformation.AddressContact_Saving_Validation(Session, SQL_MyDataSet_Document_Information, Convert.ToInt32(ViewState["Document_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Document_Class_ID"].ToString())) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                //            {
                //                cmbDocument.SelectedValue = ViewState["Document_Class_ID"].ToString();
                //                txtDocumentClassDescription.Text = (cmbDocument.Items[cmbDocument.SelectedIndex].FindControl("lblDescription") as Label).Text;
                //                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CompulsaryField]["Description"].ToString());
                //                rdtabDetailInformation.SelectedIndex = 1;
                //                rdmulpageDetailInformation.SelectedIndex = 1;
                //                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //            }
                //            (cmbDocument.Items[Convert.ToInt32(ViewState["Document_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Document_SelectedIndex"].ToString())].FindControl("ckInfoAvailable") as CheckBox).Checked = true;

                //        }
                //        else
                //        {
                //            (cmbDocument.Items[Convert.ToInt32(ViewState["Document_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Document_SelectedIndex"].ToString())].FindControl("ckInfoAvailable") as CheckBox).Checked = false;
                //        }
                //        ViewState["Document_SelectedIndex"] = cmbDocument.SelectedIndex;
                //        ViewState["Document_Class_ID"] = cmbDocument.SelectedValue;
                //        ViewState["Document_SelectedIndex_Deactivate"] = (cmbDocument.Items[cmbDocument.SelectedIndex].FindControl("hdfDeactivate") as HiddenField).Value;
                //        Session["MM_MBranchInformation_InfoType_DataSet"] = SQL_MyDataSet_Document_Information;
                //        grdDocumentInformation.DataSource = (Session["MM_MBranchInformation_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Document_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Document_Class_ID"].ToString()));
                //        grdDocumentInformation.Rebind();
                //    }
                //}

                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
        }

        #region Search_Detail_Information_For_ClassInformation //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_For_ClassInformation()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Info_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataSet_Info_Information = BL_Common.Common_Admin_ClassDetailInformation.Search_Detail_Information(objLogin_Information.LoginLanguageID,objLogin_Information.OrganizationLanguageID,0, 0, Convert.ToInt32(ViewState["BranchID"]), 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info));
                Session["MM_MBranchInformation_InfoType_DataSet"] = SQL_MyDataSet_Info_Information;
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Info_Information = null;
            }
            return returnVal;
        }

        #endregion

        #region Set_Grid_Value_From_DataSet_For_ClassInformation//Grid New Code

        private void Set_Grid_Value_From_DataSet_For_ClassInformation()
        {
            try
            {
                ViewState["Address_SelectedIndex"] = 0;
                ViewState["Address_Class_ID"] = cmbAddress.SelectedValue;
                if (cmbAddress.SelectedIndex != -1)
                {
                    txtAddressClassDescription.Text = (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("lblDescription") as Label).Text;
                }
                else
                {
                    txtAddressClassDescription.Text = "";
                }

                ViewState["Contact_SelectedIndex"] = 0;
                ViewState["Contact_Class_ID"] = cmbContact.SelectedValue;
                if (cmbContact.SelectedIndex != -1)
                {
                    txtContactClassDescription.Text = (cmbContact.Items[cmbContact.SelectedIndex].FindControl("lblDescription") as Label).Text;
                }
                else
                {
                    txtContactClassDescription.Text = "";
                }

                ViewState["Tax_SelectedIndex"] = 0;
                ViewState["Tax_Class_ID"] = cmbTax.SelectedValue;
                if (cmbTax.SelectedIndex != -1)
                {
                    txtTaxClassDescription.Text = (cmbTax.Items[cmbTax.SelectedIndex].FindControl("lblDescription") as Label).Text;
                }
                else
                {
                    txtTaxClassDescription.Text = "";
                }

                ViewState["Edit_Address_GridRow"] = true;
                ViewState["Set_Address_Grid_ControlWise_Information"] = true;

                ViewState["Edit_Contact_GridRow"] = true;
                ViewState["Set_Contact_Grid_ControlWise_Information"] = true;

                ViewState["Edit_Tax_GridRow"] = true;
                ViewState["Set_Tax_Grid_ControlWise_Information"] = true;

                ViewState["Set_Address_Grid_Focus"] = false;
                ViewState["Set_Contact_Grid_Focus"] = false;
                ViewState["Set_Tax_Grid_Focus"] = false;

                if (Search_Detail_Information_For_ClassInformation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdAddressInformation.DataSource = (Session["MM_MBranchInformation_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"].ToString()));
                    grdAddressInformation.DataBind();

                    grdContactInformation.DataSource = (Session["MM_MBranchInformation_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"].ToString()));
                    grdContactInformation.DataBind();

                    grdTaxInformation.DataSource = (Session["MM_MBranchInformation_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Tax_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Tax_Class_ID"].ToString()));
                    grdTaxInformation.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion
        //*** Address Contact Tax Document Grid

        protected void grdQualityManagementInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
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
                Session["MM_MBranchInformation_Detail_DataSet"] = null;
                Session["MM_MBranchInformation_Detail_DataSet"] = (Session["MM_MBranchInformation_Detail_DataSet_Original"] as DataSet).Copy();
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
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdQualityManagementInformation, true) == false)
                    {
                        e.Canceled = true;
                    }
                }
            }
            if ((e.CommandName == RadGrid.CancelCommandName) || (e.CommandName == RadGrid.InitInsertCommandName))
            {
                ViewState["pconst_grdQualityManagementInformation_DetailSerialNo"] = 0;
            }
            if ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == "RowClick"))
            {
                ViewState["Enable_Edit_Delete_Column"] = true;
            }
        }

        protected void txtQualityManagementSystem_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            DataSet My_DataSet = new DataSet();

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdQualityManagementInformation_QualityTypeUserDefineTypeCode.ToString()), out My_DataRow, 0, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info_QualityType, (sender as TextBox).Text.ToString(), false, false, BL_Common.Common.Enum_SituationID.None);
            (varGridEditableItem[pconst_grdQualityManagementInformation_QualityTypeUserDefineTypeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdQualityManagementInformation_QualityTypeUserDefineTypeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdQualityManagementInformation_QualityTypeUserDefineType].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["SearchComponentButtonClicked"] = false;

            if (((varGridEditableItem[pconst_grdQualityManagementInformation_QualityTypeUserDefineTypeID].Controls[0] as RadNumericTextBox).Text) != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdQualityManagementInformation_ValidityDate].FindControl("txtValidityDate") as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdQualityManagementInformation_QualityTypeUserDefineTypeCode].Controls[0] as TextBox));
            }
            hdfSearchComponent.Value = "";
        }

        protected void grdQualityManagementInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    Session["grdQualityManagementInformation_Row"] = e;
                    ((e.Item as GridEditableItem)[pconst_grdQualityManagementInformation_QualityTypeUserDefineTypeCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdQualityManagementInformation_QualityTypeUserDefineTypeCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtQualityManagementSystem_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, ((e.Item as GridEditableItem)[pconst_grdQualityManagementInformation_QualityTypeUserDefineTypeCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdQualityManagementInformation_QualityTypeUserDefineTypeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdQualityManagementInformation.ID);
                }
                else
                {
                    Session["grdQualityManagementInformation_Row"] = e;
                    ((e.Item as GridEditableItem)[pconst_grdQualityManagementInformation_QualityTypeUserDefineType].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdQualityManagementInformation_QualityTypeUserDefineType].Controls[0] as TextBox).TextChanged += new EventHandler(txtQualityManagementSystem_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, ((e.Item as GridEditableItem)[pconst_grdQualityManagementInformation_QualityTypeUserDefineType].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdQualityManagementInformation_QualityTypeUserDefineType.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdQualityManagementInformation.ID);
                }
            }
        }

        protected void grdQualityManagementInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdQualityManagementInformation, e, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution);
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdQualityManagementInformation, e);
            //BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdQualityManagementInformation);
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                int varModuleDetailID;

                ViewState["pconst_grdQualityManagementInformation_DetailSerialNo"] = grdQualityManagementInformation.Items.Count + 1;

                if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.LoginLanguageID == (byte)BL_Common.Common.Enum_Auto_Common_Language.English))
                {
                    grdQualityManagementInformation.Columns[pconst_grdQualityManagementInformation_ColIndex_Remark1].Visible = false;
                    grdQualityManagementInformation.Columns[pconst_grdQualityManagementInformation_ColIndex_Language].Visible = true;
                }
                else
                {
                    grdQualityManagementInformation.Columns[pconst_grdQualityManagementInformation_ColIndex_Remark1].Visible = true;
                    grdQualityManagementInformation.Columns[pconst_grdQualityManagementInformation_ColIndex_Language].Visible = false;
                }

                if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.LoginLanguageID == (byte)BL_Common.Common.Enum_Auto_Common_Language.English))
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdQualityManagementInformation, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (item[pconst_grdQualityManagementInformation_QualityTypeUserDefineTypeCode].Controls[0] as TextBox), (item[pconst_grdQualityManagementInformation_Remark].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdQualityManagementInformation, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (item[pconst_grdQualityManagementInformation_QualityTypeUserDefineType].Controls[0] as TextBox), (item[pconst_grdQualityManagementInformation_Remark1].Controls[0] as TextBox));
                }
                BL_Common.Grid_Common_Function.Set_Grid_Calender_Property(Session, item, grdQualityManagementInformation, pconst_grdQualityManagementInformation_ValidityDate, pconst_grdQualityManagementInformation_ValidityDate_TextBoxID, pconst_grdQualityManagementInformation_ValidityDate_CalendarID);
                varModuleDetailID = Convert.ToInt32((item[pconst_grdQualityManagementInformation_SupplierBranchQualityTypeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdQualityManagementInformation_SupplierBranchQualityTypeID].Controls[0] as RadNumericTextBox).Text);
                ImageButton imgbtnLanguage = (ImageButton)item[pconst_grdQualityManagementInformation_Language].FindControl("imgbtnLanguage");
                if (Convert.ToInt32(varModuleDetailID) != 0)
                {
                    ViewState["grdQualityManagementInformation_ItemsCount"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                }
                else
                {
                    ViewState["grdQualityManagementInformation_ItemsCount"] = grdQualityManagementInformation.Items.Count + 1;
                }
                imgbtnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info_QualityType) + ",'" + varModuleDetailID + "'," + 0 + ", " + ViewState["grdQualityManagementInformation_ItemsCount"].ToString() + ", false," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent_Functions.None) + ")");

               // (item[pconst_grdQualityManagementInformation_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdQualityManagementInformation_CreationDate].Controls[0] as TextBox).TabIndex = -1;
                //(item[pconst_grdQualityManagementInformation_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdQualityManagementInformation_ModificationDate].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdQualityManagementInformation_ModificationDate].Controls[0] as TextBox).TabIndex = -1;
                //(item[pconst_grdQualityManagementInformation_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (e.Item as GridEditableItem), grdQualityManagementInformation, pconst_grdQualityManagementInformation_CreationDate, pconst_grdQualityManagementInformation_ModificationDate);
            }

            if (e.Item is GridCommandItem)
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    //hdfFixedColumnText1.Value = pconst_grdQualityManagementInformation_QualityTypeUserDefineTypeCode + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                }
                else
                {
                    //hdfFixedColumnText1.Value = pconst_grdQualityManagementInformation_QualityTypeUserDefineType + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                }
            }
        }

        protected void grdQualityManagementInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdQualityManagementInformation.DataSource = (DataSet)Session["MM_MBranchInformation_Detail_DataSet"];
            }
        }

        protected void txtValidityDate_TextChanged(object sender, EventArgs e)
        {
            try
            {
                GridEditableItem itm = (sender as TextBox).NamingContainer as GridEditableItem;

                System.DateTime varSelectedDate;
                if (System.DateTime.TryParse(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (sender as TextBox).Text), out varSelectedDate) == false)
                {
                    (sender as TextBox).Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                }
                else
                {
                    (sender as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(varSelectedDate).ToShortDateString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (itm[pconst_grdQualityManagementInformation_Remark].Controls[0] as TextBox));
                    (itm[pconst_grdQualityManagementInformation_ValidityDate].FindControl("calValidityDate") as Calendar).SelectedDate = varSelectedDate;
                    (itm[pconst_grdQualityManagementInformation_ValidityDate].FindControl("calValidityDate") as Calendar).VisibleDate = varSelectedDate;
                }
            }
            catch
            {
                (sender as TextBox).Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                throw;
            }
        }

        protected void calValidityDate_SelectionChanged(object sender, EventArgs e)
        {
            GridEditableItem itm = (sender as Calendar).NamingContainer as GridEditableItem;
            PopupControlExtender pceValidityDate = (PopupControlExtender)(sender as Calendar).Parent.FindControl("pceValidityDate");
            pceValidityDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (sender as Calendar).SelectedDate.ToShortDateString()));
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (itm[pconst_grdQualityManagementInformation_Remark].Controls[0] as TextBox));
        }

        protected void calValidityDate_VisibleMonthChanged(object sender, MonthChangedEventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;

            GridEditableItem itm = (sender as Calendar).NamingContainer as GridEditableItem;
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (itm[pconst_grdQualityManagementInformation_ValidityDate].FindControl("txtValidityDate") as TextBox));
        }

        protected void grdQualityManagementInformation_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdQualityManagementInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdQualityManagementInformation, (Session["MM_MBranchInformation_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MBranchInformation_Detail_DataSet], pconst_grdQualityManagementInformation_Edit, pconst_grdQualityManagementInformation_Delete, i);

                    for (int j = 0; j < (grdQualityManagementInformation.Items[i][pconst_grdQualityManagementInformation_ValidityDate].Controls.Count); j++)
                    {
                        if ((grdQualityManagementInformation.Items[i][pconst_grdQualityManagementInformation_ValidityDate].Controls[j] is TextBox))
                        {
                            if ((grdQualityManagementInformation.Items[i][pconst_grdQualityManagementInformation_ValidityDate].Controls[j] as TextBox).Text != "")
                            {
                                (grdQualityManagementInformation.Items[i][pconst_grdQualityManagementInformation_ValidityDate].Controls[j] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (grdQualityManagementInformation.Items[i][pconst_grdQualityManagementInformation_ValidityDate].Controls[j] as TextBox).Text)).ToShortDateString());
                            }
                        }
                    }
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, null, grdQualityManagementInformation, pconst_grdQualityManagementInformation_CreationDate, pconst_grdQualityManagementInformation_ModificationDate);
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info_QualityType))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdQualityManagementInformation_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        if (varGridSearchComponent[3] == HttpUtility.UrlEncode(pconst_grdQualityManagementInformation_QualityTypeUserDefineTypeCode.ToString()))
                        {
                            txtQualityManagementSystem_TextChanged(((e1.Item as GridEditableItem)[pconst_grdQualityManagementInformation_QualityTypeUserDefineTypeCode].Controls[0] as TextBox), e);
                        }
                    }
                    else
                    {
                        if (varGridSearchComponent[3] == HttpUtility.UrlEncode(pconst_grdQualityManagementInformation_QualityTypeUserDefineType.ToString()))
                        {
                            txtQualityManagementSystem_TextChanged(((e1.Item as GridEditableItem)[pconst_grdQualityManagementInformation_QualityTypeUserDefineType].Controls[0] as TextBox), e);
                        }
                    }
                }
            }
        }
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void calAddressDateTimeValue_SelectionChanged(object sender, EventArgs e)
        {
            GridEditableItem itm = (sender as Calendar).NamingContainer as GridEditableItem;
            PopupControlExtender pceAddressDateTimeValue = (PopupControlExtender)(sender as Calendar).Parent.FindControl("pceAddressDateTimeValue");
            pceAddressDateTimeValue.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (sender as Calendar).SelectedDate.ToShortDateString()));
            BL_Common.Grid_Common_Function.Set_Focus_GridDateColumn(false, ajxmngr, grdAddressInformation, itm.ItemIndex, pconst_grd_Description, "txtDateTimeValue", false);
        }
        protected void txtAddressDateTimeValue_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem itm = (sender as TextBox).NamingContainer as GridEditableItem;

            try
            {
                System.DateTime varSelectedDate;
                if (System.DateTime.TryParse(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (sender as TextBox).Text), out varSelectedDate) == false)
                {
                    (sender as TextBox).Text = "";
                    BL_Common.Grid_Common_Function.Set_Focus_GridDateColumn(false, ajxmngr, grdAddressInformation, itm.ItemIndex, pconst_grd_Description, "txtDateTimeValue", false);
                }
                else
                {
                    (sender as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(varSelectedDate).ToShortDateString());
                    BL_Common.Grid_Common_Function.Set_Focus_GridDateColumn(false, ajxmngr, grdAddressInformation, itm.ItemIndex, pconst_grd_Description, "txtDateTimeValue", false);
                }
            }
            catch
            {
                (sender as TextBox).Text = "";
                BL_Common.Grid_Common_Function.Set_Focus_GridDateColumn(false, ajxmngr, grdAddressInformation, itm.ItemIndex, pconst_grd_Description, "txtDateTimeValue", false);
                throw;
            }
        }
        protected void calAddressDateTimeValue_VisibleMonthChanged(object sender, MonthChangedEventArgs e)
        {
            GridEditableItem itm = (sender as Calendar).NamingContainer as GridEditableItem;
            BL_Common.Grid_Common_Function.Set_Focus_GridDateColumn(false, ajxmngr, grdAddressInformation, itm.ItemIndex, pconst_grd_Description, "txtDateTimeValue", false);
        }


        //

        //contact

        protected void calContactDateTimeValue_SelectionChanged(object sender, EventArgs e)
        {
            GridEditableItem itm = (sender as Calendar).NamingContainer as GridEditableItem;
            PopupControlExtender pceContactDateTimeValue = (PopupControlExtender)(sender as Calendar).Parent.FindControl("pceContactDateTimeValue");
            pceContactDateTimeValue.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (sender as Calendar).SelectedDate.ToShortDateString()));
            BL_Common.Grid_Common_Function.Set_Focus_GridDateColumn(false, ajxmngr, grdAddressInformation, itm.ItemIndex, pconst_grd_Description, "txtDateTimeValue", false);
        }
        protected void txtContactDateTimeValue_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem itm = (sender as TextBox).NamingContainer as GridEditableItem;

            try
            {
                System.DateTime varSelectedDate;
                if (System.DateTime.TryParse(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (sender as TextBox).Text), out varSelectedDate) == false)
                {
                    (sender as TextBox).Text = "";
                    BL_Common.Grid_Common_Function.Set_Focus_GridDateColumn(false, ajxmngr, grdAddressInformation, itm.ItemIndex, pconst_grd_Description, "txtDateTimeValue", false);
                }
                else
                {
                    (sender as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(varSelectedDate).ToShortDateString());
                    BL_Common.Grid_Common_Function.Set_Focus_GridDateColumn(false, ajxmngr, grdAddressInformation, itm.ItemIndex, pconst_grd_Description, "txtDateTimeValue", false);
                }
            }
            catch
            {
                (sender as TextBox).Text = "";
                BL_Common.Grid_Common_Function.Set_Focus_GridDateColumn(false, ajxmngr, grdAddressInformation, itm.ItemIndex, pconst_grd_Description, "txtDateTimeValue", false);
                throw;
            }
        }
        protected void calContactDateTimeValue_VisibleMonthChanged(object sender, MonthChangedEventArgs e)
        {
            GridEditableItem itm = (sender as Calendar).NamingContainer as GridEditableItem;
            BL_Common.Grid_Common_Function.Set_Focus_GridDateColumn(false, ajxmngr, grdAddressInformation, itm.ItemIndex, pconst_grd_Description, "txtDateTimeValue", false);
        }

        //

        //Tax

        protected void calTaxDateTimeValue_SelectionChanged(object sender, EventArgs e)
        {
            GridEditableItem itm = (sender as Calendar).NamingContainer as GridEditableItem;
            PopupControlExtender pceTaxDateTimeValue = (PopupControlExtender)(sender as Calendar).Parent.FindControl("pceTaxDateTimeValue");
            pceTaxDateTimeValue.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (sender as Calendar).SelectedDate.ToShortDateString()));
            BL_Common.Grid_Common_Function.Set_Focus_GridDateColumn(false, ajxmngr, grdAddressInformation, itm.ItemIndex, pconst_grd_Description, "txtDateTimeValue", false);
        }
        protected void txtTaxDateTimeValue_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem itm = (sender as TextBox).NamingContainer as GridEditableItem;

            try
            {
                System.DateTime varSelectedDate;
                if (System.DateTime.TryParse(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (sender as TextBox).Text), out varSelectedDate) == false)
                {
                    (sender as TextBox).Text = "";
                    BL_Common.Grid_Common_Function.Set_Focus_GridDateColumn(false, ajxmngr, grdAddressInformation, itm.ItemIndex, pconst_grd_Description, "txtDateTimeValue", false);
                }
                else
                {
                    (sender as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(varSelectedDate).ToShortDateString());
                    BL_Common.Grid_Common_Function.Set_Focus_GridDateColumn(false, ajxmngr, grdAddressInformation, itm.ItemIndex, pconst_grd_Description, "txtDateTimeValue", false);
                }
            }
            catch
            {
                (sender as TextBox).Text = "";
                BL_Common.Grid_Common_Function.Set_Focus_GridDateColumn(false, ajxmngr, grdAddressInformation, itm.ItemIndex, pconst_grd_Description, "txtDateTimeValue", false);
                throw;
            }
        }
        protected void calTaxDateTimeValue_VisibleMonthChanged(object sender, MonthChangedEventArgs e)
        {
            GridEditableItem itm = (sender as Calendar).NamingContainer as GridEditableItem;
            BL_Common.Grid_Common_Function.Set_Focus_GridDateColumn(false, ajxmngr, grdAddressInformation, itm.ItemIndex, pconst_grd_Description, "txtDateTimeValue", false);
        }
    }
}
