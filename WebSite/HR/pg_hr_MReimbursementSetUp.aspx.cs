using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using Telerik.Web.UI;
using System.Data.SqlClient;
using System.Collections;

namespace DentaSoft.HR
{
    public partial class pg_hr_MReimbursementSetUp : System.Web.UI.Page
    {
        //*** Replace HR_MReimbursementSetup With the your table name
        //*** Replace WS_HR With Your Module Name 
        //*** Add Form related Message In Table. 
        #region Varibles_Declaration

        const byte pconstDataSet_Table_HR_MReimbursementSetup = 0;

        const byte pconstDataSet_Table_HR_MReimbursementSetup_AvailmentSetup = 0;
        const byte pconstDataSet_Table_HR_MReimbursementSetup_SupportingDocument = 0;

        //*** Changes required if module is different
        WS_MetaCube.WS_HR objWS_HR;
        int pvarDataSet_RowCounter;

        //Grid New Code
        //*** Changes required grid column uniquename constants
        const string pconst_grdAvailmentSetup_Edit = "Edit";
        const string pconst_grdAvailmentSetup_Delete = "Delete";
        const string pconst_grdAvailmentSetup_SerialNo = "SerialNo";
        const string pconst_grdAvailmentSetup_AvailmentSetupID = "AvailmentSetupID";
        const string pconst_grdAvailmentSetup_ReimbursementSetupID = "ReimbursementSetupID";
        const string pconst_grdAvailmentSetup_ClaimForID = "ClaimForID#";
        const string pconst_grdAvailmentSetup_ClaimFor = "ClaimFor";
        const string pconst_grdAvailmentSetup_ClaimTypeID = "ClaimTypeID";
        const string pconst_grdAvailmentSetup_ClaimType = "ClaimType";
        const string pconst_grdAvailmentSetup_IsDerive = "IsDerive";
        const string pconst_grdAvailmentSetup_MaximumLimit = "MaximumLimit";
        const string pconst_grdAvailmentSetup_PerClaimLimit = "PerClaimLimit";
        const string pconst_grdAvailmentSetup_RepeatClaimInDays = "RepeatClaimInDays";
        const string pconst_grdAvailmentSetup_Documents = "Documents";
        const string pconst_grdAvailmentSetup_Exception = "Exception";
        const string pconst_grdAvailmentSetup_AmountInPercent = "AmountInPercent";
        const string pconst_grdAvailmentSetup_Createdby = "Createdby";
        const string pconst_grdAvailmentSetup_CreationDate = "CreationDate";
        const string pconst_grdAvailmentSetup_ModifyBy = "ModifyBy";
        const string pconst_grdAvailmentSetup_ModificationDate = "ModificationDate";

        const int pconst_grdAvailmentSetup_ColIndex_Edit = 0;
        const int pconst_grdAvailmentSetup_ColIndex_Delete = 1;
        const int pconst_grdAvailmentSetup_ColIndex_SerialNo = 2;
        const int pconst_grdAvailmentSetup_ColIndex_AvailmentSetupID = 3;
        const int pconst_grdAvailmentSetup_ColIndex_ReimbursementSetupID = 4;
        const int pconst_grdAvailmentSetup_ColIndex_ClaimForID = 5;
        const int pconst_grdAvailmentSetup_ColIndex_ClaimFor = 6;
        const int pconst_grdAvailmentSetup_ColIndex_ClaimTypeID = 7;
        const int pconst_grdAvailmentSetup_ColIndex_ClaimType = 8;
        const int pconst_grdAvailmentSetup_ColIndex_IsDerive = 9;
        const int pconst_grdAvailmentSetup_ColIndex_MaximumLimit = 10;
        const int pconst_grdAvailmentSetup_ColIndex_PerClaimLimit = 11;
        const int pconst_grdAvailmentSetup_ColIndex_RepeatClaimInDays = 12;
        const int pconst_grdAvailmentSetup_ColIndex_Documents = 13;
        const int pconst_grdAvailmentSetup_ColIndex_Exception = 14;
        const int pconst_grdAvailmentSetup_ColIndex_AmountInPercent = 15;
        const int pconst_grdAvailmentSetup_ColIndex_Createdby = 16;
        const int pconst_grdAvailmentSetup_ColIndex_CreationDate = 17;
        const int pconst_grdAvailmentSetup_ColIndex_ModifyBy = 18;
        const int pconst_grdAvailmentSetup_ColIndex_ModificationDate = 19;

        //grdSupportingDocument

        const string pconst_grdSupportingDocument_Edit = "Edit";
        const string pconst_grdSupportingDocument_Delete = "Delete";
        const string pconst_grdSupportingDocument_ReimbursementSetupID = "ReimbursementSetupID";
        const string pconst_grdSupportingDocument_AvailmentSetupID = "AvailmentSetupID";
        const string pconst_grdSupportingDocument_RequiredDocumentUserDefineTypeID = "RequiredDocumentUserDefineTypeID#";
        const string pconst_grdSupportingDocument_RequiredDocumentUserDefineTypeCode = "RequiredDocumentUserDefineTypeCode@";
        const string pconst_grdSupportingDocument_Description = "RequiredDocumentUserDefineType$";
        const string pconst_grdSupportingDocument_Description1 = "RequiredDocumentUserDefineType1";
        const string pconst_grdSupportingDocument_IsMandatory = "IsMandatory";
        const string pconst_grdSupportingDocument_Createdby = "Createdby";
        const string pconst_grdSupportingDocument_CreationDate = "CreationDate";
        const string pconst_grdSupportingDocument_ModifyBy = "ModifyBy";
        const string pconst_grdSupportingDocument_ModificationDate = "ModificationDate";
        const string pconst_grdSupportingDocument_AvailmentSetupSerialNo = "AvailmentSetupSerialNo";

        const int pconst_grdSupportingDocument_ColIndex_Edit = 0;
        const int pconst_grdSupportingDocument_ColIndex_Delete = 1;
        const int pconst_grdSupportingDocument_ColIndex_ReimbursementSetupID = 2;
        const int pconst_grdSupportingDocument_ColIndex_AvailmentSetupID = 3;
        const int pconst_grdSupportingDocument_ColIndex_RequiredDocumentUserDefineTypeID = 4;
        const int pconst_grdSupportingDocument_ColIndex_RequiredDocumentUserDefineTypeCode = 5;
        const int pconst_grdSupportingDocument_ColIndex_Description = 6;
        const int pconst_grdSupportingDocument_ColIndex_Description1 = 7;
        const int pconst_grdSupportingDocument_ColIndex_IsMandatory = 8;
        const int pconst_grdSupportingDocument_ColIndex_Createdby = 9;
        const int pconst_grdSupportingDocument_ColIndex_CreationDate = 10;
        const int pconst_grdSupportingDocument_ColIndex_ModifyBy = 11;
        const int pconst_grdSupportingDocument_ColIndex_ModificationDate = 12;
        const int pconst_grdSupportingDocument_ColIndex_AvailmentSetupSerialNo = 13;

        //Grid New Code

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                rqfvStatusID.ErrorMessage = (Session["HR_MReimbursementSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvAllotmentType.ErrorMessage = (Session["HR_MReimbursementSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvReimbursementCode.ErrorMessage = (Session["HR_MReimbursementSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvDescription.ErrorMessage = (Session["HR_MReimbursementSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvEffectiveFrom.ErrorMessage = (Session["HR_MReimbursementSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();

                rqfvSalaryHeadCode.ErrorMessage = (Session["HR_MReimbursementSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString();
                rqfvEligibiltyRuleCode.ErrorMessage = (Session["HR_MReimbursementSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString();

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
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["HR_MReimbursementSetup_DataSet"] == null ? null : (Session["HR_MReimbursementSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MReimbursementSetup]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["HR_MReimbursementSetup_DataSet"] == null ? null : (Session["HR_MReimbursementSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MReimbursementSetup]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton_Top);
            }
            catch (Exception ex)
            {
                BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)Session["HR_MReimbursementSetupDetail"];
            DataSet SQL_MyDataSet_Detail_Information_SupportingDocument = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            {
                if (dtpEffectiveFrom.SelectedDate <= objLogin_Information.LoginFinYearStartingDate || dtpEffectiveFrom.SelectedDate > objLogin_Information.LoginFinYearEndingDate)
                {
                    BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_FinacialYearDateViolation]["Description"].ToString());
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize ? true : false), false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["HR_MReimbursementSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    cmbStatus.Focus();
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if ((grdAvailmentSetup.EditItems.Count != 0) || (grdAvailmentSetup.MasterTableView.IsItemInserted == true))
                {
                    BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    grdAvailmentSetup.Focus();
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdAvailmentSetup, (Session["HR_MReimbursementSetupDetail"] as DataSet).Tables[pconstDataSet_Table_HR_MReimbursementSetup_AvailmentSetup], BL_Common.Common.Enum_Column_DataType.String, pconst_grdAvailmentSetup_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdAvailmentSetup_ColIndex_ClaimForID) == false)
                {
                    BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                    grdAvailmentSetup.Focus();
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if ((grdSupportingDocument.EditItems.Count != 0) || (grdSupportingDocument.MasterTableView.IsItemInserted == true))
                {
                    BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    grdSupportingDocument.Focus();
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                //if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["HR_MReimbursementSetupDetail_SupportingDocument"] as DataSet).Tables[pconstDataSet_Table_HR_MReimbursementSetup_SupportingDocument], pconst_grdSupportingDocument_ReimbursementSetupID, pconst_grdSupportingDocument_Delete, false) == false)
                //{
                //    BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                //    grdSupportingDocument.Focus();
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                //if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(grdItemInformation, (Session["HR_MReimbursementSetupDetail_SupportingDocument"] as DataSet).Tables[pconstDataSet_Table_HR_MReimbursementSetup_SupportingDocument], pconst_grdSupportingDocument_ColIndex_ReimbursementSetupID, pconst_grdSupportingDocument_ColIndex_Delete, false, pconst_grdSupportingDocument_ColIndex_ReimbursementSetupID) == false)
                //{
                //    BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                //    grdSupportingDocument.Focus();
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                if (Convert.ToDecimal(txtCarryOverLowerLimit.Text) > Convert.ToDecimal(txtCarryOverUpperLimit.Text))
                {
                    BL_Common.Error_Message.ShowAlert((Session["HR_MReimbursementSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                for (int i = 0; i < grdAvailmentSetup.Items.Count; i++)
                {
                    if ((Convert.ToDecimal((Session["HR_MReimbursementSetupDetail"] as DataSet).Tables[0].Rows[i][pconst_grdAvailmentSetup_MaximumLimit]) < (Convert.ToDecimal((Session["HR_MReimbursementSetupDetail"] as DataSet).Tables[0].Rows[i][pconst_grdAvailmentSetup_PerClaimLimit]))))
                    {
                        BL_Common.Error_Message.ShowAlert((Session["HR_MReimbursementSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }


                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAvailmentSetup_Documents]) == true)
                    {
                        SQL_MyDataSet_Detail_Information_SupportingDocument = (Session["HR_MReimbursementSetupDetail_SupportingDocument"] as DataSet);
                        hdfSerialNo.Value = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAvailmentSetup_SerialNo].ToString();

                        DataRow[] dr = SQL_MyDataSet_Detail_Information_SupportingDocument.Tables[0].Select("AvailmentSetupSerialNo = " + Convert.ToInt32(hdfSerialNo.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSerialNo.Value));
                        if (dr.Length == 0)
                        {
                            BL_Common.Error_Message.ShowAlert((Session["HR_MReimbursementSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString() + hdfSerialNo.Value);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdAvailmentSetup, (Session["HR_MReimbursementSetupDetail_SupportingDocument"] as DataSet).Tables[pconstDataSet_Table_HR_MReimbursementSetup_SupportingDocument], BL_Common.Common.Enum_Column_DataType.String, pconst_grdSupportingDocument_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdSupportingDocument_ColIndex_RequiredDocumentUserDefineTypeID, pconst_grdSupportingDocument_ColIndex_AvailmentSetupSerialNo) == false)
                {
                    BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                    grdSupportingDocument.Focus();
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            catch
            {
                BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["HR_MReimbursementSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["HR_MReimbursementSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["HR_MReimbursementSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["HR_MReimbursementSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton_Top, true);
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Version_Combo

        private void Set_Version_Combo(byte varAmendmentNo)
        {
            cmbAmendmentNo.Items.Clear();
            for (int i = Convert.ToByte(varAmendmentNo); i >= 0; i--)
            {
                if (varAmendmentNo == 0)
                {
                    cmbAmendmentNo.Items.Clear();
                }
                else if (i == 0)
                {
                    cmbAmendmentNo.Items.Add(new RadComboBoxItem("" + BL_Common.Common.Const_Zero_Value_In_String_DataType, BL_Common.Common.Const_Zero_Value_In_String_DataType));
                }
                else
                {
                    cmbAmendmentNo.Items.Add(new RadComboBoxItem("" + i, "" + i));
                }
            }
            cmbAmendmentNo.SelectedValue = varAmendmentNo.ToString();
            ViewState["RecordWise_Max_Versionno"] = cmbAmendmentNo.SelectedValue;
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet(DataSet Sql_MyDataSet, int varRowCounter, bool varIsRecordWise_Max_Versionno)
        {
            try
            {
                pvarDataSet_RowCounter = varRowCounter;

                //*** Screen wise changes
                ViewState["ReimbursementSetupID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[pvarDataSet_RowCounter]["ReimbursementSetupID"].ToString();
                txtReimbursementCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                txtDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[pvarDataSet_RowCounter]["Description"].ToString();
                cmbStatus.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();
                ViewState["StatusID"] = Convert.ToByte(cmbStatus.SelectedValue);

                cmbAmendmentNo.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[pvarDataSet_RowCounter]["AmendmentNo"].ToString();
                ViewState["AmendmentNo"] = Convert.ToByte(cmbAmendmentNo.SelectedValue);
                dtpEffectiveFrom.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[pvarDataSet_RowCounter]["EffectiveFrom"]);
                cmbAllotmentType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[pvarDataSet_RowCounter]["AllotmentTypeID"].ToString();
                chkRestrictClaim.Checked = Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[pvarDataSet_RowCounter]["RestrictClaimAmountToTillDateAllotedAmount"]);
                chkAutoClaim.Checked = Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[pvarDataSet_RowCounter]["AutoClaimWhileCreatingNewMonth"]);
                chkConsiderClaim.Checked = Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[pvarDataSet_RowCounter]["ConsiderSalaryCalculationPerDOLWhileAllotting"]);

                hdfSalaryHeadID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[pvarDataSet_RowCounter]["SalaryHeadID"].ToString();
                txtSalaryHeadCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[pvarDataSet_RowCounter]["SalaryHeadCode"].ToString();
                txtSalaryHeadDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[pvarDataSet_RowCounter]["SalaryHead"].ToString();

                hdfEligibiltyRuleID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[pvarDataSet_RowCounter]["EligibilityAndRecoveryRuleID"].ToString();
                txtEligibiltyRuleCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[pvarDataSet_RowCounter]["EligibilityAndRecoveryRuleCode"].ToString();
                txtEligibiltyRuleDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[pvarDataSet_RowCounter]["EligibilityAndRecoveryRule"].ToString();
                cmbClaimForBalance.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[pvarDataSet_RowCounter]["ClaimForBalanceID"].ToString();
                chkBalanceTaxable.Checked = Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[pvarDataSet_RowCounter]["IsBalanceTaxable"]);
                chkCarryOver.Checked = Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[pvarDataSet_RowCounter]["CarryOver"]);
                checkCarryoverChange();
                txtCarryOverLowerLimit.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[pvarDataSet_RowCounter]["CarryOverLowerLimit"].ToString();
                txtCarryOverUpperLimit.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[pvarDataSet_RowCounter]["CarryOverUpperLimit"].ToString();
                txtComments.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[pvarDataSet_RowCounter]["Comments"].ToString();

                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();

                ViewState["Set_Edit_Delete_Column_AvailmentSetup"] = true;

                ViewState["Set_Edit_Delete_Column_SupportingDocument"] = true;

                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["ReimbursementSetupID"]), false);

                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows.Count.ToString();
                txtRecord_Top.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord_Top.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows.Count.ToString();

                if (varIsRecordWise_Max_Versionno == true)
                {
                    ViewState["RecordWise_Max_Versionno"] = Convert.ToByte(cmbAmendmentNo.SelectedValue);
                    txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                    lblRecord.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows.Count.ToString();
                }

                //BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise(pnlOperationButton, Convert.ToByte(Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[pvarDataSet_RowCounter]["StatusID"]));
                //BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise(pnlOperationButton_Top, Convert.ToByte(Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[pvarDataSet_RowCounter]["StatusID"]));
            }
            catch (Exception ex)
            {
                BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information_AvailmentSetup //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_AvailmentSetup(int varReimbursementSetupID, bool varFromPageLoad)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (varReimbursementSetupID == 0 && varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdAvailmentSetup);
                    Session["HR_MReimbursementSetupDetail"] = SQL_MyDataSet_Detail_Information.Copy();
                    Session["HR_MReimbursementSetupDetail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varReimbursementSetupID == 0 && varFromPageLoad == false)
                {
                    (Session["HR_MReimbursementSetupDetail"] as DataSet).Tables[pconstDataSet_Table_HR_MReimbursementSetup_AvailmentSetup].Rows.Clear();
                    Session["HR_MReimbursementSetupDetail_Original"] = (Session["HR_MReimbursementSetupDetail"] as DataSet).Copy();
                }
                else
                {
                    objWS_HR = new WS_MetaCube.WS_HR();

                    SQL_MyDataSet_Detail_Information = objWS_HR.HR_MReimbursementSetup_Search_Detail_Information_AvailmentSetup((short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MReimbursementSetup, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, varReimbursementSetupID);

                    Session["HR_MReimbursementSetupDetail"] = SQL_MyDataSet_Detail_Information;
                    Session["HR_MReimbursementSetupDetail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        #region Search_Detail_Information_SupportingDocument //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_SupportingDocument(int varReimbursementSetupID, bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            {
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdSupportingDocument);
                    Session["HR_MReimbursementSetupDetail_SupportingDocument"] = SQL_MyDataSet_Detail_Information;
                    Session["HR_MReimbursementSetupDetail_SupportingDocument_Original"] = SQL_MyDataSet_Detail_Information.Copy();

                }
                else
                {
                    objWS_HR = new WS_MetaCube.WS_HR();

                    SQL_MyDataSet_Detail_Information = objWS_HR.HR_MReimbursementSetup_Search_Detail_Information_SupportingDocument(objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, varReimbursementSetupID);

                    Session["HR_MReimbursementSetupDetail_SupportingDocument"] = SQL_MyDataSet_Detail_Information;
                    Session["HR_MReimbursementSetupDetail_SupportingDocument_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(int varReimbursementSetupID, bool varFromPageLoad)
        {
            try
            {
                if (Search_Detail_Information_AvailmentSetup(varReimbursementSetupID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    BL_Common.Grid_Common_Function.Clear_Grid(grdAvailmentSetup);

                    grdAvailmentSetup.DataSource = (Session["HR_MReimbursementSetupDetail"] as DataSet).Tables[pconstDataSet_Table_HR_MReimbursementSetup_AvailmentSetup];
                    grdAvailmentSetup.VirtualItemCount = (Session["HR_MReimbursementSetupDetail"] as DataSet).Tables[pconstDataSet_Table_HR_MReimbursementSetup_AvailmentSetup].Rows.Count;
                    grdAvailmentSetup.CurrentPageIndex = 0;
                    grdAvailmentSetup.DataBind();
                }

                if (Search_Detail_Information_SupportingDocument(varReimbursementSetupID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    BL_Common.Grid_Common_Function.Clear_Grid(grdSupportingDocument);

                    grdSupportingDocument.DataSource = (Session["HR_MReimbursementSetupDetail_SupportingDocument"] as DataSet).Tables[pconstDataSet_Table_HR_MReimbursementSetup_SupportingDocument];
                    grdSupportingDocument.VirtualItemCount = (Session["HR_MReimbursementSetupDetail_SupportingDocument"] as DataSet).Tables[pconstDataSet_Table_HR_MReimbursementSetup_SupportingDocument].Rows.Count;
                    grdSupportingDocument.CurrentPageIndex = 0;
                    //  grdSupportingDocument.DataBind();
                }
            }
            catch (Exception ex)
            {
                BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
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
                Sql_MyDataSet = (DataSet)Session["HR_MReimbursementSetup_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[pvarDataSet_RowCounter]["Code"] = txtReimbursementCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[pvarDataSet_RowCounter]["Description"] = txtDescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[pvarDataSet_RowCounter]["StatusID"] = ViewState["StatusID"];
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[pvarDataSet_RowCounter]["AmendmentNo"] = Convert.ToByte(ViewState["RecordWise_Max_Versionno"]);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[pvarDataSet_RowCounter]["EffectiveFrom"] = dtpEffectiveFrom.SelectedDate;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[pvarDataSet_RowCounter]["AllotmentTypeID"] = cmbAllotmentType.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[pvarDataSet_RowCounter]["RestrictClaimAmountToTillDateAllotedAmount"] = chkRestrictClaim.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[pvarDataSet_RowCounter]["AutoClaimWhileCreatingNewMonth"] = chkAutoClaim.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[pvarDataSet_RowCounter]["ConsiderSalaryCalculationPerDOLWhileAllotting"] = chkConsiderClaim.Checked;

                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[pvarDataSet_RowCounter]["EligibilityAndRecoveryRuleID"] = hdfSalaryHeadID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[pvarDataSet_RowCounter]["EligibilityAndRecoveryRuleCode"] = txtSalaryHeadCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[pvarDataSet_RowCounter]["EligibilityAndRecoveryRule"] = txtSalaryHeadDescription.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[pvarDataSet_RowCounter]["EligibilityAndRecoveryRuleID"] = hdfEligibiltyRuleID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[pvarDataSet_RowCounter]["EligibilityAndRecoveryRuleCode"] = txtEligibiltyRuleCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[pvarDataSet_RowCounter]["EligibilityAndRecoveryRule"] = txtEligibiltyRuleDescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[pvarDataSet_RowCounter]["ClaimForBalanceID"] = cmbClaimForBalance.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[pvarDataSet_RowCounter]["IsBalanceTaxable"] = chkBalanceTaxable.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[pvarDataSet_RowCounter]["CarryOver"] = chkCarryOver.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[pvarDataSet_RowCounter]["CarryOverLowerLimit"] = txtCarryOverLowerLimit.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[pvarDataSet_RowCounter]["CarryOverUpperLimit"] = txtCarryOverUpperLimit.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[pvarDataSet_RowCounter]["Comments"] = txtComments.Text;

                Sql_MyDataSet.AcceptChanges();
                Session["HR_MReimbursementSetup_DataSet"] = Sql_MyDataSet;
            }
            catch
            {
                BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                varReturnVal = false;
            }
            finally
            {
                Sql_MyDataSet = null;
            }

            return varReturnVal;
        }

        #endregion

        #region Text changed code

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

        protected void txtRecord_TextChanged(object sender, EventArgs e)
        {
            if (txtRecord.Text != "")
            {
                txtRecord_Top.Text = txtRecord.Text;
            }
            else
            {
                txtRecord.Text = "";
            }
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            try
            {
                //*** Screen wise changes
                txtReimbursementCode.Text = "";
                txtDescription.Text = "";
                cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbAllotmentType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbAmendmentNo.Items.Clear();
                cmbAmendmentNo.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                chkRestrictClaim.Checked = false;
                chkAutoClaim.Checked = false;
                chkConsiderClaim.Checked = false;
                hdfSalaryHeadID.Value = "";
                txtSalaryHeadCode.Text = "";
                txtSalaryHeadDescription.Text = "";
                cmbClaimOn.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                dtpEffectiveFrom.SelectedDate = null;
                hdfEligibiltyRuleID.Value = "";
                txtEligibiltyRuleCode.Text = "";
                txtEligibiltyRuleDescription.Text = "";
                cmbClaimForBalance.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                chkBalanceTaxable.Checked = false;
                chkCarryOver.Checked = false;
                txtCarryOverLowerLimit.Text = "";
                txtCarryOverUpperLimit.Text = "";
                txtComments.Text = "";

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Screen_Default_Information();
                }

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModifyBy.Text = "";
                lblModificationDate.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";
                lblRecord_Top.Text = "";
                txtRecord_Top.Text = "";

                //Grid New Code
                ViewState["ReimbursementSetupID"] = 0;
                ViewState["StatusID"] = 0;
                hdfSerialNo.Value = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                ViewState["Set_Edit_Delete_Column_AvailmentSetup"] = true;
                ViewState["Detail_Info_Changed"] = false;

                ViewState["Set_Edit_Delete_Column_SupportingDocument"] = true;
                ViewState["Item_Deleted"] = false;
                ViewState["Enable_Edit_Delete_Column"] = false;

                BL_Common.Grid_Common_Function.Clear_Grid(grdAvailmentSetup);
                BL_Common.Grid_Common_Function.Clear_Grid(grdSupportingDocument);

                (Session["HR_MReimbursementSetupDetail"] as DataSet).Tables[0].Rows.Clear();
                (Session["HR_MReimbursementSetupDetail_SupportingDocument"] as DataSet).Tables[0].Rows.Clear();
                grdAvailmentSetup.DataSource = (Session["HR_MReimbursementSetupDetail"] as DataSet).Tables[0];
                grdAvailmentSetup.DataBind();
                grdSupportingDocument.DataSource = (Session["HR_MReimbursementSetupDetail_SupportingDocument"] as DataSet).Tables[0];
                grdSupportingDocument.DataBind();

                cmbStatus.Focus();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["HR_MReimbursementSetup_DataAdapter"] = null;
                Session["HR_MReimbursementSetup_DataSet"] = null;
            }
            catch (Exception ex)
            {
                BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Fill_Combo

        protected void Fill_Combo()
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MReimbursementSetup), objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAllotmentType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_hr_allotmenttype, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MReimbursementSetup), objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbClaimForBalance, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_hr_claimforbalance, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbClaimOn, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_hr_reimbursement_claimon, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
        }

        #endregion

        protected void Set_Screen_Default_Information()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            dtpEffectiveFrom.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            //cmbProfessionalTaxRegion.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
            cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);

        }

        protected void Insert_Form_Method()
        {
            //BL_Common.Form_Common_Method.Insert_Form_Method((Session["MenuDataTable"] as DataTable), BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule, txtEligibiltyRuleCode);
        }

        protected void Set_Search_Component_And_Language_Attribute()
        {
            imgbtnReimbursementCode.Attributes.Add("onclick", "Open_Search_Component_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.HR) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MReimbursementSetup) + ",'" + txtReimbursementCode.ID.ToString() + "')");
            imgbntEligibiltyRuleCode.Attributes.Add("onclick", "Open_Search_Component_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.HR) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule) + ",'" + txtEligibiltyRuleCode.ID.ToString() + "')");
            imgbtnSalaryHeadCode.Attributes.Add("onclick", "Open_Search_Component_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.HR) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead) + ",'" + txtSalaryHeadCode.ID.ToString() + "')");

            txtReimbursementCode.Attributes.Add("onkeydown", "Open_Search_Component_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.HR) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MReimbursementSetup) + ",'" + txtReimbursementCode.ID.ToString() + "')");
            txtEligibiltyRuleCode.Attributes.Add("onkeydown", "Open_Search_Component_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.HR) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule) + ",'" + txtEligibiltyRuleCode.ID.ToString() + "')");
            txtSalaryHeadCode.Attributes.Add("onkeydown", "Open_Search_Component_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.HR) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead) + ",'" + txtSalaryHeadCode.ID.ToString() + "')");
        }

        protected void Page_PreLoad(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                Session["HR_MReimbursementSetup_Screen_Initial_Information_Session"] = null;
                Session["HR_MReimbursementSetup_DataAdapter"] = null;
                Session["HR_MReimbursementSetup_DataSet"] = null;
                Session["HR_MReimbursementSetupDetail"] = null;
                Session["HR_MReimbursementSetupDetail_Original"] = null;
                Session["HR_MReimbursementSetupDetail_SupportingDocument"] = null;
                Session["HR_MReimbursementSetupDetail_SupportingDocument_Original"] = null;
                Session["ItemCommon"] = null;
                Session[BL_Common.Common.Const_Search_Component_Session] = null;
                Session[BL_Common.Common.Const_Languagewise_Data_Session] = null;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_HR = new WS_MetaCube.WS_HR();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_HR.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_MReimbursementSetup, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["HR_MReimbursementSetup_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    if (SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows.Count > 0)
                    {
                        if (((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtype"] == false) && ((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtypeIsDefault"] == false))
                        {
                            ViewState["AutomaticNumberingSystem"] = true;
                        }
                        else
                        {
                            ViewState["AutomaticNumberingSystem"] = false;
                        }
                    }

                    Fill_Combo();

                    Set_Validator_Error_Message();

                    ViewState["RecordWise_Max_Versionno"] = 0;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;

                    //Grid New Code
                    ViewState["ReimbursementSetupID"] = 0;

                    Set_Screen_Default_Information();
                    ViewState["StatusID"] = cmbStatus.SelectedValue;

                    ViewState["Amendmentno"] = 0;
                    hdfSerialNo.Value = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    hdfDetailID.Value = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    ViewState["Set_Edit_Delete_Column_AvailmentSetup"] = true;
                    ViewState["Set_Edit_Delete_Column_SupportingDocument"] = false;
                    ViewState["Enable_Edit_Delete_Column"] = false;
                    ViewState["Item_Deleted"] = false;
                    //ViewState["Detail_Info_Changed"] = false;

                    Set_Grid_Value_From_DataSet((int)ViewState["ReimbursementSetupID"], true);

                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdAvailmentSetup, null);
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdSupportingDocument, null);

                    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                    {
                        grdSupportingDocument.Columns[pconst_grdSupportingDocument_ColIndex_Description1].Visible = true;
                    }
                    else
                    {
                        grdSupportingDocument.Columns[pconst_grdSupportingDocument_ColIndex_Description1].Visible = false;
                    }

                    Set_Operation_Button();

                    Set_Search_Component_And_Language_Attribute();
                    Insert_Form_Method();

                    cmbStatus.Focus();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch
                {
                    BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_HR = null;
                }
            }
        }

        #region Insert_Record
        private int Insert_Record(bool varFromAmendment, bool varFromAuthorized, out int varReimbursementSetupID)
        {
            objWS_HR = new WS_MetaCube.WS_HR();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            string varReimbursementSetupCode = "";
            varReimbursementSetupID = 0;
            int varError_Number = 0;
            try
            {
                //*** Screen wise changes for parameters
                varError_Number = objWS_HR.HR_MReimbursementSetup_Insert(BL_Common.Common.Enum_SoftwareSubComponent.HR_MReimbursementSetup, objLogin_Information.LoginLanguageID,
                    txtReimbursementCode.Text.Trim(), txtDescription.Text.Trim(), Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue), Convert.ToByte(cmbAmendmentNo.SelectedValue == "" ? Convert.ToByte(BL_Common.Common.Const_Zero_Value_In_String_DataType) : Convert.ToByte(cmbAmendmentNo.SelectedValue) + 1),
                    Convert.ToDateTime(dtpEffectiveFrom.SelectedDate == null ? objLogin_Information.NullDate : dtpEffectiveFrom.SelectedDate),
                    Convert.ToInt32(hdfSalaryHeadID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalaryHeadID.Value),
                    Convert.ToByte(cmbClaimOn.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbClaimOn.SelectedValue),
                    Convert.ToByte(cmbAllotmentType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAllotmentType.SelectedValue),
                    chkRestrictClaim.Checked, chkAutoClaim.Checked, chkConsiderClaim.Checked,
                    Convert.ToInt32(hdfEligibiltyRuleID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEligibiltyRuleID.Value),
                    Convert.ToByte(cmbClaimForBalance.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbClaimForBalance.SelectedValue),
                    chkBalanceTaxable.Checked, chkCarryOver.Checked,
                    Convert.ToDecimal(txtCarryOverLowerLimit.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtCarryOverLowerLimit.Text),
                    Convert.ToDecimal(txtCarryOverUpperLimit.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtCarryOverUpperLimit.Text), txtComments.Text.Trim(),
                    objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, Convert.ToBoolean(ViewState["AutomaticNumberingType"]), varFromAuthorized, (Session["HR_MReimbursementSetupDetail"] as DataSet), (Session["HR_MReimbursementSetupDetail_SupportingDocument"] as DataSet),
                    out varReimbursementSetupCode, out varReimbursementSetupID, varFromAmendment);

                //$$$ If insert into database is sucessful
                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    if (varFromAmendment == false)
                    {
                        Clear_Page_Control();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + varReimbursementSetupCode;
                    }
                }
                //$$$ If insert into database is not sucessful
                else
                {
                    //$$$ If Unique Key Violation 
                    if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                    {
                        BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                    }
                    else
                    {
                        if (varFromAmendment == false)
                        {
                            BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                        }
                    }
                }
            }
            catch
            {
                varError_Number = -1;
                if (varFromAmendment == false)
                {
                    BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                }
            }
            finally
            {
                objWS_HR = null;
            }
            return varError_Number;
        }
        #endregion

        #region Update_Record
        private int Update_Record(bool varFromAuthorized)
        {
            objWS_HR = new WS_MetaCube.WS_HR();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            int varError_Number = 0;
            try
            {
                varError_Number = objWS_HR.HR_MReimbursementSetup_Update(BL_Common.Common.Enum_SoftwareSubComponent.HR_MReimbursementSetup, Convert.ToInt32(ViewState["ReimbursementSetupID"]), txtReimbursementCode.Text.Trim(), txtDescription.Text.Trim(), Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                    Convert.ToDateTime(dtpEffectiveFrom.SelectedDate == null ? objLogin_Information.NullDate : dtpEffectiveFrom.SelectedDate),
                    Convert.ToInt32(hdfSalaryHeadID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalaryHeadID.Value),
                    Convert.ToByte(cmbClaimOn.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbClaimOn.SelectedValue),
                    Convert.ToByte(cmbAllotmentType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAllotmentType.SelectedValue),
                    chkRestrictClaim.Checked, chkAutoClaim.Checked, chkConsiderClaim.Checked,
                    Convert.ToInt32(hdfEligibiltyRuleID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEligibiltyRuleID.Value),
                    Convert.ToByte(cmbClaimForBalance.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbClaimForBalance.SelectedValue),
                    chkBalanceTaxable.Checked, chkCarryOver.Checked,
                    Convert.ToDecimal(txtCarryOverLowerLimit.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtCarryOverLowerLimit.Text),
                    Convert.ToDecimal(txtCarryOverUpperLimit.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtCarryOverUpperLimit.Text), txtComments.Text.Trim(),
                    objLogin_Information.LoginUserID, varFromAuthorized,
                    (Session["HR_MReimbursementSetupDetail"] as DataSet), (Session["HR_MReimbursementSetupDetail_SupportingDocument"] as DataSet), Convert.ToBoolean(ViewState["AutomaticNumberingType"]));

                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    if (Update_Into_DataSet())
                    {
                        Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["ReimbursementSetupID"]), false);
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                    }
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();

                        BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                    }
                }
                else
                {
                    if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                    {
                        BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                    }
                    else
                    {
                        BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                    }
                }
            }
            catch
            {
                varError_Number = -1;
                BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
            }
            finally
            {
                objWS_HR = null;
            }
            return varError_Number;
        }
        #endregion

        #region Cancel_Record

        protected void Cancel_Record()
        {
            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MReimbursementSetup, Convert.ToInt32(ViewState["ReimbursementSetupID"]), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), 0, false, 0, null, null) == 0)
            {
                //BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise(pnlOperationButton, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled));
                //BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise(pnlOperationButton_Top, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled));
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelSuccessful]["Description"].ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;
            }
            else
            {
                BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelFail]["Description"].ToString());
            }
        }

        #endregion

        #region Authorize_Record

        protected void Authorize_Record()
        {
            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MReimbursementSetup, Convert.ToInt32(ViewState["ReimbursementSetupID"]), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, false, 0, null, null) == 0)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedSuccessfully]["Description"].ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;
            }
            else
            {
                BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedFailed]["Description"].ToString());
            }
        }

        #endregion

        #region Code_For_Amendment

        #region Check_For_Change

        protected bool Check_For_Change()
        {
            try
            {
                if (
                    txtReimbursementCode.Text != (Session["HR_MReimbursementSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[pvarDataSet_RowCounter]["Code"].ToString() ||
                    txtDescription.Text != (Session["HR_MReimbursementSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[pvarDataSet_RowCounter]["Description"].ToString() ||
                    cmbStatus.SelectedValue != (Session["HR_MReimbursementSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[pvarDataSet_RowCounter]["StatusID"].ToString() ||
                    cmbAllotmentType.SelectedValue != (Session["HR_MReimbursementSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[pvarDataSet_RowCounter]["AllotmentTypeID"].ToString() ||
                    chkRestrictClaim.Checked != Convert.ToBoolean((Session["HR_MReimbursementSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[pvarDataSet_RowCounter]["RestrictClaimAmountToTillDateAllotedAmount"]) ||
                    chkAutoClaim.Checked != Convert.ToBoolean((Session["HR_MReimbursementSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[pvarDataSet_RowCounter]["AutoClaimWhileCreatingNewMonth"]) ||
                    chkConsiderClaim.Checked != Convert.ToBoolean((Session["HR_MReimbursementSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[pvarDataSet_RowCounter]["ConsiderSalaryCalculationPerDOLWhileAllotting"]) ||
                    hdfEligibiltyRuleID.Value != (Session["HR_MReimbursementSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[pvarDataSet_RowCounter]["EligibilityAndRecoveryRuleID"].ToString() ||
                    txtEligibiltyRuleCode.Text != (Session["HR_MReimbursementSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[pvarDataSet_RowCounter]["EligibilityAndRecoveryRuleCode"].ToString() ||
                    txtEligibiltyRuleDescription.Text != (Session["HR_MReimbursementSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[pvarDataSet_RowCounter]["EligibilityAndRecoveryRule"].ToString() ||
                    cmbClaimForBalance.SelectedValue != (Session["HR_MReimbursementSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[pvarDataSet_RowCounter]["ClaimForBalanceID"].ToString() ||
                    chkBalanceTaxable.Checked != Convert.ToBoolean((Session["HR_MReimbursementSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[pvarDataSet_RowCounter]["IsBalanceTaxable"]) ||
                    chkCarryOver.Checked != Convert.ToBoolean((Session["HR_MReimbursementSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[pvarDataSet_RowCounter]["CarryOver"]) ||
                    txtCarryOverLowerLimit.Text != (Session["HR_MReimbursementSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[pvarDataSet_RowCounter]["CarryOverLowerLimit"].ToString() ||
                    txtCarryOverUpperLimit.Text != (Session["HR_MReimbursementSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[pvarDataSet_RowCounter]["CarryOverUpperLimit"].ToString() ||
                    txtComments.Text != (Session["HR_MReimbursementSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[pvarDataSet_RowCounter]["Comments"].ToString()
                )
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch
            {
                return false;
            }
        }

        #endregion

        protected int Amend_Record(bool varFromAuthorized)
        {
            int varReimbursementSetupID = 0;
            int varError_Number = 0;

            try
            {
                if (Check_For_Change() == true || (bool)ViewState["Detail_Info_Changed"] == true)
                {
                    varError_Number = Insert_Record(true, varFromAuthorized, out varReimbursementSetupID);

                    //$$$ If amendment is sucessful
                    if (varError_Number == 0)
                    {
                        ViewState["ReimbursementSetupID"] = varReimbursementSetupID;
                        ViewState["RecordWise_Max_Versionno"] = Convert.ToByte(Convert.ToByte(ViewState["RecordWise_Max_Versionno"]) + 1);
                        ViewState["StatusID"] = varFromAuthorized ? Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize) : Convert.ToByte(BL_Common.Common.Enum_Common_Status.Amend);
                        if (Update_Into_DataSet() == true)
                        {
                            Set_Grid_Value_From_DataSet((int)ViewState["ReimbursementSetupID"], false);

                            Set_Version_Combo(Convert.ToByte(ViewState["RecordWise_Max_Versionno"]));
                            Set_Control_Value_From_DataSet((Session["HR_MReimbursementSetup_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);

                            if (varFromAuthorized)
                            {
                                cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                                ViewState["StatusID"] = cmbStatus.SelectedValue;
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Amend_Authorized_Sucessful]["Description"].ToString();
                            }
                            else
                            {
                                BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendedSuccessfully]["Description"].ToString());
                            }
                        }

                        else
                        {
                            Clear_Page_Control();
                            Set_Operation_Button();
                            if (varFromAuthorized)
                            {
                                BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Amend_Authorized_Fail]["Description"].ToString());
                            }
                            else
                            {
                                BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendmentFail]["Description"].ToString());
                            }
                        }
                    }
                    //$$$ If amend is not sucessful
                    else
                    {
                        //$$$ If Unique Key Violation 
                        if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                        {
                            BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                        }
                        //$$$ If Other than Unique Key Violation
                        else
                        {
                            if (varFromAuthorized == true)
                            {
                                BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Amend_Authorized_Fail]["Description"].ToString());
                            }
                            else
                            {
                                BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendmentFail]["Description"].ToString());
                            }
                        }
                    }
                }
                else
                {
                    BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UnChangedRecord]["Description"].ToString());
                }
            }
            catch
            {
                varError_Number = -1;
                if (varFromAuthorized == true)
                {
                    BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Amend_Authorized_Fail]["Description"].ToString());
                }
                else
                {
                    BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendmentFail]["Description"].ToString());
                }
            }
            finally
            {

            }
            return varError_Number;
        }

        protected void cmbAmendmentNo_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbAmendmentNo.SelectedValue == ViewState["RecordWise_Max_Versionno"].ToString())
            {
                Set_Version_Combo(Convert.ToByte(ViewState["RecordWise_Max_Versionno"]));
                Set_Control_Value_From_DataSet((Session["HR_MReimbursementSetup_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
            }
            else
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                objWS_HR = new WS_MetaCube.WS_HR();
                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                DataSet Sql_MyDataSet = new DataSet();
                try
                {
                    //*** Screen wise changes for parameter
                    Sql_MyDataSet = objWS_HR.HR_MReimbursementSetup_Search(BL_Common.Common.Enum_SoftwareSubComponent.HR_MReimbursementSetup, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID,
                        0, txtReimbursementCode.Text.Trim(), "", 0, Convert.ToByte(cmbAmendmentNo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAmendmentNo.SelectedValue), true, 0, 0, 0, 0, 0, "", false, out SQL_MyDataAdapter);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Set_Control_Value_From_DataSet(Sql_MyDataSet, BL_Common.Common.Const_On_First_Record, false);
                        Set_Operation_Button();

                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                        btnSave.Enabled = false;
                        btnSaveAndAuthorize.Enabled = false;
                        btnSave_Top.Enabled = false;
                        btnSaveAndAuthorize_Top.Enabled = false;
                    }
                    //$$$ If in search system not found record
                    else
                    {
                        BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    }
                }
                catch
                {
                    BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                }
                finally
                {
                    objWS_HR = null;
                    Sql_MyDataSet = null;
                    SQL_MyDataAdapter = null;
                }
            }
        }

        #endregion


        protected void btnSave_Click(object sender, EventArgs e)
        {
            //Grid New Code
            if (Page.IsValid)
            {
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    int varReimbursementSetupID = 0;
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
                                        BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                    }
                                }
                                else
                                {
                                    varError_Number = Insert_Record(false, false, out varReimbursementSetupID);
                                }
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Authorize:
                            {
                                Authorize_Record();
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Amend:
                            {
                                if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Amend)
                                {
                                    Update_Record(false);
                                    if (varError_Number == 0)
                                    {
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                    }
                                    else
                                    {
                                        BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                    }
                                }
                                if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Authorize)
                                {
                                    Amend_Record(false);
                                }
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
                    int varReimbursementSetupID = 0;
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
                                    BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Fail]["Description"].ToString());
                                }
                            }
                            else
                            {
                                varError_Number = Insert_Record(false, true, out varReimbursementSetupID);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString();
                                }
                                else
                                {
                                    BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Fail]["Description"].ToString());
                                }
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Amend:
                            if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Authorize)
                            {
                                Amend_Record(true);
                            }
                            else
                            {
                                varError_Number = Update_Record(true);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Sucessful]["Description"].ToString();
                                }
                                else
                                {
                                    BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Fail]["Description"].ToString());
                                }
                            }
                            break;
                    }
                }
            }
        }

        private void Search_Record()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            objWS_HR = new WS_MetaCube.WS_HR();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                //*** Screen wise changes for parameter
                Sql_MyDataSet = objWS_HR.HR_MReimbursementSetup_Search(BL_Common.Common.Enum_SoftwareSubComponent.HR_MReimbursementSetup, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID,
                    0, txtReimbursementCode.Text.Trim(), txtDescription.Text.Trim(), Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue), Convert.ToByte(cmbAmendmentNo.SelectedValue == "" ? Convert.ToByte(BL_Common.Common.Const_Zero_Value_In_String_DataType) : Convert.ToByte(cmbAmendmentNo.SelectedValue)), false,
                    Convert.ToInt32(hdfSalaryHeadID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalaryHeadID.Value),
                    Convert.ToByte(cmbClaimOn.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbClaimOn.SelectedValue),
                    Convert.ToByte(cmbAllotmentType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAllotmentType.SelectedValue),
                    Convert.ToInt32(hdfEligibiltyRuleID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEligibiltyRuleID.Value),
                    Convert.ToByte(cmbClaimForBalance.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbClaimForBalance.SelectedValue), txtComments.Text.Trim(), false,
                    out SQL_MyDataAdapter);

                //$$$ If in search system found records
                if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                {
                    Session["HR_MReimbursementSetup_DataSet"] = Sql_MyDataSet;
                    Session["HR_MReimbursementSetup_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Version_Combo(Convert.ToByte(Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[pvarDataSet_RowCounter]["Amendmentno"]));
                    Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"], true);
                    Set_Operation_Button();

                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                }
            }
            catch
            {
                BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
            }
            finally
            {
                objWS_HR = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }

        }

        protected void txtEligibiltyRuleCode_TextChanged(object sender, EventArgs e)
        {
            if (txtEligibiltyRuleCode.Text != "")
            {
                //DataSet My_DataSet = new DataSet();
                //DataRow My_DataRow;
                //SqlDataAdapter My_SqlDataAdapter;

                //Search.Quick_Search(Session, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule, txtEligibiltyRuleCode.Text.ToString(), true, ref My_DataSet, out My_DataRow, out My_SqlDataAdapter);

                //hdfEligibiltyRuleID.Value = My_DataRow["ID"].ToString();
                //txtEligibiltyRuleCode.Text = My_DataRow["Code"].ToString();
                //txtEligibiltyRuleDescription.Text = My_DataRow["Description"].ToString();
            }
            else
            {
                hdfEligibiltyRuleID.Value = "";
                txtEligibiltyRuleCode.Text = "";
                txtEligibiltyRuleDescription.Text = "";
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            Search_Record();
        }

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);

                Set_Version_Combo(Convert.ToByte((Session["HR_MReimbursementSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[(int)ViewState["DataSet_RowCounter"]]["Amendmentno"]));
                Set_Control_Value_From_DataSet((Session["HR_MReimbursementSetup_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);

                Set_Navigate_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
            }
            catch
            {
                BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
            }
        }

        protected void lnkbtnNext_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] + 1);

                Set_Version_Combo(Convert.ToByte((Session["HR_MReimbursementSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[(int)ViewState["DataSet_RowCounter"]]["Amendmentno"]));
                Set_Control_Value_From_DataSet((Session["HR_MReimbursementSetup_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                Set_Navigate_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
            }
            catch
            {
                BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            DataSet Sql_MyDataSet = new DataSet();

            try
            {
                Sql_MyDataSet = (DataSet)Session["HR_MReimbursementSetup_DataSet"];

                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= (Session["HR_MReimbursementSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(txtRecord.Text) - 1;

                    Set_Version_Combo(Convert.ToByte((Session["HR_MReimbursementSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[(int)ViewState["DataSet_RowCounter"]]["Amendmentno"]));
                    Set_Control_Value_From_DataSet((Session["HR_MReimbursementSetup_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);

                    Set_Navigate_Button();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveDesiredRecord]["Description"].ToString();
                }
                //$$$ If provided record count information is not valid.
                else
                {

                    BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TotalCountExceed]["Description"].ToString());
                }
            }
            catch
            {
                BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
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
            catch
            {
                BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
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
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["HR_MReimbursementSetup_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["HR_MReimbursementSetup_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        }

                        Set_Version_Combo(Convert.ToByte((Session["HR_MReimbursementSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows[(int)ViewState["DataSet_RowCounter"]]["Amendmentno"]));
                        Set_Control_Value_From_DataSet((Session["HR_MReimbursementSetup_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                        Set_Operation_Button();

                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MReimbursementSetup].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString();
                    }
                }
                //$$$ If Screen in insert mode
                else
                {
                    Clear_Page_Control(true);
                    Set_Operation_Button();
                }
            }
            catch
            {
                BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
            }
            finally
            {
                Sql_MyDataSet = null;
            }
        }

        //Grid New Code
        //$$$ In this readonly column information is getting set as well as if user deletes or remove delete checked any record based on this then edit column image should changed.
        protected void grdAvailmentSetup_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column_AvailmentSetup"] == true)
            {
                for (int i = 0; i < grdAvailmentSetup.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdAvailmentSetup, (Session["HR_MReimbursementSetupDetail"] as DataSet).Tables[pconstDataSet_Table_HR_MReimbursementSetup_AvailmentSetup], pconst_grdAvailmentSetup_Edit, pconst_grdAvailmentSetup_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column_AvailmentSetup"] = false;
            }

            //Grid New Code


            ViewState["Set_Edit_Delete_Column_AvailmentSetup"] = true;
            grdAvailmentSetup.Rebind();
        }

        //Grid New Code
        protected void grdAvailmentSetup_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdAvailmentSetup.DataSource = (Session["HR_MReimbursementSetupDetail"] as DataSet).Tables[pconstDataSet_Table_HR_MReimbursementSetup_AvailmentSetup];
            }
        }

        //Grid New Code
        //$$$ Sets edit grid row controls style property as per requirement.
        protected void grdAvailmentSetup_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdAvailmentSetup, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdAvailmentSetup, e, BL_Common.Common.Enum_SoftwareComponent.HR);
            //int varModuleDetailID;
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                ((e.Item as GridEditableItem)[pconst_grdAvailmentSetup_MaximumLimit].Controls[0] as RadNumericTextBox).MinValue = 0;
                ((e.Item as GridEditableItem)[pconst_grdAvailmentSetup_PerClaimLimit].Controls[0] as RadNumericTextBox).MinValue = 0;
                ((e.Item as GridEditableItem)[pconst_grdAvailmentSetup_RepeatClaimInDays].Controls[0] as RadNumericTextBox).MinValue = 0;

                //varModuleDetailID = Convert.ToInt32(((e.Item as GridEditableItem)[pconst_grdAvailmentSetup_AvailmentSetupID].Controls[0] as RadNumericTextBox).Text == "" ? 0.ToString() : ((e.Item as GridEditableItem)[pconst_grdAvailmentSetup_AvailmentSetupID].Controls[0] as RadNumericTextBox).Text);
                if (((e.Item as GridEditableItem)[pconst_grdAvailmentSetup_SerialNo].Controls[0] as RadNumericTextBox).Text != "")
                {
                    hdfSerialNo.Value = ((e.Item as GridEditableItem)[pconst_grdAvailmentSetup_SerialNo].Controls[0] as RadNumericTextBox).Text;
                }
                else
                {
                    hdfSerialNo.Value = (grdAvailmentSetup.Items.Count + 1).ToString();
                }
            }
        }

        protected void grdAvailmentSetup_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["ItemCommon"] = e;

                ((e.Item as GridEditableItem)[pconst_grdAvailmentSetup_Documents].Controls[0] as CheckBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdAvailmentSetup_Documents].Controls[0] as CheckBox).CheckedChanged += new EventHandler(chkDocuments_CheckedChanged);

            }
        }

        //Grid New Code
        protected void grdAvailmentSetup_ItemCommand(object source, GridCommandEventArgs e)
        {
            if (
                   (e.CommandName == RadGrid.PerformInsertCommandName)
                   || (e.CommandName == RadGrid.UpdateCommandName)
                   || (e.CommandName == RadGrid.DeleteCommandName)
                  )
            {
                Update_Single_Row_In_Dataset_AvailmentSetup(e);

                ViewState["Set_Edit_Delete_Column_AvailmentSetup"] = true;

                if (e.Canceled == true)
                {
                    return;
                }

                if (e.CommandName == RadGrid.UpdateCommandName)
                {
                    //ViewState["Set_Edit_Delete_Column_SupportingDocument"] = true;
                    hdfSerialNo.Value = (grdAvailmentSetup.Items[e.Item.ItemIndex][pconst_grdAvailmentSetup_SerialNo].Controls[0] as RadNumericTextBox).Text;

                }

                if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    MarkUnmarkDeleteForGrids();
                    ViewState["Set_Edit_Delete_Column_SupportingDocument"] = true;
                    grdSupportingDocument.Rebind();
                    ViewState["Enable_Edit_Delete_Column"] = false;

                }
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                Session["HR_MReimbursementSetupDetail"] = null;
                Session["HR_MReimbursementSetupDetail"] = (Session["HR_MReimbursementSetupDetail_Original"] as DataSet).Copy();
                ViewState["Set_Edit_Delete_Column_AvailmentSetup"] = true;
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
                ViewState["Set_Edit_Delete_Column_AvailmentSetup"] = true;
                ViewState["Set_Edit_Delete_Column_SupportingDocument"] = true;

                if ((e.CommandName == RadGrid.EditCommandName))
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        hdfSerialNo.Value = (grdAvailmentSetup.Items[e.Item.ItemIndex][pconst_grdAvailmentSetup_SerialNo]).Text;
                        ViewState["Enable_Edit_Delete_Column"] = true;
                        grdSupportingDocument.Rebind();
                    }
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if ((grdAvailmentSetup.EditItems.Count != 0) || (grdAvailmentSetup.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        hdfSerialNo.Value = (grdAvailmentSetup.Items.Count + 1).ToString();
                        //ViewState["Enable_Edit_Delete_Column"] = true;
                        grdSupportingDocument.Rebind();
                    }

                }

                if (e.CommandName == RadGrid.CancelCommandName)
                {
                    ViewState["Enable_Edit_Delete_Column"] = false;

                    hdfSerialNo.Value = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    grdSupportingDocument.Rebind();
                }
            }

            if (e.CommandName == "RowClick")
            {
                hdfSerialNo.Value = (grdAvailmentSetup.Items[e.Item.ItemIndex][pconst_grdAvailmentSetup_SerialNo]).Text;
                //ViewState["Set_Edit_Delete_Column_SupportingDocument"] = false;
                ViewState["Enable_Edit_Delete_Column"] = false;
                grdSupportingDocument.Rebind();
            }
        }

        private void MarkUnmarkDeleteForGrids()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                SQL_MyDataSet_Detail_Information = (DataSet)Session["HR_MReimbursementSetupDetail_SupportingDocument"];
                DataRow[] dr;//(Session["HR_MReimbursementSetupDetail_SupportingDocument"] as DataSet).Tables[0].Select("AvailmentSetupID = " + Convert.ToInt32(hdfDetailID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDetailID.Value) + " and  AvailmentSetupSerialNo = " + Convert.ToInt32(hdfSerialNo.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSerialNo.Value));
                dr = (Session["HR_MReimbursementSetupDetail_SupportingDocument"] as DataSet).Tables[0].Select("AvailmentSetupSerialNo = " + Convert.ToInt32(hdfSerialNo.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSerialNo.Value));
                for (int i = 0; i < dr.Length; i++)
                {
                    dr[i][pconst_grdSupportingDocument_Delete] = Convert.ToBoolean(ViewState["Item_Deleted"]);
                }
                SQL_MyDataSet_Detail_Information.AcceptChanges();
                Session["HR_MReimbursementSetupDetail_SupportingDocument"] = SQL_MyDataSet_Detail_Information;
                ViewState["Set_Edit_Delete_Column_SupportingDocument"] = true;
            }
            catch
            {
                BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        protected void grdSupportingDocument_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdSupportingDocument.DataSource = (Session["HR_MReimbursementSetupDetail_SupportingDocument"] as DataSet).Tables[0].Select("AvailmentSetupSerialNo = " + Convert.ToInt16(hdfSerialNo.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSerialNo.Value));
            }
        }



        protected void grdSupportingDocument_ItemCommand(object source, GridCommandEventArgs e)
        {
            try
            {
                //$$$ If New row or exiting row information confirmed by user
                if (
                    (e.CommandName == RadGrid.PerformInsertCommandName)
                    || (e.CommandName == RadGrid.UpdateCommandName)
                    || (e.CommandName == RadGrid.DeleteCommandName)
                   )
                {
                    Update_Single_Row_In_Dataset_SupportingDocument(e);
                }
                else if (e.CommandName == RadGrid.RebindGridCommandName)
                {
                    Session["HR_MReimbursementSetupDetail_SupportingDocument"] = null;
                    Session["HR_MReimbursementSetupDetail_SupportingDocument"] = (Session["HR_MReimbursementSetupDetail_SupportingDocument_Original"] as DataSet).Copy();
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


                    ViewState["Set_Edit_Delete_Column_SupportingDocument"] = true;

                    if (Convert.ToBoolean(ViewState["Enable_Edit_Delete_Column"]) == false)
                    {
                        e.Canceled = true;
                    }
                    else if (e.CommandName == RadGrid.EditCommandName)
                    {
                        if (e.Item.OwnerTableView.IsItemInserted == true)
                        {
                            e.Canceled = true;
                        }
                    }
                    else if (e.CommandName == RadGrid.InitInsertCommandName)
                    {
                        if ((grdSupportingDocument.EditItems.Count != 0) || (grdSupportingDocument.MasterTableView.IsItemInserted == true))
                        {
                            e.Canceled = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                throw ex;
            }
        }

        protected void grdSupportingDocument_PreRender(object source, EventArgs e)
        {
            try
            {

                if ((bool)ViewState["Set_Edit_Delete_Column_SupportingDocument"] == true)
                {
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["HR_MReimbursementSetupDetail_SupportingDocument"];
                    DataRow[] MyDataRow_FilteredRows;
                    DataRow[] drSupportingDocument;
                    //MyDataRow_FilteredRows = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MReimbursementSetup_SupportingDocument].Select("ModuleDetailID=" + Convert.ToInt32(ViewState["GoodsReceipt_DetailID"].ToString().Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["GoodsReceipt_DetailID"].ToString().Trim()) + " and ModuleSerialNo = " + Convert.ToInt32(ViewState["GoodsReceipt_Detail_SerialNo"].ToString().Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["GoodsReceipt_Detail_SerialNo"].ToString().Trim()));
                    // MyDataRow_FilteredRows = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MReimbursementSetup_SupportingDocument].Select("ModuleDetailID=" + Convert.ToInt32(hdfDetailID.Value) + " and ModuleSerialNo = " + Convert.ToInt32(hdfSerialNo.Value));
                    MyDataRow_FilteredRows = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MReimbursementSetup_SupportingDocument].Select("AvailmentSetupSerialNo = " + Convert.ToInt32(hdfSerialNo.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSerialNo.Value));

                    if (MyDataRow_FilteredRows.Length > 0)
                    {
                        DataTable dtSupportingDocument = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MReimbursementSetup_SupportingDocument].Copy();
                        dtSupportingDocument.TableName = "SupportingDocument";
                        dtSupportingDocument.Rows.Clear();
                        drSupportingDocument = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MReimbursementSetup_SupportingDocument].Select("AvailmentSetupSerialNo = " + Convert.ToInt32(hdfSerialNo.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSerialNo.Value));

                        for (int i = 0; i < MyDataRow_FilteredRows.Length; i++)
                        {
                            drSupportingDocument[i] = dtSupportingDocument.NewRow();
                            for (int j = 0; j < MyDataRow_FilteredRows[i].ItemArray.Length; j++)
                            {
                                drSupportingDocument[i][j] = MyDataRow_FilteredRows[i].ItemArray[j];

                            }
                            dtSupportingDocument.Rows.Add(drSupportingDocument[i]);
                        }

                        for (int i = 0; i < grdSupportingDocument.Items.Count; i++)
                        {
                            // grdSupportingDocument.Items[i][pconst_grdSupportingDocument_AvailmentSetupSerialNo].Text = Convert.ToString((grdSupportingDocument.CurrentPageIndex * grdSupportingDocument.PageSize) + (i + 1));
                            BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdSupportingDocument ,dtSupportingDocument, pconst_grdSupportingDocument_Edit, pconst_grdSupportingDocument_Delete, i);
                        }
                        ViewState["Set_Edit_Delete_Column_SupportingDocument"] = false;

                    }
                }
            }
            catch (Exception ex)
            {
                BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                throw ex;
            }
        }


        protected void grdSupportingDocument_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdSupportingDocument, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdSupportingDocument, e, BL_Common.Common.Enum_SoftwareComponent.HR);

        }
        protected void grdSupportingDocument_ItemCreated(object sender, GridItemEventArgs e)
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    Session["SupportingDocument"] = e;
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        ((e.Item as GridEditableItem)[pconst_grdSupportingDocument_RequiredDocumentUserDefineTypeCode].Controls[0] as TextBox).AutoPostBack = true;
                        ((e.Item as GridEditableItem)[pconst_grdSupportingDocument_RequiredDocumentUserDefineTypeCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtRequiredDocumentUserDefineTypeCode_TextChanged);

                    }
                    else
                    {
                        ((e.Item as GridEditableItem)[pconst_grdSupportingDocument_Description].Controls[0] as TextBox).AutoPostBack = true;
                        ((e.Item as GridEditableItem)[pconst_grdSupportingDocument_Description].Controls[0] as TextBox).TextChanged += new EventHandler(txtRequiredDocumentUserDefineTypeCode_TextChanged);

                    }

                }
            }
            catch (Exception ex)
            {
                BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                throw ex;
            }
        }

        //Grid New Code
        private void Display_Message_For_Compulsary_Column_SupportingDocument(string varColumnUniqueName)
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                if (varColumnUniqueName == pconst_grdSupportingDocument_RequiredDocumentUserDefineTypeID)
                {
                    BL_Common.Error_Message.ShowAlert((Session["HR_MReimbursementSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSupportingDocument, 0, pconst_grdSupportingDocument_RequiredDocumentUserDefineTypeCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSupportingDocument, 0, pconst_grdSupportingDocument_Description, false);
                    }
                }

            }
            catch (Exception ex)
            {
                BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                throw ex;
            }
        }

        protected void txtRequiredDocumentUserDefineTypeCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataSet My_DataSet = new DataSet(); 
            //DataRow My_DataRow; 
            //SqlDataAdapter My_SqlDataAdapter;

            if ((sender as TextBox).Text != "")
            {
                //Search.Quick_Search(Session, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, (sender as TextBox).Text.Trim(), true, ref My_DataSet, out My_DataRow, out My_SqlDataAdapter, BL_Common.Common.Enum_SoftwareSubComponent.HR_MAvailmentsetup_DocumentDetail, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, "", (sender as TextBox).Text.Trim(), false, true);
                //(varGridEditableItem[pconst_grdSupportingDocument_RequiredDocumentUserDefineTypeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                //(varGridEditableItem[pconst_grdSupportingDocument_RequiredDocumentUserDefineTypeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                //(varGridEditableItem[pconst_grdSupportingDocument_Description].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            }
            else
            {
                (varGridEditableItem[pconst_grdSupportingDocument_RequiredDocumentUserDefineTypeID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdSupportingDocument_RequiredDocumentUserDefineTypeCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdSupportingDocument_Description].Controls[0] as TextBox).Text = "";
            }
            (sender as TextBox).Focus();
        }


        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName)
        {
            try
            {
                if (varColumnUniqueName == pconst_grdAvailmentSetup_ClaimForID)
                {
                    BL_Common.Error_Message.ShowAlert((Session["HR_MReimbursementSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAvailmentSetup, 0, pconst_grdAvailmentSetup_ClaimForID, false);

                }
            }
            catch (Exception ex)
            {
                BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                throw ex;
            }
        }

        private void Update_Single_Row_In_Dataset_SupportingDocument(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (Session["HR_MReimbursementSetupDetail_SupportingDocument"] as DataSet);
                    DataRow[] dr = SQL_MyDataSet_Detail_Information.Tables[0].Select("AvailmentSetupSerialNo = " + Convert.ToInt16(hdfSerialNo.Value));
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                    }
                    else
                    {
                        DataSet_Row = dr[e.Item.ItemIndex];
                    }

                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column_SupportingDocument(varCompulsary_Column_UniqueName);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Item.OwnerTableView.IsItemInserted)
                        {
                            DataSet_Row[pconst_grdSupportingDocument_Delete] = false;
                            DataSet_Row[pconst_grdSupportingDocument_Edit] = false;

                            DataSet_Row[pconst_grdSupportingDocument_AvailmentSetupSerialNo] = hdfSerialNo.Value;

                            SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);
                            Session["HR_MReimbursementSetupDetail_SupportingDocument"] = SQL_MyDataSet_Detail_Information;
                            grdSupportingDocument.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MReimbursementSetup_SupportingDocument].Rows.Count;
                        }
                        else
                        {
                            DataSet_Row[pconst_grdSupportingDocument_AvailmentSetupSerialNo] = hdfSerialNo.Value;
                            DataSet_Row[pconst_grdSupportingDocument_Edit] = true;
                            Session["HR_MReimbursementSetupDetail_SupportingDocument"] = SQL_MyDataSet_Detail_Information;
                        }
                    }
                }
                else
                {
                    DataRow[] dr;
                    SQL_MyDataSet_Detail_Information = (Session["HR_MReimbursementSetupDetail_SupportingDocument"] as DataSet);
                    dr = (Session["HR_MReimbursementSetupDetail_SupportingDocument"] as DataSet).Tables[0].Select("AvailmentSetupSerialNo = " + Convert.ToInt16(hdfSerialNo.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSerialNo.Value));
                    dr[(grdSupportingDocument.CurrentPageIndex * grdSupportingDocument.PageSize) + e.Item.ItemIndex][pconst_grdSupportingDocument_Delete] = !Convert.ToBoolean(dr[(grdSupportingDocument.CurrentPageIndex * grdSupportingDocument.PageSize) + e.Item.ItemIndex][pconst_grdSupportingDocument_Delete]);
                    Session["HR_MReimbursementSetupDetail_SupportingDocument"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch
            {
                e.Canceled = true;
                BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        private void Update_Single_Row_In_Dataset_AvailmentSetup(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["HR_MReimbursementSetupDetail"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MReimbursementSetup_AvailmentSetup].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MReimbursementSetup_AvailmentSetup].Rows[e.Item.ItemIndex];
                    }

                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);



                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false) ///New added @@@@@@@@
                        {///New added @@@@@@@@
                            ViewState["Detail_Info_Changed"] = true;
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                DataSet_Row[pconst_grdAvailmentSetup_Delete] = false;
                                DataSet_Row[pconst_grdAvailmentSetup_ColIndex_AvailmentSetupID] = 0;
                                // DataSet_Row[pconst_grdAvailmentSetup_SerialNo] = grdAvailmentSetup.Items.Count + 1;
                                hdfSerialNo.Value = (grdAvailmentSetup.Items.Count + 1).ToString();
                                DataSet_Row[pconst_grdAvailmentSetup_SerialNo] = hdfSerialNo.Value;
                                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MReimbursementSetup_AvailmentSetup].Rows.Add(DataSet_Row);

                                Session["HR_MReimbursementSetupDetail"] = SQL_MyDataSet_Detail_Information;
                                grdAvailmentSetup.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MReimbursementSetup_AvailmentSetup].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdAvailmentSetup_Edit] = true;
                                Session["HR_MReimbursementSetupDetail"] = SQL_MyDataSet_Detail_Information;
                            }
                        }///New added @@@@@@@@
                    }
                }
                else
                {
                    ViewState["Detail_Info_Changed"] = true;
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["HR_MReimbursementSetupDetail"];
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MReimbursementSetup_AvailmentSetup].Rows[(grdAvailmentSetup.CurrentPageIndex * grdAvailmentSetup.PageSize) + e.Item.ItemIndex][pconst_grdAvailmentSetup_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MReimbursementSetup_AvailmentSetup].Rows[(grdAvailmentSetup.CurrentPageIndex * grdAvailmentSetup.PageSize) + e.Item.ItemIndex][pconst_grdAvailmentSetup_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MReimbursementSetup_AvailmentSetup].Rows[(grdAvailmentSetup.CurrentPageIndex * grdAvailmentSetup.PageSize) + e.Item.ItemIndex][pconst_grdAvailmentSetup_Delete].ToString()));
                    ViewState["Item_Deleted"] = Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdAvailmentSetup.CurrentPageIndex * grdAvailmentSetup.PageSize) + e.Item.ItemIndex][pconst_grdAvailmentSetup_Delete]);
                    Session["HR_MReimbursementSetupDetail"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch
            {
                e.Canceled = true;
                BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }


        protected void txtSalaryHeadCode_TextChanged(object sender, EventArgs e)
        {
            if (txtSalaryHeadCode.Text != "")
            {
                DataSet My_DataSet = new DataSet(); 
                //DataRow My_DataRow; 
                //SqlDataAdapter My_SqlDataAdapter;
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                //Search.Quick_Search(Session, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead, txtSalaryHeadCode.Text.ToString(), true, ref My_DataSet, out My_DataRow, out My_SqlDataAdapter, BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, 0, "", txtSalaryHeadCode.Text.ToString(), "", 0, false, false, true, "", true);

                //hdfSalaryHeadID.Value = My_DataRow["ID"].ToString();
                //txtSalaryHeadCode.Text = My_DataRow["Code"].ToString();
                //txtSalaryHeadDescription.Text = My_DataRow["Description"].ToString();
            }
            else
            {
                hdfSalaryHeadID.Value = "";
                txtSalaryHeadCode.Text = "";
                txtSalaryHeadDescription.Text = "";
            }
        }

        protected void dsClaimForID_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsClaimForID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_hr_reimbursementavailment_claimfor);
        }

        protected void dsClaimTypeID_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsClaimTypeID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_hr_reimbursementavailment_claimtype);
        }


        protected void chkCarryOver_CheckChanged(object sender, EventArgs e)
        {
            checkCarryoverChange();
        }

        protected void chkDocuments_CheckedChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as CheckBox).NamingContainer as GridEditableItem;

            if ((sender as CheckBox).Checked == true)
            {
                //ViewState["Enable_Edit_Delete_Column"] = true;
                ViewState["Enable_Edit_Delete_Column"] = true;
                ViewState["Item_Deleted"] = false;
                MarkUnmarkDeleteForGrids();
                grdSupportingDocument.Rebind();
            }
            else
            {
                //ViewState["Enable_Edit_Delete_Column"] = false;
                ViewState["Enable_Edit_Delete_Column"] = false;
                ViewState["Item_Deleted"] = true;
                MarkUnmarkDeleteForGrids();
                grdSupportingDocument.Rebind();
            }
        }

        private void checkCarryoverChange()
        {
            txtCarryOverLowerLimit.Text = "";
            txtCarryOverUpperLimit.Text = "";

            if (chkCarryOver.Checked == true)
            {
                txtCarryOverLowerLimit.ReadOnly = false;
                txtCarryOverUpperLimit.ReadOnly = false;
            }
            else
            {
                txtCarryOverLowerLimit.ReadOnly = true;
                txtCarryOverUpperLimit.ReadOnly = true;
            }
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList arr = new ArrayList();

            if (Session[BL_Common.Common.Const_Search_Component_Result_Session] != null)
            {
                string[] split = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
                if (split.Length > 1)
                {
                    if (Convert.ToInt16(split[0].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : split[0].ToString()) == (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead)
                    {
                        if (split[1].ToString() == txtSalaryHeadCode.ID.ToString())
                        {
                            arr.Add(txtSalaryHeadCode);
                            arr.Add(txtSalaryHeadDescription);
                            arr.Add(hdfSalaryHeadID);
                        }
                    }

                    if (Convert.ToInt16(split[0].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : split[0].ToString()) == (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule)
                    {
                        if (split[1].ToString() == txtEligibiltyRuleCode.ID.ToString())
                        {
                            arr.Add(txtEligibiltyRuleCode);
                            arr.Add(txtEligibiltyRuleDescription);
                            arr.Add(hdfEligibiltyRuleID);

                        }
                    }

                    if (Convert.ToInt16(split[0].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : split[0].ToString()) == (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MReimbursementSetup)
                    {
                        if (split[1].ToString() == txtReimbursementCode.ID.ToString())
                        {
                            arr.Add(txtReimbursementCode);
                            arr.Add(null);
                            arr.Add(null);

                        }
                    }

                    BL_Common.Form_Common_Method.Get_Search_Component_Value((Session[BL_Common.Common.Const_Search_Component_Result_Session] as DataSet).Tables[0], arr, Convert.ToInt16(split[0].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : split[0].ToString()));

                }

            }
            Session[BL_Common.Common.Const_Search_Component_Result_Session] = null;
            Session[BL_Common.Common.Const_Search_Component_Session] = null;
            hdfSoftwareSubComponentID.Value = "";
        }
    }
}