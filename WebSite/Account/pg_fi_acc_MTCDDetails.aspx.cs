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
    public partial class pg_fi_acc_MTCDDetails : System.Web.UI.Page
    {

        #region Varibles_Declaration

        const byte pconstDataSet_Table_Fi_Acc_MTCD = 0;
        const byte pconstDataSet_Table_Fi_Acc_MTCDDetail = 0;
        const byte pconstDataSet_Table_Fi_Acc_MTCDSlab = 0;
        const byte pconstDataSet_Table_Fi_Acc_MTCDSlabDetail = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_Account objWS_Account;
        int pvarDataSet_RowCounter;

        //Grid New Code
        //*** Changes required grid column uniquename constants
        const string pconst_grdTCDDetail_Edit = "Edit";
        const string pconst_grdTCDDetail_Delete = "Delete";
        const string pconst_grdTCDDetail_TCDCode = "TCDCode@";
        const string pconst_grdTCDDetail_TCD = "TCD$";
        const string pconst_grdTCDDetail_TCDType = "TCDType";
        const string pconst_grdTCDDetail_Basis = "TCDBasis";
        const string pconst_grdTCDDetail_Value = "Value";
        const string pconst_grdTCDDetail_AccountRule = "TCDAccountRule";
        const string pconst_grdTCDDetail_TCDDetailID = "TCDDetailID";
        const string pconst_grdTCDDetail_ParentTCDID = "ParentTCDID#";
        const string pconst_grdTCDDetail_TCDTypeID = "TCDTypeID";
        const string pconst_grdTCDDetail_HeaderTCDID = "HeaderTCDID";

        //*** Changes required grid column index constants
        const int pconst_grdTCDDetail_ColIndex_Edit = 0;
        const int pconst_grdTCDDetail_ColIndex_Delete = 1;
        const int pconst_grdTCDDetail_ColIndex_TCDDetailID = 2;
        const int pconst_grdTCDDetail_ColIndex_HeaderTCDID = 3;
        const int pconst_grdTCDDetail_ColIndex_ParentTCDID = 4;
        const int pconst_grdTCDDetail_ColIndex_TCDCode = 5;
        const int pconst_grdTCDDetail_ColIndex_TCD = 6;
        const int pconst_grdTCDDetail_ColIndex_TCDTypeID = 7;
        const int pconst_grdTCDDetail_ColIndex_TCDType = 8;

        //*** Changes required grid column uniquename constants
        const string pconst_grdTCDSlabDetail_Edit = "Edit";
        const string pconst_grdTCDSlabDetail_Delete = "Delete";
        const string pconst_grdTCDSlabDetail_TCDSlabDetailID = "TCDSlabDetailID";
        const string pconst_grdTCDSlabDetail_TCDSlabID = "TCDID";
        const string pconst_grdTCDSlabDetail_MinimumQuantity = "MinimumUnits";
        const string pconst_grdTCDSlabDetail_MaximumQuantity = "MaximumUnits";
        const string pconst_grdTCDSlabDetail_MinimumValue = "MinimumValue";
        const string pconst_grdTCDSlabDetail_MaximumValue = "MaximumValue";
        const string pconst_grdTCDSlabDetail_TCDValue = "TCDValue#";
        const string pconst_grdTCDSlabDetail_CreationDate = "CreationDate";
        const string pconst_grdTCDSlabDetail_ModificationDate = "ModificationDate";

        //*** Changes required grid column index constants
        const int pconst_grdTCDSlabDetail_ColIndex_Edit = 0;
        const int pconst_grdTCDSlabDetail_ColIndex_Delete = 1;
        const int pconst_grdTCDSlabDetail_ColIndex_TCDSlabDetailID = 2;
        const int pconst_grdTCDSlabDetail_ColIndex_TCDSlabID = 3;
        const int pconst_grdTCDSlabDetail_ColIndex_MinimumQuantity = 4;
        const int pconst_grdTCDSlabDetail_ColIndex_MaximumQuantity = 5;
        const int pconst_grdTCDSlabDetail_ColIndex_MinimumValue = 6;
        const int pconst_grdTCDSlabDetail_ColIndex_MaximumValue = 7;
        const int pconst_grdTCDSlabDetail_ColIndex_TCDValue = 8;

        //Grid New MinimumQuantity

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvCode.ErrorMessage = (Session["Fi_Acc_MTCD_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvDescription.ErrorMessage = (Session["Fi_Acc_MTCD_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvReversalDescription.ErrorMessage = (Session["Fi_Acc_MTCD_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirty]["Description"].ToString();
                rqfvType.ErrorMessage = (Session["Fi_Acc_MTCD_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvBasis.ErrorMessage = (Session["Fi_Acc_MTCD_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                rqfvAppliedOn.ErrorMessage = (Session["Fi_Acc_MTCD_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
                //rqfvValue.ErrorMessage = (Session["Fi_Acc_MTCD_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString();
                rqfvCalculationType.ErrorMessage = (Session["Fi_Acc_MTCD_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive]["Description"].ToString();
                rqfvStatus.ErrorMessage = (Session["Fi_Acc_MTCD_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString();
                rqfvRoundingOffTo.ErrorMessage = (Session["Fi_Acc_MTCD_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString();
                rqfvSlabBasis.ErrorMessage = (Session["Fi_Acc_MTCD_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString();
                //$$$ If code generation setting is automatic.
                //*** Screen wise changes
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button(((Session["Fi_Acc_MTCD_Dataset"] as DataSet) == null ? null : (Session["Fi_Acc_MTCD_Dataset"] as DataSet).Tables[pconstDataSet_Table_Fi_Acc_MTCD]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
                //BL_Common.Form_Common_Method.Set_Navigate_Button(((Session["Fi_Acc_MTCD_Dataset"] as DataSet) == null ? null : (Session["Fi_Acc_MTCD_Dataset"] as DataSet).Tables[pconstDataSet_Table_Fi_Acc_MTCD]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton_Top);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {
            DataSet SQL_MyDataSet_OtherTCDDetail_Information;
            DataSet SQL_MyDataSet_SlabDetail_Information;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Delete)
                {
                    if (Convert.ToByte((Session["Fi_Acc_MTCD_Dataset"] as DataSet).Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[(int)ViewState["DataSet_RowCounter"]]["StatusID"]) != Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh))
                    {
                        ajxmngr.Alert((Session["Fi_Acc_MTCD_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkDeactivate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                else
                {

                    if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], false, (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndActivate ? true : false), (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["Fi_Acc_MTCD_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (chkIsFixed.Checked == true && chkSlabBased.Checked == false)
                    {
                        if (Convert.ToDecimal(txtValue.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtValue.Text)) == 0)
                        {
                            ajxmngr.Alert((Session["Fi_Acc_MTCD_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtValue);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }

                    if (Convert.ToByte(cmbAppliedOn.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_tcdappliedon.OtherTCD))
                    {
                        if ((enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save && cmbStatus.SelectedValue == Convert.ToString((byte)BL_Common.Common.Enum_Common_Status.Activate)) || enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndActivate)
                        {
                            if (Convert.ToByte(cmbBasis.SelectedValue) != Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Percentage))
                            {
                                ajxmngr.Alert((Session["Fi_Acc_MTCD_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbBasis);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }

                        if ((grdTCDDetail.EditItems.Count != 0) || (grdTCDDetail.MasterTableView.IsItemInserted == true))
                        {
                            rdtabTCDInformation.SelectedIndex = 0;
                            rdmulpageTCDInformation.SelectedIndex = 0;
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdTCDDetail);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                        if (Session["Fi_Acc_TCDID_Detail"] != null)
                        {
                            if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["Fi_Acc_TCDID_Detail"] as DataSet).Tables[0], pconst_grdTCDDetail_TCDCode, pconst_grdTCDDetail_Delete, false) == false)
                            {
                                rdtabTCDInformation.SelectedIndex = 0;
                                rdmulpageTCDInformation.SelectedIndex = 0;
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdTCDDetail);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                        else
                        {
                            rdtabTCDInformation.SelectedIndex = 0;
                            rdmulpageTCDInformation.SelectedIndex = 0;
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdTCDDetail);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                        if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdTCDDetail, (Session["Fi_Acc_TCDID_Detail"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.Integer, pconst_grdTCDDetail_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdTCDDetail_ColIndex_ParentTCDID) == false)
                        {
                            rdtabTCDInformation.SelectedIndex = 0;
                            rdmulpageTCDInformation.SelectedIndex = 0;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdTCDDetail);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                        if ((enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save && cmbStatus.SelectedValue == Convert.ToString((byte)BL_Common.Common.Enum_Common_Status.Activate)) || enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndActivate)
                        {
                            SQL_MyDataSet_OtherTCDDetail_Information = (DataSet)(Session["Fi_Acc_TCDID_Detail"]);
                            objWS_Account = new WS_DentaSoft.WS_Account();

                            for (int i = 0; i < SQL_MyDataSet_OtherTCDDetail_Information.Tables[0].Rows.Count; i++)
                            {
                                byte varRetvalue = objWS_Account.Check_FI_ACC_MTCD(Convert.ToInt32(SQL_MyDataSet_OtherTCDDetail_Information.Tables[0].Rows[i][pconst_grdTCDDetail_ParentTCDID.Remove(pconst_grdTCDDetail_ParentTCDID.Length - 1)].ToString()));

                                switch (varRetvalue)
                                {
                                    case (byte)BL_Common.Common.Enum_SituationID.One:
                                        ajxmngr.Alert((Session["Fi_Acc_MTCD_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight]["Description"].ToString());
                                        if (objLogin_Information.MultiLanguageSupported == true)
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdTCDDetail, i, pconst_grdTCDDetail_TCDCode, true);
                                        }
                                        else
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdTCDDetail, i, pconst_grdTCDDetail_TCD, true);
                                        }
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                                    case (byte)BL_Common.Common.Enum_SituationID.Two:
                                        ajxmngr.Alert((Session["Fi_Acc_MTCD_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine]["Description"].ToString());
                                        if (objLogin_Information.MultiLanguageSupported == true)
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdTCDDetail, i, pconst_grdTCDDetail_TCDCode, true);
                                        }
                                        else
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdTCDDetail, i, pconst_grdTCDDetail_TCD, true);
                                        }
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }

                                if ((bool)ViewState["ScreenInEditMode"] == true)
                                {
                                    if (Convert.ToInt32(hdfParentTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentTCDID.Value) == Convert.ToInt32(SQL_MyDataSet_OtherTCDDetail_Information.Tables[0].Rows[i][pconst_grdTCDDetail_ParentTCDID.Remove(pconst_grdTCDDetail_ParentTCDID.Length - 1)].ToString()))
                                    {
                                        rdtabTCDInformation.SelectedIndex = 0;
                                        rdmulpageTCDInformation.SelectedIndex = 0;
                                        ajxmngr.Alert((Session["Fi_Acc_MTCD_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());

                                        if (objLogin_Information.MultiLanguageSupported == true)
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdTCDDetail, i, pconst_grdTCDDetail_TCDCode, true);
                                        }
                                        else
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdTCDDetail, i, pconst_grdTCDDetail_TCD, true);
                                        }
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                }
                                if (Convert.ToByte(cmbType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Tax))
                                {
                                    if (SQL_MyDataSet_OtherTCDDetail_Information.Tables[0].Rows[i][pconst_grdTCDDetail_TCDType].ToString() == BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Discount.ToString())
                                    {
                                        rdtabTCDInformation.SelectedIndex = 0;
                                        rdmulpageTCDInformation.SelectedIndex = 0;
                                        ajxmngr.Alert((Session["Fi_Acc_MTCD_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());

                                        if (objLogin_Information.MultiLanguageSupported == true)
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdTCDDetail, i, pconst_grdTCDDetail_TCDCode, true);
                                        }
                                        else
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdTCDDetail, i, pconst_grdTCDDetail_TCD, true);
                                        }
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                }
                                else if (Convert.ToByte(cmbType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Charge))
                                {
                                    if (SQL_MyDataSet_OtherTCDDetail_Information.Tables[0].Rows[i][pconst_grdTCDDetail_TCDType].ToString() == BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Discount.ToString())
                                    {
                                        rdtabTCDInformation.SelectedIndex = 0;
                                        rdmulpageTCDInformation.SelectedIndex = 0;
                                        ajxmngr.Alert((Session["Fi_Acc_MTCD_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());

                                        if (objLogin_Information.MultiLanguageSupported == true)
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdTCDDetail, i, pconst_grdTCDDetail_TCDCode, true);
                                        }
                                        else
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdTCDDetail, i, pconst_grdTCDDetail_TCD, true);
                                        }
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                }
                                else if (Convert.ToByte(cmbType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Discount))
                                {
                                    if (SQL_MyDataSet_OtherTCDDetail_Information.Tables[0].Rows[i][pconst_grdTCDDetail_TCDType].ToString() != BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Discount.ToString())
                                    {
                                        rdtabTCDInformation.SelectedIndex = 0;
                                        rdmulpageTCDInformation.SelectedIndex = 0;
                                        ajxmngr.Alert((Session["Fi_Acc_MTCD_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());

                                        if (objLogin_Information.MultiLanguageSupported == true)
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdTCDDetail, i, pconst_grdTCDDetail_TCDCode, true);
                                        }
                                        else
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdTCDDetail, i, pconst_grdTCDDetail_TCD, true);
                                        }
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                }
                            }
                        }
                    }

                    SQL_MyDataSet_SlabDetail_Information = (DataSet)(Session["Fi_Acc_TCDID_Detail"]);

                    if ((enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save && cmbStatus.SelectedValue == Convert.ToString((byte)BL_Common.Common.Enum_Common_Status.Activate)) || enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndActivate)
                    {
                        if (Convert.ToByte(cmbType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Discount))
                        {
                            if ((Convert.ToByte(cmbAppliedOn.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_tcdappliedon.Net_Amount))
                                )
                            {
                                ajxmngr.Alert((Session["Fi_Acc_MTCD_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString());
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                            if (Convert.ToByte(cmbBasis.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Percentage))
                            {
                                if (chkSlabBased.Checked == false)
                                {
                                    if (Convert.ToDecimal(txtValue.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtValue.Text)) > 100)
                                    {
                                        ajxmngr.Alert((Session["Fi_Acc_MTCD_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString());
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                }
                            }
                        }
                    }
                    if (chkSlabBased.Checked == true && cmbSlabBasis.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        rdtabTCDInformation.SelectedIndex = 1;
                        rdmulpageTCDInformation.SelectedIndex = 1;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSlabBasis);
                        ajxmngr.Alert((Session["Fi_Acc_MTCD_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString());
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    if (chkSlabBased.Checked == true)
                    {
                        if ((grdTCDSlabDetail.EditItems.Count != 0) || (grdTCDSlabDetail.MasterTableView.IsItemInserted == true))
                        {
                            rdtabTCDInformation.SelectedIndex = 1;
                            rdmulpageTCDInformation.SelectedIndex = 1;
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdTCDSlabDetail);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                        if (Session["Fi_Acc_TCDSlab_Detail"] != null)
                        {
                            if ((Session["Fi_Acc_TCDSlab_Detail"] as DataSet).Tables[0].Rows.Count == 0)
                            {
                                rdtabTCDInformation.SelectedIndex = 1;
                                rdmulpageTCDInformation.SelectedIndex = 1;
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdTCDSlabDetail);
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                            if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["Fi_Acc_TCDSlab_Detail"] as DataSet).Tables[0], pconst_grdTCDSlabDetail_TCDValue, pconst_grdTCDSlabDetail_Delete, false) == false)
                            {
                                rdtabTCDInformation.SelectedIndex = 1;
                                rdmulpageTCDInformation.SelectedIndex = 1;
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdTCDSlabDetail);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                            if ((enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save && cmbStatus.SelectedValue == Convert.ToString((byte)BL_Common.Common.Enum_Common_Status.Activate)) || enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndActivate)
                            {

                                if (Convert.ToInt32(cmbSlabBasis.SelectedValue) == (int)BL_Common.Common.Enum_Auto_fi_acc_slabbasis.TotalQuantity)
                                {
                                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Number_Slab_Information_With_Repeated_Column(ajxmngr, grdTCDSlabDetail, (Session["Fi_Acc_TCDSlab_Detail"] as DataSet).Tables[0], pconst_grdTCDSlabDetail_ColIndex_MinimumQuantity, pconst_grdTCDSlabDetail_MinimumQuantity, pconst_grdTCDSlabDetail_ColIndex_MaximumQuantity, pconst_grdTCDSlabDetail_MaximumQuantity, pconst_grdTCDSlabDetail_ColIndex_Delete, false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], true) == false)
                                    {
                                        rdtabTCDInformation.SelectedIndex = 1;
                                        rdmulpageTCDInformation.SelectedIndex = 1;
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                }
                                else if (Convert.ToInt32(cmbSlabBasis.SelectedValue) == (int)BL_Common.Common.Enum_Auto_fi_acc_slabbasis.TotalValue)
                                {
                                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Number_Slab_Information_With_Repeated_Column( ajxmngr, grdTCDSlabDetail, (Session["Fi_Acc_TCDSlab_Detail"] as DataSet).Tables[0], pconst_grdTCDSlabDetail_ColIndex_MinimumValue, pconst_grdTCDSlabDetail_MinimumValue, pconst_grdTCDSlabDetail_ColIndex_MaximumValue, pconst_grdTCDSlabDetail_MaximumValue, pconst_grdTCDSlabDetail_ColIndex_Delete, false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], true) == false)
                                    {
                                        rdtabTCDInformation.SelectedIndex = 1;
                                        rdmulpageTCDInformation.SelectedIndex = 1;
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                }
                                if (Convert.ToByte(cmbType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Discount))
                                {
                                    if (Convert.ToByte(cmbBasis.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Percentage))
                                    {
                                        if (chkSlabBased.Checked == true)
                                        {
                                            for (int i = 0; i < grdTCDSlabDetail.Items.Count; i++)
                                            {
                                                if (Convert.ToBoolean((Session["Fi_Acc_TCDSlab_Detail"] as DataSet).Tables[0].Rows[i][pconst_grdTCDSlabDetail_Delete]) == false)
                                                {
                                                    decimal varValue = Convert.ToDecimal((Session["Fi_Acc_TCDSlab_Detail"] as DataSet).Tables[0].Rows[i][pconst_grdTCDSlabDetail_TCDValue.Remove(pconst_grdTCDSlabDetail_TCDValue.Length - 1)]);

                                                    if (varValue > 100)
                                                    {
                                                        rdtabTCDInformation.SelectedIndex = 1;
                                                        rdmulpageTCDInformation.SelectedIndex = 1;
                                                        ajxmngr.Alert((Session["Fi_Acc_MTCD_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString());
                                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdTCDSlabDetail, i, pconst_grdTCDSlabDetail_TCDValue, true);
                                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        else
                        {
                            rdtabTCDInformation.SelectedIndex = 1;
                            rdmulpageTCDInformation.SelectedIndex = 1;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdTCDSlabDetail);
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                    DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD)] as DataSet);
                    if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD), Convert.ToInt32(ViewState["TCDID"]), 0, 0) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD)] = SQL_MyDataSet_MultiLanguage_Information;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet(DataSet Sql_MyDataSet, int varRowCounter, bool varIsRecordWise_Max_Amendmentno)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                pvarDataSet_RowCounter = varRowCounter;
                DataSet Sql_MyDataSet_TCDSlab = new DataSet();
                SqlDataAdapter SQL_MyDataAdapter_TCDSlab = new SqlDataAdapter();

                //*** Screen wise changes

                //Grid New Code
                ViewState["TCDID"] = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[pvarDataSet_RowCounter]["TCDID"];
                hdfParentTCDID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[pvarDataSet_RowCounter]["ParentTCDID"].ToString();
                cmbStatus.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();
                ViewState["StatusID"] = Convert.ToByte(cmbStatus.SelectedValue);

                cmbAmendmentNo.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[pvarDataSet_RowCounter]["Amendmentno"].ToString();


                chkSlabBased.Checked = Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[pvarDataSet_RowCounter]["SlabBased"]);

                chkIsFixed.Checked = Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[pvarDataSet_RowCounter]["IsFixed"]);
                chkDeactivate.Checked = Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[pvarDataSet_RowCounter]["Deactivate"]);
                txtCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                txtDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[pvarDataSet_RowCounter]["Description"].ToString();
                txtReversalDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[pvarDataSet_RowCounter]["ReversalDescription"].ToString();
                cmbType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[pvarDataSet_RowCounter]["TCDTypeID"].ToString();
                cmbBasis.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[pvarDataSet_RowCounter]["TCDBasisID"].ToString();
                cmbAppliedOn.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[pvarDataSet_RowCounter]["TCDAppliedOnID"].ToString();
                cmbCalculationType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[pvarDataSet_RowCounter]["CalculationTypeID"].ToString();

                chkHasEffectOnNetRate.Checked = Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[pvarDataSet_RowCounter]["HasEffectOnNetRate"].ToString());
                chkSupplierIsMandatory.Checked = Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[pvarDataSet_RowCounter]["SupplierIsMandatory"].ToString());

                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());
                lblActivatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[pvarDataSet_RowCounter]["ActivatedBy"].ToString();
                lblActivationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[pvarDataSet_RowCounter]["ActivationDate"].ToString());
                //lblCreationDate.Text = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[pvarDataSet_RowCounter]["CreationDate"]).ToString("dd-MM-yyyy hh:mm:ss tt");
                //lblModificationDate.Text = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[pvarDataSet_RowCounter]["ModificationDate"]).ToString("dd-MM-yyyy hh:mm:ss tt");
                //lblActivationDate.Text = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[pvarDataSet_RowCounter]["ActivationDate"]).ToString("dd-MM-yyyy hh:mm:ss tt");
                if (Convert.ToByte(cmbType.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Discount)
                {
                    chkHasEffectOnNetRate.Enabled = false;
                }
                else
                {
                    chkHasEffectOnNetRate.Enabled = true;
                }

                if (Convert.ToByte(cmbType.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Charge)
                {
                    chkSupplierIsMandatory.Enabled = true;
                }
                else
                {
                    chkSupplierIsMandatory.Enabled = false;
                }

                if (Convert.ToByte(cmbType.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Tax || Convert.ToByte(cmbType.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Charge)
                {
                    foreach (RadComboBoxItem itm in cmbCalculationType.Items)
                    {
                        if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_calculationtype.Addition).ToString())
                        {
                            itm.Enabled = true;
                        }
                        if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_calculationtype.Subtraction).ToString())
                        {
                            itm.Enabled = false;
                        }
                        if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_calculationtype.None).ToString())
                        {
                            itm.Enabled = true;
                        }
                    }
                }

                if (Convert.ToByte(cmbType.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Discount)
                {
                    foreach (RadComboBoxItem itm in cmbCalculationType.Items)
                    {
                        if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_calculationtype.Addition).ToString())
                        {
                            itm.Enabled = false;
                        }
                        if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_calculationtype.Subtraction).ToString())
                        {
                            itm.Enabled = true;
                        }
                        if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_calculationtype.None).ToString())
                        {
                            itm.Enabled = false;
                        }
                    }
                }

                if (cmbAmendmentNo.Items.Count == 0)
                {
                    if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Activate || Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Revised)
                    {
                        cmbType.Enabled = false;
                    }
                    else
                    {
                        cmbType.Enabled = true;
                    }
                }
                else
                {
                    cmbType.Enabled = false;
                }


                txtValue.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[pvarDataSet_RowCounter]["Value"].ToString());
                cmbRoundingOffTo.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[pvarDataSet_RowCounter]["RoundTypeID"].ToString();

                txtRemarks.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[pvarDataSet_RowCounter]["Remark"].ToString();

                if (chkSlabBased.Checked == true)
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSlabBasis, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_fi_acc_tcdslabbasis, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, false, true);
                    cmbSlabBasis.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCDSlab].Rows[pvarDataSet_RowCounter]["SlabBasisID"].ToString();
                    Set_Grid_Value_From_DataSet_Slab(Convert.ToInt32(ViewState["TCDID"]), false);
                    rqfvSlabBasis.Enabled = true;
                    lblSlabBasis.Font.Bold = true;
                    //lblValue.Font.Bold = false;
                    txtValue.ReadOnly = true;
                    //rqfvValue.Enabled = false;
                }
                else
                {
                    cmbSlabBasis.Items.Clear();
                    cmbSlabBasis.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    Set_Grid_Value_From_DataSet_Slab(Convert.ToInt32(ViewState["TCDID"]), true);
                    rqfvSlabBasis.Enabled = false;
                    lblSlabBasis.Font.Bold = false;
                    txtValue.ReadOnly = false;
                    //lblValue.Font.Bold = true;
                    //rqfvValue.Enabled = true;
                }

                ViewState["Set_Edit_Delete_Column_TCDDetail"] = true;
                ViewState["Set_Edit_Delete_Column_TCDSlab"] = true;

                if (cmbAppliedOn.SelectedValue == Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_tcdappliedon.OtherTCD).ToString())
                {
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["TCDID"]), false);
                }
                else
                {
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["TCDID"]), true);
                }

                if (varIsRecordWise_Max_Amendmentno == true)
                {
                    ViewState["RecordWise_Max_Amendmentno"] = Convert.ToByte(cmbAmendmentNo.SelectedValue);
                    txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                    lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows.Count.ToString());
                }

                Set_Search_Component_And_Language_Attribute();
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD)] = null;

                //BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise(pnlOperationButton, Convert.ToByte(Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[pvarDataSet_RowCounter]["StatusID"]));
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
            }
            finally
            {
                Sql_MyDataSet = null;
                objLogin_Information = null;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["Fi_Acc_MTCD_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["Fi_Acc_MTCD_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton, (Session["Fi_Acc_MTCD_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (bool)ViewState["ScreenInEditMode"], cmbStatus, Convert.ToByte(ViewState["StatusID"]));
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varTCDID, bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {

                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdTCDDetail);
                    Session["Fi_Acc_TCDID_Detail"] = SQL_MyDataSet_Detail_Information.Copy();
                    Session["Fi_Acc_TCDID_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varTCDID == 0 && varFromPageLoad == false)
                {
                    (Session["Fi_Acc_TCDID_Detail"] as DataSet).Tables[0].Rows.Clear();
                    Session["Fi_Acc_TCDID_Detail_Original"] = (Session["Fi_Acc_TCDID_Detail"] as DataSet).Copy();
                }
                else
                {

                    objWS_Account = new WS_DentaSoft.WS_Account();

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_Account.FI_ACC_MTCD_Search_Detail_Information(varTCDID);

                    Session["Fi_Acc_TCDID_Detail"] = SQL_MyDataSet_Detail_Information;
                    Session["Fi_Acc_TCDID_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        private void Set_Grid_Value_From_DataSet(int varTCDID, bool varFromPageLoad)
        {
            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdTCDDetail);
                if (Search_Detail_Information(varTCDID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdTCDDetail.DataSource = (DataSet)Session["Fi_Acc_TCDID_Detail"];
                    grdTCDDetail.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Set_Amandment_Combo

        private void Set_Amandment_Combo(byte varAmendmentno)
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
                    cmbAmendmentNo.Items.Add(new RadComboBoxItem("" + BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, BL_Common.Common.Const_Zero_Value_In_String_DataType), BL_Common.Common.Const_Zero_Value_In_String_DataType));
                }
                else
                {
                    cmbAmendmentNo.Items.Add(new RadComboBoxItem("" + BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, i.ToString()), "" + i));
                }
            }
            cmbAmendmentNo.SelectedValue = varAmendmentno.ToString();
            ViewState["RecordWise_Max_Amendmentno"] = cmbAmendmentNo.SelectedValue;
        }

        #endregion

        #region Update_Into_DataSet

        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (DataSet)Session["Fi_Acc_MTCD_Dataset"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes

                Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[pvarDataSet_RowCounter]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
                //Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[pvarDataSet_RowCounter]["TCDTaxCategory"] = cmbTaxCategory.SelectedValue;
                //Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[pvarDataSet_RowCounter]["TCDSubCategoryID"] = cmbSubCategory.SelectedValue;
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[pvarDataSet_RowCounter]["Code"] = txtCode.Text.Trim();
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[pvarDataSet_RowCounter]["Description"] = txtDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[pvarDataSet_RowCounter]["ReversalDescription"] = txtReversalDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[pvarDataSet_RowCounter]["TCDTypeID"] = cmbType.SelectedValue;

                Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[pvarDataSet_RowCounter]["Amendmentno"] = Convert.ToByte(ViewState["RecordWise_Max_Amendmentno"]);
                Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[pvarDataSet_RowCounter]["ParentTCDID"] = Convert.ToInt32(hdfParentTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentTCDID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[pvarDataSet_RowCounter]["TCDBasisID"] = Convert.ToByte(cmbBasis.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[pvarDataSet_RowCounter]["TCDAppliedOnID"] = Convert.ToByte(cmbAppliedOn.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[pvarDataSet_RowCounter]["CalculationTypeID"] = Convert.ToByte(cmbCalculationType.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[pvarDataSet_RowCounter]["HasEffectOnNetRate"] = chkHasEffectOnNetRate.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[pvarDataSet_RowCounter]["SupplierIsMandatory"] = chkSupplierIsMandatory.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[pvarDataSet_RowCounter]["Deactivate"] = chkDeactivate.Checked;
                //Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[pvarDataSet_RowCounter]["TCDAccountRuleID"] = cmbAccountRule.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[pvarDataSet_RowCounter]["Value"] = Convert.ToDecimal(txtValue.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtValue.Text));
                //Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[pvarDataSet_RowCounter]["UOMID"] = Convert.ToInt32(hdfUOMID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfUOMID.Value);
                //Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[pvarDataSet_RowCounter]["UOMCode"] = txtUOMCode.Text.Trim();
                //Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[pvarDataSet_RowCounter]["UOM"] = txtUOM.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[pvarDataSet_RowCounter]["RoundTypeID"] = cmbRoundingOffTo.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[pvarDataSet_RowCounter]["SlabBased"] = chkSlabBased.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[pvarDataSet_RowCounter]["IsFixed"] = chkIsFixed.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemarks.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCDSlab].Rows[pvarDataSet_RowCounter]["SlabBasisID"] = Convert.ToByte(cmbSlabBasis.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSlabBasis.SelectedValue);
                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["Fi_Acc_MTCD_Dataset"] = Sql_MyDataSet;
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[pvarDataSet_RowCounter].Delete();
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

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {

            try
            {
                //*** Screen wise changes               

                //Grid New Code
                ViewState["TCDID"] = 0;
                ViewState["Set_Edit_Delete_Column"] = true;
                //cmbTaxCategory.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                //cmbSubCategory.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtCode.Text = "";
                txtDescription.Text = "";
                txtReversalDescription.Text = "";
                cmbType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                hdfParentTCDID.Value = "";

                rqfvSlabBasis.Enabled = false;
                lblSlabBasis.Font.Bold = false;
                cmbSlabBasis.Items.Clear();
                chkIsFixed.Checked = false;

                cmbBasis.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbAppliedOn.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                //cmbAccountRule.Enabled = true;
                //cmbAccountRule.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtValue.Text = "";
                //hdfUOMID.Value = "";
                //txtUOMCode.Text = "";
                //txtUOM.Text = "";
                cmbRoundingOffTo.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                chkSlabBased.Checked = false;
                txtRemarks.Text = "";
                chkSlabBased.Enabled = true;
                chkDeactivate.Checked = false;
                chkHasEffectOnNetRate.Enabled = true;
                chkSupplierIsMandatory.Enabled = true;
                chkHasEffectOnNetRate.Checked = false;
                chkSupplierIsMandatory.Checked = false;
                cmbCalculationType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Screen_Default_Information();
                }

                BL_Common.Grid_Common_Function.Clear_Grid(grdTCDDetail);
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["TCDID"]), true);
                //Grid New Code

                cmbAmendmentNo.Items.Clear();
                cmbAmendmentNo.SelectedValue = "";

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbType);
                //*** Screen wise changes
                Set_Grid_Value_From_DataSet_Slab(Convert.ToInt32(ViewState["TCDID"]), false);

                cmbType.Enabled = true;
                //cmbSubCategory.Enabled = true;
                //cmbTaxCategory.Enabled = true;
                cmbAppliedOn.Enabled = true;

                foreach (RadComboBoxItem itm in cmbCalculationType.Items)
                {
                    if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_calculationtype.Addition).ToString())
                    {
                        itm.Enabled = true;
                    }
                    if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_calculationtype.Subtraction).ToString())
                    {
                        itm.Enabled = true;
                    }
                    if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_calculationtype.None).ToString())
                    {
                        itm.Enabled = true;
                    }
                }

                txtValue.ReadOnly = false;
                //lblValue.Font.Bold = true;
                //rqfvValue.Enabled = true;

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";
                lblActivatedBy.Text = "";
                lblActivationDate.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";
                //lblRecord_Top.Text = "";
                //txtRecord_Top.Text = "";
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD)] = null;
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["Fi_Acc_MTCD_Dataset_DataAdapter"] = null;
                Session["Fi_Acc_MTCD_Dataset"] = null;
                ViewState["UpdateReferenceData_Slab"] = false;
                ViewState["UpdateReferenceData_Detail"] = false;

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
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
            }
            finally
            {

            }
        }

        #endregion


        #region Set_Search_Component_And_Language_Attribute

        protected void Set_Search_Component_And_Language_Attribute()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD, txtCode, txtCode.ID, imgbtnCode.ID, "", 0, "");
        }

        #endregion

        #region Set_Screen_Default_Information

        protected void Set_Screen_Default_Information()
        {
            cmbRoundingOffTo.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_roundtype);
            cmbType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD, BL_Common.Common.Enum_SoftwareSubComponent.Auto_fi_acc_tcdtype);
            cmbBasis.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD, BL_Common.Common.Enum_SoftwareSubComponent.Auto_fi_acc_tcdbasis);
            cmbCalculationType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD, BL_Common.Common.Enum_SoftwareSubComponent.Auto_fi_acc_calculationtype);
            cmbAppliedOn.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD, BL_Common.Common.Enum_SoftwareSubComponent.Auto_fi_acc_tcdappliedon);
            cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
            chkHasEffectOnNetRate.Checked = true;
        }

        #endregion

        #region Update Record

        private int Update_Record(bool varFromAuthorized)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();
            int varError_Number = 0;

            try
            {
                DataSet Sql_MyDataSet = new DataSet();
                Sql_MyDataSet = (DataSet)Session["Fi_Acc_MTCD_Dataset"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes for parameters
                varError_Number = objWS_Account.FI_ACC_MTCD_Update(Convert.ToInt32(ViewState["TCDID"]),
                   Convert.ToInt32(hdfParentTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentTCDID.Value), 0, 0, txtCode.Text, txtDescription.Text, txtReversalDescription.Text, chkDeactivate.Checked, Convert.ToByte(cmbType.SelectedValue),
                    Convert.ToByte(cmbBasis.SelectedValue), Convert.ToByte(cmbAppliedOn.SelectedValue),
                    Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_tcdaccountrule.Include_In_Item), chkIsFixed.Checked, Convert.ToByte(cmbCalculationType.SelectedValue), chkHasEffectOnNetRate.Checked, chkSupplierIsMandatory.Checked, Convert.ToDecimal(txtValue.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtValue.Text.Trim())),
                    Convert.ToByte(cmbRoundingOffTo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRoundingOffTo.SelectedValue),
                    chkSlabBased.Checked, Convert.ToByte(cmbSlabBasis.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSlabBasis.SelectedValue), txtRemarks.Text,
                    (bool)ViewState["AutomaticNumberingSystem"],
                    Convert.ToBoolean(ViewState["UpdateReferenceData_Slab"]),
                    Convert.ToBoolean(ViewState["UpdateReferenceData_Detail"]),
                    ((Session["Fi_Acc_TCDID_Detail"] as DataSet) == null ? null : (Session["Fi_Acc_TCDID_Detail"] as DataSet)),
                    ((Session["Fi_Acc_TCDSlab_Detail"] as DataSet) == null ? null : (Session["Fi_Acc_TCDSlab_Detail"] as DataSet)),
                    ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD)] as DataSet)),
                    varFromAuthorized);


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
                        Set_Amandment_Combo(Convert.ToByte(ViewState["RecordWise_Max_Amendmentno"]));
                        Set_Control_Value_From_DataSet((Session["Fi_Acc_MTCD_Dataset"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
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
                    //$$$ If Other than Unique Key Violation 
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                    }
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    Set_Operation_Button();
                }
            }
            catch (Exception ex)
            {
                varError_Number = -1;
                ajxmngr.Alert(ex.Message);               
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
            }
            finally
            {
                objWS_Account = null;
            }
            return varError_Number;
        }
        #endregion

        #region Insert Record

        private int Insert_Record(bool varFromAmendment, bool varFromAuthorized, out int varTCDID)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();
            string varTCDCode;
            varTCDID = 0;
            int varError_Number = 0;
            int varOutputParentTCDID = 0;
            try
            {

                varError_Number = objWS_Account.FI_ACC_MTCD_Insert(
                        Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                        Convert.ToInt32(hdfParentTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentTCDID.Value), 0, 0, txtCode.Text, txtDescription.Text, txtReversalDescription.Text, chkDeactivate.Checked,
                        Convert.ToByte(cmbType.SelectedValue),
                        Convert.ToByte(cmbAmendmentNo.SelectedValue == "" ? Convert.ToByte(BL_Common.Common.Const_Zero_Value_In_String_DataType) : Convert.ToByte(cmbAmendmentNo.SelectedValue) + 1), Convert.ToByte(cmbBasis.SelectedValue),
                        Convert.ToByte(cmbAppliedOn.SelectedValue), Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_tcdaccountrule.Include_In_Item),
                        chkIsFixed.Checked, Convert.ToByte(cmbCalculationType.SelectedValue), chkHasEffectOnNetRate.Checked, chkSupplierIsMandatory.Checked,
                        Convert.ToDecimal(txtValue.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtValue.Text.Trim())),
                        Convert.ToByte(cmbRoundingOffTo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRoundingOffTo.SelectedValue),
                        chkSlabBased.Checked, Convert.ToByte(cmbSlabBasis.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSlabBasis.SelectedValue),
                        txtRemarks.Text.Trim(),
                        (bool)ViewState["AutomaticNumberingSystem"],
                        (DataSet)Session["Fi_Acc_TCDID_Detail"],
                        ((Session["Fi_Acc_TCDSlab_Detail"] as DataSet) == null ? null : (Session["Fi_Acc_TCDSlab_Detail"] as DataSet)),
                        ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD)] as DataSet)),
                        varFromAmendment, varFromAuthorized,
                        out varTCDCode, out varTCDID, out varOutputParentTCDID);
                //((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD)] as DataSet))


                //$$$ If insert into database is sucessful
                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate)).ToString();
                        ViewState["TCDCode"] = txtCode.Text;
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }

                    if (varFromAmendment == false)
                    {
                        Clear_Page_Control(true);
                        Set_Operation_Button();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + varTCDCode;
                    }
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
                        if (varFromAmendment == false)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
               
                
                varError_Number = -1;
                if (varFromAmendment == false)
                { 
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                }
            }
            finally
            {
                objWS_Account = null;
            }
            return varError_Number;

        }
        #endregion

        #region Amend Record

        protected int Amend_Record(bool varFromAuthorized)
        {
            DataSet My_Amend_DataSet;
            int varError_Number = 0;
            //Grid New Code

            objWS_Account = new WS_DentaSoft.WS_Account();

            int varTCDID = 0;
            My_Amend_DataSet = Session["Fi_Acc_MTCD_Dataset"] as DataSet;
            try
            {



                if (Check_For_Change() == true || Convert.ToBoolean(ViewState["Detail_Info_Changed"]) == true || Convert.ToBoolean(ViewState["Detail_Info_Changed_Slab"]) == true)
                {
                    objWS_Account = new WS_DentaSoft.WS_Account();

                    varError_Number = Insert_Record(true, varFromAuthorized, out varTCDID);

                    //$$$ If amendment is sucessful
                    if (varError_Number == 0)
                    {

                        ViewState["TCDID"] = varTCDID;
                        ViewState["RecordWise_Max_Amendmentno"] = Convert.ToByte(Convert.ToByte(ViewState["RecordWise_Max_Amendmentno"]) + 1);
                        ViewState["StatusID"] = varFromAuthorized ? Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize) : Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh);

                        if (Update_Into_DataSet() == true)
                        {
                            Set_Amandment_Combo(Convert.ToByte(ViewState["RecordWise_Max_Amendmentno"]));
                            Set_Control_Value_From_DataSet((Session["Fi_Acc_MTCD_Dataset"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                            Set_Operation_Button();
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendedSuccessfully]["Description"].ToString();

                            if (varFromAuthorized)
                            {
                                cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                                ViewState["StatusID"] = cmbStatus.SelectedValue;
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Amend_Activate_Successful]["Description"].ToString();
                            }
                            else
                            {
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendedSuccessfully]["Description"].ToString();
                            }
                        }
                        //$$$ If update into dataset is not sucessful
                        else
                        {
                            Clear_Page_Control();
                            Set_Operation_Button();
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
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
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendmentFail]["Description"].ToString());
                        }
                        Set_Operation_Button();
                    }
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UnChangedRecord]["Description"].ToString());
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendmentFail]["Description"].ToString());
            }
            finally
            {
                objWS_Account = null;
            }
            return varError_Number;
        }
        #endregion

        #region Fill_Combo

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_fi_acc_tcdtype, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_tcdtaxcategory.Regular), objLogin_Information.LoginLanguageID, true);
            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbTaxCategory, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_fi_acc_tcdtaxcategory, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbBasis, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_fi_acc_tcdbasis, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCalculationType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_fi_acc_calculationtype, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbRoundingOffTo, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_roundtype, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAppliedOn, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_fi_acc_tcdappliedon, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD, objLogin_Information.LoginLanguageID, true);
        }

        #endregion

        //protected void Set_MultiLanguage_Attribute()
        //{
        //    btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD) + ",'" + ViewState["TCDID"].ToString() + "',0,0,true,0)");
        //}

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD) + ",'" + ViewState["TCDID"].ToString() + "',0,0,true,0)", true);
        }

        protected void Page_PreLoad(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                Session[BL_Common.Common.Const_Search_Component_Session] = null;
                Session["Fi_Acc_MTCD_Screen_Initial_Information_Session"] = null;
                Session["Fi_Acc_MTCDSlab_Dataset"] = null;
                Session["Fi_Acc_MTCDSlab_DataAdapter"] = null;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            if (!Page.IsPostBack)
            {
                objWS_Account = new WS_DentaSoft.WS_Account();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {

                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_Account.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["Fi_Acc_MTCD_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD, hlnkHelp);
                    Set_Validator_Error_Message();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmMTCDDetails);

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["TCDID"] = 0;
                    hdfParentTCDID.Value = "";
                    ViewState["Set_Edit_Delete_Column_TCDSlab"] = true;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["TCDID"]), true);
                    Set_Grid_Value_From_DataSet_Slab(Convert.ToInt32(ViewState["TCDID"]), true);
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdTCDDetail, null);
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdTCDSlabDetail, null);

                    Set_Operation_Button();
                    Fill_Combo();

                    Set_Screen_Default_Information();
                    ViewState["StatusID"] = Convert.ToByte(cmbStatus.SelectedValue);
                    ViewState["RecordWise_Max_Amendmentno"] = 0;
                    ViewState["Search_From_TextChange"] = false;
                    ViewState["UpdateReferenceData_Slab"] = false;
                    ViewState["UpdateReferenceData_Detail"] = false;

                    Set_Search_Component_And_Language_Attribute();
                    //*** Screen wise changes set focus on first control of page.
                    //$$$ If code generation setting is automatic.


                    if (SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows.Count > 0)
                    {
                        if (((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtype"] == false) && ((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtypeIsDefault"] == false))
                        {
                            rqfvCode.Enabled = false;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
                            ViewState["AutomaticNumberingSystem"] = true;
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                            ViewState["AutomaticNumberingSystem"] = false;
                        }
                    }

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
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
            if (Page.IsValid)
            {

                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_Account = new WS_DentaSoft.WS_Account();
                    //string varTCDCode;
                    int varTCDID = 0;
                    int varError_Number = 0;

                    try
                    {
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
                                        }
                                    }
                                    else
                                    {
                                        varError_Number = Insert_Record(false, false, out varTCDID);

                                    }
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
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                        }
                                    }
                                    if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Activate)
                                    {
                                        Amend_Record(false);
                                    }
                                }
                                break;
                            case (byte)BL_Common.Common.Enum_Common_Status.Activate:
                                {
                                    if ((bool)(Session["Fi_Acc_MTCD_Dataset"] as DataSet).Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[(int)ViewState["DataSet_RowCounter"]]["Deactivate"] == false && chkDeactivate.Checked == true || (bool)(Session["Fi_Acc_MTCD_Dataset"] as DataSet).Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[(int)ViewState["DataSet_RowCounter"]]["Deactivate"] == true && chkDeactivate.Checked == false)
                                    {
                                        Update_Record(false);
                                        if (varError_Number == 0)
                                        {
                                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Activated_Succesfull]["Description"].ToString();
                                        }
                                        else
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Activated_Fail]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                                        }
                                    }
                                    else
                                    {
                                        Update_Record(true);
                                    }
                                }
                                break;
                        }

                    }
                    catch (Exception ex)
                    {
                        
                        // //$$$ If Screen is in edit mode
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            ajxmngr.Alert(ex.Message);
                            //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                        }
                        //$$$ If Screen is in insert mode
                        else
                        {
                            ajxmngr.Alert(ex.Message);
                            //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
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

        protected void btnSaveAndActivate_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndActivate) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    int varError_Number = 0;
                    int varTCDID = 0;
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
                                varError_Number = Insert_Record(false, true, out varTCDID);
                                if (varError_Number == 0)
                                {
                                    Clear_Page_Control();
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[Convert.ToByte(BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Activate_Successful)]["Description"].ToString() + ViewState["TCDCode"];
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Activate_Fail]["Description"].ToString());
                                }
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Amend:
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
            objWS_Account = new WS_DentaSoft.WS_Account();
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
                    SearchResult = objWS_Account.FI_ACC_MTCD_Search(0, 0, 0, 0, txtCode.Text.Trim(), txtDescription.Text, txtReversalDescription.Text, 0, 0, false, 0, 0, 0, 0, "", false, true,
                             out Sql_MyDataSet, out SQL_MyDataAdapter);

                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchResult = objWS_Account.FI_ACC_MTCD_Search(0, Convert.ToByte(cmbStatus.SelectedValue), 0, 0,
                             txtCode.Text.Trim(), txtDescription.Text, txtReversalDescription.Text,
                             Convert.ToByte(cmbType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbType.SelectedValue),
                             Convert.ToByte(cmbAmendmentNo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAmendmentNo.SelectedValue),
                             false,
                             Convert.ToByte(cmbBasis.SelectedValue),
                             Convert.ToByte(cmbAppliedOn.SelectedValue),
                             Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_tcdaccountrule.Include_In_Item), Convert.ToByte(cmbCalculationType.SelectedValue),
                             txtRemarks.Text, chkDeactivate.Checked, false,
                             out Sql_MyDataSet, out SQL_MyDataAdapter);
                }

                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["Fi_Acc_MTCD_Dataset"] = Sql_MyDataSet;
                    Session["Fi_Acc_MTCD_Dataset_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                    ViewState["ScreenInEditMode"] = true;

                    Set_Amandment_Combo(Convert.ToByte(Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[pvarDataSet_RowCounter]["Amendmentno"]));
                    Set_Control_Value_From_DataSet((Session["Fi_Acc_MTCD_Dataset"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                    Set_Operation_Button();

                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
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
                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                try
                {
                    Sql_MyDataSet = (DataSet)Session["Fi_Acc_MTCD_Dataset"];
                    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows.Count;
                    int varDeletedTCDID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[pvarDataSet_RowCounter]["TCDID"];
                    int varDeletedParentTCDID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[pvarDataSet_RowCounter]["ParentTCDID"];
                    //$$$ If delete from dataset is successful
                    if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        if (Delete_From_DataSet(Sql_MyDataSet) == true)
                        {
                            //*** Screen wise changes for parameter
                            varError_Number = objWS_Account.FI_ACC_MTCD_Delete(varDeletedTCDID, varDeletedParentTCDID);

                            //$$$ If delete from database is successful
                            if (varError_Number == 0)
                            {
                                Sql_MyDataSet.AcceptChanges();
                                Session["Fi_Acc_MTCD_Dataset"] = Sql_MyDataSet;
                                if (cmbAmendmentNo.Items.Count == 0)
                                {
                                    //$$$ If only one record was present and that was deleted suceessfully.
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
                                        Set_Operation_Button();

                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                                    }
                                }
                                else
                                {
                                    BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
                                    SearchResult = objWS_Account.FI_ACC_MTCD_Search(0, 0, 0, 0, txtCode.Text.Trim(), txtReversalDescription.Text, "", 0, 0, false, 0, 0, 0, 0, "", false, true, out Sql_MyDataSet, out SQL_MyDataAdapter);
                                    //$$$ If in search system found records
                                    if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                    {
                                        Set_Control_Value_From_DataSet(Sql_MyDataSet, pvarDataSet_RowCounter, false);
                                        Set_Amandment_Combo(Convert.ToByte(ViewState["RecordWise_Max_Amendmentno"]));
                                        Set_Operation_Button();
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                                    }
                                    //$$$ If in search system not found record
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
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
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                            }
                        }
                        //$$$ If delete from dataset is not successful
                        else
                        {

                            Sql_MyDataSet.RejectChanges();
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                        }
                    }
                }
                catch (Exception ex)
                {
                    Sql_MyDataSet.RejectChanges();
                    ajxmngr.Alert(ex.Message);
                    
                    //  ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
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

                Set_Amandment_Combo(Convert.ToByte((Session["Fi_Acc_MTCD_Dataset"] as DataSet).Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[(int)ViewState["DataSet_RowCounter"]]["Amendmentno"]));
                Set_Control_Value_From_DataSet((Session["Fi_Acc_MTCD_Dataset"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                Set_Operation_Button();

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

                Set_Amandment_Combo(Convert.ToByte((Session["Fi_Acc_MTCD_Dataset"] as DataSet).Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[(int)ViewState["DataSet_RowCounter"]]["Amendmentno"]));
                Set_Control_Value_From_DataSet((Session["Fi_Acc_MTCD_Dataset"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                Set_Operation_Button();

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
                Sql_MyDataSet = (DataSet)Session["Fi_Acc_MTCD_Dataset"];


                varMoveToRecordCounter = Convert.ToInt16(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRecord.Text)) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt16(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRecord.Text)) - 1;
                    Set_Amandment_Combo(Convert.ToByte((Session["Fi_Acc_MTCD_Dataset"] as DataSet).Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[(int)ViewState["DataSet_RowCounter"]]["Amendmentno"]));
                    Set_Control_Value_From_DataSet((Session["Fi_Acc_MTCD_Dataset"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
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
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRecord);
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
               
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
            }
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            //$$$ If Screen in edit mode
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            try
            {
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["Fi_Acc_MTCD_Dataset_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["Fi_Acc_MTCD_Dataset"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        }
                        Set_Amandment_Combo(Convert.ToByte((Session["Fi_Acc_MTCD_Dataset"] as DataSet).Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[(int)ViewState["DataSet_RowCounter"]]["Amendmentno"]));
                        Set_Control_Value_From_DataSet((Session["Fi_Acc_MTCD_Dataset"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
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

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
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
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Type"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                (Session["Fi_Acc_TCDID_Detail"] as DataSet).Tables[0].Rows.Clear();
                                grdTCDDetail.Rebind();
                                ViewState["UpdateReferenceData_Detail"] = true;
                            }
                            else
                            {
                                cmbCalculationType.SelectedValue = Convert.ToByte(ViewState["CalculationType_Old"]).ToString();
                                cmbType.SelectedValue = Convert.ToByte(ViewState["Type_Old"]).ToString();
                                ViewState["UpdateReferenceData_Detail"] = false;
                            }

                            ViewState["ConfirmationPostBack_Type"] = false;
                            if (Convert.ToByte(cmbType.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Discount)
                            {
                                cmbCalculationType.SelectedValue = Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_calculationtype.Subtraction).ToString();
                                chkHasEffectOnNetRate.Checked = true;
                                chkHasEffectOnNetRate.Enabled = false;
                            }
                            else
                            {
                                chkHasEffectOnNetRate.Enabled = true;
                            }

                            if (Convert.ToByte(cmbType.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Charge)
                            {
                                chkSupplierIsMandatory.Enabled = true;
                            }
                            else
                            {
                                chkSupplierIsMandatory.Checked = false;
                                chkSupplierIsMandatory.Enabled = false;
                            }

                            if (Convert.ToByte(cmbType.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Tax || Convert.ToByte(cmbType.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Charge)
                            {
                                foreach (RadComboBoxItem itm in cmbCalculationType.Items)
                                {
                                    if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_calculationtype.Addition).ToString())
                                    {
                                        itm.Enabled = true;
                                    }
                                    if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_calculationtype.Subtraction).ToString())
                                    {
                                        itm.Enabled = false;
                                    }
                                    if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_calculationtype.None).ToString())
                                    {
                                        itm.Enabled = true;
                                    }
                                }
                            }

                            if (Convert.ToByte(cmbType.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Discount)
                            {
                                foreach (RadComboBoxItem itm in cmbCalculationType.Items)
                                {
                                    if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_calculationtype.Addition).ToString())
                                    {
                                        itm.Enabled = false;
                                    }
                                    if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_calculationtype.Subtraction).ToString())
                                    {
                                        itm.Enabled = true;
                                    }
                                    if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_calculationtype.None).ToString())
                                    {
                                        itm.Enabled = false;
                                    }
                                }
                            }
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbType.ID.ToString(), false);
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_AppliedOn"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                (Session["Fi_Acc_TCDID_Detail"] as DataSet).Tables[0].Rows.Clear();
                                grdTCDDetail.Rebind();
                                ViewState["UpdateReferenceData_Detail"] = true;
                            }
                            else
                            {
                                cmbAppliedOn.SelectedValue = Convert.ToByte(ViewState["AppliedOn_Old"]).ToString();
                                ViewState["UpdateReferenceData_Detail"] = false;
                            }
                            ViewState["ConfirmationPostBack_AppliedOn"] = false;
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbAppliedOn.ID.ToString(), false);
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_SlabBased"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet_Slab(0, false);
                                cmbSlabBasis.Items.Clear();

                                txtValue.ReadOnly = false;
                                rqfvSlabBasis.Enabled = false;
                                lblSlabBasis.Font.Bold = false;
                                //rqfvValue.Enabled = true;
                                //lblValue.Font.Bold = true;
                                ViewState["UpdateReferenceData_Slab"] = true;
                            }
                            else
                            {
                                chkSlabBased.Checked = true;
                                rqfvSlabBasis.Enabled = true;
                                lblSlabBasis.Font.Bold = true;
                                txtValue.ReadOnly = true;
                                //rqfvValue.Enabled = false;
                                //lblValue.Font.Bold = false;
                                ViewState["UpdateReferenceData_Slab"] = false;
                            }
                            ViewState["ConfirmationPostBack_SlabBased"] = false;
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, chkSlabBased.ID.ToString(), false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdTCDSlabDetail.ID.ToString(), false);
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_SlabBasis"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                (Session["Fi_Acc_TCDSlab_Detail"] as DataSet).Tables[0].Rows.Clear();
                                grdTCDSlabDetail.Rebind();
                                ViewState["UpdateReferenceData_Slab"] = true;
                            }
                            else
                            {
                                cmbSlabBasis.SelectedValue = ViewState["SlabBasisID_Old"].ToString();
                                ViewState["UpdateReferenceData_Slab"] = false;
                            }
                            ViewState["ConfirmationPostBack_SlabBasis"] = false;
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbSlabBasis.ID.ToString(), false);
                        }
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD);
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
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD:
                                        {
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                //string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
                                                if (varSearchComponent_Grid[2] == grdTCDDetail.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdTCDDetail_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdTCDDetail_TCDCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdTCDDetail_ParentTCDID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdTCDDetail_TCDCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdTCDDetail_TCD].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdTCDDetail_TCDTypeID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdTCDDetail_TCDType].Controls[0] as TextBox);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                                        hdfSearchComponent.Value = "";
                                                    }
                                                    Session["grdTCDDetail_Row"] = null;
                                                }
                                            }
                                            else
                                            {
                                                if (varSearchComponent[2].ToString() == txtCode.ID.ToString())
                                                {
                                                    varControlArrayList.Add(txtCode);
                                                    varControlArrayList.Add(txtDescription);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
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
                                        }
                                        break;
                                    //case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom:
                                    //    {
                                    //        if (varSearchComponent[1].ToString() == txtUOMCode.ID.ToString())
                                    //        {
                                    //            varControlArrayList.Add(hdfUOMID);
                                    //            varControlArrayList.Add(txtUOMCode);
                                    //            varControlArrayList.Add(txtUOM);
                                    //            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                    //            if (hdfUOMID.Value != "")
                                    //            {
                                    //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRoundingOffTo);
                                    //                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr,cmbRoundingOffTo);
                                    //            }
                                    //            else
                                    //            {
                                    //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtUOMCode);
                                    //                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr,txtUOMCode);
                                    //            }
                                    //        }
                                    //    }
                                    //    break;
                                }
                            }
                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                    }
                    break;
            }
        }

        //Grid New Code
        //$$$ In this readonly column information is getting set as well as if user deletes or remove delete checked any record based on this then edit column image should changed.
        protected void grdTCDDetail_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdTCDDetail.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(  grdTCDDetail, (Session["Fi_Acc_TCDID_Detail"] as DataSet).Tables[pconstDataSet_Table_Fi_Acc_MTCDDetail], pconst_grdTCDDetail_Edit, pconst_grdTCDDetail_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }

        //Grid New Code
        protected void grdTCDDetail_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdTCDDetail.DataSource = (DataSet)Session["Fi_Acc_TCDID_Detail"];
            }
        }

        //Grid New Code
        //$$$ Sets edit grid row controls style property as per requirement.
        protected void grdTCDDetail_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdTCDDetail, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdTCDDetail, e, BL_Common.Common.Enum_SoftwareComponent.Account);
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                (item[pconst_grdTCDDetail_TCDType].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdTCDDetail_TCDType].Controls[0] as TextBox).BorderStyle = BorderStyle.None;


                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdTCDDetail_TCDCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdTCDDetail_TCD].Controls[0] as TextBox));
                }
            }
            //if (e.Item is GridCommandItem)
            //{
            //    hdfFixedColumnText1.Value = pconst_grdTCDDetail_TCDCode + "," + pconst_grdTCDDetail_TCD + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            //    BL_Common.MultiLanguage.Get_OtherLanguage_DetailText(Session, (Session["Fi_Acc_MTCD_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], (e.Item as GridCommandItem), (byte)BL_Common.Common.Auto_Commom_ControlState.Zero);
            //}
        }

        //Grid New Code        
        protected void grdTCDDetail_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdTCDDetail_Row"] = e;
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdTCDDetail_TCDCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdTCDDetail_TCDCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtTCDCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdTCDDetail.Columns[pconst_grdTCDDetail_ColIndex_TCD].UniqueName].Controls[0] as TextBox), true, Session, "False", null, BL_Common.Common.Enum_SituationID.Two, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD, ((e.Item as GridEditableItem)[pconst_grdTCDDetail_TCDCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdTCDDetail_TCDCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdTCDDetail.ID);
                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdTCDDetail_TCD].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdTCDDetail_TCD].Controls[0] as TextBox).TextChanged += new EventHandler(txtTCDCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdTCDDetail.Columns[pconst_grdTCDDetail_ColIndex_TCD].UniqueName].Controls[0] as TextBox), true, Session, "False", null, BL_Common.Common.Enum_SituationID.Two, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD, ((e.Item as GridEditableItem)[pconst_grdTCDDetail_TCD].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdTCDDetail_TCD.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdTCDDetail.ID);
                }
            }
        }

        protected void ClearGrid(GridEditableItem varGridEditableItem)
        {
            (varGridEditableItem[pconst_grdTCDDetail_ParentTCDID].Controls[0] as RadNumericTextBox).Text = "";
            (varGridEditableItem[pconst_grdTCDDetail_TCDCode].Controls[0] as TextBox).Text = "";
            (varGridEditableItem[pconst_grdTCDDetail_TCD].Controls[0] as TextBox).Text = "";
            (varGridEditableItem[pconst_grdTCDDetail_TCDType].Controls[0] as TextBox).Text = "";
            //(varGridEditableItem[pconst_grdTCDDetail_Basis].Controls[0] as TextBox).Text = "";
            //(varGridEditableItem[pconst_grdTCDDetail_Value].Controls[0] as RadNumericTextBox).Text = "";
            //(varGridEditableItem[pconst_grdTCDDetail_AccountRule].Controls[0] as TextBox).Text = "";
        }

        protected void txtTCDCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToByte(cmbType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Tax) || Convert.ToByte(cmbType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Charge))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdTCDDetail_TCDCode.ToString()), out My_DataRow);
            }
            else
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdTCDDetail_TCDCode.ToString()), out My_DataRow, 0, 0, (sender as TextBox).Text, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Discount), false, false, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two));
            }
            (varGridEditableItem[pconst_grdTCDDetail_ParentTCDID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdTCDDetail_TCDCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdTCDDetail_TCD].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            (varGridEditableItem[pconst_grdTCDDetail_TCDTypeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["TCDTypeID"].ToString();
            (varGridEditableItem[pconst_grdTCDDetail_TCDType].Controls[0] as TextBox).Text = My_DataRow["TCDType"].ToString();

            if ((varGridEditableItem[pconst_grdTCDDetail_ParentTCDID].Controls[0] as RadNumericTextBox).Text == "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdTCDDetail_TCDCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdTCDDetail_TCD].Controls[0] as TextBox));
                }
            }
            ViewState["SearchComponentButtonClicked"] = false;
            hdfSearchComponent.Value = "";
        }

        protected void grdTCDDetail_ItemCommand(object source, GridCommandEventArgs e)
        {
            if (grdTCDDetail.MasterTableView.IsItemInserted == true && (e.CommandName == RadGrid.InitInsertCommandName))
            {
                ViewState["Set_Edit_Delete_Column"] = false;
                e.Canceled = true;
                return;
            }

            if (e.CommandName == RadGrid.InitInsertCommandName)
            {
                if (Convert.ToByte(cmbType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbType.SelectedValue) != 0)
                {
                    if (Convert.ToByte(cmbAppliedOn.SelectedValue) != Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_tcdappliedon.OtherTCD))
                    {
                        e.Canceled = true;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAppliedOn);
                        ajxmngr.Alert((Session["Fi_Acc_MTCD_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                    }
                }
                else
                {
                    e.Canceled = true;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbType);
                    ajxmngr.Alert((Session["Fi_Acc_MTCD_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString());
                }

            }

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
                Session["Fi_Acc_TCDID_Detail"] = null;
                Session["Fi_Acc_TCDID_Detail"] = (Session["Fi_Acc_TCDID_Detail_Original"] as DataSet).Copy();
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
                    if (grdTCDDetail.EditItems.Count != 0)
                    {
                        e.Canceled = true;
                    }
                }
            }
        }

        //Grid New Code
        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdTCDDetail_ParentTCDID)
                {
                    ajxmngr.Alert((Session["Fi_Acc_MTCD_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdTCDDetail, varItemIndex, pconst_grdTCDDetail_TCDCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdTCDDetail, varItemIndex, pconst_grdTCDDetail_TCD, false);
                    }
                }
                if (varColumnUniqueName == pconst_grdTCDSlabDetail_TCDValue)
                {
                    ajxmngr.Alert((Session["Fi_Acc_MTCD_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdTCDSlabDetail, varItemIndex, pconst_grdTCDSlabDetail_TCDValue, false);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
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
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["Fi_Acc_TCDID_Detail"];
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
                        if (e.Canceled == false)
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                DataSet_Row[pconst_grdTCDDetail_Delete] = false;
                                DataSet_Row[pconst_grdTCDDetail_TCDDetailID] = 0;
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);
                                ViewState["Detail_Info_Changed"] = true;
                                Session["Fi_Acc_TCDID_Detail"] = SQL_MyDataSet_Detail_Information;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdTCDDetail_Edit] = true;
                                if (DataSet_Row[pconst_grdTCDDetail_ParentTCDID.Remove(pconst_grdTCDDetail_ParentTCDID.Length - 1)] != (Session["Fi_Acc_TCDID_Detail"] as DataSet).Tables[0].Rows[e.Item.ItemIndex][pconst_grdTCDDetail_ParentTCDID.Remove(pconst_grdTCDDetail_ParentTCDID.Length - 1)])
                                {
                                    ViewState["Detail_Info_Changed"] = true;
                                }
                                else
                                {
                                    ViewState["Detail_Info_Changed"] = false;
                                }
                                Session["Fi_Acc_TCDID_Detail"] = SQL_MyDataSet_Detail_Information;
                            }

                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdTCDDetail.Items.Count + " );", true);
                        }
                    }
                }
                else
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["Fi_Acc_TCDID_Detail"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdTCDDetail_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdTCDDetail_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdTCDDetail_Delete].ToString()));

                    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdTCDDetail_Delete] != (Session["Fi_Acc_TCDID_Detail"] as DataSet).Tables[0].Rows[e.Item.ItemIndex][pconst_grdTCDDetail_Delete])
                    {
                        ViewState["Detail_Info_Changed"] = true;
                    }
                    else
                    {
                        ViewState["Detail_Info_Changed"] = false;
                    }
                    Session["Fi_Acc_TCDID_Detail"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                   //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        //protected void cmbTaxCategory_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    if (cmbTaxCategory.SelectedValue != "")
        //    {
        //        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSubCategory, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_fi_acc_tcdsubcategory, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToByte(cmbTaxCategory.SelectedValue), (byte)objLogin_Information.LoginLanguageID, true);
        //        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_fi_acc_tcdtype, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToByte(cmbTaxCategory.SelectedValue), (byte)objLogin_Information.LoginLanguageID, true);
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSubCategory);

        //    }
        //    else
        //    {
        //        cmbSubCategory.Items.Clear();
        //        cmbType.Items.Clear();
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbTaxCategory);
        //    }

        //}

        private bool Check_For_Change()
        {
            try
            {
                DataSet Sql_MyDataSet = (DataSet)Session["Fi_Acc_MTCD_Dataset"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                if (
                        cmbBasis.SelectedValue != Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[pvarDataSet_RowCounter]["TCDBasisID"].ToString() ||
                        cmbAppliedOn.SelectedValue != Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[pvarDataSet_RowCounter]["TCDAppliedOnID"].ToString() ||
                        cmbCalculationType.SelectedValue != Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[pvarDataSet_RowCounter]["CalculationTypeID"].ToString() ||
                        cmbSlabBasis.SelectedValue != Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[pvarDataSet_RowCounter]["SlabBasisID"].ToString() ||
                        Convert.ToDecimal(txtValue.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtValue.Text)) != Convert.ToDecimal(Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[pvarDataSet_RowCounter]["Value"]) ||
                        cmbRoundingOffTo.SelectedValue != Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[pvarDataSet_RowCounter]["RoundTypeID"].ToString() ||
                        chkSlabBased.Checked != Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[pvarDataSet_RowCounter]["SlabBased"]) ||
                        chkHasEffectOnNetRate.Checked != Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[pvarDataSet_RowCounter]["HasEffectOnNetRate"]) ||
                        chkSupplierIsMandatory.Checked != Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[pvarDataSet_RowCounter]["SupplierIsMandatory"]) ||
                        chkIsFixed.Checked != Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows[pvarDataSet_RowCounter]["IsFixed"])
                    )
                {
                    return true;
                }

                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void cmbAmendmentNo_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (cmbAmendmentNo.SelectedValue == ViewState["RecordWise_Max_Amendmentno"].ToString())
            {
                Set_Amandment_Combo(Convert.ToByte(ViewState["RecordWise_Max_Amendmentno"]));
                Set_Control_Value_From_DataSet((Session["Fi_Acc_MTCD_Dataset"] as DataSet), (int)ViewState["DataSet_RowCounter"], false);
                Set_Operation_Button();
            }
            else
            {
                objWS_Account = new WS_DentaSoft.WS_Account();
                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                DataSet Sql_MyDataSet = new DataSet();
                BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

                try
                {
                    //*** Screen wise changes for parameter
                    SearchResult = objWS_Account.FI_ACC_MTCD_Search(0, 0, 0, 0, txtCode.Text.Trim(), "", "", 0, Convert.ToByte(cmbAmendmentNo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAmendmentNo.SelectedValue), true, 0, 0, 0, 0, "", false, true, out Sql_MyDataSet, out SQL_MyDataAdapter);

                    //$$$ If in search system found records
                    if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        Set_Control_Value_From_DataSet(Sql_MyDataSet, BL_Common.Common.Const_On_First_Record, false);
                        Set_Operation_Button();
                        lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCD].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();

                        btnSave.Enabled = false;
                        btnSaveAndActivate.Enabled = false;
                    }
                    //$$$ If in search system not found record
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                }
                finally
                {
                    objWS_Account = null;
                    Sql_MyDataSet = null;

                    SQL_MyDataAdapter = null;
                }
            }
        }

        protected void cmbType_SelectedIndexChanged(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);

            ViewState["CalculationType_Old"] = Convert.ToByte(cmbCalculationType.SelectedValue);
            if (grdTCDDetail.MasterTableView.Items.Count > 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session["Fi_Acc_MTCD_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_Type"] = true;
                return;
            }
            else
            {
                ViewState["Type_Old"] = Convert.ToByte(cmbType.SelectedValue);

                if (Convert.ToByte(cmbType.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Discount)
                {
                    cmbCalculationType.SelectedValue = Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_calculationtype.Subtraction).ToString();
                    chkHasEffectOnNetRate.Checked = true;
                    chkHasEffectOnNetRate.Enabled = false;
                }
                else
                {
                    chkHasEffectOnNetRate.Enabled = true;
                }

                if (Convert.ToByte(cmbType.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Charge)
                {
                    chkSupplierIsMandatory.Enabled = true;
                }
                else
                {
                    chkSupplierIsMandatory.Checked = false;
                    chkSupplierIsMandatory.Enabled = false;
                }

                if (Convert.ToByte(cmbType.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Tax || Convert.ToByte(cmbType.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Charge)
                {
                    cmbCalculationType.SelectedValue = Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_calculationtype.Addition).ToString();
                    foreach (RadComboBoxItem itm in cmbCalculationType.Items)
                    {
                        if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_calculationtype.Addition).ToString())
                        {
                            itm.Enabled = true;
                        }
                        if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_calculationtype.Subtraction).ToString())
                        {
                            itm.Enabled = false;
                        }
                        if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_calculationtype.None).ToString())
                        {
                            itm.Enabled = true;
                        }
                    }
                }

                if (Convert.ToByte(cmbType.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Discount)
                {
                    foreach (RadComboBoxItem itm in cmbCalculationType.Items)
                    {
                        if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_calculationtype.Addition).ToString())
                        {
                            itm.Enabled = false;
                        }
                        if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_calculationtype.Subtraction).ToString())
                        {
                            itm.Enabled = true;
                        }
                        if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_calculationtype.None).ToString())
                        {
                            itm.Enabled = false;
                        }
                    }
                }
            }
        }

        protected void cmbAppliedOn_SelectedIndexChanged(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCalculationType);
            if (Convert.ToByte(cmbAppliedOn.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAppliedOn.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_tcdappliedon.OtherTCD))
            {
                cmbBasis.SelectedValue = Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Percentage).ToString();
                ViewState["AppliedOn_Old"] = Convert.ToByte(cmbAppliedOn.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAppliedOn.SelectedValue);
                ViewState["Basis_Old"] = Convert.ToByte(cmbBasis.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbBasis.SelectedValue);
            }
            else
            {
                ViewState["Basis_Old"] = Convert.ToByte(cmbBasis.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbBasis.SelectedValue);
                if (grdTCDDetail.MasterTableView.Items.Count > 0)
                {
                    BL_Common.Error_Message.ShowConfirm((Session["Fi_Acc_MTCD_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                    ViewState["ConfirmationPostBack_AppliedOn"] = true;
                }
                else
                {
                    ViewState["AppliedOn_Old"] = Convert.ToByte(cmbAppliedOn.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAppliedOn.SelectedValue);
                }
            }
        }

        protected void chkSlabBased_CheckChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            txtValue.Text = "";
            if (chkSlabBased.Checked == true)
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSlabBasis, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_fi_acc_tcdslabbasis, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, false, true);

                txtValue.ReadOnly = true;
                //rqfvValue.Enabled = false;
                //lblValue.Font.Bold = false;

                rqfvSlabBasis.Enabled = true;
                lblSlabBasis.Font.Bold = true;
            }
            else
            {
                if (Session["Fi_Acc_TCDSlab_Detail"] != null)
                {
                    if ((Session["Fi_Acc_TCDSlab_Detail"] as DataSet).Tables[0].Rows.Count > 0)
                    {
                        BL_Common.Error_Message.ShowConfirm((Session["Fi_Acc_MTCD_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                        ViewState["ConfirmationPostBack_SlabBased"] = true;
                        return;

                    }
                }
                cmbSlabBasis.Items.Clear();
                txtValue.ReadOnly = false;
                //rqfvValue.Enabled = true;
                //lblValue.Font.Bold = true;

                rqfvSlabBasis.Enabled = false;
                lblSlabBasis.Font.Bold = false;
            }
        }

        protected void cmbSlabBasis_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Session["Fi_Acc_TCDSlab_Detail"] != null)
            {
                if ((Session["Fi_Acc_TCDSlab_Detail"] as DataSet).Tables[0].Rows.Count > 0 || grdTCDSlabDetail.MasterTableView.IsItemInserted == true)
                {
                    BL_Common.Error_Message.ShowConfirm((Session["Fi_Acc_MTCD_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                    ViewState["ConfirmationPostBack_SlabBasis"] = true;

                }
                else
                {
                    ViewState["SlabBasis_Old"] = cmbSlabBasis.SelectedValue;
                }
            }
            else
            {
                ViewState["SlabBasis_Old"] = cmbSlabBasis.SelectedValue;
            }
        }

        protected void imgbtnCode_Click(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD, txtCode.Text.Trim(), true, true, txtCode.ID, out My_DataRow);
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

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdTCDDetail_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtTCDCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdTCDDetail_TCDCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtTCDCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdTCDDetail_TCD].Controls[0] as TextBox), e);
                    }
                }
            }
        }

        //tcd slab grid code*******

        #region TCD Slab Grid

        //Grid New MinimumQuantity
        //$$$ In this readonly column information is getting set as well as if user deletes or remove delete checked any record based on this then edit column image should changed.
        protected void grdTCDSlabDetail_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column_TCDSlab"] == true)
            {
                for (int i = 0; i < grdTCDSlabDetail.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdTCDSlabDetail, (Session["Fi_Acc_TCDSlab_Detail"] as DataSet).Tables[pconstDataSet_Table_Fi_Acc_MTCDSlabDetail], pconst_grdTCDSlabDetail_Edit, pconst_grdTCDSlabDetail_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column_TCDSlab"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, null, grdTCDDetail,
                pconst_grdTCDSlabDetail_MinimumQuantity,
                pconst_grdTCDSlabDetail_MaximumQuantity,
                pconst_grdTCDSlabDetail_MinimumValue,
                pconst_grdTCDSlabDetail_MaximumValue,
                pconst_grdTCDSlabDetail_CreationDate,
                pconst_grdTCDSlabDetail_ModificationDate);
        }

        //Grid New MinimumQuantity
        protected void grdTCDSlabDetail_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdTCDSlabDetail.DataSource = (DataSet)Session["Fi_Acc_TCDSlab_Detail"];
            }
        }

        protected void grdTCDSlabDetail_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdTCDSlabDetail, e, BL_Common.Common.Enum_SoftwareComponent.Finance);
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, true, pconst_grdTCDSlabDetail_MinimumQuantity, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, true, pconst_grdTCDSlabDetail_MaximumQuantity, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, true, pconst_grdTCDSlabDetail_MinimumValue, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, true, pconst_grdTCDSlabDetail_MaximumValue, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, true, pconst_grdTCDSlabDetail_TCDValue, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);

                if (Convert.ToInt32(cmbSlabBasis.SelectedValue) == (int)BL_Common.Common.Enum_Auto_fi_acc_slabbasis.TotalQuantity)
                {
                    (item[pconst_grdTCDSlabDetail_MinimumQuantity].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdTCDSlabDetail_MinimumQuantity].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;

                    (item[pconst_grdTCDSlabDetail_MaximumQuantity].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdTCDSlabDetail_MaximumQuantity].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;

                    (item[pconst_grdTCDSlabDetail_MinimumValue].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdTCDSlabDetail_MinimumValue].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    (item[pconst_grdTCDSlabDetail_MinimumValue].Controls[0] as TextBox).TabIndex = -1;

                    (item[pconst_grdTCDSlabDetail_MaximumValue].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdTCDSlabDetail_MaximumValue].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    (item[pconst_grdTCDSlabDetail_MaximumValue].Controls[0] as TextBox).TabIndex = -1;

                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdTCDSlabDetail, e, BL_Common.Common.Enum_SoftwareComponent.Finance, (item[pconst_grdTCDSlabDetail_MinimumQuantity].Controls[0] as TextBox), (item[pconst_grdTCDSlabDetail_TCDValue].Controls[0] as TextBox));
                }
                else if (Convert.ToInt32(cmbSlabBasis.SelectedValue) == (int)BL_Common.Common.Enum_Auto_fi_acc_slabbasis.TotalValue)
                {
                    (item[pconst_grdTCDSlabDetail_MinimumQuantity].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdTCDSlabDetail_MinimumQuantity].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    (item[pconst_grdTCDSlabDetail_MinimumQuantity].Controls[0] as TextBox).TabIndex = -1;

                    (item[pconst_grdTCDSlabDetail_MaximumQuantity].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdTCDSlabDetail_MaximumQuantity].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    (item[pconst_grdTCDSlabDetail_MaximumQuantity].Controls[0] as TextBox).TabIndex = -1;

                    (item[pconst_grdTCDSlabDetail_MinimumValue].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdTCDSlabDetail_MinimumValue].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;

                    (item[pconst_grdTCDSlabDetail_MaximumValue].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdTCDSlabDetail_MaximumValue].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;

                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdTCDSlabDetail, e, BL_Common.Common.Enum_SoftwareComponent.Finance, (item[pconst_grdTCDSlabDetail_MinimumValue].Controls[0] as TextBox), (item[pconst_grdTCDSlabDetail_TCDValue].Controls[0] as TextBox));
                }

                //(item[pconst_grdTCDSlabDetail_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdTCDSlabDetail_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdTCDSlabDetail_ModificationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdTCDSlabDetail_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (e.Item as GridEditableItem), grdTCDDetail,
                pconst_grdTCDSlabDetail_MinimumQuantity,
                pconst_grdTCDSlabDetail_MaximumQuantity,
                pconst_grdTCDSlabDetail_MinimumValue,
                pconst_grdTCDSlabDetail_MaximumValue,
                pconst_grdTCDSlabDetail_CreationDate,
                pconst_grdTCDSlabDetail_ModificationDate);
            }
            //if (e.Item is GridCommandItem)
            //{
            //    //hdfFixedColumnText1.Value = pconst_grdTCDDetail_TCDCode + "," + pconst_grdTCDDetail_TCD + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            //    BL_Common.MultiLanguage.Get_OtherLanguage_DetailText(Session, (Session["Fi_Acc_MTCD_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], (e.Item as GridCommandItem), (byte)BL_Common.Common.Auto_Commom_ControlState.One);
            //}
        }

        protected void grdTCDSlabDetail_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                BL_Common.Grid_Common_Function.Set_Numeric_Fields_Attribute_For_Arabic_Conversion(Session, false, (e.Item as GridEditableItem), grdTCDSlabDetail, pconst_grdTCDSlabDetail_MinimumQuantity, pconst_grdTCDSlabDetail_MaximumQuantity, pconst_grdTCDSlabDetail_MinimumValue, pconst_grdTCDSlabDetail_MaximumValue, pconst_grdTCDSlabDetail_TCDValue);
            }
        }

        protected void grdTCDSlabDetail_ItemCommand(object source, GridCommandEventArgs e)
        {
            // to check whether value in slab basis combo is selected or not-----

            if (e.CommandName == RadGrid.InitInsertCommandName)
            {
                if (Convert.ToByte(cmbSlabBasis.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSlabBasis.SelectedValue) == 0)
                {
                    ajxmngr.Alert((Session["Fi_Acc_MTCD_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSlabBasis);
                    e.Canceled = true;
                }
            }

            //$$$ If New row or exiting row information confirmed by user

            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset_Slab(e);
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                Session["Fi_Acc_TCDSlab_Detail"] = null;
                Session["Fi_Acc_TCDSlab_Detail"] = (Session["Fi_Acc_TCDSlab_Detail_Original"] as DataSet).Copy();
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
                ViewState["Set_Edit_Delete_Column_TCDSlab"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (grdTCDSlabDetail.EditItems.Count != 0 || grdTCDSlabDetail.MasterTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }
            }
        }

        private bool Check_For_Change_Grid(DataRow DataSet_Row, GridCommandEventArgs e)//Check this
        {
            if (
                (Convert.ToDecimal(DataSet_Row[pconst_grdTCDSlabDetail_MinimumQuantity].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdTCDSlabDetail_MinimumQuantity].ToString()) != Convert.ToDecimal((Session["Fi_Acc_TCDSlab_Detail_Compare"] as DataSet).Tables[pconstDataSet_Table_Fi_Acc_MTCDSlabDetail].Rows[e.Item.ItemIndex][pconst_grdTCDSlabDetail_MinimumQuantity].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Session["Fi_Acc_TCDSlab_Detail_Compare"] as DataSet).Tables[pconstDataSet_Table_Fi_Acc_MTCDSlabDetail].Rows[e.Item.ItemIndex][pconst_grdTCDSlabDetail_MinimumQuantity].ToString()))
                || (Convert.ToDecimal(DataSet_Row[pconst_grdTCDSlabDetail_MaximumQuantity].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdTCDSlabDetail_MaximumQuantity]) != Convert.ToDecimal((Session["Fi_Acc_TCDSlab_Detail_Compare"] as DataSet).Tables[pconstDataSet_Table_Fi_Acc_MTCDSlabDetail].Rows[e.Item.ItemIndex][pconst_grdTCDSlabDetail_MaximumQuantity].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Session["Fi_Acc_TCDSlab_Detail_Compare"] as DataSet).Tables[pconstDataSet_Table_Fi_Acc_MTCDSlabDetail].Rows[e.Item.ItemIndex][pconst_grdTCDSlabDetail_MaximumQuantity].ToString()))
                || (Convert.ToDecimal(DataSet_Row[pconst_grdTCDSlabDetail_MinimumValue].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdTCDSlabDetail_MinimumValue].ToString()) != Convert.ToDecimal((Session["Fi_Acc_TCDSlab_Detail_Compare"] as DataSet).Tables[pconstDataSet_Table_Fi_Acc_MTCDSlabDetail].Rows[e.Item.ItemIndex][pconst_grdTCDSlabDetail_MinimumValue].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Session["Fi_Acc_TCDSlab_Detail_Compare"] as DataSet).Tables[pconstDataSet_Table_Fi_Acc_MTCDSlabDetail].Rows[e.Item.ItemIndex][pconst_grdTCDSlabDetail_MinimumValue].ToString()))
                || (Convert.ToDecimal(DataSet_Row[pconst_grdTCDSlabDetail_MaximumValue].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdTCDSlabDetail_MaximumValue].ToString()) != Convert.ToDecimal((Session["Fi_Acc_TCDSlab_Detail_Compare"] as DataSet).Tables[pconstDataSet_Table_Fi_Acc_MTCDSlabDetail].Rows[e.Item.ItemIndex][pconst_grdTCDSlabDetail_MaximumValue].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Session["Fi_Acc_TCDSlab_Detail_Compare"] as DataSet).Tables[pconstDataSet_Table_Fi_Acc_MTCDSlabDetail].Rows[e.Item.ItemIndex][pconst_grdTCDSlabDetail_MaximumValue].ToString()))
                || (Convert.ToDecimal(DataSet_Row[pconst_grdTCDSlabDetail_TCDValue.Remove(pconst_grdTCDSlabDetail_TCDValue.Length - 1)].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdTCDSlabDetail_TCDValue.Remove(pconst_grdTCDSlabDetail_TCDValue.Length - 1)].ToString()) != Convert.ToDecimal((Session["Fi_Acc_TCDSlab_Detail_Compare"] as DataSet).Tables[pconstDataSet_Table_Fi_Acc_MTCDSlabDetail].Rows[e.Item.ItemIndex][pconst_grdTCDSlabDetail_TCDValue.Remove(pconst_grdTCDSlabDetail_TCDValue.Length - 1)].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Session["Fi_Acc_TCDSlab_Detail_Compare"] as DataSet).Tables[pconstDataSet_Table_Fi_Acc_MTCDSlabDetail].Rows[e.Item.ItemIndex][pconst_grdTCDSlabDetail_TCDValue.Remove(pconst_grdTCDSlabDetail_TCDValue.Length - 1)].ToString()))
                )
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        //Grid New MinimumQuantity
        private void Update_Single_Row_In_Dataset_Slab(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["Fi_Acc_TCDSlab_Detail"];
                    Session["Fi_Acc_TCDSlab_Detail_Compare"] = (Session["Fi_Acc_TCDSlab_Detail"] as DataSet).Copy();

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
                        if (e.Canceled == false)
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                ViewState["Detail_Info_Changed_Slab"] = true;
                                DataSet_Row[pconst_grdTCDSlabDetail_Delete] = false;
                                DataSet_Row[pconst_grdTCDSlabDetail_TCDSlabDetailID] = 0;

                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                                Session["Fi_Acc_TCDSlab_Detail"] = SQL_MyDataSet_Detail_Information;
                            }
                            else
                            {
                                if (Check_For_Change_Grid(DataSet_Row, e) == true)
                                {
                                    ViewState["Detail_Info_Changed_Slab"] = true;
                                    DataSet_Row[pconst_grdTCDSlabDetail_Edit] = true;
                                }
                                else
                                {
                                    ViewState["Detail_Info_Changed_Slab"] = false;
                                    DataSet_Row[pconst_grdTCDSlabDetail_Edit] = false;
                                }
                                Session["Fi_Acc_TCDSlab_Detail"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdTCDSlabDetail.Items.Count + " );", true);
                        }
                    }
                }
                else
                {
                    if (e.Canceled == false)
                    {
                        SQL_MyDataSet_Detail_Information = (DataSet)Session["Fi_Acc_TCDSlab_Detail"];
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdTCDSlabDetail_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdTCDSlabDetail_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdTCDSlabDetail_Delete].ToString()));
                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdTCDSlabDetail_Delete] != (Session["Fi_Acc_TCDSlab_Detail"] as DataSet).Tables[0].Rows[e.Item.ItemIndex][pconst_grdTCDSlabDetail_Delete])
                        {
                            ViewState["Detail_Info_Changed_Slab"] = true;
                        }
                        else
                        {
                            ViewState["Detail_Info_Changed_Slab"] = false;
                        }
                        Session["Fi_Acc_TCDSlab_Detail"] = SQL_MyDataSet_Detail_Information;
                    }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        #endregion

        #region Set_Grid_Value_From_DataSet//Grid New MinimumQuantity

        private void Set_Grid_Value_From_DataSet_Slab(int varTCDID, bool varFromPageLoad)
        {
            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdTCDSlabDetail);
                if (Search_Detail_Information_Slab(varTCDID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdTCDSlabDetail.DataSource = (DataSet)Session["Fi_Acc_TCDSlab_Detail"];
                    grdTCDSlabDetail.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New MinimumQuantity

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_Slab(int varTCDID, bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                objWS_Account = new WS_DentaSoft.WS_Account();
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdTCDSlabDetail);
                    Session["Fi_Acc_TCDSlab_Detail"] = SQL_MyDataSet_Detail_Information.Copy();
                    Session["Fi_Acc_TCDSlab_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varTCDID == 0 && varFromPageLoad == false)
                {
                    (Session["Fi_Acc_TCDSlab_Detail"] as DataSet).Tables[0].Rows.Clear();
                    Session["Fi_Acc_TCDSlab_Detail_Original"] = (Session["Fi_Acc_TCDSlab_Detail"] as DataSet).Copy();
                }
                else
                {
                    //Grid New MinimumQuantity
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_Account.FI_ACC_MTCDSlabDetail_Search_Detail_Information(varTCDID);

                    Session["Fi_Acc_TCDSlab_Detail"] = SQL_MyDataSet_Detail_Information;
                    Session["Fi_Acc_TCDSlab_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        //tcd slab grid code*******

        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>
    }
}

