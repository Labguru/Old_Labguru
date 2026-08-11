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

namespace DentaSoft.SalesDistribution
{
    public partial class pg_sd_MCommissionGroup : System.Web.UI.Page
    {
        //*** Replace SD_MCommissionGroup With the your table name
        //*** Replace WS_SalesDistribution With Your Module Name 
        //*** Add Form related Message In Table.

        #region Varibles_Declaration

        const byte pconstDataSet_Table_SD_MCommissionGroup = 0;
        const byte pconstDataSet_Table_SD_MCommissionGroupDetail = 0;

        //*** Changes required if module is different
        WS_MetaCube.WS_SalesDistribution objWS_SalesDistribution;

        int pvarDataSet_RowCounter;

        //const string pconst_grdAccountDefinationInformation_Edit = "Edit";
        //const string pconst_grdAccountDefinationInformation_Delete = "Delete";
        //const string pconst_grdAccountDefinationInformation_CommissionAcountDefinationID = "CommissionAcountDefinationID";
        //const string pconst_grdAccountDefinationInformation_CommissionGroupID = "CommissionGroupID";
        //const string pconst_grdAccountDefinationInformation_ChartOfAccountID = "ChartOfAccountID#";
        //const string pconst_grdAccountDefinationInformation_ChartOfAccountCode = "ChartOfAccountCode@";
        //const string pconst_grdAccountDefinationInformation_ChartOfAccount = "ChartOfAccount$";
        //const string pconst_grdAccountDefinationInformation_Currency = "CurrencyID#";
        //const string pconst_grdAccountDefinationInformation_GeneralLedgerAccountID = "GeneralLedgerAccountID#";
        //const string pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode = "GeneralLedgerAccountCode";
        //const string pconst_grdAccountDefinationInformation_GeneralLedgerAccount = "GeneralLedgerAccount";
        //const string pconst_grdAccountDefinationInformation_Createdby = "Createdby";
        //const string pconst_grdAccountDefinationInformation_CreationDate = "CreationDate";
        //const string pconst_grdAccountDefinationInformation_ModifyBy = "ModifyBy";
        //const string pconst_grdAccountDefinationInformation_ModificationDate = "ModificationDate";

        //const int pconst_grdAccountDefinationInformation_ColIndex_Edit = 0;
        //const int pconst_grdAccountDefinationInformation_ColIndex_Delete = 1;
        //const int pconst_grdAccountDefinationInformation_ColIndex_CommissionAcountDefinationID = 2;
        //const int pconst_grdAccountDefinationInformation_ColIndex_CommissionGroupID = 3;
        //const int pconst_grdAccountDefinationInformation_ColIndex_ChartOfAccountID = 4;
        //const int pconst_grdAccountDefinationInformation_ColIndex_ChartOfAccountCode = 5;
        //const int pconst_grdAccountDefinationInformation_ColIndex_ChartOfAccount = 6;
        //const int pconst_grdAccountDefinationInformation_ColIndex_Currency = 7;
        //const int pconst_grdAccountDefinationInformation_ColIndex_GeneralLedgerAccountID = 9;
        //const int pconst_grdAccountDefinationInformation_ColIndex_GeneralLedgerAccountCode = 10;
        //const int pconst_grdAccountDefinationInformation_ColIndex_GeneralLedgerAccount = 11;
        //const int pconst_grdAccountDefinationInformation_ColIndex_Createdby = 12;
        //const int pconst_grdAccountDefinationInformation_ColIndex_CreationDate = 13;
        //const int pconst_grdAccountDefinationInformation_ColIndex_ModifyBy = 14;
        //const int pconst_grdAccountDefinationInformation_ColIndex_ModificationDate = 15;

        const string pconst_grdCommissionAssigned_Edit = "Edit";
        const string pconst_grdCommissionAssigned_Delete = "Delete";
        const string pconst_grdCommissionAssigned_CommissionAssignID = "CommissionAssignID";
        const string pconst_grdCommissionAssigned_CommissionGroupID = "CommissionGroupID";
        const string pconst_grdCommissionAssigned_PercentageOfCommission = "PercentageOfCommission#";
        const string pconst_grdCommissionAssigned_BeforeDueDays = "BeforeDueDays";
        const string pconst_grdCommissionAssigned_AfterDueDays = "AfterDueDays";
        const string pconst_grdCommissionAssigned_Createdby = "Createdby";
        const string pconst_grdCommissionAssigned_CreationDate = "CreationDate";
        const string pconst_grdCommissionAssigned_ModifyBy = "ModifyBy";
        const string pconst_grdCommissionAssigned_ModificationDate = "ModificationDate";

        const int pconst_grdCommissionAssigned_ColIndex_Edit = 0;
        const int pconst_grdCommissionAssigned_ColIndex_Delete = 1;
        const int pconst_grdCommissionAssigned_ColIndex_CommissionAssignID = 2;
        const int pconst_grdCommissionAssigned_ColIndex_CommissionGroupID = 3;
        const int pconst_grdCommissionAssigned_ColIndex_PercentageOfCommission = 4;
        const int pconst_grdCommissionAssigned_ColIndex_BeforeDueDays = 5;
        const int pconst_grdCommissionAssigned_ColIndex_AfterDueDays = 6;
        const int pconst_grdCommissionAssigned_ColIndex_Createdby = 7;
        const int pconst_grdCommissionAssigned_ColIndex_CreationDate = 8;
        const int pconst_grdCommissionAssigned_ColIndex_ModifyBy = 9;
        const int pconst_grdCommissionAssigned_ColIndex_ModificationDate = 10;

        ///Grid New Code

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvCode.ErrorMessage = (ViewState["SD_MCommissionGroup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvDescription.ErrorMessage = (ViewState["SD_MCommissionGroup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvStatusID.ErrorMessage = (ViewState["SD_MCommissionGroup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString();
                rqfvCommissionDependancy.ErrorMessage = (ViewState["SD_MCommissionGroup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                //rqfvFlatCommissionAmount.ErrorMessage = (ViewState["SD_MCommissionGroup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                //rqfvCommissionInPercent.ErrorMessage = (ViewState["SD_MCommissionGroup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                rqfvNewEffectiveFrom.ErrorMessage = (ViewState["SD_MCommissionGroup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString();
                rqfvCommissionType.ErrorMessage = (ViewState["SD_MCommissionGroup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString();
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
                BL_Common.Form_Common_Method.Set_Navigate_Button((ViewState["SD_MCommissionGroup_DataSet"] == null ? null : (ViewState["SD_MCommissionGroup_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCommissionGroup]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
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
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["SD_MCommissionGroup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["SD_MCommissionGroup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                Set_Navigate_Button();
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton, (ViewState["SD_MCommissionGroup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (bool)ViewState["ScreenInEditMode"], cmbStatus, Convert.ToByte(ViewState["StatusID"]));
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                //bool varOutputState = true;
                if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Delete)
                {
                    if (Convert.ToByte(ViewState["StatusID"]) != Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh))
                    {
                        ////rdTabStripCommissionInformation.SelectedIndex = 0;
                        ////rdMulPageCommissionInformation.SelectedIndex = 0;
                        ajxmngr.Alert((ViewState["SD_MCommissionGroup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    if (Convert.ToBoolean((ViewState["SD_MCommissionGroup_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCommissionGroup].Rows[(int)ViewState["DataSet_RowCounter"]]["Deactivate"]) == true)
                    {
                        ////rdTabStripCommissionInformation.SelectedIndex = 0;
                        ////rdMulPageCommissionInformation.SelectedIndex = 0;
                        ajxmngr.Alert((ViewState["SD_MCommissionGroup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkDeactivate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                else
                {
                    //if (optbtnFlatCommissionAmount.Checked == true)
                    //{
                    //    if (Convert.ToDecimal(txtFlatCommissionAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtFlatCommissionAmount.Text) == 0)
                    //    {
                    //        ////rdTabStripCommissionInformation.SelectedIndex = 0;
                    //        ////rdMulPageCommissionInformation.SelectedIndex = 0;
                    //        ajxmngr.Alert((ViewState["SD_MCommissionGroup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                    //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtFlatCommissionAmount);
                    //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //    }
                    //}
                    //else
                    //{
                    //    if (Convert.ToDecimal(txtCommissionInPercent.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtCommissionInPercent.Text) == 0)
                    //    {
                    //        ////rdTabStripCommissionInformation.SelectedIndex = 0;
                    //        ////rdMulPageCommissionInformation.SelectedIndex = 0;
                    //        ajxmngr.Alert((ViewState["SD_MCommissionGroup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                    //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCommissionInPercent);
                    //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //    }
                    //}

                    //if ((bool)ViewState["ScreenInEditMode"] == true)
                    //{
                    //    if (chkCommissionOfCollectionDaysWithReferenceToDueDate.Checked != Convert.ToBoolean(ViewState["CommissionOfCollectionDaysWithReferenceToDueDate"]))
                    //    {
                    //        ViewState["UpdateReferenceData"] = true;
                    //    }
                    //    else
                    //    {
                    //        ViewState["UpdateReferenceData"] = false;
                    //    }
                    //}

                    if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], false, (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndActivate ? true : false), (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["SD_MCommissionGroup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        ////rdTabStripCommissionInformation.SelectedIndex = 0;
                        ////rdMulPageCommissionInformation.SelectedIndex = 0;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (txtEffectiveFrom.Text != "")
                    {
                        if (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpNewEffectiveFromDate.SelectedDate.ToString())).Date < Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEffectiveFrom.Text)).Date)
                        {
                            ajxmngr.Alert((ViewState["SD_MCommissionGroup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                            ////rdTabStripCommissionInformation.SelectedIndex = 0;
                            ////rdMulPageCommissionInformation.SelectedIndex = 0;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpNewEffectiveFromDate);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }

                    if (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, dtpNewEffectiveFromDate.SelectedDate.ToString())).ToShortDateString() != objLogin_Information.ServerDate.ToShortDateString())
                    {
                        ajxmngr.Alert((ViewState["SD_MCommissionGroup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString());
                        ////rdTabStripCommissionInformation.SelectedIndex = 0;
                        ////rdMulPageCommissionInformation.SelectedIndex = 0;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpNewEffectiveFromDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if ((enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save && cmbStatus.SelectedValue == Convert.ToString((byte)BL_Common.Common.Enum_Common_Status.Activate)) || enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndActivate)
                    {
                        if (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, dtpNewEffectiveFromDate.SelectedDate.ToString())).ToShortDateString() != objLogin_Information.ServerDate.ToShortDateString())
                        {
                            ajxmngr.Alert((ViewState["SD_MCommissionGroup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString());
                            ////rdTabStripCommissionInformation.SelectedIndex = 0;
                            ////rdMulPageCommissionInformation.SelectedIndex = 0;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpNewEffectiveFromDate);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            if (((bool)(ViewState["SD_MCommissionGroup_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCommissionGroup].Rows[(int)ViewState["DataSet_RowCounter"]]["Deactivate"] == true && chkDeactivate.Checked == true) || ((bool)(ViewState["SD_MCommissionGroup_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCommissionGroup].Rows[(int)ViewState["DataSet_RowCounter"]]["Deactivate"] == false && chkDeactivate.Checked == false))
                            {
                                //if (cmbVersionno.Items.Count > 0)
                                //{
                                //    if (BL_Common.Form_Common_Method.Check_EffectiveFrom_Clash((short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCommissionGroup, Convert.ToDateTime(dtpNewEffectiveFromDate.SelectedDate.ToString()), Convert.ToInt32(hdfParentCommissionGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentCommissionGroupID.Value), out varOutputState) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                //    {
                                //        if (varOutputState == true)
                                //        {
                                //            ajxmngr.Alert((ViewState["SD_MCommissionGroup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString());
                                //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpNewEffectiveFromDate);
                                //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                //        }
                                //        else
                                //        {
                                //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                                //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                                //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                //        }
                                //    }
                                //}
                            }
                            else
                            {
                                if (Convert.ToBoolean((ViewState["SD_MCommissionGroup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Update]["Hasprivilege"]) == true)
                                {
                                    if (Check_For_Change() == true || (bool)ViewState["Detail_Info_Changed"] == true)
                                    {
                                        ajxmngr.Alert((ViewState["SD_MCommissionGroup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                                        ////rdTabStripCommissionInformation.SelectedIndex = 0;
                                        ////rdMulPageCommissionInformation.SelectedIndex = 0;
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Privilege_Fail_Update]["Description"].ToString());
                                    ////rdTabStripCommissionInformation.SelectedIndex = 0;
                                    ////rdMulPageCommissionInformation.SelectedIndex = 0;
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }
                        }
                    }

                    if (chkCommissionOfCollectionDaysWithReferenceToDueDate.Checked == true && chkCommissionOfCollectionDaysWithReferenceToDueDate.Enabled == true)
                    {
                        if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdCommissionAssigned, false) == false)
                        {
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                        if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["SD_MCommissionGroup_Detail_CommissionAssigned"] as DataSet).Tables[0], pconst_grdCommissionAssigned_PercentageOfCommission, pconst_grdCommissionAssigned_Delete, false) == false)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCommissionAssigned);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                        if ((enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save && cmbStatus.SelectedValue == Convert.ToString((byte)BL_Common.Common.Enum_Common_Status.Activate)) || enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndActivate)
                        {
                            if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdCommissionAssigned, (ViewState["SD_MCommissionGroup_Detail_CommissionAssigned"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdCommissionAssigned_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdCommissionAssigned_ColIndex_BeforeDueDays, pconst_grdCommissionAssigned_ColIndex_AfterDueDays) == false)
                            {
                                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                                ////rdTabStripCommissionInformation.SelectedIndex = 0;
                                ////rdMulPageCommissionInformation.SelectedIndex = 0;
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCommissionAssigned);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }

                        //if ((grdCommissionAssigned.EditItems.Count != 0) || (grdCommissionAssigned.MasterTableView.IsItemInserted == true))
                        //{
                        //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                        //    ////rdTabStripCommissionInformation.SelectedIndex = 0;
                        //    ////rdMulPageCommissionInformation.SelectedIndex = 0;
                        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCommissionAssigned);
                        //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //}


                    }

                    if (ViewState["SD_MCommissionGroup_Detail_CommissionAssigned"] != null)
                    {
                        if (((ViewState["SD_MCommissionGroup_Detail_CommissionAssigned"] as DataSet).Tables[0].Rows.Count > 0) && (chkCommissionOfCollectionDaysWithReferenceToDueDate.Checked == false))
                        {
                            ajxmngr.Alert((ViewState["SD_MCommissionGroup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkCommissionOfCollectionDaysWithReferenceToDueDate);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }

                    //if ((grdAccountDefinationInformation.EditItems.Count != 0) || (grdAccountDefinationInformation.MasterTableView.IsItemInserted == true))
                    //{
                    //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    //    //rdTabStripCommissionInformation.SelectedIndex = 1;
                    //    //rdMulPageCommissionInformation.SelectedIndex = 1;
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAccountDefinationInformation);
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //}
                    //if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["SD_MCommissionGroup_Detail_AccountDefination"] as DataSet).Tables[0], pconst_grdAccountDefinationInformation_ChartOfAccountID, pconst_grdAccountDefinationInformation_Delete, false) == false)
                    //{
                    //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    //    //rdTabStripCommissionInformation.SelectedIndex = 1;
                    //    //rdMulPageCommissionInformation.SelectedIndex = 1;
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAccountDefinationInformation);
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //}

                    //if ((enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save && cmbStatus.SelectedValue == Convert.ToString((byte)BL_Common.Common.Enum_Common_Status.Activate)) || enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndActivate)
                    //{
                    //    if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(grdItemInformation, (ViewState["SD_MCommissionGroup_Detail_AccountDefination"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdAccountDefinationInformation_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdAccountDefinationInformation_ColIndex_ChartOfAccountID, pconst_grdAccountDefinationInformation_ColIndex_Currency) == false)
                    //    {
                    //        //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                    //        //rdTabStripCommissionInformation.SelectedIndex = 1;
                    //        //rdMulPageCommissionInformation.SelectedIndex = 1;
                    //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAccountDefinationInformation);
                    //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //    }
                    //}

                    DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCommissionGroup)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCommissionGroup)] as DataSet);
                    if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCommissionGroup), Convert.ToInt32(hdfParentCommissionGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentCommissionGroupID.Value), 0, (short)BL_Common.Common.Enum_SituationID.I18nParent_Description) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCommissionGroup)] = SQL_MyDataSet_MultiLanguage_Information;
                }

                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                objLogin_Information = null;
            }
        }

        #endregion

        #region Search_Detail_Information//Grid New Code
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_CommissionAssigned(int varCommissionGroupID, bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdCommissionAssigned);


                if (varFromPageLoad == true && varCommissionGroupID == 0)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdCommissionAssigned);
                    ViewState["SD_MCommissionGroup_Detail_CommissionAssigned"] = SQL_MyDataSet_Detail_Information;
                }
                if (varFromPageLoad == false && varCommissionGroupID == 0)
                {
                    (ViewState["SD_MCommissionGroup_Detail_CommissionAssigned"] as DataSet).Tables[0].Rows.Clear();
                    ViewState["SD_MCommissionGroup_Detail_CommissionAssigned_Original"] = (ViewState["SD_MCommissionGroup_Detail_CommissionAssigned"] as DataSet).Copy();
                }
                else
                {
                    objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_SalesDistribution.SD_MCommissionGroup_Search_Detail_Information_CommissionAssign(varCommissionGroupID);
                    ViewState["SD_MCommissionGroup_Detail_CommissionAssigned"] = SQL_MyDataSet_Detail_Information;
                    ViewState["SD_MCommissionGroup_Detail_CommissionAssigned_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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
        private void Set_Grid_Value_From_DataSet_CommissionAssigned(int varCommissionGroupID, bool varFromPageLoad)
        {
            try
            {
                if (Search_Detail_Information_CommissionAssigned(varCommissionGroupID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdCommissionAssigned.DataSource = (DataSet)ViewState["SD_MCommissionGroup_Detail_CommissionAssigned"];
                    grdCommissionAssigned.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }
        #endregion

        #region Set_Version_Combo

        private void Set_Version_Combo(byte varVersionno)
        {
            cmbVersionno.Items.Clear();
            for (int i = Convert.ToByte(varVersionno); i >= 0; i--)
            {
                if (varVersionno == 0)
                {
                    cmbVersionno.Items.Clear();
                }
                else if (i == 0)
                {
                    cmbVersionno.Items.Add(new RadComboBoxItem("" + BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Common.Const_Zero_Value_In_String_DataType), BL_Common.Common.Const_Zero_Value_In_String_DataType));
                }
                else
                {
                    cmbVersionno.Items.Add(new RadComboBoxItem("" + BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, i.ToString()), "" + i));
                }
            }
            cmbVersionno.SelectedValue = varVersionno.ToString();
            ViewState["RecordWise_Max_Versionno"] = cmbVersionno.SelectedValue;
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet(DataSet Sql_MyDataSet, int varRowCounter, bool varIsRecordWise_Max_Versionno)
        {
            try
            {
                pvarDataSet_RowCounter = varRowCounter;
                //*** Screen wise changes

                ViewState["CommissionGroupID"] = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCommissionGroup].Rows[pvarDataSet_RowCounter]["CommissionGroupID"];
                txtCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCommissionGroup].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                txtDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCommissionGroup].Rows[pvarDataSet_RowCounter]["Description"].ToString();
                hdfParentCommissionGroupID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCommissionGroup].Rows[pvarDataSet_RowCounter]["ParentCommissionGroupID"].ToString();

                cmbVersionno.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCommissionGroup].Rows[pvarDataSet_RowCounter]["VersionNo"].ToString();

                cmbStatus.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCommissionGroup].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;

                chkDeactivate.Checked = (bool)(Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCommissionGroup].Rows[pvarDataSet_RowCounter]["Deactivate"]);

                //optbtnCommissionInPercent.Checked = (bool)Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCommissionGroup].Rows[pvarDataSet_RowCounter]["IsCommissionOnPercentage"];

                ViewState["Detail_Info_Changed"] = false;
                ViewState["UpdateReferenceData"] = false;

                //if (optbtnCommissionInPercent.Checked == true)
                //{
                //    optbtnFlatCommissionAmount.Checked = false;
                //    optbtnFlatCommissionAmount.Font.Bold = false;
                //    txtFlatCommissionAmount.ReadOnly = true;
                //rqfvFlatCommissionAmount.Enabled = false;
                //txtFlatCommissionAmount.Text = "";

                //optbtnCommissionInPercent.Font.Bold = true;
                //rqfvCommissionInPercent.Enabled = true;
                //txtCommissionInPercent.ReadOnly = false;
                //cmbCommissionDependancy.Enabled = true;
                //txtCommissionInPercent.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCommissionGroup].Rows[pvarDataSet_RowCounter]["CommissionPercentage"].ToString();
                //}
                //else
                //{
                //optbtnFlatCommissionAmount.Checked = true;
                //optbtnFlatCommissionAmount.Font.Bold = true;
                //txtFlatCommissionAmount.ReadOnly = false;
                //rqfvFlatCommissionAmount.Enabled = true;
                //txtFlatCommissionAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCommissionGroup].Rows[pvarDataSet_RowCounter]["FlatCommissionAmount"].ToString();

                //optbtnCommissionInPercent.Font.Bold = false;
                
                //rqfvCommissionInPercent.Enabled = false;
                
                //txtCommissionInPercent.ReadOnly = true;
                //cmbCommissionDependancy.Enabled = false;
                //txtCommissionInPercent.Text = "";
                //cmbCommissionDependancy.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                //}
                cmbCommissionDependancy.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCommissionGroup].Rows[pvarDataSet_RowCounter]["CommissionDependancyID"].ToString();
                cmbCommissionType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCommissionGroup].Rows[pvarDataSet_RowCounter]["CommissionTypeID"].ToString();
                cmbCommissionDependancy.Enabled = false;
                cmbCommissionType.Enabled = false;

                txtEffectiveFrom.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCommissionGroup].Rows[pvarDataSet_RowCounter]["EffectiveFrom"]).ToShortDateString());
                dtpNewEffectiveFromDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCommissionGroup].Rows[pvarDataSet_RowCounter]["EffectiveFrom"]);
                //calNewEffectiveFromDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCommissionGroup].Rows[pvarDataSet_RowCounter]["EffectiveFrom"]).Date;

                optbtnCommissionOnCollection.Checked = (bool)Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCommissionGroup].Rows[pvarDataSet_RowCounter]["IsCommissionOnCollection"];

                if (optbtnCommissionOnCollection.Checked == true)
                {
                    optbtnCommissionOnSale.Checked = false;
                    chkCommissionOfCollectionDaysWithReferenceToDueDate.Enabled = true;
                    chkCommissionOfCollectionDaysWithReferenceToDueDate.Checked = Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCommissionGroup].Rows[pvarDataSet_RowCounter]["IsCommissionOfCollectionDaysWithDueDate"]);
                }
                else
                {
                    optbtnCommissionOnSale.Checked = true;
                    chkCommissionOfCollectionDaysWithReferenceToDueDate.Enabled = false;
                    chkCommissionOfCollectionDaysWithReferenceToDueDate.Checked = false;
                }
                ViewState["CommissionOfCollectionDaysWithReferenceToDueDate"] = chkCommissionOfCollectionDaysWithReferenceToDueDate.Checked;

                ////rdTabStripCommissionInformation.SelectedIndex = 0;
                ////rdMulPageCommissionInformation.SelectedIndex = 0;

                //if (chkCommissionOfCollectionDaysWithReferenceToDueDate.Checked == true)
                {
                    ViewState["Set_Edit_Delete_Column_CommissionAssigned"] = true;
                    Set_Grid_Value_From_DataSet_CommissionAssigned((int)ViewState["CommissionGroupID"], false);
                }

                if (varIsRecordWise_Max_Versionno == true)
                {
                    ViewState["RecordWise_Max_Versionno"] = cmbVersionno.SelectedValue;
                    txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, (pvarDataSet_RowCounter + 1).ToString());
                    lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCommissionGroup].Rows.Count.ToString());
                }
                CommissionType_Change();
                FlatPercentCommission_Changed();
                ViewState["Set_Edit_Delete_Column_AccountDefination"] = true;
                //Set_Grid_Value_From_DataSet_AccountDefination((int)ViewState["CommissionGroupID"], false);

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCommissionGroup)] = null;
                //Grid New Code

                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCommissionGroup].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCommissionGroup].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCommissionGroup].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCommissionGroup].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());
                lblActivatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCommissionGroup].Rows[pvarDataSet_RowCounter]["ActivatedBy"].ToString();
                lblActivationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCommissionGroup].Rows[pvarDataSet_RowCounter]["ActivationDate"].ToString());

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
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
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                Sql_MyDataSet = (DataSet)ViewState["SD_MCommissionGroup_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCommissionGroup].Rows[pvarDataSet_RowCounter]["ParentCommissionGroupID"] = Convert.ToInt32(hdfParentCommissionGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentCommissionGroupID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCommissionGroup].Rows[pvarDataSet_RowCounter]["CommissionGroupID"] = ViewState["CommissionGroupID"];
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCommissionGroup].Rows[pvarDataSet_RowCounter]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);

                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCommissionGroup].Rows[pvarDataSet_RowCounter]["Code"] = txtCode.Text.Trim();
                }

                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCommissionGroup].Rows[pvarDataSet_RowCounter]["Description"] = txtDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCommissionGroup].Rows[pvarDataSet_RowCounter]["VersionNo"] = Convert.ToByte(ViewState["RecordWise_Max_Versionno"]);
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCommissionGroup].Rows[pvarDataSet_RowCounter]["Deactivate"] = chkDeactivate.Checked;
                //Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCommissionGroup].Rows[pvarDataSet_RowCounter]["IsCommissionOnPercentage"] = optbtnCommissionInPercent.Checked;

                //if (optbtnCommissionInPercent.Checked == false)
                {
                    //Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCommissionGroup].Rows[pvarDataSet_RowCounter]["FlatCommissionAmount"] = txtFlatCommissionAmount.Text.Trim();
                    Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCommissionGroup].Rows[pvarDataSet_RowCounter]["CommissionPercentage"] = 0;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCommissionGroup].Rows[pvarDataSet_RowCounter]["CommissionDependancyID"] = 0;
                }
                //else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCommissionGroup].Rows[pvarDataSet_RowCounter]["FlatCommissionAmount"] = 0;
                    //Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCommissionGroup].Rows[pvarDataSet_RowCounter]["CommissionPercentage"] = txtCommissionInPercent.Text.Trim();
                    Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCommissionGroup].Rows[pvarDataSet_RowCounter]["CommissionDependancyID"] = cmbCommissionDependancy.SelectedValue.Trim();
                }

                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCommissionGroup].Rows[pvarDataSet_RowCounter]["EffectiveFrom"] = Convert.ToDateTime(dtpNewEffectiveFromDate.SelectedDate.ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, dtpNewEffectiveFromDate.SelectedDate.ToString())));

                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCommissionGroup].Rows[pvarDataSet_RowCounter]["IsCommissionOnCollection"] = optbtnCommissionOnCollection.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCommissionGroup].Rows[pvarDataSet_RowCounter]["IsCommissionOfCollectionDaysWithDueDate"] = chkCommissionOfCollectionDaysWithReferenceToDueDate.Checked;
                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                ViewState["SD_MCommissionGroup_DataSet"] = Sql_MyDataSet;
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCommissionGroup].Rows[pvarDataSet_RowCounter].Delete();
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

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            try
            {
                //*** Screen wise changes
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                txtCode.Text = "";
                txtDescription.Text = "";
                hdfParentCommissionGroupID.Value = "";

                cmbVersionno.SelectedValue = "";
                cmbVersionno.Items.Clear();

                cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                chkDeactivate.Checked = false;

                //optbtnCommissionInPercent.Checked = false;
                //optbtnFlatCommissionAmount.Checked = true;
                //txtFlatCommissionAmount.Text = "";
                //txtCommissionInPercent.Text = "";
                cmbCommissionDependancy.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbCommissionType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbCommissionDependancy.Enabled = true;
                cmbCommissionType.Enabled = true;
                FlatPercentCommission_Changed();
                txtEffectiveFrom.Text = "";
                dtpNewEffectiveFromDate.SelectedDate = null;
                //calNewEffectiveFromDate.SelectedDate = objLogin_Information.NullDate;

                ////rdTabStripCommissionInformation.SelectedIndex = 0;
                ////rdMulPageCommissionInformation.SelectedIndex = 0;

                optbtnCommissionOnSale.Checked = false;
                optbtnCommissionOnCollection.Checked = true;
                chkCommissionOfCollectionDaysWithReferenceToDueDate.Checked = false;
                chkCommissionOfCollectionDaysWithReferenceToDueDate.Enabled = true;

                //*** Screen wise changes

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";
                lblActivatedBy.Text = "";
                lblActivationDate.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Value_In_Controls();
                }

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                ViewState["UpdateReferenceData"] = false;
                Session["SD_MCommissionGroup_DataAdapter"] = null;
                ViewState["SD_MCommissionGroup_DataSet"] = null;

                //Grid New Code
                ViewState["Detail_Info_Changed"] = false;
                ViewState["CommissionGroupID"] = 0;
                ViewState["Set_Edit_Delete_Column_CommissionAssigned"] = true;
                ViewState["Set_Edit_Delete_Column_AccountDefination"] = true;

                //Set_Grid_Value_From_DataSet_AccountDefination((int)ViewState["CommissionGroupID"], false);
                Set_Grid_Value_From_DataSet_CommissionAssigned((int)ViewState["CommissionGroupID"], false);

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCommissionGroup)] = null;
                //Grid New Code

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

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Fill_Combo

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCommissionDependancy, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_commissiondependancy, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCommissionType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_CommissionType, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCommissionGroup), objLogin_Information.LoginLanguageID, true);
        }

        #endregion

        #region Set_Default_Value_In_Controls

        protected void Set_Default_Value_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
            txtEffectiveFrom.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, objLogin_Information.ServerDate.ToShortDateString());
            dtpNewEffectiveFromDate.SelectedDate = objLogin_Information.ServerDate;

            if (Convert.ToByte(ViewState["SoftwareComponentID"]) == Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution))
            {
                cmbCommissionType.SelectedValue = Convert.ToString(Convert.ToByte(BL_Common.Common.Auto_SD_CommissionType.Trading));
            }
            else
            {
                cmbCommissionType.SelectedValue = Convert.ToString(Convert.ToByte(BL_Common.Common.Auto_SD_CommissionType.Real_Estate));
            }
            CommissionType_Change();
        }

        #endregion

        #region Set_Component_Search_Attribute

        protected void Set_Component_Search_Attribute()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False",null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCommissionGroup, txtCode, txtCode.ID, imgbtnCode.ID, "", 0, "");
        }

        #endregion

        #region Set_MultiLanguage_Attribute
      
        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCommissionGroup) + ",'" + Convert.ToInt32(hdfParentCommissionGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentCommissionGroupID.Value) + "',0,0,true," + (byte)BL_Common.Common.Enum_SituationID.I18nParent_Description + ");", true);
        }

        #endregion

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        #region Page_Load

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_SalesDistribution.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCommissionGroup, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["SD_MCommissionGroup_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    ViewState["CommissionGroupID"] = 0;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["Search_From_TextChange"] = false;
                    ViewState["UpdateReferenceData"] = false;
                    ViewState["RecordWise_Max_Versionno"] = 0;
                    ViewState["Detail_Info_Changed"] = false;
                    ViewState["Set_Edit_Delete_Column_CommissionAssigned"] = true;
                    ViewState["StatusID"] = 0;

                    Fill_Combo();
                    Set_Validator_Error_Message();

                    ViewState["SoftwareComponentID"] = Request.QueryString["SoftwarecomponentID"].ToString();
                    Set_Default_Value_In_Controls();
                    FlatPercentCommission_Changed();
                    SaleCollectionCommission_Changed();
                    Set_Grid_Value_From_DataSet_CommissionAssigned((int)ViewState["CommissionGroupID"], true);
                    Set_Component_Search_Attribute();

                    ViewState["StatusID"] = cmbStatus.SelectedValue;
                    
                    //optbtnFlatCommissionAmount.Font.Bold = true;
                    //rqfvFlatCommissionAmount.Enabled = true;
                    //optbtnCommissionInPercent.Font.Bold = false;
                    //lblCommissionDependancy.Font.Bold = false;
                    //rqfvCommissionInPercent.Enabled = false;
                    //rqfvCommissionDependancy.Enabled = false;
                    ViewState["Set_Edit_Delete_Column_AccountDefination"] = true;


                    Set_Operation_Button();



                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdCommissionAssigned, null);

                    if (SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows.Count > 0)
                    {
                        if (((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtype"] == false) && ((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtypeIsDefault"] == false))
                        {
                            ViewState["AutomaticNumberingSystem"] = true;
                            rqfvCode.Enabled = false;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
                        }
                        else
                        {
                            ViewState["AutomaticNumberingSystem"] = false;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                        }
                    }

                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                }
                finally
                {
                    objWS_SalesDistribution = null;
                    objLogin_Information = null;
                }
            }
        }

        #endregion

        #region Insert_Record

        private int Insert_Record(bool varFromAmendment, bool varFromAuthorized, out int varCommissionGroupID)
        {
            objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            varCommissionGroupID = 0;
            string varCommissionGroupCode = "";
            int varParentCommissionGroupID = 0;
            int varError_Number = 0;

            try
            {
                varError_Number = objWS_SalesDistribution.SD_MCommissionGroup_Insert(
                Convert.ToByte(cmbStatus.SelectedValue), txtCode.Text.Trim(), txtDescription.Text.Trim(), chkDeactivate.Checked,
                Convert.ToInt32(hdfParentCommissionGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentCommissionGroupID.Value),
                Convert.ToByte(cmbVersionno.SelectedValue == "" ? Convert.ToByte(BL_Common.Common.Const_Zero_Value_In_String_DataType) : Convert.ToByte(cmbVersionno.SelectedValue) + 1),
                    //optbtnCommissionInPercent.Checked, 
                false, 0, 0,
                    //Convert.ToDecimal(txtFlatCommissionAmount.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtFlatCommissionAmount.Text.Trim()),
                    //Convert.ToDecimal(txtCommissionInPercent.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtCommissionInPercent.Text.Trim()),
                Convert.ToByte(cmbCommissionDependancy.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCommissionDependancy.SelectedValue),
                Convert.ToByte(cmbCommissionType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCommissionType.SelectedValue),
                Convert.ToDateTime(dtpNewEffectiveFromDate.SelectedDate.ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, dtpNewEffectiveFromDate.SelectedDate.ToString()))), objLogin_Information.NullDate,
                true, chkCommissionOfCollectionDaysWithReferenceToDueDate.Checked,
                (bool)ViewState["AutomaticNumberingSystem"], ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCommissionGroup)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCommissionGroup)] as DataSet)),
                (ViewState["SD_MCommissionGroup_Detail_CommissionAssigned"] as DataSet),
                    //(ViewState["SD_MCommissionGroup_Detail_AccountDefination"] as DataSet),
                out varCommissionGroupCode, out varCommissionGroupID, out varParentCommissionGroupID, varFromAuthorized, varFromAmendment);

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
                        Clear_Page_Control(true);
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + varCommissionGroupCode;
                    }
                    Set_Operation_Button();
                }
                //$$$ If insert into database is not sucessful
                else
                {
                    //$$$ If Unique Key Violation 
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
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
            }
            catch
            {
                varError_Number = -1;
                if (varFromAmendment == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
            finally
            {
                objWS_SalesDistribution = null;
                objLogin_Information = null;
            }
            return varError_Number;
        }

        #endregion

        #region Update_Record

        private int Update_Record(bool varFromAuthorized)
        {
            objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
            int varError_Number = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                varError_Number = objWS_SalesDistribution.SD_MCommissionGroup_Update(
                    Convert.ToInt32(ViewState["CommissionGroupID"]), Convert.ToInt32(hdfParentCommissionGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentCommissionGroupID.Value),
                    txtCode.Text.Trim(), txtDescription.Text.Trim(), chkDeactivate.Checked,
                     false, 0, 0,// optbtnCommissionInPercent.Checked, 
                    //Convert.ToDecimal(txtFlatCommissionAmount.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtFlatCommissionAmount.Text.Trim()),
                    //Convert.ToDecimal(txtCommissionInPercent.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtCommissionInPercent.Text.Trim()),
                    Convert.ToByte(cmbCommissionDependancy.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCommissionDependancy.SelectedValue),
                    Convert.ToByte(cmbCommissionType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCommissionType.SelectedValue),
                    Convert.ToDateTime(dtpNewEffectiveFromDate.SelectedDate.ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, dtpNewEffectiveFromDate.SelectedDate.ToString()))), objLogin_Information.NullDate,
                    true, chkCommissionOfCollectionDaysWithReferenceToDueDate.Checked,
                    (bool)ViewState["AutomaticNumberingSystem"],
                    varFromAuthorized, Convert.ToBoolean(ViewState["UpdateReferenceData"]), ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCommissionGroup)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCommissionGroup)] as DataSet)),
                    (ViewState["SD_MCommissionGroup_Detail_CommissionAssigned"] as DataSet));
                //(ViewState["SD_MCommissionGroup_Detail_AccountDefination"] as DataSet));

                //$$$ If update into database is sucessful
                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    //$$$ If insert into dataset is sucessful
                    if (Update_Into_DataSet() == true)
                    {
                        Set_Version_Combo(Convert.ToByte(ViewState["RecordWise_Max_Versionno"]));
                        Set_Control_Value_From_DataSet((ViewState["SD_MCommissionGroup_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                    }
                    //$$$ If update into dataset is not sucessful
                    else
                    {
                        Clear_Page_Control();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                    }
                    Set_Operation_Button();
                }
                //$$$ If update into database is not sucessful
                else
                {
                    //$$$ If Unique Key Violation 
                    if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                    }
                }
            }
            catch
            {
                varError_Number = -1;
            }
            finally
            {
                objWS_SalesDistribution = null;
                objLogin_Information = null;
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
                    //(optbtnCommissionInPercent.Checked != (bool)(ViewState["SD_MCommissionGroup_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCommissionGroup].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["IsCommissionOnPercentage"]) ||
                    //(Convert.ToDecimal(txtFlatCommissionAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtFlatCommissionAmount.Text) != Convert.ToDecimal((ViewState["SD_MCommissionGroup_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCommissionGroup].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["FlatCommissionAmount"].ToString())) ||
                    //(Convert.ToDecimal(txtCommissionInPercent.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtCommissionInPercent.Text) != Convert.ToDecimal((ViewState["SD_MCommissionGroup_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCommissionGroup].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["CommissionPercentage"].ToString())) ||
                    (cmbCommissionDependancy.SelectedValue != (ViewState["SD_MCommissionGroup_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCommissionGroup].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["CommissionDependancyID"].ToString()) ||
                    (optbtnCommissionOnCollection.Checked != (bool)(ViewState["SD_MCommissionGroup_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCommissionGroup].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["IsCommissionOnCollection"]) ||
                    (chkCommissionOfCollectionDaysWithReferenceToDueDate.Checked != (bool)(ViewState["SD_MCommissionGroup_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCommissionGroup].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["IsCommissionOfCollectionDaysWithDueDate"])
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
            int varCommissionGroupID = 0;
            int varError_Number = 0;

            try
            {
                if (Check_For_Change() == true || (bool)ViewState["Detail_Info_Changed"] == true)
                {
                    varError_Number = Insert_Record(true, varFromAuthorized, out varCommissionGroupID);

                    //$$$ If amendment is sucessful
                    if (varError_Number == 0)
                    {
                        ViewState["CommissionGroupID"] = varCommissionGroupID;
                        ViewState["RecordWise_Max_Versionno"] = Convert.ToByte(Convert.ToByte(ViewState["RecordWise_Max_Versionno"]) + 1);
                        ViewState["StatusID"] = varFromAuthorized ? Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate) : Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh);
                        if (Update_Into_DataSet() == true)
                        {
                            //Grid New Code

                            Set_Version_Combo(Convert.ToByte(ViewState["RecordWise_Max_Versionno"]));
                            Set_Control_Value_From_DataSet((ViewState["SD_MCommissionGroup_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);

                            if (varFromAuthorized)
                            {
                                cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate)).ToString();
                                ViewState["StatusID"] = cmbStatus.SelectedValue;
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_VersionSuccessfull]["Description"].ToString();
                            }
                            else
                            {
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendedSuccessfully]["Description"].ToString();
                            }
                            Set_Operation_Button();
                        }
                        //$$$ If update into dataset is not sucessful
                        else
                        {
                            Clear_Page_Control();
                            Set_Operation_Button();
                            if (varFromAuthorized)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Versionfail]["Description"].ToString());
                            }
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendmentFail]["Description"].ToString());
                            }
                        }
                    }
                    //$$$ If amend is not sucessful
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
                            if (varFromAuthorized == true)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendmentFail]["Description"].ToString());
                            }
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Versionfail]["Description"].ToString());
                            }
                        }
                    }
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UnChangedRecord]["Description"].ToString());
                }
            }
            catch
            {
                varError_Number = -1;
                if (varFromAuthorized == true)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendmentFail]["Description"].ToString());
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Versionfail]["Description"].ToString());
                }
            }
            finally
            {
                objWS_SalesDistribution = null;
            }
            return varError_Number;
        }

        protected void cmbVersionno_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (cmbVersionno.SelectedValue == ViewState["RecordWise_Max_Versionno"].ToString())
            {
                Set_Version_Combo(Convert.ToByte(ViewState["RecordWise_Max_Versionno"]));
                Set_Control_Value_From_DataSet((ViewState["SD_MCommissionGroup_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                Set_Operation_Button();
            }
            else
            {
                objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                DataSet Sql_MyDataSet = new DataSet();
                BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

                try
                {
                    SearchResult = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                    //*** Screen wise changes for parameter
                    SearchResult = objWS_SalesDistribution.SD_MCommissionGroup_Search(0, Convert.ToInt32(hdfParentCommissionGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentCommissionGroupID.Value), txtCode.Text.Trim(), "", Convert.ToByte(cmbVersionno.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbVersionno.SelectedValue), false, 0, 0, objLogin_Information.NullDate, objLogin_Information.NullDate, false, true, false, true, out SQL_MyDataAdapter, out Sql_MyDataSet);

                    //$$$ If in search system found records
                    if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        Set_Control_Value_From_DataSet(Sql_MyDataSet, BL_Common.Common.Const_On_First_Record, false);
                        Set_Operation_Button();

                        btnSave.Enabled = false;
                        btnSaveAndActivate.Enabled = false;

                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCommissionGroup].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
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
                    objWS_SalesDistribution = null;
                    objLogin_Information = null;
                    Sql_MyDataSet = null;
                    SQL_MyDataAdapter = null;
                }
            }
        }

        #endregion

        #region Operation Buttons
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    int varCommissionGroupID = 0;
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
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                    }
                                }
                                else
                                {
                                    varError_Number = Insert_Record(false, false, out varCommissionGroupID);
                                }
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Activate:
                            {
                                if ((((bool)(ViewState["SD_MCommissionGroup_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCommissionGroup].Rows[pvarDataSet_RowCounter]["Deactivate"] == true && chkDeactivate.Checked == true) || ((bool)(ViewState["SD_MCommissionGroup_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCommissionGroup].Rows[pvarDataSet_RowCounter]["Deactivate"] == false && chkDeactivate.Checked == false)))
                                {
                                    Update_Record(true);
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
                                    Update_Record(false);
                                    if (varError_Number == 0)
                                    {
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                    }
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                    }
                                }
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Versioned:
                            {
                                if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Activate)
                                {
                                    Amend_Record(false);
                                }
                            }
                            break;
                    }
                }
            }
        }

        protected void btnSaveAndActivate_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndActivate) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    int varError_Number = 0;
                    int varCommissionGroupID = 0;
                    switch (Convert.ToByte(cmbStatus.SelectedValue))
                    {
                        case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                            if ((bool)ViewState["ScreenInEditMode"] == true)
                            {
                                varError_Number = Update_Record(true);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Activate_Successful]["Description"].ToString();
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Activate_Fail]["Description"].ToString());
                                }
                            }
                            else
                            {
                                varError_Number = Insert_Record(false, true, out varCommissionGroupID);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Activate_Sucessful]["Description"].ToString();
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Activate_Fail]["Description"].ToString());
                                }
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Versioned:
                            if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Activate)
                            {
                                Amend_Record(true);
                            }
                            else
                            {
                                varError_Number = Update_Record(true);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Activate_Successful]["Description"].ToString();
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Activate_Fail]["Description"].ToString());
                                }
                            }
                            break;
                    }
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes for parameter
                if ((bool)ViewState["Search_From_TextChange"] == true)
                {
                    SearchResult = objWS_SalesDistribution.SD_MCommissionGroup_Search(0, 0, txtCode.Text.Trim(), txtDescription.Text.Trim(), 0, false, 0, 0, objLogin_Information.NullDate, objLogin_Information.NullDate, false, false, false, true, out SQL_MyDataAdapter, out Sql_MyDataSet);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchResult = objWS_SalesDistribution.SD_MCommissionGroup_Search(Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue), Convert.ToInt32(hdfParentCommissionGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentCommissionGroupID.Value), txtCode.Text.Trim(), txtDescription.Text.Trim(), Convert.ToByte(cmbVersionno.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbVersionno.SelectedValue),
                     false,//optbtnCommissionInPercent.Checked,
                    Convert.ToByte(cmbCommissionDependancy.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCommissionDependancy.SelectedValue), Convert.ToByte(cmbCommissionType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCommissionType.SelectedValue), Convert.ToDateTime(dtpNewEffectiveFromDate.SelectedDate.ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, dtpNewEffectiveFromDate.SelectedDate.ToString()))), objLogin_Information.NullDate, optbtnCommissionOnCollection.Checked, false, chkDeactivate.Checked, false, out SQL_MyDataAdapter, out Sql_MyDataSet);
                }

                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["SD_MCommissionGroup_DataSet"] = Sql_MyDataSet;
                    Session["SD_MCommissionGroup_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Version_Combo(Convert.ToByte(Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCommissionGroup].Rows[pvarDataSet_RowCounter]["VersionNo"]));
                    Set_Control_Value_From_DataSet((ViewState["SD_MCommissionGroup_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                    Set_Operation_Button();

                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session,true, Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCommissionGroup].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSearch);
            }
            finally
            {
                objWS_SalesDistribution = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
                objLogin_Information = null;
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

                int varError_Number = 0;
                DataSet Sql_MyDataSet = new DataSet();
                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                    try
                    {
                        Sql_MyDataSet = (DataSet)ViewState["SD_MCommissionGroup_DataSet"];
                        pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                        int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCommissionGroup].Rows.Count;

                        int varDeletedCommissionGroupID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCommissionGroup].Rows[pvarDataSet_RowCounter]["CommissionGroupID"];
                        int varDeletedParentCommissionGroupID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCommissionGroup].Rows[pvarDataSet_RowCounter]["ParentCommissionGroupID"];


                        //$$$ If delete from dataset is successful
                        if (Delete_From_DataSet(Sql_MyDataSet) == true)
                        {
                            //*** Screen wise changes for parameter
                            varError_Number = objWS_SalesDistribution.SD_MCommissionGroup_Delete(varDeletedCommissionGroupID, varDeletedParentCommissionGroupID);

                            //$$$ If delete from database is successful
                            if (varError_Number == 0)
                            {
                                Sql_MyDataSet.AcceptChanges();
                                ViewState["HR_MCommissionGroup_DataSet"] = Sql_MyDataSet;

                                //$$$ If only one record was present and that was deleted suceessfully.

                                if (cmbVersionno.Items.Count == 0)
                                {
                                    if ((varTotalCount == 1) && (pvarDataSet_RowCounter == BL_Common.Common.Const_On_First_Record))
                                    {
                                        Clear_Page_Control();
                                        Set_Operation_Button();
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                                    }
                                    else
                                    {
                                        //$$$ If last record was deleted and that was deleted suceessfully.
                                        if (varTotalCount == (pvarDataSet_RowCounter + 1))
                                        {
                                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                                        }
                                        Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"], true);
                                        Set_Navigate_Button();
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                                    }
                                }
                                else
                                {
                                    ViewState["RecordWise_Max_Versionno"] = ((byte)ViewState["RecordWise_Max_Versionno"] - 1).ToString();
                                    if (ViewState["RecordWise_Max_Versionno"].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                    {
                                        cmbVersionno.Items.Clear();
                                        cmbVersionno.SelectedValue = "";
                                    }
                                    else
                                    {
                                        Set_Version_Combo(Convert.ToByte(ViewState["RecordWise_Max_Versionno"]));
                                    }


                                    DataSet Sql_MyDataSet_Temp = new DataSet();
                                    BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
                                    SearchResult = objWS_SalesDistribution.SD_MCommissionGroup_Search(0, Convert.ToInt32(hdfParentCommissionGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentCommissionGroupID.Value), txtCode.Text.Trim(), "", Convert.ToByte(cmbVersionno.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbVersionno.SelectedValue), false, 0, 0, objLogin_Information.NullDate, objLogin_Information.NullDate, false, true, false, true, out SQL_MyDataAdapter, out Sql_MyDataSet_Temp);
                                    //$$$ If in search system found records
                                    if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                    {
                                        Set_Control_Value_From_DataSet(Sql_MyDataSet_Temp, BL_Common.Common.Const_On_First_Record, false);
                                        Set_Operation_Button();
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                                    }
                                    //$$$ If in search system not found record
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                                    }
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
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                            }
                        }
                        //$$$ If delete from dataset is not successful
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                        }

                    }
                    catch
                    {
                        Sql_MyDataSet.RejectChanges();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                    }
                    finally
                    {
                        objWS_SalesDistribution = null;
                        Sql_MyDataSet = null;
                        objLogin_Information = null;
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

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            {
                //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["SD_MCommissionGroup_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCommissionGroup].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        ViewState["SD_MCommissionGroup_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCommissionGroup].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        }

                        Set_Version_Combo(Convert.ToByte((ViewState["SD_MCommissionGroup_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCommissionGroup].Rows[(int)ViewState["DataSet_RowCounter"]]["VersionNo"]));
                        Set_Control_Value_From_DataSet((ViewState["SD_MCommissionGroup_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);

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
                    Clear_Page_Control(true);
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

        #endregion

        #region Navigation Buttons
        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);
                Set_Control_Value_From_DataSet((ViewState["SD_MCommissionGroup_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                Set_Version_Combo(Convert.ToByte(ViewState["RecordWise_Max_Versionno"]));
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
                Set_Control_Value_From_DataSet((ViewState["SD_MCommissionGroup_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                Set_Version_Combo(Convert.ToByte(ViewState["RecordWise_Max_Versionno"]));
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
                Sql_MyDataSet = (DataSet)ViewState["SD_MCommissionGroup_DataSet"];

                varMoveToRecordCounter = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, txtRecord.Text)) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCommissionGroup].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, txtRecord.Text)) - 1;
                    Set_Control_Value_From_DataSet((ViewState["SD_MCommissionGroup_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                    Set_Version_Combo(Convert.ToByte(ViewState["RecordWise_Max_Versionno"]));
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

        #region grdAccountDefinationInformation
        protected void grdCommissionAssigned_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column_CommissionAssigned"] == true)
            {
                for (int i = 0; i < grdCommissionAssigned.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdCommissionAssigned, (ViewState["SD_MCommissionGroup_Detail_CommissionAssigned"] as DataSet).Tables[pconstDataSet_Table_SD_MCommissionGroupDetail], pconst_grdCommissionAssigned_Edit, pconst_grdCommissionAssigned_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column_CommissionAssigned"] = false;
            }

            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces,Session, false, null, grdCommissionAssigned,
                    pconst_grdCommissionAssigned_PercentageOfCommission,
                    pconst_grdCommissionAssigned_BeforeDueDays,
                    pconst_grdCommissionAssigned_AfterDueDays,
                    pconst_grdCommissionAssigned_CreationDate,
                    pconst_grdCommissionAssigned_ModificationDate);

        }

        protected void grdCommissionAssigned_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdCommissionAssigned.DataSource = (DataSet)ViewState["SD_MCommissionGroup_Detail_CommissionAssigned"];
            }
        }

        protected void grdCommissionAssigned_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdCommissionAssigned_Edit_Row"] = e;
                //multilanguage
                ((e.Item as GridEditableItem)[pconst_grdCommissionAssigned_BeforeDueDays].Controls[0] as RadNumericTextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdCommissionAssigned_AfterDueDays].Controls[0] as RadNumericTextBox).AutoPostBack = true;

                ((e.Item as GridEditableItem)[pconst_grdCommissionAssigned_BeforeDueDays].Controls[0] as RadNumericTextBox).TextChanged += new EventHandler(txtDueDays_TextChanged);
                ((e.Item as GridEditableItem)[pconst_grdCommissionAssigned_AfterDueDays].Controls[0] as RadNumericTextBox).TextChanged += new EventHandler(txtDueDays_TextChanged);

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_Attribute_For_Arabic_Conversion(Session, false, (e.Item as GridEditableItem), grdCommissionAssigned, pconst_grdCommissionAssigned_PercentageOfCommission, pconst_grdCommissionAssigned_BeforeDueDays, pconst_grdCommissionAssigned_AfterDueDays);
            }
        }

        protected void grdCommissionAssigned_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdCommissionAssigned, e, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution);
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdCommissionAssigned, e);
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                //(item[pconst_grdCommissionAssigned_AfterDueDays].Controls[0] as TextBox).MinValue = 0;
                //(item[pconst_grdCommissionAssigned_AfterDueDays].Controls[0] as TextBox).MaxValue = 32767;
                //(item[pconst_grdCommissionAssigned_AfterDueDays].Controls[0] as TextBox).IncrementSettings.InterceptArrowKeys = false;
                //(item[pconst_grdCommissionAssigned_AfterDueDays].Controls[0] as TextBox).IncrementSettings.InterceptMouseWheel = false;
                //(item[pconst_grdCommissionAssigned_AfterDueDays].Controls[0] as TextBox).NumberFormat.DecimalDigits = 0;
                //(item[pconst_grdCommissionAssigned_AfterDueDays].Controls[0] as TextBox).NumberFormat.AllowRounding = true;

                //(item[pconst_grdCommissionAssigned_BeforeDueDays].Controls[0] as TextBox).MinValue = 0;
                //(item[pconst_grdCommissionAssigned_BeforeDueDays].Controls[0] as TextBox).MaxValue = 32767;
                //(item[pconst_grdCommissionAssigned_BeforeDueDays].Controls[0] as TextBox).IncrementSettings.InterceptArrowKeys = false;
                //(item[pconst_grdCommissionAssigned_BeforeDueDays].Controls[0] as TextBox).IncrementSettings.InterceptMouseWheel = false;
                //(item[pconst_grdCommissionAssigned_BeforeDueDays].Controls[0] as TextBox).NumberFormat.DecimalDigits = 0;
                //(item[pconst_grdCommissionAssigned_BeforeDueDays].Controls[0] as TextBox).NumberFormat.AllowRounding = true;

                //(item[pconst_grdCommissionAssigned_PercentageOfCommission].Controls[0] as TextBox).MinValue = 0;
                //(item[pconst_grdCommissionAssigned_PercentageOfCommission].Controls[0] as TextBox).MaxValue = 214748.3647;
                //(item[pconst_grdCommissionAssigned_PercentageOfCommission].Controls[0] as TextBox).NumberFormat.DecimalDigits = 4;
                //(item[pconst_grdCommissionAssigned_PercentageOfCommission].Controls[0] as TextBox).NumberFormat.AllowRounding = false;
                //(item[pconst_grdCommissionAssigned_PercentageOfCommission].Controls[0] as TextBox).NumberFormat.KeepNotRoundedValue = true;
                //(item[pconst_grdCommissionAssigned_PercentageOfCommission].Controls[0] as TextBox).NumberFormat.KeepTrailingZerosOnFocus = true;
                //(item[pconst_grdCommissionAssigned_PercentageOfCommission].Controls[0] as TextBox).IncrementSettings.InterceptArrowKeys = false;
                //(item[pconst_grdCommissionAssigned_PercentageOfCommission].Controls[0] as TextBox).IncrementSettings.InterceptMouseWheel = false;

                //(item[pconst_grdCommissionAssigned_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdCommissionAssigned_ModificationDate].Controls[0] as TextBox).ReadOnly = true;

                //(item[pconst_grdCommissionAssigned_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //(item[pconst_grdCommissionAssigned_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                if (e.Item.OwnerTableView.IsItemInserted == false)
                {
                    if ((item[pconst_grdCommissionAssigned_AfterDueDays].Controls[0] as RadNumericTextBox).Text == "" || (item[pconst_grdCommissionAssigned_AfterDueDays].Controls[0] as RadNumericTextBox).Text == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        (item[pconst_grdCommissionAssigned_AfterDueDays].Controls[0] as RadNumericTextBox).ReadOnly = true;
                    }
                    else if ((item[pconst_grdCommissionAssigned_BeforeDueDays].Controls[0] as RadNumericTextBox).Text == "" || (item[pconst_grdCommissionAssigned_BeforeDueDays].Controls[0] as RadNumericTextBox).Text == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        (item[pconst_grdCommissionAssigned_BeforeDueDays].Controls[0] as RadNumericTextBox).ReadOnly = true;
                    }
                }

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces,Session, false, (e.Item as GridEditableItem), grdCommissionAssigned,
                    pconst_grdCommissionAssigned_PercentageOfCommission,
                    pconst_grdCommissionAssigned_BeforeDueDays,
                    pconst_grdCommissionAssigned_AfterDueDays,
                    pconst_grdCommissionAssigned_CreationDate,
                    pconst_grdCommissionAssigned_ModificationDate);

                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdCommissionAssigned, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management, ((e.Item as GridEditableItem)[pconst_grdCommissionAssigned_PercentageOfCommission].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdCommissionAssigned_Createdby].Controls[0] as TextBox));
            }

        }

        protected void grdCommissionAssigned_ItemCommand(object source, GridCommandEventArgs e)
        {
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e, ViewState["SD_MCommissionGroup_Detail_CommissionAssigned"] as DataSet);
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                ViewState["SD_MCommissionGroup_Detail_CommissionAssigned"] = null;
                ViewState["SD_MCommissionGroup_Detail_CommissionAssigned"] = (ViewState["SD_MCommissionGroup_Detail_CommissionAssigned_Original"] as DataSet).Copy();
            }

            if (
                    (e.CommandName == RadGrid.EditCommandName)
                    || (e.CommandName == RadGrid.CancelCommandName)
                    || (e.CommandName == RadGrid.UpdateCommandName)
                    || (e.CommandName == RadGrid.InitInsertCommandName && chkCommissionOfCollectionDaysWithReferenceToDueDate.Checked == true)
                    || (e.CommandName == RadGrid.PerformInsertCommandName)
                    || (e.CommandName == RadGrid.DeleteCommandName)
                )
            {
                ViewState["Set_Edit_Delete_Column_CommissionAssigned"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdCommissionAssigned, true) == false)
                    {
                        e.Canceled = true;
                    }
                }
            }
            if (e.CommandName == RadGrid.InitInsertCommandName && (chkCommissionOfCollectionDaysWithReferenceToDueDate.Checked == false))
            {
                ajxmngr.Alert((ViewState["SD_MCommissionGroup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                if (chkCommissionOfCollectionDaysWithReferenceToDueDate.Enabled == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, optbtnCommissionOnCollection);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkCommissionOfCollectionDaysWithReferenceToDueDate);
                }
                e.Canceled = true;
            }
        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                //if (varColumnUniqueName == pconst_grdAccountDefinationInformation_ChartOfAccountID)
                //{
                //    if (objLogin_Information.MultiLanguageSupported == true)
                //    {
                //        BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdAccountDefinationInformation, varItemIndex, pconst_grdAccountDefinationInformation_ChartOfAccountCode, false);
                //    }
                //    else
                //    {
                //        BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdAccountDefinationInformation, varItemIndex, pconst_grdAccountDefinationInformation_ChartOfAccount, false);
                //    }
                //    ajxmngr.Alert((ViewState["SD_MCommissionGroup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                //}
                //else if (varColumnUniqueName == pconst_grdAccountDefinationInformation_Currency)
                //{
                //    BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdAccountDefinationInformation, varItemIndex, pconst_grdAccountDefinationInformation_Currency, false);
                //    ajxmngr.Alert((ViewState["SD_MCommissionGroup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                //}
                //else if (varColumnUniqueName == pconst_grdAccountDefinationInformation_GeneralLedgerAccountID)
                //{
                //    BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdAccountDefinationInformation, varItemIndex, pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode, false);
                //    ajxmngr.Alert((ViewState["SD_MCommissionGroup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                //}
                if (varColumnUniqueName == pconst_grdCommissionAssigned_PercentageOfCommission)
                {
                    BL_Common.Grid_Common_Function.Set_Focus_New(false,ajxmngr, grdCommissionAssigned, varItemIndex, pconst_grdCommissionAssigned_PercentageOfCommission, false);
                    ajxmngr.Alert((ViewState["SD_MCommissionGroup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                throw ex;
            }
            finally
            {
                objLogin_Information = null;
            }
        }

        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e, DataSet SQL_MyDataSet_Detail_Information)
        {
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;
                    //if (e.Item.OwnerGridID == grdAccountDefinationInformation.ID)
                    //{
                    //    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["SD_MCommissionGroup_Detail_AccountDefination"];
                    //    ViewState["SD_MCommissionGroup_Detail_AccountDefination_Compare"] = (ViewState["SD_MCommissionGroup_Detail_AccountDefination"] as DataSet).Copy();
                    //}
                    if (e.Item.OwnerGridID == grdCommissionAssigned.ID)
                    {
                        SQL_MyDataSet_Detail_Information = (DataSet)ViewState["SD_MCommissionGroup_Detail_CommissionAssigned"];
                        ViewState["SD_MCommissionGroup_Detail_CommissionAssigned"] = (ViewState["SD_MCommissionGroup_Detail_CommissionAssigned"] as DataSet).Copy();
                    }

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
                        if (e.Canceled == false)
                        {
                            if (e.Item.OwnerGridID == grdCommissionAssigned.ID)
                            {
                                if ((Convert.ToInt16(DataSet_Row[pconst_grdCommissionAssigned_BeforeDueDays].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdCommissionAssigned_BeforeDueDays].ToString()) == 0) && (Convert.ToInt16(DataSet_Row[pconst_grdCommissionAssigned_AfterDueDays].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdCommissionAssigned_AfterDueDays].ToString()) == 0))
                                {
                                    ajxmngr.Alert((ViewState["SD_MCommissionGroup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCommissionAssigned, e.Item.ItemIndex, pconst_grdCommissionAssigned_BeforeDueDays, false);
                                    e.Canceled = true;
                                }
                            }
                            if (e.Canceled == false)
                            {
                                if (e.Item.OwnerTableView.IsItemInserted)
                                {
                                    ViewState["Detail_Info_Changed"] = true;
                                    //DataSet_Row[pconst_grdAccountDefinationInformation_Delete] = false;
                                    //if (e.Item.OwnerGridID == grdAccountDefinationInformation.ID)
                                    //{
                                    //    DataSet_Row[pconst_grdAccountDefinationInformation_CommissionAcountDefinationID] = 0;

                                    //    SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                                    //    ViewState["SD_MCommissionGroup_Detail_AccountDefination"] = SQL_MyDataSet_Detail_Information;
                                    //    grdAccountDefinationInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                                    //}
                                    if (e.Item.OwnerGridID == grdCommissionAssigned.ID)
                                    {
                                        DataSet_Row[pconst_grdCommissionAssigned_CommissionAssignID] = 0;
                                        DataSet_Row[pconst_grdCommissionAssigned_Delete] = false;
                                        SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                                        ViewState["SD_MCommissionGroup_Detail_CommissionAssigned"] = SQL_MyDataSet_Detail_Information;
                                        grdCommissionAssigned.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                                    }
                                }
                                else
                                {
                                    //if (e.Item.OwnerGridID == grdAccountDefinationInformation.ID)
                                    //{
                                    //    if (Check_For_Change_Grid(DataSet_Row, e) == true)
                                    //    {
                                    //        ViewState["Detail_Info_Changed"] = true;
                                    //    }
                                    //    DataSet_Row[pconst_grdAccountDefinationInformation_Edit] = true;
                                    //    ViewState["SD_MCommissionGroup_Detail_AccountDefination"] = SQL_MyDataSet_Detail_Information;
                                    //}
                                    if (e.Item.OwnerGridID == grdCommissionAssigned.ID)
                                    {
                                        if (Check_For_Change_Grid(DataSet_Row, e) == true)
                                        {
                                            ViewState["Detail_Info_Changed"] = true;
                                        }
                                        DataSet_Row[pconst_grdCommissionAssigned_Edit] = true;
                                        ViewState["SD_MCommissionGroup_Detail_CommissionAssigned"] = SQL_MyDataSet_Detail_Information;
                                    }
                                }
                                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdCommissionAssigned.Items.Count + " );", true);
                            }
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    //if (e.Item.OwnerGridID == grdAccountDefinationInformation.ID)
                    //{
                    //    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["SD_MCommissionGroup_Detail_AccountDefination"];
                    //    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdAccountDefinationInformation_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdAccountDefinationInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdAccountDefinationInformation_Delete].ToString()));
                    //    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdAccountDefinationInformation_Delete] != (ViewState["SD_MCommissionGroup_Detail_AccountDefination"] as DataSet).Tables[0].Rows[e.Item.ItemIndex][pconst_grdAccountDefinationInformation_Delete])
                    //    {
                    //        ViewState["Detail_Info_Changed"] = true;
                    //    }
                    //    ViewState["SD_MCommissionGroup_Detail_AccountDefination"] = SQL_MyDataSet_Detail_Information;
                    //}
                    if (e.Item.OwnerGridID == grdCommissionAssigned.ID)
                    {
                        SQL_MyDataSet_Detail_Information = (DataSet)ViewState["SD_MCommissionGroup_Detail_CommissionAssigned"];
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdCommissionAssigned_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdCommissionAssigned_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdCommissionAssigned_Delete].ToString()));
                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdCommissionAssigned_Delete] != (ViewState["SD_MCommissionGroup_Detail_CommissionAssigned"] as DataSet).Tables[0].Rows[e.Item.ItemIndex][pconst_grdCommissionAssigned_Delete])
                        {
                            ViewState["Detail_Info_Changed"] = true;
                        }
                        ViewState["SD_MCommissionGroup_Detail_CommissionAssigned"] = SQL_MyDataSet_Detail_Information;
                    }
                }
            }
            catch
            {
                e.Canceled = true;
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }
        #endregion

        #region Check_For_Change_Grid
        private bool Check_For_Change_Grid(DataRow DataSet_Row, GridCommandEventArgs e)
        {
            if (e.Item.OwnerGridID == grdCommissionAssigned.ID)
            {
                if (
                    (Convert.ToInt16(DataSet_Row[pconst_grdCommissionAssigned_BeforeDueDays].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdCommissionAssigned_BeforeDueDays].ToString()) != Convert.ToInt16((ViewState["SD_MCommissionGroup_Detail_CommissionAssigned"] as DataSet).Tables[pconstDataSet_Table_SD_MCommissionGroupDetail].Rows[e.Item.ItemIndex][pconst_grdCommissionAssigned_BeforeDueDays].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (ViewState["SD_MCommissionGroup_Detail_CommissionAssigned"] as DataSet).Tables[pconstDataSet_Table_SD_MCommissionGroupDetail].Rows[e.Item.ItemIndex][pconst_grdCommissionAssigned_BeforeDueDays]))
                    || (Convert.ToInt16(DataSet_Row[pconst_grdCommissionAssigned_AfterDueDays].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdCommissionAssigned_AfterDueDays]) != Convert.ToInt16((ViewState["SD_MCommissionGroup_Detail_CommissionAssigned"] as DataSet).Tables[pconstDataSet_Table_SD_MCommissionGroupDetail].Rows[e.Item.ItemIndex][pconst_grdCommissionAssigned_AfterDueDays].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (ViewState["SD_MCommissionGroup_Detail_CommissionAssigned"] as DataSet).Tables[pconstDataSet_Table_SD_MCommissionGroupDetail].Rows[e.Item.ItemIndex][pconst_grdCommissionAssigned_AfterDueDays]))
                    || (Convert.ToDecimal(DataSet_Row[pconst_grdCommissionAssigned_PercentageOfCommission.Remove(pconst_grdCommissionAssigned_PercentageOfCommission.Length - 1)].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdCommissionAssigned_PercentageOfCommission.Remove(pconst_grdCommissionAssigned_PercentageOfCommission.Length - 1)].ToString()) != Convert.ToDecimal((ViewState["SD_MCommissionGroup_Detail_CommissionAssigned"] as DataSet).Tables[pconstDataSet_Table_SD_MCommissionGroupDetail].Rows[e.Item.ItemIndex][pconst_grdCommissionAssigned_PercentageOfCommission.Remove(pconst_grdCommissionAssigned_PercentageOfCommission.Length - 1)].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (ViewState["SD_MCommissionGroup_Detail_CommissionAssigned"] as DataSet).Tables[pconstDataSet_Table_SD_MCommissionGroupDetail].Rows[e.Item.ItemIndex][pconst_grdCommissionAssigned_PercentageOfCommission.Remove(pconst_grdCommissionAssigned_PercentageOfCommission.Length - 1)]))
                    )
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }
        #endregion

        #region Text Change
        protected void txtDueDays_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadNumericTextBox).NamingContainer as GridEditableItem;

            if (((RadNumericTextBox)sender).Text.Trim() == "" || ((RadNumericTextBox)sender).Text.Trim() == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                (varGridEditableItem[pconst_grdCommissionAssigned_BeforeDueDays].Controls[0] as RadNumericTextBox).ReadOnly = false;
                (varGridEditableItem[pconst_grdCommissionAssigned_AfterDueDays].Controls[0] as RadNumericTextBox).ReadOnly = false;
            }
            else
            {
                if ((RadNumericTextBox)sender == (varGridEditableItem[pconst_grdCommissionAssigned_AfterDueDays].Controls[0] as RadNumericTextBox))
                {
                    (varGridEditableItem[pconst_grdCommissionAssigned_BeforeDueDays].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdCommissionAssigned_BeforeDueDays].Controls[0] as RadNumericTextBox).ReadOnly = true;
                }
                else if ((RadNumericTextBox)sender == (varGridEditableItem[pconst_grdCommissionAssigned_BeforeDueDays].Controls[0] as RadNumericTextBox))
                {
                    (varGridEditableItem[pconst_grdCommissionAssigned_AfterDueDays].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdCommissionAssigned_AfterDueDays].Controls[0] as RadNumericTextBox).ReadOnly = true;
                }
            }
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdCommissionAssigned_PercentageOfCommission].Controls[0] as TextBox));
        }

        protected void txtChartOfAccount_TextChanged(object sender, EventArgs e)
        {
            //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //    GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            //    DataRow My_DataRow;

            //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAccountDefinationInformation_ChartOfAccountCode.ToString()), out My_DataRow);

            //    ViewState["SearchComponentButtonClicked"] = false;
            //    (varGridEditableItem[pconst_grdAccountDefinationInformation_ChartOfAccountID].Controls[0] as TextBox).Text = My_DataRow["ID"].ToString();
            //    (varGridEditableItem[pconst_grdAccountDefinationInformation_ChartOfAccountCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            //    (varGridEditableItem[pconst_grdAccountDefinationInformation_ChartOfAccount].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            //    (varGridEditableItem[pconst_grdAccountDefinationInformation_GeneralLedgerAccountID].Controls[0] as TextBox).Text = "";
            //    (varGridEditableItem[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = "";
            //    (varGridEditableItem[pconst_grdAccountDefinationInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text = "";

            //    if (My_DataRow["ID"].ToString() != "")
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDefinationInformation_Currency].Controls[0] as RadComboBox));
            //    }
            //    else
            //    {
            //        if (objLogin_Information.MultiLanguageSupported == true)
            //        {
            //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDefinationInformation_ChartOfAccountCode].Controls[0] as TextBox));
            //        }
            //        else
            //        {
            //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDefinationInformation_ChartOfAccount].Controls[0] as TextBox));
            //        }
            //    }
            //}

        }

        protected void txtGeneralLedgerAccount_TextChanged(object sender, EventArgs e)
        {
            //BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            //objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            //int varChartofaccountID = Convert.ToInt32((varGridEditableItem[pconst_grdAccountDefinationInformation_ChartOfAccountID].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdAccountDefinationInformation_ChartOfAccountID].Controls[0] as TextBox).Text);

            //DataRow My_DataRow;

            //if (varChartofaccountID != 0)
            //{
            //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, varChartofaccountID, 0, "", (sender as TextBox).Text, "", 0, 0, 0, "", true, 0);

            //    ViewState["SearchComponentButtonClicked"] = false;
            //    (varGridEditableItem[pconst_grdAccountDefinationInformation_GeneralLedgerAccountID].Controls[0] as TextBox).Text = My_DataRow["ID"].ToString();
            //    (varGridEditableItem[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            //    (varGridEditableItem[pconst_grdAccountDefinationInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            //    if (My_DataRow["ID"].ToString() == "")
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox));
            //    }
            //}
            //else
            //{
            //    ajxmngr.Alert((ViewState["SD_MCommissionGroup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
            //    if (objLogin_Information.MultiLanguageSupported == true)
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDefinationInformation_ChartOfAccountCode].Controls[0] as TextBox));
            //    }
            //    else
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDefinationInformation_ChartOfAccount].Controls[0] as TextBox));
            //    }
            //}
        }

        protected void imgbtnCode_OnClick(object sender, ImageClickEventArgs e)
        {
            DataRow My_DataRow;

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCommissionGroup, txtCode.Text.Trim(), true, true, txtCode.ID, out My_DataRow);

            if (My_DataRow["Code"].ToString() != "")
            {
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
        #endregion

        #region btnrdwinclose // btnSearchComponent
        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

                //if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount))
                //{
                //    ViewState["SearchComponentButtonClicked"] = true;
                //    GridItemEventArgs e1 = (GridItemEventArgs)ViewState["grdAccountDefinationInformation_Edit_Row"];
                //    if (objLogin_Information.MultiLanguageSupported == true)
                //    {
                //        txtChartOfAccount_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_ChartOfAccountCode].Controls[0] as TextBox), e);
                //    }
                //    else
                //    {
                //        txtChartOfAccount_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_ChartOfAccount].Controls[0] as TextBox), e);
                //    }
                //}

                //if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount))
                //{
                //    ViewState["SearchComponentButtonClicked"] = true;
                //    GridItemEventArgs e1 = (GridItemEventArgs)ViewState["grdAccountDefinationInformation_Edit_Row"];
                //    txtGeneralLedgerAccount_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox), e);
                //}
            }
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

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
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_SaleCollection"]) == true)
                        {
                            if ((Convert.ToBoolean(varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1]))) == true)
                            {
                                BL_Common.Grid_Common_Function.Clear_Grid(grdCommissionAssigned);
                                if ((ViewState["SD_MCommissionGroup_Detail_CommissionAssigned"] as DataSet).Tables[pconstDataSet_Table_SD_MCommissionGroupDetail].Rows.Count > 0)
                                {
                                    (ViewState["SD_MCommissionGroup_Detail_CommissionAssigned"] as DataSet).Tables[pconstDataSet_Table_SD_MCommissionGroupDetail].Rows.Clear();
                                    grdCommissionAssigned.Rebind();
                                }
                            }
                            else
                            {
                                optbtnCommissionOnSale.Checked = false;
                                optbtnCommissionOnCollection.Checked = true;
                                chkCommissionOfCollectionDaysWithReferenceToDueDate.Enabled = true;
                                chkCommissionOfCollectionDaysWithReferenceToDueDate.Checked = true;
                            }
                            ViewState["ConfirmationPostBack_SaleCollection"] = false;
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, chkCommissionOfCollectionDaysWithReferenceToDueDate.ID, false);
                        }
                        else if (Convert.ToBoolean(ViewState["ConfirmationPostBack_CommissionOfCollection"]) == true)
                        {
                            if ((Convert.ToBoolean(varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1]))) == true)
                            {
                                Set_Grid_Value_From_DataSet_CommissionAssigned(0, true);
                                ViewState["UpdateReferenceData"] = true;
                            }
                            else
                            {
                                chkCommissionOfCollectionDaysWithReferenceToDueDate.Checked = true;
                                ViewState["UpdateReferenceData"] = false;
                            }
                            ViewState["ConfirmationPostBack_CommissionOfCollection"] = false;
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, chkCommissionOfCollectionDaysWithReferenceToDueDate.ID, false);
                        }
                    }
                    break;

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCommissionGroup);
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCommissionGroup:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfParentCommissionGroupID);
                                            varControlArrayList.Add(txtCode);
                                            varControlArrayList.Add(txtDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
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

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MChartOfAccount:
                                    {
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            //string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
                                            //if (varSearchComponent_Grid[2] == grdAccountDefinationInformation.ID)
                                            //{
                                            //    GridItemEventArgs e1 = (GridItemEventArgs)ViewState["grdAccountDefinationInformation_Edit_Row"];
                                            //    if (varSearchComponent[2].ToString() == pconst_grdAccountDefinationInformation_ChartOfAccountCode)
                                            //    {
                                            //        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_ChartOfAccountID].Controls[0] as TextBox);
                                            //        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_ChartOfAccountCode].Controls[0] as TextBox);
                                            //        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_ChartOfAccount].Controls[0] as TextBox);

                                            //        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            //        ((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccountID].Controls[0] as TextBox).Text = "";
                                            //        ((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = "";
                                            //        ((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text = "";

                                            //        if (((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_ChartOfAccountID].Controls[0] as TextBox).Text != "")
                                            //        {
                                            //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_Currency].Controls[0] as RadComboBox));
                                            //        }
                                            //        else
                                            //        {
                                            //            if (objLogin_Information.MultiLanguageSupported == true)
                                            //            {
                                            //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_ChartOfAccountCode].Controls[0] as TextBox));
                                            //            }
                                            //            else
                                            //            {
                                            //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_ChartOfAccount].Controls[0] as TextBox));
                                            //            }
                                            //        }

                                            //    }
                                            //}
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount:
                                    {
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
                                            //if (varSearchComponent_Grid[2] == grdAccountDefinationInformation.ID)
                                            //{
                                            //    GridItemEventArgs e1 = (GridItemEventArgs)ViewState["grdAccountDefinationInformation_Edit_Row"];
                                            //    if (varSearchComponent[2].ToString() == pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode)
                                            //    {
                                            //        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccountID].Controls[0] as TextBox);
                                            //        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox);
                                            //        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccount].Controls[0] as TextBox);

                                            //        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);


                                            //    }
                                            //    ViewState["grdAccountDefinationInformation_Edit_Row"] = null;
                                            //}
                                        }
                                    }
                                    break;
                            }
                        }
                        hdfSoftwareSubComponentID.Value = "";
                        Session[BL_Common.Common.Const_Search_Component_Session] = null;
                    }
                    break;

            }
        }
        #endregion

        protected void dsCurrency_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency);
        }

        protected void FlatPercentCommission_CheckedChanged(object sender, EventArgs e)
        {
            FlatPercentCommission_Changed();
            //if (optbtnFlatCommissionAmount.Checked == true)
            //{
            //    txtCommissionInPercent.Text = "";
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtFlatCommissionAmount);
            //}
            //else
            //{
            //    txtFlatCommissionAmount.Text = "";
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCommissionInPercent);
            //}
        }

        protected void SaleCollectionCommission_CheckedChanged(object sender, EventArgs e)
        {
            chkCommissionOfCollectionDaysWithReferenceToDueDate.Enabled = optbtnCommissionOnCollection.Checked;

            if (optbtnCommissionOnSale.Checked == true)
            {
                chkCommissionOfCollectionDaysWithReferenceToDueDate.Checked = false;
                if ((ViewState["SD_MCommissionGroup_Detail_CommissionAssigned"] as DataSet).Tables[pconstDataSet_Table_SD_MCommissionGroupDetail].Rows.Count > 0)
                {
                    BL_Common.Error_Message.ShowConfirm((ViewState["SD_MCommissionGroup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                    ViewState["ConfirmationPostBack_SaleCollection"] = true;
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, optbtnCommissionOnCollection);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkCommissionOfCollectionDaysWithReferenceToDueDate);
            }
        }

        protected void cmbCommissionType_SelectedIndexChanged(object sender, EventArgs e)
        {
            CommissionType_Change();
        }

        protected void CommissionType_Change()
        {
            foreach (RadComboBoxItem itm in cmbCommissionDependancy.Items)
            {
                if (cmbCommissionType.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Auto_SD_CommissionType.Real_Estate)))
                {
                    cmbCommissionDependancy.SelectedValue = Convert.ToString(Convert.ToByte(BL_Common.Common.Auto_MM_CommissionDependancy.Commission_On_Sale));
                    chkCommissionOfCollectionDaysWithReferenceToDueDate.Checked = false;
                    chkCommissionOfCollectionDaysWithReferenceToDueDate.Enabled = false;
                    if (itm.Value == Convert.ToString(Convert.ToByte(BL_Common.Common.Auto_MM_CommissionDependancy.Commission_On_Profit)))
                    {
                        itm.Enabled = false;
                    }
                    else
                    {
                        itm.Enabled = true;
                    }
                }
                else if (cmbCommissionType.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Auto_SD_CommissionType.Trading)))
                {
                    cmbCommissionDependancy.SelectedValue = Convert.ToString(Convert.ToByte(BL_Common.Common.Auto_MM_CommissionDependancy.Commission_On_Profit));
                    chkCommissionOfCollectionDaysWithReferenceToDueDate.Enabled = true;
                    if (itm.Value == Convert.ToString(Convert.ToByte(BL_Common.Common.Auto_MM_CommissionDependancy.Commission_On_Sale)))
                    {
                        itm.Enabled = false;
                    }
                    else
                    {
                        itm.Enabled = true;
                    }
                }
                else
                {
                    itm.Enabled = true;
                }
            }
        }

        protected void chkCommissionOfCollectionDaysWithReferenceToDueDate_CheckedChanged(object sender, EventArgs e)
        {
            if (chkCommissionOfCollectionDaysWithReferenceToDueDate.Checked == false)
            {
                if ((ViewState["SD_MCommissionGroup_Detail_CommissionAssigned"] as DataSet).Tables[pconstDataSet_Table_SD_MCommissionGroupDetail].Rows.Count > 0)
                {
                    BL_Common.Error_Message.ShowConfirm((ViewState["SD_MCommissionGroup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                    ViewState["ConfirmationPostBack_CommissionOfCollection"] = true;
                }
            }
        }

        private void SaleCollectionCommission_Changed()
        {
            chkCommissionOfCollectionDaysWithReferenceToDueDate.Enabled = optbtnCommissionOnCollection.Checked;

            if (optbtnCommissionOnSale.Checked == true)
            {
                chkCommissionOfCollectionDaysWithReferenceToDueDate.Checked = false;
            }
        }

        private void FlatPercentCommission_Changed()
        {
            //if (optbtnFlatCommissionAmount.Checked == true)
            {
                // txtFlatCommissionAmount.ReadOnly = false;
                // optbtnFlatCommissionAmount.Font.Bold = true;
                // optbtnCommissionInPercent.Font.Bold = false;
                //lblCommissionDependancy.Font.Bold = false;
                //rqfvFlatCommissionAmount.Enabled = true;
                //rqfvCommissionInPercent.Enabled = false;
                rqfvCommissionDependancy.Enabled = false;
                // txtCommissionInPercent.ReadOnly = true;
                //cmbCommissionDependancy.Enabled = false;                
                //cmbCommissionDependancy.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            }
            //else
            {
                //txtFlatCommissionAmount.ReadOnly = true;
                //optbtnFlatCommissionAmount.Font.Bold = false;
                //optbtnCommissionInPercent.Font.Bold = true;
                lblCommissionDependancy.Font.Bold = true;
                //rqfvFlatCommissionAmount.Enabled = false;
                //rqfvCommissionInPercent.Enabled = true;
                rqfvCommissionDependancy.Enabled = true;
                //txtCommissionInPercent.ReadOnly = false;
                //cmbCommissionDependancy.Enabled = true;
            }
        }

        #region Account Group Code
        //private void //Set_Grid_Value_From_DataSet_AccountDefination(int varCommissionGroupID, bool varFromPageLoad)
        //{
        //    try
        //    {
        //        if (Search_Detail_Information_AccountDefination(varCommissionGroupID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
        //        {
        //            grdAccountDefinationInformation.DataSource = (DataSet)ViewState["SD_MCommissionGroup_Detail_AccountDefination"];
        //            grdAccountDefinationInformation.DataBind();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
        //        throw ex;
        //    }
        //}

        #region grdAccountDefinationInformation
        //protected void grdAccountDefinationInformation_PreRender(object source, EventArgs e)
        //{
        //    if ((bool)ViewState["Set_Edit_Delete_Column_AccountDefination"] == true)
        //    {
        //        for (int i = 0; i < grdAccountDefinationInformation.Items.Count; i++)
        //        {
        //            BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(false, grdAccountDefinationInformation, (ViewState["SD_MCommissionGroup_Detail_AccountDefination"] as DataSet).Tables[pconstDataSet_Table_SD_MCommissionGroupDetail], pconst_grdAccountDefinationInformation_Edit, pconst_grdAccountDefinationInformation_Delete, i);
        //        }
        //        ViewState["Set_Edit_Delete_Column_AccountDefination"] = false;
        //    }
        //}
        //protected void grdAccountDefinationInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        //{
        //    if (e.RebindReason == GridRebindReason.ExplicitRebind)
        //    {
        //        grdAccountDefinationInformation.DataSource = (DataSet)ViewState["SD_MCommissionGroup_Detail_AccountDefination"];
        //    }
        //}
        //protected void grdAccountDefinationInformation_ItemDataBound(object sender, GridItemEventArgs e)
        //{
        //    BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdAccountDefinationInformation, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management);
        //    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdAccountDefinationInformation, e);

        //    if (e.Item is GridEditableItem && e.Item.IsInEditMode)
        //    {
        //        ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccount].Controls[0] as TextBox).ReadOnly = true;
        //        ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

        //        //if (objLogin_Information.MultiLanguageSupported == true)
        //        //{
        //        //    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdAccountDefinationInformation, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management, ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_ChartOfAccountCode].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox));
        //        //}
        //        //else
        //        //{
        //        //    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdAccountDefinationInformation, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management, ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_ChartOfAccount].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox));
        //        //}
        //    }
        //}
        //protected void grdAccountDefinationInformation_ItemCommand(object source, GridCommandEventArgs e)
        //{
        //    //$$$ If New row or exiting row information confirmed by user
        //    if (
        //        (e.CommandName == RadGrid.PerformInsertCommandName)
        //        || (e.CommandName == RadGrid.UpdateCommandName)
        //        || (e.CommandName == RadGrid.DeleteCommandName)
        //       )
        //    {
        //        Update_Single_Row_In_Dataset(e, ViewState["SD_MCommissionGroup_Detail_AccountDefination"] as DataSet);
        //    }
        //    else if (e.CommandName == RadGrid.RebindGridCommandName)
        //    {
        //        ViewState["SD_MCommissionGroup_Detail_AccountDefination"] = null;
        //        ViewState["SD_MCommissionGroup_Detail_AccountDefination"] = (ViewState["SD_MCommissionGroup_Detail_AccountDefination_Original"] as DataSet).Copy();
        //    }

        //    if (
        //            (e.CommandName == RadGrid.EditCommandName)
        //            || (e.CommandName == RadGrid.CancelCommandName)
        //            || (e.CommandName == RadGrid.UpdateCommandName)
        //            || (e.CommandName == RadGrid.InitInsertCommandName)
        //            || (e.CommandName == RadGrid.PerformInsertCommandName)
        //            || (e.CommandName == RadGrid.DeleteCommandName)
        //        )
        //    {
        //        ViewState["Set_Edit_Delete_Column_AccountDefination"] = true;

        //        if (e.CommandName == RadGrid.EditCommandName)
        //        {
        //            if (e.Item.OwnerTableView.IsItemInserted == true)
        //            {
        //                e.Canceled = true;
        //            }
        //        }
        //        if (e.CommandName == RadGrid.InitInsertCommandName)
        //        {
        //            if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdAccountDefinationInformation, true) == false)
        //            {
        //                e.Canceled = true;
        //            }
        //        }
        //    }
        //}
        //protected void grdAccountDefinationInformation_ItemCreated(object sender, GridItemEventArgs e)
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    if (e.Item is GridEditableItem && e.Item.IsInEditMode)
        //    {
        //        ViewState["grdAccountDefinationInformation_Edit_Row"] = e;

        //        ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).AutoPostBack = true;
        //        ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtGeneralLedgerAccount_TextChanged);
        //        BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAccountDefinationInformation.ID);

        //        //multilanguage
        //        if (objLogin_Information.MultiLanguageSupported == true)
        //        {
        //            ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_ChartOfAccountCode].Controls[0] as TextBox).AutoPostBack = true;
        //            ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_ChartOfAccountCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtChartOfAccount_TextChanged);
        //            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount, ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_ChartOfAccountCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountDefinationInformation_ChartOfAccountCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAccountDefinationInformation.ID);
        //        }
        //        else
        //        {
        //            ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_ChartOfAccount].Controls[0] as TextBox).AutoPostBack = true;
        //            ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_ChartOfAccount].Controls[0] as TextBox).TextChanged += new EventHandler(txtChartOfAccount_TextChanged);
        //            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount, ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_ChartOfAccount].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountDefinationInformation_ChartOfAccount.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAccountDefinationInformation.ID);
        //        }
        //    }
        //}
        #endregion

        #region Search_Detail_Information//Grid New Code

        //private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_AccountDefination(int varCommissionGroupID, bool varFromPageLoad)
        //{
        //    BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
        //    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
        //    try
        //    {
        //        if (varFromPageLoad == true && varCommissionGroupID == 0)
        //        {
        //            SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdAccountDefinationInformation);
        //            ViewState["SD_MCommissionGroup_Detail_AccountDefination"] = SQL_MyDataSet_Detail_Information;
        //        }
        //        if (varFromPageLoad == false && varCommissionGroupID == 0)
        //        {
        //            (ViewState["SD_MCommissionGroup_Detail_AccountDefination"] as DataSet).Tables[0].Rows.Clear();
        //            ViewState["SD_MCommissionGroup_Detail_AccountDefination_Original"] = (ViewState["SD_MCommissionGroup_Detail_AccountDefination"] as DataSet).Copy();
        //        }
        //        else
        //        {
        //            objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();

        //            //Grid New Code
        //            //*** Screen wise changes for parameter
        //            SQL_MyDataSet_Detail_Information = objWS_SalesDistribution.SD_MCommissionGroup_Search_Detail_Information_AccountDefination(varCommissionGroupID);
        //            ViewState["SD_MCommissionGroup_Detail_AccountDefination"] = SQL_MyDataSet_Detail_Information;
        //            ViewState["SD_MCommissionGroup_Detail_AccountDefination_Original"] = SQL_MyDataSet_Detail_Information.Copy();
        //        }
        //        returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        //    }
        //    catch
        //    {
        //        returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
        //    }
        //    finally
        //    {
        //        SQL_MyDataSet_Detail_Information = null;
        //    }
        //    return returnVal;
        //}
        #endregion

        #region Check_For_Change_Grid
        //private bool Check_For_Change_Grid(DataRow DataSet_Row, GridCommandEventArgs e)//Check this
        //{
        //    if (e.Item.OwnerGridID == grdAccountDefinationInformation.ID)
        //    {
        //        if (
        //            (Convert.ToInt32(DataSet_Row[pconst_grdAccountDefinationInformation_ChartOfAccountID.Remove(pconst_grdAccountDefinationInformation_ChartOfAccountID.Length - 1)]) != Convert.ToInt32((ViewState["PP_MPriceListDetail_Compare"] as DataSet).Tables[pconstDataSet_Table_SD_MCommissionGroupDetail].Rows[e.Item.ItemIndex][pconst_grdAccountDefinationInformation_ChartOfAccountID.Remove(pconst_grdAccountDefinationInformation_ChartOfAccountID.Length - 1)]))
        //            || (Convert.ToByte(DataSet_Row[pconst_grdAccountDefinationInformation_Currency.Remove(pconst_grdAccountDefinationInformation_Currency.Length - 1)].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdAccountDefinationInformation_Currency.Remove(pconst_grdAccountDefinationInformation_Currency.Length - 1)]) != Convert.ToDecimal((ViewState["PP_MPriceListDetail_Compare"] as DataSet).Tables[pconstDataSet_Table_SD_MCommissionGroupDetail].Rows[e.Item.ItemIndex][pconst_grdAccountDefinationInformation_Currency.Remove(pconst_grdAccountDefinationInformation_Currency.Length - 1)].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (ViewState["PP_MPriceListDetail_Compare"] as DataSet).Tables[pconstDataSet_Table_SD_MCommissionGroupDetail].Rows[e.Item.ItemIndex][pconst_grdAccountDefinationInformation_Currency.Remove(pconst_grdAccountDefinationInformation_Currency.Length - 1)]))
        //            )
        //        {
        //            return true;
        //        }
        //        else
        //        {
        //            return false;
        //        }
        //    }
        //}   
        #endregion


        #endregion
        //protected void calNewEffectiveFromDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceNewEffectiveFromDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, calNewEffectiveFromDate.SelectedDate.ToShortDateString()));
        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkCommissionOfCollectionDaysWithReferenceToDueDate);
        //    //Set_Focus_To_Next_Control(txtReversalDate);
        //}
        //protected void ValidateSelectedDate_TextChanged(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        System.DateTime varSelectedDate;
        //        if (System.DateTime.TryParse(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, (sender as TextBox).Text), out varSelectedDate) == false)
        //        {
        //            (sender as TextBox).Text = "";
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
        //        }
        //        else
        //        {
        //            (sender as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, Convert.ToDateTime(varSelectedDate).ToShortDateString());
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr,chkCommissionOfCollectionDaysWithReferenceToDueDate);
        //        }
        //    }
        //    catch
        //    {
        //        (sender as TextBox).Text = "";
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
        //        throw;
        //    }
        //}


    }
}
