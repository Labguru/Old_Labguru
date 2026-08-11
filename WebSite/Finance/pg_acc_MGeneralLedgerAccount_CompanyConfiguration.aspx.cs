using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Telerik.Web.UI;
using System.Collections;
using System.Data.SqlClient;

namespace DentaSoft.Finance
{
    public partial class pg_acc_MGeneralLedgerAccount_CompanyConfiguration : System.Web.UI.Page
    {
        #region Variables_Declaration

        const byte pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration = 0;
        const string pconst_grdBlankSpace = "&nbsp;";
        const string pconst_grdOpeningBalance_Edit = "Edit";
        const string pconst_grdOpeningBalance_Delete = "Delete";
        const string pconst_grdOpeningBalance_OpeningBalanceID = "OpeningBalanceID";
        const string pconst_grdOpeningBalance_GeneralLedgerAccountID = "GeneralLedgerAccountID";
        const string pconst_grdOpeningBalance_CompanyID = "CompanyID";
        const string pconst_grdOpeningBalance_Currency = "CurrencyID#";
        const string pconst_grdOpeningBalance_Balance = "OpeningBalance";
        const string pconst_grdOpeningBalance_DRCR = "CreditDebitID#";
        const string pconst_grdOpeningBalance_Openingdate = "Openingdate#";
        const string pconst_grdOpeningBalance_Createdby = "Createdby";
        const string pconst_grdOpeningBalance_CreationDate = "CreationDate";
        const string pconst_grdOpeningBalance_ModifyBy = "ModifyBy";
        const string pconst_grdOpeningBalance_ModificationDate = "ModificationDate";

        const int pconst_grdOpeningBalance_ColIndex_Edit = 0;
        const int pconst_grdOpeningBalance_ColIndex_Delete = 1;
        const int pconst_grdOpeningBalance_ColIndex_OpeningBalanceID = 2;
        const int pconst_grdOpeningBalance_ColIndex_GeneralLedgerAccountID = 3;
        const int pconst_grdOpeningBalance_ColIndex_CompanyID = 4;
        const int pconst_grdOpeningBalance_ColIndex_Currency = 5;
        const int pconst_grdOpeningBalance_ColIndex_Balance = 7;
        const int pconst_grdOpeningBalance_ColIndex_DRCR = 8;
        const int pconst_grdOpeningBalance_ColIndex_Openingdate = 8;
        const int pconst_grdOpeningBalance_ColIndex_Createdby = 10;
        const int pconst_grdOpeningBalance_ColIndex_CreationDate = 11;
        const int pconst_grdOpeningBalance_ColIndex_ModifyBy = 12;
        const int pconst_grdOpeningBalance_ColIndex_ModificationDate = 13;

        //*** Changes required if module is different
        WS_DentaSoft.WS_Finance objWS_Finance;
        int pvarDataSet_RowCounter;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvGeneralLedgerAccountCode.ErrorMessage = (Session["Fi_Acc_MGeneralLedgerAccount_CompanyConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvCompanyCode.ErrorMessage = (Session["Fi_Acc_MGeneralLedgerAccount_CompanyConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ErrorMsgSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["Fi_Acc_MGeneralLedgerAccount_CompanyConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["Fi_Acc_MGeneralLedgerAccount_CompanyConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            try
            {
                objWS_Finance = new WS_DentaSoft.WS_Finance();

                if ((grdOpeningBalance.EditItems.Count != 0) || (grdOpeningBalance.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdOpeningBalance);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if ((cmbAccountCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType) && (chkOnlyBalanceInLocalCurrency.Checked == false) && (chkBlockForPosting.Checked == false) && (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["FI_ACC_MGeneralLedgerAccount_CompanyConfiguration_OpeningBalance_DataSet"] as DataSet).Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration], pconst_grdOpeningBalance_OpeningBalanceID, pconst_grdOpeningBalance_Delete, false) == false))
                {
                    ajxmngr.Alert((Session["Fi_Acc_MGeneralLedgerAccount_CompanyConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAccountCurrency);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                //if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdOpeningBalance, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["FI_ACC_MGeneralLedgerAccount_CompanyConfiguration_OpeningBalance_DataSet"] as DataSet).Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration], pconst_grdOpeningBalance_ColIndex_OpeningBalanceID, pconst_grdOpeningBalance_ColIndex_Delete, false, pconst_grdOpeningBalance_ColIndex_Currency, pconst_grdOpeningBalance_ColIndex_Balance, pconst_grdOpeningBalance_ColIndex_DRCR) == false)
                //{
                //    // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdOpeningBalance);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdOpeningBalance, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["FI_ACC_MGeneralLedgerAccount_CompanyConfiguration_OpeningBalance_DataSet"] as DataSet).Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration], pconst_grdOpeningBalance_ColIndex_Edit, pconst_grdOpeningBalance_ColIndex_Delete, false, pconst_grdOpeningBalance_ColIndex_Currency) == false)
                {
                    // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdOpeningBalance);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //if (!ChkCostCentermandatory.Checked)
                //{
                //    ajxmngr.Alert("Please Select Cost Center.");
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ChkCostCentermandatory);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (DataSet)Session["FI_ACC_MGeneralLedgerAccount_CompanyConfiguration_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                txtGeneralLedgerAccountCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["GeneralLedgerAccountCode"].ToString();
                txtGeneralLedgerAccount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["GeneralLedgerAccount"].ToString();
                hdfGeneralLedgerAccountID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["GeneralLedgerAccountID"].ToString();
                ViewState["GeneralLedgerAccountID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["GeneralLedgerAccountID"].ToString();

                txtCompanyCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["CompanyCode"].ToString();
                txtCompany.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["Company"].ToString();
                hdfCompanyID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["CompanyID"].ToString();

                chkBlockForPosting.Checked = (bool)Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["BlockForPosting"];
                ChkCostCentermandatory.Checked = (bool)Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["CostCenterMandatory"];
                cmbAccountCurrency.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["CurrencyID"].ToString();
                chkEmployeeMandatory.Checked = (bool)Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["EmployeeMandatory"];
                chkOnlyBalanceInLocalCurrency.Checked = (bool)Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["OnlyBalanceInLocalCurrency"];
                objWS_Finance = new WS_DentaSoft.WS_Finance();
                if (objWS_Finance.FI_ACC_MGeneralLedgerAccount_CompanyConfiguration_Check_GeneralLedgerAccount_Company_Mapped(Convert.ToInt32(hdfGeneralLedgerAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGeneralLedgerAccountID.Value), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value)) == true)
                {
                    chkOnlyBalanceInLocalCurrency.Enabled = false;
                    cmbAccountCurrency.Enabled = false;
                }
                else
                {
                    chkOnlyBalanceInLocalCurrency.Enabled = true;
                    cmbAccountCurrency.Enabled = true;
                }
                if (ChkCostCentermandatory.Checked == true)
                {
                    chkEmployeeMandatory.Enabled = true;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkEmployeeMandatory);
                }
                else
                {
                    chkEmployeeMandatory.Enabled = false;
                    chkEmployeeMandatory.Checked = false;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkBlockForPosting);
                }
                Set_Grid_Value_From_DataSet_OpeningBalance(Convert.ToInt32(hdfGeneralLedgerAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGeneralLedgerAccountID.Value), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), false);
                //*** Screen wise changes

                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModificationDate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGeneralLedgerAccountCode);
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

        #region Update_Into_DataSet

        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (DataSet)Session["FI_ACC_MGeneralLedgerAccount_CompanyConfiguration_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["GeneralLedgerAccountCode"] = txtGeneralLedgerAccountCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["GeneralLedgerAccount"] = txtGeneralLedgerAccount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["GeneralLedgerAccountID"] = hdfGeneralLedgerAccountID.Value;

                Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["CompanyCode"] = txtCompanyCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["Company"] = txtCompany.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["CompanyID"] = hdfCompanyID.Value;

                Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["BlockForPosting"] = chkBlockForPosting.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["CostCenterMandatory"] = ChkCostCentermandatory.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["CurrencyID"] = cmbAccountCurrency.SelectedValue;

                Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["OnlyBalanceInLocalCurrency"] = chkOnlyBalanceInLocalCurrency.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["EmployeeMandatory"] = chkEmployeeMandatory.Checked;

                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["FI_ACC_MGeneralLedgerAccount_CompanyConfiguration_DataSet"] = Sql_MyDataSet;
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter].Delete();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                varReturnVal = false;
            }
            return varReturnVal;
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control(bool varFromClear)
        {
            try
            {
                //*** Screen wise changes
                if (varFromClear == true)
                {
                    txtGeneralLedgerAccountCode.Text = "";
                    txtGeneralLedgerAccount.Text = "";
                    hdfGeneralLedgerAccountID.Value = "";
                    ViewState["GeneralLedgerAccountID"] = "";

                    txtCompanyCode.Text = "";
                    txtCompany.Text = "";
                    hdfCompanyID.Value = "";

                    hdfChartOfAccountID.Value = "";
                    cmbAccountCurrency.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                }
                chkBlockForPosting.Checked = false;
                ChkCostCentermandatory.Checked = false;
                chkOnlyBalanceInLocalCurrency.Checked = false;
                chkEmployeeMandatory.Checked = false;
                chkBlockForPosting.Enabled = true;
                chkOnlyBalanceInLocalCurrency.Enabled = true;
                cmbAccountCurrency.Enabled = true;

                Set_Grid_Value_From_DataSet_OpeningBalance(Convert.ToInt32(hdfGeneralLedgerAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGeneralLedgerAccountID.Value), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), false);

                //*** Screen wise changes

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGeneralLedgerAccountCode);

                Session["FI_ACC_MGeneralLedgerAccount_CompanyConfiguration_DataAdapter"] = null;
                Session["FI_ACC_MGeneralLedgerAccount_CompanyConfiguration_DataSet"] = null;
                //*** Screen wise changes set focus on first control of page.
                //$$$ If code generation setting is automatic.

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information//Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_CompanyConfiguration_OpeningBalance(int varGeneralLedgerID, int varCompanyID, bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (varFromPageLoad == true && varGeneralLedgerID == 0 && varCompanyID == 0)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdOpeningBalance);
                    Session["FI_ACC_MGeneralLedgerAccount_CompanyConfiguration_OpeningBalance_DataSet"] = SQL_MyDataSet_Detail_Information;
                    Session["FI_ACC_MGeneralLedgerAccount_CompanyConfiguration_OpeningBalance_DataSet_Original"] = (Session["FI_ACC_MGeneralLedgerAccount_CompanyConfiguration_OpeningBalance_DataSet"] as DataSet).Copy();
                }
                if (varFromPageLoad == false && varGeneralLedgerID == 0 && varCompanyID == 0)
                {
                    (Session["FI_ACC_MGeneralLedgerAccount_CompanyConfiguration_OpeningBalance_DataSet"] as DataSet).Tables[0].Rows.Clear();
                    Session["FI_ACC_MGeneralLedgerAccount_CompanyConfiguration_OpeningBalance_DataSet_Original"] = (Session["FI_ACC_MGeneralLedgerAccount_CompanyConfiguration_OpeningBalance_DataSet"] as DataSet).Copy();
                }
                else
                {
                    objWS_Finance = new WS_DentaSoft.WS_Finance();

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_Finance.FI_ACC_MGeneralLedgerAccount_CompanyConfiguration_Search_Detail_Information(varGeneralLedgerID, varCompanyID);
                    Session["FI_ACC_MGeneralLedgerAccount_CompanyConfiguration_OpeningBalance_DataSet"] = SQL_MyDataSet_Detail_Information;
                    Session["FI_ACC_MGeneralLedgerAccount_CompanyConfiguration_OpeningBalance_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        #region Set_Grid_Value_From_DataSet //Grid New Code

        private void Set_Grid_Value_From_DataSet_OpeningBalance(int varGeneralLedgerAccountID, int varCompanyID, bool varFromPageLoad)
        {
            try
            {
                if (Search_Detail_Information_CompanyConfiguration_OpeningBalance(varGeneralLedgerAccountID, varCompanyID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdOpeningBalance.DataSource = (DataSet)Session["FI_ACC_MGeneralLedgerAccount_CompanyConfiguration_OpeningBalance_DataSet"];
                    grdOpeningBalance.VirtualItemCount = (Session["FI_ACC_MGeneralLedgerAccount_CompanyConfiguration_OpeningBalance_DataSet"] as DataSet).Tables[0].Rows.Count;

                    grdOpeningBalance.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }


        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, txtGeneralLedgerAccountCode, txtGeneralLedgerAccountCode.ID, imgbtnGeneralLedgerAccountCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanyCode, txtCompanyCode.ID, imgbtnCompanyCode.ID, "", 0, "");

            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_Company_Configuration, hlnkHelp);
        }

        #endregion

        protected void Fill_Combo()
        {
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAccountCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
        }

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button btn)
        {
            try
            {
                objWS_Finance = new WS_DentaSoft.WS_Finance();
                if (objWS_Finance.FI_ACC_MGeneralLedgerAccount_CompanyConfiguration_Check_GeneralLedgerAccount_Company_Mapped(Convert.ToInt32(hdfGeneralLedgerAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGeneralLedgerAccountID.Value), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value)) == true)
                {
                    ajxmngr.Alert((Session["Fi_Acc_MGeneralLedgerAccount_CompanyConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            finally
            {
                objWS_Finance = null;
            }
        }

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_Finance = new WS_DentaSoft.WS_Finance();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                    DataRow My_DataRow = null;

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_Finance.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_Company_Configuration, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["Fi_Acc_MGeneralLedgerAccount_CompanyConfiguration_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    hdfGeneralLedgerAccountID.Value = Request["ModuleID"].ToString();
                    txtGeneralLedgerAccountCode.Text = Request["Code"].ToString();
                    txtGeneralLedgerAccount.Text = Request["Description"].ToString();
                    hdfChartOfAccountID.Value = Request["ChartOfAccountID"].ToString();

                    ViewState["GeneralLedgerAccountID"] = hdfGeneralLedgerAccountID.Value;

                    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanyCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCompanyCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, "", "", 0, Convert.ToInt32(hdfChartOfAccountID.Value == "" ? "0" : hdfChartOfAccountID.Value), 0, 0, objLogin_Information.LoginUserID, 0, false);
                    hdfCompanyID.Value = My_DataRow["ID"].ToString();
                    txtCompanyCode.Text = My_DataRow["Code"].ToString();
                    txtCompany.Text = My_DataRow["Description"].ToString();
                    cmbAccountCurrency.SelectedValue = My_DataRow["CurrencyID"].ToString();

                    Set_Validator_Error_Message();
                    Fill_Combo();

                    if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) == 0)
                    {
                        hdfCompanyID.Value = objLogin_Information.LoginCompanyID.ToString();
                        txtCompanyCode.Text = objLogin_Information.LoginCompanyCode.ToString();
                        txtCompany.Text = objLogin_Information.LoginCompany.ToString();
                        cmbAccountCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
                    }

                    Set_Operation_Button();

                    Search_OnChange(Convert.ToInt32((hdfGeneralLedgerAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGeneralLedgerAccountID.Value)), Convert.ToInt32((hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value)));
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdOpeningBalance, null);
                    ViewState["Set_Edit_Delete_Column"] = true;

                    Set_Atribute_For_Search_Component_And_Link_Window();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_Finance = null;
                }
            }
        }

        protected void ChkCostCentermandatory_CheckedChanged(object sender, EventArgs e)
        {
            if(ChkCostCentermandatory.Checked ==true)
            {
                chkEmployeeMandatory.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkEmployeeMandatory);
            }
            else
            {
                chkEmployeeMandatory.Enabled = false;
                chkEmployeeMandatory.Checked = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkBlockForPosting);
            }
        }



        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_Finance = new WS_DentaSoft.WS_Finance();

                    int varError_Number = 0;

                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                    try
                    {
                        //$$$ If Screen is in edit mode then update record
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            DataSet Sql_MyDataSet = new DataSet();
                            Sql_MyDataSet = (DataSet)Session["FI_ACC_MGeneralLedgerAccount_CompanyConfiguration_DataSet"];

                            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                            //*** Screen wise changes for parameters
                            varError_Number = objWS_Finance.FI_ACC_MGeneralLedgerAccount_CompanyConfiguration_Update(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_Company_Configuration, (int)Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["GeneralLedgerAccountID"],
                                (int)Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["CompanyID"],
                               Convert.ToByte(cmbAccountCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAccountCurrency.SelectedValue), (bool)chkBlockForPosting.Checked,
                                (bool)chkOnlyBalanceInLocalCurrency.Checked, (bool)ChkCostCentermandatory.Checked, objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, (bool)chkEmployeeMandatory.Checked,(Session["FI_ACC_MGeneralLedgerAccount_CompanyConfiguration_OpeningBalance_DataSet"] as DataSet));

                            Sql_MyDataSet = null;

                            //$$$ If update into database is sucessful
                            if (varError_Number == 0)
                            {
                                //$$$ If insert into dataset is sucessful
                                if (Update_Into_DataSet())
                                {
                                    Set_Control_Value_From_DataSet();
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                }
                                //$$$ If update into dataset is not sucessful
                                else
                                {
                                    Clear_Page_Control(false);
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
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGeneralLedgerAccountCode);
                            }
                        }
                        //$$$ If Screen is in insert mode then inseert record
                        else
                        {
                            //*** Screen wise changes for parameters
                            varError_Number = objWS_Finance.FI_ACC_MGeneralLedgerAccount_CompanyConfiguration_Insert(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_Company_Configuration, Convert.ToInt32(hdfGeneralLedgerAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGeneralLedgerAccountID.Value), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
                                Convert.ToByte(cmbAccountCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAccountCurrency.SelectedValue), (bool)chkBlockForPosting.Checked,
                                (bool)chkOnlyBalanceInLocalCurrency.Checked, (bool)ChkCostCentermandatory.Checked, objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, (bool)chkEmployeeMandatory.Checked,(Session["FI_ACC_MGeneralLedgerAccount_CompanyConfiguration_OpeningBalance_DataSet"] as DataSet));

                            //$$$ If insert into database is sucessful
                            if (varError_Number == 0)
                            {
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                                Search_OnChange(Convert.ToInt32(hdfGeneralLedgerAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGeneralLedgerAccountID.Value), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value));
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
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                                }
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGeneralLedgerAccountCode);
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
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                        }
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGeneralLedgerAccountCode);
                    }
                    finally
                    {
                        objWS_Finance = null;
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
                    objWS_Finance = new WS_DentaSoft.WS_Finance();
                    int varError_Number = 0;
                    DataSet Sql_MyDataSet = new DataSet();
                    try
                    {
                        Sql_MyDataSet = (DataSet)Session["FI_ACC_MGeneralLedgerAccount_CompanyConfiguration_DataSet"];

                        pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                        int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows.Count;

                        int varDeletedGeneralLedgerAccountID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["GeneralLedgerAccountID"];
                        int varDeletedCompanyID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["CompanyID"];

                        //$$$ If delete from dataset is successful
                        if (Delete_From_DataSet(Sql_MyDataSet))
                        {
                            //*** Screen wise changes for parameter
                            varError_Number = objWS_Finance.FI_ACC_MGeneralLedgerAccount_CompanyConfiguration_Delete(varDeletedGeneralLedgerAccountID, varDeletedCompanyID);

                            //$$$ If delete from database is successful
                            if (varError_Number == 0)
                            {
                                Sql_MyDataSet.AcceptChanges();
                                Session["FI_ACC_MGeneralLedgerAccount_CompanyConfiguration_DataSet"] = Sql_MyDataSet;

                                //$$$ If only one record was present and that was deleted suceessfully.
                                if ((varTotalCount == 1) && (pvarDataSet_RowCounter == BL_Common.Common.Const_On_First_Record))
                                {
                                    Clear_Page_Control(false);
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
                                    Set_Operation_Button();

                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                                }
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
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGeneralLedgerAccountCode);
                            }
                        }
                        //$$$ If delete from dataset is not successful
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGeneralLedgerAccountCode);
                        }
                    }
                    catch
                    {
                        Sql_MyDataSet.RejectChanges();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGeneralLedgerAccountCode);
                    }
                    finally
                    {
                        objWS_Finance = null;
                        Sql_MyDataSet = null;
                    }
                }
            }
        }

        protected void Search_OnChange(int varGeneralLedgerAccountID, int varCompanyID)
        {
            objWS_Finance = new WS_DentaSoft.WS_Finance();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {

                //*** Screen wise changes for parameter
                SearchResult = objWS_Finance.FI_ACC_MGeneralLedgerAccount_CompanyConfiguration_Search(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_Company_Configuration, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, varGeneralLedgerAccountID, varCompanyID, out Sql_MyDataSet, out SQL_MyDataAdapter);

                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["FI_ACC_MGeneralLedgerAccount_CompanyConfiguration_DataSet"] = Sql_MyDataSet;
                    Session["FI_ACC_MGeneralLedgerAccount_CompanyConfiguration_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    //lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    Clear_Page_Control(false);
                    Set_Operation_Button();
                    //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGeneralLedgerAccountCode);
            }
            finally
            {
                objWS_Finance = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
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
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["FI_ACC_MGeneralLedgerAccount_CompanyConfiguration_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["FI_ACC_MGeneralLedgerAccount_CompanyConfiguration_OpeningBalance_DataSet"] = Sql_MyDataSet;

                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control(false);
                        Set_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    }
                }
                //$$$ If Screen in insert mode
                else
                {
                    Clear_Page_Control(false);
                    Set_Operation_Button();
                }

            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGeneralLedgerAccountCode);
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }

        }
        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control(true);
                Set_Operation_Button();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGeneralLedgerAccountCode);
            }
        }

        #region Code for Grid

        protected void grdOpeningBalance_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdOpeningBalance.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdOpeningBalance, (Session["FI_ACC_MGeneralLedgerAccount_CompanyConfiguration_OpeningBalance_DataSet"] as DataSet).Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration], pconst_grdOpeningBalance_Edit, pconst_grdOpeningBalance_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }

        protected void grdOpeningBalance_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdOpeningBalance.DataSource = (DataSet)Session["FI_ACC_MGeneralLedgerAccount_CompanyConfiguration_OpeningBalance_DataSet"];
            }
        }

        protected void grdOpeningBalance_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdOpeningBalance, e, BL_Common.Common.Enum_SoftwareComponent.Finance);
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdOpeningBalance, e);
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                if (grdOpeningBalance.MasterTableView.IsItemInserted == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdOpeningBalance_Currency].Controls[0] as RadComboBox).SelectedValue = Convert.ToString(objLogin_Information.LocalCurrencyID);
                }
                //(item[pconst_grdOpeningBalance_Currency].Controls[0] as RadComboBox).Enabled = false;
            }
        }

        protected void grdOpeningBalance_ItemCommand(object source, GridCommandEventArgs e)
        {

            if ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == RadGrid.DeleteCommandName))
            {
                if ((grdOpeningBalance.Items[e.Item.ItemIndex][pconst_grdOpeningBalance_OpeningBalanceID].Text != BL_Common.Common.Const_Zero_Value_In_String_DataType) && (grdOpeningBalance.Items[e.Item.ItemIndex][pconst_grdOpeningBalance_OpeningBalanceID].Text != pconst_grdBlankSpace)
                         && ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == RadGrid.DeleteCommandName)))
                {
                    e.Canceled = true;
                    ajxmngr.Alert("Edit Not Allowed.");
                    return;
                }
            }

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
                Session["FI_ACC_MGeneralLedgerAccount_CompanyConfiguration_OpeningBalance_DataSet"] = null;
                Session["FI_ACC_MGeneralLedgerAccount_CompanyConfiguration_OpeningBalance_DataSet"] = (Session["FI_ACC_MGeneralLedgerAccount_CompanyConfiguration_OpeningBalance_DataSet_Original"] as DataSet).Copy();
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
                    //objWS_Finance = new WS_DentaSoft.WS_Finance();
                    //if (objWS_Finance.FI_ACC_MGeneralLedgerAccount_CompanyConfiguration_Check_GeneralLedgerAccount_Company_Mapped(Convert.ToInt32(hdfGeneralLedgerAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGeneralLedgerAccountID.Value), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value)) == true)
                    //{
                    //    ajxmngr.Alert((Session["Fi_Acc_MGeneralLedgerAccount_CompanyConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                    //    e.Canceled = true;
                    //}

                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    //objWS_Finance = new WS_DentaSoft.WS_Finance();
                    //if (objWS_Finance.FI_ACC_MGeneralLedgerAccount_CompanyConfiguration_Check_GeneralLedgerAccount_Company_Mapped(Convert.ToInt32(hdfGeneralLedgerAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGeneralLedgerAccountID.Value), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value)) == true)
                    //{
                    //    ajxmngr.Alert((Session["Fi_Acc_MGeneralLedgerAccount_CompanyConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                    //    e.Canceled = true;
                    //}
                    if (grdOpeningBalance.EditItems.Count != 0 || grdOpeningBalance.MasterTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    Check_For_Grid_New_Row(e);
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
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_ACC_MGeneralLedgerAccount_CompanyConfiguration_OpeningBalance_DataSet"];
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
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false) ///New added @@@@@@@@
                        {///New added @@@@@@@@
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                DataSet_Row[pconst_grdOpeningBalance_Delete] = false;
                                DataSet_Row[pconst_grdOpeningBalance_OpeningBalanceID] = 0;
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                                Session["FI_ACC_MGeneralLedgerAccount_CompanyConfiguration_OpeningBalance_DataSet"] = SQL_MyDataSet_Detail_Information;
                                grdOpeningBalance.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdOpeningBalance_Edit] = true;
                                Session["FI_ACC_MGeneralLedgerAccount_CompanyConfiguration_OpeningBalance_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                        }///New added @@@@@@@@
                    }
                }
                else
                {
                    objWS_Finance = new WS_DentaSoft.WS_Finance();
                    if (objWS_Finance.FI_ACC_MGeneralLedgerAccount_CompanyConfiguration_Check_GeneralLedgerAccount_Company_Mapped(Convert.ToInt32(hdfGeneralLedgerAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGeneralLedgerAccountID.Value), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value)) == true)
                    {
                        ajxmngr.Alert((Session["Fi_Acc_MGeneralLedgerAccount_CompanyConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                        e.Canceled = true;
                    }
                    if (e.Canceled == false)
                    {
                        SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_ACC_MGeneralLedgerAccount_CompanyConfiguration_OpeningBalance_DataSet"];
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdOpeningBalance_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdOpeningBalance_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdOpeningBalance_Delete].ToString()));
                        Session["FI_ACC_MGeneralLedgerAccount_CompanyConfiguration_OpeningBalance_DataSet"] = SQL_MyDataSet_Detail_Information;
                    }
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
            try
            {
                if (varColumnUniqueName == pconst_grdOpeningBalance_Currency)
                {
                    ajxmngr.Alert((Session["Fi_Acc_MGeneralLedgerAccount_CompanyConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdOpeningBalance, varItemIndex, pconst_grdOpeningBalance_Currency);
                }
                else if (varColumnUniqueName == pconst_grdOpeningBalance_Balance)
                {
                    ajxmngr.Alert((Session["Fi_Acc_MGeneralLedgerAccount_CompanyConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdOpeningBalance, varItemIndex, pconst_grdOpeningBalance_Balance);
                }
                else if (varColumnUniqueName == pconst_grdOpeningBalance_DRCR)
                {
                    ajxmngr.Alert((Session["Fi_Acc_MGeneralLedgerAccount_CompanyConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdOpeningBalance, varItemIndex, pconst_grdOpeningBalance_DRCR);
                }
                else if (varColumnUniqueName == pconst_grdOpeningBalance_Openingdate)
                {
                    ajxmngr.Alert("Please Select Date.");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdOpeningBalance, varItemIndex, pconst_grdOpeningBalance_Openingdate);
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        protected void imgbtnGeneralLedgerAccountCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtGeneralLedgerAccountCode_TextChanged(sender, e);
        }

        protected void imgbtnCompanyCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCompanyCode_TextChanged(sender, e);
        }

        protected void txtGeneralLedgerAccountCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow = null;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, txtGeneralLedgerAccountCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGeneralLedgerAccountCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfChartOfAccountID.Value == "" ? "0" : hdfChartOfAccountID.Value), 0, "", txtGeneralLedgerAccountCode.Text.Trim(), "", 0, 0, "", true, 0);
            hdfGeneralLedgerAccountID.Value = My_DataRow["ID"].ToString();
            txtGeneralLedgerAccountCode.Text = My_DataRow["Code"].ToString();
            txtGeneralLedgerAccount.Text = My_DataRow["Description"].ToString();
            hdfChartOfAccountID.Value = My_DataRow["ChartofAccountID"].ToString();

            ViewState["ImageButtonClicked"] = false;

            if (hdfGeneralLedgerAccountID.Value != ViewState["GeneralLedgerAccountID"].ToString())
            {
                txtCompanyCode.Text = "";
                txtCompany.Text = "";
                hdfCompanyID.Value = "";
            }

            if (hdfGeneralLedgerAccountID.Value != "")
            {
                if (hdfCompanyID.Value != "")
                {
                    Search_OnChange(Convert.ToInt32((hdfGeneralLedgerAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGeneralLedgerAccountID.Value)), Convert.ToInt32((hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value)));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGeneralLedgerAccountCode);
            }

        }

        protected void txtCompanyCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (Convert.ToInt32(hdfGeneralLedgerAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGeneralLedgerAccountID.Value) != 0)
            {
                DataRow My_DataRow = null;
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanyCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCompanyCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, "", txtCompanyCode.Text.Trim(), 0, Convert.ToInt32(hdfChartOfAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartOfAccountID.Value), 0, 0, objLogin_Information.LoginUserID, 0, true);

                hdfCompanyID.Value = My_DataRow["ID"].ToString();
                txtCompanyCode.Text = My_DataRow["Code"].ToString();
                txtCompany.Text = My_DataRow["Description"].ToString();
                cmbAccountCurrency.SelectedValue = My_DataRow["CurrencyID"].ToString();
                ViewState["ImageButtonClicked"] = false;

                if (hdfCompanyID.Value != "")
                {
                    Search_OnChange(Convert.ToInt32((hdfGeneralLedgerAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGeneralLedgerAccountID.Value)), Convert.ToInt32((hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value)));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                }
            }
            else
            {
                ajxmngr.Alert((Session["Fi_Acc_MGeneralLedgerAccount_CompanyConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGeneralLedgerAccountCode);
            }
        }

        protected void dtsCreditDebit_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dtsCreditDebit, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_creditdebit);
        }

        protected void dtsCurrency_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dtsCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency);
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });

            switch (Convert.ToInt16(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                    {
                        BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_Company_Configuration);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount:
                                    {
                                        if (varSearchComponent[2].ToString() == txtGeneralLedgerAccountCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfGeneralLedgerAccountID);
                                            varControlArrayList.Add(txtGeneralLedgerAccountCode);
                                            varControlArrayList.Add(txtGeneralLedgerAccount);
                                            varControlArrayList.Add(hdfChartOfAccountID);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);

                                            if (hdfGeneralLedgerAccountID.Value != ViewState["GeneralLedgerAccountID"].ToString())
                                            {
                                                txtCompanyCode.Text = "";
                                                txtCompany.Text = "";
                                                hdfCompanyID.Value = "";
                                            }

                                            if (hdfGeneralLedgerAccountID.Value != "")
                                            {
                                                if (hdfCompanyID.Value != "")
                                                {
                                                    Search_OnChange(Convert.ToInt32((hdfGeneralLedgerAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGeneralLedgerAccountID.Value)), Convert.ToInt32((hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value)));
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                                                }
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGeneralLedgerAccountCode);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCompanyCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCompanyID);
                                            varControlArrayList.Add(txtCompanyCode);
                                            varControlArrayList.Add(txtCompany);
                                            varControlArrayList.Add(cmbAccountCurrency);
                                            varControlArrayList.Add(hdfChartOfAccountID);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);

                                            if (hdfCompanyID.Value != "" && hdfGeneralLedgerAccountID.Value != "")
                                            {
                                                Search_OnChange(Convert.ToInt32((hdfGeneralLedgerAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGeneralLedgerAccountID.Value)), Convert.ToInt32((hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value)));
                                            }
                                            else if (hdfCompanyID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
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
        protected void Check_For_Grid_New_Row(GridCommandEventArgs e)
        {
            int varDeleteCount = 0;
            for (int i = 0; i < (Session["FI_ACC_MGeneralLedgerAccount_CompanyConfiguration_OpeningBalance_DataSet"] as DataSet).Tables[0].Rows.Count; i++)
            {
                if (Convert.ToBoolean((Session["FI_ACC_MGeneralLedgerAccount_CompanyConfiguration_OpeningBalance_DataSet"] as DataSet).Tables[0].Rows[i][pconst_grdOpeningBalance_Delete]) == true)
                {
                    varDeleteCount++;
                }
            }
            if (grdOpeningBalance.Items.Count - varDeleteCount == 2)
            {
                e.Canceled = true;
                ajxmngr.Alert("Only Two Record Allowed In Grid.");
            }
        }
    }
}
