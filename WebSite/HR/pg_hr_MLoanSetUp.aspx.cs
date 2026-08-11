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
    public partial class pg_hr_MLoanSetUp : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_HR_MLoanSetup = 0;
        const byte pconstDataSet_Table_HR_MLoanSetup_Detail = 0;

        WS_MetaCube.WS_HR objWS_HR;
        int pvarDataSet_RowCounter;

        //const string pconst_grdSupportingDocument_Select = "Select";
        //const string pconst_grdSupportingDocument_LoanSetupID = "LoanSetupID";
        //const string pconst_grdSupportingDocument_SupportedDocumentUserDefineTypeID = "SupportedDocumentUserDefineTypeID";
        //const string pconst_grdSupportingDocument_SupportedDocumentUserDefineTypeCode = "SupportedDocumentUserDefineTypeCode";
        //const string pconst_grdSupportingDocument_Description = "SupportedDocumentUserDefineType";
        //const string pconst_grdSupportingDocument_Description1 = "SupportedDocumentUserDefineType1";
        //const string pconst_grdSupportingDocument_IsMandatory = "IsMandatory";
        //const string pconst_grdSupportingDocument_Createdby = "Createdby";
        //const string pconst_grdSupportingDocument_CreationDate = "CreationDate";
        //const string pconst_grdSupportingDocument_ModifyBy = "ModifyBy";
        //const string pconst_grdSupportingDocument_ModificationDate = "ModificationDate";

        //const int pconst_grdSupportingDocument_ColIndex_Select = 0;
        //const int pconst_grdSupportingDocument_ColIndex_LoanSetupID = 1;
        //const int pconst_grdSupportingDocument_ColIndex_SupportedDocumentUserDefineTypeID = 2;
        //const int pconst_grdSupportingDocument_ColIndex_SupportedDocumentUserDefineTypeCode = 3;
        //const int pconst_grdSupportingDocument_ColIndex_Description = 4;
        //const int pconst_grdSupportingDocument_ColIndex_Description1 = 5;
        //const int pconst_grdSupportingDocument_ColIndex_IsMandatory = 6;
        //const int pconst_grdSupportingDocument_ColIndex_Createdby = 7;
        //const int pconst_grdSupportingDocument_ColIndex_CreationDate = 8;
        //const int pconst_grdSupportingDocument_ColIndex_ModifyBy = 9;
        //const int pconst_grdSupportingDocument_ColIndex_ModificationDate = 10;


        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                rqfvLoanCode.ErrorMessage = (Session["HR_MLoanSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvDescription.ErrorMessage = (Session["HR_MLoanSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvStatusID.ErrorMessage = (Session["HR_MLoanSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvIntrestRate.ErrorMessage = (Session["HR_MLoanSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvFrequency.ErrorMessage = (Session["HR_MLoanSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                rqfvDisbursementElement.ErrorMessage = (Session["HR_MLoanSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                rqfvPrincipalRecovery.ErrorMessage = (Session["HR_MLoanSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
                rqfvInterestRecovery.ErrorMessage = (Session["HR_MLoanSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString();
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
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["HR_MLoanSetup_DataSet"] == null ? null : (Session["HR_MLoanSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MLoanSetup]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["HR_MLoanSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["HR_MLoanSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton, (Session["HR_MLoanSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Amend_Combo

        private void Set_Amendment_Combo(byte varAmendmentno)
        {
            cmbAmendmentNo.Items.Clear();
            for (int i = Convert.ToByte(varAmendmentno); i >= 0; i--)
            {
                if (varAmendmentno == 0)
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
            cmbAmendmentNo.SelectedValue = varAmendmentno.ToString();
            ViewState["RecordWise_Max_Amendmentno"] = cmbAmendmentNo.SelectedValue;
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {
            try
            {


                if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], false, (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndActivate ? true : false), (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["HR_MLoanSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    cmbStatus.Focus();
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if ((txtMinimumNoOfPrincipalInstallments.Text != "") && (txtMaximumNoOfPrincipalInstallments.Text != ""))
                {
                    if (Convert.ToDecimal(txtMinimumNoOfPrincipalInstallments.Text) > Convert.ToDecimal(txtMaximumNoOfPrincipalInstallments.Text))
                    {
                        BL_Common.Error_Message.ShowAlert((Session["HR_MLoanSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }

                if ((txtMinimumNoOfInterestInstallments.Text != "") && (txtMaximumNoOfInterestInstallments.Text != ""))
                {
                    if (Convert.ToDecimal(txtMinimumNoOfInterestInstallments.Text) > Convert.ToDecimal(txtMaximumNoOfInterestInstallments.Text))
                    {
                        BL_Common.Error_Message.ShowAlert((Session["HR_MLoanSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;

                //if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["HR_MLoanSetupDetail"] as DataSet).Tables[0], pconst_grdSupportingDocument_Select) == false)
                //{
                //    BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());

                //    grdSupportingDocument.Focus();
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                //for (int i = 0; i < grdSupportingDocument.Items.Count; i++)
                //{
                //    if ((Convert.ToBoolean((Session["HR_MLoanSetupDetail"] as DataSet).Tables[0].Rows[i][pconst_grdSupportingDocument_IsMandatory]) == true) && (Convert.ToBoolean((Session["HR_MLoanSetupDetail"] as DataSet).Tables[0].Rows[i][pconst_grdSupportingDocument_Select]) == false))
                //    {
                //        BL_Common.Error_Message.ShowAlert((Session["HR_MLoanSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }
                //}

            }
            catch
            {
                BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        protected void Set_MultiLanguage_Attribute()
        {
            btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MLoanSetup) + ",'" + ViewState["LoanSetupID"].ToString() + "','" + ViewState["ReferenceID"].ToString() + "',0,true,0)");
        }

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet(DataSet Sql_MyDataSet, int varRowCounter, bool Max_Amendment_No)
        {
            try
            {
                pvarDataSet_RowCounter = varRowCounter;

                //*** Screen wise changes
                ViewState["LoanSetupID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["LoanSetupID"].ToString();
                hdfLoanID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["LoanSetupID"].ToString();
                hdfParentLoanId.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["ParentLoanSetupID"].ToString();

                txtLoanCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                txtDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["Description"].ToString();

                cmbStatus.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();
                ViewState["StatusID"] = Convert.ToByte(cmbStatus.SelectedValue);
                cmbAmendmentNo.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["AmendmentNo"].ToString();
                ViewState["AmendmentNo"] = Convert.ToByte(cmbAmendmentNo.SelectedValue);

                chkDeactivate.Checked = Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["Deactivate"]);

                hdfEligibiltyRuleID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["ParentEligibilityAndRecoveryRuleID"].ToString();
                txtEligibiltyRuleCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["ParentEligibilityAndRecoveryRuleCode"].ToString();
                txtEligibiltyRuleDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["ParentEligibilityAndRecoveryRule"].ToString();

                txtIntrestRate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["InterestRate"].ToString();
                cmbFrequency.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["DurationID"].ToString();

                txtMinimumNoOfPrincipalInstallments.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["MinimumNoOfPrincipalInstalments"].ToString();
                txtMinimumNoOfInterestInstallments.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["MinimumNoOfInterestInstalments"].ToString();
                txtMaximumNoOfPrincipalInstallments.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["MaximumNoOfPrincipalInstalments"].ToString();
                txtMaximumNoOfInterestInstallments.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["MaximumNoOfInterestInstalments"].ToString();

                hdfDisbursementElementID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["DisbursementSalaryHeadID"].ToString();
                txtDisbursementElementCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["DisbursementSalaryHeadCode"].ToString();
                txtDisbursementElementDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["DisbursementSalaryHead"].ToString();

                hdfPrincipalRecoveryID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["PrincipalRecoverySalaryHeadID"].ToString();
                txtPrincipalRecoveryCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["PrincipalRecoverySalaryHeadCode"].ToString();
                txtPrincipalRecoveryDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["PrincipalRecoverySalaryHead"].ToString();

                hdfInterestRecoveryID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["InterestRecoverySalaryHeadID"].ToString();
                txtInterestRecoveryCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["InterestRecoverySalaryHeadCode"].ToString();
                txtInterestRecoveryDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["InterestRecoverySalaryHead"].ToString();

                hdfPenalInterestRecoveryID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["PanelInterestRecoverySalaryHeadID"].ToString();
                txtPenalInterestRecoveryCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["PanelInterestRecoverySalaryHeadCode"].ToString();
                txtPenalInterestRecoveryDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["PanelInterestRecoverySalaryHead"].ToString();

                txtComments.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["Comments"].ToString();
                //*** Screen wise changes

                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();

                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows.Count.ToString();

                ViewState["Set_Edit_Delete_Column"] = true;
                SetRelatedButtonsAttributes();

                if (Max_Amendment_No == true)
                {
                    ViewState["AmendmentNo"] = Convert.ToByte(cmbAmendmentNo.SelectedValue);
                    txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                    lblRecord.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows.Count.ToString();
                }
                cmbAmendmentNo.Enabled = true;

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MLoanSetup)] = null;
                Set_MultiLanguage_Attribute();

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtLoanCode);

                //                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise(pnlOperationButton, (Session["HR_MLoanSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["StatusID"]));
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
            finally
            {
                Sql_MyDataSet = null;
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varLoanSetupID, bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                objWS_HR = new WS_MetaCube.WS_HR();

                SQL_MyDataSet_Detail_Information = objWS_HR.HR_MLoanSetup_Search_Detail_Information(varLoanSetupID);

                Session["HR_MLoanSetupDetail"] = SQL_MyDataSet_Detail_Information;
                Session["HR_MLoanSetupDetail_Original"] = SQL_MyDataSet_Detail_Information.Copy();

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

        private void Set_Grid_Value_From_DataSet(int varLoanSetupID, bool varFromPageLoad)
        {
            //try
            //{
            //    if (Search_Detail_Information(varLoanSetupID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            //    {
            //        grdSupportingDocument.DataSource = (Session["HR_MLoanSetupDetail"] as DataSet).Tables[pconstDataSet_Table_HR_MLoanSetup_Detail];
            //        grdSupportingDocument.VirtualItemCount = (Session["HR_MLoanSetupDetail"] as DataSet).Tables[pconstDataSet_Table_HR_MLoanSetup_Detail].Rows.Count;

            //        grdSupportingDocument.CurrentPageIndex = 0;
            //        grdSupportingDocument.DataBind();
            //    }
            //}
            //catch (Exception ex)
            //{
            //    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString();
            //    throw ex;
            //}
        }

        #endregion


        private void SetRelatedButtonsAttributes()
        {
            ActivateDeactivateRelatedButtons(true);
            lnkbtnSupportingDocumentDetail.Attributes.Add("OnClick", "Open_SupportingDocumentDetail(" + Convert.ToInt32(ViewState["LoanSetupID"]) + " ,'" + txtLoanCode.Text + "','" + txtDescription.Text + "'," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MLoanSetup) + ")");
        }

        private void ActivateDeactivateRelatedButtons(bool varActivate)
        {
            if (varActivate == true)
            {
                lnkbtnSupportingDocumentDetail.Enabled = true;
            }
            else
            {
                lnkbtnSupportingDocumentDetail.Attributes.Remove("OnClick");
                lnkbtnSupportingDocumentDetail.Enabled = false;
            }
        }

        #region Update_Into_DataSet

        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (DataSet)Session["HR_MLoanSetup_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes

                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["Code"] = txtLoanCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["Description"] = txtDescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["StatusID"] = ViewState["StatusID"];
                //                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["AmendmentNo"] = ViewState["AmendmentNo"];
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["AmendmentNo"] = ViewState["RecordWise_Max_Amendmentno"];

                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["ParentEligibilityAndRecoveryRuleID"] = hdfEligibiltyRuleID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["ParentEligibilityAndRecoveryRuleCode"] = txtEligibiltyRuleCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["ParentEligibilityAndRecoveryRule"] = txtEligibiltyRuleDescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["InterestRate"] = txtIntrestRate.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["DurationID"] = cmbFrequency.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["MinimumNoOfPrincipalInstalments"] = txtMinimumNoOfPrincipalInstallments.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["MinimumNoOfInterestInstalments"] = txtMinimumNoOfInterestInstallments.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["MaximumNoOfPrincipalInstalments"] = txtMaximumNoOfPrincipalInstallments.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["MaximumNoOfInterestInstalments"] = txtMaximumNoOfInterestInstallments.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["DisbursementSalaryHeadID"] = hdfDisbursementElementID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["DisbursementSalaryHeadCode"] = txtDisbursementElementCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["DisbursementSalaryHead"] = txtDisbursementElementDescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["PrincipalRecoverySalaryHeadID"] = hdfPrincipalRecoveryID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["PrincipalRecoverySalaryHeadCode"] = txtPrincipalRecoveryCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["PrincipalRecoverySalaryHead"] = txtPrincipalRecoveryDescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["InterestRecoverySalaryHeadID"] = hdfInterestRecoveryID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["InterestRecoverySalaryHeadCode"] = txtInterestRecoveryCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["InterestRecoverySalaryHead"] = txtInterestRecoveryDescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["PanelInterestRecoverySalaryHeadID"] = hdfPenalInterestRecoveryID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["PanelInterestRecoverySalaryHeadCode"] = txtPenalInterestRecoveryCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["PanelInterestRecoverySalaryHead"] = txtPenalInterestRecoveryDescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["Comments"] = txtComments.Text;
                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["HR_MLoanSetup_DataSet"] = Sql_MyDataSet;
            }
            catch
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString();
                varReturnVal = false;
            }
            finally
            {
                Sql_MyDataSet = null;
            }

            return varReturnVal;
        }

        #endregion


        #region Clear_Page_Control

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            try
            {
                txtLoanCode.Text = "";
                txtDescription.Text = "";
                cmbStatus.SelectedValue = "";
                cmbAmendmentNo.SelectedValue = "";
                cmbAmendmentNo.Items.Clear();
                hdfEligibiltyRuleID.Value = "";
                txtEligibiltyRuleCode.Text = "";
                txtEligibiltyRuleDescription.Text = "";
                txtIntrestRate.Text = "";
                cmbFrequency.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtMinimumNoOfPrincipalInstallments.Text = "";
                txtMinimumNoOfInterestInstallments.Text = "";
                txtMaximumNoOfPrincipalInstallments.Text = "";
                txtMaximumNoOfInterestInstallments.Text = "";
                hdfDisbursementElementID.Value = "";
                txtDisbursementElementCode.Text = "";
                txtDisbursementElementDescription.Text = "";
                hdfPrincipalRecoveryID.Value = "";
                txtPrincipalRecoveryCode.Text = "";
                txtPrincipalRecoveryDescription.Text = "";
                hdfInterestRecoveryID.Value = "";
                txtInterestRecoveryCode.Text = "";
                txtInterestRecoveryDescription.Text = "";
                hdfPenalInterestRecoveryID.Value = "";
                txtPenalInterestRecoveryCode.Text = "";
                txtPenalInterestRecoveryDescription.Text = "";
                txtComments.Text = "";

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModifyBy.Text = "";
                lblModificationDate.Text = "";
                lblRecord.Text = "";
                txtRecord.Text = "";

                ViewState["LoanSetupID"] = 0;
                ViewState["StatusID"] = 0;
                ViewState["ScreenInEditMode"] = false;
                ViewState["Set_Edit_Delete_Column"] = false;
                ViewState["Detail_Info_Changed"] = false;
                ViewState["AmendmentNo"] = 0;
                ViewState["RecordWise_Max_Amendmentno"] = 0;
                ViewState["DataSet_RowCounter"] = -1;

                Session["HR_MLoanSetup_DataAdapter"] = null;
                Session["HR_MLoanSetup_DataSet"] = null;

                ActivateDeactivateRelatedButtons(false);
                //Set_Grid_Value_From_DataSet((int)ViewState["LoanSetupID"], false);
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MLoanSetup)] = null;
                Set_MultiLanguage_Attribute();

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Screen_Default_Information();
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtLoanCode);
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtLoanCode);
                throw ex;
            }
        }

        #endregion

        #region Fill_Combo

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MLoanSetup), objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbFrequency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_duration, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MLoanSetup_Frequency), objLogin_Information.LoginLanguageID, true);
        }

        #endregion

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False",null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MLoanSetup, txtLoanCode, txtLoanCode.ID, imgbtnLoanCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead, txtDisbursementElementCode, txtDisbursementElementCode.ID, imgbtnDisbursementElement.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead, txtPrincipalRecoveryCode, txtPrincipalRecoveryCode.ID, imgbtnPrincipalRecovery.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead, txtInterestRecoveryCode, txtInterestRecoveryCode.ID, imgbtnInterestRecovery.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead, txtPenalInterestRecoveryCode, txtPenalInterestRecoveryCode.ID, imgbtnPenalInterestRecovery.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule, txtEligibiltyRuleCode, txtEligibiltyRuleCode.ID, imgbntEligibiltyRuleCode.ID, "", 0, "");
        }

        protected void Set_Screen_Default_Information()
        {
            //dtpEffectiveFrom.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_HR = new WS_MetaCube.WS_HR();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    SQL_MyScreenInitialInformation_DataSet = objWS_HR.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_MLoanSetup, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["HR_MLoanSetup_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.LoginLanguageID != (byte)BL_Common.Common.Enum_Auto_Common_Language.English))
                    {
                        BL_Common.Form_Common_Method.Set_Screen_Control_Text(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmMLoanSetup);
                    }


                    ViewState["LoanSetupID"] = 0;
                    ViewState["ReferenceID"] = 0;
                    ViewState["StatusID"] = 0;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["AmendmentNo"] = 0;
                    ViewState["RecordWise_Max_Amendmentno"] = 0;
                    ViewState["ConfirmationPostBack"] = false;

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["Set_Edit_Delete_Column"] = false;
                    ViewState["Search_From_TextChange"] = false;
                    ViewState["Detail_Info_Changed"] = false;

                    Fill_Combo();
                    Set_Validator_Error_Message();

                    Set_MultiLanguage_Attribute();
                    Set_Operation_Button();
                    Set_Screen_Default_Information();
                    Set_Atribute_For_Search_Component_And_Link_Window();


                    //Set_Grid_Value_From_DataSet((int)ViewState["LoanSetupID"], true);

                    if (SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows.Count != 0)
                    {
                        if (((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtype"] == false) && ((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtypeIsDefault"] == false))
                        {
                            ViewState["AutomaticNumberingSystem"] = true;
                            rqfvLoanCode.Enabled = false;
                        }
                        else
                        {
                            ViewState["AutomaticNumberingSystem"] = false;
                            rqfvLoanCode.Enabled = true;
                        }
                    }
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtLoanCode);
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtLoanCode);
                }
                finally
                {
                    objWS_HR = null;
                }
            }
        }

        #region save_Specific_Activities

        #region Insert_Record
        private int Insert_Record(bool varFromAmendment, bool varFromActivate, out int varLoanSetupID, object sender)
        {
            objWS_HR = new WS_MetaCube.WS_HR();

            string varLoanSetupCode = "";
            varLoanSetupID = 0;
            int varOutPutParentLoanSetupID;
            int varError_Number = 0;
            try
            {
                varError_Number = objWS_HR.HR_MLoanSetup_Insert(
                    txtLoanCode.Text.Trim(), txtDescription.Text.Trim(), Convert.ToBoolean(chkDeactivate.Checked),
                    Convert.ToInt32(hdfParentLoanId.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentLoanId.Value),
                    Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                    Convert.ToByte(cmbAmendmentNo.SelectedValue == "" ? Convert.ToByte(BL_Common.Common.Const_Zero_Value_In_String_DataType) : Convert.ToByte(cmbAmendmentNo.SelectedValue) + 1),
                    Convert.ToInt32(hdfEligibiltyRuleID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEligibiltyRuleID.Value),
                    Convert.ToDecimal(txtIntrestRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtIntrestRate.Text),
                    Convert.ToByte(cmbFrequency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbFrequency.SelectedValue),
                    Convert.ToDecimal(txtMinimumNoOfPrincipalInstallments.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMinimumNoOfPrincipalInstallments.Text),
                    Convert.ToDecimal(txtMinimumNoOfInterestInstallments.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMinimumNoOfInterestInstallments.Text),
                    Convert.ToDecimal(txtMaximumNoOfPrincipalInstallments.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMaximumNoOfPrincipalInstallments.Text),
                    Convert.ToDecimal(txtMaximumNoOfInterestInstallments.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMaximumNoOfInterestInstallments.Text),
                    Convert.ToInt32(hdfDisbursementElementID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDisbursementElementID.Value),
                    Convert.ToInt32(hdfPrincipalRecoveryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPrincipalRecoveryID.Value),
                    Convert.ToInt32(hdfInterestRecoveryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfInterestRecoveryID.Value),
                    Convert.ToInt32(hdfPenalInterestRecoveryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPenalInterestRecoveryID.Value),
                    txtComments.Text.Trim(),
                    Convert.ToBoolean(ViewState["AutomaticNumberingType"]), varFromActivate, varFromAmendment,
                    ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MLoanSetup)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MLoanSetup)] as DataSet).Copy()),
                    out varLoanSetupCode, out varLoanSetupID, out varOutPutParentLoanSetupID);

                if (varError_Number == 0)
                {
                    if (varFromActivate)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    if (varFromAmendment == false)
                    {
                        ViewState["LoanCode"] = varLoanSetupCode;
                        BL_Common.Error_Message.ShowConfirm((Session["HR_MLoanSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                        ViewState["ConfirmationPostBack"] = true;
                        return varError_Number;
                    }
                    Set_Operation_Button();
                }
                else
                {
                    if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                    }
                    else
                    {
                        if (varFromAmendment == false)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                        }
                    }
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, sender as Control);
                }
            }
            catch
            {
                varError_Number = -1;
                if (varFromAmendment == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_VersionCreatedFail_ForActivatedRecord]["Description"].ToString());
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, sender as Control);
            }
            finally
            {
                objWS_HR = null;
            }
            return varError_Number;
        }
        #endregion

        #region Update_Record
        private int Update_Record(bool varFromActivate, object sender)
        {
            objWS_HR = new WS_MetaCube.WS_HR();
            pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            int varError_Number = 0;
            try
            {
                varError_Number = objWS_HR.HR_MLoanSetup_Update(
                    Convert.ToInt32(ViewState["LoanSetupID"]), Convert.ToInt32(hdfParentLoanId.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentLoanId.Value),
                    txtLoanCode.Text.Trim(), txtDescription.Text.Trim(), Convert.ToBoolean(chkDeactivate.Checked),
                    Convert.ToInt32(hdfEligibiltyRuleID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEligibiltyRuleID.Value),
                    Convert.ToDecimal(txtIntrestRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtIntrestRate.Text),
                    Convert.ToByte(cmbFrequency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbFrequency.SelectedValue),
                    Convert.ToDecimal(txtMinimumNoOfPrincipalInstallments.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMinimumNoOfPrincipalInstallments.Text),
                    Convert.ToDecimal(txtMinimumNoOfInterestInstallments.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMinimumNoOfInterestInstallments.Text),
                    Convert.ToDecimal(txtMaximumNoOfPrincipalInstallments.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMaximumNoOfPrincipalInstallments.Text),
                    Convert.ToDecimal(txtMaximumNoOfInterestInstallments.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMaximumNoOfInterestInstallments.Text),
                    Convert.ToInt32(hdfDisbursementElementID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDisbursementElementID.Value),
                    Convert.ToInt32(hdfPrincipalRecoveryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPrincipalRecoveryID.Value),
                    Convert.ToInt32(hdfInterestRecoveryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfInterestRecoveryID.Value),
                    Convert.ToInt32(hdfPenalInterestRecoveryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPenalInterestRecoveryID.Value),
                    txtComments.Text.Trim(),
                    (bool)ViewState["AutomaticNumberingSystem"], varFromActivate,
                    ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MLoanSetup)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MLoanSetup)] as DataSet).Copy()));

                if (varError_Number == 0)
                {
                    if (varFromActivate)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    if (Update_Into_DataSet())
                    {
                        Set_Amendment_Combo(Convert.ToByte(ViewState["RecordWise_Max_Amendmentno"]));
                        Set_Control_Value_From_DataSet((Session["HR_MLoanSetup_DataSet"] as DataSet), pvarDataSet_RowCounter, true);
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                    }
                    else
                    {
                        Clear_Page_Control();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                    }
                    Set_Operation_Button();
                }
                else
                {
                    if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                    }
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                    }
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, sender as Control);
                }
            }
            catch
            {
                varError_Number = -1;
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, sender as Control);
            }
            finally
            {
                objWS_HR = null;
            }
            return varError_Number;
        }
        #endregion

        #region Code_For_Amendment

        #region Check_For_Change

        protected bool Check_For_Change()
        {
            try
            {
                if (
                    txtLoanCode.Text != (Session["HR_MLoanSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["Code"].ToString() ||
                    txtDescription.Text != (Session["HR_MLoanSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["Description"].ToString() ||
                    cmbStatus.SelectedValue != (Session["HR_MLoanSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["StatusID"].ToString() ||
                    cmbAmendmentNo.SelectedValue != (Session["HR_MLoanSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["AmendmentNo"].ToString() ||
                    hdfEligibiltyRuleID.Value != (Session["HR_MLoanSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["EligibilityAndRecoveryRuleID"].ToString() ||
                    txtEligibiltyRuleCode.Text != (Session["HR_MLoanSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["EligibilityAndRecoveryRuleCode"].ToString() ||
                    txtEligibiltyRuleDescription.Text != (Session["HR_MLoanSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["EligibilityAndRecoveryRule"].ToString() ||
                    txtIntrestRate.Text != (Session["HR_MLoanSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["InterestRate"].ToString() ||
                    cmbFrequency.SelectedValue != (Session["HR_MLoanSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["DurationID"].ToString() ||
                    txtMinimumNoOfPrincipalInstallments.Text != (Session["HR_MLoanSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["MinimumNoOfPrincipalInstalments"].ToString() ||
                    txtMinimumNoOfInterestInstallments.Text != (Session["HR_MLoanSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["MinimumNoOfInterestInstalments"].ToString() ||
                    txtMaximumNoOfPrincipalInstallments.Text != (Session["HR_MLoanSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["MaximumNoOfPrincipalInstalments"].ToString() ||
                    txtMaximumNoOfInterestInstallments.Text != (Session["HR_MLoanSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["MaximumNoOfInterestInstalments"].ToString() ||
                    hdfDisbursementElementID.Value != (Session["HR_MLoanSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["DisbursementSalaryHeadID"].ToString() ||
                    txtDisbursementElementCode.Text != (Session["HR_MLoanSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["DisbursementSalaryHeadCode"].ToString() ||
                    txtDisbursementElementDescription.Text != (Session["HR_MLoanSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["DisbursementSalaryHead"].ToString() ||
                    hdfPrincipalRecoveryID.Value != (Session["HR_MLoanSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["PrincipalRecoverySalaryHeadID"].ToString() ||
                    txtPrincipalRecoveryCode.Text != (Session["HR_MLoanSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["PrincipalRecoverySalaryHeadCode"].ToString() ||
                    txtPrincipalRecoveryDescription.Text != (Session["HR_MLoanSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["PrincipalRecoverySalaryHead"].ToString() ||
                    hdfInterestRecoveryID.Value != (Session["HR_MLoanSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["InterestRecoverySalaryHeadID"].ToString() ||
                    txtInterestRecoveryCode.Text != (Session["HR_MLoanSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["InterestRecoverySalaryHeadCode"].ToString() ||
                    txtInterestRecoveryDescription.Text != (Session["HR_MLoanSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["InterestRecoverySalaryHead"].ToString() ||
                    hdfPenalInterestRecoveryID.Value != (Session["HR_MLoanSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["PanelInterestRecoverySalaryHeadID"].ToString() ||
                    txtPenalInterestRecoveryCode.Text != (Session["HR_MLoanSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["PanelInterestRecoverySalaryHeadCode"].ToString() ||
                    txtPenalInterestRecoveryDescription.Text != (Session["HR_MLoanSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["PanelInterestRecoverySalaryHead"].ToString() ||
                    txtComments.Text != (Session["HR_MLoanSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["Comments"].ToString()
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

        protected int Amend_Record(bool varFromActivate, object sender)
        {
            int varLoanSetupID = 0;
            int varError_Number = 0;

            try
            {
                if (Check_For_Change() == true)
                {
                    varError_Number = Insert_Record(true, varFromActivate, out varLoanSetupID, sender);

                    //$$$ If amendment is sucessful
                    if (varError_Number == 0)
                    {
                        ViewState["LoanSetupID"] = varLoanSetupID;
                        ViewState["RecordWise_Max_Amendmentno"] = Convert.ToByte(Convert.ToByte(ViewState["RecordWise_Max_Amendmentno"]) + 1);
                        ViewState["StatusID"] = varFromActivate ? Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate) : Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh);
                        if (Update_Into_DataSet() == true)
                        {
                            Set_Amendment_Combo(Convert.ToByte(ViewState["RecordWise_Max_Amendmentno"]));
                            Set_Control_Value_From_DataSet((Session["HR_MLoanSetup_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);

                            if (varFromActivate)
                            {
                                cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate)).ToString();
                                ViewState["StatusID"] = cmbStatus.SelectedValue;
                                Update_Into_DataSet();      // Done in mgrad but nowere els.
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Amend_Activate_Successful]["Description"].ToString();
                            }
                            else
                            {
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendedSuccessfully]["Description"].ToString();
                            }
                            Set_Operation_Button();
                        }
                        else
                        {
                            Clear_Page_Control(true);
                            Set_Operation_Button();
                            if (varFromActivate == true)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Amend_Activate_Fail]["Description"].ToString());
                            }
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendmentFail]["Description"].ToString());
                            }
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, sender as Control);
                        }
                    }
                    //$$$ If amend is not sucessful
                    else
                    {
                        if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                        }
                        else
                        {
                            if (varFromActivate == true)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Amend_Activate_Fail]["Description"].ToString());
                            }
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendmentFail]["Description"].ToString());
                            }
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, sender as Control);
                        }
                    }
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UnChangedRecord]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, sender as Control);
                }
            }
            catch
            {
                varError_Number = -1;
                if (varFromActivate == true)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Amend_Activate_Fail]["Description"].ToString());
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendmentFail]["Description"].ToString());
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, sender as Control);
            }
            finally
            {

            }
            return varError_Number;
        }

        #region cmbAmendmentno_SelectedIndexChanged

        protected void cmbAmendmentNo_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbAmendmentNo.SelectedValue == ViewState["RecordWise_Max_Amendmentno"].ToString())
            {
                Set_Amendment_Combo(Convert.ToByte(ViewState["RecordWise_Max_Amendmentno"]));
                Set_Control_Value_From_DataSet((Session["HR_MLoanSetup_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                Set_Operation_Button();
            }
            else
            {
                objWS_HR = new WS_MetaCube.WS_HR();
                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                DataSet Sql_MyDataSet = new DataSet();
                BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
                try
                {
                    SearchResult = objWS_HR.HR_MLoanSetup_Search(0, 0, 0, txtLoanCode.Text, "",
                        Convert.ToByte(cmbAmendmentNo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAmendmentNo.SelectedValue),
                        true, 0, 0, 0, 0, 0, 0, "", false, true, out SQL_MyDataAdapter, out Sql_MyDataSet);

                    if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        Set_Control_Value_From_DataSet(Sql_MyDataSet, BL_Common.Common.Const_On_First_Record, false);
                        Set_Operation_Button();
                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                        btnSave.Enabled = false;
                        btnSaveAndAuthorize.Enabled = false;
                    }
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAmendmentNo);
                    }
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAmendmentNo);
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

        #endregion

        #region Cancel_Record

        protected void Cancel_Record(object sender)
        {
            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MLoanSetup, Convert.ToInt32(ViewState["LoanSetupID"]), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), Convert.ToInt32(hdfParentLoanId.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentLoanId.Value), false, 0, null, null) == 0)
            {
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                Set_Operation_Button();
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelSuccessful]["Description"].ToString();
            }
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, sender as Control);
            }
        }

        #endregion

        #region Activate_Record

        protected void Activate_Record(object sender)
        {
            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MLoanSetup, Convert.ToInt32(ViewState["LoanSetupID"]), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate), 0, false, 0, null, null) == 0)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Activated_Succesfull]["Description"].ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;
            }
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Amend_Activate_Fail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, sender as Control);
            }
        }

        #endregion

        #endregion

        #region Operation Button Events....

        protected void btnSaveAndAuthorize_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                try
                {
                    if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndActivate) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        int varError_Number = 0;
                        int varLoanSetupID = 0;
                        switch (Convert.ToByte(cmbStatus.SelectedValue))
                        {
                            case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                                if ((bool)ViewState["ScreenInEditMode"] == true)
                                {
                                    varError_Number = Update_Record(true, sender);
                                    //if (varError_Number == 0)
                                    //{
                                    //    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Activate_Successful]["Description"].ToString();
                                    //}
                                    //else
                                    //{
                                    //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Activate_Fail]["Description"].ToString());
                                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, sender as Control);
                                    //}
                                }
                                else
                                {
                                    varError_Number = Insert_Record(false, true, out varLoanSetupID, sender);
                                    //if (varError_Number == 0)
                                    //{
                                    //    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Activate_Successful]["Description"].ToString();
                                    //}
                                    //else
                                    //{
                                    //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Activate_Fail]["Description"].ToString());
                                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, sender as Control);
                                    //}
                                }
                                break;
                            case (byte)BL_Common.Common.Enum_Common_Status.Amend:
                                if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Activate)
                                {
                                    Amend_Record(true, sender);
                                }
                                else
                                {
                                    varError_Number = Update_Record(true, sender);
                                    //if (varError_Number == 0)
                                    //{
                                    //    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Activate_Successful]["Description"].ToString();
                                    //}
                                    //else
                                    //{
                                    //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Activate_Fail]["Description"].ToString());
                                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, sender as Control);
                                    //}
                                }
                                break;
                            case (byte)BL_Common.Common.Enum_Common_Status.Canceled:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelCannotSaveandAuthorize]["Description"].ToString());
                                }
                                break;
                            case (byte)BL_Common.Common.Enum_Common_Status.Activate:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ActivateCannotSaveandActivate]["Description"].ToString());
                                }
                                break;
                        }
                    }
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Activated_Fail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSaveAndAuthorize);
                }
                finally
                {
                    objWS_HR = null;
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                try
                {
                    if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        int varLoanSetupID = 0;
                        int varError_Number = 0;
                        switch (Convert.ToByte(cmbStatus.SelectedValue))
                        {
                            case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                                {
                                    if ((bool)ViewState["ScreenInEditMode"] == true)
                                    {
                                        varError_Number = Update_Record(false, sender);
                                        //if (varError_Number == 0)
                                        //{
                                        //    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                        //}
                                        //else
                                        //{
                                        //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, sender as Control);
                                        //}
                                    }
                                    else
                                    {
                                        varError_Number = Insert_Record(false, false, out varLoanSetupID, sender);
                                    }
                                }
                                break;
                            case (byte)BL_Common.Common.Enum_Common_Status.Activate:
                                {
                                    if ((((bool)(Session["HR_MLoanSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["Deactivate"] == true && chkDeactivate.Checked == true) || ((bool)(Session["HR_MLoanSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["Deactivate"] == false && chkDeactivate.Checked == false)))
                                    {
                                        Update_Record(true, sender);
                                        //if (varError_Number == 0)
                                        //{
                                        //    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                        //}
                                        //else
                                        //{
                                        //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, sender as Control);
                                        //}
                                    }
                                    else
                                    {
                                        Update_Record(false, sender);
                                        //if (varError_Number == 0)
                                        //{
                                        //    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                        //}
                                        //else
                                        //{
                                        //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, sender as Control);
                                        //}
                                    }
                                }
                                break;
                            case (byte)BL_Common.Common.Enum_Common_Status.Amend:
                                {
                                    if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Amend)
                                    {
                                        Update_Record(false, sender);
                                        //if (varError_Number == 0)
                                        //{
                                        //    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                        //}
                                        //else
                                        //{
                                        //    BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                        //}
                                    }
                                    if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Activate)
                                    {
                                        Amend_Record(false, sender);
                                    }
                                }
                                break;
                            case (byte)BL_Common.Common.Enum_Common_Status.Canceled:
                                {
                                    Cancel_Record(sender);
                                }
                                break;
                        }
                    }
                }
                catch  
                {
                    if ((bool)ViewState["ScreenInEditMode"] == true)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                    }
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                    }
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
                finally
                {
                    objWS_HR = null;
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            objWS_HR = new WS_MetaCube.WS_HR();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            try
            {
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_HR.HR_MLoanSetup_Search(0, 0, 0, txtLoanCode.Text.Trim(), txtDescription.Text.Trim(), 0, false, 0, 0, 0, 0, 0, 0, "", false, true, out SQL_MyDataAdapter, out Sql_MyDataSet);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchResult = objWS_HR.HR_MLoanSetup_Search(
                        Convert.ToByte(cmbStatus.SelectedValue), 0, 0, txtLoanCode.Text.Trim(), txtDescription.Text.Trim(),
                        Convert.ToByte(cmbAmendmentNo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAmendmentNo.SelectedValue), false,
                        Convert.ToInt32(hdfEligibiltyRuleID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEligibiltyRuleID.Value),
                        Convert.ToByte(cmbFrequency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbFrequency.SelectedValue),
                        Convert.ToInt32(hdfDisbursementElementID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDisbursementElementID.Value),
                        Convert.ToInt32(hdfPrincipalRecoveryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPrincipalRecoveryID.Value),
                        Convert.ToInt32(hdfInterestRecoveryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfInterestRecoveryID.Value),
                        Convert.ToInt32(hdfPenalInterestRecoveryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPenalInterestRecoveryID.Value),
                        txtComments.Text.Trim(), chkDeactivate.Checked, false, out SQL_MyDataAdapter, out Sql_MyDataSet);
                }
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["HR_MLoanSetup_DataSet"] = Sql_MyDataSet;
                    Session["HR_MLoanSetup_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Amendment_Combo(Convert.ToByte(Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[pvarDataSet_RowCounter]["Amendmentno"]));
                    Set_Control_Value_From_DataSet((Session["HR_MLoanSetup_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                    Set_Operation_Button();
                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSearch);
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSearch);
            }
            finally
            {
                objWS_HR = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
            }
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            {
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["HR_MLoanSetup_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["HR_MLoanSetup_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        }

                        Set_Amendment_Combo(Convert.ToByte((Session["HR_MLoanSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[(int)ViewState["DataSet_RowCounter"]]["AmendmentNo"]));
                        Set_Control_Value_From_DataSet((Session["HR_MLoanSetup_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                        Set_Operation_Button();

                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MLoanSetup].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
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

        #region Link Button Events..........

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);

                Set_Amendment_Combo(Convert.ToByte((Session["HR_MLoanSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[(int)ViewState["DataSet_RowCounter"]]["AmendmentNo"]));
                Set_Control_Value_From_DataSet((Session["HR_MLoanSetup_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                Set_Operation_Button();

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

                Set_Amendment_Combo(Convert.ToByte((Session["HR_MLoanSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[(int)ViewState["DataSet_RowCounter"]]["AmendmentNo"]));
                Set_Control_Value_From_DataSet((Session["HR_MLoanSetup_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                Set_Operation_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnPrevious);
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (DataSet)Session["HR_MLoanSetup_DataSet"];

                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= (Session["HR_MLoanSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MLoanSetup].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(txtRecord.Text) - 1;

                    Set_Amendment_Combo(Convert.ToByte((Session["HR_MLoanSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MLoanSetup].Rows[(int)ViewState["DataSet_RowCounter"]]["AmendmentNo"]));
                    Set_Control_Value_From_DataSet((Session["HR_MLoanSetup_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);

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

        #endregion

        #region Update_Into_Detail_DataSet //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;

            //DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            //try
            //{
            //    SQL_MyDataSet_Detail_Information = (DataSet)Session["HR_MLoanSetupDetail"];

            //    for (int i = 0; i < grdSupportingDocument.Items.Count; i++)
            //    {
            //        SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdSupportingDocument.CurrentPageIndex * grdSupportingDocument.PageSize) + i][pconst_grdSupportingDocument_ColIndex_Select] = (grdSupportingDocument.Items[i][pconst_grdSupportingDocument_Select].Controls[0] as CheckBox).Checked;
            //        SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdSupportingDocument.CurrentPageIndex * grdSupportingDocument.PageSize) + i][pconst_grdSupportingDocument_ColIndex_SupportedDocumentUserDefineTypeID] = (grdSupportingDocument.Items[i][pconst_grdSupportingDocument_SupportedDocumentUserDefineTypeID].Controls[0] as RadNumericTextBox).Text;
            //        SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdSupportingDocument.CurrentPageIndex * grdSupportingDocument.PageSize) + i][pconst_grdSupportingDocument_ColIndex_SupportedDocumentUserDefineTypeCode] = (grdSupportingDocument.Items[i][pconst_grdSupportingDocument_SupportedDocumentUserDefineTypeCode].Controls[0] as TextBox).Text;
            //        SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdSupportingDocument.CurrentPageIndex * grdSupportingDocument.PageSize) + i][pconst_grdSupportingDocument_ColIndex_Description] = (grdSupportingDocument.Items[i][pconst_grdSupportingDocument_Description].Controls[0] as TextBox).Text;
            //        SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdSupportingDocument.CurrentPageIndex * grdSupportingDocument.PageSize) + i][pconst_grdSupportingDocument_ColIndex_Description1] = (grdSupportingDocument.Items[i][pconst_grdSupportingDocument_Description1].Controls[0] as TextBox).Text;
            //        SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdSupportingDocument.CurrentPageIndex * grdSupportingDocument.PageSize) + i][pconst_grdSupportingDocument_ColIndex_IsMandatory] = (grdSupportingDocument.Items[i][pconst_grdSupportingDocument_IsMandatory].Controls[0] as CheckBox).Checked;
            //    }
            //    Session["HR_MLoanSetupDetail"] = SQL_MyDataSet_Detail_Information;

            //    returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            //}
            //catch
            //{
            //    returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //}
            //finally
            //{
            //    SQL_MyDataSet_Detail_Information = null;
            //}
            return returnVal;
        }

        #endregion



        #region Textchanged Events........

        protected void txtEligibiltyRuleCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule, txtEligibiltyRuleCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEligibiltyRuleCode.ID, out My_DataRow, 0, 0, 0, txtEligibiltyRuleCode.Text.Trim(), objLogin_Information.NullDate, false, true, BL_Common.Common.Enum_SituationID.Two);
            ViewState["ImageButtonClicked"] = false;
            hdfEligibiltyRuleID.Value = My_DataRow["ID"].ToString();
            txtEligibiltyRuleCode.Text = My_DataRow["Code"].ToString();
            txtEligibiltyRuleDescription.Text = My_DataRow["Description"].ToString();
            ViewState["Search_From_TextChange"] = true;
            if (hdfEligibiltyRuleID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIntrestRate);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEligibiltyRuleCode);
            }

        }

        protected void txtDisbursementElementCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead, txtDisbursementElementCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDisbursementElementCode.ID, out My_DataRow, txtDisbursementElementCode.Text.Trim(), BL_Common.Common.Enum_SituationID.None);
            ViewState["ImageButtonClicked"] = false;
            hdfDisbursementElementID.Value = My_DataRow["ID"].ToString();
            txtDisbursementElementCode.Text = My_DataRow["Code"].ToString();
            txtDisbursementElementDescription.Text = My_DataRow["Description"].ToString();
            ViewState["Search_From_TextChange"] = true;
            if (hdfDisbursementElementID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPrincipalRecoveryCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDisbursementElementCode);
            }
        }

        protected void txtPrincipalRecoveryCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead, txtPrincipalRecoveryCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPrincipalRecoveryCode.ID, out My_DataRow, txtPrincipalRecoveryCode.Text.Trim(), BL_Common.Common.Enum_SituationID.None);
            ViewState["ImageButtonClicked"] = false;
            hdfPrincipalRecoveryID.Value = My_DataRow["ID"].ToString();
            txtPrincipalRecoveryCode.Text = My_DataRow["Code"].ToString();
            txtPrincipalRecoveryDescription.Text = My_DataRow["Description"].ToString();
            ViewState["Search_From_TextChange"] = true;
            if (hdfPrincipalRecoveryID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInterestRecoveryCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPrincipalRecoveryCode);
            }
        }

        protected void txtInterestRecoveryCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead, txtInterestRecoveryCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtInterestRecoveryCode.ID, out My_DataRow, txtInterestRecoveryCode.Text.Trim(), BL_Common.Common.Enum_SituationID.None);
            ViewState["ImageButtonClicked"] = false;
            hdfInterestRecoveryID.Value = My_DataRow["ID"].ToString();
            txtInterestRecoveryCode.Text = My_DataRow["Code"].ToString();
            txtInterestRecoveryDescription.Text = My_DataRow["Description"].ToString();
            ViewState["Search_From_TextChange"] = true;
            if (hdfInterestRecoveryID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPenalInterestRecoveryCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInterestRecoveryCode);
            }
        }

        protected void txtPenalInterestRecoveryCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead, txtPenalInterestRecoveryCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPenalInterestRecoveryCode.ID, out My_DataRow, txtPenalInterestRecoveryCode.Text.Trim(), BL_Common.Common.Enum_SituationID.None);
            ViewState["ImageButtonClicked"] = false;
            hdfPenalInterestRecoveryID.Value = My_DataRow["ID"].ToString();
            txtPenalInterestRecoveryCode.Text = My_DataRow["Code"].ToString();
            txtPenalInterestRecoveryDescription.Text = My_DataRow["Description"].ToString();
            ViewState["Search_From_TextChange"] = true;
            if (hdfPenalInterestRecoveryID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtComments);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPenalInterestRecoveryCode);
            }
        }

        #endregion

        #region imgbtn_Click Events

        protected void imgbtnLoanCode_click(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MLoanSetup, txtLoanCode.Text.Trim(), true, true, txtLoanCode.ID, out My_DataRow);
            if (My_DataRow["ID"].ToString() != "")
            {
                hdfParentLoanId.Value = My_DataRow["ID"].ToString();
                txtLoanCode.Text = My_DataRow["Code"].ToString();
                txtDescription.Text = My_DataRow["Description"].ToString();
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtLoanCode);
            }
        }
        protected void imgbntEligibiltyRuleCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtEligibiltyRuleCode_TextChanged(sender, e);
        }
        protected void imgbtnDisbursementElement_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDisbursementElementCode_TextChanged(sender, e);
        }
        protected void imgbtnPrincipalRecovery_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPrincipalRecoveryCode_TextChanged(sender, e);
        }
        protected void imgbtnInterestRecovery_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtInterestRecoveryCode_TextChanged(sender, e);
        }
        protected void imgbtnPenalInterestRecovery_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPenalInterestRecoveryCode_TextChanged(sender, e);
        }

        #endregion



        public DataTable GetDataTable(string query)
        {
            String ConnString = ConfigurationManager.ConnectionStrings["METACUBEConnectionString"].ConnectionString;
            SqlConnection conn = new SqlConnection(ConnString);
            SqlDataAdapter adapter = new SqlDataAdapter();
            adapter.SelectCommand = new SqlCommand(query, conn);

            DataTable myDataTable = new DataTable();

            conn.Open();
            try
            {
                adapter.Fill(myDataTable);
            }
            finally
            {
                conn.Close();
            }

            return myDataTable;
        }

        protected void grdSupportingDocument_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            //    grdSupportingDocument.DataSource = GetDataTable("SELECT Productname as [LoanSetupID], Productname as [Select], Productname AS [SupportedDocumentUserDefineTypeID], Productname As [SupportedDocumentUserDefineTypeCode], Productname As [SupportedDocumentUserDefineType], Productname As [IsMandatory], Productname As [TotalTime], Productname As [SupportedDocumentUserDefineType1] FROM Table_1");
        }

        //protected void grdSupportingDocument_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        //{
        //    if (e.RebindReason == GridRebindReason.ExplicitRebind)
        //    {
        //        grdSupportingDocument.DataSource = (Session["HR_MLoanSetupDetail"] as DataSet).Tables[0];
        //    }
        //}

        protected void grdSupportingDocument_PreRender(object source, EventArgs e)
        {
            //if (Convert.ToBoolean(ViewState["Set_Edit_Delete_Column"]) == true)
            //{
            //    for (int i = 0; i < grdSupportingDocument.Items.Count; i++)
            //    {
            //        grdSupportingDocument.Items[i].Edit = true;
            //        //BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(false, grdSupportingDocument, (Session["HR_MEmployee_FamilyAndSpecialDates_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_specialdatedetail], pconst_grdSupportingDocument_Edit, pconst_grdSupportingDocument_Delete, i);
            //    }
            //    ViewState["Set_Edit_Delete_Column"] = false;
            //    grdSupportingDocument.Rebind();
            //}
        }

        protected void grdSupportingDocument_ItemDataBound(object sender, GridItemEventArgs e)
        {
            //BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdSupportingDocument, e);
            //BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdSupportingDocument, e, BL_Common.Common.Enum_SoftwareComponent.HR);
        }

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MLoanSetup);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
                    //break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForConfirmationMessage:
                    {
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack"]) == true)
                        {
                            if ((Convert.ToBoolean(varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1]))) == true)
                            {
                                ViewState["ScreenInEditMode"] = true;
                                SetRelatedButtonsAttributes();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + ViewState["LoanCode"];
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtLoanCode);
                            }
                            else
                            {
                                Clear_Page_Control();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + ViewState["LoanCode"];
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtLoanCode);
                            }
                            ViewState["ConfirmationPostBack"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MLoanSetup:
                                    {
                                        if (varSearchComponent[2].ToString() == txtLoanCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfLoanID);
                                            varControlArrayList.Add(hdfParentLoanId);
                                            varControlArrayList.Add(txtLoanCode);
                                            varControlArrayList.Add(txtDescription);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfLoanID.Value != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtLoanCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead:
                                    {
                                        if (varSearchComponent[2].ToString() == txtDisbursementElementCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfDisbursementElementID);
                                            varControlArrayList.Add(txtDisbursementElementCode);
                                            varControlArrayList.Add(txtDisbursementElementDescription);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfDisbursementElementID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPrincipalRecoveryDescription);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDisbursementElementCode);
                                            }
                                        }
                                        if (varSearchComponent[2].ToString() == txtPrincipalRecoveryCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfPrincipalRecoveryID);
                                            varControlArrayList.Add(txtPrincipalRecoveryCode);
                                            varControlArrayList.Add(txtPrincipalRecoveryDescription);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfPrincipalRecoveryID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInterestRecoveryCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPrincipalRecoveryCode);
                                            }
                                        }
                                        if (varSearchComponent[2].ToString() == txtInterestRecoveryCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfInterestRecoveryID);
                                            varControlArrayList.Add(txtInterestRecoveryCode);
                                            varControlArrayList.Add(txtInterestRecoveryDescription);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfInterestRecoveryID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPenalInterestRecoveryCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInterestRecoveryCode);
                                            }
                                        }
                                        if (varSearchComponent[2].ToString() == txtPenalInterestRecoveryCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfPenalInterestRecoveryID);
                                            varControlArrayList.Add(txtPenalInterestRecoveryCode);
                                            varControlArrayList.Add(txtPenalInterestRecoveryDescription);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfPenalInterestRecoveryID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtComments);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPenalInterestRecoveryCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule:
                                    {
                                        if (varSearchComponent[2].ToString() == txtEligibiltyRuleCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfEligibiltyRuleID);
                                            varControlArrayList.Add(txtEligibiltyRuleCode);
                                            varControlArrayList.Add(txtEligibiltyRuleDescription);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfEligibiltyRuleID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIntrestRate);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEligibiltyRuleCode);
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

    }
}
