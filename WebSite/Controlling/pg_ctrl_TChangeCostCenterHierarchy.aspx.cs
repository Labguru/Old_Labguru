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

namespace DentaSoft.Controlling
{
    public partial class pg_ctrl_TChangeCostCenterHierarchy : System.Web.UI.Page
    {

        #region Varibles_Declaration

        const byte pconstDataSet_Table_ctrl_TChangeCostCenterHierarchy = 0;
        const byte pconstDataSet_Table_ctrl_TChangeCostCenterHierarchyDetail = 0;

        WS_MetaCube.WS_Controlling objWS_Controlling;

        int pvarDataSet_RowCounter;


        const string pconst_grdCompanyInformation_Edit = "Edit";
        const string pconst_grdCompanyInformation_Delete = "Delete";
        const string pconst_grdCompanyInformation_CostCenterHierarchyDetailID = "CostCenterHierarchyDetailID";
        const string pconst_grdCompanyInformation_ReferenceID = "ReferenceID";
        const string pconst_grdCompanyInformation_CostCenterHierarchyID = "CostCenterHierarchyID";
        const string pconst_grdCompanyInformation_FromCompanyID = "FromCompanyID#";
        const string pconst_grdCompanyInformation_FromCompanyCode = "FromCompanyCode@";
        const string pconst_grdCompanyInformation_FromCompany = "FromCompany$";
        const string pconst_grdCompanyInformation_ToCompanyID = "ToCompanyID#";
        const string pconst_grdCompanyInformation_ToCompanyCode = "ToCompanyCode@";
        const string pconst_grdCompanyInformation_ToCompany = "ToCompany$";
        const string pconst_grdCompanyInformation_Createdby = "Createdby";
        const string pconst_grdCompanyInformation_CreationDate = "CreationDate";
        const string pconst_grdCompanyInformation_ModifyBy = "ModifyBy";
        const string pconst_grdCompanyInformation_ModificationDate = "ModificationDate";

        const int pconst_grdCompanyInformation_ColIndex_Edit = 0;
        const int pconst_grdCompanyInformation_ColIndex_Delete = 1;
        const int pconst_grdCompanyInformation_ColIndex_CostCenterHierarchyDetailID = 2;
        const int pconst_grdCompanyInformation_ColIndex_ReferenceID = 3;
        const int pconst_grdCompanyInformation_ColIndex_CostCenterHierarchyID = 4;
        const int pconst_grdCompanyInformation_ColIndex_FromCompanyID = 5;
        const int pconst_grdCompanyInformation_ColIndex_FromCompanyCode = 6;
        const int pconst_grdCompanyInformation_ColIndex_FromCompany = 7;
        const int pconst_grdCompanyInformation_ColIndex_ToCompanyID = 8;
        const int pconst_grdCompanyInformation_ColIndex_ToCompanyCode = 9;
        const int pconst_grdCompanyInformation_ColIndex_ToCompany = 10;
        const int pconst_grdCompanyInformation_ColIndex_Createdby = 11;
        const int pconst_grdCompanyInformation_ColIndex_CreationDate = 12;
        const int pconst_grdCompanyInformation_ColIndex_ModifyBy = 13;
        const int pconst_grdCompanyInformation_ColIndex_ModificationDate = 14;


        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                //rqfvOrganizationunit.ErrorMessage = (Session["CTRL_TChangeCostCenterHierarchy_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvNumberingSystem.ErrorMessage = (Session["CTRL_TChangeCostCenterHierarchy_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvTransactionno.ErrorMessage = (Session["CTRL_TChangeCostCenterHierarchy_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvTransactiondate.ErrorMessage = (Session["CTRL_TChangeCostCenterHierarchy_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvStatus.ErrorMessage = (Session["CTRL_TChangeCostCenterHierarchy_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                rqfvReferenceEntryDate.ErrorMessage = (Session["CTRL_TChangeCostCenterHierarchy_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                rqfvCostCenter.ErrorMessage = (Session["CTRL_TChangeCostCenterHierarchy_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
                rqfvNewParentCostCenter.ErrorMessage = (Session["CTRL_TChangeCostCenterHierarchy_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString();

            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button(((Session["CTRL_TChangeCostCenterHierarchy_DataSet"] as DataSet) == null ? null : (Session["CTRL_TChangeCostCenterHierarchy_DataSet"] as DataSet).Tables[pconstDataSet_Table_ctrl_TChangeCostCenterHierarchy]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
                //BL_Common.Form_Common_Method.Set_Navigate_Button(((Session["CTRL_TChangeCostCenterHierarchy_DataSet"] as DataSet) == null ? null : (Session["CTRL_TChangeCostCenterHierarchy_DataSet"] as DataSet).Tables[pconstDataSet_Table_ctrl_TChangeCostCenterHierarchy]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton_Top);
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
                //BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["CTRL_TChangeCostCenterHierarchy_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["CTRL_TChangeCostCenterHierarchy_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton_Top, true);
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["CTRL_TChangeCostCenterHierarchy_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["CTRL_TChangeCostCenterHierarchy_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, true);
                Set_Navigate_Button();
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton, (Session["CTRL_TChangeCostCenterHierarchy_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
                //BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise(pnlOperationButton_Top, (Session["CTRL_TChangeCostCenterHierarchy_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet(DataSet Sql_MyDataSet, int varRowCounter)
        {
            DataSet Sql_MyDataSet_Detail = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                pvarDataSet_RowCounter = varRowCounter;

                //*** Screen wise changes
                ViewState["CostCenterHierarchyID"] = (Session["CTRL_TChangeCostCenterHierarchy_DataSet"] as DataSet).Tables[pconstDataSet_Table_ctrl_TChangeCostCenterHierarchy].Rows[pvarDataSet_RowCounter]["CostCenterHierarchyID"].ToString();
                ViewState["ReferenceID"] = (Session["CTRL_TChangeCostCenterHierarchy_DataSet"] as DataSet).Tables[pconstDataSet_Table_ctrl_TChangeCostCenterHierarchy].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();

                //hdfOrganizationunitID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_ctrl_TChangeCostCenterHierarchy].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                //txtOrganizationUnitCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_ctrl_TChangeCostCenterHierarchy].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                //txtOrganizationunitdescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_ctrl_TChangeCostCenterHierarchy].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();

                //txtOrganizationUnitCode.ReadOnly = true;
                //imgbtnOrganizationunit.Enabled = false;
                cmbNumberingSystem.Items.Clear();

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.CTRL_TChangeCostCenterHierarchy, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, 0, 0, 0, true, true);
                cmbNumberingSystem.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_ctrl_TChangeCostCenterHierarchy].Rows[pvarDataSet_RowCounter]["NumberingsystemID"].ToString();
                txtNumberingTypeDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_ctrl_TChangeCostCenterHierarchy].Rows[pvarDataSet_RowCounter]["Numberingsystem"].ToString();
                cmbNumberingSystem.Enabled = false;
                Set_Numbering_System_ViewState();

                txtTransactionno.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_ctrl_TChangeCostCenterHierarchy].Rows[pvarDataSet_RowCounter]["TransactionNumber"].ToString();
                dtpTransactiondate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_ctrl_TChangeCostCenterHierarchy].Rows[pvarDataSet_RowCounter]["TransactionDate"].ToString());
                txtReferenceEntryNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_ctrl_TChangeCostCenterHierarchy].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"].ToString();
                dtpReferenceEntryDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_ctrl_TChangeCostCenterHierarchy].Rows[pvarDataSet_RowCounter]["EntryDate"].ToString());
                txtRemark.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_ctrl_TChangeCostCenterHierarchy].Rows[pvarDataSet_RowCounter]["Remark"].ToString();
                cmbStatus.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_ctrl_TChangeCostCenterHierarchy].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();
                ViewState["StatusID"] = Convert.ToByte(cmbStatus.SelectedValue);

                hdfCostCenterID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_ctrl_TChangeCostCenterHierarchy].Rows[pvarDataSet_RowCounter]["CostCenterID"].ToString();
                txtCostCenterCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_ctrl_TChangeCostCenterHierarchy].Rows[pvarDataSet_RowCounter]["CostCenterCode"].ToString();
                txtCostCenterDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_ctrl_TChangeCostCenterHierarchy].Rows[pvarDataSet_RowCounter]["CostCenter"].ToString();

                hdfParentCostCenterID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_ctrl_TChangeCostCenterHierarchy].Rows[pvarDataSet_RowCounter]["FromParentCostCenterID"].ToString();
                txtParentCostCenterCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_ctrl_TChangeCostCenterHierarchy].Rows[pvarDataSet_RowCounter]["FromParentCostCenterCode"].ToString();
                txtParentCostCenterDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_ctrl_TChangeCostCenterHierarchy].Rows[pvarDataSet_RowCounter]["FromParentCostCenter"].ToString();

                hdfNewParentCostCenterID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_ctrl_TChangeCostCenterHierarchy].Rows[pvarDataSet_RowCounter]["ToParentCostCenterID"].ToString();
                txtNewParentCostCenterCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_ctrl_TChangeCostCenterHierarchy].Rows[pvarDataSet_RowCounter]["ToParentCostCenterCode"].ToString();
                txtNewParentCostCenterDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_ctrl_TChangeCostCenterHierarchy].Rows[pvarDataSet_RowCounter]["ToParentCostCenter"].ToString();

                chkIsPrimary.Checked = Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_ctrl_TChangeCostCenterHierarchy].Rows[pvarDataSet_RowCounter]["IsPrimary"]);

                ChkIsPrimary_CheckedChanged();
                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_ctrl_TChangeCostCenterHierarchy].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_ctrl_TChangeCostCenterHierarchy].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Controlling, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,true, Sql_MyDataSet.Tables[pconstDataSet_Table_ctrl_TChangeCostCenterHierarchy].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Controlling, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,true, Sql_MyDataSet.Tables[pconstDataSet_Table_ctrl_TChangeCostCenterHierarchy].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());
                lblAuthorizedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_ctrl_TChangeCostCenterHierarchy].Rows[pvarDataSet_RowCounter]["AuthorizedBy"].ToString();
                lblAuthorizationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Controlling, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,true, Sql_MyDataSet.Tables[pconstDataSet_Table_ctrl_TChangeCostCenterHierarchy].Rows[pvarDataSet_RowCounter]["AuthorizationDate"].ToString());

                txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Controlling, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,true, (pvarDataSet_RowCounter + 1).ToString());

                lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Controlling, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,true, Sql_MyDataSet.Tables[pconstDataSet_Table_ctrl_TChangeCostCenterHierarchy].Rows.Count.ToString());

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.CTRL_TChangeCostCenterHierarchy)] = null;
                Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.CTRL_TChangeCostCenterHierarchy)] = null;

                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(ViewState["CostCenterHierarchyID"]), false);

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionno);

                //BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise(pnlOperationButton, Convert.ToByte(Sql_MyDataSet.Tables[pconstDataSet_Table_FI_aa_tjournalvoucherdetail].Rows[pvarDataSet_RowCounter]["StatusID"]));
                //BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise(pnlOperationButton_Top, Convert.ToByte(Sql_MyDataSet.Tables[pconstDataSet_Table_FI_aa_tjournalvoucherdetail].Rows[pvarDataSet_RowCounter]["StatusID"]));
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                if (objLogin_Information.LoginRoleTypeID == (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                //else
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                //}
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
                Sql_MyDataSet = (DataSet)Session["CTRL_TChangeCostCenterHierarchy_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                Sql_MyDataSet.Tables[pconstDataSet_Table_ctrl_TChangeCostCenterHierarchy].Rows[pvarDataSet_RowCounter]["NumberingsystemID"] = cmbNumberingSystem.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_ctrl_TChangeCostCenterHierarchy].Rows[pvarDataSet_RowCounter]["Numberingsystem"] = txtNumberingTypeDescription.Text.Trim();
                //Sql_MyDataSet.Tables[pconstDataSet_Table_ctrl_TChangeCostCenterHierarchy].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"] = hdfOrganizationunitID.Value;
                //Sql_MyDataSet.Tables[pconstDataSet_Table_ctrl_TChangeCostCenterHierarchy].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"] = txtOrganizationUnitCode.Text.Trim();
                //Sql_MyDataSet.Tables[pconstDataSet_Table_ctrl_TChangeCostCenterHierarchy].Rows[pvarDataSet_RowCounter]["OrganizationUnit"] = txtOrganizationunitdescription.Text.Trim();

                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_ctrl_TChangeCostCenterHierarchy].Rows[pvarDataSet_RowCounter]["TransactionNumber"] = txtTransactionno.Text.Trim();
                }

                Sql_MyDataSet.Tables[pconstDataSet_Table_ctrl_TChangeCostCenterHierarchy].Rows[pvarDataSet_RowCounter]["CostCenterID"] = hdfCostCenterID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_ctrl_TChangeCostCenterHierarchy].Rows[pvarDataSet_RowCounter]["CostCenterCode"] = txtCostCenterCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_ctrl_TChangeCostCenterHierarchy].Rows[pvarDataSet_RowCounter]["CostCenter"] = txtCostCenterDescription.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_ctrl_TChangeCostCenterHierarchy].Rows[pvarDataSet_RowCounter]["FromParentCostCenterID"] = hdfParentCostCenterID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_ctrl_TChangeCostCenterHierarchy].Rows[pvarDataSet_RowCounter]["FromParentCostCenterCode"] = txtParentCostCenterCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_ctrl_TChangeCostCenterHierarchy].Rows[pvarDataSet_RowCounter]["FromParentCostCenter"] = txtParentCostCenterDescription.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_ctrl_TChangeCostCenterHierarchy].Rows[pvarDataSet_RowCounter]["ToParentCostCenterID"] = Convert.ToInt32(hdfNewParentCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfNewParentCostCenterID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_ctrl_TChangeCostCenterHierarchy].Rows[pvarDataSet_RowCounter]["ToParentCostCenterCode"] = txtNewParentCostCenterCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_ctrl_TChangeCostCenterHierarchy].Rows[pvarDataSet_RowCounter]["ToParentCostCenter"] = txtNewParentCostCenterDescription.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_ctrl_TChangeCostCenterHierarchy].Rows[pvarDataSet_RowCounter]["IsPrimary"] = chkIsPrimary.Checked;

                Sql_MyDataSet.Tables[pconstDataSet_Table_ctrl_TChangeCostCenterHierarchy].Rows[pvarDataSet_RowCounter]["TransactionDate"] =  dtpTransactiondate.SelectedDate;
                Sql_MyDataSet.Tables[pconstDataSet_Table_ctrl_TChangeCostCenterHierarchy].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"] = txtReferenceEntryNumber.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_ctrl_TChangeCostCenterHierarchy].Rows[pvarDataSet_RowCounter]["EntryDate"] = Convert.ToDateTime(dtpReferenceEntryDate.SelectedDate);
                Sql_MyDataSet.Tables[pconstDataSet_Table_ctrl_TChangeCostCenterHierarchy].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemark.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_ctrl_TChangeCostCenterHierarchy].Rows[pvarDataSet_RowCounter]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);

                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["CTRL_TChangeCostCenterHierarchy_DataSet"] = Sql_MyDataSet;
                //Set_Reversal_Information();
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_ctrl_TChangeCostCenterHierarchy].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                varReturnVal = false;
            }
            return varReturnVal;
        }

        #endregion

        #region Numbering_Type_Defined

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Numbering_Type_Defined()
        {
            if (cmbNumberingSystem.Items.Count == BL_Common.Common.Const_Numberingsystem_ItemCount)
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

        #region Set_Default_OU_Value

        //protected void Set_Default_OU_Value()
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    if (objLogin_Information.RoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
        //    {
        //        txtOrganizationUnitCode.ReadOnly = true;
        //        imgbtnOrganizationunit.Enabled = false;
        //        rqfvOrganizationunit.Enabled = false;
        //        txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
        //        txtOrganizationunitdescription.Text = objLogin_Information.LoginOrganizationUnit;
        //        hdfOrganizationunitID.Value = Convert.ToString(objLogin_Information.LoginOrganizationUnitID);

        //        txtOrganizationUnitCode.ReadOnly = true;
        //        imgbtnOrganizationunit.Enabled = false;

        //        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.CTRL_TChangeCostCenterHierarchy, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
        //        if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
        //        {
        //            txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
        //        }
        //        else
        //        {
        //            txtNumberingTypeDescription.Text = "";
        //        }
        //        Set_Numbering_System_ViewState();
        //    }
        //    else
        //    {
        //        txtOrganizationUnitCode.Text = "";
        //        txtOrganizationunitdescription.Text = "";
        //        hdfOrganizationunitID.Value = "";

        //        txtOrganizationUnitCode.ReadOnly = false;
        //        imgbtnOrganizationunit.Enabled = true;
        //    }
        //}

        #endregion

        #region Set_Focus_To_Next_Control

        protected void Set_Focus_To_Next_Control(object sender)
        {
            //if (sender == txtOrganizationUnitCode || sender == imgbtnOrganizationunit)
            //{
            //    if (txtOrganizationUnitCode.Text == "")
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            //    }
            //    else if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingSystem.SelectedValue == "")
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
            //    }
            //    else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtTransactionno.Text == "")
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionno);
            //    }
            //    else if (dtpTransactiondate.Text == "")
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpTransactiondate);
            //    }
            //    else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
            //    }
            //    else if (dtpReferenceEntryDate.Text == "")
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReferenceEntryDate);
            //    }
            //    else if (txtCostCenterCode.Text == "")
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCostCenterCode);
            //    }
            //    else if (txtNewParentCostCenterCode.Text == "" && txtNewParentCostCenterCode.Enabled == true)
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNewParentCostCenterCode);
            //    }
            //    else
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkIsPrimary);
            //    }
            //}
            //else 
            if (sender == cmbNumberingSystem)
            {
                if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingSystem.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtTransactionno.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionno);
                }
                else if (dtpTransactiondate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpTransactiondate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (dtpReferenceEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReferenceEntryDate);
                }
                else if (txtCostCenterCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCostCenterCode);
                }
                else if (txtNewParentCostCenterCode.Text == "" && txtNewParentCostCenterCode.Enabled == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNewParentCostCenterCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkIsPrimary);
                }
            }
            else if (sender == txtTransactionno || sender == imgbtnTransactionno)
            {
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtTransactionno.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionno);
                }
                else if (dtpTransactiondate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpTransactiondate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (dtpReferenceEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReferenceEntryDate);
                }
                else if (txtCostCenterCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCostCenterCode);
                }
                else if (txtNewParentCostCenterCode.Text == "" && txtNewParentCostCenterCode.Enabled == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNewParentCostCenterCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkIsPrimary);
                }
            }
            else if (sender == dtpTransactiondate)
            {
                if (dtpTransactiondate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpTransactiondate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (dtpReferenceEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReferenceEntryDate);
                }
                else if (txtCostCenterCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCostCenterCode);
                }
                else if (txtNewParentCostCenterCode.Text == "" && txtNewParentCostCenterCode.Enabled == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNewParentCostCenterCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkIsPrimary);
                }
            }
            else if (sender == cmbStatus)
            {
                if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (dtpReferenceEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReferenceEntryDate);
                }
                else if (txtCostCenterCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCostCenterCode);
                }
                else if (txtNewParentCostCenterCode.Text == "" && txtNewParentCostCenterCode.Enabled == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNewParentCostCenterCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkIsPrimary);
                }
            }
            else if (sender == dtpReferenceEntryDate)
            {
                if (dtpReferenceEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReferenceEntryDate);
                }
                else if (txtCostCenterCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCostCenterCode);
                }
                else if (txtNewParentCostCenterCode.Text == "" && txtNewParentCostCenterCode.Enabled == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNewParentCostCenterCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkIsPrimary);
                }
            }
            else if (sender == txtCostCenterCode)
            {
                if (txtCostCenterCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCostCenterCode);
                }
                else if (txtNewParentCostCenterCode.Text == "" && txtNewParentCostCenterCode.Enabled == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNewParentCostCenterCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkIsPrimary);
                }
            }
            else if (sender == txtNewParentCostCenterCode)
            {
                if (txtNewParentCostCenterCode.Text == "" && txtNewParentCostCenterCode.Enabled == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNewParentCostCenterCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkIsPrimary);
                }
            }
            else if (sender == chkIsPrimary)
            {
                if (chkIsPrimary.Checked == false)
                {
                    if (txtNewParentCostCenterCode.Text == "" && txtNewParentCostCenterCode.Enabled == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNewParentCostCenterCode);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    }
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCompanyInformation);
            }
        }

        #endregion

        #region Set_Default_Value_In_Controls

        protected void Set_Default_Value_In_Controls()
        {
            cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
            Set_Value_To_DateTime_Controls();
            Set_Numbering_System_ViewState();
            //Set_Default_OU_Value();
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes

                ViewState["StatusID"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                cmbNumberingSystem.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtNumberingTypeDescription.Text = "";
                
                txtTransactionno.Text = "";
                hdfCostCenterHierarchyID.Value = "";
                txtReferenceEntryNumber.Text = "";
                txtRemark.Text = "";
                dtpReferenceEntryDate.SelectedDate = null;
                dtpTransactiondate.SelectedDate = null;

                hdfCostCenterID.Value = "";
                txtCostCenterCode.Text = "";
                txtCostCenterDescription.Text = "";

                hdfParentCostCenterID.Value = "";
                txtParentCostCenterCode.Text = "";
                txtParentCostCenterDescription.Text = "";

                hdfNewParentCostCenterID.Value = "";
                txtNewParentCostCenterCode.Text = "";
                txtNewParentCostCenterDescription.Text = "";

                chkIsPrimary.Checked = false;

                txtNewParentCostCenterCode.Enabled = true;
                rqfvNewParentCostCenter.Enabled = true;
                imgbtnNewParentCostCenterCode.Enabled = true;
                lblNewParentCostCenter.Font.Bold = true;

                ViewState["CostCenterHierarchyID"] = 0;
                ViewState["ReferenceID"] = 0;

                ViewState["AutomaticNumberingSystem"] = false;
                ViewState["Detail_Info_Changed"] = false;

                //if (objLogin_Information.RoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                //{
                //    hdfOrganizationunitID.Value = "";
                //    txtOrganizationUnitCode.Text = "";
                //    txtOrganizationunitdescription.Text = "";

                //    cmbNumberingSystem.Items.Clear();
                //    txtNumberingTypeDescription.Text = "";
                //    txtOrganizationUnitCode.ReadOnly = false;
                //    imgbtnOrganizationunit.Enabled = true;
                //}
                //else
                //{
                //    cmbNumberingSystem.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                //    txtNumberingTypeDescription.Text = "";
                //}

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Value_In_Controls();
                    if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                    {
                        cmbNumberingSystem.SelectedValue = Convert.ToString(ViewState["DefaultNumberingSystemValue"]);
                        txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                        Set_Numbering_System_ViewState();
                    }
                }

                //Set_Focus_To_Next_Control(txtOrganizationUnitCode);

                cmbNumberingSystem.Enabled = true;

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";
                lblAuthorizedBy.Text = "";
                lblAuthorizationDate.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";
                hdfSearchComponent.Value = "";
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.CTRL_TChangeCostCenterHierarchy)] = null;
                Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.CTRL_TChangeCostCenterHierarchy)] = null;

                ViewState["ReferenceID"] = 0;
                ViewState["CostCenterHierarchyID"] = 0;
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                Session["CTRL_TChangeCostCenterHierarchy_DataAdapter"] = null;
                Session["CTRL_TChangeCostCenterHierarchy_DataSet"] = null;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(ViewState["CostCenterHierarchyID"]), false);
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Set_Numbering_System_ViewState

        private void Set_Numbering_System_ViewState()
        {
            if ((cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType) || (cmbNumberingSystem.SelectedValue == ""))
            {
                txtNumberingTypeDescription.Text = "";
                ViewState["AutomaticNumberingSystem"] = false;
                lblTransactiondate.Font.Bold = true;
                lblTransactionNo.Font.Italic = true;
                rqfvTransactionno.Enabled = true;
            }
            else if (Convert.ToInt32(cmbNumberingSystem.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))
            {
                txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                ViewState["AutomaticNumberingSystem"] = false;
                lblTransactiondate.Font.Bold = true;
                lblTransactionNo.Font.Italic = true;
                rqfvTransactionno.Enabled = true;
            }
            else
            {
                txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                ViewState["AutomaticNumberingSystem"] = true;
                lblTransactionNo.Font.Bold = false;
                lblTransactionNo.Font.Italic = false;
                rqfvTransactionno.Enabled = false;
            }
        }

        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window
        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Controlling, BL_Common.Common.Enum_SoftwareSubComponent.CTRL_TChangeCostCenterHierarchy, txtTransactionno, txtTransactionno.ID, imgbtnTransactionno.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Logistic, BL_Common.Common.Enum_SoftwareSubComponent.LO_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationunit.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Controlling, BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter, txtParentCostCenterCode, txtParentCostCenterCode.ID, imgbtnParentCostCenterCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Controlling, BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter, txtCostCenterCode, txtCostCenterCode.ID, imgbtnCostCenterCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Controlling, BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter, txtNewParentCostCenterCode, txtNewParentCostCenterCode.ID, imgbtnNewParentCostCenterCode.ID, "", 0, "");


            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtNumberingTypeDescription, txtNumberingTypeDescription.ID, "NOBUTTON", "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_TChangeCostCenterHierarchy);
        }
        #endregion

        #region Set DateTime Controls
        public void Set_Value_To_DateTime_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            dtpTransactiondate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date,  objLogin_Information.NullDate);
            dtpReferenceEntryDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date,  objLogin_Information.NullDate);
        }
        #endregion

        #region Update_Record
        private int Update_Record(bool varFromAuthorized, BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {
            objWS_Controlling = new WS_MetaCube.WS_Controlling();

            int varError_Number = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                DataSet Sql_MyDataSet = new DataSet();
                Sql_MyDataSet = (DataSet)Session["CTRL_TChangeCostCenterHierarchy_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                varError_Number = objWS_Controlling.Ctrl_TChangeCostCenterHierarchy_Update(Convert.ToInt32(ViewState["CostCenterHierarchyID"]),
                                        Convert.ToInt32(ViewState["ReferenceID"]),
                                        txtTransactionno.Text.Trim(), Convert.ToDateTime(dtpTransactiondate.SelectedDate),
                                        txtReferenceEntryNumber.Text.Trim(),
                                        Convert.ToDateTime(dtpReferenceEntryDate.SelectedDate),
                                        Convert.ToInt32(hdfCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCostCenterID.Value),
                                        Convert.ToInt32(hdfParentCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentCostCenterID.Value),
                                        Convert.ToInt32(hdfNewParentCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfNewParentCostCenterID.Value),
                                        txtRemark.Text,
                                        Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]), varFromAuthorized,
                                        (Session["CTRL_TChangeCostCenterHierarchyDetail_DataSet"] as DataSet),
                                        ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.CTRL_TChangeCostCenterHierarchy)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.CTRL_TChangeCostCenterHierarchy)] as DataSet).Copy()));

                Sql_MyDataSet = null;

                //$$$ If update into database is sucessful
                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    //$$$ If update into dataset is sucessful
                    if (Update_Into_DataSet())
                    {
                        Set_Control_Value_From_DataSet((Session["CTRL_TChangeCostCenterHierarchy_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
                        Set_Operation_Button();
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
                }
            }
            catch
            {
                varError_Number = -1;
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSaveAndAuthorize);
                }
                else if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
            }
            finally
            {
                objWS_Controlling = null;
                objLogin_Information = null;
            }
            return varError_Number;
        }
        #endregion

        #region Insert_Record

        private int Insert_Record(bool varFromAuthorized, BL_Common.Common.Enum_Operation_Button enum_Operation_Button, out string varCostCenterHierarchyNo)
        {
            objWS_Controlling = new WS_MetaCube.WS_Controlling();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            int varError_Number = 0;
            varCostCenterHierarchyNo = "";
            try
            {
                //$$$ If Screen is in insert mode then insert record
                //*** Screen wise changes for parameters

                varError_Number = objWS_Controlling.Ctrl_TChangeCostCenterHierarchy_Insert(
                    //Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value),
                    0,
                    Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                    Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue),
                    txtTransactionno.Text,
                    Convert.ToDateTime(dtpTransactiondate.SelectedDate),
                    txtReferenceEntryNumber.Text,
                    Convert.ToDateTime(dtpReferenceEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpReferenceEntryDate.SelectedDate),
                    Convert.ToInt32(hdfCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCostCenterID.Value),
                    Convert.ToInt32(hdfParentCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentCostCenterID.Value),
                    Convert.ToInt32(hdfNewParentCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfNewParentCostCenterID.Value),
                    txtRemark.Text, Convert.ToInt32(hdfControllingAreaID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfControllingAreaID.Value),
                    Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]),
                    varFromAuthorized, (Session["CTRL_TChangeCostCenterHierarchyDetail_DataSet"] as DataSet), ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.CTRL_TChangeCostCenterHierarchy)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.CTRL_TChangeCostCenterHierarchy)] as DataSet).Copy()),
                    out varCostCenterHierarchyNo);

                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }

                    Clear_Page_Control(true);
                    Set_Operation_Button();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + varCostCenterHierarchyNo;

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
                }
            }
            catch
            {
                varError_Number = -1;
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSaveAndAuthorize);
                }
                else if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
            }
            finally
            {
                objWS_Controlling = null;
                objLogin_Information = null;
            }
            return varError_Number;
        }
        #endregion

        #region Cancel_Record

        protected void Cancel_Record()
        {
            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_TChangeCostCenterHierarchy, Convert.ToInt32(ViewState["CostCenterHierarchyID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), 0, false, 0, null, null) == 0)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelSuccessful]["Description"].ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                ((DataSet)Session["CTRL_TChangeCostCenterHierarchy_DataSet"]).Tables[pconstDataSet_Table_ctrl_TChangeCostCenterHierarchy].Rows[(int)ViewState["DataSet_RowCounter"]]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
                Set_Operation_Button();
            }
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionno);
            }
        }

        #endregion

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.CTRL_TChangeCostCenterHierarchy, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, 0, 0, 0, true, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.CTRL_TChangeCostCenterHierarchy), objLogin_Information.LoginLanguageID, true);
        }

        protected void fnSetControllingAreaInformation()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
            {
                hdfControllingAreaID.Value = objLogin_Information.LoginCompanyControllingAreaID.ToString();
                txtControllingAreaCode.Text = objLogin_Information.LoginCompanyControllingAreaCode;
                txtControllingArea.Text = objLogin_Information.LoginCompanyControllingArea;

                txtControllingAreaCode.ReadOnly = true;
                txtControllingArea.ReadOnly = true;
                //imgbtnControllingAreaCode.Enabled = false;
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAccountGroupCode);
            }
            else
            {
                txtControllingAreaCode.Text = "";
                txtControllingArea.Text = "";
                hdfControllingAreaID.Value = "";
                txtControllingAreaCode.ReadOnly = false;
                txtControllingArea.ReadOnly = false;
                //imgbtnControllingAreaCode.Enabled = true;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtControllingAreaCode);
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            if (!Page.IsPostBack)
            {
                objWS_Controlling = new WS_MetaCube.WS_Controlling();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_Controlling.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.CTRL_TChangeCostCenterHierarchy, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["CTRL_TChangeCostCenterHierarchy_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmCostCenter);

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Controlling, BL_Common.Common.Enum_SoftwareSubComponent.CTRL_TChangeCostCenterHierarchy, hlnkHelp);
                    //BL_Common.Form_Common_Method.InsertPageContolLableInMultiLanguage(frmCostCenter, 14006, 2, "A", "Metacube", "Common_i18N");
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["CostCenterHierarchyID"] = 0;
                    ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    Fill_Combo();
                    Set_Default_Value_In_Controls();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Validator_Error_Message();
                    Set_Operation_Button();
                    ViewState["StatusID"] = cmbStatus.SelectedValue;
                    fnSetControllingAreaInformation();
                    Set_Focus_To_Next_Control(cmbNumberingSystem);
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(ViewState["CostCenterHierarchyID"]), true);

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_Controlling = null;
                    objLogin_Information = null;
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            objWS_Controlling = new WS_MetaCube.WS_Controlling();
            string varTransactionNumber = "";
            if (Page.IsValid)
            {
                int varError_Number = 0;

                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    switch (Convert.ToByte(cmbStatus.SelectedValue))
                    {
                        case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                            {
                                if ((bool)ViewState["ScreenInEditMode"] == true)
                                {
                                    varError_Number = Update_Record(false, BL_Common.Common.Enum_Operation_Button.Save);
                                    if (varError_Number == 0)
                                    {
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                    }
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                    }
                                }
                                else
                                {
                                    varError_Number = Insert_Record(false, BL_Common.Common.Enum_Operation_Button.Save, out varTransactionNumber);
                                }
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Authorize:
                            {
                                Update_Record(true, BL_Common.Common.Enum_Operation_Button.Save);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedSuccessfully]["Description"].ToString();
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedFailed]["Description"].ToString());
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

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_Controlling = new WS_MetaCube.WS_Controlling();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes for parameter
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_Controlling.Ctrl_TChangeCostCenterHierarchy_Search(0, 0, 0, txtTransactionno.Text.Trim(),  objLogin_Information.NullDate,
                    "",  objLogin_Information.NullDate, 0, 0, 0, "", 0, out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchResult = objWS_Controlling.Ctrl_TChangeCostCenterHierarchy_Search(0,
                        Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                        Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue),
                        txtTransactionno.Text.Trim(),
                        Convert.ToDateTime(dtpTransactiondate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpTransactiondate.SelectedDate)),
                        txtReferenceEntryNumber.Text.Trim(),
                        Convert.ToDateTime(dtpReferenceEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpReferenceEntryDate.SelectedDate),
                        Convert.ToInt32(hdfCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCostCenterID.Value),
                        Convert.ToInt32(hdfParentCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentCostCenterID.Value),
                        Convert.ToInt32(hdfNewParentCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfNewParentCostCenterID.Value),
                        txtRemark.Text.Trim(), Convert.ToInt32(hdfControllingAreaID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfControllingAreaID.Value), out Sql_MyDataSet, out SQL_MyDataAdapter);
                }

                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["CTRL_TChangeCostCenterHierarchy_DataSet"] = Sql_MyDataSet;
                    Session["CTRL_TChangeCostCenterHierarchy_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"]);
                    Set_Operation_Button();

                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Controlling, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,true, Sql_MyDataSet.Tables[pconstDataSet_Table_ctrl_TChangeCostCenterHierarchy].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString());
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSearch);
            }
            finally
            {
                objWS_Controlling = null;
                objLogin_Information = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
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
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["CTRL_TChangeCostCenterHierarchy_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);
                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_ctrl_TChangeCostCenterHierarchy].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["CTRL_TChangeCostCenterHierarchy_DataSet"] = Sql_MyDataSet;
                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_ctrl_TChangeCostCenterHierarchy].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        }
                        Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"]);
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

        protected void btnSaveAndAuthorize_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {

                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    int varError_Number = 0;
                    string varTransactionNumber = "";

                    switch (Convert.ToByte(cmbStatus.SelectedValue))
                    {
                        case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                            if ((bool)ViewState["ScreenInEditMode"] == true)
                            {
                                varError_Number = Update_Record(true, BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Sucessful]["Description"].ToString();
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Fail]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionno);
                                }
                            }
                            else
                            {
                                varError_Number = Insert_Record(true, BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize, out varTransactionNumber);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + varTransactionNumber;
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Fail]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionno);
                                }
                            }
                            break;
                    }
                }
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

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;

            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Controlling) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.CTRL_TChangeCostCenterHierarchy) + ",'" + ViewState["CostCenterHierarchyID"].ToString() + "','" + ViewState["ReferenceID"].ToString() + "',0,true,0)", true);
        }

        #region Nevigation Button

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);

                Set_Control_Value_From_DataSet((Session["CTRL_TChangeCostCenterHierarchy_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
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
                Set_Control_Value_From_DataSet((Session["CTRL_TChangeCostCenterHierarchy_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
                Set_Operation_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnNext);
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            DataSet Sql_MyDataSet = new DataSet();

            try
            {
                Sql_MyDataSet = (DataSet)Session["CTRL_TChangeCostCenterHierarchy_DataSet"];


                varMoveToRecordCounter = Convert.ToInt16(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Controlling, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,false, txtRecord.Text)) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_ctrl_TChangeCostCenterHierarchy].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt16(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Controlling, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,false, txtRecord.Text)) - 1;
                    Set_Control_Value_From_DataSet((Session["CTRL_TChangeCostCenterHierarchy_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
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

        protected void imgbtnTransactionno_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtTransactionno_textChanged(sender, e);
        }

        protected void txtTransactionno_textChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToBoolean(ViewState["ImageButtonClicked"]) == true)
            {
                DataRow My_DataRow;

                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Controlling, (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_TChangeCostCenterHierarchy, txtTransactionno.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtTransactionno.ID, out My_DataRow, objLogin_Information.LoginCompanyID, 0, 0, 0, txtTransactionno.Text.Trim(), BL_Common.Common.Enum_SituationID.One);
                //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Controlling, (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_TChangeCostCenterHierarchy, txtTransactionno.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtTransactionno.ID, out My_DataRow);
                if (My_DataRow["ID"].ToString() != "")
                {
                    hdfCostCenterHierarchyID.Value = My_DataRow["ID"].ToString();
                    txtTransactionno.Text = My_DataRow["TransactionNumber"].ToString();
                    ViewState["Search_From_TextChange"] = true;
                    btnSearch_Click(sender, e);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionno);
                }
                ViewState["ImageButtonClicked"] = false;
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionno);
            }
        }

        //protected void imgbtnOrganizationunit_Click(object sender, EventArgs e)
        //{
        //    ViewState["ImageButtonClicked"] = true;
        //    txtOrganizationUnitCode_TextChanged(sender, e);
        //}

        protected void cmbNumberingSystem_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
            Set_Numbering_System_ViewState();
            Set_Focus_To_Next_Control(cmbNumberingSystem);
        }

        protected void chkIsPrimary_CheckedChanged(object sender, EventArgs e)
        {
            ChkIsPrimary_CheckedChanged();
            Set_Focus_To_Next_Control(chkIsPrimary);
        }

        protected void ChkIsPrimary_CheckedChanged()
        {
            if (chkIsPrimary.Checked == true)
            {
                txtNewParentCostCenterCode.Text = "";
                txtNewParentCostCenterCode.Enabled = false;
                rqfvNewParentCostCenter.Enabled = false;
                hdfNewParentCostCenterID.Value = "";
                txtNewParentCostCenterDescription.Text = "";
                imgbtnNewParentCostCenterCode.Enabled = false;
                lblNewParentCostCenter.Font.Bold = false;
            }
            else
            {
                txtNewParentCostCenterCode.Enabled = true;
                rqfvNewParentCostCenter.Enabled = true;
                imgbtnNewParentCostCenterCode.Enabled = true;
                lblNewParentCostCenter.Font.Bold = true;
            }
        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        #region Search_For_NumberingSystem
        protected void Search_For_NumberingSystem()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.CTRL_TChangeCostCenterHierarchy, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, 0, 0, 0, true, true);
            if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                Set_Numbering_System_ViewState();
            }
            else
            {
                cmbNumberingSystem.Items.Clear();
                txtNumberingTypeDescription.Text = "";
                ViewState["AutomaticNumberingSystem"] = false;
            }
        }
        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button btn)
        {
            DateTime varEffectiveFrom;
            DateTime varEffectiveTo;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                //$$ Check Privileges
                if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], (btn == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize ? true : false), false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["ctrl_TChangeCostCenterHierarchy_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //$$ Check Privileges
                
                //DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.CTRL_TChangeCostCenterHierarchy)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.CTRL_TChangeCostCenterHierarchy)] as DataSet);
                //if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Controlling), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.CTRL_TChangeCostCenterHierarchy), Convert.ToInt32(ViewState["CostCenterID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}
                //Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.CTRL_TChangeCostCenterHierarchy)] = SQL_MyDataSet_MultiLanguage_Information;

                varEffectiveFrom = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ?  objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
                varEffectiveTo = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ?  objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));// == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)

                if (BL_Common.Form_Common_Method.TransactionDate_Validation(Session, ajxmngr, lblTransactiondate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(dtpTransactiondate.SelectedDate),  objLogin_Information.NullDate, Convert.ToInt32(cmbNumberingSystem.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpTransactiondate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblReferenceEntryDate, lblTransactiondate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(dtpReferenceEntryDate.SelectedDate), objLogin_Information.NullDate, Convert.ToDateTime(dtpTransactiondate.SelectedDate == null ? objLogin_Information.NullDate : dtpTransactiondate.SelectedDate)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReferenceEntryDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //Date Validations
                if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)) || (btn == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize)))
                {

                    objWS_Controlling = new WS_MetaCube.WS_Controlling();

                    byte varReturnValue;
                    varReturnValue = objWS_Controlling.Ctrl_TChangeCostCenterHierarchy_SavingValidations(Convert.ToInt32(hdfParentCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentCostCenterID.Value), Convert.ToInt32(hdfNewParentCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfNewParentCostCenterID.Value), Convert.ToInt32(hdfCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCostCenterID.Value), Convert.ToDateTime(dtpTransactiondate.SelectedDate), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

                    //$$ Organization Unit Deactivate validation ***
                    switch (varReturnValue)
                    {
                        //case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve:
                        //    {
                        //        ajxmngr.Alert((Session["ctrl_TChangeCostCenterHierarchy_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                        //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //    }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen:
                            {
                                ajxmngr.Alert((Session["ctrl_TChangeCostCenterHierarchy_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCostCenterCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen:
                            {
                                ajxmngr.Alert((Session["ctrl_TChangeCostCenterHierarchy_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpTransactiondate);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen:
                            {
                                ajxmngr.Alert((Session["ctrl_TChangeCostCenterHierarchy_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNewParentCostCenterCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                    }
                    //$$ Organization Unit Deactivate validation ***


                    varReturnValue = 0;
                    if (Convert.ToInt32(hdfNewParentCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfNewParentCostCenterID.Value) != 0)
                    {
                        varReturnValue = objWS_Controlling.Check_CTRL_MCostCenter_Parent_Available(Convert.ToInt32(hdfCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCostCenterID.Value), Convert.ToInt32(hdfNewParentCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfNewParentCostCenterID.Value));

                        switch (varReturnValue)
                        {
                            case (byte)BL_Common.Common.Enum_SituationID.Two:
                                {
                                    // system exceeds maximum level limit...
                                    ajxmngr.Alert((Session["ctrl_TChangeCostCenterHierarchy_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCostCenterCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                        }
                    }

                    varReturnValue = 0;

                    //varReturnValue = objWS_Controlling.Check_CTRL_tcostcenter_hierarchychange(Convert.ToInt32(hdfParentCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentCostCenterID.Value), Convert.ToInt32(hdfNewParentCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfNewParentCostCenterID.Value), Convert.ToInt32(hdfCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCostCenterID.Value), Convert.ToDateTime(dtpTransactiondate.SelectedDate), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

                    //switch (varReturnValue)
                    //{
                    //    case (byte)BL_Common.Common.Enum_SituationID.One:
                    //        {
                    //            // when provided Parent cost center is no more parent of cost center..
                    //            ajxmngr.Alert((Session["ctrl_TChangeCostCenterHierarchy_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                    //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCostCenterCode);
                    //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //        }
                    //    case (byte)BL_Common.Common.Enum_SituationID.Two:
                    //        {
                    //            // transaction date must be greater than any invoice transaction date and any other hierarchy change trnsctn date....
                    //            ajxmngr.Alert((Session["ctrl_TChangeCostCenterHierarchy_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                    //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCostCenterCode);
                    //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //        }
                    //}

                    if (Convert.ToInt32(hdfNewParentCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfNewParentCostCenterID.Value) != 0)
                    {
                        if (Convert.ToInt32(hdfNewParentCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfNewParentCostCenterID.Value) == Convert.ToInt32(hdfParentCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentCostCenterID.Value) && grdCompanyInformation.Items.Count < 1)
                        {
                            ajxmngr.Alert((Session["ctrl_TChangeCostCenterHierarchy_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNewParentCostCenterCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                    //else
                    //{
                    //    if (chkIsPrimary.Checked == true)
                    //    {
                    //        ajxmngr.Alert((Session["ctrl_TChangeCostCenterHierarchy_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                    //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkIsPrimary);
                    //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //    }
                    //}

                    if (grdCompanyInformation.Items.Count > 0)
                    {
                        if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdCompanyInformation, (Session["CTRL_TChangeCostCenterHierarchyDetail_DataSet"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdCompanyInformation_ColIndex_Delete, true, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdCompanyInformation_ColIndex_FromCompanyID) == false)
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCompanyInformation);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                        for (int i = 0; i < (Session["CTRL_TChangeCostCenterHierarchyDetail_DataSet"] as DataSet).Tables[0].Rows.Count; i++)
                        {
                            if (Convert.ToInt32((Session["CTRL_TChangeCostCenterHierarchyDetail_DataSet"] as DataSet).Tables[0].Rows[i]["FromCompanyID"]) == Convert.ToInt32((Session["CTRL_TChangeCostCenterHierarchyDetail_DataSet"] as DataSet).Tables[0].Rows[i]["ToCompanyID"]))
                            {
                                ajxmngr.Alert((Session["ctrl_TChangeCostCenterHierarchy_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString());
                                if (objLogin_Information.MultiLanguageSupported == true)
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCompanyInformation, i, pconst_grdCompanyInformation_FromCompanyCode, true);
                                }
                                else
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCompanyInformation, i, pconst_grdCompanyInformation_FromCompany, true);
                                }
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                            }
                        }
                    }
                }
                //}
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());

                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                objWS_Controlling = null;
            }

            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region btnrdwinClose_Click

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


            switch (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForNumberingSystem:
                    {
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbNumberingSystem.ID, false);

                        //if (Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value) != 0)
                        //{
                            Search_For_NumberingSystem();
                        //}
                        //else
                        //{
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionno);
                        //}
                        if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.CTRL_TChangeCostCenterHierarchy), (Session["CTRL_TChangeCostCenterHierarchy_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        {
                            Set_Operation_Button();
                        }


                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_TChangeCostCenterHierarchy);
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_TChangeCostCenterHierarchy:
                                    {
                                        if (varSearchComponent[2].ToString() == txtTransactionno.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCostCenterHierarchyID);
                                            varControlArrayList.Add(txtTransactionno);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);
                                            if (hdfCostCenterHierarchyID.Value != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionno);
                                            }
                                        }

                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCostCenterCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCostCenterID);
                                            varControlArrayList.Add(txtCostCenterCode);
                                            varControlArrayList.Add(txtCostCenterDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfCostCenterID.Value != "")
                                            {
                                                DataRow My_DataRow;
                                                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Five, false, (short)BL_Common.Common.Enum_SoftwareComponent.Controlling, (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter, txtCostCenterCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCostCenterCode.ID, out My_DataRow, txtCostCenterCode.Text.Trim(), Convert.ToInt32(hdfCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCostCenterID.Value), 0, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfControllingAreaID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfControllingAreaID.Value), BL_Common.Common.Enum_SituationID.Five);
                                                hdfParentCostCenterID.Value = My_DataRow["ParentCostCenterID"].ToString();
                                                txtParentCostCenterCode.Text = My_DataRow["ParentCostCenterCode"].ToString();
                                                txtParentCostCenterDescription.Text = My_DataRow["ParentCostCenter"].ToString();
                                            }
                                            else
                                            {
                                                hdfParentCostCenterID.Value = "";
                                                txtParentCostCenterCode.Text = "";
                                                txtParentCostCenterDescription.Text = "";
                                            }

                                            Set_Focus_To_Next_Control(txtCostCenterCode);
                                        }

                                        if (varSearchComponent[2].ToString() == txtNewParentCostCenterCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfNewParentCostCenterID);
                                            varControlArrayList.Add(txtNewParentCostCenterCode);
                                            varControlArrayList.Add(txtNewParentCostCenterDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            Set_Focus_To_Next_Control(txtNewParentCostCenterCode);
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany:
                                    {

                                        if (varSearchComponent_Grid[2] == grdCompanyInformation.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdCompany_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdCompanyInformation_FromCompanyCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCompanyInformation_FromCompanyID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCompanyInformation_FromCompanyCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCompanyInformation_FromCompany].Controls[0] as TextBox);
                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                hdfSearchComponent.Value = "";
                                                if (((e1.Item as GridEditableItem)[pconst_grdCompanyInformation_FromCompanyID].Controls[0] as RadNumericTextBox).Text != "")
                                                {
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCompanyInformation_ToCompanyCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCompanyInformation_ToCompany].Controls[0] as TextBox));
                                                    }
                                                }
                                                else
                                                {
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCompanyInformation_FromCompanyCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCompanyInformation_FromCompany].Controls[0] as TextBox));
                                                    }
                                                }
                                            }
                                            else if (varSearchComponent[2].ToString() == pconst_grdCompanyInformation_ToCompanyCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCompanyInformation_ToCompanyID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCompanyInformation_ToCompanyCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCompanyInformation_ToCompany].Controls[0] as TextBox);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                hdfSearchComponent.Value = "";
                                                if (((e1.Item as GridEditableItem)[pconst_grdCompanyInformation_ToCompanyID].Controls[0] as RadNumericTextBox).Text == "")
                                                {
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCompanyInformation_ToCompanyCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCompanyInformation_ToCompany].Controls[0] as TextBox));
                                                    }
                                                }

                                            }
                                            Session["grdCompany_Row"] = null;
                                        }
                                    }
                                    break;
                                //case (short)BL_Common.Common.Enum_SoftwareSubComponent.LO_MOrganizationUnit:
                                //    {
                                //        if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                //        {
                                //            varControlArrayList.Add(hdfOrganizationunitID);
                                //            varControlArrayList.Add(txtOrganizationUnitCode);
                                //            varControlArrayList.Add(txtOrganizationunitdescription);
                                //            varControlArrayList.Add(hdfOUCalendarStartingDate);
                                //            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                //            if (hdfOrganizationunitID.Value != "")
                                //            {
                                //                ViewState["OrganizationUnitID"] = hdfOrganizationunitID.Value;
                                //                ViewState["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;
                                //                ViewState["OrganizationUnit"] = txtOrganizationunitdescription.Text;
                                //                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.CTRL_TChangeCostCenterHierarchy, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
                                //                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                //                {
                                //                    txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                //                }
                                //                else
                                //                {
                                //                    txtNumberingTypeDescription.Text = "";
                                //                }
                                //                Set_Numbering_System_ViewState();
                                //            }
                                //            else
                                //            {
                                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                //                cmbNumberingSystem.Items.Clear();
                                //                cmbNumberingSystem.SelectedValue = "";
                                //                txtNumberingTypeDescription.Text = "";
                                //            }
                                //            Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                                //        }
                                //    }
                                //    break;
                            }
                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                            hdfSoftwareSubComponentID.Value = "";
                            hdfSearchComponent.Value = "";
                        }
                    }
                    break;
            }
        }

        #endregion


        protected void imgbtnCostCenterCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCostCenterCode_TextChanged(sender, e);
        }

        protected void txtCostCenterCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Controlling, (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter, txtCostCenterCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCostCenterCode.ID, out My_DataRow, txtCostCenterCode.Text.Trim(), Convert.ToInt32(hdfCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCostCenterID.Value), 0, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfControllingAreaID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfControllingAreaID.Value), BL_Common.Common.Enum_SituationID.None);
            hdfCostCenterID.Value = My_DataRow["ID"].ToString();
            txtCostCenterCode.Text = My_DataRow["Code"].ToString();
            txtCostCenterDescription.Text = My_DataRow["Description"].ToString();

            if (hdfCostCenterID.Value != "")
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Five, false, (short)BL_Common.Common.Enum_SoftwareComponent.Controlling, (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter, txtCostCenterCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCostCenterCode.ID, out My_DataRow, txtCostCenterCode.Text.Trim(), Convert.ToInt32(hdfCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCostCenterID.Value), 0, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfControllingAreaID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfControllingAreaID.Value), BL_Common.Common.Enum_SituationID.Five);
                hdfParentCostCenterID.Value = My_DataRow["ParentCostCenterID"].ToString();
                txtParentCostCenterCode.Text = My_DataRow["ParentCostCenterCode"].ToString();
                txtParentCostCenterDescription.Text = My_DataRow["ParentCostCenter"].ToString();
            }
            else
            {
                hdfParentCostCenterID.Value = "";
                txtParentCostCenterCode.Text = "";
                txtParentCostCenterDescription.Text = "";
            }
            ViewState["ImageButtonClicked"] = false;

            Set_Focus_To_Next_Control(txtCostCenterCode);
        }

        protected void txtParentCostCenterCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Controlling, (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter, txtParentCostCenterCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtParentCostCenterCode.ID, out My_DataRow, txtParentCostCenterCode.Text.Trim(), Convert.ToInt32(hdfCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCostCenterID.Value), 0, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfControllingAreaID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfControllingAreaID.Value), BL_Common.Common.Enum_SituationID.Two);
            hdfParentCostCenterID.Value = My_DataRow["ID"].ToString();
            txtParentCostCenterCode.Text = My_DataRow["Code"].ToString();
            txtParentCostCenterDescription.Text = My_DataRow["Description"].ToString();

            ViewState["ImageButtonClicked"] = false;
        }

        protected void imgbtnNewParentCostCenterCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtNewParentCostCenterCode_TextChanged(sender, e);
        }

        protected void txtNewParentCostCenterCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Controlling, (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter, txtNewParentCostCenterCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtNewParentCostCenterCode.ID, out My_DataRow, txtNewParentCostCenterCode.Text.Trim(), Convert.ToInt32(hdfCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCostCenterID.Value), 0, objLogin_Information.LoginCompanyID, 0, BL_Common.Common.Enum_SituationID.Two);
            hdfNewParentCostCenterID.Value = My_DataRow["ID"].ToString();
            txtNewParentCostCenterCode.Text = My_DataRow["Code"].ToString();
            txtNewParentCostCenterDescription.Text = My_DataRow["Description"].ToString();

            Set_Focus_To_Next_Control(txtNewParentCostCenterCode);

            ViewState["ImageButtonClicked"] = false;
        }

        //protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        //{
        //    DataRow My_DataRow;
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Logistic, (short)BL_Common.Common.Enum_SoftwareSubComponent.LO_MOrganizationUnit, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, txtOrganizationUnitCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);

        //    hdfOrganizationunitID.Value = My_DataRow["ID"].ToString();
        //    txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
        //    txtOrganizationunitdescription.Text = My_DataRow["Description"].ToString();
        //    hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();
        //    ViewState["ImageButtonClicked"] = false;

        //    if (My_DataRow["ID"].ToString() != "")
        //    {
        //        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.CTRL_TChangeCostCenterHierarchy, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
        //        if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
        //        {
        //            txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
        //        }
        //        else
        //        {
        //            txtNumberingTypeDescription.Text = "";
        //        }
        //        Set_Numbering_System_ViewState();
        //    }
        //    else
        //    {
        //        cmbNumberingSystem.Items.Clear();
        //        cmbNumberingSystem.SelectedValue = "";
        //        txtNumberingTypeDescription.Text = "";
        //    }
        //    Set_Focus_To_Next_Control(txtOrganizationUnitCode);

        //}


        //Grid New Code

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information
            (
                int varReferenceID,
                int varCostCenterHierarchyID,
                bool varFromClearScreen
            )
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdCompanyInformation);
                if (varCostCenterHierarchyID == 0 && varFromClearScreen == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdCompanyInformation);
                    Session["CTRL_TChangeCostCenterHierarchyDetail_DataSet"] = SQL_MyDataSet_Detail_Information.Copy();
                    Session["CTRL_TChangeCostCenterHierarchyDetail_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varCostCenterHierarchyID == 0 && varFromClearScreen == false)
                {
                    (Session["CTRL_TChangeCostCenterHierarchyDetail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                    Session["CTRL_TChangeCostCenterHierarchyDetail_DataSet_Original"] = (Session["CTRL_TChangeCostCenterHierarchyDetail_DataSet"] as DataSet).Copy();
                }
                else
                {
                    objWS_Controlling = new WS_MetaCube.WS_Controlling();

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_Controlling.Ctrl_TChangeCostCenterHierarchy_Search_Detail_Information(0, varCostCenterHierarchyID, varReferenceID, 0);

                    Session["CTRL_TChangeCostCenterHierarchyDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
                    Session["CTRL_TChangeCostCenterHierarchyDetail_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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
                objLogin_Information = null;
            }
            return returnVal;
        }

        #endregion

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet
           (
               int varReferenceID,
               int varContraID,
               bool varFromClearScreen
           )
        {
            try
            {
                if (Search_Detail_Information(varReferenceID, varContraID, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdCompanyInformation.DataSource = (DataSet)Session["CTRL_TChangeCostCenterHierarchyDetail_DataSet"];
                    grdCompanyInformation.VirtualItemCount = (Session["CTRL_TChangeCostCenterHierarchyDetail_DataSet"] as DataSet).Tables[0].Rows.Count;
                    grdCompanyInformation.DataBind();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }

        #endregion

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                ViewState["SearchComponentButtonClicked"] = true;
                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdCompany_Row"];

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany))
                {
                    if (varGridSearchComponent[3].ToString() == HttpUtility.UrlEncode(pconst_grdCompanyInformation_FromCompanyCode.ToString()))
                    {
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            txtFromCompanyCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdCompanyInformation_FromCompanyCode].Controls[0] as TextBox), e);
                        }
                        else
                        {
                            txtFromCompanyCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdCompanyInformation_FromCompany].Controls[0] as TextBox), e);
                        }
                    }
                    else if (varGridSearchComponent[3].ToString() == HttpUtility.UrlEncode(pconst_grdCompanyInformation_ToCompanyCode.ToString()))
                    {
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            txtToCompanyCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdCompanyInformation_ToCompanyCode].Controls[0] as TextBox), e);
                        }
                        else
                        {
                            txtToCompanyCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdCompanyInformation_ToCompany].Controls[0] as TextBox), e);
                        }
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
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["CTRL_TChangeCostCenterHierarchyDetail_DataSet"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_ctrl_TChangeCostCenterHierarchyDetail].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_ctrl_TChangeCostCenterHierarchyDetail].Rows[e.Item.ItemIndex];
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
                                DataSet_Row[pconst_grdCompanyInformation_Delete] = false;
                                DataSet_Row[pconst_grdCompanyInformation_CostCenterHierarchyDetailID] = 0;

                                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_ctrl_TChangeCostCenterHierarchyDetail].Rows.Add(DataSet_Row);

                                Session["CTRL_TChangeCostCenterHierarchyDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
                                grdCompanyInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_ctrl_TChangeCostCenterHierarchyDetail].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdCompanyInformation_Edit] = true;
                                Session["CTRL_TChangeCostCenterHierarchyDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdCompanyInformation.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["CTRL_TChangeCostCenterHierarchyDetail_DataSet"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdCompanyInformation_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdCompanyInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdCompanyInformation_Delete].ToString()));
                    Session["CTRL_TChangeCostCenterHierarchyDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
                }


            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdCompanyInformation_FromCompanyID)
                {
                    ajxmngr.Alert((Session["CTRL_TChangeCostCenterHierarchy_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCompanyInformation, varItemIndex, pconst_grdCompanyInformation_FromCompanyCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCompanyInformation, varItemIndex, pconst_grdCompanyInformation_FromCompany, false);
                    }

                }
                if (varColumnUniqueName == pconst_grdCompanyInformation_ToCompanyID)
                {
                    ajxmngr.Alert((Session["CTRL_TChangeCostCenterHierarchy_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCompanyInformation, varItemIndex, pconst_grdCompanyInformation_ToCompanyCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCompanyInformation, varItemIndex, pconst_grdCompanyInformation_ToCompany, false);
                    }
                }

            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
        }

        protected void grdCompanyInformation_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdCompanyInformation.DataSource = (DataSet)Session["CTRL_TChangeCostCenterHierarchyDetail_DataSet"];
            }
        }

        protected void grdCompanyInformation_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdCompanyInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdCompanyInformation, (Session["CTRL_TChangeCostCenterHierarchyDetail_DataSet"] as DataSet).Tables[pconstDataSet_Table_ctrl_TChangeCostCenterHierarchyDetail], pconst_grdCompanyInformation_Edit, pconst_grdCompanyInformation_Delete, i);

                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Controlling, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces,Session, false, null, grdCompanyInformation, pconst_grdCompanyInformation_CreationDate, pconst_grdCompanyInformation_ModificationDate);
        }

        protected void grdCompanyInformation_ItemCommand(object source, GridCommandEventArgs e)
        {

            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e);
                ViewState["Set_Edit_Delete_Column"] = true;
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                Session["CTRL_TChangeCostCenterHierarchyDetail_DataSet"] = null;
                Session["CTRL_TChangeCostCenterHierarchyDetail_DataSet"] = (Session["CTRL_TChangeCostCenterHierarchyDetail_DataSet_Original"] as DataSet).Copy();
                ViewState["TContra_Detail_SerialNo"] = 0;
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

                    //if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdCompanyInformation, true) == false)
                    //{
                    //    e.Canceled = true;
                    //}

                }
            }
        }

        protected void grdCompanyInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdCompany_Row"] = e;
                GridEditableItem item = (GridEditableItem)e.Item;

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdCompanyInformation_FromCompanyCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdCompanyInformation_FromCompanyCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtFromCompanyCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, ((e.Item as GridEditableItem)[pconst_grdCompanyInformation_FromCompanyCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCompanyInformation_FromCompanyCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCompanyInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdCompanyInformation_ToCompanyCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdCompanyInformation_ToCompanyCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtToCompanyCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, ((e.Item as GridEditableItem)[pconst_grdCompanyInformation_ToCompanyCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCompanyInformation_ToCompanyCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCompanyInformation.ID);
                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdCompanyInformation_FromCompany].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdCompanyInformation_FromCompany].Controls[0] as TextBox).TextChanged += new EventHandler(txtFromCompanyCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, ((e.Item as GridEditableItem)[pconst_grdCompanyInformation_FromCompany].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCompanyInformation_FromCompanyCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCompanyInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdCompanyInformation_ToCompany].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdCompanyInformation_ToCompany].Controls[0] as TextBox).TextChanged += new EventHandler(txtToCompanyCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, ((e.Item as GridEditableItem)[pconst_grdCompanyInformation_ToCompany].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCompanyInformation_ToCompanyCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCompanyInformation.ID);
                }

            }
        }

        protected void grdCompanyInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdCompanyInformation, e, BL_Common.Common.Enum_SoftwareComponent.Account);
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdCompanyInformation, e);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                //(item[pconst_grdCompanyInformation_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdCompanyInformation_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdCompanyInformation_ModificationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdCompanyInformation_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdCompanyInformation_FromCompanyCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdCompanyInformation_FromCompany].Controls[0] as TextBox));
                }
                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Controlling, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces,Session, false, item, grdCompanyInformation, pconst_grdCompanyInformation_CreationDate, pconst_grdCompanyInformation_ModificationDate);
            }

            //if (e.Item is GridCommandItem)
            //{
            //    BL_Common.MultiLanguage.Get_OtherLanguage_DetailText(Session, (Session["CTRL_TChangeCostCenterHierarchy_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], (e.Item as GridCommandItem), (byte)BL_Common.Common.Auto_Commom_ControlState.Zero);
            //    //hdfFixedColumnText1.Value = pconst_grdCompanyInformation_GeneralLedgerAccountCode + "," + pconst_grdCompanyInformation_GeneralLedgerAccount + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            //}
        }



        protected void txtFromCompanyCode_TextChanged(object sender, EventArgs e)
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null;
            // Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_MCompany, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdCompanyInformation_FromCompanyCode.ToString()), out My_DataRow, 0, objLogin_Information.LoginWarehouseID, (sender as TextBox).Text.Trim(), true, true, 0, 0, BL_Common.Common.Enum_SituationID.None);
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Six, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdCompanyInformation_FromCompanyCode.ToString().ToString()), out My_DataRow, (sender as TextBox).Text.ToString(), false, true, 0, 0, Convert.ToByte(objLogin_Information.LocalCurrencyID), Convert.ToInt32(hdfControllingAreaID.Value), BL_Common.Common.Enum_SituationID.Six);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, (sender as TextBox).Text.ToString(), true, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdCompanyInformation_FromCompanyCode.ToString().ToString()), out My_DataRow);
            
            (varGridEditableItem[pconst_grdCompanyInformation_FromCompanyID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdCompanyInformation_FromCompanyCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdCompanyInformation_FromCompany].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["SearchComponentButtonClicked"] = false;
           // hdfSearchComponent.Value = "";
            if (((varGridEditableItem)[pconst_grdCompanyInformation_FromCompanyID].Controls[0] as RadNumericTextBox).Text != "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((varGridEditableItem)[pconst_grdCompanyInformation_ToCompanyCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((varGridEditableItem)[pconst_grdCompanyInformation_ToCompany].Controls[0] as TextBox));
                }
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((varGridEditableItem)[pconst_grdCompanyInformation_FromCompanyCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((varGridEditableItem)[pconst_grdCompanyInformation_FromCompany].Controls[0] as TextBox));
                }
            }

        }

        protected void txtToCompanyCode_TextChanged(object sender, EventArgs e)
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null;
            // Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_MCompany, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdCompanyInformation_ToCompanyCode.ToString()), out My_DataRow, 0, objLogin_Information.LoginWarehouseID, (sender as TextBox).Text.Trim(), true, true, 0, 0, BL_Common.Common.Enum_SituationID.None);
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Six, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdCompanyInformation_ToCompanyCode.ToString().ToString()), out My_DataRow, (sender as TextBox).Text.ToString(), false, true, 0, 0, Convert.ToByte(objLogin_Information.LocalCurrencyID), Convert.ToInt32(hdfControllingAreaID.Value), BL_Common.Common.Enum_SituationID.Six);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, (sender as TextBox).Text.ToString(), true, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdCompanyInformation_ToCompanyCode.ToString().ToString()), out My_DataRow);
          
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdCompanyInformation_ToCompanyCode.ToString().ToString()), out My_DataRow);
            (varGridEditableItem[pconst_grdCompanyInformation_ToCompanyID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdCompanyInformation_ToCompanyCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdCompanyInformation_ToCompany].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["SearchComponentButtonClicked"] = false;
          //  hdfSearchComponent.Value = "";
            if (((varGridEditableItem)[pconst_grdCompanyInformation_FromCompanyID].Controls[0] as RadNumericTextBox).Text != "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((varGridEditableItem)[pconst_grdCompanyInformation_ToCompanyCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((varGridEditableItem)[pconst_grdCompanyInformation_ToCompany].Controls[0] as TextBox));
                }
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((varGridEditableItem)[pconst_grdCompanyInformation_FromCompanyCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((varGridEditableItem)[pconst_grdCompanyInformation_FromCompany].Controls[0] as TextBox));
                }
            }

        }

        //protected void calTransactiondate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceTransactiondate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Controlling, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calTransactiondate.SelectedDate.ToShortDateString()));
        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
        //}

        //protected void calReferenceEntryDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceReferenceEntryDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Controlling, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calReferenceEntryDate.SelectedDate.ToShortDateString()));
        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCostCenterCode);
        //}

        protected void ValidateSelectedDate_TextChanged(object sender, EventArgs e)
        {
            try
            {
                System.DateTime varSelectedDate;
                if (System.DateTime.TryParse(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Controlling, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (sender as TextBox).Text), out varSelectedDate) == false)
                {
                    (sender as TextBox).Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                }
                else
                {
                    (sender as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Controlling, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(varSelectedDate).ToShortDateString());
                    Set_Focus_To_Next_Control(sender as TextBox);
                }
            }
            catch
            {
                (sender as TextBox).Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                throw;
            }
        }

    }
}












