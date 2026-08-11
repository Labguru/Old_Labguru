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

namespace DentaSoft.Account
{
    public partial class pg_fi_aa_TAssetDepreciationAdjustment : System.Web.UI.Page
    {
        //*** Replace FI_AA_TAssetDepreciationAdjustment With the your table name
        //*** Replace WS_Account With Your Module Name 
        //*** Add Form related Message In Table.
        #region Varibles_Declaration

        const byte pconstDataSet_Table_FI_AA_TAssetDepreciationAdjustment = 0;
        const byte pconstDataSet_Table_FI_AA_TAssetDepreciationAdjustmentDetail = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_Account objWS_Account;
        int pvarDataSet_RowCounter;

        //Grid New Code
        //*** Changes required grid column uniquename constants
        const string pconst_grdAssetInformation_Edit = "Edit";
        const string pconst_grdAssetInformation_Delete = "Delete";
        const string pconst_grdAssetInformation_SerialNo = "SerialNo";
        const string pconst_grdAssetInformation_AssetDepreciationAdjustmentDetailID = "AssetDepreciationAdjustmentDetailID";
        const string pconst_grdAssetInformation_ReferenceID = "ReferenceID";
        const string pconst_grdAssetInformation_AssetDepreciationAdjustmentID = "AssetDepreciationAdjustmentID";
        const string pconst_grdAssetInformation_AssetInformationDetailID = "AssetInformationDetailID";
        const string pconst_grdAssetInformation_AssetInformationReferenceID = "AssetInformationReferenceID";
        const string pconst_grdAssetInformation_AssetInformationCode = "AssetInformationCode";
        const string pconst_grdAssetInformation_AssetInformation = "AssetInformation";
        const string pconst_grdAssetInformation_TagDescription = "TagDescription";
        const string pconst_grdAssetInformation_CreditDebitID = "CreditDebitID";
        const string pconst_grdAssetInformation_DepreciationCharge = "DepreciationCharge";
        const string pconst_grdAssetInformation_Remark = "Remark";
        const string pconst_grdAssetInformation_Remark1 = "Remark1";
        const string pconst_grdAssetInformation_Createdby = "Createdby";
        const string pconst_grdAssetInformation_CreationDate = "CreationDate";
        const string pconst_grdAssetInformation_ModifyBy = "ModifyBy";
        const string pconst_grdAssetInformation_ModificationDate = "ModificationDate";
				

        //*** Changes required grid column index constants
        const int pconst_grdAssetInformation_ColIndex_Edit = 0;
        const int pconst_grdAssetInformation_ColIndex_Delete = 1;
        const int pconst_grdAssetInformation_ColIndex_SerialNo = 2;
        const int pconst_grdAssetInformation_ColIndex_AssetDepreciationAdjustmentDetailID = 3;
        const int pconst_grdAssetInformation_ColIndex_ReferenceID = 4;
        const int pconst_grdAssetInformation_ColIndex_AssetDepreciationAdjustmentID = 5;
        const int pconst_grdAssetInformation_ColIndex_AssetInformationDetailID = 6;
        const int pconst_grdAssetInformation_ColIndex_AssetInformationReferenceID = 7;
        const int pconst_grdAssetInformation_ColIndex_AssetInformationCode = 8;
        const int pconst_grdAssetInformation_ColIndex_AssetInformation = 9;
        const int pconst_grdAssetInformation_ColIndex_TagDescription = 10;
        const int pconst_grdAssetInformation_ColIndex_CreditDebitID = 11;
        const int pconst_grdAssetInformation_ColIndex_DepreciationCharge = 12;
        const int pconst_grdAssetInformation_ColIndex_Remark = 13;
        const int pconst_grdAssetInformation_ColIndex_Remark1 = 14;
        const int pconst_grdAssetInformation_ColIndex_Createdby = 15;
        const int pconst_grdAssetInformation_ColIndex_CreationDate = 16;
        const int pconst_grdAssetInformation_ColIndex_ModifyBy = 17;
        const int pconst_grdAssetInformation_ColIndex_ModificationDate = 18;
        //Grid New Code

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvNumberingType.ErrorMessage = (Session["FI_AA_TAssetDepreciationAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvDepAdjNo.ErrorMessage = (Session["FI_AA_TAssetDepreciationAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvDepAdjDate.ErrorMessage = (Session["FI_AA_TAssetDepreciationAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvEntryDate.ErrorMessage = (Session["FI_AA_TAssetDepreciationAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                //rqfvAssetClass.ErrorMessage = (Session["FI_AA_TAssetDepreciationAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                //rqfvDepreciationCategoryCode.ErrorMessage = (Session["FI_AA_TAssetDepreciationAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvAssetCode.ErrorMessage = (Session["FI_AA_TAssetDepreciationAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                ////$$$ If code generation setting is automatic.
                if ((bool)ViewState["AutomaticNumberingType"] == true)
                {
                    rqfvDepAdjNo.Enabled = false;
                }
                ////*** Screen wise changes
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString();
                throw ex;
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["FI_AA_TAssetDepreciationAdjustment_DataSet"] == null ? null : (Session["FI_AA_TAssetDepreciationAdjustment_DataSet"] as DataSet).Tables[pconstDataSet_Table_FI_AA_TAssetDepreciationAdjustment]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton_Top);
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["FI_AA_TAssetDepreciationAdjustment_DataSet"] == null ? null : (Session["FI_AA_TAssetDepreciationAdjustment_DataSet"] as DataSet).Tables[pconstDataSet_Table_FI_AA_TAssetDepreciationAdjustment]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString();
                throw ex;
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdAssetInformation, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["FI_AA_TAssetDepreciationAdjustment_Detail"] as DataSet).Tables[0], pconst_grdAssetInformation_TagDescription, pconst_grdAssetInformation_Delete, false) == false)
                {
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString();
                    grdAssetInformation.Focus();
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdAssetInformation, (Session["FI_AA_TAssetDepreciationAdjustment_Detail"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdAssetInformation_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdAssetInformation_ColIndex_TagDescription) == false)
                {
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString();
                    grdAssetInformation.Focus();
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (dtpDepAdjDate.SelectedDate < objLogin_Information.LoginFinYearStartingDate || dtpDepAdjDate.SelectedDate > objLogin_Information.LoginFinYearEndingDate)
                {
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_FinacialYearDateViolation]["Description"].ToString();
                    dtpDepAdjDate.Focus();
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
               // lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString();
            }
            finally
            {
                objLogin_Information = null;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr,(Session["FI_AA_TAssetDepreciationAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["FI_AA_TAssetDepreciationAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton_Top, true);
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr,(Session["FI_AA_TAssetDepreciationAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["FI_AA_TAssetDepreciationAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString();
                throw ex;
            }
        }

        #endregion

        #region Text changed code

        protected void txtRecord_Top_TextChanged(object sender, EventArgs e)
        {
            txtRecord.Text = txtRecord_Top.Text;
        }

        protected void txtRecord_TextChanged(object sender, EventArgs e)
        {
            txtRecord_Top.Text = txtRecord.Text;
        }

        #endregion

        #region Fill_Combo

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session,  cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_TAssetDepreciation, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, 0, 0, true, true);
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            try
            {
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                ViewState["AssetDepreciationAdjustmentID"] = (Session["FI_AA_TAssetDepreciationAdjustment_DataSet"] as DataSet).Tables[pconstDataSet_Table_FI_AA_TAssetDepreciationAdjustment].Rows[pvarDataSet_RowCounter]["AssetDepreciationAdjustmentID"].ToString();
                ViewState["ReferenceID"] = (Session["FI_AA_TAssetDepreciationAdjustment_DataSet"] as DataSet).Tables[pconstDataSet_Table_FI_AA_TAssetDepreciationAdjustment].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();
                cmbNumberingType.SelectedValue = (Session["FI_AA_TAssetDepreciationAdjustment_DataSet"] as DataSet).Tables[pconstDataSet_Table_FI_AA_TAssetDepreciationAdjustment].Rows[pvarDataSet_RowCounter]["NumberingsystemID"].ToString();
                txtNumberingDescription.Text = (Session["FI_AA_TAssetDepreciationAdjustment_DataSet"] as DataSet).Tables[pconstDataSet_Table_FI_AA_TAssetDepreciationAdjustment].Rows[pvarDataSet_RowCounter]["Numberingsystem"].ToString();
                txtDepAdjNo.Text = (Session["FI_AA_TAssetDepreciationAdjustment_DataSet"] as DataSet).Tables[pconstDataSet_Table_FI_AA_TAssetDepreciationAdjustment].Rows[pvarDataSet_RowCounter]["TransactionNumber"].ToString();
                dtpDepAdjDate.SelectedDate = Convert.ToDateTime((Session["FI_AA_TAssetDepreciationAdjustment_DataSet"] as DataSet).Tables[pconstDataSet_Table_FI_AA_TAssetDepreciationAdjustment].Rows[pvarDataSet_RowCounter]["TransactionDate"]);
                txtReferenceNumber.Text = (Session["FI_AA_TAssetDepreciationAdjustment_DataSet"] as DataSet).Tables[pconstDataSet_Table_FI_AA_TAssetDepreciationAdjustment].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"].ToString();
                dtpEntryDate.SelectedDate = Convert.ToDateTime((Session["FI_AA_TAssetDepreciationAdjustment_DataSet"] as DataSet).Tables[pconstDataSet_Table_FI_AA_TAssetDepreciationAdjustment].Rows[pvarDataSet_RowCounter]["EntryDate"]);
                hdfCostCenterID.Value = (Session["FI_AA_TAssetDepreciationAdjustment_DataSet"] as DataSet).Tables[pconstDataSet_Table_FI_AA_TAssetDepreciationAdjustment].Rows[pvarDataSet_RowCounter]["CostCenterID"].ToString();
                txtCostCenterCode.Text = (Session["FI_AA_TAssetDepreciationAdjustment_DataSet"] as DataSet).Tables[pconstDataSet_Table_FI_AA_TAssetDepreciationAdjustment].Rows[pvarDataSet_RowCounter]["CostCenterCode"].ToString();
                txtCostCenterDescription .Text = (Session["FI_AA_TAssetDepreciationAdjustment_DataSet"] as DataSet).Tables[pconstDataSet_Table_FI_AA_TAssetDepreciationAdjustment].Rows[pvarDataSet_RowCounter]["CostCenter"].ToString();
                txtRemark.Text = (Session["FI_AA_TAssetDepreciationAdjustment_DataSet"] as DataSet).Tables[pconstDataSet_Table_FI_AA_TAssetDepreciationAdjustment].Rows[pvarDataSet_RowCounter]["Remark"].ToString();
                //*** Screen wise changes

                //Grid New Code
                ViewState["SetReadOnlyColumn"] = true;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["AssetDepreciationAdjustmentID"]), Convert.ToInt32(ViewState["ReferenceID"]), false);
                //Grid New Code

                lblCreatedBy.Text = (Session["FI_AA_TAssetDepreciationAdjustment_DataSet"] as DataSet).Tables[pconstDataSet_Table_FI_AA_TAssetDepreciationAdjustment].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = (Session["FI_AA_TAssetDepreciationAdjustment_DataSet"] as DataSet).Tables[pconstDataSet_Table_FI_AA_TAssetDepreciationAdjustment].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = (Session["FI_AA_TAssetDepreciationAdjustment_DataSet"] as DataSet).Tables[pconstDataSet_Table_FI_AA_TAssetDepreciationAdjustment].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModificationDate.Text = (Session["FI_AA_TAssetDepreciationAdjustment_DataSet"] as DataSet).Tables[pconstDataSet_Table_FI_AA_TAssetDepreciationAdjustment].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();

                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord.Text = (Session["FI_AA_TAssetDepreciationAdjustment_DataSet"] as DataSet).Tables[pconstDataSet_Table_FI_AA_TAssetDepreciationAdjustment].Rows.Count.ToString();
                txtRecord_Top.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord_Top.Text = (Session["FI_AA_TAssetDepreciationAdjustment_DataSet"] as DataSet).Tables[pconstDataSet_Table_FI_AA_TAssetDepreciationAdjustment].Rows.Count.ToString();

                cmbNumberingType.Enabled = false;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString();
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varAssetDepreciationAdjustmentID, int varReferenceID, bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (varFromPageLoad == true && varAssetDepreciationAdjustmentID == 0)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdAssetInformation);
                    Session["FI_AA_TAssetDepreciationAdjustment_Detail"] = SQL_MyDataSet_Detail_Information;
                    Session["FI_AA_TAssetDepreciationAdjustment_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                //else if (varFromPageLoad == false && varAssetDepreciationAdjustmentID == 0)
                //{
                //    (Session["FI_AA_TAssetDepreciationAdjustment_Detail"] as DataSet).Tables[0].Rows.Clear();
                //    Session["FI_AA_TAssetDepreciationAdjustment_Detail_Original"] = (Session["FI_AA_TAssetDepreciationAdjustment_Detail"] as DataSet).Copy();
                //}
                else
                {
                    objWS_Account = new WS_DentaSoft.WS_Account();

                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_Account.FI_AA_TAssetDepreciationAdjustment_Search_Detail_Information(varAssetDepreciationAdjustmentID, varReferenceID, Convert.ToInt32(hdfAssetID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAssetID.Value), 0, txtFromTagNo.Text, txtToTagNo.Text);

                    Session["FI_AA_TAssetDepreciationAdjustment_Detail"] = SQL_MyDataSet_Detail_Information;
                    Session["FI_AA_TAssetDepreciationAdjustment_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        private void Set_Grid_Value_From_DataSet(int varAssetDepreciationAdjustmentID, int varReferenceID, bool varFromClearScreen)
        {
            try
            {
                if (Search_Detail_Information(varAssetDepreciationAdjustmentID, varReferenceID, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdAssetInformation.DataSource = (DataSet)Session["FI_AA_TAssetDepreciationAdjustment_Detail"];
                    grdAssetInformation.VirtualItemCount = (Session["FI_AA_TAssetDepreciationAdjustment_Detail"] as DataSet).Tables[0].Rows.Count;

                    grdAssetInformation.CurrentPageIndex = 0;
                    grdAssetInformation.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString();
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
                Sql_MyDataSet = (DataSet)Session["FI_AA_TAssetDepreciationAdjustment_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_TAssetDepreciationAdjustment].Rows[pvarDataSet_RowCounter]["NumberingsystemID"] = cmbNumberingType.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_TAssetDepreciationAdjustment].Rows[pvarDataSet_RowCounter]["Numberingsystem"] = txtNumberingDescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_TAssetDepreciationAdjustment].Rows[pvarDataSet_RowCounter]["TransactionNumber"] = txtDepAdjNo.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_TAssetDepreciationAdjustment].Rows[pvarDataSet_RowCounter]["TransactionDate"] = dtpDepAdjDate.SelectedDate;
                Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_TAssetDepreciationAdjustment].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"] = txtReferenceNumber.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_TAssetDepreciationAdjustment].Rows[pvarDataSet_RowCounter]["EntryDate"] = dtpEntryDate.SelectedDate;
                Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_TAssetDepreciationAdjustment].Rows[pvarDataSet_RowCounter]["CostCenterID"] = hdfCostCenterID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_TAssetDepreciationAdjustment].Rows[pvarDataSet_RowCounter]["CostCenterCode"] = txtCostCenterCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_TAssetDepreciationAdjustment].Rows[pvarDataSet_RowCounter]["CostCenter"] = txtCostCenterDescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_TAssetDepreciationAdjustment].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemark.Text;
                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["FI_AA_TAssetDepreciationAdjustment_DataSet"] = Sql_MyDataSet;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString();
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_TAssetDepreciationAdjustment].Rows[pvarDataSet_RowCounter].Delete();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString();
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
                cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtNumberingDescription.Text = "";
                txtDepAdjNo.Text = "";
                dtpDepAdjDate.SelectedDate = null;
                txtReferenceNumber.Text = "";
                dtpEntryDate.SelectedDate = null;
                hdfCostCenterID.Value = "";
                txtCostCenterCode.Text = "";
                txtCostCenterDescription.Text = "";
                txtRemark.Text = "";

                txtAssetClassCode.Text = "";
                txtAssetClassDescription.Text = "";
                txtAssetCode.Text = "";
                txtAssetDescription.Text = "";
                txtCostCenterCodeSearch.Text = "";
                txtCostCenterDescription.Text = "";
                txtFromTagNo.Text = "";
                txtToTagNo.Text = "";
                
                //*** Screen wise changes
                //Grid New Code
                ViewState["AssetDepreciationAdjustmentID"] = 0;
                ViewState["SetReadOnlyColumn"] = true;

                Set_Grid_Value_From_DataSet((int)ViewState["AssetDepreciationAdjustmentID"], (int)ViewState["ReferenceID"], true);
                //Grid New Code

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";
                lblRecord_Top.Text = "";
                txtRecord_Top.Text = "";

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["FI_AA_TAssetDepreciationAdjustment_DataAdapter"] = null;
                Session["FI_AA_TAssetDepreciationAdjustment_DataSet"] = null;

                //*** Screen wise changes set focus on first control of page.
                //$$$ If code generation setting is automatic.
                if ((bool)ViewState["AutomaticNumberingType"] == true)
                {
                    txtDepAdjNo.ReadOnly = true;
                }

                cmbNumberingType.Enabled = true;
                cmbNumberingType.Focus();

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString();
                throw ex;
            }
        }

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                //objWS_Account = new MetaCube.WebRef_Admin.WS_Account();
                objWS_Account = new WS_DentaSoft.WS_Account();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_Account.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_TAssetDepreciation, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["FI_AA_TAssetDepreciationAdjustment_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_TAssetDepreciation, hlnkHelp);
                    //if (((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtype"] == false) && ((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtypeIsDefault"] == false))
                    //{
                    //    ViewState["AutomaticNumberingType"] = true;
                    //    txtDepAdjNo.ReadOnly = true;
                    //}
                    //else
                    //{
                    //    ViewState["AutomaticNumberingType"] = false;
                    //}

                    Set_Validator_Error_Message();

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;

                    //Grid New Code
                    ViewState["AssetDepreciationAdjustmentID"] = 0;
                    ViewState["SetReadOnlyColumn"] = true;
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["AssetDepreciationAdjustmentID"]), Convert.ToInt32(ViewState["ReferenceID"]), true);
                    //Grid New Code

                    //multilanguage
                    if (objLogin_Information.MultiLanguageSupported == false)
                    {
                        grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_AssetInformationCode].Visible = false;
                        grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_Remark1].Visible = true;
                    }
                    grdAssetInformation.Columns[pconst_grdAssetInformation_ColIndex_DepreciationCharge].HeaderStyle.Font.Bold = true;

                    Set_Operation_Button();

                    cmbNumberingType.Focus();
                    Fill_Combo();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString();
                }
                finally
                {
                    objWS_Account = null;
                    objLogin_Information = null;
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                objWS_Account = new WS_DentaSoft.WS_Account();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                string varTransactionnumberout;
                int varError_Number = 0;

                try
                {
                    //$$$ If Screen is in edit mode then update record
                    if ((bool)ViewState["ScreenInEditMode"] == true)
                    {
                        DataSet Sql_MyDataSet = new DataSet();
                        Sql_MyDataSet = (DataSet)Session["FI_AA_TAssetDepreciationAdjustment_DataSet"];

                        pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                        //*** Screen wise changes for parameters
                        varError_Number = objWS_Account.FI_AA_TAssetDepreciationAdjustment_Update((int)Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_TAssetDepreciationAdjustment].Rows[pvarDataSet_RowCounter]["AssetDepreciationAdjustmentID"], (int)Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_TAssetDepreciationAdjustment].Rows[pvarDataSet_RowCounter]["ReferenceID"], Convert.ToDateTime(dtpDepAdjDate.SelectedDate == null ? objLogin_Information.NullDate : dtpDepAdjDate.SelectedDate), txtReferenceNumber.Text.ToString(), Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate), Convert.ToInt32(hdfCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCostCenterID.Value), txtRemark.Text.ToString(), (Session["FI_AA_TAssetDepreciationAdjustment_Detail"] as DataSet));

                        Sql_MyDataSet = null;

                        //$$$ If update into database is sucessful
                        if (varError_Number == 0)
                        {
                            //$$$ If insert into dataset is sucessful
                            if (Update_Into_DataSet())
                            {
                                //Grid New Code
                                //$$$ If update suceesful then search for detail information again.
                                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["AssetDepreciationAdjustmentID"]), Convert.ToInt32(ViewState["ReferenceID"]), false);
                                //Grid New Code
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                            }
                            //$$$ If update into dataset is not sucessful
                            else
                            {
                                Clear_Page_Control();
                                Set_Operation_Button();

                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString();
                            }
                        }
                        //$$$ If update into database is not sucessful
                        else
                        {
                            //$$$ If Unique Key Violation 
                            if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                            {
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString();
                            }
                            //$$$ If Other than Unique Key Violation 
                            else
                            {
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString();
                            }
                        }
                    }
                    //$$$ If Screen is in insert mode then inseert record
                    else
                    {
                        //*** Screen wise changes for parameters
                        varError_Number = objWS_Account.FI_AA_TAssetDepreciationAdjustment_Insert(Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue.ToString()), txtDepAdjNo.Text.ToString(),
                            Convert.ToDateTime(dtpDepAdjDate.SelectedDate == null ? objLogin_Information.NullDate : dtpDepAdjDate.SelectedDate), txtReferenceNumber.Text.ToString(), Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate), Convert.ToInt32(hdfCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCostCenterID.Value), txtRemark.Text, (bool)ViewState["AutomaticNumberingType"], (Session["FI_AA_TAssetDepreciationAdjustment_Detail"] as DataSet), out varTransactionnumberout);

                        //$$$ If insert into database is sucessful
                        if (varError_Number == 0)
                        {
                            Clear_Page_Control();
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + varTransactionnumberout;
                        }
                        //$$$ If insert into database is not sucessful
                        else
                        {
                            //$$$ If Unique Key Violation 
                            if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                            {
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString();
                            }
                            //$$$ If Other than Unique Key Violation 
                            else
                            {
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString();
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    //$$$ If Screen is in edit mode
                    if ((bool)ViewState["ScreenInEditMode"] == true)
                    {
                        ajxmngr.Alert(ex.Message);
                        //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString();
                    }
                    //$$$ If Screen is in insert mode
                    else
                    {
                        ajxmngr.Alert(ex.Message);
                        //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString();
                    }
                }
                finally
                {
                    objWS_Account = null;
                    objLogin_Information = null;
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            try
            {
                //*** Screen wise changes for parameter
                SearchResult = objWS_Account.FI_AA_TAssetDepreciationAdjustment_Search(0, Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue.ToString()), txtDepAdjNo.Text.ToString(),
                            Convert.ToDateTime(dtpDepAdjDate.SelectedDate == null ? objLogin_Information.NullDate : dtpDepAdjDate.SelectedDate), txtReferenceNumber.Text.ToString(), Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate), Convert.ToInt32(hdfCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCostCenterID.Value), txtRemark.Text,out Sql_MyDataSet, out SQL_MyDataAdapter);

                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["FI_AA_TAssetDepreciationAdjustment_DataSet"] = Sql_MyDataSet;
                    Session["FI_AA_TAssetDepreciationAdjustment_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_TAssetDepreciationAdjustment].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString();
            }
            finally
            {
                objWS_Account = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            //if (Convert.ToBoolean(ViewState["Delete_Confirmation"]) == false)
            //{
            //    BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteConfirmation]["Description"].ToString(), btnDelete.ID, hdfSoftwareSubComponentID.ID);
            //    ViewState["Delete_Confirmation"] = true;
            //    return;
            //}
            //if (Convert.ToBoolean(ViewState["Delete_Confirmation"]) == true)
            //{
            //    ViewState["Delete_Confirmation"] = false;
            //    if ((hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1] == "" ? false : Convert.ToBoolean(hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1])) == false)
            //    {
            //        hdfSoftwareSubComponentID.Value = "";
            //        return;
            //    }
            //    hdfSoftwareSubComponentID.Value = "";
            //    objWS_Account = new WS_MetaCube.WS_Account();
            //    int varError_Number = 0;
            //    DataSet Sql_MyDataSet = new DataSet();
            //    try
            //    {
            //        Sql_MyDataSet = (DataSet)Session["FI_AA_TAssetDepreciationAdjustment_DataSet"];

            //        pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
            //        int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_TAssetDepreciationAdjustment].Rows.Count;

            //        int varDeletedAssetDepreciationAdjustmentID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_TAssetDepreciationAdjustment].Rows[pvarDataSet_RowCounter]["AssetDepreciationAdjustmentID"];
            //        int varReferenceID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_TAssetDepreciationAdjustment].Rows[pvarDataSet_RowCounter]["ReferenceID"];

            //        //$$$ If delete from dataset is successful
            //        if (Delete_From_DataSet(Sql_MyDataSet))
            //        {
            //            //*** Screen wise changes for parameter
            //            varError_Number = objWS_Account.FI_AA_TAssetDepreciationAdjustment_Delete(varDeletedAssetDepreciationAdjustmentID, varReferenceID);

            //            //$$$ If delete from database is successful
            //            if (varError_Number == 0)
            //            {
            //                Sql_MyDataSet.AcceptChanges();
            //                Session["FI_AA_TAssetDepreciationAdjustment_DataSet"] = Sql_MyDataSet;

            //                //$$$ If only one record was present and that was deleted suceessfully.
            //                if ((varTotalCount == 1) && (pvarDataSet_RowCounter == BL_Common.Common.Const_On_First_Record))
            //                {
            //                    Clear_Page_Control();
            //                    Set_Operation_Button();
            //                }
            //                else
            //                {
            //                    //$$$ If last record was deleted and that was deleted suceessfully.
            //                    if (varTotalCount == (pvarDataSet_RowCounter + 1))
            //                    {
            //                        ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
            //                    }
            //                    Set_Control_Value_From_DataSet();
            //                    Set_Navigate_Button();

            //                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
            //                }
            //            }
            //            //$$$ If delete from database is not successful
            //            else
            //            {
            //                if (varError_Number == BL_Common.Common.Const_Foreign_Key_Violation)
            //                {
            //                    Sql_MyDataSet.RejectChanges();
            //                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString();
            //                }
            //                else
            //                {
            //                    Sql_MyDataSet.RejectChanges();
            //                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString();
            //                }
            //            }
            //        }
            //        //$$$ If delete from dataset is not successful
            //        else
            //        {
            //            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString();
            //        }
            //    }
            //    catch
            //    {
            //        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString();
            //    }
            //    finally
            //    {
            //        objWS_Account = null;
            //        Sql_MyDataSet = null;
            //    }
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
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString();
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
                //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString();
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            DataSet Sql_MyDataSet = new DataSet();

            try
            {
                Sql_MyDataSet = (DataSet)Session["FI_AA_TAssetDepreciationAdjustment_DataSet"];

                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_TAssetDepreciationAdjustment].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(txtRecord.Text) - 1;
                    Set_Control_Value_From_DataSet();
                    Set_Navigate_Button();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveDesiredRecord]["Description"].ToString();
                }
                //$$$ If provided record count information is not valid.
                else
                {
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TotalCountExceed]["Description"].ToString();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString();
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
                //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString();
            }
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            {  //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["FI_AA_TAssetDepreciationAdjustment_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_TAssetDepreciationAdjustment].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["FI_AA_TAssetDepreciationAdjustment_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_TAssetDepreciationAdjustment].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        }
                        Set_Control_Value_From_DataSet();
                        lblMessage.Text = lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_AA_TAssetDepreciationAdjustment].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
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
                    Clear_Page_Control();
                    Set_Operation_Button();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString();
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        //Grid New Code
        //$$$ In this readonly column information is getting set as well as if user deletes or remove delete checked any record based on this then edit column image should changed.
        protected void grdAssetInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["SetReadOnlyColumn"]) == true)
            {
                for (int i = 0; i < grdAssetInformation.Items.Count; i++)
                {
                    grdAssetInformation.Items[i][pconst_grdAssetInformation_SerialNo].Text = Convert.ToString((i + 1));
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdAssetInformation, (Session["FI_AA_TAssetDepreciationAdjustment_Detail"] as DataSet).Tables[pconstDataSet_Table_FI_AA_TAssetDepreciationAdjustmentDetail], pconst_grdAssetInformation_Edit, pconst_grdAssetInformation_Delete, i);
                }
                ViewState["SetReadOnlyColumn"] = false;
            }
        }

        //Grid New Code
        protected void grdAssetInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdAssetInformation.DataSource = (DataSet)Session["FI_AA_TAssetDepreciationAdjustment_Detail"];
            }
        }

        //Grid New Code
        //$$$ Sets edit grid row controls style property as per requirement.
        protected void grdAssetInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                (item[pconst_grdAssetInformation_CreditDebitID].Controls[0] as RadComboBox).Width = item.OwnerTableView.Columns[pconst_grdAssetInformation_ColIndex_CreditDebitID].HeaderStyle.Width;
                (item[pconst_grdAssetInformation_DepreciationCharge].Controls[0] as RadNumericTextBox).Width = item.OwnerTableView.Columns[pconst_grdAssetInformation_ColIndex_DepreciationCharge].HeaderStyle.Width;
                (item[pconst_grdAssetInformation_Remark].Controls[0] as TextBox).Width = item.OwnerTableView.Columns[pconst_grdAssetInformation_ColIndex_Remark].HeaderStyle.Width;
                (item[pconst_grdAssetInformation_Remark1].Controls[0] as TextBox).Width = item.OwnerTableView.Columns[pconst_grdAssetInformation_ColIndex_Remark1].HeaderStyle.Width;

                if (objLogin_Information.MultiLanguageSupported == false)
                {
                    (item[pconst_grdAssetInformation_Remark1].Controls[0] as TextBox).Visible = true;
                }
            }
        }

        //Grid New Code
        //$$$ binds dropdown columns combo with event.
    
        //Grid New Code
        protected void grdAssetInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
            //$$$ If New row or exiting row information confirmed by user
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
                Session["FI_AA_TAssetDepreciationAdjustment_Detail"] = null;
                Session["FI_AA_TAssetDepreciationAdjustment_Detail"] = (Session["FI_AA_TAssetDepreciationAdjustment_Detail_Original"] as DataSet).Copy();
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
                ViewState["SetReadOnlyColumn"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (grdAssetInformation.EditItems.Count != 0)
                    {
                        e.Canceled = true;
                    }
                }
            }
        }

        //Grid New Code
        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName)
        {
            DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

            try
            {
                SQL_MyScreenInitialInformation_DataSet = (DataSet)Session["FI_AA_TAssetDepreciationAdjustment_Screen_Initial_Information_Session"];

                if (varColumnUniqueName == pconst_grdAssetInformation_DepreciationCharge)
                {
                    lblMessage.Text = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString();
            }
            finally
            {
                SQL_MyScreenInitialInformation_DataSet = null;
            }
        }

        //Grid New Code
        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_AA_TAssetDepreciationAdjustment_Detail"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex];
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
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                DataSet_Row[pconst_grdAssetInformation_Delete] = false;
                                DataSet_Row[pconst_grdAssetInformation_AssetInformationDetailID] = 0;
                                DataSet_Row[pconst_grdAssetInformation_SerialNo] = grdAssetInformation.Items.Count + 1;

                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                                Session["FI_AA_TAssetDepreciationAdjustment_Detail"] = SQL_MyDataSet_Detail_Information;
                                grdAssetInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdAssetInformation_Edit] = true;
                                Session["FI_AA_TAssetDepreciationAdjustment_Detail"] = SQL_MyDataSet_Detail_Information;
                            }
                        }///New added @@@@@@@@
                    }
                }
                else
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_AA_TAssetDepreciationAdjustment_Detail"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdAssetInformation_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdAssetInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdAssetInformation_Delete].ToString()));
                    Session["FI_AA_TAssetDepreciationAdjustment_Detail"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                e.Canceled = true;
                //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString();
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }


        protected void txtAssetClassCode_TextChanged(object sender, EventArgs e)
        {
            //if (txtAssetClassCode.Text != "")
            //{
            //    DataRow My_DataRow; DataSet My_DataSet = new DataSet();SqlDataAdapter My_SqlDataAdapter;
            //    Search.Quick_Search(Session, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MAssetClassDefination, txtAssetClassCode.Text.Trim(), true, ref My_DataSet, out My_DataRow, out My_SqlDataAdapter);
            //    hdfAssetClassID.Value = My_DataRow["ID"].ToString();
            //    txtAssetClassCode.Text = My_DataRow["Code"].ToString();
            //    txtAssetClassDescription.Text = My_DataRow["Description"].ToString();
            //}
            //else
            //{
            //    hdfAssetClassID.Value = "";
            //    txtAssetClassCode.Text = "";
            //    txtAssetClassDescription.Text = "";
            //}
        }

        protected void txtCostCenterCode_TextChanged(object sender, EventArgs e)
        {
            if (txtCostCenterCode.Text != "")
            {
                //DataRow My_DataRow; DataSet My_DataSet = new DataSet();SqlDataAdapter My_SqlDataAdapter;
                //Search.Quick_Search(Session, (short)BL_Common.Common.Enum_SoftwareComponent.Controlling, (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter, txtCostCenterCode.Text.Trim(), true, ref My_DataSet, out My_DataRow, out My_SqlDataAdapter);
                //hdfCostCenterID.Value = My_DataRow["ID"].ToString();
                //txtCostCenterCode.Text = My_DataRow["Code"].ToString();
                //txtCostCenterDescription.Text = My_DataRow["Description"].ToString();
            }
            else
            {
                hdfCostCenterID.Value = "";
                txtCostCenterCode.Text = "";
                txtCostCenterDescription.Text = "";
            }
        }

        protected void txtCostCenterCodeSearch_TextChanged(object sender, EventArgs e)
        {
            if (txtCostCenterCodeSearch.Text != "")
            {
                //DataRow My_DataRow; DataSet My_DataSet = new DataSet();SqlDataAdapter My_SqlDataAdapter;
                //Search.Quick_Search(Session, (short)BL_Common.Common.Enum_SoftwareComponent.Controlling, (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter, txtCostCenterCode.Text.Trim(), true, ref My_DataSet, out My_DataRow, out My_SqlDataAdapter);
                ////hdfCostCenterID.Value = My_DataRow["ID"].ToString();
                //txtCostCenterCodeSearch.Text = My_DataRow["Code"].ToString();
                //txtCostCenterDescriptionSearch.Text = My_DataRow["Description"].ToString();
            }
            else
            {
                //hdfCostCenterID.Value = "";
                txtCostCenterCodeSearch.Text = "";
                txtCostCenterDescriptionSearch.Text = "";
            }
        }
        ////multilanguage
        ////Grid New Code
        protected void txtDepreciationCategory_TextChanged(object sender, EventArgs e)
        {
            //DataRow My_DataRow; DataSet My_DataSet = new DataSet();SqlDataAdapter My_SqlDataAdapter;

            if ((sender as TextBox).Text != "")
            {
                //Search.Quick_Search(Session, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationCategory, (sender as TextBox).Text.ToString(), true, ref My_DataSet, out My_DataRow, out My_SqlDataAdapter);
                //hdfDepreciationCategoryID.Value = My_DataRow["ID"].ToString();
                //txtDepreciationCategoryCode.Text = My_DataRow["Code"].ToString();
                //txtDepreciationCatgoryDescription.Text = My_DataRow["Description"].ToString();
            }
            else
            {
                hdfDepreciationCategoryID.Value = "";
                txtDepreciationCategoryCode.Text = "";
                txtDepreciationCatgoryDescription.Text = "";
            }
        }


        protected void cmbNumberingType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbNumberingType.Text != "")
            {
                //DataRow My_DataRow; DataSet My_DataSet = new DataSet();SqlDataAdapter My_SqlDataAdapter;
                //Search.Quick_Search(Session, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, "", true, ref My_DataSet, out My_DataRow, out My_SqlDataAdapter, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginReferenceID, 0, Convert.ToInt32(cmbNumberingType.SelectedValue));
                //cmbNumberingType.SelectedValue = My_DataRow["ID"].ToString();
                //txtNumberingDescription.Text = My_DataRow["Description"].ToString();
            }
            else
            {
                txtNumberingDescription.Text = "";
                cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            }
        }

        protected void dsCreditDebitID_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsCreditDebitID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_creditdebit,objLogin_Information.LoginLanguageID,true);
        }

        

        protected void txtFromTagNo_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow=null; DataSet My_DataSet = new DataSet();
            //SqlDataAdapter My_SqlDataAdapter;
            if (txtFromTagNo.Text != "")
            {
               // Search.Quick_Search(Session, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation, txtFromTagNo.Text.ToString(), true, ref My_DataSet, out My_DataRow, out My_SqlDataAdapter, false, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, 0, objLogin_Information.LoginReferenceID, Convert.ToInt32(hdfAssetID.Value == ""? BL_Common.Common.Const_Zero_Value_In_String_DataType :hdfAssetID.Value), txtFromTagNo.Text.ToString(), txtFromTagNo.Text.ToString(), 0);
                hdfAssetTagInformationDetailID.Value = My_DataRow["ID"].ToString();
                txtFromTagNo.Text = My_DataRow["Description"].ToString();
            }
            else
            {
                hdfAssetTagInformationDetailID.Value = "";
                txtFromTagNo.Text = "";
            }
        }

        protected void txtToTagNo_TextChanged(object sender, EventArgs e)
        {
            //DataRow My_DataRow; DataSet My_DataSet = new DataSet();SqlDataAdapter My_SqlDataAdapter;
            if (txtToTagNo.Text != "")
            {
                //Search.Quick_Search(Session, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation, txtToTagNo.Text.ToString(), true, ref My_DataSet, out My_DataRow, out My_SqlDataAdapter, false, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, 0, objLogin_Information.LoginReferenceID, Convert.ToInt32(hdfAssetID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAssetID.Value), txtToTagNo.Text.ToString(), txtToTagNo.Text.ToString(), 0);
                //hdfAssetTagInformationDetailID.Value = My_DataRow["ID"].ToString();
                //txtToTagNo.Text = My_DataRow["Description"].ToString();
            }
            else
            {
                hdfAssetTagInformationDetailID.Value = "";
                txtToTagNo.Text = "";
            }
        }

        protected void txtAssetCode_TextChanged(object sender, EventArgs e)
        {
            //DataRow My_DataRow; DataSet My_DataSet = new DataSet();SqlDataAdapter My_SqlDataAdapter;
            if (txtAssetCode.Text != "")
            {
                //Search.Quick_Search(Session, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation, txtAssetCode.Text.ToString(), true, ref My_DataSet, out My_DataRow, out My_SqlDataAdapter, true, BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, 0, objLogin_Information.LoginReferenceID, objLogin_Information.LoginLanguageID, 0, "", "", txtAssetCode.Text, objLogin_Information.NullDate, 0, 0, "", true);
                //hdfAssetID.Value = My_DataRow["ID"].ToString();
                //hdfAssetReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                //txtAssetCode.Text = My_DataRow["Code"].ToString();
                //txtAssetDescription.Text = My_DataRow["Description"].ToString();
            }
            else
            {
                hdfAssetID.Value = "";
                hdfAssetReferenceID.Value = "";
                txtAssetCode.Text = "";
                txtAssetDescription.Text = "";
            }
        }

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            if (txtAssetCode.Text == "")
            {
                rqfvAssetCode.Enabled = true;
            }
            else if (txtFromTagNo.Text == "")
            {
                rqfvFromTagNo.Enabled = true;
            }
            else
            {
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["AssetDepreciationAdjustmentID"]), Convert.ToInt32(ViewState["ReferenceID"]), false);
                grdAssetInformation.Rebind();
            }
        }
    }
}
