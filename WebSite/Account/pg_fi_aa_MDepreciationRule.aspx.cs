using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using Telerik.Web.UI;
using Telerik.Web.UI.Grid;
using System.Collections;


namespace DentaSoft.Account
{
    public partial class pg_fi_aa_MDepreciationRule : System.Web.UI.Page
    {

        #region Varibles_Declaration

        const byte pconstDataSet_Table_FI_aa_MDepreciationRulesSetup = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_Account objWS_Account;

        int pvarDataSet_RowCounter;
        const string pconst_grdAssetClassDetail_Select = "Select";
        const string pconst_grdAssetClassDetail_DepreciationRulesID = "DepreciationRulesID";
        const string pconst_grdAssetClassDetail_AssetClassDefinationID = "AssetClassDefinationID";
        const string pconst_grdAssetClassDetail_AssetClassDefinationCode = "AssetClassDefinationCode@";
        const string pconst_grdAssetClassDetail_AssetClassDefination = "AssetClassDefination";
        const string pconst_grdAssetClassDetail_AssetClassDefination1 = "AssetClassDefination1";
        const string pconst_grdAssetClassDetail_Createdby = "Createdby";
        const string pconst_grdAssetClassDetail_CreationDate = "CreationDate";

        const int pconst_grdAssetClassDetail_ColIndex_Select = 0;
        const int pconst_grdAssetClassDetail_ColIndex_DepreciationRulesID = 1;
        const int pconst_grdAssetClassDetail_ColIndex_AssetClassDefinationID = 2;
        const int pconst_grdAssetClassDetail_ColIndex_AssetClassDefinationCode = 3;
        const int pconst_grdAssetClassDetail_ColIndex_AssetClassDefination = 4;
        const int pconst_grdAssetClassDetail_ColIndex_AssetClassDefination1 = 5;
        const int pconst_grdAssetClassDetail_ColIndex_Createdby = 6;
        const int pconst_grdAssetClassDetail_ColIndex_CreationDate = 7;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvCode.ErrorMessage = (Session["FI_aa_MDepreciationRulesSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvDescription.ErrorMessage = (Session["FI_aa_MDepreciationRulesSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvDepreciationRate.ErrorMessage = (Session["FI_aa_MDepreciationRulesSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvBasis.ErrorMessage = (Session["FI_aa_MDepreciationRulesSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                rqfvDepreciationMethod.ErrorMessage = (Session["FI_aa_MDepreciationRulesSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //  ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["FI_aa_MDepreciationRulesSetup_DataSet"] == null ? null : (Session["FI_aa_MDepreciationRulesSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_FI_aa_MDepreciationRulesSetup]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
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
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["FI_aa_MDepreciationRulesSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["FI_aa_MDepreciationRulesSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information  //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varDepreciationRulesID)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                objWS_Account = new WS_DentaSoft.WS_Account();

                //*** Screen wise changes for parameter
                SQL_MyDataSet_Detail_Information = objWS_Account.FI_AA_MDepreciationRulesSetUp_Search_Detail_Information(varDepreciationRulesID);
                Session["FI_aa_mdepreciationrulessetupdetail"] = SQL_MyDataSet_Detail_Information;
                Session["FI_aa_mdepreciationrulessetupdetail_Old"] = (Session["FI_aa_mdepreciationrulessetupdetail"] as DataSet).Copy(); ;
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

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(int varDepreciationRulesID)
        {
            try
            {
                if (Search_Detail_Information(varDepreciationRulesID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdAssetClassDetail.DataSource = (DataSet)Session["FI_aa_mdepreciationrulessetupdetail"];
                    grdAssetClassDetail.VirtualItemCount = (Session["FI_aa_mdepreciationrulessetupdetail"] as DataSet).Tables[0].Rows.Count;
                    grdAssetClassDetail.DataBind();
                    ViewState["AssetClassDetail_Edit_Row"] = true;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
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
                objWS_Account = new WS_DentaSoft.WS_Account();
                Sql_MyDataSet = (DataSet)Session["FI_aa_MDepreciationRulesSetup_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                ViewState["DepreciationRulesID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_aa_MDepreciationRulesSetup].Rows[pvarDataSet_RowCounter]["DepreciationRulesID"].ToString(); //Grid New Code
                txtCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_aa_MDepreciationRulesSetup].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                txtDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_aa_MDepreciationRulesSetup].Rows[pvarDataSet_RowCounter]["Description"].ToString();
                txtDepreciationRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_FI_aa_MDepreciationRulesSetup].Rows[pvarDataSet_RowCounter]["DepreciationRate"].ToString());
                cmbDepreciationMethod.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_aa_MDepreciationRulesSetup].Rows[pvarDataSet_RowCounter]["DepreciationMethodID"].ToString();
                cmbBasis.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_aa_MDepreciationRulesSetup].Rows[pvarDataSet_RowCounter]["DepreciationBasisID"].ToString();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["DepreciationRulesID"]));

                if (objWS_Account.FI_AA_MDepreciationRule_Check_MDepreciationRule_Mapped(Convert.ToInt32((Session["FI_aa_MDepreciationRulesSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_FI_aa_MDepreciationRulesSetup].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["DepreciationRulesID"]), 0) == true)
                {
                    cmbDepreciationMethod.Enabled = false;
                    cmbBasis.Enabled = false;
                    txtDepreciationRate.ReadOnly = true;

                }
                else
                {
                    cmbDepreciationMethod.Enabled = true;
                    cmbBasis.Enabled = true;
                    txtDepreciationRate.ReadOnly = false;
                }

                //CheckChanged();
                ViewState["AssetSelected"] = false;
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationRuleSetUp)] = null;


                //*** Screen wise changes

                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_aa_MDepreciationRulesSetup].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_aa_MDepreciationRulesSetup].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_FI_aa_MDepreciationRulesSetup].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_FI_aa_MDepreciationRulesSetup].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());
                //lblCreationDate.Text = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_FI_aa_MDepreciationRulesSetup].Rows[pvarDataSet_RowCounter]["CreationDate"]).ToString("dd-MM-yyyy hh:mm:ss tt");
                //lblModificationDate.Text = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_FI_aa_MDepreciationRulesSetup].Rows[pvarDataSet_RowCounter]["ModificationDate"]).ToString("dd-MM-yyyy hh:mm:ss tt");

                txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_FI_aa_MDepreciationRulesSetup].Rows.Count.ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region CheckChanged

        protected void CheckChanged()
        {
            DataTable Sql_MYDatatable = new DataTable();
            objWS_Account = new WS_DentaSoft.WS_Account();
            Sql_MYDatatable = (Session["FI_aa_mdepreciationrulessetupdetail"] as DataSet).Tables[pconstDataSet_Table_FI_aa_MDepreciationRulesSetup];
            for (int i = 0; i < grdAssetClassDetail.Items.Count; i++)
            {
                if (Convert.ToInt32(Sql_MYDatatable.Rows[i][pconst_grdAssetClassDetail_DepreciationRulesID]) != 0)
                {
                    if (objWS_Account.FI_AA_MDepreciationRule_Check_MDepreciationRule_Mapped(Convert.ToInt32(Sql_MYDatatable.Rows[i][pconst_grdAssetClassDetail_DepreciationRulesID]), Convert.ToInt32(ViewState["AssetClassID"])) == true)
                    {
                        for (int j = 0; j < Sql_MYDatatable.Rows.Count; j++)
                        {
                            if ((grdAssetClassDetail.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked == false)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString());
                                (grdAssetClassDetail.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked = true;
                            }

                            //((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
                            //ViewState["AssetSelected"] = (sender as CheckBox).Checked;
                            //if (((bool)Sql_MYDatatable.Rows[i][pconst_grdAssetClassDetail_Select] == true))
                            //{
                            //    (grdAssetClassDetail.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Enabled = false;
                            //}


                        }
                    }
                }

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
                Sql_MyDataSet = (DataSet)Session["FI_aa_MDepreciationRulesSetup_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                if ((bool)ViewState["AutomaticNumberingSystem"] == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_FI_aa_MDepreciationRulesSetup].Rows[pvarDataSet_RowCounter]["Code"] = txtCode.Text.Trim();
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_FI_aa_MDepreciationRulesSetup].Rows[pvarDataSet_RowCounter]["Description"] = txtDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_FI_aa_MDepreciationRulesSetup].Rows[pvarDataSet_RowCounter]["DepreciationRate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDepreciationRate.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_FI_aa_MDepreciationRulesSetup].Rows[pvarDataSet_RowCounter]["DepreciationMethodID"] = Convert.ToInt32(cmbDepreciationMethod.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_FI_aa_MDepreciationRulesSetup].Rows[pvarDataSet_RowCounter]["DepreciationBasisID"] = Convert.ToInt32(cmbBasis.SelectedValue);


                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["FI_aa_MDepreciationRulesSetup_DataSet"] = Sql_MyDataSet;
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_FI_aa_MDepreciationRulesSetup].Rows[pvarDataSet_RowCounter].Delete();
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

        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            try
            {
                //*** Screen wise changes
                ViewState["DepreciationRulesID"] = 0;
                txtCode.Text = "";
                txtDescription.Text = "";
                cmbBasis.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbDepreciationMethod.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtDepreciationRate.Text = "";

                cmbDepreciationMethod.Enabled = true;
                cmbBasis.Enabled = true;
                txtDepreciationRate.ReadOnly = false;

                Session["FI_aa_MDepreciationRulesSetup_DataAdapter"] = null;
                Session["FI_aa_MDepreciationRulesSetup_DataSet"] = null;

                ViewState["AssetSelected"] = false;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["DepreciationRulesID"]));

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationRuleSetUp)] = null;

                //*** Screen wise changes

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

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
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Update_Into_Detail_DataSet //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                for (int i = 0; i < grdAssetClassDetail.Items.Count; i++)
                {
                    (Session["FI_aa_mdepreciationrulessetupdetail"] as DataSet).Tables[0].Rows[i][pconst_grdAssetClassDetail_Select] = (grdAssetClassDetail.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked;
                }

                Session["FI_aa_mdepreciationrulessetupdetail"] = (Session["FI_aa_mdepreciationrulessetupdetail"] as DataSet);
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch(Exception ex )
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

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button btn)
        {
            try
            {
                objWS_Account = new WS_DentaSoft.WS_Account();
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                DataSet SQL_MyDataSet_Detail_Information_old = new DataSet();
                SQL_MyDataSet_Detail_Information_old = (DataSet)Session["FI_aa_mdepreciationrulessetupdetail_Old"];
                SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_aa_mdepreciationrulessetupdetail"];

                if (btn == BL_Common.Common.Enum_Operation_Button.Delete)
                {
                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                    {
                        if (objWS_Account.FI_AA_MDepreciationRule_Check_MDepreciationRule_Mapped(Convert.ToInt32((Session["FI_aa_MDepreciationRulesSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_FI_aa_MDepreciationRulesSetup].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["DepreciationRulesID"]), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAssetClassDetail_AssetClassDefinationID])) == true)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }
                else if (btn == BL_Common.Common.Enum_Operation_Button.Save)
                {
                    if (Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDepreciationRate.Text.Trim())) == 0)
                    {
                        ajxmngr.Alert((Session["FI_aa_MDepreciationRulesSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepreciationRate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDepreciationRate.Text.Trim())) >= 100)
                    {
                        ajxmngr.Alert((Session["FI_aa_MDepreciationRulesSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepreciationRate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                    {
                        if (objWS_Account.FI_AA_MDepreciationRule_Check_MDepreciationRule_Mapped(Convert.ToInt32(ViewState["DepreciationRulesID"]), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAssetClassDetail_AssetClassDefinationID])) == true)
                        {
                            if ((bool)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAssetClassDetail_Select] != (bool)SQL_MyDataSet_Detail_Information_old.Tables[0].Rows[i][pconst_grdAssetClassDetail_Select])
                            {
                                //(grdAssetClassDetail.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information_old.Tables[0].Rows[i][pconst_grdAssetClassDetail_Select]);
                                ajxmngr.Alert((Session["FI_aa_MDepreciationRulesSetup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }

                        }
                    }

                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["FI_aa_mdepreciationrulessetupdetail"] as DataSet).Tables[0], pconst_grdAssetClassDetail_Select) == false)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAssetClassDetail);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationRuleSetUp)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationRuleSetUp)] as DataSet);
                    if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationRuleSetUp), Convert.ToInt32(ViewState["DepreciationRulesID"]), 0, 0) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationRuleSetUp)] = SQL_MyDataSet_MultiLanguage_Information;
                }
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            finally
            {
                objWS_Account = null;
            }
        }

        #endregion

        #region Fill_Combo

        protected void Fill_Combo()
        {
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDepreciationMethod, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_fi_aa_depreciation_method, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbBasis, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_fi_aa_depreciation_basis, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
        }

        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window

        //Search_Component
        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationRuleSetUp, txtCode, txtCode.ID, imgbtnCode.ID, "", 0, "");
        }
        //Search_Component

        //protected void Set_MultiLanguage_Attribute()
        //{
        //    btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationRuleSetUp) + ",'" + ViewState["DepreciationRulesID"].ToString() + "',0,0,true,0)");
        //}

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationRuleSetUp) + ",'" + ViewState["DepreciationRulesID"].ToString() + "',0,0,true,0)", true);
        }

        #endregion

        #region Set_Defult_Value_In_Controls
        private void Set_Defult_Value_In_Controls()
        {
            cmbDepreciationMethod.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationRuleSetUp, BL_Common.Common.Enum_SoftwareSubComponent.Auto_fi_aa_depreciation_method);
            cmbBasis.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationRuleSetUp, BL_Common.Common.Enum_SoftwareSubComponent.Auto_fi_aa_depreciation_basis);
        }
        #endregion

        #region Page_Load

        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            if (!Page.IsPostBack)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                objWS_Account = new WS_DentaSoft.WS_Account();
                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_Account.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationRuleSetUp, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["FI_aa_MDepreciationRulesSetup_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationRuleSetUp, hlnkHelp);
                    //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmMDepreciationRule);


                    Set_Validator_Error_Message();
                    Set_Atribute_For_Search_Component_And_Link_Window();

                    Fill_Combo();
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["AssetClassDetail_Edit_Row"] = true;

                    ViewState["Search_From_TextChange"] = false;
                    ViewState["DepreciationRulesID"] = 0;
                    ViewState["AssetSelected"] = false;


                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["DepreciationRulesID"]));
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdAssetClassDetail, null);
                    Set_Defult_Value_In_Controls();
                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                    {
                        grdAssetClassDetail.Columns[pconst_grdAssetClassDetail_ColIndex_AssetClassDefination1].Visible = true;
                    }
                    else
                    {
                        grdAssetClassDetail.Columns[pconst_grdAssetClassDetail_ColIndex_AssetClassDefination1].Visible = false;
                    }

                    Set_Operation_Button();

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
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_Account = null;
                }
            }
        }

        #endregion

        #region Operation Button Events

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful) && (Session["FI_aa_mdepreciationrulessetupdetail"] != null))
                {
                    if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        objWS_Account = new WS_DentaSoft.WS_Account();


                        string varDepreciationRulesCode;
                        int varError_Number = 0;

                        try
                        {
                            //$$$ If Screen is in edit mode then update record
                            if ((bool)ViewState["ScreenInEditMode"] == true)
                            {
                                //*** Screen wise changes for parameters
                                varError_Number = objWS_Account.FI_AA_MDepreciationRulesSetUp_Update(Convert.ToInt32(ViewState["DepreciationRulesID"]), txtCode.Text.Trim(), txtDescription.Text.Trim(), Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDepreciationRate.Text.Trim())), Convert.ToByte(cmbDepreciationMethod.SelectedValue), Convert.ToByte(cmbBasis.SelectedValue),
                                                                                                     (bool)ViewState["AutomaticNumberingSystem"], (DataSet)Session["FI_aa_mdepreciationrulessetupdetail"], (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationRuleSetUp)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationRuleSetUp)] as DataSet).Copy()));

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

                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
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
                                varError_Number = objWS_Account.FI_AA_MDepreciationRulesSetUp_Insert(txtCode.Text.Trim(), txtDescription.Text.Trim(), Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDepreciationRate.Text.Trim())), Convert.ToByte(cmbDepreciationMethod.SelectedValue), Convert.ToByte(cmbBasis.SelectedValue),
                                                                     (bool)ViewState["AutomaticNumberingSystem"], out varDepreciationRulesCode, (DataSet)Session["FI_aa_mdepreciationrulessetupdetail"], (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationRuleSetUp)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationRuleSetUp)] as DataSet).Copy()));


                                //$$$ If insert into database is sucessful
                                if (varError_Number == 0)
                                {
                                    Clear_Page_Control();
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + varDepreciationRulesCode;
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
                                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                            }
                            //$$$ If Screen is in insert mode
                            else
                            {
                                ajxmngr.Alert(ex.Message);
                                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                            }
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                        }
                        finally
                        {
                            objWS_Account = null;

                        }
                    }
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            try
            {
                //*** Screen wise changes for parameter
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_Account.FI_AA_MDepreciationRulesSetUp_Search(txtCode.Text.Trim(), "", 0, 0, 0, out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchResult = objWS_Account.FI_AA_MDepreciationRulesSetUp_Search(txtCode.Text.Trim(), txtDescription.Text.Trim(), Convert.ToByte(cmbDepreciationMethod.SelectedValue), Convert.ToByte(cmbBasis.SelectedValue), 0, out Sql_MyDataSet, out SQL_MyDataAdapter);
                }

                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["FI_aa_MDepreciationRulesSetup_DataSet"] = Sql_MyDataSet;
                    Session["FI_aa_MDepreciationRulesSetup_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_FI_aa_MDepreciationRulesSetup].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
            }
            catch(Exception ex)
            {
                Sql_MyDataSet.RejectChanges();
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSearch);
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
                    objWS_Account = new WS_DentaSoft.WS_Account();
                    int varError_Number = 0;
                    DataSet Sql_MyDataSet = new DataSet();
                    try
                    {

                        Sql_MyDataSet = (DataSet)Session["FI_aa_MDepreciationRulesSetup_DataSet"];
                        pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                        int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_aa_MDepreciationRulesSetup].Rows.Count;

                        int varDepreciationRulesID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_FI_aa_MDepreciationRulesSetup].Rows[pvarDataSet_RowCounter]["DepreciationRulesID"];

                        //$$$ If delete from dataset is successful
                        if (Delete_From_DataSet(Sql_MyDataSet))
                        {
                            //*** Screen wise changes for parameter
                            varError_Number = objWS_Account.FI_AA_MDepreciationRulesSetUp_Delete(varDepreciationRulesID);

                            //$$$ If delete from database is successful
                            if (varError_Number == 0)
                            {
                                Sql_MyDataSet.AcceptChanges();
                                Session["FI_aa_MDepreciationRulesSetup_DataSet"] = Sql_MyDataSet;

                                //$$$ If only one record was present and that was deleted suceessfully.
                                if ((varTotalCount == 1) && (pvarDataSet_RowCounter == BL_Common.Common.Const_On_First_Record))
                                {
                                    Clear_Page_Control();
                                    Set_Operation_Button();
                                }
                                else
                                {
                                    //$$$ If last record was deleted and that was deleted suceessfully.
                                    if (varTotalCount == (pvarDataSet_RowCounter + 1))
                                    {
                                        ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                                    }
                                    Set_Control_Value_From_DataSet();
                                    Set_Navigate_Button();
                                }
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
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

                    catch(Exception ex)
                    {
                        Sql_MyDataSet.RejectChanges();
                        ajxmngr.Alert(ex.Message);
                        //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                    }
                    finally
                    {
                        objWS_Account = null;
                        Sql_MyDataSet = null;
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
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["FI_aa_MDepreciationRulesSetup_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_FI_aa_MDepreciationRulesSetup].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["FI_aa_MDepreciationRulesSetup_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_FI_aa_MDepreciationRulesSetup].Rows.Count)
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
                    }

                }
                //$$$ If Screen in insert mode
                else
                {
                    Clear_Page_Control();
                    Set_Defult_Value_In_Controls();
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

        #endregion

        #region Navigate Button Events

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
                Sql_MyDataSet = (DataSet)Session["FI_aa_MDepreciationRulesSetup_DataSet"];
                varMoveToRecordCounter = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRecord.Text)) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_FI_aa_MDepreciationRulesSetup].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRecord.Text)) - 1;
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
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnGo);
            }
            finally
            {
                Sql_MyDataSet = null;
            }
        }

        #endregion

        #region Text Changed Events

        protected void imgbtnCode_Click(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationRuleSetUp, txtCode.Text.Trim(), true, true, txtCode.ID, out My_DataRow);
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


        #endregion

        #region Grid Related Events

        protected void grdAssetClassDetail_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdAssetClassDetail.DataSource = (Session["FI_aa_mdepreciationrulessetupdetail"] as DataSet);
            }
        }

        protected void grdAssetClassDetail_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdAssetClassDetail, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdAssetClassDetail, e, BL_Common.Common.Enum_SoftwareComponent.Account);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                //(item[pconst_grdAssetClassDetail_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdAssetClassDetail_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

               // BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces,Session, false, (e.Item as GridEditableItem), grdAssetClassDetail, pconst_grdAssetClassDetail_CreationDate);
            }
        }

        protected void grdAssetClassDetail_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["AssetClassDetail_Edit_Row"]) == true)
            {

                for (int i = 0; i < grdAssetClassDetail.Items.Count; i++)
                {
                    grdAssetClassDetail.Items[i].Edit = true;
                }
                grdAssetClassDetail.Rebind();
                SetSelectColumnForAttributes();
                ViewState["AssetClassDetail_Edit_Row"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces,Session, false, null, grdAssetClassDetail, pconst_grdAssetClassDetail_CreationDate);
        }

        private void SetSelectColumnForAttributes()
        {
            //for  Attributes//
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = Session["FI_aa_mdepreciationrulessetupdetail"] as DataSet;
            for (int i = 0; i < grdAssetClassDetail.Items.Count; i++)
            {
                (grdAssetClassDetail.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAssetClassDetail_Select]);
            }
            // CheckChanged();
        }

        protected void grdAssetClassDetail_ToggleRowSelection(object sender, EventArgs e)
        {
            if (grdAssetClassDetail.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex].Edit == true)
            {
                ViewState["AssetClassID"] = (grdAssetClassDetail.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdAssetClassDetail_AssetClassDefinationID].Controls[0] as TextBox).Text;
            }
            else
            {
                ViewState["AssetClassID"] = grdAssetClassDetail.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdAssetClassDetail_AssetClassDefinationID].Text;
            }
            // CheckChanged();
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
            ViewState["AssetSelected"] = (sender as CheckBox).Checked;
        }

        protected void grdAssetClassDetail_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdAssetClassDetail.MasterTableView.Items)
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
                foreach (GridDataItem dataItem in grdAssetClassDetail.MasterTableView.Items)
                {
                    if ((dataItem.FindControl("chkSelectAll") as CheckBox).Enabled == true)
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                        dataItem.Selected = false;
                    }
                }
            }
        }

        #endregion

        #region btnrdwinClose_Click

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            //Exit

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationRuleSetUp);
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationRuleSetUp:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(txtCode);
                                            varControlArrayList.Add(txtDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if ((txtCode.Text != ""))
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                btnSearch_Click(sender, e);

                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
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

        #endregion

        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>

    }
}