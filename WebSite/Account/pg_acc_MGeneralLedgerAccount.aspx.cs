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
using System.Collections;
using CrystalDecisions.CrystalReports.Engine;

namespace DentaSoft.Account
{
    public partial class pg_acc_MGeneralLedgerAccount : System.Web.UI.Page
    {
        //*** Replace Acc_MGeneralLedgerAccount With the your table name
        //*** Replace WS_Account With Your Module Name 
        //*** Add Form related Message In Table.
        #region Varibles_Declaration

        const byte pconstDataSet_Table_MGeneralLedgerAccount = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_Account objWS_Account;
        WS_DentaSoft.WS_Finance objWS_Finance;
        WS_DentaSoft.WS_Reports objWS_Report;

        int pvarDataSet_RowCounter;

        //Grid New Code
        //*** Changes required grid column uniquename constants
        const string pconst_grd_Select = "Select";
        const string pconst_grdKPIInformation_GeneralLedgerAccountID = "GeneralLedgerAccountID";
        const string pconst_grdKPIInformation_KPIID = "KPIID";
        const string pconst_grdKPIInformation_KPI = "KPI";
        const string pconst_grdKPIInformation_CreatedBy = "CreatedBy";
        const string pconst_grdKPIInformation_CreationDate = "CreationDate";


        const int pconst_grd_ColIndex_Select = 0;
        const int pconst_grdKPIInformation_ColIndex_GeneralLedgerAccountID = 1;
        const int pconst_grdKPIInformation_ColIndex_KPIID = 2;
        const int pconst_grdKPIInformation_ColIndex_KPI = 3;
        const int pconst_grdKPIInformation_ColIndex_CreatedBy = 4;
        const int pconst_grdKPIInformation_ColIndex_CreationDate = 5;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvCode.ErrorMessage = (Session["Acc_MGeneralLedgerAccount_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvDescription.ErrorMessage = (Session["Acc_MGeneralLedgerAccount_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvChartOfAccount.ErrorMessage = (Session["Acc_MGeneralLedgerAccount_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvAccountGroup.ErrorMessage = (Session["Acc_MGeneralLedgerAccount_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button(((Session["Acc_MGeneralLedgerAccount_DataSet"] as DataSet) == null ? null : (Session["Acc_MGeneralLedgerAccount_DataSet"] as DataSet).Tables[pconstDataSet_Table_MGeneralLedgerAccount]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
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
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["Acc_MGeneralLedgerAccount_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["Acc_MGeneralLedgerAccount_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                btnPrint.Enabled = Convert.ToBoolean((Session["Acc_MGeneralLedgerAccount_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_View_Report]["Hasprivilege"]);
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

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (DataSet)Session["Acc_MGeneralLedgerAccount_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                ViewState["GeneralLedgerAccountID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["GeneralLedgerAccountID"].ToString();
                txtCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                txtDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["Description"].ToString();
                txtLegacyCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["LegacyCode"].ToString();
                hdfChartofAccountID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["ChartofaccountID"].ToString();
                txtChartofAccountCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["ChartofaccountCode"].ToString();
                txtChartofAccount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["Chartofaccount"].ToString();

                txtChartofAccountCode.ReadOnly = true;
                imgbtnChartofAccountCode.Enabled = false;
                txtChartofAccountCode.ReadOnly = true;
                imgbtnChartofAccountCode.Enabled = false;
                

                hdfParentAccountGroupID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["ParentAccountGroupID"].ToString();
                hdfAccountGroupID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["AccountGroupID"].ToString();
                txtAccountGroupCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["AccountGroupCode"].ToString();
                txtAccountGroup.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["AccountGroup"].ToString();

                txtAccountGroupCode.ReadOnly = true;
                imgbtnAccountGroupCode.Enabled = false;

                chkIsSummaryAccount.Checked = Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["SummaryAccount"]);
                chkPreExists.Checked = Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["PreExist"]);
                chkPreExists.Enabled = false;

                cmbControlAccountType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["ControlAccountTypeID"].ToString();
                cmbAutomaticPostingAccountType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["PostingAccountTypeID"].ToString();
                cmbAutomaticPostingAccountType.Enabled = false;
                cmbControlAccountType.Enabled = false;
                txtParticulars.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["Particulars"].ToString();

                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["GeneralLedgerAccountID"]));

                if (chkPreExists.Checked == true)
                {                    
                    txtAccountGroupCode.ReadOnly = true;
                    imgbtnAccountGroupCode.Enabled = false;
                    txtCode.ReadOnly = true;
                    txtLegacyCode.ReadOnly = true;
                    btnDelete.Enabled = false;
                }
                else
                {                    
                    txtAccountGroupCode.ReadOnly = false;
                    imgbtnAccountGroupCode.Enabled = true;
                    txtCode.ReadOnly = false;
                    txtLegacyCode.ReadOnly = false;
                    btnDelete.Enabled = true;
                }

                ActivateRelatedButtons();
                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());

                txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows.Count.ToString());

                
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount)] = null;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
            finally
            {
                Sql_MyDataSet = null;
            }
        }

        #endregion

        #region Set_Search_Component_And_Language_Attribute

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False",null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, txtCode, txtCode.ID, imgbtnCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount, txtChartofAccountCode, txtChartofAccountCode.ID, imgbtnChartofAccountCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.Acc_MAccountGroup, txtAccountGroupCode, txtAccountGroupCode.ID, imgbtnAccountGroupCode.ID, "", 0, "");
        }

        #endregion

        #region Update_Into_DataSet

        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (DataSet)Session["Acc_MGeneralLedgerAccount_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["GeneralLedgerAccountID"] = ViewState["GeneralLedgerAccountID"];
                if ((bool)ViewState["AutomaticNumberingSystem"] == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["Code"] = txtCode.Text.Trim();
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["Description"] = txtDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["LegacyCode"] = txtLegacyCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["ChartofaccountID"] = Convert.ToInt32(hdfChartofAccountID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["ChartofaccountCode"] = txtChartofAccountCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["Chartofaccount"] = txtChartofAccount.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["AccountGroupID"] = Convert.ToInt32(hdfAccountGroupID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["AccountGroupCode"] = txtAccountGroupCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["AccountGroup"] = txtAccountGroup.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["ControlAccountTypeID"] = Convert.ToByte(cmbControlAccountType.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["PostingAccountTypeID"] = Convert.ToByte(cmbAutomaticPostingAccountType.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["Particulars"] = txtParticulars.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["PreExist"] = chkPreExists.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["SummaryAccount"] = chkIsSummaryAccount.Checked;  
                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["Acc_MGeneralLedgerAccount_DataSet"] = Sql_MyDataSet;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter].Delete();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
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
                txtCode.Text = "";
                txtDescription.Text = "";
                txtLegacyCode.Text = "";
                txtParticulars.Text = "";

                hdfParentAccountGroupID.Value = "";
                hdfAccountGroupID.Value = "";
                txtAccountGroupCode.Text = "";
                txtAccountGroup.Text = "";
                txtAccountGroupCode.ReadOnly = false;
                imgbtnAccountGroupCode.Enabled = true;

                cmbControlAccountType.Enabled = true;
                cmbAutomaticPostingAccountType.Enabled = true;

                chkPreExists.Checked = false;
                chkPreExists.Enabled = true;
                chkIsSummaryAccount.Checked = false;

                cmbAutomaticPostingAccountType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbControlAccountType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                fnSetChartOfAccountInformation();


                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount)] = null;
                

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ActivateRelatedButtons();

                ViewState["DataSet_RowCounter"] = -1;
                ViewState["GeneralLedgerAccountID"] = 0;

                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["GeneralLedgerAccountID"]));

                Session["Acc_MGeneralLedgerAccount_DataAdapter"] = null;
                Session["Acc_MGeneralLedgerAccount_DataSet"] = null;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion


        //protected void Set_MultiLanguage_Attribute()
        //{
        //    btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount) + ",'" + ViewState["GeneralLedgerAccountID"].ToString() + "',0,0,true,0)");
        //}

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount) + ",'" + ViewState["GeneralLedgerAccountID"].ToString() + "',0,0,true,0)", true);
        }


        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            objWS_Finance = new WS_DentaSoft.WS_Finance();
            try
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)Session["ACC_MGeneralLedgerAccount_KPIInformation"];

                objWS_Account = new WS_DentaSoft.WS_Account();
                int varReturnValue = 0;


                for (int i = 0; i < grdKPIInformation.Items.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grd_Select]) == true)
                    {
                        if (objWS_Account.Check_ACC_MGeneralLedgerAccount_KPI(Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdKPIInformation_ColIndex_KPIID]), Convert.ToInt32(hdfAccountGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAccountGroupID.Value),
                                                    Convert.ToInt32(hdfChartofAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartofAccountID.Value),
                                                    Convert.ToByte(cmbControlAccountType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbControlAccountType.SelectedValue),
                                                    Convert.ToByte(cmbAutomaticPostingAccountType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAutomaticPostingAccountType.SelectedValue),
                                                    Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) == false)
                        {
                            ajxmngr.Alert((Session["Acc_MGeneralLedgerAccount_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdKPIInformation, i, grdKPIInformation.Columns[0].UniqueName, false);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }

                varReturnValue = objWS_Account.ACC_MGeneralLedgerAccount_SavingValidations(Convert.ToInt32(hdfAccountGroupID.Value), Convert.ToInt32(hdfChartofAccountID.Value), Convert.ToByte(cmbControlAccountType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbControlAccountType.SelectedValue), Convert.ToByte(cmbAutomaticPostingAccountType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAutomaticPostingAccountType.SelectedValue), Convert.ToBoolean(ViewState["ScreenInEditMode"]));
                switch (varReturnValue)
                {
                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five:
                        {
                            ajxmngr.Alert((Session["Acc_MGeneralLedgerAccount_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAccountGroupCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six:
                        {
                            ajxmngr.Alert((Session["Acc_MGeneralLedgerAccount_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtChartofAccountCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven:
                        {
                            ajxmngr.Alert((Session["Acc_MGeneralLedgerAccount_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAccountGroupCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                }


            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
            }
            finally
            {

            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Saving_Validation_For_Multilanguage

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation_For_Multilanguage()
        {
            DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount)] as DataSet);
            if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount), Convert.ToInt32(ViewState["SupplierAccountDefinationID"]), 0, 0) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount)] = SQL_MyDataSet_MultiLanguage_Information;
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        private void ActivateRelatedButtons()
        {
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                lnkbtnCompanyConfiguration.Enabled = true;
                lnkbtnCostCenterConfiguration.Enabled = true;
                lnkbtnAvailiblityRule.Enabled = true;
                //lnkbtnAccountInformation.Enabled = true;
                lnkbtnCompanyConfiguration.Attributes.Add("OnClick", "Open_General_Ledger_Account_CompanyConfiguration(" + ViewState["GeneralLedgerAccountID"].ToString() + " ,'" + Server.UrlEncode(txtCode.Text).Replace("'", "\\'") + "','" + Server.UrlEncode(txtDescription.Text).Replace("'", "\\'") + "'," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount) + "," + hdfChartofAccountID.Value + "," + Convert.ToByte(cmbControlAccountType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbControlAccountType.SelectedValue) + ")");
                lnkbtnCostCenterConfiguration.Attributes.Add("OnClick", "Open_General_Ledger_Account_CostCenterConfiguration(" + ViewState["GeneralLedgerAccountID"].ToString() + " ,'" + Server.UrlEncode(txtCode.Text).Replace("'", "\\'") + "','" + Server.UrlEncode(txtDescription.Text).Replace("'", "\\'") + "'," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount) + ")");
                lnkbtnAvailiblityRule.Attributes.Add("OnClick", "Open_General_Ledger_Account_AvailiblityRule(" + ViewState["GeneralLedgerAccountID"].ToString() + " ,'" + Server.UrlEncode(txtCode.Text).Replace("'", "\\'") + "','" + Server.UrlEncode(txtDescription.Text).Replace("'", "\\'") + "'," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount) + "," + hdfChartofAccountID.Value + ")");
                //lnkbtnAccountInformation.Attributes.Add("OnClick", "Open_General_Ledger_Account_AccountInformation(" + ViewState["GeneralLedgerAccountID"].ToString() + " ," + txtCode.ClientID + "," + txtDescription.ClientID + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount) + "," + hdfChartofAccountID.ClientID + ")");
            }
            else
            {
                lnkbtnCompanyConfiguration.Enabled = false;
                lnkbtnCostCenterConfiguration.Enabled = false;
                lnkbtnAvailiblityRule.Enabled = false;
                //lnkbtnAccountInformation.Enabled = false;
                lnkbtnCompanyConfiguration.Attributes.Remove("OnClick");
                lnkbtnCostCenterConfiguration.Attributes.Remove("OnClick");
                lnkbtnAvailiblityRule.Attributes.Remove("OnClick");
                //lnkbtnAccountInformation.Attributes.Remove("OnClick");
            }
        }

        protected void imgbtnAccountGroupCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtAccountGroup_TextChanged(sender, e);
        }
        protected void imgbtnChartofAccountCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtChartofAccount_TextChanged(sender, e);
        }
        protected void imgbtnCode_Click(object sender, EventArgs e)
        {
            if (hdfChartofAccountID.Value != "")
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, txtCode.Text.Trim(), true, true, txtCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, txtCode.Text.Trim(), objLogin_Information.NullDate, Convert.ToInt32(hdfChartofAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartofAccountID.Value), 0, 0, 0, 0, 0, 0, 0, BL_Common.Common.Enum_SituationID.One);
                if (My_DataRow["Code"].ToString() != "")
                {
                    hdfGeneralLedgerAccountID.Value = My_DataRow["ID"].ToString();
                    txtCode.Text = My_DataRow["Code"].ToString();
                    txtDescription.Text = My_DataRow["Description"].ToString();
                    ViewState["Search_From_TextChange"] = true;
                    btnSearch_Click(sender, e);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
            }
            else
            {
                ajxmngr.Alert((Session["Acc_MGeneralLedgerAccount_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtChartofAccountCode);
            }
        }

        protected void fnSetChartOfAccountInformation()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
            {
                hdfChartofAccountID.Value = objLogin_Information.LoginCompanyChartOfAccountID.ToString();
                txtChartofAccountCode.Text = objLogin_Information.LoginCompanyChartOfAccountCode;
                txtChartofAccount.Text = objLogin_Information.LoginCompanyChartOfAccount;

                txtChartofAccountCode.ReadOnly = true;
                txtChartofAccount.ReadOnly = true;
                imgbtnChartofAccountCode.Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAccountGroupCode);
            }
            else
            {
                txtChartofAccountCode.Text = "";
                txtChartofAccount.Text = "";
                hdfChartofAccountID.Value = "";
                txtChartofAccountCode.ReadOnly = false;
                txtChartofAccount.ReadOnly = false;
                imgbtnChartofAccountCode.Enabled = true;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtChartofAccountCode);
            }
        }

        protected void cmbControlAccountType_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbControlAccountType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                cmbAutomaticPostingAccountType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            }
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParticulars);
        }

        protected void cmbAutomaticPostingAccountType_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbAutomaticPostingAccountType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                cmbControlAccountType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            }
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParticulars);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (!Page.IsPostBack)
            {
                objWS_Account = new WS_DentaSoft.WS_Account();

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_Account.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["Acc_MGeneralLedgerAccount_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, hlnkHelp);
                    
                    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.LoginLanguageID != (byte)BL_Common.Common.Enum_Auto_Common_Language.English))
                    {
                        //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmMGeneralLedgerAccount);
                    }

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["GeneralLedgerAccountID"] = 0;


                    ActivateRelatedButtons();
                    fnSetChartOfAccountInformation();
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["GeneralLedgerAccountID"]));

                    if (SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows.Count != 0)
                    {
                        if (((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtype"] == false) && ((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtypeIsDefault"] == false))
                        {
                            ViewState["AutomaticNumberingSystem"] = true;
                            rqfvCode.Enabled = false;
                        }
                        else
                        {
                            ViewState["AutomaticNumberingSystem"] = false;
                            rqfvCode.Enabled = true;
                        }
                    }
                    FillCombo();
                    Set_Validator_Error_Message();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Operation_Button();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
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

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                objWS_Account = new WS_DentaSoft.WS_Account();

                if (Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        if (Saving_Validation_For_Multilanguage() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        {

                            string varGeneralLedgerAccountCode;
                            int varGeneralLedgerAccountID;
                            int varError_Number = 0;

                            try
                            {
                                //$$$ If Screen is in edit mode then update record
                                if ((bool)ViewState["ScreenInEditMode"] == true)
                                {
                                    DataSet Sql_MyDataSet = new DataSet();
                                    Sql_MyDataSet = (DataSet)Session["Acc_MGeneralLedgerAccount_DataSet"];

                                    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                                    //*** Screen wise changes for parameters
                                    varError_Number = objWS_Account.Acc_MGeneralLedgerAccount_Update((int)Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["GeneralLedgerAccountID"], Convert.ToInt32(hdfAccountGroupID.Value), txtCode.Text.Trim(), txtDescription.Text.Trim(), txtLegacyCode.Text.Trim(), chkIsSummaryAccount.Checked, Convert.ToByte(cmbControlAccountType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbControlAccountType.SelectedValue), Convert.ToByte(cmbAutomaticPostingAccountType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAutomaticPostingAccountType.SelectedValue), txtParticulars.Text.Trim(), (bool)ViewState["AutomaticNumberingSystem"], ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount)] as DataSet).Copy()), (DataSet)Session["ACC_MGeneralLedgerAccount_KPIInformation"]);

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
                                    }
                                }
                                //$$$ If Screen is in insert mode then insert record
                                else
                                {
                                    //*** Screen wise changes for parameters

                                    varError_Number = objWS_Account.Acc_MGeneralLedgerAccount_Insert(Convert.ToInt32(hdfAccountGroupID.Value), txtCode.Text.Trim(), txtDescription.Text.Trim(), txtLegacyCode.Text.Trim(),
                                        false, Convert.ToByte(cmbControlAccountType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbControlAccountType.SelectedValue), Convert.ToByte(cmbAutomaticPostingAccountType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAutomaticPostingAccountType.SelectedValue), txtParticulars.Text.Trim(), chkIsSummaryAccount.Checked, (bool)ViewState["AutomaticNumberingSystem"], ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount)] as DataSet).Copy()), (DataSet)Session["ACC_MGeneralLedgerAccount_KPIInformation"], out varGeneralLedgerAccountCode, out varGeneralLedgerAccountID);

                                    //$$$ If insert into database is sucessful
                                    if (varError_Number == 0)
                                    {
                                        Clear_Page_Control();
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + varGeneralLedgerAccountCode;
                                    }

                                    if (varError_Number == 0)
                                    {
                                        ViewState["GeneralLedgerAccountCode"] = varGeneralLedgerAccountCode;
                                        ViewState["GeneralLedgerAccountID"] = varGeneralLedgerAccountID;
                                        BL_Common.Error_Message.ShowConfirm((Session["Acc_MGeneralLedgerAccount_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                                        ViewState["ConfirmationPostBack"] = true;
                                        return;
                                    }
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
                                ViewState["ConfirmationPostBack"] = false;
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
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            try
            {
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_Account.Acc_MGeneralLedgerAccount_Search(0, 0, txtCode.Text.Trim(), "", "", 0, 0, "", false, false, true, out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchResult = objWS_Account.Acc_MGeneralLedgerAccount_Search(Convert.ToInt32(hdfChartofAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartofAccountID.Value), Convert.ToInt32(hdfAccountGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAccountGroupID.Value), txtCode.Text.Trim(), txtDescription.Text.Trim(), txtLegacyCode.Text.Trim(), Convert.ToByte(cmbControlAccountType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbControlAccountType.SelectedValue), Convert.ToByte(cmbAutomaticPostingAccountType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAutomaticPostingAccountType.SelectedValue), txtParticulars.Text.Trim(), chkIsSummaryAccount.Checked, chkPreExists.Checked, false, out Sql_MyDataSet, out SQL_MyDataAdapter);
                }

                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["Acc_MGeneralLedgerAccount_DataSet"] = Sql_MyDataSet;
                    Session["Acc_MGeneralLedgerAccount_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    if (chkPreExists.Checked == true)
                    {
                        btnDelete.Enabled = false;
                    }
                    else
                    {
                        btnDelete.Enabled = true;
                    }

                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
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
                objWS_Account = null;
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
            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_acc_MGeneralLedegerAccount.rpt"));
            if (objWS_Report.Acc_MGeneral_Ledger_Account(Session, this, myReportDocument, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, Convert.ToInt32(objLogin_Information.LoginCompanyChartOfAccountID), objLogin_Information.LoginCompanyChartOfAccountCode.ToString(), objLogin_Information.LoginCompanyChartOfAccount.ToString(),Convert.ToByte(cmbReportType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_MM_ReportType.Login_Company_Wise) ? true : false) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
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
                objWS_Account = new WS_DentaSoft.WS_Account();
                int varError_Number = 0;
                DataSet Sql_MyDataSet = new DataSet();

                try
                {
                    Sql_MyDataSet = (DataSet)Session["Acc_MGeneralLedgerAccount_DataSet"];


                    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows.Count;

                    int varDeletedGeneralLedgerAccountID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["GeneralLedgerAccountID"]; ;

                    //$$$ If delete from dataset is successful
                    if (Delete_From_DataSet(Sql_MyDataSet) == true)
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_Account.Acc_MGeneralLedgerAccount_Delete(varDeletedGeneralLedgerAccountID);

                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            Session["Acc_MGeneralLedgerAccount_DataSet"] = Sql_MyDataSet;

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
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                        }
                    }
                    //$$$ If delete from dataset is not successful
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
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
                    objWS_Account = null;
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
                Sql_MyDataSet = (DataSet)Session["Acc_MGeneralLedgerAccount_DataSet"];


                varMoveToRecordCounter = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRecord.Text)) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows.Count) && ((varMoveToRecordCounter) >= 0))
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
                //  ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
            }
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            //$$$ If Screen in edit mode
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                DataSet Sql_MyDataSet = new DataSet();
                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

                try
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["Acc_MGeneralLedgerAccount_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["Acc_MGeneralLedgerAccount_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows.Count)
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
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnRefresh);
                }
                finally
                {
                    Sql_MyDataSet = null;
                    SQL_MyDataAdapter = null;
                }
            }
            //$$$ If Screen in insert mode
            else
            {
                Clear_Page_Control();
                Set_Operation_Button();
            }
        }

        protected void FillCombo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbControlAccountType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_fi_acc_controlaccounttype, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAutomaticPostingAccountType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_fi_acc_postingaccounttype, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReportType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, (byte)objLogin_Information.LoginLanguageID, false);
            cmbReportType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType);
        }

        protected void txtChartofAccount_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount, txtChartofAccountCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtChartofAccountCode.ID, out My_DataRow);

            hdfChartofAccountID.Value = My_DataRow["ID"].ToString();
            txtChartofAccountCode.Text = My_DataRow["Code"].ToString();
            txtChartofAccount.Text = My_DataRow["Description"].ToString();

            if (hdfChartofAccountID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAccountGroupCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtChartofAccountCode);
            }
            ViewState["ImageButtonClicked"] = false;
        }

        protected void txtAccountGroup_TextChanged(object sender, EventArgs e)
        {
            if (hdfChartofAccountID.Value != "")
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Five, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MAccountGroup, txtAccountGroupCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtAccountGroupCode.ID, out My_DataRow,Convert.ToInt32(hdfParentAccountGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType: hdfParentAccountGroupID.Value) , Convert.ToInt32(hdfChartofAccountID.Value), txtAccountGroupCode.Text.Trim(), BL_Common.Common.Enum_SituationID.Five);

                hdfAccountGroupID.Value = My_DataRow["ID"].ToString();
                txtAccountGroupCode.Text = My_DataRow["Code"].ToString();
                txtAccountGroup.Text = My_DataRow["Description"].ToString();

                if (hdfAccountGroupID.Value != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtLegacyCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAccountGroupCode);
                }
                ViewState["ImageButtonClicked"] = false;
            }
            else
            {
                ajxmngr.Alert((Session["Acc_MGeneralLedgerAccount_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtChartofAccountCode);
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
                        BL_Common.Form_Common_Method.Open_Global_Page(Session,ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForConfirmationMessage:
                    {
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack"]) == true)
                        {
                            string[] varResponse = hdfSoftwareSubComponentID.Value.Split(',');

                            if (Convert.ToBoolean(varResponse[1] == "" ? "false" : varResponse[1]) == true)
                            {
                                txtCode.Text = ViewState["GeneralLedgerAccountCode"].ToString();
                                hdfGeneralLedgerAccountID.Value = ViewState["GeneralLedgerAccountID"].ToString();
                                ViewState["Search_From_TextChange"] = true;
                                btnSearch_Click(sender, e);
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + ViewState["GeneralLedgerAccountCode"].ToString();

                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSearch.ID.ToString(), false);
                            }
                            else
                            {
                                Clear_Page_Control();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + ViewState["GeneralLedgerAccountCode"].ToString();
                            }
                            ViewState["ConfirmationPostBack"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                    }
                    break;

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);

                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {

                            if (varSearchComponent.Length > 1)
                            {
                                switch (Convert.ToInt16(varSearchComponent[1]))
                                {
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount:
                                        {
                                            if (varSearchComponent[2].ToString() == txtCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfGeneralLedgerAccountID);
                                                varControlArrayList.Add(txtCode);
                                                varControlArrayList.Add(txtDescription);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SoftwareSubComponent_Functions.Self);
                                                if (txtCode.Text != "")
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

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount:
                                        {
                                            if (varSearchComponent[2].ToString() == txtChartofAccountCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfChartofAccountID);
                                                varControlArrayList.Add(txtChartofAccountCode);
                                                varControlArrayList.Add(txtChartofAccount);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (hdfChartofAccountID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAccountGroupCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtChartofAccountCode);
                                                }
                                            }

                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MAccountGroup:
                                        {
                                            if (varSearchComponent[2].ToString() == txtAccountGroupCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfAccountGroupID);
                                                varControlArrayList.Add(txtAccountGroupCode);
                                                varControlArrayList.Add(txtAccountGroup);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (hdfAccountGroupID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtLegacyCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAccountGroupCode);
                                                }
                                            }
                                        }
                                        break;
                                }

                            }
                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                            hdfSoftwareSubComponentID.Value = "";


                        }
                    }
                    break;
            }
        }

        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>

        protected void grdKPIInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                //(item[pconst_grdKPIInformation_CreationDate].Controls[0] as TextBox).ReadOnly = true;

                //(item[pconst_grdKPIInformation_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces,Session, false, (e.Item as GridEditableItem), grdKPIInformation, pconst_grdKPIInformation_CreationDate);

            }


        }

        protected void grdKPIInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["GeneralLedgerKPIInfo_Edit_Row"]) == true)
            {
                for (int i = 0; i < grdKPIInformation.Items.Count; i++)
                {
                    if (i < grdKPIInformation.Items.Count)
                    {
                        grdKPIInformation.Items[i].Edit = true;
                    }
                }
                grdKPIInformation.Rebind();
                SetSelectColumn();
                ViewState["GeneralLedgerKPIInfo_Edit_Row"] = false;
            }
        }

        #region Set_Grid_Value_From_DataSet

        protected void Set_Grid_Value_From_DataSet(int varGeneralLedgerAccountID)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search_Detail_Information(varGeneralLedgerAccountID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID);
            grdKPIInformation.VirtualItemCount = (Session["ACC_MGeneralLedgerAccount_KPIInformation"] as DataSet).Tables[0].Rows.Count;

            grdKPIInformation.DataSource = (DataSet)Session["ACC_MGeneralLedgerAccount_KPIInformation"];
            grdKPIInformation.DataBind();
            ViewState["GeneralLedgerKPIInfo_Edit_Row"] = true;
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varGeneralLedgerAccountID, byte varLoginLanguageID, int LoginCompanyID)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                objWS_Account = new WS_DentaSoft.WS_Account();

                //*** Screen wise changes for parameter
                SQL_MyDataSet_Detail_Information = objWS_Account.ACC_MGeneralLedgerAccount_Search_Detail_Information(varGeneralLedgerAccountID, 0);
                Session["ACC_MGeneralLedgerAccount_KPIInformation"] = SQL_MyDataSet_Detail_Information;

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

        #region Update_Into_Detail_DataSet
        //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                SQL_MyDataSet_Detail_Information = (DataSet)Session["ACC_MGeneralLedgerAccount_KPIInformation"];

                for (int i = 0; i < grdKPIInformation.Items.Count; i++)
                {
                    //SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grd_Select] = (grdKPIInformation.Items[i][pconst_grd_Select].Controls[0] as CheckBox).Checked;
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[i][pconst_grd_Select] = (grdKPIInformation.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked;
                }
                Session["ACC_MGeneralLedgerAccount_KPIInformation"] = SQL_MyDataSet_Detail_Information;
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

        private void SetSelectColumn()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = Session["ACC_MGeneralLedgerAccount_KPIInformation"] as DataSet;
            for (int i = 0; i < grdKPIInformation.MasterTableView.Items.Count; i++)
            {
                (grdKPIInformation.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grd_Select]);
            }
            //CheckChanged();
        }

        //protected void CheckChanged()
        //{
        //    DataTable Sql_MYDatatable = new DataTable();
        //    objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
        //    Sql_MYDatatable = (Session["ACC_MGeneralLedgerAccount_KPIInformation"] as DataSet).Tables[pconstDataSet_Table_MGeneralLedgerAccount];
        //    for (int i = 0; i < grdKPIInformation.Items.Count; i++)
        //    {
        //        if (Convert.ToInt32(Sql_MYDatatable.Rows[i][pconst_grd_OrganizationUnit_GeneralLedgerAccountID]) != 0)
        //        {
        //            //if (objWS_SalesDistribution.SD_MSalesOrganization_Check_SalesOrganization_IsMapped(Convert.ToInt32(Sql_MYDatatable.Rows[i][pconst_grd_OrganizationUnit_GeneralLedgerAccountID])) == true)
        //            if ((grdKPIInformation.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked == true)
        //            {
        //                for (int j = 0; j < Sql_MYDatatable.Rows.Count; j++)
        //                {
        //                    if (((bool)Sql_MYDatatable.Rows[i][pconst_grd_Select] == true))
        //                    {
        //                        (grdKPIInformation.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Enabled = false;
        //                    }
        //                }
        //            }
        //        }
        //    }
        //}

        protected void grdKPIInformation_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }

        protected void grdKPIInformation_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdKPIInformation.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                    dataItem.Selected = true;
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdKPIInformation.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    dataItem.Selected = false;
                }
            }
        }

        #endregion

    }
}
