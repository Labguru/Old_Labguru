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
using System.IO;
using System.Data.OleDb;


namespace DentaSoft.MaterialManagement
{
    public partial class pg_sd_MPriceList : System.Web.UI.Page
    {
        //*** Replace SD_MPriceList With the your table name
        //*** Replace WS_MaterialManagement With Your Module Name 
        //*** Add Form related Message In Table. 

        #region Varibles_Declaration

        const byte pconstDataSet_Table_SD_MPriceList = 0;
        const byte pconstDataSet_Table_PriceListDetail = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;
        WS_DentaSoft.WS_Reports objWS_Report;
        int pvarDataSet_RowCounter;

        //Grid New Code
        //*** Changes required grid column uniquename constants
        const string pconst_grdItemInformation_Edit = "Edit";
        const string pconst_grdItemInformation_Delete = "Delete";
        const string pconst_grdItemInformation_PriceListDetailID = "PriceListDetailID";
        const string pconst_grdItemInformation_PriceListID = "PriceListID";
        const string pconst_grdItemInformation_ItemID = "ItemID#";
        const string pconst_grdItemInformation_ItemCode = "ItemCode";
        const string pconst_grdItemInformation_Item = "Item";
        const string pconst_grdItemInformation_UOMID = "UOMID#";
        const string pconst_grdItemInformation_UOMCode = "UOMCode@";
        const string pconst_grdItemInformation_UOM = "UOM$";
        const string pconst_grdItemInformation_Decimal_Allowed = "DecimalAllowed";
        const string pconst_grdItemInformation_MinimumUnits = "MinimumUnits";
        const string pconst_grdItemInformation_MaximumUnits = "MaximumUnits";
        const string pconst_grdItemInformation_UnitRate = "UnitRate#";
        const string pconst_grdItemInformation_PricingFactor = "PricingFactor#";
        const string pconst_grdItemInformation_RoundTypeID = "RoundTypeID";
        const string pconst_grdItemInformation_ActualRate = "ActualRate";
        const string pconst_grdItemInformation_FixedRate = "FixedRate";
        const string pconst_grdItemInformation_MinimumRate = "MinimumRate";
        const string pconst_grdItemInformation_MaximumRate = "MaximumRate";
        const string pconst_grdItemInformation_Remark = "Remark";
        const string pconst_grdItemInformation_Remark1 = "Remark1";
        const string pconst_grdItemInformation_CreatedBy = "CreatedBy";
        const string pconst_grdItemInformation_CreationDate = "CreationDate";
        const string pconst_grdItemInformation_ModifyBy = "ModifyBy";
        const string pconst_grdItemInformation_ModificationDate = "ModificationDate";

        //*** Changes required grid column index constants
        const int pconst_grdItemInformation_ColIndex_Edit = 0;
        const int pconst_grdItemInformation_ColIndex_Delete = 1;
        const int pconst_grdItemInformation_ColIndex_PriceListDetailID = 2;
        const int pconst_grdItemInformation_ColIndex_PriceListID = 3;
        const int pconst_grdItemInformation_ColIndex_ItemID = 4;
        const int pconst_grdItemInformation_ColIndex_ItemCode = 5;
        const int pconst_grdItemInformation_ColIndex_Item = 6;
        const int pconst_grdItemInformation_ColIndex_UOMID = 7;
        const int pconst_grdItemInformation_ColIndex_UOMCode = 8;
        const int pconst_grdItemInformation_ColIndex_UOM = 9;
        const int pconst_grdItemInformation_ColIndex_Decimal_Allowed = 10;
        const int pconst_grdItemInformation_ColIndex_MinimumUnits = 11;
        const int pconst_grdItemInformation_ColIndex_MaximumUnits = 12;
        const int pconst_grdItemInformation_ColIndex_UnitRate = 13;
        const int pconst_grdItemInformation_ColIndex_PricingFactor = 14;
        const int pconst_grdItemInformation_ColIndex_RoundTypeID = 15;
        const int pconst_grdItemInformation_ColIndex_ActualRate = 16;
        const int pconst_grdItemInformation_ColIndex_FixedRate = 17;
        const int pconst_grdItemInformation_ColIndex_MinimumRate = 18;
        const int pconst_grdItemInformation_ColIndex_MaximumRate = 19;
        const int pconst_grdItemInformation_ColIndex_Remark = 20;
        const int pconst_grdItemInformation_ColIndex_Remark1 = 21;
        const int pconst_grdItemInformation_ColIndex_CreatedBy = 22;
        const int pconst_grdItemInformation_ColIndex_CreationDate = 23;
        const int pconst_grdItemInformation_ColIndex_ModifyBy = 24;
        const int pconst_grdItemInformation_ColIndex_ModificationDate = 25;

        //Grid New Code

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvPriceListType.ErrorMessage = (Session["SD_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvStatusID.ErrorMessage = (Session["SD_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvPriceListCode.ErrorMessage = (Session["SD_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvDescription.ErrorMessage = (Session["SD_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvCurrency.ErrorMessage = (Session["SD_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                rqfvNewEffectiveFrom.ErrorMessage = (Session["SD_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                rqfvReferencePriceList.ErrorMessage = (Session["SD_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString();

                //rqfvPriceListType_GetDetail.ErrorMessage = (Session["SD_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();

                ////$$$ If code generation setting is automatic.
                //*** Screen wise changes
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
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["SD_MPriceList_DataSet"] == null ? null : (Session["SD_MPriceList_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MPriceList]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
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
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["SD_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["SD_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                Set_Navigate_Button();
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton, (Session["SD_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (bool)ViewState["ScreenInEditMode"], cmbStatus, Convert.ToByte(ViewState["StatusID"]));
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
                ///bool varOutputState = false;
                if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Delete)
                {
                    if (Convert.ToByte(ViewState["StatusID"]) != Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh))
                    {
                        ajxmngr.Alert((Session["SD_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    else if (Convert.ToBoolean((Session["SD_MPriceList_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MPriceList].Rows[(int)ViewState["DataSet_RowCounter"]]["Deactivate"]) == true)
                    {
                        ajxmngr.Alert((Session["SD_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkDeactivate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                else
                {
                    if ((bool)ViewState["ScreenInEditMode"] == true)
                    {
                        if (((bool)(Session["SD_MPriceList_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MPriceList].Rows[(int)ViewState["DataSet_RowCounter"]]["Deactivate"] == true && chkDeactivate.Checked == true) || ((bool)(Session["SD_MPriceList_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MPriceList].Rows[(int)ViewState["DataSet_RowCounter"]]["Deactivate"] == false && chkDeactivate.Checked == false))
                        {
                            if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], false, (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndActivate ? true : false), (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["SD_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }
                    else
                    {
                        if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], false, (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndActivate ? true : false), (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["SD_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }

                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdItemInformation, false) == false)
                    {
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["SD_MPriceListDetail"] as DataSet).Tables[pconstDataSet_Table_PriceListDetail], pconst_grdItemInformation_PriceListDetailID, pconst_grdItemInformation_Delete, false) == false)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdItemInformation, (Session["SD_MPriceListDetail"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdItemInformation_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdItemInformation_ColIndex_ItemID, pconst_grdItemInformation_ColIndex_UOMID, pconst_grdItemInformation_ColIndex_MinimumUnits) == false)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Decimal_Number_Slab_Information_With_Repeated_Column(false, ajxmngr, grdItemInformation, (Session["SD_MPriceListDetail"] as DataSet).Tables[pconstDataSet_Table_PriceListDetail], pconst_grdItemInformation_ColIndex_MinimumUnits, pconst_grdItemInformation_MinimumUnits, pconst_grdItemInformation_ColIndex_MaximumUnits, pconst_grdItemInformation_MaximumUnits, pconst_grdItemInformation_ColIndex_Delete, false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], true, pconst_grdItemInformation_ColIndex_ItemID, pconst_grdItemInformation_ColIndex_UOMID) == false)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    //Commented as per parag sir conversation and jameel bhai requirement
                    //if (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, txtNewEffectiveFrom.Text)).Date != objLogin_Information.ServerDate.Date)
                    //{
                    //    ajxmngr.Alert((Session["SD_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString());
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNewEffectiveFrom);
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //}
                    //Commented as per parag sir conversation

                    if ((enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save && cmbStatus.SelectedValue == Convert.ToString((byte)BL_Common.Common.Enum_Common_Status.Activate)) || enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndActivate)
                    {
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            if (((bool)(Session["SD_MPriceList_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MPriceList].Rows[(int)ViewState["DataSet_RowCounter"]]["Deactivate"] == true && chkDeactivate.Checked == true) || ((bool)(Session["SD_MPriceList_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MPriceList].Rows[(int)ViewState["DataSet_RowCounter"]]["Deactivate"] == false && chkDeactivate.Checked == false))
                            {
                                if (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, txtNewEffectiveFrom.Text)) < Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, txtEffectiveFrom.Text)))
                                {
                                    ajxmngr.Alert((Session["SD_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNewEffectiveFrom);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                                else if (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, txtNewEffectiveFrom.Text)).Date != objLogin_Information.ServerDate.Date)
                                {
                                    ajxmngr.Alert((Session["SD_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNewEffectiveFrom);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }

                                //if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndActivate && cmbStatus.SelectedValue == Convert.ToString((byte)BL_Common.Common.Enum_Common_Status.Versioned))
                                //{
                                //    if (dtpNewEffectiveFrom.Text == dtpEffectiveFrom.Text)
                                //    {
                                //        ajxmngr.Alert((Session["SD_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString());
                                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNewEffectiveFrom);
                                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                //    }
                                //}
                            }
                            else
                            {
                                if (Convert.ToBoolean((Session["SD_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Update]["Hasprivilege"]) == true)
                                {
                                    if (Check_For_Change() == true || (bool)ViewState["Detail_Info_Changed"] == true || Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, txtNewEffectiveFrom.Text)).Date != Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, (Session["SD_MPriceList_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MPriceList].Rows[(int)ViewState["DataSet_RowCounter"]]["EffectiveFrom"].ToString())).Date)
                                    {
                                        ajxmngr.Alert((Session["SD_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPriceListCode);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Privilege_Fail_Update]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }
                        }
                        else
                        {
                            if (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, txtNewEffectiveFrom.Text)).Date != objLogin_Information.ServerDate.Date)
                            {
                                ajxmngr.Alert((Session["SD_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNewEffectiveFrom);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }


                        try
                        {
                            DataSet Sql_MyDataSet = (Session["SD_MPriceListDetail"] as DataSet);

                            for (int i = 0; i < Sql_MyDataSet.Tables[0].Rows.Count; i++)
                            {
                                if (Convert.ToBoolean(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdItemInformation_FixedRate]) == false)
                                {
                                    if ((Convert.ToDecimal(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdItemInformation_MinimumRate]) > Convert.ToDecimal(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdItemInformation_ActualRate])) && (Convert.ToDecimal(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdItemInformation_MinimumRate]) != 0))
                                    {
                                        ajxmngr.Alert((Session["SD_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_MinimumRate, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                    else if ((Convert.ToDecimal(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdItemInformation_MaximumRate]) < Convert.ToDecimal(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdItemInformation_ActualRate])) && (Convert.ToDecimal(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdItemInformation_MaximumRate]) != 0))
                                    {
                                        ajxmngr.Alert((Session["SD_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_MaximumRate, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                    else if ((Convert.ToDecimal(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdItemInformation_MaximumRate]) == Convert.ToDecimal(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdItemInformation_MinimumRate])) && (Convert.ToDecimal(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdItemInformation_MaximumRate]) != 0))
                                    {
                                        ajxmngr.Alert((Session["SD_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_MinimumRate, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                }
                            }
                        }
                        catch
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }

                DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList)] as DataSet);
                if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList), Convert.ToInt32(hdfParentPriceListID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentPriceListID.Value), 0, (byte)BL_Common.Common.Enum_SoftwareSubComponent_Functions.I18nParent_Description) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList)] = SQL_MyDataSet_MultiLanguage_Information;
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                objLogin_Information = null;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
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
                    cmbVersionno.Items.Add(new RadComboBoxItem("" + BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, BL_Common.Common.Const_Zero_Value_In_String_DataType), BL_Common.Common.Const_Zero_Value_In_String_DataType));
                }
                else
                {
                    cmbVersionno.Items.Add(new RadComboBoxItem("" + BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, i.ToString()), "" + i));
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
                ViewState["PriceListID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows[pvarDataSet_RowCounter]["PriceListID"].ToString();
                txtPriceListCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                txtDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows[pvarDataSet_RowCounter]["Description"].ToString();
                cmbPriceListType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows[pvarDataSet_RowCounter]["PriceListTypeID"].ToString();
                cmbStatus.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();
                ViewState["StatusID"] = Convert.ToByte(cmbStatus.SelectedValue);
                cmbVersionno.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows[pvarDataSet_RowCounter]["Versionno"].ToString();
                cmbCurrency.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows[pvarDataSet_RowCounter]["CurrencyID"].ToString();

                cmbPriceListType.Enabled = false;
                cmbCurrency.Enabled = false;

                txtEffectiveFrom.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows[pvarDataSet_RowCounter]["EffectiveFrom"]).ToShortDateString());
                btnGetDetail.Enabled = false;
                txtNewEffectiveFrom.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows[pvarDataSet_RowCounter]["EffectiveFrom"]).ToShortDateString());
                Set_Calendar_Property(txtEffectiveFrom, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows[pvarDataSet_RowCounter]["EffectiveFrom"]));

                hdfParentPriceListID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows[pvarDataSet_RowCounter]["ParentPriceListID"].ToString();
                //*** Screen wise changes

                //Grid New Code
                ViewState["Set_Edit_Delete_Column"] = true;
                Set_Grid_Value_From_DataSet(0, Convert.ToInt32(ViewState["PriceListID"]), 0, false, false);
                //Grid New Code

                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblActivatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows[pvarDataSet_RowCounter]["ActivatedBy"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());
                lblActivationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows[pvarDataSet_RowCounter]["ActivationDate"].ToString());

                if (varIsRecordWise_Max_Versionno == true)
                {
                    ViewState["RecordWise_Max_Versionno"] = Convert.ToByte(cmbVersionno.SelectedValue);
                    txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, (pvarDataSet_RowCounter + 1).ToString());
                    lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows.Count.ToString());
                }
                btnImport.Enabled = false;
                btnExport.Enabled = true;

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList)] = null;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPriceListType);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varParentPriceListID, int varPriceListID, byte varVersionno, bool varFromPageLoad, bool varReferenceWise)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdItemInformation);

                if (varPriceListID == 0 && varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdItemInformation);
                    Session["SD_MPriceListDetail"] = SQL_MyDataSet_Detail_Information.Copy();
                    Session["SD_MPriceListDetail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varPriceListID == 0 && varFromPageLoad == false && varReferenceWise == false)
                {
                    (Session["SD_MPriceListDetail"] as DataSet).Tables[0].Rows.Clear();
                    Session["SD_MPriceListDetail_Original"] = (Session["SD_MPriceListDetail"] as DataSet).Copy();
                }
                else
                {
                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_MaterialManagement.SD_MPriceList_Search_Detail_Information(varParentPriceListID, varPriceListID, varVersionno, varReferenceWise, Convert.ToDecimal(varReferenceWise ? ((txtPriceFactor.Text.Trim() == "" || txtPriceFactor.Text.Trim() == BL_Common.Common.Const_Zero_Value_In_String_DataType) ? "1" : txtPriceFactor.Text.Trim()) : BL_Common.Common.Const_Zero_Value_In_String_DataType), Convert.ToByte(varReferenceWise ? (cmbRoundOf.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType ? "1" : cmbRoundOf.SelectedValue) : BL_Common.Common.Const_Zero_Value_In_String_DataType));
                    Session["SD_MPriceListDetail"] = SQL_MyDataSet_Detail_Information;
                    Session["SD_MPriceListDetail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                throw ex;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
            return returnVal;
        }

        #endregion

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(int varParentPriceListID, int varPriceListID, byte varVersionno, bool varFromPageLoad, bool varReferenceWise)
        {
            try
            {
                if (Search_Detail_Information(varParentPriceListID, varPriceListID, varVersionno, varFromPageLoad, varReferenceWise) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdItemInformation.DataSource = (DataSet)Session["SD_MPriceListDetail"];
                    grdItemInformation.VirtualItemCount = (Session["SD_MPriceListDetail"] as DataSet).Tables[0].Rows.Count;
                    grdItemInformation.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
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
                Sql_MyDataSet = (DataSet)Session["SD_MPriceList_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows[pvarDataSet_RowCounter]["PriceListTypeID"] = Convert.ToByte(cmbPriceListType.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows[pvarDataSet_RowCounter]["PriceListID"] = ViewState["PriceListID"];

                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows[pvarDataSet_RowCounter]["Code"] = txtPriceListCode.Text;
                }

                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows[pvarDataSet_RowCounter]["Description"] = txtDescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows[pvarDataSet_RowCounter]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows[pvarDataSet_RowCounter]["CurrencyID"] = cmbCurrency.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows[pvarDataSet_RowCounter]["Versionno"] = Convert.ToByte(ViewState["RecordWise_Max_Versionno"]);
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows[pvarDataSet_RowCounter]["EffectiveFrom"] =  Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, txtNewEffectiveFrom.Text));

                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows[pvarDataSet_RowCounter]["ParentPriceListID"] = Convert.ToInt32(hdfParentPriceListID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentPriceListID.Value);

                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["SD_MPriceList_DataSet"] = Sql_MyDataSet;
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows[pvarDataSet_RowCounter].Delete();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPriceListCode);
                varReturnVal = false;
            }
            return varReturnVal;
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
               // cmbPriceListType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
               // cmbPriceListType.Enabled = true;
                txtPriceListCode.Text = "";
                txtDescription.Text = "";
                cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbCurrency.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbCurrency.Enabled = true;
                cmbVersionno.Items.Clear();
                cmbVersionno.SelectedValue = "";
                txtEffectiveFrom.Text = "";
                txtNewEffectiveFrom.Text = "";
                Set_Calendar_Property(txtEffectiveFrom, objLogin_Information.ServerDate);

                hdfReferenceParentPriceListID.Value = "";
                txtReferencePriceListCode.Text = "";
                txtReferencePriceList.Text = "";
                cmbReferenceVersionno.Items.Clear();
                cmbPriceListType.SelectedValue = "1";
                txtPriceFactor.Text = "";
                chkDeactivate.Checked = false;
                cmbRoundOf.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                hdfParentPriceListID.Value = "";

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";
                lblActivatedBy.Text = "";
                lblActivationDate.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";

                //Grid New Code
                ViewState["PriceListID"] = 0;
                ViewState["StatusID"] = 0;
                ViewState["Set_Edit_Delete_Column"] = true;

                btnGetDetail.Enabled = true;

                Set_Grid_Value_From_DataSet(0, (int)ViewState["PriceListID"], 0, false, false);
                //Grid New Code

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPriceListType);

                ViewState["Detail_Info_Changed"] = false;

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["SD_MPriceList_DataAdapter"] = null;
                Session["SD_MPriceList_DataSet"] = null;
                ViewState["PriceListType"] = "";
                //ViewState["ReferencePriceListCode"] = "";
                //ViewState["ReferencePriceList"] = "";
                //ViewState["ReferencePriceListID"] = "";
                //ViewState["VersionNumber"] = "";
                ViewState["ConfirmationPostBack"] = false;

                btnImport.Enabled = false;
                btnExport.Enabled = false;

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList)] = null;
                

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Screen_Default_Information();
                }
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

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbRoundOf, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_roundtype, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbPriceListType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_PriceListType, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList), objLogin_Information.LoginLanguageID, true);
        }

        #endregion

        #region Set_Screen_Default_Information

        protected void Set_Screen_Default_Information()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            txtNewEffectiveFrom.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, objLogin_Information.ServerDate.ToShortDateString());
            Set_Calendar_Property(txtEffectiveFrom, objLogin_Information.ServerDate);
            cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
            cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
        }

        #endregion

        #region Set_Component_Search_Attribute

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False",null, BL_Common.Common.Enum_SituationID.One, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList, txtPriceListCode, txtPriceListCode.ID, imgbtnPriceList.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False",null, BL_Common.Common.Enum_SituationID.One, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList, txtReferencePriceListCode, txtReferencePriceListCode.ID, imgbtnReferencePriceList.ID, "", 0, "");
        }

        #endregion

        #region Set_MultiLanguage_Attribute

        //protected void Set_MultiLanguage_Attribute()
        //{
        //    btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList) + ",'" + Convert.ToInt32(hdfParentPriceListID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentPriceListID.Value).ToString() + "',0,0,true,0)");
        //}

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList) + ",'" + Convert.ToInt32(hdfParentPriceListID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentPriceListID.Value).ToString() + "',0,0,true," + (byte)BL_Common.Common.Enum_SituationID.I18nParent_Description + ");", true);
        }

        #endregion

        protected void cmbPriceListType_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if ((bool)ViewState["ScreenInEditMode"] == false)
            {
                if (grdItemInformation.Items.Count > 0 || grdItemInformation.MasterTableView.IsItemInserted == true)
                {
                    BL_Common.Error_Message.ShowConfirm((Session["SD_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                    ViewState["ConfirmationPostBack"] = true;
                    return;
                }
                ViewState["PriceListType"] = cmbPriceListType.SelectedValue;
            }
        }

        #region Page_Load

        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            if (!Page.IsPostBack)
            {
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_MaterialManagement.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList);
                    Session["SD_MPriceList_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //{
                    //    BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmMPriceList);
                    //}
                    
                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList, hlnkHelp);
                    
                    Fill_Combo();
                    cmbPriceListType.SelectedValue = "1";
                    Set_Validator_Error_Message();

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;

                    //Grid New Code
                    ViewState["PriceListID"] = 0;
                    ViewState["ConfirmationPostBack"] = false;

                    Set_Screen_Default_Information();
                    ViewState["StatusID"] = cmbStatus.SelectedValue;

                    ViewState["RecordWise_Max_Versionno"] = 0;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["Detail_Info_Changed"] = false;

                    hdfParentPriceListID.Value = "";
                    hdfReferenceParentPriceListID.Value = "";

                    Set_Grid_Value_From_DataSet(0, (int)ViewState["PriceListID"], 0, true, false);
                    //Grid New Code
                    Set_Atribute_For_Search_Component_And_Link_Window();

                    //multilanguage
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdItemInformation, null);

                    Set_Operation_Button();

                    if (objLogin_Information.MultiLanguageSupported == false || objLogin_Information.OrganizationLanguageID == objLogin_Information.LoginLanguageID)
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Remark1].Visible = false;
                    }
                    else
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Remark1].Visible = true;
                    }

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPriceListType);

                    if (SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows.Count != 0)
                    {
                        if (((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtype"] == false) && ((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtypeIsDefault"] == false))
                        {
                            rqfvPriceListCode.Enabled = false;
                            ViewState["AutomaticNumberingType"] = true;
                        }
                        else
                        {
                            ViewState["AutomaticNumberingType"] = false;
                        }
                    }

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_MaterialManagement = null;
                    objLogin_Information = null;
                }
            }
        }

        #endregion

        #region Insert_Record

        private int Insert_Record(bool varFromAmendment, bool varFromAuthorized, out string varPriceListCode, out int varPriceListID)
        {
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

            varPriceListCode = "";
            varPriceListID = 0;
            int varOutputParentPriceList = 0;
            int varError_Number = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes for parameters
                varError_Number = objWS_MaterialManagement.SD_MPriceList_Insert(Convert.ToByte(cmbPriceListType.SelectedValue), Convert.ToByte(cmbStatus.SelectedValue),
                     txtPriceListCode.Text.Trim(), txtDescription.Text.Trim(), chkDeactivate.Checked, Convert.ToInt32(hdfParentPriceListID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentPriceListID.Value), Convert.ToByte(cmbVersionno.SelectedValue == "" ? Convert.ToByte(BL_Common.Common.Const_Zero_Value_In_String_DataType) : Convert.ToByte(cmbVersionno.SelectedValue) + 1),
                     Convert.ToByte(cmbCurrency.SelectedValue), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, txtNewEffectiveFrom.Text)), objLogin_Information.NullDate,
                     (bool)ViewState["AutomaticNumberingType"], out varPriceListCode, out varPriceListID, out varOutputParentPriceList, (Session["SD_MPriceListDetail"] as DataSet), varFromAuthorized,
                     ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList)] as DataSet)), varFromAmendment);

                //$$$ If insert into database is sucessful
                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                        Set_Operation_Button();
                    }
                    if (varFromAmendment == false)
                    {
                        Clear_Page_Control(true);
                        Set_Operation_Button();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + varPriceListCode;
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
                    else
                    {
                        if (varFromAmendment == false)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                        }
                    }
                }
            }
            catch
            {
                varError_Number = -1;
                if (varFromAmendment == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                }
            }
            finally
            {
                objWS_MaterialManagement = null;
                objLogin_Information = null;
            }
            return varError_Number;
        }
        #endregion

        #region Update_Record

        private int Update_Record(bool varFromAuthorized)
        {
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            int varError_Number = 0;
            try
            {
                varError_Number = objWS_MaterialManagement.SD_MPriceList_Update(Convert.ToInt32(ViewState["PriceListID"]),
                   Convert.ToInt32(hdfParentPriceListID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentPriceListID.Value), txtPriceListCode.Text.Trim(), txtDescription.Text.Trim(), chkDeactivate.Checked, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, txtNewEffectiveFrom.Text)),
                   objLogin_Information.NullDate, (bool)ViewState["AutomaticNumberingType"], varFromAuthorized,
                   ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList)] as DataSet).Copy()),
                   (Session["SD_MPriceListDetail"] as DataSet));

                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                        Set_Operation_Button();
                    }
                    //$$$ If insert into dataset is sucessful
                    if (Update_Into_DataSet() == true)
                    {
                        //Grid New Code
                        //$$$ If update suceesful then search for detail information again.
                        Set_Version_Combo(Convert.ToByte(ViewState["RecordWise_Max_Versionno"]));
                        Set_Control_Value_From_DataSet((Session["SD_MPriceList_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                        Set_Operation_Button();
                        //Grid New Code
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
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPriceListCode);
                }
            }
            catch
            {
                varError_Number = -1;
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
            }
            finally
            {
                objWS_MaterialManagement = null;
                objLogin_Information = null;
            }
            return varError_Number;
        }
        #endregion

        #region Activate_Record

        protected void Activate_Record()
        {
            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList, Convert.ToInt32(ViewState["PriceListID"]), Convert.ToInt32(hdfParentPriceListID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentPriceListID.Value), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate), false, 0, null, null) == 0)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Activated_Succesfull]["Description"].ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                Set_Operation_Button();
            }
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Activated_Fail]["Description"].ToString());
            }
        }

        #endregion

        #region Code_For_Amendment

        #region Check_For_Change

        protected bool Check_For_Change()
        {
            try
            {
                if
                (
                    cmbCurrency.SelectedValue != ((Session["SD_MPriceList_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MPriceList].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["CurrencyID"]).ToString()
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

        #region Amend_Record

        protected int Amend_Record(bool varFromAuthorized)
        {
            int varPriceListID = 0;
            string varPriceListCode = "";
            int varError_Number = 0;

            try
            {
                if (Check_For_Change() == true || (bool)ViewState["Detail_Info_Changed"] == true)
                {
                    varError_Number = Insert_Record(true, varFromAuthorized, out varPriceListCode, out varPriceListID);

                    //$$$ If amendment is sucessful
                    if (varError_Number == 0)
                    {
                        ViewState["PriceListID"] = varPriceListID;
                        ViewState["RecordWise_Max_Versionno"] = Convert.ToByte(Convert.ToByte(ViewState["RecordWise_Max_Versionno"]) + 1);
                        ViewState["StatusID"] = varFromAuthorized ? Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate) : Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh);
                        if (Update_Into_DataSet() == true)
                        {
                            Set_Version_Combo(Convert.ToByte(ViewState["RecordWise_Max_Versionno"]));
                            Set_Control_Value_From_DataSet((Session["SD_MPriceList_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);

                            if (varFromAuthorized)
                            {
                                cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate)).ToString();
                                ViewState["StatusID"] = cmbStatus.SelectedValue;
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendedSuccessfully]["Description"].ToString();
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
                            if (varFromAuthorized == true)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                            }
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                            }
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPriceListType);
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
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                            }
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendmentFail]["Description"].ToString());
                            }
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPriceListType);
                        }
                    }
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UnChangedRecord]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPriceListType);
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
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendmentFail]["Description"].ToString());
                }
            }
            finally
            {

            }
            return varError_Number;

        }

        #endregion

        #region cmbVersionno_SelectedIndexChanged

        protected void cmbVersionno_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (cmbVersionno.SelectedValue == ViewState["RecordWise_Max_Versionno"].ToString())
            {
                Set_Version_Combo(Convert.ToByte(ViewState["RecordWise_Max_Versionno"]));
                Set_Control_Value_From_DataSet((Session["SD_MPriceList_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                Set_Operation_Button();
            }
            else
            {
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                DataSet Sql_MyDataSet = new DataSet();
                BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
                try
                {
                    //*** Screen wise changes for parameter
                    //Commentd By Vaibhav,...
                    SearchResult = objWS_MaterialManagement.SD_MPriceList_Search(0,
                      0, 0, txtPriceListCode.Text.Trim(), txtDescription.Text.Trim(), Convert.ToByte(cmbVersionno.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbVersionno.SelectedValue), 0, objLogin_Information.NullDate,
                      objLogin_Information.NullDate, true, false, true, out Sql_MyDataSet, out SQL_MyDataAdapter);

                    //$$$ If in search system found records
                    if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        Set_Control_Value_From_DataSet(Sql_MyDataSet, BL_Common.Common.Const_On_First_Record, false);
                        Set_Operation_Button();

                        lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                        btnSave.Enabled = false;
                        btnSaveAndActivate.Enabled = false;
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
            }
        }

        #endregion

        #endregion

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();
            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_sd_MPricelist.rpt"));
            if (objWS_Report.Show_Pack_Slip(Session, this, myReportDocument, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList, Convert.ToInt32(ViewState["PriceListID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["PriceListID"].ToString()), Convert.ToInt32(hdfParentPriceListID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentPriceListID.Value), Convert.ToInt32(cmbVersionno.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbVersionno.SelectedValue)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                return;
            }

        }

        #region btnSave_Click

        protected void btnSave_Click(object sender, EventArgs e)
        {
            //Grid New Code
            if (Page.IsValid)
            {
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    int varPriceListID = 0;
                    string varPriceListCode = "";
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
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPriceListType);
                                    }
                                }
                                else
                                {
                                    varError_Number = Insert_Record(false, false, out varPriceListCode, out varPriceListID);
                                }
                            }
                            break;

                        case (byte)BL_Common.Common.Enum_Common_Status.Activate:
                            {
                                if ((((bool)(Session["SD_MPriceList_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MPriceList].Rows[pvarDataSet_RowCounter]["Deactivate"] == true && chkDeactivate.Checked == true) || ((bool)(Session["SD_MPriceList_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MPriceList].Rows[pvarDataSet_RowCounter]["Deactivate"] == false && chkDeactivate.Checked == false)))
                                {
                                    Update_Record(true);
                                    if (varError_Number == 0)
                                    {
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Activate_Successful]["Description"].ToString();
                                    }
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Activate_Fail]["Description"].ToString());
                                    }
                                }
                                else
                                {
                                    Update_Record(false);
                                    if (varError_Number == 0)
                                    {
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Activate_Successful]["Description"].ToString();
                                    }
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Activate_Fail]["Description"].ToString());
                                    }
                                }
                            }
                            break;

                        case (byte)BL_Common.Common.Enum_Common_Status.Versioned:
                            {
                                if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Versioned)
                                {
                                    Update_Record(false);
                                    if (varError_Number == 0)
                                    {
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                    }
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPriceListType);
                                    }
                                }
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

        #endregion

        #region btnSaveAndActivate_Click

        protected void btnSaveAndActivate_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndActivate) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    int varError_Number = 0;
                    string varPriceListCode = "";
                    int varPriceListID = 0;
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
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPriceListType);
                                }
                            }
                            else
                            {
                                varError_Number = Insert_Record(false, true, out varPriceListCode, out varPriceListID);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertAndActivate_Sucessful]["Description"].ToString() + " " + varPriceListCode;
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Activate_Fail]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPriceListType);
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
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPriceListType);
                                }
                            }
                            break;
                    }
                }
            }
        }

        #endregion

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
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
                    SearchResult = objWS_MaterialManagement.SD_MPriceList_Search(
                        0, 0, 0, txtPriceListCode.Text.Trim(), "", 0, 0, objLogin_Information.NullDate, objLogin_Information.NullDate,
                        false, false, true, out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchResult = objWS_MaterialManagement.SD_MPriceList_Search(
                        Convert.ToByte(cmbPriceListType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPriceListType.SelectedValue), Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue), Convert.ToInt32(hdfParentPriceListID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentPriceListID.Value), txtPriceListCode.Text.Trim(), txtDescription.Text.Trim(),
                        Convert.ToByte(cmbVersionno.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbVersionno.SelectedValue), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToDateTime(txtNewEffectiveFrom.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, txtNewEffectiveFrom.Text))), objLogin_Information.NullDate, false, chkDeactivate.Checked, false, out Sql_MyDataSet, out SQL_MyDataAdapter);
                }
                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["SD_MPriceList_DataSet"] = Sql_MyDataSet;
                    Session["SD_MPriceList_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Version_Combo(Convert.ToByte(Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows[pvarDataSet_RowCounter]["Versionno"]));
                    Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"], true);
                    Set_Operation_Button();

                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPriceListType);
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSearch);
            }
            finally
            {
                objWS_MaterialManagement = null;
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
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                int varError_Number = 0;
                DataSet Sql_MyDataSet = new DataSet();
                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                    try
                    {
                        Sql_MyDataSet = (DataSet)Session["SD_MPriceList_DataSet"];
                        pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                        int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows.Count;

                        int varDeletedPriceListID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows[pvarDataSet_RowCounter]["PriceListID"];
                        int varDeletedParentPriceListID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows[pvarDataSet_RowCounter]["ParentPriceListID"];


                        //$$$ If delete from dataset is successful
                        if (Delete_From_DataSet(Sql_MyDataSet) == true)
                        {
                            //*** Screen wise changes for parameter
                            varError_Number = objWS_MaterialManagement.SD_MPriceList_Delete(varDeletedPriceListID, varDeletedParentPriceListID);

                            //$$$ If delete from database is successful
                            if (varError_Number == 0)
                            {
                                Sql_MyDataSet.AcceptChanges();
                                Session["SD_MPriceList_DataSet"] = Sql_MyDataSet;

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
                                    BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
                                    SearchResult = objWS_MaterialManagement.SD_MPriceList_Search(0, 0, 0, "", "", 0, 0, objLogin_Information.NullDate, objLogin_Information.NullDate, false, false, true, out Sql_MyDataSet, out SQL_MyDataAdapter);
                                    Session["SD_MPriceList_DataSet"] = Sql_MyDataSet;
                                    //$$$ If in search system found records
                                    if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                    {
                                        Set_Control_Value_From_DataSet(Sql_MyDataSet, pvarDataSet_RowCounter, true);
                                        Set_Version_Combo(Convert.ToByte(ViewState["RecordWise_Max_Versionno"]));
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
                            }
                        }
                        //$$$ If delete from dataset is not successful
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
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
                        objWS_MaterialManagement = null;
                        objLogin_Information = null;
                        Sql_MyDataSet = null;
                    }
                }
            }
        }

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);

                Set_Version_Combo(Convert.ToByte((Session["SD_MPriceList_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MPriceList].Rows[(int)ViewState["DataSet_RowCounter"]]["Versionno"]));
                Set_Control_Value_From_DataSet((Session["SD_MPriceList_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);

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

                Set_Version_Combo(Convert.ToByte((Session["SD_MPriceList_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MPriceList].Rows[(int)ViewState["DataSet_RowCounter"]]["Versionno"]));
                Set_Control_Value_From_DataSet((Session["SD_MPriceList_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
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
                Sql_MyDataSet = (DataSet)Session["SD_MPriceList_DataSet"];

                varMoveToRecordCounter = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, txtRecord.Text)) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, txtRecord.Text)) - 1;

                    Set_Version_Combo(Convert.ToByte((Session["SD_MPriceList_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MPriceList].Rows[(int)ViewState["DataSet_RowCounter"]]["Versionno"]));
                    Set_Control_Value_From_DataSet((Session["SD_MPriceList_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);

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
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["SD_MPriceList_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["SD_MPriceList_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        }

                        Set_Version_Combo(Convert.ToByte((Session["SD_MPriceList_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MPriceList].Rows[(int)ViewState["DataSet_RowCounter"]]["Versionno"]));
                        Set_Control_Value_From_DataSet((Session["SD_MPriceList_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnRefresh);
            }
            finally
            {
                Sql_MyDataSet = null;
            }
        }

        protected void Set_Reference_Version_Combo()
        {
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            SearchResult = objWS_MaterialManagement.SD_MPriceList_Search(0, 0, 0, txtReferencePriceListCode.Text.Trim(), "", 0, 0, objLogin_Information.NullDate, objLogin_Information.NullDate,
                        false, false, true, out Sql_MyDataSet, out SQL_MyDataAdapter);
            if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                byte varReferenceVersionno = Convert.ToByte(Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows[pvarDataSet_RowCounter]["Versionno"].ToString());
                cmbReferenceVersionno.Items.Clear();
                for (int i = Convert.ToByte(varReferenceVersionno); i >= 0; i--)
                {
                    if (varReferenceVersionno == 0)
                    {
                        cmbReferenceVersionno.Items.Clear();
                    }
                    else if (i == 0)
                    {
                        cmbReferenceVersionno.Items.Add(new RadComboBoxItem("" + BL_Common.Common.Const_Zero_Value_In_String_DataType, BL_Common.Common.Const_Zero_Value_In_String_DataType));
                    }
                    else
                    {
                        cmbReferenceVersionno.Items.Add(new RadComboBoxItem("" + i, "" + i));
                    }
                }
                cmbReferenceVersionno.SelectedValue = varReferenceVersionno.ToString();
                ViewState["VersionNumber"] = cmbReferenceVersionno.SelectedValue;
            }
        }

        //Grid New Code
        //$$$ In this readonly column information is getting set as well as if user deletes or remove delete checked any record based on this then edit column image should changed.
        protected void grdItemInformation_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdItemInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdItemInformation, (Session["SD_MPriceListDetail"] as DataSet).Tables[pconstDataSet_Table_PriceListDetail], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, i);
                }

                ViewState["Set_Edit_Delete_Column"] = false;
            }

            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces,Session, false, null, grdItemInformation,
                    pconst_grdItemInformation_MinimumUnits,
                    pconst_grdItemInformation_MaximumUnits,
                    pconst_grdItemInformation_UnitRate,
                    pconst_grdItemInformation_PricingFactor,
                    pconst_grdItemInformation_ActualRate,
                    pconst_grdItemInformation_MinimumRate,
                    pconst_grdItemInformation_MaximumRate,
                    pconst_grdItemInformation_CreationDate,
                    pconst_grdItemInformation_ModificationDate);
        }

        //Grid New Code
        protected void grdItemInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdItemInformation.DataSource = (DataSet)Session["SD_MPriceListDetail"];
            }
        }

        //Grid New Code
        //$$$ Sets edit grid row controls style property as per requirement.
        protected void grdItemInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdItemInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution);
            // grid js code
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                (item[pconst_grdItemInformation_Item].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_Item].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, (item[pconst_grdItemInformation_Decimal_Allowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_MinimumUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, (item[pconst_grdItemInformation_Decimal_Allowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_MaximumUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdItemInformation_UnitRate, BL_Common.Common.Enum_TypeOfDecimalColumns.Rate);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdItemInformation_PricingFactor, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdItemInformation_MinimumRate, BL_Common.Common.Enum_TypeOfDecimalColumns.Rate);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdItemInformation_MaximumRate, BL_Common.Common.Enum_TypeOfDecimalColumns.Rate);


                if (Convert.ToBoolean((item[pconst_grdItemInformation_FixedRate].Controls[0] as CheckBox).Checked) == true)
                {
                    (item[pconst_grdItemInformation_MaximumRate].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdItemInformation_MinimumRate].Controls[0] as TextBox).ReadOnly = true;
                }
                else
                {
                    (item[pconst_grdItemInformation_MaximumRate].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdItemInformation_MinimumRate].Controls[0] as TextBox).ReadOnly = false;
                }

                if (grdItemInformation.MasterTableView.IsItemInserted == true)
                {
                    (item[pconst_grdItemInformation_PricingFactor].Controls[0] as TextBox).Text = BL_Common.Common.Const_One_Value_In_String_DataType;
                }

                (item[pconst_grdItemInformation_ActualRate].Controls[0] as TextBox).Enabled = false;
                (item[pconst_grdItemInformation_ActualRate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdItemInformation_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdItemInformation_ModificationDate].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces,Session, false, (e.Item as GridEditableItem), grdItemInformation,
                    pconst_grdItemInformation_MinimumUnits,
                    pconst_grdItemInformation_MaximumUnits,
                    pconst_grdItemInformation_UnitRate,
                    pconst_grdItemInformation_PricingFactor,
                    pconst_grdItemInformation_ActualRate,
                    pconst_grdItemInformation_MinimumRate,
                    pconst_grdItemInformation_MaximumRate,
                    pconst_grdItemInformation_CreationDate,
                    pconst_grdItemInformation_ModificationDate);

                if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), (item[pconst_grdItemInformation_Remark1].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), (item[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
                }
            }
            //New code---------
            if (e.Item is GridCommandItem)
            {
              //  BL_Common.MultiLanguage.Get_OtherLanguage_DetailText(Session, (Session["SD_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], (e.Item as GridCommandItem), (byte)BL_Common.Common.Auto_Commom_ControlState.Zero);

                //hdfFixedColumnText1.Value = pconst_grdItemInformation_ItemCode + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                hdfFixedColumnText1.Value = pconst_grdItemInformation_ItemCode + "," + pconst_grdItemInformation_Item + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            }
        }

        //Grid New Code
        //$$$ binds dropdown columns combo with event.
        protected void grdItemInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdItemInformation_Row"] = e;
                GridEditableItem item = (GridEditableItem)e.Item;

                //(item[pconst_grdItemInformation_MinimumUnits].Controls[0] as RadNumericTextBox).MinValue = 0;
                //(item[pconst_grdItemInformation_MinimumUnits].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
                //(item[pconst_grdItemInformation_MinimumUnits].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;

                //(item[pconst_grdItemInformation_MaximumUnits].Controls[0] as RadNumericTextBox).MinValue = 0;
                //(item[pconst_grdItemInformation_MaximumUnits].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
                //(item[pconst_grdItemInformation_MaximumUnits].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;

                //(item[pconst_grdItemInformation_UnitRate].Controls[0] as RadNumericTextBox).MinValue = 0;
                //(item[pconst_grdItemInformation_UnitRate].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
                //(item[pconst_grdItemInformation_UnitRate].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;

                //(item[pconst_grdItemInformation_PricingFactor].Controls[0] as RadNumericTextBox).MinValue = 0;
                //(item[pconst_grdItemInformation_PricingFactor].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
                //(item[pconst_grdItemInformation_PricingFactor].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;

                //(item[pconst_grdItemInformation_MinimumRate].Controls[0] as RadNumericTextBox).MinValue = 0;
                //(item[pconst_grdItemInformation_MinimumRate].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
                //(item[pconst_grdItemInformation_MinimumRate].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;

                //(item[pconst_grdItemInformation_MaximumRate].Controls[0] as RadNumericTextBox).MinValue = 0;
                //(item[pconst_grdItemInformation_MaximumRate].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
                //(item[pconst_grdItemInformation_MaximumRate].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    (item[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).AutoPostBack = true;
                    (item[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtUOMCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_UOMCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);
                }
                else
                {
                    (item[pconst_grdItemInformation_UOM].Controls[0] as TextBox).AutoPostBack = true;
                    (item[pconst_grdItemInformation_UOM].Controls[0] as TextBox).TextChanged += new EventHandler(txtUOMCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_UOM.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);
                }

                (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).AutoPostBack = true;
                (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtItemCode_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                (item[pconst_grdItemInformation_FixedRate].Controls[0] as CheckBox).AutoPostBack = true;
                (item[pconst_grdItemInformation_FixedRate].Controls[0] as CheckBox).CheckedChanged += new EventHandler(chkFixedRate_CheckChanged);

                (item[pconst_grdItemInformation_RoundTypeID].Controls[0] as RadComboBox).AutoPostBack = true;
                (item[pconst_grdItemInformation_RoundTypeID].Controls[0] as RadComboBox).TextChanged += new EventHandler(GetActualRate);

                //BL_Common.Grid_Common_Function.Set_Grid_AttributeForCalculation(BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, BL_Common.Common.Enum_Operators.Multiply, (item[pconst_grdItemInformation_UnitRate].Controls[0] as RadNumericTextBox), (item[pconst_grdItemInformation_PricingFactor].Controls[0] as RadNumericTextBox), null, null, (item[pconst_grdItemInformation_ActualRate].Controls[0] as TextBox), null);
                BL_Common.Grid_Common_Function.Set_Grid_AttributeForCalculationOFAmount(Session, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, (item[pconst_grdItemInformation_UnitRate].Controls[0] as TextBox), (item[pconst_grdItemInformation_PricingFactor].Controls[0] as TextBox), (item[pconst_grdItemInformation_ActualRate].Controls[0] as TextBox));
                BL_Common.Grid_Common_Function.Set_Numeric_Fields_Attribute_For_Arabic_Conversion(Session, false, (e.Item as GridEditableItem), grdItemInformation,
                    pconst_grdItemInformation_MinimumUnits,
                    pconst_grdItemInformation_MaximumUnits,
                    pconst_grdItemInformation_MinimumRate,
                    pconst_grdItemInformation_MaximumRate);
            }
        }

        //Grid New Code
        protected void grdItemInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
            hdfSearchComponent.Value = "";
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
                Session["SD_MPriceListDetail"] = null;
                Session["SD_MPriceListDetail"] = (Session["SD_MPriceListDetail_Original"] as DataSet).Copy();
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
                    if (grdItemInformation.EditItems.Count != 0 || grdItemInformation.MasterTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    if (cmbPriceListType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        e.Canceled = true;
                        ajxmngr.Alert((Session["SD_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPriceListType);
                    }
                }
            }
            if (
                (e.CommandName == RadGrid.CancelCommandName)
               )
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)Session["SD_MPriceListDetail"];
                Session["SD_MPriceListDetail"] = SQL_MyDataSet_Detail_Information;
            }
        }

        protected void grdItemInformation_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            if ((grdItemInformation.EditItems.Count != 0) || (grdItemInformation.MasterTableView.IsItemInserted == true))
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString();
                e.Canceled = true;
                return;
            }

            ViewState["Set_Edit_Delete_Column"] = true;
            grdItemInformation.Rebind();
        }

        //Grid New Code
        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdItemInformation_ItemID)
                {
                    ajxmngr.Alert((Session["SD_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_ItemCode, false);
                }
                if (varColumnUniqueName == pconst_grdItemInformation_UOMID)
                {
                    ajxmngr.Alert((Session["SD_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_UOMCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_UOM, false);
                    }
                }
                if (varColumnUniqueName == pconst_grdItemInformation_UnitRate)
                {
                    ajxmngr.Alert((Session["SD_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_UnitRate, false);
                }
                if (varColumnUniqueName == pconst_grdItemInformation_PricingFactor)
                {
                    ajxmngr.Alert((Session["SD_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_PricingFactor, false);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                throw ex;
            }
        }

        //multilanguage
        //Grid New Code

        private bool Check_For_Change_Grid(DataRow DataSet_Row, GridCommandEventArgs e)//Check this
        {
            if (
            (Convert.ToInt32(DataSet_Row[pconst_grdItemInformation_ItemID.Remove(pconst_grdItemInformation_ItemID.Length - 1)]) != Convert.ToInt32((Session["SD_MPriceListDetail_Compare"] as DataSet).Tables[pconstDataSet_Table_PriceListDetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_ItemID.Remove(pconst_grdItemInformation_ItemID.Length - 1)]))
            || (Convert.ToInt32(DataSet_Row[pconst_grdItemInformation_UOMID.Remove(pconst_grdItemInformation_UOMID.Length - 1)]) != Convert.ToInt32((Session["SD_MPriceListDetail_Compare"] as DataSet).Tables[pconstDataSet_Table_PriceListDetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_UOMID.Remove(pconst_grdItemInformation_UOMID.Length - 1)]))
            || (Convert.ToDecimal(DataSet_Row[pconst_grdItemInformation_MinimumUnits].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdItemInformation_MinimumUnits]) != Convert.ToDecimal((Session["SD_MPriceListDetail_Compare"] as DataSet).Tables[pconstDataSet_Table_PriceListDetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_MinimumUnits].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Session["SD_MPriceListDetail_Compare"] as DataSet).Tables[pconstDataSet_Table_PriceListDetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_MinimumUnits]))
            || (Convert.ToDecimal(DataSet_Row[pconst_grdItemInformation_MaximumUnits].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdItemInformation_MaximumUnits]) != Convert.ToDecimal((Session["SD_MPriceListDetail_Compare"] as DataSet).Tables[pconstDataSet_Table_PriceListDetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_MaximumUnits].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Session["SD_MPriceListDetail_Compare"] as DataSet).Tables[pconstDataSet_Table_PriceListDetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_MaximumUnits]))
            || (Convert.ToDecimal(DataSet_Row[pconst_grdItemInformation_UnitRate.Remove(pconst_grdItemInformation_UnitRate.Length - 1)].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdItemInformation_UnitRate.Remove(pconst_grdItemInformation_UnitRate.Length - 1)]) != Convert.ToDecimal((Session["SD_MPriceListDetail_Compare"] as DataSet).Tables[pconstDataSet_Table_PriceListDetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_UnitRate.Remove(pconst_grdItemInformation_UnitRate.Length - 1)].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Session["SD_MPriceListDetail_Compare"] as DataSet).Tables[pconstDataSet_Table_PriceListDetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_UnitRate.Remove(pconst_grdItemInformation_UnitRate.Length - 1)]))
            || (Convert.ToDecimal(DataSet_Row[pconst_grdItemInformation_PricingFactor.Remove(pconst_grdItemInformation_PricingFactor.Length - 1)].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdItemInformation_PricingFactor.Remove(pconst_grdItemInformation_PricingFactor.Length - 1)]) != Convert.ToDecimal((Session["SD_MPriceListDetail_Compare"] as DataSet).Tables[pconstDataSet_Table_PriceListDetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_PricingFactor.Remove(pconst_grdItemInformation_PricingFactor.Length - 1)].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Session["SD_MPriceListDetail_Compare"] as DataSet).Tables[pconstDataSet_Table_PriceListDetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_PricingFactor.Remove(pconst_grdItemInformation_PricingFactor.Length - 1)]))
            || (Convert.ToByte(DataSet_Row[pconst_grdItemInformation_RoundTypeID].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdItemInformation_RoundTypeID]) != Convert.ToByte((Session["SD_MPriceListDetail_Compare"] as DataSet).Tables[pconstDataSet_Table_PriceListDetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_RoundTypeID].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Session["SD_MPriceListDetail_Compare"] as DataSet).Tables[pconstDataSet_Table_PriceListDetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_RoundTypeID]))
            || (Convert.ToBoolean(DataSet_Row[pconst_grdItemInformation_FixedRate]) != Convert.ToBoolean((Session["SD_MPriceListDetail_Compare"] as DataSet).Tables[pconstDataSet_Table_PriceListDetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_FixedRate]))
            || (Convert.ToDecimal(DataSet_Row[pconst_grdItemInformation_MinimumRate].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdItemInformation_MinimumRate]) != Convert.ToDecimal((Session["SD_MPriceListDetail_Compare"] as DataSet).Tables[pconstDataSet_Table_PriceListDetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_MinimumRate].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Session["SD_MPriceListDetail_Compare"] as DataSet).Tables[pconstDataSet_Table_PriceListDetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_MinimumRate]))
            || (Convert.ToDecimal(DataSet_Row[pconst_grdItemInformation_MaximumRate].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdItemInformation_MaximumRate]) != Convert.ToDecimal((Session["SD_MPriceListDetail_Compare"] as DataSet).Tables[pconstDataSet_Table_PriceListDetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_MaximumRate].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Session["SD_MPriceListDetail_Compare"] as DataSet).Tables[pconstDataSet_Table_PriceListDetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_MaximumRate]))
            || (DataSet_Row[pconst_grdItemInformation_Remark] != (Session["SD_MPriceListDetail_Compare"] as DataSet).Tables[pconstDataSet_Table_PriceListDetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Remark])
            || (DataSet_Row[pconst_grdItemInformation_Remark1] != (Session["SD_MPriceListDetail_Compare"] as DataSet).Tables[pconstDataSet_Table_PriceListDetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Remark1])
                )
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["SD_MPriceListDetail"];
                    Session["SD_MPriceListDetail_Compare"] = (Session["SD_MPriceListDetail"] as DataSet).Copy();
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdItemInformation.PageSize * grdItemInformation.CurrentPageIndex) + e.Item.ItemIndex];
                    }

                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, (grdItemInformation.PageSize * grdItemInformation.CurrentPageIndex) + e.Item.ItemIndex);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false)
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                ViewState["Detail_Info_Changed"] = true;
                                DataSet_Row[pconst_grdItemInformation_Delete] = false;
                                DataSet_Row[pconst_grdItemInformation_PriceListDetailID] = 0;

                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                                Session["SD_MPriceListDetail"] = SQL_MyDataSet_Detail_Information;
                                grdItemInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                if (Check_For_Change_Grid(DataSet_Row, e) == true)
                                {
                                    DataSet_Row[pconst_grdItemInformation_Edit] = true;
                                    ViewState["Detail_Info_Changed"] = true;
                                }
                                else
                                {
                                    DataSet_Row[pconst_grdItemInformation_Edit] = false;
                                    ViewState["Detail_Info_Changed"] = false;
                                }
                                Session["SD_MPriceListDetail"] = SQL_MyDataSet_Detail_Information;
                            }

                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + (grdItemInformation.PageSize * grdItemInformation.CurrentPageIndex) + e.Item.ItemIndex + ", " + grdItemInformation.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    ViewState["Detail_Info_Changed"] = true;
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["SD_MPriceListDetail"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdItemInformation.PageSize * grdItemInformation.CurrentPageIndex) + e.Item.ItemIndex][pconst_grdItemInformation_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdItemInformation.PageSize * grdItemInformation.CurrentPageIndex) + e.Item.ItemIndex][pconst_grdItemInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdItemInformation.PageSize * grdItemInformation.CurrentPageIndex) + e.Item.ItemIndex][pconst_grdItemInformation_Delete].ToString()));
                    Session["SD_MPriceListDetail"] = SQL_MyDataSet_Detail_Information;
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

        protected void GetActualRate(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem;
            varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;

            TextBox txtActualRate = varGridEditableItem[pconst_grdItemInformation_ActualRate].Controls[0] as TextBox;
            RadComboBox cmbRoundType = varGridEditableItem[pconst_grdItemInformation_RoundTypeID].Controls[0] as RadComboBox;

            decimal varActualRate = Convert.ToDecimal(txtActualRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtActualRate.Text);
            byte varRoundType = Convert.ToByte(cmbRoundType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType ? "1" : cmbRoundType.SelectedValue);

            switch (varRoundType)
            {
                case (byte)BL_Common.Common.Enum_Auto_common_roundtype.Actual:
                    break;
                case (byte)BL_Common.Common.Enum_Auto_common_roundtype.Ceiling:
                    varActualRate = Math.Ceiling(varActualRate);
                    break;
                case (byte)BL_Common.Common.Enum_Auto_common_roundtype.Floor:
                    varActualRate = Math.Floor(varActualRate);
                    break;
                case (byte)BL_Common.Common.Enum_Auto_common_roundtype.Nearest:
                    varActualRate = varActualRate + Convert.ToDecimal(0.5);
                    varActualRate = Math.Floor(varActualRate);
                    break;
            }
            txtActualRate.Text = varActualRate.ToString();

            if ((varGridEditableItem[pconst_grdItemInformation_RoundTypeID].Controls[0] as RadComboBox).SelectedValue == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_RoundTypeID].Controls[0] as RadComboBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_FixedRate].Controls[0] as CheckBox));
            }
        }

        protected void txtItemCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null;

            if (Convert.ToByte(cmbPriceListType.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_sd_pricelist_type.Purchase)
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Five, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, objLogin_Information.LoginWarehouseID, objLogin_Information.LoginOrganizationUnitID, 0, 0, 0, 0, (sender as TextBox).Text.ToString(), false, true, 0, 0, 0, BL_Common.Common.Enum_SituationID.Five);
            }
            else if (Convert.ToByte(cmbPriceListType.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_sd_pricelist_type.Sales)
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Six, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, objLogin_Information.LoginWarehouseID, objLogin_Information.LoginOrganizationUnitID, 0, 0, 0, 0, (sender as TextBox).Text.ToString(), false, true, 0, 0, 0, BL_Common.Common.Enum_SituationID.Six);
            }

            ViewState["SearchComponentButtonClicked"] = false;
            (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            (varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text = My_DataRow["BaseUOMID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).Text = My_DataRow["BaseUOMCode"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox).Text = My_DataRow["BaseUOM"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_Decimal_Allowed].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["DecimalAllowed"].ToString() == "" ? "false" : My_DataRow["DecimalAllowed"].ToString());

            BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, varGridEditableItem, (varGridEditableItem[pconst_grdItemInformation_Decimal_Allowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_MinimumUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
            BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, varGridEditableItem, (varGridEditableItem[pconst_grdItemInformation_Decimal_Allowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_MaximumUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

            if ((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_MinimumUnits].Controls[0] as TextBox));
                BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session,grdItemInformation, (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text, (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text);
            }

            hdfSearchComponent.Value = "";
        }

        protected void txtUOMCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_UOMCode.ToString()), out My_DataRow);

            ViewState["SearchComponentButtonClicked"] = false;
            (varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_Decimal_Allowed].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["DecimalAllowed"].ToString() == "" ? false : My_DataRow["DecimalAllowed"]);

            //if ((varGridEditableItem[pconst_grdItemInformation_Decimal_Allowed].Controls[0] as CheckBox).Checked == true)
            //{
            //    (varGridEditableItem[pconst_grdItemInformation_MinimumUnits].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 2;
            //    (varGridEditableItem[pconst_grdItemInformation_MinimumUnits].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = false;
            //    (varGridEditableItem[pconst_grdItemInformation_MaximumUnits].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 2;
            //    (varGridEditableItem[pconst_grdItemInformation_MaximumUnits].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = false;
            //}
            //else
            //{
            //    (varGridEditableItem[pconst_grdItemInformation_MinimumUnits].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 0;
            //    (varGridEditableItem[pconst_grdItemInformation_MinimumUnits].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = true;
            //    (varGridEditableItem[pconst_grdItemInformation_MaximumUnits].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 0;
            //    (varGridEditableItem[pconst_grdItemInformation_MaximumUnits].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = true;
            //}

            BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, varGridEditableItem, (varGridEditableItem[pconst_grdItemInformation_Decimal_Allowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_MinimumUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
            BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, varGridEditableItem, (varGridEditableItem[pconst_grdItemInformation_Decimal_Allowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_MaximumUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

            if ((varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text == "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox));
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_MinimumUnits].Controls[0] as TextBox));
            }

            hdfSearchComponent.Value = "";
        }

        protected void chkFixedRate_CheckChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as CheckBox).NamingContainer as GridEditableItem;
            if ((bool)((sender as CheckBox).Checked))
            {
                (varGridEditableItem[pconst_grdItemInformation_MinimumRate].Controls[0] as TextBox).Text = (varGridEditableItem[pconst_grdItemInformation_ActualRate].Controls[0] as TextBox).Text;
                (varGridEditableItem[pconst_grdItemInformation_MinimumRate].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdItemInformation_MaximumRate].Controls[0] as TextBox).Text = (varGridEditableItem[pconst_grdItemInformation_ActualRate].Controls[0] as TextBox).Text;
                (varGridEditableItem[pconst_grdItemInformation_MaximumRate].Controls[0] as TextBox).ReadOnly = true;
            }
            else
            {
                (varGridEditableItem[pconst_grdItemInformation_MinimumRate].Controls[0] as TextBox).ReadOnly = false;
                (varGridEditableItem[pconst_grdItemInformation_MaximumRate].Controls[0] as TextBox).ReadOnly = false;
            }
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as CheckBox));
        }
        protected void dsRoundType_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsRoundType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_roundtype);
        }

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                bool varReferenceWise = true;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfReferenceParentPriceListID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceParentPriceListID.Value), 0, Convert.ToByte(cmbReferenceVersionno.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReferenceVersionno.SelectedValue), false, varReferenceWise);
            }
        }

        protected void btnImport_Click(object sender, EventArgs e)
        {
            try
            {
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                DataTable My_Excel_DataTable;
                My_Excel_DataTable = new DataTable();
                My_Excel_DataTable = objWS_MaterialManagement.SD_MPricelist_Upload_Information(ViewState["strFileType"].ToString(), ViewState["strNewPath"].ToString());

                if (My_Excel_DataTable.Select("Reason <> ''").Length != 0)
                {
                    ajxmngr.Alert((Session["SD_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix]["Description"].ToString());
                    return;
                }
                (Session["SD_MPriceListDetail"] as DataSet).Tables[0].Rows.Clear();
                for (int i = 0; i < My_Excel_DataTable.Rows.Count; i++)
                {
                    (Session["SD_MPriceListDetail"] as DataSet).Tables[0].Rows.Add();
                    (Session["SD_MPriceListDetail"] as DataSet).Tables[0].Rows[i]["Edit"] = false;
                    (Session["SD_MPriceListDetail"] as DataSet).Tables[0].Rows[i]["Delete"] = false;
                    (Session["SD_MPriceListDetail"] as DataSet).Tables[0].Rows[i]["PriceListDetailID"] = 0;
                    (Session["SD_MPriceListDetail"] as DataSet).Tables[0].Rows[i]["PriceListID"] = 0;
                    (Session["SD_MPriceListDetail"] as DataSet).Tables[0].Rows[i]["ItemID"] = Convert.ToInt32(My_Excel_DataTable.Rows[i]["ItemID"]);
                    (Session["SD_MPriceListDetail"] as DataSet).Tables[0].Rows[i]["ItemCode"] = My_Excel_DataTable.Rows[i]["ItemCode"].ToString();
                    (Session["SD_MPriceListDetail"] as DataSet).Tables[0].Rows[i]["Item"] = My_Excel_DataTable.Rows[i]["Item"].ToString();
                    (Session["SD_MPriceListDetail"] as DataSet).Tables[0].Rows[i]["UOMID"] = Convert.ToInt32(My_Excel_DataTable.Rows[i]["UOMID"]);
                    (Session["SD_MPriceListDetail"] as DataSet).Tables[0].Rows[i]["UOMCode"] = My_Excel_DataTable.Rows[i]["UOMCode"].ToString();
                    (Session["SD_MPriceListDetail"] as DataSet).Tables[0].Rows[i]["UOM"] = My_Excel_DataTable.Rows[i]["UOM"].ToString();
                    (Session["SD_MPriceListDetail"] as DataSet).Tables[0].Rows[i]["DecimalAllowed"] = Convert.ToBoolean(My_Excel_DataTable.Rows[i]["DecimalAllowed"]);
                    (Session["SD_MPriceListDetail"] as DataSet).Tables[0].Rows[i]["MinimumUnits"] = Convert.ToDecimal(My_Excel_DataTable.Rows[i]["MinimumUnits"]);
                    (Session["SD_MPriceListDetail"] as DataSet).Tables[0].Rows[i]["MaximumUnits"] = Convert.ToDecimal(My_Excel_DataTable.Rows[i]["MaximumUnits"]);
                    (Session["SD_MPriceListDetail"] as DataSet).Tables[0].Rows[i]["UnitRate"] = Convert.ToDecimal(My_Excel_DataTable.Rows[i]["UnitRate"]);
                    (Session["SD_MPriceListDetail"] as DataSet).Tables[0].Rows[i]["PricingFactor"] = Convert.ToDecimal(My_Excel_DataTable.Rows[i]["PricingFactor"]);
                    (Session["SD_MPriceListDetail"] as DataSet).Tables[0].Rows[i]["RoundTypeID"] = Convert.ToInt32(My_Excel_DataTable.Rows[i]["RoundTypeID"]);
                    (Session["SD_MPriceListDetail"] as DataSet).Tables[0].Rows[i]["ActualRate"] = Convert.ToDecimal(My_Excel_DataTable.Rows[i]["ActualRate"]);
                    (Session["SD_MPriceListDetail"] as DataSet).Tables[0].Rows[i]["FixedRate"] = Convert.ToBoolean(My_Excel_DataTable.Rows[i]["FixedRate"]);
                    (Session["SD_MPriceListDetail"] as DataSet).Tables[0].Rows[i]["MinimumRate"] = Convert.ToDecimal(My_Excel_DataTable.Rows[i]["MinimumRate"]);
                    (Session["SD_MPriceListDetail"] as DataSet).Tables[0].Rows[i]["MaximumRate"] = Convert.ToDecimal(My_Excel_DataTable.Rows[i]["MaximumRate"]);
                    (Session["SD_MPriceListDetail"] as DataSet).Tables[0].Rows[i]["Remark"] = My_Excel_DataTable.Rows[i]["Remark"].ToString();
                    (Session["SD_MPriceListDetail"] as DataSet).Tables[0].Rows[i]["Remark1"] = My_Excel_DataTable.Rows[i]["Remark1"].ToString();
                }
                ViewState["Set_Edit_Delete_Column"] = true;
                grdItemInformation.Rebind();
            }
            catch(Exception ex)
            {
                ajxmngr.Alert((Session["SD_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive]["Description"].ToString() + ex.Message);
                //Clear_Page_Control();
            }
        }

        protected void btnAttached_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (fuBtnUpload.HasFile == true)
            {
                string varFileExt = System.IO.Path.GetExtension(fuBtnUpload.FileName);
                if (varFileExt.ToLower() == ".xls" || varFileExt.ToLower() == ".xlsx")
                {
                    btnImport.Enabled = true;
                    string strFileName = fuBtnUpload.FileName;
                    string strFileType = varFileExt;
                    fuBtnUpload.SaveAs(Server.MapPath("~/Import/" + strFileName));
                    string strNewPath = Server.MapPath("~/Import/" + strFileName);
                    ViewState["strFileType"] = strFileType;
                    ViewState["strNewPath"] = strNewPath;
                }
                else
                {
                    ajxmngr.Alert((Session["SD_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString());
                    btnImport.Enabled = false;
                }
            }
            else
            {
                ajxmngr.Alert((Session["SD_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString());
                btnImport.Enabled = false;
            }
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true)
            {
                DataTable dt = new DataTable();
                dt = (Session["SD_MPriceListDetail"] as DataSet).Tables[0].Copy();
                dt.Columns.Remove(pconst_grdItemInformation_Edit);
                dt.Columns.Remove(pconst_grdItemInformation_Delete);
                dt.Columns.Remove(pconst_grdItemInformation_PriceListID);
                dt.Columns.Remove(pconst_grdItemInformation_PriceListDetailID);
                dt.Columns.Remove(pconst_grdItemInformation_ModifyBy);
                dt.Columns.Remove(pconst_grdItemInformation_ModificationDate);
                dt.Columns.Remove(pconst_grdItemInformation_CreatedBy);
                dt.Columns.Remove(pconst_grdItemInformation_CreationDate);
                //dt.Columns.Remove(pconst_grdItemInformation_ItemID.Remove(pconst_grdItemInformation_ItemID.IndexOf("#")));
                string FileName = "PriceList";

                string attachment = "attachment; filename=" + FileName;
                HttpContext.Current.Response.Clear();
                HttpContext.Current.Response.AddHeader("content-disposition", attachment);
                HttpContext.Current.Response.ContentType = "application/vnd.ms-excel";
                string sTab = "";
                foreach (DataColumn dc in dt.Columns)
                {
                    HttpContext.Current.Response.Write(sTab + dc.ColumnName);
                    sTab = "\t";
                }
                HttpContext.Current.Response.Write("\n");
                int i;
                foreach (DataRow dr in dt.Rows)
                {
                    sTab = "";
                    for (i = 0; i < dt.Columns.Count; i++)
                    {
                        HttpContext.Current.Response.Write(sTab + dr[i].ToString());
                        sTab = "\t";
                    }
                    HttpContext.Current.Response.Write("\n");
                }
                HttpContext.Current.Response.End();
            }
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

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
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                (Session["SD_MPriceListDetail"] as DataSet).Tables[0].Rows.Clear();
                                (Session["SD_MPriceListDetail_Original"] as DataSet).Tables[0].Rows.Clear();
                                grdItemInformation.Rebind();
                                hdfReferenceParentPriceListID.Value = "";
                                txtReferencePriceListCode.Text = "";
                                txtReferencePriceList.Text = "";
                                cmbReferenceVersionno.Items.Clear();
                            }
                            else
                            {
                                cmbPriceListType.SelectedValue = ViewState["PriceListType"].ToString();
                            }
                            ViewState["ConfirmationPostBack"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbPriceListType.ID.ToString(), false);
                        }
                    }
                    break;

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList);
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem:
                                    {
                                        if (varSearchComponent_Grid[2] == grdItemInformation.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdItemInformation_ItemCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_Item].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_Decimal_Allowed].Controls[0] as CheckBox);

                                                if (Convert.ToByte(cmbPriceListType.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_sd_pricelist_type.Purchase)
                                                {
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                }
                                                else if (Convert.ToByte(cmbPriceListType.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_sd_pricelist_type.Sales)
                                                {
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                }

                                                hdfSearchComponent.Value = "";
                                                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, (e1.Item as GridEditableItem), ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Decimal_Allowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_MinimumUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                                                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, (e1.Item as GridEditableItem), ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Decimal_Allowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_MaximumUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

                                                if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox));
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_MinimumUnits].Controls[0] as TextBox));
                                                    BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session,grdItemInformation, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text);
                                                }
                                            }
                                            Session["grdItemInformation_Row"] = null;
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom:
                                    {
                                        if (varSearchComponent_Grid[2] == grdItemInformation.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdItemInformation_UOMCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_Decimal_Allowed].Controls[0] as CheckBox);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                hdfSearchComponent.Value = "";

                                                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, (e1.Item as GridEditableItem), ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Decimal_Allowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_MinimumUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                                                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, (e1.Item as GridEditableItem), ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Decimal_Allowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_MaximumUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

                                                //if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_Decimal_Allowed].Controls[0] as CheckBox).Checked == true)
                                                //{
                                                //    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_MinimumUnits].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 2;
                                                //    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_MinimumUnits].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = false;
                                                //    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_MaximumUnits].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 2;
                                                //    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_MaximumUnits].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = false;
                                                //}
                                                //else
                                                //{
                                                //    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_MinimumUnits].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 0;
                                                //    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_MinimumUnits].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = true;
                                                //    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_MaximumUnits].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 0;
                                                //    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_MaximumUnits].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = true;
                                                //}

                                                if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text == "")
                                                {
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox));
                                                    }
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_MinimumUnits].Controls[0] as TextBox));
                                                }
                                            }
                                            Session["grdItemInformation_Row"] = null;
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList:
                                    {
                                        if (varSearchComponent[2].ToString() == txtPriceListCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(txtPriceListCode);
                                            varControlArrayList.Add(txtDescription);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            if (txtPriceListCode.Text != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPriceListCode);
                                            }
                                        }
                                        if (varSearchComponent[2].ToString() == txtReferencePriceListCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfReferenceParentPriceListID);
                                            varControlArrayList.Add(txtReferencePriceListCode);
                                            varControlArrayList.Add(txtReferencePriceList);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfReferenceParentPriceListID.Value != "")
                                            {
                                                //ViewState["ReferencePriceListID"] = hdfReferenceParentPriceListID.Value;
                                                //ViewState["ReferencePriceListCode"] = txtReferencePriceListCode.Text;
                                                //ViewState["ReferencePriceList"] = txtReferencePriceList.Text;

                                                Set_Reference_Version_Combo();
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPriceFactor);
                                            }
                                            else
                                            {
                                                cmbReferenceVersionno.Items.Clear();
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferencePriceListCode);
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

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                    txtItemCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), e);
                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                    txtUOMCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox), e);
                }
            }
        }
        protected void imgbtnPriceList_click(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList, txtPriceListCode.Text.Trim(), true, true, txtPriceListCode.ID, out My_DataRow);

            if (My_DataRow["Code"].ToString() != "")
            {
                txtPriceListCode.Text = My_DataRow["Code"].ToString();
                txtDescription.Text = My_DataRow["Description"].ToString();
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPriceListCode);
            }
        }
        protected void imgbtnReferencePriceList_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtReferencePriceListCode_TextChanged(sender, e);
        }

        protected void txtReferencePriceListCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (cmbPriceListType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList, txtReferencePriceListCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtReferencePriceListCode.ID, out My_DataRow, 0, 0, txtReferencePriceListCode.Text.Trim(), objLogin_Information.NullDate, 0, 0, 0, Convert.ToByte(cmbPriceListType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPriceListType.SelectedValue), 0, false, false, BL_Common.Common.Enum_SituationID.Two);
                ViewState["ImageButtonClicked"] = false;

                hdfReferenceParentPriceListID.Value = My_DataRow["ID"].ToString();
                txtReferencePriceListCode.Text = My_DataRow["Code"].ToString();
                txtReferencePriceList.Text = My_DataRow["Description"].ToString();

                //ViewState["ReferencePriceListID"] = hdfReferenceParentPriceListID.Value;
                //ViewState["ReferencePriceListCode"] = txtReferencePriceListCode.Text;
                //ViewState["ReferencePriceList"] = txtReferencePriceList.Text;


                if (hdfReferenceParentPriceListID.Value != "")
                {
                    Set_Reference_Version_Combo();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPriceFactor);
                }
                else
                {
                    cmbReferenceVersionno.Items.Clear();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferencePriceListCode);
                }
            }
            else
            {
                ajxmngr.Alert((Session["SD_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPriceListType);
            }
        }
        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>

        protected void calNewEffectiveFrom_SelectionChanged(object sender, EventArgs e)
        {
            pceNewEffectiveFrom.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, calNewEffectiveFrom.SelectedDate.ToShortDateString()));
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
        }

        protected void ValidateSelectedDate_TextChanged(object sender, EventArgs e)
        {
            try
            {
                System.DateTime varSelectedDate;
                if (System.DateTime.TryParse(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, (sender as TextBox).Text), out varSelectedDate) == false)
                {
                    (sender as TextBox).Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                }
                else
                {
                    (sender as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, Convert.ToDateTime(varSelectedDate).ToShortDateString());
                    Set_Calendar_Property(sender, varSelectedDate);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            catch
            {
                (sender as TextBox).Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                throw;
            }
        }

        private void Set_Calendar_Property(object sender, DateTime varDate)
        {
            if ((sender as TextBox).ID == txtNewEffectiveFrom.ID)
            {
                calNewEffectiveFrom.VisibleDate = varDate;
                calNewEffectiveFrom.SelectedDate = varDate;
            }
        }
    }
}
